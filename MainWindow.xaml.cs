using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Collections.Generic;
using System.Linq;
using QuestTracker.Services;

namespace QuestTracker;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private bool isClickThrough = false;
    private readonly QuestService _questService;
    private HwndSource? hwndSource;
    private QuestGuideWindow? guideWindow;

    public MainWindow()
    {
        InitializeComponent();
        
        _questService = new QuestService();
        
        // Set up the overlay window after it's loaded
        this.Loaded += MainWindow_Loaded;
        this.Closed += MainWindow_Closed;
        
        // Keep KeyDown for when search panel is open and has focus
        this.KeyDown += MainWindow_KeyDown;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // Make the window click-through for transparent areas
        var hwnd = new WindowInteropHelper(this).Handle;
        int extendedStyle = NativeMethods.GetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE);
        
        // Add layered and no-activate styles for better game compatibility
        NativeMethods.SetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE, 
            extendedStyle | Constants.WindowStyles.WS_EX_LAYERED | Constants.WindowStyles.WS_EX_NOACTIVATE);
        
        // Set up global hotkeys
        hwndSource = HwndSource.FromHwnd(hwnd);
        hwndSource.AddHook(WndProc);
        
        // Register global hotkeys (work even when game has focus)
        // Alt+S for search
        NativeMethods.RegisterHotKey(hwnd, Constants.HotkeyIds.HOTKEY_SEARCH, 
            Constants.KeyModifiers.MOD_ALT, (int)System.Windows.Forms.Keys.S);
        
        // Ctrl+Alt+C for click-through toggle
        NativeMethods.RegisterHotKey(hwnd, Constants.HotkeyIds.HOTKEY_CLICKTHROUGH, 
            Constants.KeyModifiers.MOD_ALT | Constants.KeyModifiers.MOD_CONTROL, (int)System.Windows.Forms.Keys.C);
        
        // Ctrl+Alt+X to close overlay
        NativeMethods.RegisterHotKey(hwnd, Constants.HotkeyIds.HOTKEY_CLOSE, 
            Constants.KeyModifiers.MOD_ALT | Constants.KeyModifiers.MOD_CONTROL, (int)System.Windows.Forms.Keys.X);
        
        // Optional: Start with click-through enabled
        // SetClickThrough(true);
    }

    private void MainWindow_Closed(object? sender, EventArgs e)
    {
        // Unregister hotkeys when window closes
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.UnregisterHotKey(hwnd, Constants.HotkeyIds.HOTKEY_SEARCH);
        NativeMethods.UnregisterHotKey(hwnd, Constants.HotkeyIds.HOTKEY_CLICKTHROUGH);
        NativeMethods.UnregisterHotKey(hwnd, Constants.HotkeyIds.HOTKEY_CLOSE);
        
        hwndSource?.RemoveHook(WndProc);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == Constants.WindowMessages.WM_HOTKEY)
        {
            int hotkeyId = wParam.ToInt32();
            
            switch (hotkeyId)
            {
                case Constants.HotkeyIds.HOTKEY_SEARCH:
                    Dispatcher.Invoke(() => ToggleSearchPanel());
                    handled = true;
                    break;
                    
                case Constants.HotkeyIds.HOTKEY_CLICKTHROUGH:
                    Dispatcher.Invoke(() => SetClickThrough(!isClickThrough));
                    handled = true;
                    break;
                    
                case Constants.HotkeyIds.HOTKEY_CLOSE:
                    Dispatcher.Invoke(() => this.Close());
                    handled = true;
                    break;
            }
        }
        
        return IntPtr.Zero;
    }

    private void MainWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        // Toggle search panel with Ctrl+Alt+S
        if (e.Key == Key.S && Keyboard.Modifiers == (ModifierKeys.Alt))
        {
            ToggleSearchPanel();
            e.Handled = true;
            return;
        }
        
        // Close search panel or quest details panel with ESC
        if (e.Key == Key.Escape)
        {
            if (QuestDetailsPanel.Visibility == Visibility.Visible)
            {
                CloseQuestDetailsPanel();
                e.Handled = true;
                return;
            }
            else if (SearchPanel.Visibility == Visibility.Visible)
            {
                CloseSearchPanel();
                e.Handled = true;
                return;
            }
        }
        
        // Select result with ENTER
        if (e.Key == Key.Enter && SearchPanel.Visibility == Visibility.Visible && ResultsList.SelectedItem != null)
        {
            var selectedQuest = ResultsList.SelectedItem.ToString();
            if (!string.IsNullOrEmpty(selectedQuest))
            {
                OnQuestSelected(selectedQuest);
            }
            e.Handled = true;
            return;
        }
        
        // Toggle click-through mode with Ctrl+Alt+C
        if (e.Key == Key.C && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Alt))
        {
            SetClickThrough(!isClickThrough);
        }
        
        // Close overlay with Ctrl+Alt+X
        if (e.Key == Key.X && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Alt))
        {
            this.Close();
        }
    }

    private void ToggleSearchPanel()
    {
        if (SearchPanel.Visibility == Visibility.Collapsed)
        {
            // Remove WS_EX_NOACTIVATE so the window can receive keyboard input
            var hwnd = new WindowInteropHelper(this).Handle;
            int extendedStyle = NativeMethods.GetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE);
            NativeMethods.SetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE, 
                extendedStyle & ~Constants.WindowStyles.WS_EX_NOACTIVATE);
            
            // Disable click-through when search is open
            SetClickThrough(false);
            
            SearchPanel.Visibility = Visibility.Visible;
            SearchBox.Clear();
            
            // Activate the window and set focus
            this.Activate();
            SearchBox.Focus();
            Keyboard.Focus(SearchBox);
            
            ResultsList.ItemsSource = _questService.GetQuestNames();
        }
        else
        {
            CloseSearchPanel();
        }
    }

    private void CloseSearchPanel()
    {
        SearchPanel.Visibility = Visibility.Collapsed;
        SearchBox.Clear();
        ResultsList.ItemsSource = null;
        
        // Restore WS_EX_NOACTIVATE to prevent stealing focus from game
        var hwnd = new WindowInteropHelper(this).Handle;
        int extendedStyle = NativeMethods.GetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE);
        NativeMethods.SetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE, 
            extendedStyle | Constants.WindowStyles.WS_EX_NOACTIVATE);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        string searchText = SearchBox.Text;
        
        var filteredQuests = _questService.SearchQuests(searchText);
        ResultsList.ItemsSource = filteredQuests.Select(q => q.name).ToList();
    }

    private void OnQuestSelected(string questName)
    {
        // Close search panel first
        SearchPanel.Visibility = Visibility.Collapsed;
        SearchBox.Clear();
        ResultsList.ItemsSource = null;
        
        // Get quest data
        var quest = _questService.GetQuestByName(questName);
        
        Console.WriteLine($"Quest selected: {questName}");
        Console.WriteLine($"Guide link: {quest?.guide_link ?? "null"}");
        
        // Check if there's a valid guide link to open in separate window
        if (quest != null && !string.IsNullOrEmpty(quest.guide_link) && 
            Uri.TryCreate(quest.guide_link, UriKind.Absolute, out var uri))
        {
            Console.WriteLine($"Opening guide in separate window: {uri}");
            
            // Create or reuse guide window
            if (guideWindow == null || !guideWindow.IsLoaded)
            {
                guideWindow = new QuestGuideWindow();
                guideWindow.Closed += (s, e) => guideWindow = null;
            }
            
            guideWindow.LoadUrl(quest.guide_link);
            guideWindow.Show();
            guideWindow.Activate();
        }
        else
        {
            Console.WriteLine("No valid guide link, showing text content");
            ShowTextContent(quest, questName);
            QuestDetailsPanel.Visibility = Visibility.Visible;
        }
    }
    
    private void ShowTextContent(Models.Quest? quest, string questName)
    {
        // Show text content
        QuestTextScroller.Visibility = Visibility.Visible;
        
        // Show quest details
        QuestTitleText.Text = questName;
        QuestDescriptionText.Text = _questService.GetQuestDescription(questName);
        
        // Populate images
        if (quest != null && quest.images.Count > 0)
        {
            QuestImagesControl.ItemsSource = quest.images;
            QuestImagesControl.Visibility = Visibility.Visible;
        }
        else
        {
            QuestImagesControl.ItemsSource = null;
            QuestImagesControl.Visibility = Visibility.Collapsed;
        }
    }

    private void CloseQuestDetailsPanel()
    {
        QuestDetailsPanel.Visibility = Visibility.Collapsed;
        
        // Restore WS_EX_NOACTIVATE to prevent stealing focus from game
        var hwnd = new WindowInteropHelper(this).Handle;
        int extendedStyle = NativeMethods.GetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE);
        NativeMethods.SetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE, 
            extendedStyle | Constants.WindowStyles.WS_EX_NOACTIVATE);
    }

    private void SetClickThrough(bool enable)
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        int extendedStyle = NativeMethods.GetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE);
        
        if (enable)
        {
            // Enable click-through
            NativeMethods.SetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE, 
                extendedStyle | Constants.WindowStyles.WS_EX_TRANSPARENT);
            isClickThrough = true;
        }
        else
        {
            // Disable click-through (allow interaction)
            NativeMethods.SetWindowLong(hwnd, Constants.WindowStyles.GWL_EXSTYLE, 
                extendedStyle & ~Constants.WindowStyles.WS_EX_TRANSPARENT);
            isClickThrough = false;
        }
    }
}