using System;
using System.Windows;
using System.Windows.Controls;

namespace Lab_1_Dun_and_Sal
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int N = int.Parse(TextBoxN.Text);
                int K = int.Parse(TextBoxK.Text);
                double p = double.Parse(TextBoxP.Text);
                double x = double.Parse(TextBoxX.Text);
                double f = double.Parse(TextBoxF.Text);
                double y = double.Parse(TextBoxY.Text);
                double result = CalculateExpression(N, K, p, x, f, y);

                MessageBox.Show($"Результат вычисления: {result:F6}",
                                "Результат",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                this.Title = $"Вычисление выражения | Результат: {result:F6}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: Проверьте правильность введенных значений. Все значения должны быть числами.",
                                "Ошибка ввода",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при вычислении: {ex.Message}",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private double CalculateExpression(int N, int K, double p, double x, double f, double y)
        {
            double sum = 0;
            for (int i = 1; i <= N; i++)
            {
                for (int j = 1; j <= K; j++)
                {
                    double numerator = Math.Pow(p, i) * Math.Pow(x, 3) + Math.Pow(f, j) * Math.Pow(y, 2);
                    double denominator = i * j;

                    sum += numerator / denominator;
                }
            }
            return sum;
        }
    }
}