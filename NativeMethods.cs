using System;
using System.Runtime.InteropServices;

namespace QuestTracker;

/// <summary>
/// Contains Windows API P/Invoke declarations for window management and hotkey registration
/// </summary>
public static class NativeMethods
{
    /// <summary>
    /// Retrieves information about the specified window
    /// </summary>
    /// <param name="hwnd">Handle to the window</param>
    /// <param name="index">The zero-based offset to the value to be retrieved</param>
    /// <returns>The requested value</returns>
    [DllImport("user32.dll")]
    public static extern int GetWindowLong(IntPtr hwnd, int index);

    /// <summary>
    /// Changes an attribute of the specified window
    /// </summary>
    /// <param name="hwnd">Handle to the window</param>
    /// <param name="index">The zero-based offset to the value to be set</param>
    /// <param name="newStyle">The replacement value</param>
    /// <returns>The previous value</returns>
    [DllImport("user32.dll")]
    public static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

    /// <summary>
    /// Defines a system-wide hot key
    /// </summary>
    /// <param name="hWnd">Handle to the window that will receive WM_HOTKEY messages</param>
    /// <param name="id">The identifier of the hot key</param>
    /// <param name="fsModifiers">Keys that must be pressed in combination with the key specified by the vk parameter</param>
    /// <param name="vk">The virtual-key code of the hot key</param>
    /// <returns>True if the function succeeds, otherwise false</returns>
    [DllImport("user32.dll")]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

    /// <summary>
    /// Frees a hot key previously registered by the calling thread
    /// </summary>
    /// <param name="hWnd">Handle to the window associated with the hot key to be freed</param>
    /// <param name="id">The identifier of the hot key to be freed</param>
    /// <returns>True if the function succeeds, otherwise false</returns>
    [DllImport("user32.dll")]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
