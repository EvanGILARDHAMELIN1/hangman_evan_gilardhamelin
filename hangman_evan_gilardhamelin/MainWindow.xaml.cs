using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Windows.Threading;

namespace hangman_evan_gilardhamelin
{
    public partial class MainWindow : Window
    {
        private const int StartingLives = 5;
        private const int NormalSeconds = 20;

        // Remplace les noms de fichiers ci-dessous par tes propres images.
        // L'index correspond au nombre de vies restantes.
        private static readonly string[] BackgroundImagePaths =
        {
            "Resources/Background/Angel_1.png",
            "Resources/Background/Angel_2.png",
            "Resources/Background/Angel_3.png",
            "Resources/Background/Angel_4.png",
            "Resources/Background/Angel_5 .png"
        };

        // Rotation indépendante de chaque image, dans le même ordre que BackgroundImagePaths.
        private static readonly double[] BackgroundRotationAngles =
        {
            90, // Angel_1.png
            90, // Angel_2.png
            90, // Angel_3.png
            90, // Angel_4.png
            90  // Angel_5 .png
        };

        private readonly DispatcherTimer timer;
        private readonly MediaPlayer backgroundMusic = new MediaPlayer();
        private readonly Random random = new Random();
        private readonly string[] words;
        private readonly List<TextBlock> wordLetters = new List<TextBlock>();
        private string currentWord;
        private int selectedLevelSeconds = NormalSeconds;
        private int remainingSeconds = NormalSeconds;
        private int lives = StartingLives;
        private bool gameOver;
        private bool isInitialized;

        public MainWindow()
        {
            InitializeComponent();
            isInitialized = true;

            backgroundMusic.MediaOpened += BackgroundMusic_MediaOpened;
            backgroundMusic.MediaEnded += BackgroundMusic_MediaEnded;
            OpenBackgroundMusic();

            words = LoadWordsFromFile();
            currentWord = words[random.Next(words.Length)];
            CreateWordDisplay();

            UpdateLivesDisplay();
            UpdateBackgroundImage();
            UpdateTimerDisplay();

            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void OpenBackgroundMusic()
        {
            const string musicFileName = "Devils Never Cry (Power Glove Lullaby Mix).mp3";
            string directory = AppDomain.CurrentDomain.BaseDirectory;

            for (int attempt = 0; attempt < 5 && directory != null; attempt++)
            {
                string musicPath = Path.Combine(directory, "Resources", musicFileName);

                if (File.Exists(musicPath))
                {
                    backgroundMusic.Open(new Uri(musicPath, UriKind.Absolute));
                    return;
                }

                DirectoryInfo parent = Directory.GetParent(directory);
                directory = parent == null ? null : parent.FullName;
            }

            backgroundMusic.Open(new Uri(
                "pack://application:,,,/hangman_evan_gilardhamelin;component/Resources/Devils%20Never%20Cry%20%28Power%20Glove%20Lullaby%20Mix%29.mp3",
                UriKind.Absolute));
        }

        private static string[] LoadWordsFromFile()
        {
            Uri resourceUri = new Uri(
                "pack://application:,,,/hangman_evan_gilardhamelin;component/Resources/words.txt",
                UriKind.Absolute);
            System.Windows.Resources.StreamResourceInfo resource =
                Application.GetResourceStream(resourceUri);

            if (resource == null || resource.Stream == null)
            {
                throw new FileNotFoundException(
                    "La ressource Resources/words.txt est introuvable dans le projet.");
            }

            using (resource.Stream)
            using (StreamReader reader = new StreamReader(resource.Stream))
            {
                string[] fileWords = reader.ReadToEnd()
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(word => word.Trim().ToUpperInvariant())
                    .Where(word => !string.IsNullOrWhiteSpace(word)
                        && word.All(char.IsLetter))
                    .Distinct()
                    .ToArray();

                if (fileWords.Length == 0)
                {
                    throw new InvalidOperationException(
                        "La ressource Resources/words.txt ne contient aucun mot valide.");
                }

                return fileWords;
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!isInitialized || gameOver)
            {
                return;
            }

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
            remainingSeconds = selectedLevelSeconds;
            CreateWordDisplay();

            SetKeyboardEnabled(true);

            GameStatusTextBlock.Text = string.Empty;
            UpdateLivesDisplay();
            UpdateBackgroundImage();
            UpdateTimerDisplay();
            timer.Start();
        }

        private void CreateWordDisplay()
        {
            wordLetters.Clear();
            WordDisplayStackPanel.Children.Clear();

            foreach (char character in currentWord)
            {
                TextBlock letter = new TextBlock
                {
                    Text = "_",
                    FontSize = currentWord.Length > 8 ? 26 : 35,
                    Foreground = System.Windows.Media.Brushes.White,
                    Margin = new Thickness(8, 0, 8, 0),
                    MinWidth = 22,
                    TextAlignment = TextAlignment.Center
                };

                wordLetters.Add(letter);
                WordDisplayStackPanel.Children.Add(letter);
            }
        }

        private void LevelComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(LevelComboBox.SelectedItem is ComboBoxItem selectedItem)
                || !int.TryParse(selectedItem.Tag?.ToString(), out int levelSeconds))
            {
                return;
            }

