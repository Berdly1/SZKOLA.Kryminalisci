using System.Collections.Generic;

namespace Kryminalisci
{
    public static class GlobalVariables
    {
        public static CriminalList criminalList = new();

        private static readonly JsonStorageService storage = new();

        public static void LoadCriminalists()
        {
            List<Criminal> criminals = storage.Load();

            if (criminals.Count == 0)
            {
                criminals = new List<Criminal>
                {
                    new Criminal(
                        "John",
                        "Doe",
                        30,
                        85,
                        167,
                        crime: "Theft",
                        nationality: "American"),

                    new Criminal(
                        "Jane",
                        "Smith",
                        25,
                        70,
                        160,
                        crime: "Fraud",
                        nationality: "British"),

                    new Criminal(
                        "Michael",
                        "Johnson",
                        40,
                        90,
                        180,
                        crime: "Assault",
                        nationality: "Canadian")
                };

                storage.Save(criminals);
            }

            criminalList.ReplaceAll(criminals);
        }

        public static void AddCriminal(Criminal criminal)
        {
            criminalList.AddCriminal(criminal);
            storage.Save(criminalList.GetAllCriminals());
        }
    }
}
