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
    /// Logika interakcji dla klasy Add.xaml
    /// </summary>
    public partial class Add : Page
    {
        public Add()
        {
            InitializeComponent();
            // po kliknieciu dodaj pokazuje ze dodano pomyslnie albo ze sie nie udalo dodac
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            Criminal criminal = new Criminal(Name.Text, Surname.Text, eyeColor: Eye.Text, hairColor: Hair.Text, nationality: Nationality.Text, crime: Crime.Text);
            GlobalVariables.criminalList.AddCriminal(criminal);
        }
    }
}
