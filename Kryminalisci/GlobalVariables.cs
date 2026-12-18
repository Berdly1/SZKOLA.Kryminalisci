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
                        "Jan",
                        "Kowalski",
                        35,
                        180,
                        80,
                        "Blue",
                        "Brown",
                        "Theft",
                        "Polish",
                        "Scar on a cheek"
                    ),
                    new Criminal(
                        "Anna",
                        "Nowak",
                        28,
                        165,
                        60,
                        "Green",
                        "Blonde",
                        "Fraud",
                        "Polish",
                        "Tattoo on the right arm"
                    ),
                    new Criminal(
                        "Piotr",
                        "Wiśniewski",
                        42,
                        175,
                        85,
                        "Brown",
                        "Black",
                        "Assault",
                        "Polish",
                        "Missing finger"
                    )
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
