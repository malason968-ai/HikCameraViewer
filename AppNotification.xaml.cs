using System.Diagnostics;
using System.IO;

namespace HandyControlDemo.UserControl;

public partial class AppNotification
{
    //所在目录
    public string FilePath { get; set; }
    public AppNotification()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        Process.Start("explorer.exe", FilePath);
    }
}
