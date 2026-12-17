using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Kryminalisci
{
    public static class PdfService
    {
        public static void Generate(
            Criminal criminal,
            string filePath)
        {
            QuestPDF.Settings.License =
                LicenseType.Community;

            Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Margin(40);

                    page.Header()
                        .Text("Dane kryminalisty")
                        .FontSize(24)
                        .Bold();

                    page.Content().Column(column =>
                    {
                        column.Spacing(8);

                        column.Item().Text(
                            $"Imię: {criminal.Name}");

                        column.Item().Text(
                            $"Nazwisko: {criminal.Surname}");

                        column.Item().Text(
                            $"Wiek: {criminal.Age}");

                        column.Item().Text(
                            $"Wzrost: {criminal.Height}");

                        column.Item().Text(
                            $"Waga: {criminal.Weight}");

                        column.Item().Text(
                            $"Kolor oczu: {criminal.EyeColor}");

                        column.Item().Text(
                            $"Kolor włosów: {criminal.HairColor}");

                        column.Item().Text(
                            $"Narodowość: {criminal.Nationality}");

                        column.Item().Text(
                            $"Przestępstwo: {criminal.Crime}");

                        column.Item().Text(
                            $"Cechy szczególne: " +
                            $"{criminal.CharacteristicFeatures}");
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Kryminalisci");
                });
            })
            .GeneratePdf(filePath);
        }
    }
}