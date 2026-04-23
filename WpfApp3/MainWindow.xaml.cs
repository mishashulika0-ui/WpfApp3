using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        private MonitoringService? monitor;
        private bool trackKeyboard = true;
        private bool trackProcesses = true;
        private string logPath = "log.txt";
        private bool moderWords = false;
        private bool moderApps = false;
        private string[] badWords = new string[0];
        private string[] badApps = new string[0];

        public MainWindow()
        {
            InitializeComponent();
            this.Closing += (s, e) => { monitor?.Stop(); };
        }

        private void SettingsClick(object sender, RoutedEventArgs e)
        {
            SettingsWindow settings = new SettingsWindow(trackKeyboard, trackProcesses, logPath, moderWords, moderApps, badWords, badApps);
            if (settings.ShowDialog() == true)
            {
                trackKeyboard = settings.TrackKeyboard;
                trackProcesses = settings.TrackProcesses;
                logPath = settings.LogPath;
                moderWords = settings.ModerWords;
                moderApps = settings.ModerApps;
                badWords = settings.BadWords;
                badApps = settings.BadApps;
            }
        }

        private void StartClick(object sender, RoutedEventArgs e)
        {
            if (monitor == null)
            {
                monitor = new MonitoringService(trackKeyboard, trackProcesses, logPath, moderWords, moderApps, badWords, badApps);
                monitor.Start();
                Status.Text = "Працює";
                (sender as Button).Content = "Стоп";
            }
            else
            {
                monitor.Stop();
                monitor = null;
                Status.Text = "Зупинено";
                (sender as Button).Content = "Старт";
            }
        }

        private void ReportClick(object sender, RoutedEventArgs e)
        {
            string report = "";

            if (File.Exists(logPath))
                report += "ЛОГ КЛАВІШ ТА ПРОГРАМ:\r\n" + File.ReadAllText(logPath) + "\r\n\r\n";

            if (File.Exists("bad_words_report.txt"))
                report += "ЗАБОРОНЕНІ СЛОВА:\r\n" + File.ReadAllText("bad_words_report.txt") + "\r\n\r\n";

            if (File.Exists("bad_apps_report.txt"))
                report += "ЗАБОРОНЕНІ ПРОГРАМИ:\r\n" + File.ReadAllText("bad_apps_report.txt");

            if (string.IsNullOrWhiteSpace(report))
                report = "Немає даних";

            MessageBox.Show(report, "Звіт");
        }
    }
}