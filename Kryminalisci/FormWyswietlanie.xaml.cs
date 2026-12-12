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
    public partial class FormWyswietlanie : Page
    {
        public FormWyswietlanie()
        {
            InitializeComponent();
        }

        public FormWyswietlanie(
            string name,
            string surname,
            string eye,
            string hair,
            string nationality,
            string crime) : this()
        {
            NameResult.Text = name;
            SurnameResult.Text = surname;
            EyeResult.Text = eye;
            HairResult.Text = hair;
            NationalityResult.Text = nationality;
            CrimeResult.Text = crime;
        }
    }
}