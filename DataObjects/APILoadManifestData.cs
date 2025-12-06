using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PERFAutomationTests.DataObjects
{
    public class APILoadManifestData
    {
        public string DataType { get; set; }
        public string Value { get; set; }
        public string ManifestCargoGroupsToCreate { get; set; }
        public string ManifestItemsToCreate { get; set; }

        public APILoadManifestData() { }

        public void FromCSV(TestContext testContext)
        {
            DataType = testContext.DataRow[0].ToString();
            Value = testContext.DataRow[1].ToString();
            ManifestCargoGroupsToCreate = testContext.DataRow[2].ToString();
            ManifestItemsToCreate = testContext.DataRow[3].ToString();

            PrintOutAllDetails();
        }

        public void PrintOutAllDetails()
        {
            Console.WriteLine("\r\n\r\nAPI Load Manifest Information");
            Console.WriteLine($"DataType: {DataType}");
            Console.WriteLine($"Value: {Value}");
            Console.WriteLine($"ManifestCargoGroupsToCreate: {ManifestCargoGroupsToCreate}");
            Console.WriteLine($"ManifestItemsToCreate: {ManifestItemsToCreate}");
        }
    }
}