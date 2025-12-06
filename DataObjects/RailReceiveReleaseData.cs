using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PERFAutomationTests.DataObjects
{
    public class RailReceiveReleaseData
    {
        public string DataType { get; set; }

        public string Value { get; set; }

        public string Rake { get; set; }

        public string WagonClass { get; set; }

        public string RailArea { get; set; }

        public string NumberOfWagons { get; set; }

        public string CargoItems { get; set; }

        public RailReceiveReleaseData()
        {
        }

        public void FromCSV(TestContext testContext)
        {

            DataType = testContext.DataRow[0].ToString();
            Value = testContext.DataRow[1].ToString();
            Rake = testContext.DataRow[2].ToString();
            WagonClass = testContext.DataRow[3].ToString();
            RailArea = testContext.DataRow[4].ToString();
            NumberOfWagons = testContext.DataRow[5].ToString();
            CargoItems = testContext.DataRow[6].ToString();

            PrintOutAllDetails();
        }

        /*public static List<RailReceiveReleaseData> ConvertCSVToList(string csvFile) => File
            .ReadAllLines(csvFile)
            .Skip(1) // Header row
            .Select(FromCSV)
            .ToList();
        
        public static RailReceiveReleaseData FromCSV(string csvLine)
        {
            var values = csvLine.Split(',');

            var railReleaseData = new RailReceiveReleaseData
            {
                DataType = values[0],
                Value = values[1],
                Rake = values[2],
                WagonClass = values[3],
                RailArea = values[4]
            };

            return railReleaseData;
        }*/

        public void PrintOutAllDetails()
        {
            Console.WriteLine("\r\n\r\nRail Release Information");
            Console.WriteLine($"Data Type: {DataType}");
            Console.WriteLine($"Value: {Value}");
            Console.WriteLine($"Rake: {Rake}");
            Console.WriteLine($"Wagon Class: {WagonClass}");
            Console.WriteLine($"Rail Area: {RailArea}");
            Console.WriteLine($"Number of Wagons: {NumberOfWagons}");
            Console.WriteLine($"Cargo Items: {CargoItems}");
        }

    }
}