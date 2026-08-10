using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
using System.Windows.Media.Effects;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Media;

namespace WpfApp1
{
    public partial class Window1 : Window
    {
        //sound for alarm
        private SoundPlayer timerSound = new SoundPlayer("alarm/Alarm sound effect.wav");



        //Timer
        private DispatcherTimer timer30 = new DispatcherTimer();
        private DispatcherTimer timer60 = new DispatcherTimer();
        private DispatcherTimer timer120 = new DispatcherTimer();


        private int time30 = 30;
        private int time60 = 60;
        private int time120 = 120;

        public ObservableCollection<Exercise> Exercises { get; set; }



        public Window1()
        {

            InitializeComponent();
            SetButtonStyle(btn1, Colors.DarkBlue, Colors.LightBlue, Colors.White, 10);
            SetButtonStyle(btn2, Colors.DarkBlue, Colors.LightBlue, Colors.White, 10);
            SetButtonStyle(btn3, Colors.DarkBlue, Colors.LightBlue, Colors.White, 10);
            SetButtonStyle(btn4, Colors.DarkBlue, Colors.LightBlue, Colors.White, 10);
            SetButtonStyle(btn5, Colors.DarkBlue, Colors.LightBlue, Colors.White, 10);



            window1.Background = new SolidColorBrush(Colors.LightGray);
            btnBorder.BorderThickness = new Thickness(5);
            btnBorder.BorderBrush = new SolidColorBrush(Colors.Orange);
            btnBorder.Padding = new Thickness(10);
            gWeightloss.Margin = new Thickness(0, 50, 0, 0);

            StyleWeightLossUI();
            StyleProfileUI();
            ApplyCardStyling();
            StyleInfoUI();
            StyleTimers();


            //time and date menu

            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);  
            timer.Tick += UpdateDateTime;
            timer.Start();

            UpdateDateTime(null, null);


            //intervals for timer

            timer30.Interval = TimeSpan.FromSeconds(1);
            timer30.Tick += Timer30_Tick;

            timer60.Interval = TimeSpan.FromSeconds(1);
            timer60.Tick += Timer60_Tick;

            timer120.Interval = TimeSpan.FromSeconds(1);
            timer120.Tick += Timer120_Tick;








            //excersise list

