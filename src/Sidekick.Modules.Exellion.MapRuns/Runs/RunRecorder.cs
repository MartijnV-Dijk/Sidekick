using System.Globalization;
using System.Text.RegularExpressions;
using Sidekick.Modules.Exellion.MapRuns.ClientLog;
using Sidekick.Modules.Exellion.MapRuns.Tablets;

namespace Sidekick.Modules.Exellion.MapRuns.Runs;

/// <summary>
/// Turns Client.txt events into map runs, a port of Exellion's run recorder: one run per map instance (area and
/// seed), with the time spent in the map and its side areas, paused while AFK. A waystone checked shortly before goes
/// to the next run at its monster level, or one level above it. Checked tablets go on every next run until their uses
/// run out.
/// </summary>
public sealed partial class RunRecorder
{
    private const long CheckMatchWindow = 30 * 60_000;

    /// <summary>
    /// Client.txt has whole seconds, so a map entered right after the check can be logged up to a second before it.
    /// </summary>
    private const long LogTimestampPrecision = 1000;

    /// <summary>
    /// An irradiated map, from the atlas tree or a tablet, is one level above its waystone. Exellion only matched the
    /// exact level, so it never attached a waystone to those.
    /// </summary>
    private const int IrradiatedLevels = 1;

    private sealed record CheckedWaystone(Waystone Waystone, long CheckedAt);

    private sealed record RememberedTablet(Tablet Tablet, int UsesLeft, long CheckedAt);

    private enum Location
    {
        Map,
        SideArea,
        Elsewhere,
    }

    private MapRun? currentRun;

    /// <summary>
    /// Read by the price check to tell a tablet looted in a map from one about to go into the map device.
    /// </summary>
    private volatile Location location = Location.Elsewhere;
    private long enteredAt;
    private long lastEventAt;
    private bool isAfk;
    private string? character;
    private CheckedWaystone? checkedWaystone;
    private readonly Lock checkedWaystoneGate = new();
    private List<RememberedTablet> tabletsCheckedSinceLastMap = [];
    private List<RememberedTablet> tabletsInMapDevice = [];
    private long mapDeviceLastUsedAt = long.MinValue;
    private readonly Lock tabletsGate = new();

    /// <summary>
    /// Called from the price check, on another thread than the log reading.
    /// </summary>
    /// <param name="checkedAt">Unix milliseconds.</param>
    public void RememberCheckedWaystone(Waystone waystone, long checkedAt)
    {
        lock (checkedWaystoneGate)
        {
            checkedWaystone = new CheckedWaystone(waystone, checkedAt);
        }
    }

    /// <summary>
    /// Called from the price check, on another thread than the log reading. Checking the same tablet again only
    /// updates its uses.
    /// </summary>
    /// <param name="checkedAt">Unix milliseconds.</param>
    public void RememberCheckedTablet(CheckedTablet checkedTablet, long checkedAt)
    {
        if (location != Location.Elsewhere) return;

        lock (tabletsGate)
        {
            tabletsCheckedSinceLastMap.RemoveAll(remembered => remembered.Tablet.IsSameTabletAs(checkedTablet.Tablet));
            tabletsCheckedSinceLastMap.Add(new RememberedTablet(checkedTablet.Tablet, checkedTablet.UsesRemaining, checkedAt));
        }
    }

    /// <summary>
    /// Adds the loot to the map you are in, or to the last one after you left it. Unlike the waystone, it changes the
    /// run that reading the log also changes, so the caller makes sure no log is being read at the same time.
    /// </summary>
    /// <returns>The run in its new state, or null before the first map.</returns>
    public MapRun? AddLoot(LootItem loot)
    {
        if (currentRun == null) return null;

        currentRun = currentRun with { Loot = [.. currentRun.Loot ?? [], loot] };
        return currentRun;
    }

    /// <returns>Every run the event changed, in its new state.</returns>
    public IReadOnlyList<MapRun> Handle(ClientLogEvent logEvent)
    {
        if (logEvent.Timestamp < lastEventAt) StartOver();

        var previousEventAt = lastEventAt;
        lastEventAt = logEvent.Timestamp;

        switch (logEvent)
        {
            case ZoneLoaded zone:
                return EnterArea(zone);
            case GameStarted:
                return LeaveAreaAt(previousEventAt);
            case AfkChanged afk:
                return SetAfk(afk.IsAfk, afk.Timestamp);
            case LevelReached levelUp:
                character = levelUp.CharacterName;
                return [];
            case PlayerSlain when currentRun != null && location != Location.Elsewhere:
                currentRun = currentRun with { Deaths = currentRun.Deaths + 1 };
                return [currentRun];
            default:
                return [];
        }
    }

    private static bool IsMapArea(string areaId) => areaId.StartsWith("Map", StringComparison.Ordinal);

    private void StartOver()
    {
        currentRun = null;
        location = Location.Elsewhere;
        enteredAt = 0;
        isAfk = false;
    }

    private bool IsInRun => currentRun != null && location != Location.Elsewhere;

    private void AddActiveTimeUntil(long leftAt)
    {
        if (currentRun == null || !IsInRun || isAfk) return;

        currentRun = currentRun with
        {
            ActiveMs = currentRun.ActiveMs + Math.Max(0, leftAt - enteredAt),
            LastActiveAt = leftAt,
        };
    }

