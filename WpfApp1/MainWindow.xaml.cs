using System.Windows;
using System.Windows.Media.Imaging;

namespace SimpleImageButton
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            string path = ImagePathTextBox.Text;
            if (!string.IsNullOrEmpty(path))
            {
                BitmapImage bitmap = new BitmapImage(new System.Uri(path, System.UriKind.Absolute));
                ButtonImage.Source = bitmap;
            }
        }
    }
}
