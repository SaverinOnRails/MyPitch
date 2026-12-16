using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace MyPitch.Views;

public partial class MainContent : UserControl
{
    private const double NarrowBreakpoint = 600;
    private const double SheetHeightRatio = 0.7;

    private TopLevel? _topLevel;
    private bool _isCardExpanded;

    public MainContent()
    {
        InitializeComponent();
        LayoutMain.SizeChanged += (_, e) => UpdateSheetHeight(e.NewSize.Height);
    }

    private bool IsNarrow => LayoutMain.Bounds.Width <= NarrowBreakpoint;

    private bool IsCardExpanded
    {
        get => _isCardExpanded;
        set
        {
            _isCardExpanded = value;
            Card.Classes.Set("expanded", value);
            Scrim.Classes.Set("expanded", value);
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _topLevel = TopLevel.GetTopLevel(this);
        if (_topLevel is null) return;

        _topLevel.BackRequested += OnBackRequested;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        if (_topLevel is not null) _topLevel.BackRequested -= OnBackRequested;
        _topLevel = null;
    }


    private void UpdateSheetHeight(double availableHeight) =>
        Resources["SheetBodyMaxHeight"] = System.Math.Max(0, availableHeight * SheetHeightRatio);

    private void OnBackRequested(object? sender, RoutedEventArgs e)
    {
        if (IsNarrow && IsCardExpanded)
        {
            IsCardExpanded = false;
            e.Handled = true;
        }
    }

    private void NarrowLayoutCardResizer_Click(object? sender, RoutedEventArgs e) => IsCardExpanded = !IsCardExpanded;

    private void Scrim_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        IsCardExpanded = false;
        e.Handled = true;
    }
}
