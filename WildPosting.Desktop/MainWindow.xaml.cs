using System.Windows;

namespace WildPosting.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        var cityCode = CityCodeTextBox.Text?.Trim();
        var selectedDate = DatePickerControl.SelectedDate;

        if (string.IsNullOrEmpty(cityCode))
        {
            MessageBox.Show("Please enter a city code.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (selectedDate == null)
        {
            MessageBox.Show("Please select a date.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Enable progress panel and disable start button
        StartButton.IsEnabled = false;
        ProgressPanel.IsEnabled = true;

        // Parse date to MM-dd-yyyy format
        var dateStr = selectedDate.Value.ToString("MM-dd-yyyy");

        // TODO: Implement the full sorting pipeline
        // 1. Filter Master rows
        // 2. Write dated sheet
        // 3. Load anchors
        // 4. Sort photos

        StatusMessage.Text = $"Starting sort for {cityCode} on {dateStr}...";

        // For now, just show a placeholder message
        MessageBox.Show($"Pipeline would run for City: {cityCode}, Date: {dateStr}\n\nCore logic not yet implemented.", 
                        "Placeholder", MessageBoxButton.OK, MessageBoxImage.Information);

        StartButton.IsEnabled = true;
        ProgressPanel.IsEnabled = false;
        StatusMessage.Text = "";
    }
}
