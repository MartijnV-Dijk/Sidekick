using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Sidekick.Common.Platform;

namespace Sidekick.Modules.Exellion.PriceTags.Runeshapes.Windows;

/// <summary>
/// The few Windows Runtime interfaces text recognition needs, declared by hand. .NET only generates them for projects
/// that target Windows, and those can't be referenced by Sidekick's plain net10.0 app. Every interface starts with
/// the three IInspectable methods, and the order of the methods is Windows' own.
/// </summary>
[SupportedOSPlatform(PlatformNames.Windows)]
internal static class WinRt
{
    [DllImport("combase.dll", PreserveSig = false)]
    private static extern void RoGetActivationFactory(nint className, in Guid interfaceId, [MarshalAs(UnmanagedType.IUnknown)] out object factory);

    [DllImport("combase.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
    private static extern void WindowsCreateString(string text, int length, out nint handle);

    [DllImport("combase.dll")]
    private static extern int WindowsDeleteString(nint handle);

    [DllImport("combase.dll")]
    private static extern nint WindowsGetStringRawBuffer(nint handle, out int length);

    public static TFactory ActivationFactory<TFactory>(string className)
    {
        WindowsCreateString(className, className.Length, out var handle);
        try
        {
            RoGetActivationFactory(handle, typeof(TFactory).GUID, out var factory);
            return (TFactory)factory;
        }
        finally
        {
            WindowsDeleteString(handle);
        }
    }

    public static string TakeString(nint handle)
    {
        try
        {
            return Marshal.PtrToStringUni(WindowsGetStringRawBuffer(handle, out var length), length);
        }
        finally
        {
            WindowsDeleteString(handle);
        }
    }

    public enum AsyncStatus
    {
        Started,
        Completed,
        Canceled,
        Error,
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Rect
    {
        public float X;
        public float Y;
        public float Width;
        public float Height;
    }

    [ComImport, Guid("5BFFA85A-3384-3540-9940-699120D428A8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IOcrEngineStatics
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        uint GetMaxImageDimension();
        void GetAvailableRecognizerLanguages();
        void IsLanguageSupported();
        void TryCreateFromLanguage();
        IOcrEngine? TryCreateFromUserProfileLanguages();
    }

    [ComImport, Guid("5A14BC41-5B76-3140-B680-8825562683AC"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IOcrEngine
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        IOcrResultOperation RecognizeAsync([MarshalAs(UnmanagedType.IUnknown)] object softwareBitmap);
    }

    /// <summary>
    /// IAsyncOperation&lt;OcrResult&gt;.
    /// </summary>
    [ComImport, Guid("C7D7118E-AE36-59C0-AC76-7BADEE711C8B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IOcrResultOperation
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        void SetCompleted();
        void GetCompleted();
        IOcrResult GetResults();
    }

    [ComImport, Guid("00000036-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IAsyncInfo
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        uint GetId();
        AsyncStatus GetStatus();
    }

    [ComImport, Guid("9BD235B2-175B-3D6A-92E2-388C206E2F63"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IOcrResult
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        IOcrLineList GetLines();
    }

    /// <summary>
    /// IVectorView&lt;OcrLine&gt;.
    /// </summary>
    [ComImport, Guid("60C76EAC-8875-5DDB-A19B-65A3936279EA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IOcrLineList
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        IOcrLine GetAt(uint index);
        uint GetSize();
    }

    [ComImport, Guid("0043A16F-E31F-3A24-899C-D444BD088124"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IOcrLine
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        IOcrWordList GetWords();
    }

    /// <summary>
    /// IVectorView&lt;OcrWord&gt;.
    /// </summary>
    [ComImport, Guid("805A60C7-DF4F-527C-86B2-E29E439A83D2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IOcrWordList
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        IOcrWord GetAt(uint index);
        uint GetSize();
    }

    [ComImport, Guid("3C2A477A-5CD9-3525-BA2A-23D1E0A68A1D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IOcrWord
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        Rect GetBoundingRect();
        nint GetText();
    }

    [ComImport, Guid("DF0385DB-672F-4A9D-806E-C2442F343E86"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface ISoftwareBitmapStatics
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        void Copy();
        void Convert();
        void ConvertWithAlpha();

        [return: MarshalAs(UnmanagedType.IUnknown)]
        object CreateCopyFromBuffer([MarshalAs(UnmanagedType.IUnknown)] object buffer, int pixelFormat, int width, int height);
    }

    [ComImport, Guid("320B7E22-3CB0-4CDF-8663-1D28910065EB"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface ICryptographicBufferStatics
    {
        void GetIids();
        void GetRuntimeClassName();
        void GetTrustLevel();
        void Compare();
        void GenerateRandom();
        void GenerateRandomNumber();

        [return: MarshalAs(UnmanagedType.IUnknown)]
        object CreateFromByteArray(int length, [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] byte[] bytes);
    }
}
