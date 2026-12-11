using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Kryminalisci
{
    public class CriminalList
    {
        private List<Criminal> criminals;
        public CriminalList()
        {
            criminals = new List<Criminal>();
        }
        public void AddCriminal(Criminal criminal)
        {
            criminals.Add(criminal);
        }
        public void RemoveCriminal(Criminal criminal)
        {
            criminals.Remove(criminal);
        }
        public List<Criminal> GetAllCriminals()
        {
            return criminals;
        }
    }
}
