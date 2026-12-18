using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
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
    public partial class HomeSwapElement : Page
    {
        public HomeSwapElement()
        {
            InitializeComponent();
        }

        public HomeSwapElement(Criminal criminal) : this()
        {
            NameResult.Text = criminal.Name;
            SurnameResult.Text = criminal.Surname;
            AgeResult.Text = criminal.Age.ToString();
            HeightResult.Text = criminal.Height.ToString();
            WeightResult.Text = criminal.Weight.ToString();
            EyeResult.Text = criminal.EyeColor;
            HairResult.Text = criminal.HairColor;
            NationalityResult.Text = criminal.Nationality;
            CrimeResult.Text = criminal.Crime;
            FeaturesResult.Text = criminal.CharacteristicFeatures;
        }
    }
}
