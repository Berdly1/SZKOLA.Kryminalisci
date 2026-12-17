using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Kryminalisci
{
    public class CriminalList
    {
        private readonly ObservableCollection<Criminal> criminals = new();

        public void AddCriminal(Criminal criminal)
        {
            criminals.Add(criminal);
        }

        public void RemoveCriminal(Criminal criminal)
        {
            criminals.Remove(criminal);
        }

        public void ReplaceAll(IEnumerable<Criminal> newCriminals)
        {
            criminals.Clear();

            foreach (Criminal criminal in newCriminals)
            {
                criminals.Add(criminal);
            }
        }

        public ObservableCollection<Criminal> GetAllCriminals()
        {
            return criminals;
        }

        public List<Criminal> SearchCriminals(string inputText)
        {
            return criminals
                .Where(criminal =>
                    criminal.ToString().Contains(
                        inputText,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
