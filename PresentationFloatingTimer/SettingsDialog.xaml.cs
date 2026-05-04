using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PresentationFloatingTimer;

public partial class SettingsDialog : Window
{
    private bool _isReady;

    public SettingsDialog(double transparency, Color textColor, int warningSeconds, double windowWidth, double windowHeight)
    {
        InitializeComponent();

        TransparencySlider.Value = Math.Clamp(transparency * 100, 0, 100);
        RedSlider.Value = textColor.R;
        GreenSlider.Value = textColor.G;
        BlueSlider.Value = textColor.B;
        WarningSlider.Value = Math.Clamp(warningSeconds, 0, 300);
        WidthSlider.Value = Math.Clamp(windowWidth, 160, 520);
        HeightSlider.Value = Math.Clamp(windowHeight, 70, 240);

        _isReady = true;
        RefreshPreview();
    }

    public double SelectedTransparency { get; private set; }

    public Color SelectedTextColor { get; private set; }

    public int SelectedWarningSeconds { get; private set; }

    public double SelectedWindowWidth { get; private set; }

    public double SelectedWindowHeight { get; private set; }

    private void SettingsSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!_isReady)
        {
            return;
        }

        RefreshPreview();
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        SelectedTransparency = TransparencySlider.Value / 100;
        SelectedTextColor = GetSelectedColor();
        SelectedWarningSeconds = (int)Math.Round(WarningSlider.Value);
        SelectedWindowWidth = WidthSlider.Value;
        SelectedWindowHeight = HeightSlider.Value;
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void RefreshPreview()
    {
        if (!_isReady
            || OpacityValueText is null
            || RedValueText is null
            || GreenValueText is null
            || BlueValueText is null
            || WarningValueText is null
            || WidthValueText is null
            || HeightValueText is null
            || ColorPreview is null)
        {
            return;
        }

        Color color = GetSelectedColor();
        int warningSeconds = (int)Math.Round(WarningSlider.Value);

        OpacityValueText.Text = $"透明度：{TransparencySlider.Value:0}%";
        RedValueText.Text = color.R.ToString();
        GreenValueText.Text = color.G.ToString();
        BlueValueText.Text = color.B.ToString();
        WarningValueText.Text = $"提前变红：{warningSeconds} 秒";
        WidthValueText.Text = $"{WidthSlider.Value:0}px";
        HeightValueText.Text = $"{HeightSlider.Value:0}px";
        ColorPreview.Background = new SolidColorBrush(color);
    }

    private Color GetSelectedColor()
    {
        return Color.FromRgb(
            (byte)Math.Round(RedSlider.Value),
            (byte)Math.Round(GreenSlider.Value),
            (byte)Math.Round(BlueSlider.Value));
    }
}