            selectedLevelSeconds = levelSeconds;

            if (isInitialized && !gameOver)
            {
                ResetTimer();
            }
        }

        private void QuitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BackgroundMusic_MediaEnded(object sender, EventArgs e)
        {
            backgroundMusic.Position = TimeSpan.Zero;
            backgroundMusic.Play();
        }

        private void BackgroundMusic_MediaOpened(object sender, EventArgs e)
        {
            backgroundMusic.Play();
        }

        private void UpdateLivesDisplay()
        {
            if (LivesTextBlock != null)
            {
                LivesTextBlock.Text = $"Vies : {lives}";
            }
        }

        private void UpdateTimerDisplay()
        {
            if (TimerTextBlock != null)
            {
                TimerTextBlock.Text = $"Temps : {TimeSpan.FromSeconds(Math.Max(0, remainingSeconds)):mm\\:ss}";
            }
        }

        private void ResetTimer()
        {
            remainingSeconds = selectedLevelSeconds;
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
            UpdateBackgroundImage();

            if (lives <= 0)
            {
                EndGame(false);
            }
        }

        private void UpdateBackgroundImage()
        {
            if (BackgroundImageBrush == null)
            {
                return;
            }

            int imageIndex = Math.Max(0, Math.Min(
                StartingLives - lives,
                BackgroundImagePaths.Length - 1));
            string imagePath = BackgroundImagePaths[imageIndex];
            Uri imageUri = new Uri(
                "pack://application:,,,/hangman_evan_gilardhamelin;component/" + imagePath,
                UriKind.Absolute);

            try
            {
                BackgroundImageBrush.ImageSource = new BitmapImage(imageUri);
                BackgroundImageBrush.RelativeTransform = new RotateTransform(
                    BackgroundRotationAngles[imageIndex],
                    0.5,
                    0.5);
            }
            catch (Exception)
            {
                // L'image sera simplement conservée si le fichier n'est pas encore ajouté.
            }
        }

        private void EndGame(bool won)
        {
            gameOver = true;
            timer.Stop();
            GameStatusTextBlock.Text = won ? "Bravo, vous avez trouvé le mot L'ange est sauvé !" : $"Perdu ! Le mot était {currentWord} l'ange est déchus.";

            SetKeyboardEnabled(false);
        }

        private void SetKeyboardEnabled(bool enabled)
        {
            foreach (Button button in grid_KeyPad.Children.OfType<Button>())
            {
                button.IsEnabled = enabled;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            timer.Stop();
            backgroundMusic.Stop();
            backgroundMusic.Close();
            base.OnClosed(e);
        }
    }
}
