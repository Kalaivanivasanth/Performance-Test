using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PERFAutomationTests.DataObjects
{
     public class RailTestData
    {
        string DataType { get; set; }
        string Value { get; set; }
        string Rake { get; set; }  
        string WagonClass { get; set; }
        RailTestData() { }

        /// <summary>
        /// Convert the file to TestData 
        /// </summary>
        /// <param name="csvFile">Full Path of csv file to convert</param>
        /// <returns>List of TestData created from the csv file</returns>
        public static List<RailTestData> ConvertCSVToList(string csvFile) => File
            .ReadAllLines(csvFile)
            .Skip(1) // Header row
            .Select(RailTestData.FromCSV)
            .ToList();

        /// <summary>
        /// Create a TestData record from the passed in line.  It just loads the data in
        /// Validation is done once the correct record for the machine is found
        /// </summary>
        /// <param name="csvLine">Line from the csv file to convert to a TestData record</param>
        /// <returns>ControlData record</returns>
        static RailTestData FromCSV(string csvLine)
        {
            var values = csvLine.Split(',');

            var testData = new RailTestData
            {
                DataType = values[0].Trim().ToUpper(),
                Value = values[1].Trim().ToUpper(),
                // Rake = int.Parse(values[2].Trim()),
                Rake = values[2].Trim().ToUpper(),
                WagonClass = values[3].Trim().ToUpper()
            };

            return testData;
        }

        /// <summary>
        /// Get all the rows where DataType = TruckRegistration
        /// </summary>
        /// <param name="testData">Data to parse</param>
        /// <returns>Array of rows that match the criteria</returns>
        public static List<string> ReturnAllTrainData(List<RailTestData> testData) =>
            testData.Where(item => item.DataType.ToLower().Equals("TrainRegistration".ToLower()))
                .Select(item => item.Value).ToList();

        public static List<string> ReturnAllWagonClass(List<RailTestData> testData) =>
           testData.Where(item => item.DataType.ToLower().Equals("TrainRegistration".ToLower()))
               .Select(item => item.WagonClass).ToList();

        /*       public static List<int> ReturnAllRakePosition(List<RailTestData> testData) =>
                   testData.Where(item => item.DataType.ToLower().Equals("TrainRegistration".ToLower()))
                       .Select(item => item.Rake).ToList();*/

        public static List<string> ReturnAllRakePosition(List<RailTestData> testData) =>
     testData.Where(item => item.DataType.ToLower().Equals("TrainRegistration".ToLower()))
         .Select(item => item.Rake).ToList();

        /// <summary>
        /// Print out the details for selected TestData record
        /// </summary>
        public void PrintDetails()
        {
            Console.WriteLine("\r\nTest Data");
            Console.WriteLine($"DataType: {DataType}");
            Console.WriteLine($"Value: {Value}");
            Console.WriteLine($"Rake: {Rake}");
            Console.WriteLine($"WagonClass: {WagonClass}");
        }

    }
}

