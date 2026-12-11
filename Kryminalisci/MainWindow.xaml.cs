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
        public CriminalList listOfCriminals = new CriminalList();
        public MainWindow()
        {
            listOfCriminals.AddCriminal(new Criminal("John", "Doe", 30, "Theft", "American"));
            listOfCriminals.AddCriminal(new Criminal("Jane", "Smith", 25, "Fraud", "British"));
            listOfCriminals.AddCriminal(new Criminal("Carlos", "Gonzalez", 40, "Assault", "Mexican"));
            listOfCriminals.AddCriminal(new Criminal("Anna", "Kowalska", 28, "Burglary", "Polish"));
            listOfCriminals.AddCriminal(new Criminal("Li", "Wei", 35, "Cybercrime", "Chinese"));
            InitializeComponent();
        }
    }
}