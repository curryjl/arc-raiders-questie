namespace QuestTracker;

/// <summary>
/// Contains all application constants including Windows API constants and hotkey definitions
/// </summary>
public static class Constants
{
    /// <summary>
    /// Windows API constants for window styles and properties
    /// </summary>
    public static class WindowStyles
    {
        /// <summary>
        /// Makes window transparent to mouse clicks
        /// </summary>
        public const int WS_EX_TRANSPARENT = 0x00000020;
        
        /// <summary>
        /// Extended window style index for GetWindowLong/SetWindowLong
        /// </summary>
        public const int GWL_EXSTYLE = -20;
        
        /// <summary>
        /// Enables layered window for transparency effects
        /// </summary>
        public const int WS_EX_LAYERED = 0x00080000;
        
        /// <summary>
        /// Prevents window from being activated when clicked
        /// </summary>
        public const int WS_EX_NOACTIVATE = 0x08000000;
    }

    /// <summary>
    /// Windows message constants
    /// </summary>
    public static class WindowMessages
    {
        /// <summary>
        /// Message sent when a hotkey is pressed
        /// </summary>
        public const int WM_HOTKEY = 0x0312;
    }

    /// <summary>
    /// Keyboard modifier key constants for hotkey registration
    /// </summary>
    public static class KeyModifiers
    {
        /// <summary>
        /// Alt key modifier
        /// </summary>
        public const int MOD_ALT = 0x0001;
        
        /// <summary>
        /// Control key modifier
        /// </summary>
        public const int MOD_CONTROL = 0x0002;
    }

    /// <summary>
    /// Hotkey ID constants for identifying which hotkey was pressed
    /// </summary>
    public static class HotkeyIds
    {
        /// <summary>
        /// Hotkey ID for search panel toggle (Alt+S)
        /// </summary>
        public const int HOTKEY_SEARCH = 1;
        
        /// <summary>
        /// Hotkey ID for click-through toggle (Ctrl+Alt+C)
        /// </summary>
        public const int HOTKEY_CLICKTHROUGH = 2;
        
        /// <summary>
        /// Hotkey ID for closing overlay (Ctrl+Alt+X)
        /// </summary>
        public const int HOTKEY_CLOSE = 3;
    }
}
