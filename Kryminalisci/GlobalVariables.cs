using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kryminalisci
{
    public class GlobalVariables
    {
        public static CriminalList criminalList = new CriminalList();
        public static void LoadCriminalists()
        {
            criminalList.AddCriminal(new Criminal("John", "Doe", 30, "Theft", "American"));
            criminalList.AddCriminal(new Criminal("Jane", "Smith", 25, "Fraud", "British"));
            criminalList.AddCriminal(new Criminal("Michael", "Johnson", 40, "Assault", "Canadian"));
            criminalList.AddCriminal(new Criminal("Emily", "Brown", 28, "Drug Trafficking", "Australian"));
            criminalList.AddCriminal(new Criminal("David", "Wilson", 35, "Murder", "German"));
        }
    }
}