            Exercises = new ObservableCollection<Exercise>
            {
                new Exercise
                {
                    Name = "Push-up",
                    Difficulty = "Medium",
                    Calories = 50,
                    MuscleGroups = "Chest, Shoulders, Triceps",
                    ExerciseImage = CreateImage("pack://application:,,,/img/pup.jpg")
                },
                new Exercise
                {
                    Name = "Squat",
                    Difficulty = "Easy",
                    Calories = 30,
                    MuscleGroups = "Legs, Glutes",
                    ExerciseImage = CreateImage("pack://application:,,,/img/Squat.jpg")
                },
                new Exercise
                {
                    Name = "Lunge",
                    Difficulty = "Medium",
                    Calories = 40,
                    MuscleGroups = "Legs, Glutes",
                    ExerciseImage = CreateImage("pack://application:,,,/img/Lunge.jpg")
                },
                new Exercise
                {
                    Name = "Plank",
                    Difficulty = "Hard",
                    Calories = 20,
                    MuscleGroups = "Core, Shoulders",
                    ExerciseImage = CreateImage("pack://application:,,,/img/Plank.jpg")
                },
                new Exercise
                {
                    Name = "Burpee",
                    Difficulty = "Hard",
                    Calories = 80,
                    MuscleGroups = "Full Body",
                    ExerciseImage = CreateImage("pack://application:,,,/img/Burpee.jpg")
                },
                new Exercise
                {
                    Name = "Deadlift",
                    Difficulty = "Hard",
                    Calories = 60,
                    MuscleGroups = "Back, Legs, Core",
                    ExerciseImage = CreateImage("pack://application:,,,/img/Deadlift.jpg")
                },
                new Exercise
                {
                    Name = "Jumping Jacks",
                    Difficulty = "Easy",
                    Calories = 25,
                    MuscleGroups = "Full Body",
                    ExerciseImage = CreateImage("pack://application:,,,/img/JJack.jpg")
                },
                new Exercise
                {
                    Name = "Mountain Climber",
                    Difficulty = "Medium",
                    Calories =45,
                    MuscleGroups = "Core, Shoulders, Legs",
                    ExerciseImage = CreateImage("pack://application:,,,/img/Mclimber.jpg")
                },
                new Exercise
                {
                    Name = "Tricep Dips",
                    Difficulty = "Medium",
                    Calories = 35,
                    MuscleGroups = "Triceps, Shoulders",
                    ExerciseImage = CreateImage("pack://application:,,,/img/TDips.jpg")
                },
                new Exercise
                {
                    Name = "Bicep Curl",
                    Difficulty = "Easy",
                    Calories = 30,
                    MuscleGroups = "Arms",
                    ExerciseImage = CreateImage("pack://application:,,,/img/bcurl.jpg")
                },
                new Exercise
                {
                    Name = "Sit-up",
                    Difficulty = "Medium",
                    Calories = 25,
                    MuscleGroups = "Core",
                    ExerciseImage = CreateImage("pack://application:,,,/img/Situp.jpg")
                },
                new Exercise
                {
                    Name = "Leg Raise",
                    Difficulty = "Medium",
                    Calories = 30,
                    MuscleGroups = "Core, Hip Flexors",
                    ExerciseImage = CreateImage("pack://application:,,,/img/LegRaise.jpg")
                },
                new Exercise
                {
                    Name = "Russian Twist",
                    Difficulty = "Medium",
                    Calories = 35,
                    MuscleGroups = "Core, Obliques",
                    ExerciseImage = CreateImage("pack://application:,,,/img/RussianTwist.jpg")
                },
                new Exercise
                {
                    Name = "Kettlebell Swing",
                    Difficulty = "Hard",
                    Calories = 70,
                    MuscleGroups = "Back, Legs, Core",
                    ExerciseImage = CreateImage("pack://application:,,,/img/KettlebellSwing.jpg")
                },
                new Exercise
                {
                    Name = "Hip Thrust",
                    Difficulty = "Hard",
                    Calories = 55,
                    MuscleGroups = "Glutes, Hamstrings",
                    ExerciseImage = CreateImage("pack://application:,,,/img/HipThrust.jpg")
                },
                new Exercise
                {
                    Name = "Box Jump",
                    Difficulty = "Hard",
                    Calories = 65,
                    MuscleGroups = "Legs, Core",
                    ExerciseImage = CreateImage("pack://application:,,,/img/BoxJump.jpg")
                },
                new Exercise
                {
                    Name = "Shoulder Press",
                    Difficulty = "Medium",
                    Calories = 40,
                    MuscleGroups = "Shoulders, Arms",
                    ExerciseImage = CreateImage("pack://application:,,,/img/ShoulderPress.jpg")
                },
                new Exercise
                {
                    Name = "Pull-up",
                    Difficulty = "Hard",
                    Calories = 50,
                    MuscleGroups = "Back, Biceps",
                    ExerciseImage = CreateImage("pack://application:,,,/img/Pullup.jpg")
                },
                new Exercise
                {
                    Name = "Jump Rope",
                    Difficulty = "Medium",
                    Calories = 60,
                    MuscleGroups = "Full Body",
                    ExerciseImage = CreateImage("pack://application:,,,/img/JumpRope.jpg")
                },
                new Exercise
                {
                    Name = "Chest Press",
                    Difficulty = "Hard",
                    Calories = 50,
                    MuscleGroups = "Chest, Shoulders, Triceps",
                    ExerciseImage = CreateImage("pack://application:,,,/img/ChestPress.jpg")
                }





            };


            this.DataContext = this;








        }


        //GENERAL UI KODS
        private void btn4_Click(object sender, RoutedEventArgs e)
        {
            HideElements(new List<UIElement> { gWeightlossBorder, gExerciseBorder, gWorkoutBorder, gExerciseSelectionBorder, infoBorder, infoBorderWL, infoBorderGeneral, infoBorderEX, infoBorderTimer });
            ToggleVisibility(spProfileBorder);
            spComboBox.Width = this.ActualWidth * 0.2;
            spComboBox.HorizontalAlignment = HorizontalAlignment.Center;
        }
        private void btn3_Click(object sender, RoutedEventArgs e)
        {
            HideElements(new List<UIElement> { spProfileBorder, gExerciseBorder,gWorkoutBorder, gExerciseSelectionBorder, infoBorder,infoBorderWL, infoBorderGeneral, infoBorderEX, infoBorderTimer });
            ToggleVisibility(gWeightlossBorder);
            weightDisplay.Text = weightTB.Text;
        }
        private void btn2_Click(object sender, RoutedEventArgs e)
        {
            HideElements(new List<UIElement> { gWeightlossBorder, spProfileBorder,gWorkoutBorder,gExerciseSelectionBorder, infoBorder, infoBorderWL, infoBorderGeneral, infoBorderEX, infoBorderTimer });
            ToggleVisibility(gExerciseBorder);

        }

