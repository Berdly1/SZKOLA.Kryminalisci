using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Kryminalisci
{
    public class CriminalList
    {
        private readonly ObservableCollection<Criminal> criminals;
        public CriminalList()
        {
            criminals = new ObservableCollection<Criminal>();
        }
        public void AddCriminal(Criminal criminal)
        {
            criminals.Add(criminal);
        }
        public void RemoveCriminal(Criminal criminal)
        {
            criminals.Remove(criminal);
        }
        public ObservableCollection<Criminal> GetAllCriminals()
        {
            return criminals;
        }
        public List<Criminal> SearchCriminals(string inputText)
        {
            IEnumerable<Criminal> wynik = criminals.Where(c => c.ToString().ToLower().Contains(inputText.ToLower()));

            return wynik.ToList();
        }
        public Criminal GetCriminalByString(string input)
        {
            return criminals.FirstOrDefault(c => c.ToString().ToLower() == input.ToLower());
        }
    }
}