    private IReadOnlyList<MapRun> SetAfk(bool nowAfk, long at)
    {
        if (nowAfk == isAfk) return [];

        if (nowAfk)
        {
            AddActiveTimeUntil(at);
        }
        else
        {
            enteredAt = at;
        }

        isAfk = nowAfk;
        return IsInRun ? [currentRun!] : [];
    }

    private IReadOnlyList<MapRun> LeaveAreaAt(long leftAt)
    {
        if (!IsInRun) return [];

        AddActiveTimeUntil(leftAt);
        location = Location.Elsewhere;
        isAfk = false;
        return [currentRun!];
    }

    private List<MapRun> EnterArea(ZoneLoaded zone)
    {
        var wasInRun = IsInRun;
        AddActiveTimeUntil(zone.Timestamp);
        enteredAt = zone.Timestamp;
        isAfk = false;
        var changedRuns = new List<MapRun>();

        if (IsMapArea(zone.AreaId))
        {
            if (currentRun != null && currentRun.Seed == zone.Seed && currentRun.AreaId == zone.AreaId)
            {
                currentRun = currentRun with { Entries = currentRun.Entries + 1 };
            }
            else
            {
                if (currentRun != null) changedRuns.Add(currentRun with { Finished = true });
                currentRun = NewRun(zone);
            }

            location = Location.Map;
        }
        else if (currentRun != null && wasInRun && !OutsideRunArea().IsMatch(zone.AreaId))
        {
            location = Location.SideArea;
            if (!currentRun.SideAreas.Contains(zone.AreaId))
            {
                currentRun = currentRun with { SideAreas = [.. currentRun.SideAreas, zone.AreaId] };
            }
        }
        else
        {
            location = Location.Elsewhere;
        }

        if (currentRun != null) changedRuns.Add(currentRun);
        return changedRuns;
    }

    /// <summary>
    /// A waystone checked after the map was entered never matches, which keeps it off older runs replayed from the log.
    /// </summary>
    private Waystone? TakeWaystoneFor(ZoneLoaded zone)
    {
        lock (checkedWaystoneGate)
        {
            if (checkedWaystone == null) return null;

            var sinceCheck = zone.Timestamp - checkedWaystone.CheckedAt;
            var isRecentEnough = sinceCheck >= -LogTimestampPrecision && sinceCheck <= CheckMatchWindow;
            var levelsAboveWaystone = zone.AreaLevel - checkedWaystone.Waystone.MonsterLevel;
            if (!isRecentEnough || levelsAboveWaystone is < 0 or > IrradiatedLevels) return null;

            var waystone = checkedWaystone.Waystone;
            checkedWaystone = null;
            return waystone;
        }
    }

    /// <summary>
    /// Tablets checked shortly before the map are the ones just put into the map device, so they replace the tablets
    /// remembered from earlier maps. Otherwise the tablets still in the device go in again, each using up one use. A
    /// map at or before the device's last use is replayed from the log, and gets no tablets and uses none.
    /// </summary>
    private IReadOnlyList<Tablet>? TakeTabletsFor(ZoneLoaded zone)
    {
        lock (tabletsGate)
        {
            tabletsCheckedSinceLastMap.RemoveAll(remembered => zone.Timestamp - remembered.CheckedAt > CheckMatchWindow);
            var checkedBeforeMap = tabletsCheckedSinceLastMap
                .Where(remembered => zone.Timestamp - remembered.CheckedAt >= -LogTimestampPrecision)
                .ToList();

            if (checkedBeforeMap.Count > 0)
            {
                tabletsInMapDevice = checkedBeforeMap;
                tabletsCheckedSinceLastMap = tabletsCheckedSinceLastMap.Except(checkedBeforeMap).ToList();
            }
            else if (zone.Timestamp <= mapDeviceLastUsedAt)
            {
                return null;
            }

            if (tabletsInMapDevice.Count == 0) return null;

            mapDeviceLastUsedAt = zone.Timestamp;
            var tablets = tabletsInMapDevice.Select(remembered => remembered.Tablet).ToList();
            tabletsInMapDevice = tabletsInMapDevice
                .Where(remembered => remembered.UsesLeft > 1)
                .Select(remembered => remembered with { UsesLeft = remembered.UsesLeft - 1 })
                .ToList();
            return tablets;
        }
    }

    private MapRun NewRun(ZoneLoaded zone) => new()
    {
        Id = string.Create(CultureInfo.InvariantCulture, $"{zone.Seed}-{zone.Timestamp}"),
        Waystone = TakeWaystoneFor(zone),
        Tablets = TakeTabletsFor(zone),
        AreaId = zone.AreaId,
        AreaLevel = zone.AreaLevel,
        Seed = zone.Seed,
        Character = character,
        StartedAt = zone.Timestamp,
        LastActiveAt = zone.Timestamp,
        ActiveMs = 0,
        Entries = 1,
        Deaths = 0,
        SideAreas = [],
        Finished = false,
    };

    [GeneratedRegex("hideout|town|^G[0-9]+_", RegexOptions.IgnoreCase)]
    private static partial Regex OutsideRunArea();
}
