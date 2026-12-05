using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Lab5.Configure;
using Lab5.Transformations;

namespace Lab5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        private DispatcherTimer _animationTimer;
        private float _currentValue;
        private float _currentValueParam;
        private bool _isRotation;
        private string _selectedAxis;

        public MainWindow()
        {
            InitializeComponent();

            ConfigureModel.Sx = 100;
            ConfigureModel.Sy = 100;
            ConfigureModel.Sz = 100;
            ConfigureModel.Area = 5;
            ConfigureModel.Height = 3;

            SxTextBox.Text = "100";
            SyTextBox.Text = "100";
            SzTextBox.Text = "100";

            AreaTextBox.Text = "5";
            HeightTextBox.Text = "3";

            MinimumTextBox.Text = "-20";
            MaximumTextBox.Text = "20";

            ConfigureModel.ConfigureReferenceData();

            ProjectChartArea.AxisX.Minimum = -20;
            ProjectChartArea.AxisX.Maximum = 20;
            ProjectChartArea.AxisX.Interval = 5;

            ProjectChartArea.AxisY.Minimum = -20;
            ProjectChartArea.AxisY.Maximum = 20;
            ProjectChartArea.AxisY.Interval = 5;

            ConfigureChart.Configure(ProjectChart, ProjectChartArea);

            ConfigureModel.PaintHome(ProjectChart);
        }

        private void OnTransformationTypeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(TransformationTypeListBox.SelectedItem is ListBoxItem selectedItem)) return;
            var transformationType = selectedItem.Content.ToString();

            ChangePanel.Visibility = Visibility.Collapsed;
            EuclideanPanel.Visibility = Visibility.Collapsed;
            AnimationPanel.Visibility = Visibility.Collapsed;

            switch (transformationType)
            {
                case "Зміна параметру і розміру":
                    ChangePanel.Visibility = Visibility.Visible;
                    break;
                case "Евклідові":
                    EuclideanPanel.Visibility = Visibility.Visible;
                    break;
                case "Анімація":
                    AnimationPanel.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void ChangeParam_OnClick(object sender, RoutedEventArgs e)
        {
            if (!float.TryParse(AreaTextBox.Text, out var area))
            {
                MessageBox.Show("Неправильний формат для Мінімум. Введіть число.", "Помилка вводу",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!float.TryParse(HeightTextBox.Text, out var height))
            {
                MessageBox.Show("Неправильний формат для Мінімум. Введіть число.", "Помилка вводу",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ConfigureModel.Area = area;
            ConfigureModel.Height = height;

            ConfigureModel.ConfigureReferenceData();
            ConfigureModel.PaintHome(ProjectChart);
        }

        private void СhangeVanishingPoints_OnClick(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(SxTextBox.Text, out var sx))
            {
                MessageBox.Show("Неправильний формат для Мінімум. Введіть число.", "Помилка вводу",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(SyTextBox.Text, out var sy))
            {
                MessageBox.Show("Неправильний формат для Мінімум. Введіть число.", "Помилка вводу",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(SzTextBox.Text, out var sz))
            {
                MessageBox.Show("Неправильний формат для Мінімум. Введіть число.", "Помилка вводу",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ProjectChart.Series.Clear();

            ConfigureModel.Sx = sx;
            ConfigureModel.Sy = sy;
            ConfigureModel.Sz = sz;

            ConfigureChart.Configure(ProjectChart, ProjectChartArea);
            ConfigureModel.PaintHome(ProjectChart);
        }

        private void ChangeDisplayButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(MinimumTextBox.Text, out var min))
                {
                    MessageBox.Show("Неправильний формат для Мінімум. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(MaximumTextBox.Text, out var max))
                {
                    MessageBox.Show("Неправильний формат для Максимум. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (min >= max)
                {
                    MessageBox.Show("Мінімум  повинен бути меншим за Максимум.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ProjectChartArea.AxisX.Minimum = min;
                ProjectChartArea.AxisX.Maximum = max;
                ProjectChartArea.AxisX.Interval = (max - min) / 10;

                ProjectChartArea.AxisY.Minimum = min;
                ProjectChartArea.AxisY.Maximum = max;
                ProjectChartArea.AxisY.Interval = (max - min) / 10;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ClearButton_OnClick(object sender, RoutedEventArgs e)
        {
            ProjectChart.Series.Clear();

            ConfigureModel.Sx = 100;
            ConfigureModel.Sy = 100;
            ConfigureModel.Sz = 100;
            ConfigureModel.Area = 5;
            ConfigureModel.Height = 3;

            SxTextBox.Text = "100";
            SyTextBox.Text = "100";
            SzTextBox.Text = "100";

            AreaTextBox.Text = "5";
            HeightTextBox.Text = "3";

            MinimumTextBox.Text = "-20";
            MaximumTextBox.Text = "20";

            ConfigureModel.ConfigureReferenceData();

            ProjectChartArea.AxisX.Minimum = -20;
            ProjectChartArea.AxisX.Maximum = 20;
            ProjectChartArea.AxisX.Interval = 5;

            ProjectChartArea.AxisY.Minimum = -20;
            ProjectChartArea.AxisY.Maximum = 20;
            ProjectChartArea.AxisY.Interval = 5;
            ConfigureChart.Configure(ProjectChart, ProjectChartArea);

            ConfigureModel.PaintHome(ProjectChart);
            _animationTimer?.Stop();
            _animationTimer = null;
        }

        private void TranslationButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!float.TryParse(TranslationXTextBox.Text, out var translationX))
                {
                    MessageBox.Show("Неправильний формат для параметра Зсув X. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!float.TryParse(TranslationYTextBox.Text, out var translationY))
                {
                    MessageBox.Show("Неправильний формат для параметра Зсув Y. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!float.TryParse(TranslationZTextBox.Text, out var translationZ))
                {
                    MessageBox.Show("Неправильний формат для параметра Зсув Z. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Translation.DoTranslation(ProjectChart, translationX, translationY, translationZ);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RotationButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(RotationXTextBox.Text, out var rotationX))
                {
                    MessageBox.Show("Неправильний формат для параметра Центр X. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(RotationYTextBox.Text, out var rotationY))
                {
                    MessageBox.Show("Неправильний формат для параметра Центр Y. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!double.TryParse(RotationAngleTextBox.Text, out var rotationAngle))
                {
                    MessageBox.Show("Неправильний формат для параметра Кут. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Rotation.DoRotation(ProjectChart, rotationX, rotationY, rotationAngle);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void StartAnimation_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!float.TryParse(MinParamTextBox.Text, out var minValue))
                {
                    MessageBox.Show("Неправильний формат для параметра Мінімум. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!float.TryParse(MaxParamTextBox.Text, out var maxValue))
                {
                    MessageBox.Show("Неправильний формат для параметра Максимум. Введіть число.", "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!float.TryParse(MinTransformTextBox.Text, out var minOffset))
                {
                    MessageBox.Show("Неправильний формат для параметра Мінімум зсуву/оберту. Введіть число.",
                        "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!float.TryParse(MaxTransformTextBox.Text, out var maxOffset))
                {
                    MessageBox.Show("Неправильний формат для параметра Максимум зсуву/оберту. Введіть число.",
                        "Помилка вводу",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _isRotation = RotationRadioButton.IsChecked == true;
                _selectedAxis = AxesXRadioButton.IsChecked == true ? "X" :
                    AxesYRadioButton.IsChecked == true ? "Y" : "Z";

                _currentValue = minOffset;
                _currentValueParam = minValue;
                bool isIncreasing = true;
                bool isIncreasingParam = true;

                _animationTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(100)
                };

                _animationTimer.Tick += (s, args) =>
                {
                    if (AreaRadioButton.IsChecked == true)
                    {
                        var currentArea = minValue + (_currentValueParam - minValue) * (maxValue - minValue) /
                            (maxValue - minValue);

                        ConfigureModel.Area = currentArea;

                        ConfigureModel.ConfigureReferenceData();
                        ConfigureModel.PaintHome(ProjectChart);
                    }
                    else if (HeightRadioButton.IsChecked == true)
                    {
                        var currentHeight = minValue + (_currentValueParam - minValue) * (maxValue - minValue) /
                            (maxValue - minValue);

                        ConfigureModel.Height = currentHeight;

                        ConfigureModel.ConfigureReferenceData();
                        ConfigureModel.PaintHome(ProjectChart);
                    }

                    if (isIncreasingParam)
                    {
                        _currentValueParam += 0.1f;
                        if (_currentValueParam >= maxValue)
                        {
                            _currentValueParam = maxValue;
                            isIncreasingParam = false; 
                        }
                    }
                    else
                    {
                        _currentValueParam -= 0.1f; 
                        if (_currentValueParam <= minValue)
                        {
                            _currentValueParam = minValue;
                            isIncreasingParam = true; 
                        }
                    }

                    if (_isRotation)
                    {
                        switch (_selectedAxis)
                        {
                            case "X":
                                Rotation.DoRotation(ProjectChart, _currentValue, 0, 0);
                                break;
                            case "Y":
                                Rotation.DoRotation(ProjectChart, 0, _currentValue, 0);
                                break;
                            case "Z":
                                Rotation.DoRotation(ProjectChart, 0, 0, _currentValue);
                                break;
                        }
                    }
                    else
                    {
                        switch (_selectedAxis)
                        {
                            case "X":
                                Translation.DoTranslation(ProjectChart, _currentValue, 0, 0);
                                break;
                            case "Y":
                                Translation.DoTranslation(ProjectChart, 0, _currentValue, 0);
                                break;
                            case "Z":
                                Translation.DoTranslation(ProjectChart, 0, 0, _currentValue);
                                break;
                        }
                    }

                    if (isIncreasing)
                    {
                        _currentValue += 1;
                        if (!(_currentValue >= maxOffset)) return;
                        _currentValue = maxOffset;
                        isIncreasing = false;
                    }
                    else
                    {
                        _currentValue -= 1;
                        if (!(_currentValue <= minOffset)) return;
                        _currentValue = minOffset;
                        isIncreasing = true; 
                    }
                };

                _animationTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void StopAnim_OnClick(object sender, RoutedEventArgs e)
        {
            _animationTimer?.Stop();
            _animationTimer = null;
        }
    }
}