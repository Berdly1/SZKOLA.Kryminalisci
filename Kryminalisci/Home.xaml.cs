using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kryminalisci
{
    /// <summary>
    /// Logika interakcji dla klasy Home.xaml
    /// </summary>
    public partial class Home : Page
    {
        public Home()
        {
            InitializeComponent();
            CriminalListView.ItemsSource = GlobalVariables.criminalList.GetAllCriminals();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CriminalListView.ItemsSource = GlobalVariables.criminalList.SearchCriminals(SearchBox.Text);
        }

        private void CriminalListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CriminalListView.SelectedItem == null)
            {
                return;
            }
            Criminal wynik = GlobalVariables.criminalList.GetCriminalByString(CriminalListView.SelectedItem.ToString());
            BlokGlowny.Content = new FormWyswietlanie(wynik, 100f);
        }
    }
}
