using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public static class kernel32
{
    [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
    private static extern int GetPrivateProfileInt(
        string lpAppName,
        string lpKeyName,
        int nDefault,
        string lpFileName
    );

    public static int IniReadKeyInt(
        string filePath,
        string section,
        string key,
        int defaultValue)
    {
        return GetPrivateProfileInt(
            section,
            key,
            defaultValue,
            filePath
        );
    }
    [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
    private static extern int GetPrivateProfileString(
    string lpAppName,
    string lpKeyName,
    string lpDefault,
    StringBuilder lpReturnedString,
    int nSize,
    string lpFileName
    );
    public static string IniReadKeyString(
    string filePath,
    string section,
    string key,
    string defaultValue)
    {
        StringBuilder result = new StringBuilder(255);

        GetPrivateProfileString(
            section,
            key,
            defaultValue,
            result,
            result.Capacity,
            filePath
        );

        return result.ToString();
    }

    [DllImport("winmm.dll", CharSet = CharSet.Auto)]
    private static extern int mciSendString(
        string command,
        StringBuilder returnValue,
        int returnLength,
        IntPtr callback
    );
}
