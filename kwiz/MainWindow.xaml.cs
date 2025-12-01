using System.Windows;

namespace kwiz
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Finish_Click(object sender, RoutedEventArgs e)
        {
            int score = 0;

            if (q1_1.IsChecked == true) score++;
            if (q2_2.IsChecked == true) score++;
            if (q3_1.IsChecked == true) score++;
            if (q4_1.IsChecked == true) score++;
            if (q5_1.IsChecked == true) score++;
            if (q6_1.IsChecked == true) score++;
            if (q7_1.IsChecked == true) score++;
            if (q8_1.IsChecked == true) score++;
            if (q9_1.IsChecked == true) score++;
            if (q10_1.IsChecked == true) score++;
            if (q11_1.IsChecked == true) score++;
            if (q12_1.IsChecked == true) score++;
            if (q13_2.IsChecked == true) score++;
            if (q14_1.IsChecked == true) score++;
            if (q15_1.IsChecked == true) score++;

            MessageBox.Show("Правильных ответов: " + score);
        }
    }
}
