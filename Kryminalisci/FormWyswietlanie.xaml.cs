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
        public FormWyswietlanie(List<string> formData)
        {
            InitializeComponent();
            NameResult.Text = formData[0];
            SurnameResult.Text = formData[1];
            EyeResult.Text = formData[2];
            HairResult.Text = formData[3];
            NationalityResult.Text = formData[4];
            CrimeResult.Text = formData[5];
        }
    }
}