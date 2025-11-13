using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Laba15_dz
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private int ostalos;
        private int nachalo;
        private bool started = false;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            ResetTimer();
        }

        private void InitializeTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ostalos--;

            if (ostalos <= 0)
            {
                timer.Stop();
                started = false;
                StartButton.Content = "Старт";
                TimeDisplay.Text = "00:00";
                TimeDisplay.Foreground = System.Windows.Media.Brushes.Red;

                
                MessageBox.Show("время вышло!", "Focus Timer",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                TimeDisplay.Foreground = System.Windows.Media.Brushes.Green;
                ResetTimer();
            }
            else
            {
                Updatedtime();
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!started)
            {
                
                timer.Start();
                started = true;
                StartButton.Content = "Стоп";
                DurationComboBox.IsEnabled = false;
            }
            else
            {
                
                timer.Stop();
                started = false;
                StartButton.Content = "Газ";
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            started = false;
            StartButton.Content = "Стартуем";
            DurationComboBox.IsEnabled = true;
            ResetTimer();
        }

        private void DurationBox(object sender, SelectionChangedEventArgs e)
        {
            if (DurationComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                if (int.TryParse(selectedItem.Content.ToString(), out int minutes))
                {
                    nachalo = minutes * 60;
                    ResetTimer();
                }
            }
        }

        private void ResetTimer()
        {
            ostalos = nachalo;
            Updatedtime();
            TimeDisplay.Foreground = System.Windows.Media.Brushes.Green;
        }

        private void Updatedtime()
        {
            int minutes = ostalos / 60;
            int seconds = ostalos % 60;
            TimeDisplay.Text = $"{minutes:D2}:{seconds:D2}";
        }
    }
}