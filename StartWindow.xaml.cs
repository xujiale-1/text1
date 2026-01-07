using System.Windows;

namespace text1
{
    public partial class StartWindow : Window
    {
        public StartWindow()
        {
            InitializeComponent();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. 创建并显示主窗口
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            // 2. 关闭当前启动窗口
            this.Close();
        }
    }
}
