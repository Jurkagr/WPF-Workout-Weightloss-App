using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private Random random = new Random();
        private double canvasWidth = 0;
        private double canvasHeight = 0;

        private List<Image> movingImages = new List<Image>();

        public MainWindow()
        {
            InitializeComponent();
            StartRGBAnimation();


            var backgroundAnimation = (Storyboard)this.Resources["BackgroundAnimation"];
            backgroundAnimation.Begin();


            Button StartButton = new Button
            {
                Width = 300,
                Height = 200,
                FontSize = 96,
                Background = Brushes.Transparent,
                BorderBrush = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = Brushes.Black,
                Cursor = Cursors.Hand
            };
            StartButton.Click += Button_Click;


            StartButton.Content = new TextBlock
            {
                Text = "Start",
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center
            };

            StartButton.MouseEnter += (s, e) =>
            {
                StartButton.Background = Brushes.Green;
                StartButton.Foreground = Brushes.White;
            };

            StartButton.MouseLeave += (s, e) =>
            {
                StartButton.Background = Brushes.Transparent;
                StartButton.Foreground = Brushes.Black;
            };

            // ControlTemplate prieks pogas


            ControlTemplate template = new ControlTemplate(typeof(Button));

            FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.BackgroundProperty, Brushes.Red);
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(100));
            borderFactory.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            borderFactory.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));

            FrameworkElementFactory contentPresenterFactory = new FrameworkElementFactory(typeof(ContentPresenter));
            contentPresenterFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            contentPresenterFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);

            borderFactory.AppendChild(contentPresenterFactory);
            template.VisualTree = borderFactory;

            StartButton.Template = template;

          

            Border border = new Border
            {
                Background = Brushes.Red,
                Width = 300,
                Height = 200,
                CornerRadius = new CornerRadius(100),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Child = StartButton 
            };

            Grid.SetRow(border, 1);
            mainGrid.Children.Add(border); 

            // Initialize timer


            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += Timer_Tick;




            this.Loaded += (s, e) =>
            {
                canvasWidth = BackgroundCanvas.ActualWidth;
                canvasHeight = BackgroundCanvas.ActualHeight;

                CreateImages(15);

                timer.Start();
            };
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            foreach (var img in movingImages)
            {
                MoveImage(img);
            }

            if (random.Next(0, 1) == 0)
            {
                CreateParticles(5); 
            }


        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
            OpenWindow1();
            CloseCurrentWindow();
        }

        public void OpenWindow1()
        {
            Window1 window1 = new Window1();
            window1.Show();
        }

        public void CloseCurrentWindow()
        {
            this.Close();
        }

        private void CreateImages(int numberOfImages)
        {
            for (int i = 0; i < numberOfImages; i++)
            {
                Image img = new Image
                {
                    Source = new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/img/biceps.png", UriKind.Absolute)),
                    Width = random.Next(50, 150),  
                    Height = random.Next(50, 150)  
                };

                double initialLeft = random.NextDouble() * (canvasWidth - img.Width);
                double initialTop = random.NextDouble() * (canvasHeight - img.Height);
                Canvas.SetLeft(img, initialLeft);
                Canvas.SetTop(img, initialTop);

                BackgroundCanvas.Children.Add(img);
                movingImages.Add(img);
            }
        }

        public void MoveImage(Image img)
        {
            double newLeft = random.NextDouble() * (canvasWidth - img.Width);
            double newTop = random.NextDouble() * (canvasHeight - img.Height);

            DoubleAnimation animX = new DoubleAnimation
            {
                To = newLeft,
                Duration = TimeSpan.FromSeconds(2) 
            };
            DoubleAnimation animY = new DoubleAnimation
            {
                To = newTop,
                Duration = TimeSpan.FromSeconds(2)
            };

            img.BeginAnimation(Canvas.LeftProperty, animX);
            img.BeginAnimation(Canvas.TopProperty, animY);
        }

        private void BackgroundCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            canvasHeight = e.NewSize.Height;
            canvasWidth = e.NewSize.Width;
        }


        private void CreateParticles(int numberOfParticles)
        {
            for (int i = 0; i < numberOfParticles; i++)
            {
                Ellipse particle = new Ellipse
                {
                    Width = random.Next(10, 20),
                    Height = random.Next(10, 20),
                    Fill = new SolidColorBrush(Color.FromArgb(255, (byte)random.Next(0, 255), (byte)random.Next(0, 255), (byte)random.Next(0, 255)))
                };

                double initialLeft = random.NextDouble() * (canvasWidth - particle.Width);
                double initialTop = random.NextDouble() * (canvasHeight - particle.Height);
                Canvas.SetLeft(particle, initialLeft);
                Canvas.SetTop(particle, initialTop);

                BackgroundCanvas.Children.Add(particle);

                DoubleAnimation animX = new DoubleAnimation
                {
                    To = random.NextDouble() * (canvasWidth - particle.Width),
                    Duration = TimeSpan.FromSeconds(1)
                };
                DoubleAnimation animY = new DoubleAnimation
                {
                    To = random.NextDouble() * (canvasHeight - particle.Height),
                    Duration = TimeSpan.FromSeconds(1)
                };
                animX.Completed += (sender, e) => BackgroundCanvas.Children.Remove(particle); 

                particle.BeginAnimation(Canvas.LeftProperty, animX);
                particle.BeginAnimation(Canvas.TopProperty, animY);
            }
        }


        // Text animation


        private void StartRGBAnimation()
        {

            var redAnimation = new ColorAnimation
            {
                From = Colors.Red,
                To = Colors.Green,
                Duration = TimeSpan.FromSeconds(2),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            var greenAnimation = new ColorAnimation
            {
                From = Colors.Green,
                To = Colors.Blue,
                Duration = TimeSpan.FromSeconds(2),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            var blueAnimation = new ColorAnimation
            {
                From = Colors.Blue,
                To = Colors.Red,
                Duration = TimeSpan.FromSeconds(2),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            var glowingBrush = new SolidColorBrush(Colors.Red);
            animatedText.Foreground = glowingBrush;

            // Apply animations to the brush using Storyboard
            glowingBrush.BeginAnimation(SolidColorBrush.ColorProperty, redAnimation);
            glowingBrush.BeginAnimation(SolidColorBrush.ColorProperty, greenAnimation);
            glowingBrush.BeginAnimation(SolidColorBrush.ColorProperty, blueAnimation);
        }
    }








}

