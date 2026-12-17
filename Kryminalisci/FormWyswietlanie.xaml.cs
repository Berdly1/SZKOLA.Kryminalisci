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
        public FormWyswietlanie(Criminal criminal, float score)
        {
            InitializeComponent();
            NameResult.Text = criminal.Name;
            SurnameResult.Text = criminal.Surname;
            EyeResult.Text = criminal.EyeColor;
            HairResult.Text = criminal.HairColor;
            NationalityResult.Text = criminal.Nationality;
            CrimeResult.Text = criminal.Crime;
            Procenty.Text = $"{score}%";
        }
    }
}