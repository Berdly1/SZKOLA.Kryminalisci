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
            criminalList.AddCriminal(new Criminal("John", "Doe", 30, 85, 167, crime: "Theft", nationality: "American"));
            criminalList.AddCriminal(new Criminal("Jane", "Smith", 25, 70,  160, crime: "Fraud", nationality: "British"));
            criminalList.AddCriminal(new Criminal("Michael", "Johnson", 40, 90,  180, crime: "Assault", nationality: "Canadian"));
            criminalList.AddCriminal(new Criminal("Emily", "Brown", 28, 60, 155, crime: "Drug Trafficking", nationality: "Australian"));
            criminalList.AddCriminal(new Criminal("David", "Wilson", 35, 80, 175, crime: "Murder", nationality: "German"));
        }
    }
}
