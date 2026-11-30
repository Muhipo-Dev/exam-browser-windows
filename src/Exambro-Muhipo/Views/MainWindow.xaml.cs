using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using ExambroMuhipo.ViewModels;

namespace ExambroMuhipo.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Closing += OnWindowClosing;
        PreviewKeyDown += OnPreviewKeyDown;
    }

    private void CustomTitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            ToggleMaximize();
        }
        else
        {
            DragMove();
        }
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleMaximize();
    }

    private void ToggleMaximize()
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OnWindowClosing(object? sender, CancelEventArgs e)
    {
        if (DataContext is MainViewModel mainVm)
        {
            if (mainVm.IsExamModeActive)
            {
                // Cegah penutupan aplikasi langsung saat ujian aktif tanpa otorisasi pengawas
                e.Cancel = true;
                _ = mainVm.ExamVM.OnRequestExitExamAsync();
            }
            else
            {
                // Saat berada di beranda/halaman lain, wajib otorisasi password keluar
                e.Cancel = true;
                mainVm.ExitAppCommand.Execute(null);
            }
        }
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (DataContext is MainViewModel mainVm)
        {
            if (mainVm.IsExamModeActive)
            {
                // Cegah F11 mengubah mode layar secara tidak sah
                if (e.Key == Key.F11)
                {
                    e.Handled = true;
                }

                // Tangkap Ctrl + Alt + F4 di level WPF preview jika hook dilewati
                if (e.Key == Key.System && e.SystemKey == Key.F4)
                {
                    e.Handled = true;
                    if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control &&
                        (Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
                    {
                        _ = mainVm.ExamVM.OnRequestExitExamAsync();
                    }
                }
            }
            else
            {
                // Tangkap Ctrl + Alt + F4 juga di level beranda/pengaturan
                if (e.Key == Key.System && e.SystemKey == Key.F4)
                {
                    if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control &&
                        (Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
                    {
                        e.Handled = true;
                        mainVm.ExitAppCommand.Execute(null);
                    }
                }
            }
        }
    }
}
