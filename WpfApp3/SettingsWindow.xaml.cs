using System;
using System.Windows;
using Microsoft.Win32;

namespace WpfApp3
{
    public partial class SettingsWindow : Window
    {
        public bool TrackKeyboard { get; private set; }
        public bool TrackProcesses { get; private set; }
        public string LogPath { get; private set; }
        public bool ModerWords { get; private set; }
        public bool ModerApps { get; private set; }
        public string[] BadWords { get; private set; }
        public string[] BadApps { get; private set; }

        public SettingsWindow(bool keyboard, bool processes, string path, bool moderWords, bool moderApps, string[] badWords, string[] badApps)
        {
            InitializeComponent();

            chkKeyboard.IsChecked = keyboard;
            chkProcesses.IsChecked = processes;
            txtPath.Text = path;
            chkModerWords.IsChecked = moderWords;
            chkModerApps.IsChecked = moderApps;
            txtBadWords.Text = string.Join("\r\n", badWords);
            txtBadApps.Text = string.Join("\r\n", badApps);
        }

        private void SelectPath(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            if (dlg.ShowDialog() == true)
            {
                txtPath.Text = dlg.FileName;
            }
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            TrackKeyboard = chkKeyboard.IsChecked == true;
            TrackProcesses = chkProcesses.IsChecked == true;
            LogPath = txtPath.Text;
            ModerWords = chkModerWords.IsChecked == true;
            ModerApps = chkModerApps.IsChecked == true;
            BadWords = txtBadWords.Text.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            BadApps = txtBadApps.Text.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            DialogResult = true;
            Close();
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}