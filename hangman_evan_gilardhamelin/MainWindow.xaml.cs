using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace hangman_evan_gilardhamelin
{
    public partial class MainWindow : Window
    {
        private const int StartingLives = 5;
        private const int StartingSeconds = 15;
        private readonly DispatcherTimer timer;
        private readonly Random random = new Random();
        private readonly string[] words =
        {
            "ARBRE", "AVION", "BALLE", "BANDE", "BLANC", "BRUIT", "CANAL", "CANOE",
            "CARTE", "CEDRE", "CHIEN", "CHOSE", "COEUR", "DANSE", "DENTS", "DROIT",
            "ECOLE", "FEMME", "FLEUR", "FRUIT", "GARDE", "GRAIN", "GRAND", "GRAVE",
            "HERBE", "HOTEL", "IMAGE", "JAUNE", "JOUER", "LARME", "LARGE", "LIVRE",
            "MERCI", "METRO", "MONDE", "MORTE", "NEIGE", "NOIRE", "NUAGE", "OCEAN",
            "ORAGE", "ORDRE", "PASSE", "PIANO", "PIEDS", "PISTE", "PLAGE", "POIRE",
            "POMME", "PORTE", "RADIO", "REINE", "ROUGE", "SABLE", "SALON", "SAPIN",
            "SAUCE", "SAVON", "SPORT", "TABLE", "TARTE", "TERRE", "TIGRE", "TOMBE",
            "TRAIN", "VACHE", "VALSE", "VERRE", "VILLE", "VIVRE"
        };
        private readonly TextBlock[] wordLetters;
        private string currentWord;
        private int remainingSeconds = StartingSeconds;
        private int lives = StartingLives;
        private bool gameOver;

        public MainWindow()
        {
            InitializeComponent();

            wordLetters = new[] { WordLetter1, WordLetter2, WordLetter3, WordLetter4, WordLetter5 };
            currentWord = words[random.Next(words.Length)];

            UpdateLivesDisplay();
            UpdateTimerDisplay();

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
            UpdateTimerDisplay();

            if (remainingSeconds <= 0)
            {
                LoseLife();
                if (!gameOver)
                {
                    ResetTimer();
                }
            }
        }

        private void LetterButton_Click(object sender, RoutedEventArgs e)
        {
            if (gameOver || !(sender is Button button) || !(button.Content is string letterText))
            {
                return;
            }

            button.IsEnabled = false;
            char letter = letterText[0];
            bool correctGuess = false;

            for (int index = 0; index < currentWord.Length; index++)
            {
                if (currentWord[index] == letter)
                {
                    wordLetters[index].Text = letter.ToString();
                    correctGuess = true;
                }
            }

            if (!correctGuess)
            {
                LoseLife();
                return;
            }

            ResetTimer();

            if (wordLetters.All(textBlock => textBlock.Text != "_"))
            {
                EndGame(true);
            }
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            gameOver = false;
            currentWord = words[random.Next(words.Length)];
            lives = StartingLives;
            remainingSeconds = StartingSeconds;

            foreach (TextBlock letter in wordLetters)
            {
                letter.Text = "_";
            }

            foreach (Button button in grid_KeyPad.Children.OfType<Button>())
            {
                button.IsEnabled = true;
            }

            GameStatusTextBlock.Text = string.Empty;
            UpdateLivesDisplay();
            UpdateTimerDisplay();
            timer.Start();
        }

        private void QuitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void UpdateLivesDisplay()
        {
            LivesTextBlock.Text = $"Vies : {lives}";
        }

        private void UpdateTimerDisplay()
        {
            TimerTextBlock.Text = $"Temps : {TimeSpan.FromSeconds(remainingSeconds):mm\\:ss}";
        }

        private void ResetTimer()
        {
            remainingSeconds = StartingSeconds;
            UpdateTimerDisplay();
        }

        private void LoseLife()
        {
            if (gameOver)
            {
                return;
            }

            lives--;
            UpdateLivesDisplay();

            if (lives <= 0)
            {
                EndGame(false);
            }
        }

        private void EndGame(bool won)
        {
            gameOver = true;
            timer.Stop();
            GameStatusTextBlock.Text = won ? "Bravo, vous avez trouvé le mot L'ange est sauvé !" : $"Perdu ! Le mot était {currentWord} l'ange est déchus.";

            foreach (Button button in grid_KeyPad.Children.OfType<Button>())
            {
                button.IsEnabled = false;
            }
        }
    }
}
