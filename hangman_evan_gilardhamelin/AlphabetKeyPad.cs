using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace hangman_evan_gilardhamelin
{
    public class AlphabetKeyPad : Grid
    {
        public event RoutedEventHandler LetterSelected;

        public AlphabetKeyPad()
        {
            CreateLayout();
            CreateButtons();
        }

        private void CreateLayout()
        {
            RowDefinitions.Add(new RowDefinition
            {
                Height = new GridLength(1, GridUnitType.Star)
            });
            RowDefinitions.Add(new RowDefinition
            {
                Height = new GridLength(1, GridUnitType.Star)
            });

            for (int column = 0; column < 13; column++)
            {
                ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(1, GridUnitType.Star)
                });
            }
        }

        private void CreateButtons()
        {
            var borderStyle = new Style(typeof(Border));
            borderStyle.Setters.Add(new Setter(Border.CornerRadiusProperty, new CornerRadius(10)));

            var buttonStyle = new Style(typeof(Button));
            buttonStyle.Setters.Add(new Setter(Button.MarginProperty, new Thickness(0)));
            buttonStyle.Setters.Add(new Setter(Control.BackgroundProperty, Brushes.Black));
            buttonStyle.Setters.Add(new Setter(Control.FontSizeProperty, 20.0));
            buttonStyle.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.White));
            buttonStyle.Resources.Add(typeof(Border), borderStyle);

            for (char letter = 'A'; letter <= 'Z'; letter++)
            {
                int index = letter - 'A';
                var button = new Button
                {
                    Content = letter.ToString(),
                    Style = buttonStyle
                };

                button.Click += Button_Click;
                SetRow(button, index / 13);
                SetColumn(button, index % 13);
                Children.Add(button);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                button.IsEnabled = false;
                LetterSelected?.Invoke(button, e);
            }
        }
    }
}
