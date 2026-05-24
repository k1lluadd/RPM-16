using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace RPM_16
{
    public partial class Task2Window : Window
    {
        private int _clickCount = 0;
        private Random _random = new Random();

        public Task2Window() => InitializeComponent();

        private void BtnRunaway_MouseEnter(object sender, MouseEventArgs e)
        {
            double w = MainGrid.ActualWidth;
            double h = MainGrid.ActualHeight;
            double bw = btnRunaway.ActualWidth;
            double bh = btnRunaway.ActualHeight;

            double newX = _random.Next(50, (int)(w - bw - 50));
            double newY = _random.Next(100, (int)(h - bh - 50));

            var translate = new TranslateTransform();
            btnRunaway.RenderTransform = translate;
            var animX = new DoubleAnimation(newX, TimeSpan.FromMilliseconds(800))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            var animY = new DoubleAnimation(newY, TimeSpan.FromMilliseconds(800))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            translate.BeginAnimation(TranslateTransform.XProperty, animX);
            translate.BeginAnimation(TranslateTransform.YProperty, animY);
        }

        private void BtnRunaway_Click(object sender, RoutedEventArgs e)
        {
            }
        }
    }
