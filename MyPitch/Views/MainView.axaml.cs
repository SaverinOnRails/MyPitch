using Avalonia;
using Avalonia.Controls;
using MyPitch.Controls;
using MyPitch.ViewModels;
namespace MyPitch.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        var insetsmanager = TopLevel.GetTopLevel(this)?.InsetsManager;
        (DataContext as MainViewModel)._dialogHost = this.DialogHost; //this is the easiest way, sue me
        if (insetsmanager is not null && System.OperatingSystem.IsAndroid())
        {
            insetsmanager.DisplayEdgeToEdgePreference = true;
        }
        base.OnAttachedToVisualTree(e);
    }
}
