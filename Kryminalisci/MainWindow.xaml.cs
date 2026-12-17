
using System;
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

namespace Kryminalisci
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            GlobalVariables.LoadCriminalists();
            HomeFrame.Navigate(new Home());
            FormFrame.Navigate(new Form());
            AddFrame.Navigate(new Add());
        }

        private void NavigationTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source != NavigationTabs)
            {
                return;
            }
            if (ReferenceEquals(NavigationTabs.SelectedItem, HomeTab))
            {
                HomeFrame.Navigate(new Home());
            }
            else if (ReferenceEquals(NavigationTabs.SelectedItem, FormTab))
            {
                FormFrame.Navigate(new Form());
            }
            else if (ReferenceEquals(NavigationTabs.SelectedItem, AddTab))
            {
                AddFrame.Navigate(new Add());
            }
        }
    }
}