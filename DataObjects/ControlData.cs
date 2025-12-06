using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PERFAutomationTests.DataObjects
{
    /// <summary>
    /// Performance Test Data record.   Hold a line from the csv file
    /// </summary>
    public class ControlData
    {
        /// <summary>
        /// Machine we want to run the test against
        /// </summary>
        public string MachineToRunOn { get; private set; }

        /// <summary>
        /// User we want to urn the test for
        /// </summary>
        public string User { get; private set; }

        /// <summary>
        /// Delay we want before we actually start running the test
        /// </summary>
        public int DelayStartingByXSeconds { get; private set; }

        /// <summary>
        /// Do we actually want to run the test.  Y (in the file to run), Blank or N (in the file to skip over it)
        /// </summary>
        public bool Run { get; private set; }

        ControlData()
        {
        }

        /// <summary>
        /// Convert the file to ControlData 
        /// </summary>
        /// <param name="csvFile">Full Path of csv file to convert</param>
        /// <returns>List of ControlData created from the csv file</returns>
        public static List<ControlData> ConvertCSVToList(string csvFile) => File
            .ReadAllLines(csvFile)
            .Skip(1) // Header row
            .Select(ControlData.FromCSV)
            .ToList();

        /// <summary>
        /// Create a ControlData record from the passed in line.  It just loads the data in
        /// Validation is done once the correct record for the machine is found
        /// </summary>
        /// <param name="csvLine">Line from the csv file to convert to a ControlData record</param>
        /// <returns>ControlData record</returns>
        static ControlData FromCSV(string csvLine)
        {
            var values = csvLine.Split(',');

            var performanceTestData = new ControlData
            {
                MachineToRunOn = values[0].Trim().ToUpper(),
                User = values[1].Trim().ToUpper(),
                DelayStartingByXSeconds = int.Parse(values[2].Trim()),
                Run = values[3].Trim().ToUpper().Equals("Y")
            };

            return performanceTestData;
        }

        /// <summary>
        /// Print out the details for selected ControlData record
        /// </summary>
        public void PrintDetails()
        {
            Console.WriteLine("\r\nPerformance Test Data:");
            Console.WriteLine($"Machine To Run On: {MachineToRunOn}");
            Console.WriteLine($"User To Use: {User}");
            //Console.WriteLine($"Rego: {RegoLetter}");
            //Console.WriteLine($"Start From: {StartFrom}");
            //Console.WriteLine($"End After: {EndAfter}");
            //Console.WriteLine($"Step By: {StepBy}");
            Console.WriteLine($"Delay Start By X Seconds: {DelayStartingByXSeconds}");
            Console.WriteLine($"Run: {Run}\r\n\r\n");
        }

    }
}