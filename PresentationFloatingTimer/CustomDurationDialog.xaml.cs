using System.Windows;
using System.Windows.Input;

namespace PresentationFloatingTimer;

public partial class CustomDurationDialog : Window
{
    public CustomDurationDialog(TimeSpan currentDuration)
    {
        InitializeComponent();

        HoursTextBox.Text = ((int)currentDuration.TotalHours).ToString();
        MinutesTextBox.Text = currentDuration.Minutes.ToString();
        SecondsTextBox.Text = currentDuration.Seconds.ToString();

        HoursTextBox.SelectAll();
        HoursTextBox.Focus();
    }

    public TimeSpan SelectedDuration { get; private set; }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        Confirm();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void DurationTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Confirm();
            e.Handled = true;
        }
    }

    private void DurationTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void Confirm()
    {
        if (!TryReadNonNegative(HoursTextBox.Text, out int hours)
            || !TryReadNonNegative(MinutesTextBox.Text, out int minutes)
            || !TryReadNonNegative(SecondsTextBox.Text, out int seconds))
        {
            ErrorText.Text = "请输入非负整数。";
            return;
        }

        if (minutes > 59 || seconds > 59)
        {
            ErrorText.Text = "分钟和秒数必须在 0 到 59 之间。";
            return;
        }

        if (hours > 99)
        {
            ErrorText.Text = "小时数不能超过 99。";
            return;
        }

        TimeSpan duration = new(hours, minutes, seconds);
        if (duration <= TimeSpan.Zero)
        {
            ErrorText.Text = "倒计时时长必须大于 0 秒。";
            return;
        }

        SelectedDuration = duration;
        DialogResult = true;
    }

    private static bool TryReadNonNegative(string text, out int value)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = 0;
            return true;
        }

        return int.TryParse(text, out value) && value >= 0;
    }
}
