using A4._2_AlfarazOscar_BObjetoNegocio.Converters;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace A4._2_AlfarazOscar_BObjetoNegocio
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int index = 0;
        List<Superheroe> heroes = Converters.DataService.GetSamples();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = heroes[index];
            UpdateIndexText();
        }

        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (index > 0)
                index--;
            else
                index = heroes.Count - 1;

            DataContext = heroes[index];
            UpdateIndexText();
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (index < heroes.Count - 1)
                index++;
            else
                index = 0;

            DataContext = heroes[index];
            UpdateIndexText();
        }

        private void UpdateIndexText()
        {
            txtIndex.Text = $"{index + 1}/{heroes.Count}";
        }
    }
}