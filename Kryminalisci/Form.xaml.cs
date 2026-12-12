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
    public partial class Form : Page
    {
        public event Action<string, string, string, string, string, string>?
            SearchRequested;

        public Form()
        {
            InitializeComponent();
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            SearchRequested?.Invoke(
                Name.Text,
                Surname.Text,
                Eye.Text,
                Hair.Text,
                Nationality.Text,
                Crime.Text
            );
        }
    }
}
