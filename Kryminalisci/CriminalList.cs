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

        //public List<Criminal> SearchCriminals(string inputText)
        //{
        //    return criminals
        //        .Where(criminal =>
        //            criminal.ToString().Contains(
        //                inputText,
        //                StringComparison.OrdinalIgnoreCase))
        //        .ToList();
        //}
        public List<Criminal> SearchCriminals(string inputText)
        {
            if (string.IsNullOrWhiteSpace(inputText))
            {
                return criminals.ToList();
            }

            string fraza = inputText.Trim();

            return criminals
                .Where(criminal =>
                {
                    string wszystkieDane =
                        $"{criminal.Name} {criminal.Surname} {criminal.Age} " +
                        $"{criminal.Height} {criminal.Weight} {criminal.EyeColor} " +
                        $"{criminal.HairColor} {criminal.Nationality} " +
                        $"{criminal.Crime} {criminal.CharacteristicFeatures}";

                    return wszystkieDane.Contains(
                        fraza,
                        StringComparison.OrdinalIgnoreCase);
                })
                .ToList();
        }
    }
}