        private void btn1_Click(object sender, RoutedEventArgs e)
        {
            HideElements(new List<UIElement> { gWeightlossBorder, spProfileBorder,gExerciseBorder,infoBorder, infoBorderWL, infoBorderGeneral, infoBorderEX, infoBorderTimer });
            ToggleVisibility(gWorkoutBorder);
            ToggleVisibility(gExerciseSelectionBorder);

        }

        private void btn5_Click(object sender, RoutedEventArgs e)
        {
            ToggleVisibility(infoBorder);
            HideElements(new List<UIElement> { gWeightlossBorder, spProfileBorder, gExerciseBorder,gWeightlossBorder,gExerciseSelectionBorder,gWorkoutBorder, infoBorderWL,infoBorderGeneral,infoBorderEX, infoBorderTimer });

        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Jurijs Gromovs\nIT23077\nit23077@lbttu.lv", "Project Author", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SetButtonStyle(Button btn, Color backgroundColor, Color hoverColor, Color textColor, double cornerRadius)
        {
            btn.Background = new SolidColorBrush(backgroundColor);
            btn.Foreground = new SolidColorBrush(textColor);
            btn.BorderBrush = new SolidColorBrush(Colors.White);
            btn.BorderThickness = new Thickness(5);
            btn.FontSize = 30;

            btn.MouseEnter += (s, e) => { btn.Background = new SolidColorBrush(hoverColor); };
            btn.MouseLeave += (s, e) => { btn.Background = new SolidColorBrush(backgroundColor); };

            FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(cornerRadius));
            borderFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            borderFactory.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            borderFactory.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));

            FrameworkElementFactory contentPresenterFactory = new FrameworkElementFactory(typeof(ContentPresenter));
            contentPresenterFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            contentPresenterFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);

            borderFactory.AppendChild(contentPresenterFactory);

            btn.Template = new ControlTemplate(typeof(Button))
            {
                VisualTree = borderFactory
            };
        }

        public void ToggleVisibility(UIElement element)
        {
            element.Visibility = Visibility.Visible;
        }

        public void HideElements(IEnumerable<UIElement> elements)
        {
            foreach (var element in elements)
            {
                element.Visibility = Visibility.Collapsed;
            }
        }

        public void SetImgSource(Image img, string source)
        {
            img.Source = new BitmapImage(new Uri(source));
        }


        private void StyleTextBlock(TextBlock textBlock, int fontSize, Color color)
        {
            textBlock.FontSize = fontSize;
            textBlock.Foreground = new SolidColorBrush(color);
            textBlock.Padding = new Thickness(5);
        }

        private void StyleTextBox(TextBox textBox, int fontSize)
        {
            textBox.FontSize = fontSize;
            textBox.Padding = new Thickness(5);
            textBox.BorderBrush = new SolidColorBrush(Colors.DarkGray);
            textBox.BorderThickness = new Thickness(2);
        }

        private void StyleButton(Button btn, Color backgroundColor, Color textColor, int fontSize, double cornerRadius)
        {
            btn.Background = new SolidColorBrush(backgroundColor);
            btn.Foreground = new SolidColorBrush(textColor);
            btn.FontSize = fontSize;
            btn.BorderBrush = new SolidColorBrush(Colors.DarkGray);
            btn.BorderThickness = new Thickness(3);
            btn.Padding = new Thickness(10);
            btn.Margin = new Thickness(5);

            btn.MouseEnter += (s, e) => btn.Background = new SolidColorBrush(Colors.DarkOrange);
            btn.MouseLeave += (s, e) => btn.Background = new SolidColorBrush(backgroundColor);

            FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(cornerRadius));
            borderFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            borderFactory.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            borderFactory.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));

            FrameworkElementFactory contentPresenterFactory = new FrameworkElementFactory(typeof(ContentPresenter));
            contentPresenterFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            contentPresenterFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);

            borderFactory.AppendChild(contentPresenterFactory);

            btn.Template = new ControlTemplate(typeof(Button))
            {
                VisualTree = borderFactory
            };
        }
        private void StyleRadioButton(RadioButton radioButton, int fontSize)
        {
            radioButton.FontSize = fontSize;
            radioButton.Foreground = new SolidColorBrush(Colors.DarkSlateGray);
            radioButton.Padding = new Thickness(5);
        }

        private void StyleComboBox(ComboBox comboBox, int fontSize)
        {
            comboBox.FontSize = fontSize;
            comboBox.Padding = new Thickness(5);
            comboBox.BorderBrush = new SolidColorBrush(Colors.DarkGray);
            comboBox.BorderThickness = new Thickness(2);
        }













        //PROFILE UI










        private void spComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (spComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                switch (selectedItem.Tag)
                {
                    case "1":
                        SetImgSource(spImg, "pack://application:,,,/img/popeye.jpg");
                        break;

                    case "2":
                        SetImgSource(spImg, "pack://application:,,,/img/penguin.jpg");
                        break;

                    case "3":
                        SetImgSource(spImg, "pack://application:,,,/img/lebron.jpg");
                        break;
                    case "4":
                        SetImgSource(spImg, "pack://application:,,,/img/cow.jpg");
                        break;
                    case "5":
                        SetImgSource(spImg, "pack://application:,,,/img/rp.jpg");
                        break;


                }
            }
        }











        public void StyleProfileUI()
        {
            spProfile.Background = new SolidColorBrush(Colors.LightYellow);

            spImg.MaxWidth = 200;
            spImg.MaxHeight = 200;
            spImg.Stretch = Stretch.Fill;
            spImg.HorizontalAlignment = HorizontalAlignment.Center;
            spImg.StretchDirection = StretchDirection.Both;
            SetImgSource(spImg, "pack://application:,,,/img/empty.png");

            StyleTextBlock(tbGender, 20, Colors.DarkSlateGray);
            tbGender.Text = "Gender";
            tbGender.HorizontalAlignment = HorizontalAlignment.Center;
            StyleTextBlock(tbPicture, 20, Colors.DarkSlateGray);
            tbPicture.HorizontalAlignment = HorizontalAlignment.Center;
            tbPicture.Text = "Select Profile Picture";
            StyleTextBlock(tbHeight, 20, Colors.DarkSlateGray);
            tbHeight.Text = "Height(cm):";
            StyleTextBlock(tbWeight, 20, Colors.DarkSlateGray);
            tbWeight.Text = "Weight(kg)";
            StyleTextBlock(tbAge, 20, Colors.DarkSlateGray);
            tbAge.Text = "Age:";


            StyleRadioButton(rbMale, 20);
            StyleRadioButton(rbFemale, 20);

            StyleTextBox(weightTB, 20);
            StyleTextBox(heightTB, 20);
            StyleTextBox(ageTB, 20);
            weightTB.Width = 70;
            heightTB.Width = 70;
            ageTB.Width = 70;

            foreach (var child in spProfile.Children)
            {
                if (child is FrameworkElement element)
                {
                    element.Margin = new Thickness(5);
                    element.HorizontalAlignment = HorizontalAlignment.Left;
                }
            }
        }









        //EXCERSISE UI








        public class Exercise
        {
            public string Name { get; set; }
            public string Difficulty { get; set; }
            public int Calories { get; set; }
            public string MuscleGroups { get; set; }
            public string Description { get; set; }
            public Image ExerciseImage { get; set; }
        }




        private void ApplyCardStyling()
        {
            foreach (var item in ExerciseCardList.Items)
            {
                var container = (FrameworkElement)ExerciseCardList.ItemContainerGenerator.ContainerFromItem(item);
                if (container != null)
                {
                    var cardBorder = container.FindName("CardBorder") as Border;
                    if (cardBorder != null)
                    {
                        cardBorder.Effect = new DropShadowEffect
                        {
                            Color = Colors.Gray,
                            Direction = 270,
                            ShadowDepth = 5,
                            Opacity = 0.3,
                            BlurRadius = 10
                        };

                        cardBorder.Margin = new Thickness(15);
                        cardBorder.BorderBrush = Brushes.Gray;
                        cardBorder.BorderThickness = new Thickness(2);
                        cardBorder.CornerRadius = new CornerRadius(15);
                        cardBorder.HorizontalAlignment = HorizontalAlignment.Stretch; 
                    }

                    var exerciseNameTextBlock = container.FindName("ExerciseNameTextBlock") as TextBlock;
                    if (exerciseNameTextBlock != null)
                    {
                        exerciseNameTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(72, 61, 139)); 
                        exerciseNameTextBlock.FontSize = 22;
                        exerciseNameTextBlock.FontWeight = FontWeights.Bold;
                        exerciseNameTextBlock.Margin = new Thickness(0, 0, 10, 0);
                        exerciseNameTextBlock.TextWrapping = TextWrapping.Wrap; 
                        exerciseNameTextBlock.HorizontalAlignment = HorizontalAlignment.Stretch;
                        exerciseNameTextBlock.VerticalAlignment = VerticalAlignment.Top; 
                    }

                    var difficultyTextBlock = container.FindName("DifficultyTextBlock") as TextBlock;
                    if (difficultyTextBlock != null)
                    {
                        difficultyTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(112, 128, 144)); 
                        difficultyTextBlock.FontSize = 16;
                        difficultyTextBlock.HorizontalAlignment = HorizontalAlignment.Right;
                    }

                    var caloriesTextBlock = container.FindName("CaloriesTextBlock") as TextBlock;
                    if (caloriesTextBlock != null)
                    {
                        caloriesTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(60, 179, 113));
                        caloriesTextBlock.FontSize = 16;
                        caloriesTextBlock.HorizontalAlignment = HorizontalAlignment.Center;
                    }

                    var muscleGroupsTitle = container.FindName("MuscleGroupsTitle") as TextBlock;
                    if (muscleGroupsTitle != null)
                    {
                        muscleGroupsTitle.Foreground = new SolidColorBrush(Color.FromRgb(0, 0, 128)); 
                        muscleGroupsTitle.FontSize = 18;
                        muscleGroupsTitle.FontWeight = FontWeights.Bold;
                    }

                    var muscleGroupsTextBlock = container.FindName("MuscleGroupsTextBlock") as TextBlock;
                    if (muscleGroupsTextBlock != null)
                    {
                        muscleGroupsTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(169, 169, 169)); 
                        muscleGroupsTextBlock.FontSize = 14;
                        muscleGroupsTextBlock.HorizontalAlignment = HorizontalAlignment.Center;
                    }

                    var descriptionTextBlock = container.FindName("DescriptionTextBlock") as TextBlock;
                    if (descriptionTextBlock != null)
                    {
                        descriptionTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(169, 169, 169));
                        descriptionTextBlock.FontSize = 14;
                        descriptionTextBlock.HorizontalAlignment = HorizontalAlignment.Stretch;
                        descriptionTextBlock.VerticalAlignment = VerticalAlignment.Top; 
                        descriptionTextBlock.TextWrapping = TextWrapping.Wrap; 
                    }
                }
            }
        }


        private Image CreateImage(string source)
        {
            Image img = new Image
            {
                Height = 100,
                Width = 150,
                Stretch = Stretch.Uniform
            };
            SetImgSource(img, source);
            return img;
        }









        //WEIGHT LOSS UI












        public void StyleWeightLossUI()
        {
            gWeightloss.Background = new SolidColorBrush(Colors.LightYellow);
            gWeightloss.Margin = new Thickness(0);
            gWeightloss.HorizontalAlignment = HorizontalAlignment.Center;


            StyleTextBlock(weightDisplay, 20, Colors.DarkSlateGray);
            StyleTextBlock(currentBMI, 20, Colors.DarkSlateGray);
            StyleTextBlock(desiredBMI, 20, Colors.DarkSlateGray);
            StyleTextBlock(dailyDeficitTB, 20, Colors.DarkSlateGray);
            StyleTextBlock(weightDisplayText, 20, Colors.DarkSlateGray);
            StyleTextBlock(currentBMIText, 20, Colors.DarkSlateGray);
            StyleTextBlock(desiredBMIText, 20, Colors.DarkSlateGray);
            StyleTextBlock(desiredDaysText, 20, Colors.DarkSlateGray);
            StyleTextBlock(dailyDeficitText, 20, Colors.DarkSlateGray);
            StyleTextBlock(desiredWeightText, 20, Colors.DarkSlateGray);
            StyleTextBlock(currentBMRText, 20, Colors.DarkSlateGray);
            StyleTextBlock(currentBMR, 20, Colors.DarkSlateGray);

            StyleTextBox(desiredWeightTB, 20);
            StyleTextBox(desiredDaysTB, 20);



            foreach (var child in gWeightloss.Children)
            {
                if (child is FrameworkElement element)
                {
                    element.Margin = new Thickness(5);
                    element.HorizontalAlignment = HorizontalAlignment.Left;
                }
            }
        }


        public double weight;
        public double height;
        public int age;
        public string gender;
        public double desiredWeight;  
        public int desiredDays;

        public void CalculateBMR()
        {
            if (weight > 0 && height > 0 && age > 0)
            {
                double bmr = 0;

                if (gender == "Male")
                {
                    bmr = 88.362 + (13.397 * weight) + (4.799 * height) - (5.677 * age);
                }
                else if (gender == "Female")
                {
                    bmr = 447.593 + (9.247 * weight) + (3.098 * height) - (4.330 * age);
                }

                currentBMR.Text = "BMR: " + bmr.ToString("F2") + " kcal/day";
            }
            else
            {
                currentBMR.Text = "Please fill in all fields!";
            }
        }

        private void CalculateBMI()
        {
            if (weight > 0 && height > 0)
            {
                double heightInMeters = height / 100;
                double bmi = weight / (heightInMeters * heightInMeters);

                currentBMI.Text = "BMI: " + bmi.ToString("F2");
            }
            else
            {
                currentBMI.Text = "Please fill in all fields!";
            }
        }
        private void CalculateDesiredBMI()
        {
            if (weight > 0 && height > 0)
            {
                double heightInMeters = height / 100;
                double bmi = desiredWeight / (heightInMeters * heightInMeters);

                desiredBMI.Text = bmi.ToString("F2");
            }
            else
            {
                desiredBMI.Text = "Please fill in all fields!";
            }
        }

        private void CalculateDailyDeficit()
        {
            if (weight > 0 && desiredWeight > 0 && desiredDays > 0 && weight > desiredWeight)
            {
                double totalDeficit = (weight - desiredWeight) * 7700;
                double dailyDeficit = totalDeficit / desiredDays;
                dailyDeficitTB.Text = dailyDeficit.ToString("F2") + " kcal/day";
            }
            else if (weight <= desiredWeight)
            {
                dailyDeficitTB.Text = "Desired weight must be less than current weight!";
            }
            else
            {
                dailyDeficitTB.Text = "Please fill in all fields correctly!";
            }
        }

        private void desiredWeight_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (double.TryParse(desiredWeightTB.Text, out desiredWeight) && desiredWeight > 0)
            {
                CalculateDailyDeficit();
                CalculateDesiredBMI();
            }
            else
            {
                dailyDeficitTB.Text = "Invalid desaired weight!";
            }
        }

        private void desiredDays_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(desiredDaysTB.Text, out desiredDays) && desiredDays > 0)
            {
                CalculateDailyDeficit();  
            }
            else
            {
                dailyDeficitTB.Text = "Invalid days!";
            }
        }

        private void weightTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (double.TryParse(weightTB.Text, out weight) && weight > 0)
            {
                CalculateBMR();
                CalculateBMI();
            }
            else
            {
                currentBMI.Text = "Invalid weight!";
                dailyDeficitTB.Text = "Invalid weight!";

            }
        }

        private void heightTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (double.TryParse(heightTB.Text, out height) && height > 0)
            {
                CalculateBMR();
                CalculateBMI();
                CalculateDesiredBMI();
            }
            else
            {
                currentBMI.Text = "Invalid height!";
                dailyDeficitTB.Text = "Invalid height!";
            }
        }

        private void ageTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(ageTB.Text, out age) && age > 0)
            {
                CalculateBMR();
                CalculateBMI();
            }
            else
            {
                currentBMR.Text = "Invalid age!";
            }
        }

        private void rbMale_Checked(object sender, RoutedEventArgs e)
        {
            gender = "Male";
            CalculateBMR();
            CalculateBMI();
        }

        private void rbFemale_Checked(object sender, RoutedEventArgs e)
        {
            gender = "Female";
            CalculateBMR();
            CalculateBMI();
        }












        //WORKOUT UI











        public class Workout
        {
            public string Name { get; set; }
            public List<Exercise> Exercises { get; set; }
            public int TotalCaloriesBurned => Exercises.Sum(e => e.Calories);

            public Workout(string name, List<Exercise> exercises)
            {
                Name = name;
                Exercises = exercises;
            }
        }

        private void CombineWorkoutButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedExercises = ExerciseListBox.SelectedItems.Cast<Exercise>().ToList();

            if (selectedExercises.Count != 3)
            {
                MessageBox.Show("Please select exactly three exercises to create a workout.", "Invalid Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var workout = new Workout("Custom Workout", selectedExercises);

            DisplayWorkout(workout);
        }

        private void DisplayWorkout(Workout workout)
        {
            WorkoutNameTextBlock.Text = workout.Name;
            WorkoutNameTextBlock.FontSize = 24;
            WorkoutNameTextBlock.FontWeight = FontWeights.Bold;
            WorkoutNameTextBlock.Foreground = new SolidColorBrush(Colors.DarkSlateGray);
            WorkoutNameTextBlock.TextDecorations = TextDecorations.Underline;

            WorkoutExercisesList.ItemsSource = workout.Exercises;
            WorkoutExercisesList.Margin = new Thickness(10);

            TotalCaloriesTextBlock.Text = $"Total Calories Burned: {workout.TotalCaloriesBurned} kcal";
            TotalCaloriesTextBlock.FontSize = 20;
            TotalCaloriesTextBlock.FontWeight = FontWeights.Bold;
            TotalCaloriesTextBlock.Foreground = new SolidColorBrush(Colors.SeaGreen);
            TotalCaloriesTextBlock.Margin = new Thickness(0, 20, 0, 10);

            gWorkoutBorder.Visibility = Visibility.Visible;
            gWorkoutBorder.Background = new LinearGradientBrush(Colors.LightBlue, Colors.LightSteelBlue, 45);
            gWorkoutBorder.BorderBrush = new SolidColorBrush(Colors.DarkSlateGray);
            gWorkoutBorder.BorderThickness = new Thickness(2);
            gWorkoutBorder.Margin = new Thickness(20);
            gWorkoutBorder.Effect = new DropShadowEffect
            {
                Color = Colors.Black,
                Direction = 320,
                ShadowDepth = 5,
                Opacity = 0.3
            };
        }




        //INFO UI


        public void StyleInfoUI()
        {
            StyleButton(infoBT1, Colors.LightBlue, Colors.DarkBlue, 14, 10);

            StyleButton(infoBT2, Colors.LightGreen, Colors.DarkBlue, 16, 12);

            StyleButton(infoBT3, Colors.LightCoral, Colors.DarkBlue, 18, 15);



            StyleButton(infoBT4, Colors.LightGoldenrodYellow, Colors.DarkBlue, 18, 15);



            infoBT1.Padding = new Thickness(50);
            infoBT1.Margin = new Thickness(20);

            infoBT2.Padding = new Thickness(50);
            infoBT2.Margin = new Thickness(20);


            infoBT3.Padding = new Thickness(50);
            infoBT3.Margin = new Thickness(20);


            infoBT4.Padding = new Thickness(50);
            infoBT4.Margin = new Thickness(20);

            infoBT1.Height = 200;
            infoBT2.Height = 200;
            infoBT3.Height = 200;
            infoBT4.Height = 200;



            StyleTextBlock(infoWLTB1, 20, Colors.DarkSlateGray);
            StyleTextBlock(infoWLTB2, 20, Colors.DarkSlateGray);
            StyleTextBlock(infoWLTB3, 20, Colors.DarkSlateGray);

            StyleTextBlock(infoGeneralTB1, 20, Colors.DarkSlateGray);
            StyleTextBlock(infoGeneralTB2, 20, Colors.DarkSlateGray);
            StyleTextBlock(infoGeneralTB3, 20, Colors.DarkSlateGray);
            StyleTextBlock(infoGeneralTB4, 20, Colors.DarkSlateGray);
            StyleTextBlock(infoGeneralTB5, 20, Colors.DarkSlateGray);
            StyleTextBlock(infoGeneralTB6, 20, Colors.DarkSlateGray);

            StyleTextBlock(infoEXTB1, 20, Colors.DarkSlateGray);
            StyleTextBlock(infoEXTB2, 20, Colors.DarkSlateGray);
            StyleTextBlock(infoEXTB3, 20, Colors.DarkSlateGray);


            infoWLTB1.TextWrapping = TextWrapping.Wrap;
            infoWLTB2.TextWrapping = TextWrapping.Wrap;
            infoWLTB3.TextWrapping = TextWrapping.Wrap;

            infoWLTB1.TextAlignment = TextAlignment.Center;
            infoWLTB2.TextAlignment = TextAlignment.Center;
            infoWLTB3.TextAlignment = TextAlignment.Center;



            infoGeneralTB1.TextWrapping = TextWrapping.Wrap;
            infoGeneralTB2.TextWrapping = TextWrapping.Wrap;
            infoGeneralTB3.TextWrapping = TextWrapping.Wrap;

            infoGeneralTB1.TextAlignment = TextAlignment.Center;
            infoGeneralTB2.TextAlignment = TextAlignment.Center;
            infoGeneralTB3.TextAlignment = TextAlignment.Center;
            infoGeneralTB4.TextAlignment = TextAlignment.Center;
            infoGeneralTB5.TextAlignment = TextAlignment.Center;
            infoGeneralTB6.TextAlignment = TextAlignment.Center;




            infoEXTB1.TextWrapping = TextWrapping.Wrap;
            infoEXTB2.TextWrapping = TextWrapping.Wrap;
            infoEXTB3.TextWrapping = TextWrapping.Wrap;

            infoEXTB1.TextAlignment = TextAlignment.Center;
            infoEXTB2.TextAlignment = TextAlignment.Center;
            infoEXTB3.TextAlignment = TextAlignment.Center;



            


            infoBT1.Content = "Info About Excersises and Workouts";
            infoBT2.Content = "Info About Weightloss";
            infoBT3.Content = "General Information";
            infoBT4.Content = "Timer";




        }


        private void infoBT1_Click(object sender, RoutedEventArgs e)
        {
            ToggleVisibility(infoBorderEX);
            HideElements(new List<UIElement> { gWeightlossBorder, spProfileBorder, gExerciseBorder, gWeightlossBorder, gExerciseSelectionBorder, gWorkoutBorder,infoBorder, infoBorderTimer });
        }
        private void infoBT2_Click(object sender, RoutedEventArgs e)
        {
            ToggleVisibility(infoBorderWL);
            HideElements(new List<UIElement> { gWeightlossBorder, spProfileBorder, gExerciseBorder, gWeightlossBorder, gExerciseSelectionBorder, gWorkoutBorder, infoBorder, infoBorderTimer });
        }
        private void infoBT3_Click(object sender, RoutedEventArgs e)
        {
            ToggleVisibility(infoBorderGeneral);
            HideElements(new List<UIElement> { gWeightlossBorder, spProfileBorder, gExerciseBorder, gWeightlossBorder, gExerciseSelectionBorder, gWorkoutBorder, infoBorder , infoBorderTimer });
        }

        private void infoBT4_Click(object sender, RoutedEventArgs e)
        {
            ToggleVisibility(infoBorderTimer);
            HideElements(new List<UIElement> { gWeightlossBorder, spProfileBorder, gExerciseBorder, gWeightlossBorder, gExerciseSelectionBorder, gWorkoutBorder, infoBorder , infoBorderGeneral });
        }



        //timer code



        private void Timer30_Tick(object sender, EventArgs e)
        {
            time30--;
            Timer30Text.Text = time30.ToString();
            if (time30 <= 0)
            {
                timer30.Stop();
                Timer30Text.Text = "Time's Up!";
                PlayTimerSound();
            }
        }

        private void Timer60_Tick(object sender, EventArgs e)
        {
            time60--;
            Timer60Text.Text = time60.ToString();
            if (time60 <= 0)
            {
                timer60.Stop();
                Timer60Text.Text = "Time's Up!";
                PlayTimerSound();
            }
        }

        private void Timer120_Tick(object sender, EventArgs e)
        {
            time120--;
            Timer120Text.Text = time120.ToString();
            if (time120 <= 0)
            {
                timer120.Stop();
                Timer120Text.Text = "Time's Up!";
                PlayTimerSound();
            }
        }

        private void Start30Button_Click(object sender, RoutedEventArgs e)
        {
            timer30.Start();
            time30 = 30; 
            Timer30Text.Text = time30.ToString();
        }

        private void Start60Button_Click(object sender, RoutedEventArgs e)
        {
            timer60.Start();
            time60 = 60;  
            Timer60Text.Text = time60.ToString();
        }

        private void Start120Button_Click(object sender, RoutedEventArgs e)
        {
            timer120.Start();
            time120 = 120; 
            Timer120Text.Text = time120.ToString();
        }




        private void StyleTimers()
        {
            StyleTimer(Timer30Text, Start30Button, "#FF4682B4");

            StyleTimer(Timer60Text, Start60Button, "#FF32CD32");

            StyleTimer(Timer120Text, Start120Button, "#FFDC143C");
        }




        private void StyleTimer(TextBlock timerText, Button timerButton, string backgroundColorHex)
        {
            timerText.FontSize = 50;
            timerText.FontWeight = FontWeights.Bold;
            timerText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(backgroundColorHex));
            timerText.HorizontalAlignment = HorizontalAlignment.Center;
            timerText.VerticalAlignment = VerticalAlignment.Center;

            Border buttonBorder = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(backgroundColorHex)),
                BorderBrush = Brushes.White,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(10),
                Margin = new Thickness(10)
            };

            FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.BackgroundProperty, buttonBorder.Background);
            borderFactory.SetValue(Border.BorderBrushProperty, buttonBorder.BorderBrush);
            borderFactory.SetValue(Border.BorderThicknessProperty, buttonBorder.BorderThickness);
            borderFactory.SetValue(Border.CornerRadiusProperty, buttonBorder.CornerRadius);

            FrameworkElementFactory contentPresenterFactory = new FrameworkElementFactory(typeof(ContentPresenter));
            contentPresenterFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            contentPresenterFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);

            borderFactory.AppendChild(contentPresenterFactory);

            timerButton.Template = new ControlTemplate(typeof(Button))
            {
                VisualTree = borderFactory
            };

            timerButton.FontSize = 18;
            timerButton.FontWeight = FontWeights.Bold;
            timerButton.Foreground = Brushes.White;
            timerButton.Cursor = Cursors.Hand;
        }

        private void PlayTimerSound()
        {
            timerSound.Play();
        }   
        









        //MENU UI

        public void UpdateDateTime(object sender, EventArgs e)
        {
            string currentDateTime = DateTime.Now.ToString("F"); 

            dateTimeMenuItem.Header = $"Date & Time: {currentDateTime}";



        }




    }
}
