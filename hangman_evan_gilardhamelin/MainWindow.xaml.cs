using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace hangman_evan_gilardhamelin
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer timer;
        private int remainingSeconds = 15;
        private int lives = 5;

        public MainWindow()
        {
            InitializeComponent();
            UpdateLivesDisplay();

            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;
            TimerTextBlock.Text = $"Temps : {TimeSpan.FromSeconds(remainingSeconds):mm\\:ss}";

            if (remainingSeconds <= 0)
            {
                timer.Stop();
            }
        }

        private void UpdateLivesDisplay()
        {
            LivesTextBlock.Text = $"Vies : {lives}";
        }

        private void LoseLife()
        {
            if (lives > 0)
            {
                lives--;
                UpdateLivesDisplay();
            }
        }
    }
}
