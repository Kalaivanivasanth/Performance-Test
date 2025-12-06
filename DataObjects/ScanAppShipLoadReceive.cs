using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace PERFAutomationTests.DataObjects
{
	public class ScanAppShipLoadReceive
	{
		public string DataType { get; set; }
		public string VoyageCode { get; set; }
		public string JobSheet { get; set; }
		public string CargoCode { get; set; }
		public string CargoItems { get; set; }

		public ScanAppShipLoadReceive() { }

		public void FromCSV(TestContext testContext)
		{

			DataType = testContext.DataRow[0].ToString();
			VoyageCode = testContext.DataRow[1].ToString();
			JobSheet = testContext.DataRow[2].ToString();
			CargoCode = testContext.DataRow[3].ToString();
			CargoItems = testContext.DataRow[4].ToString();

			PrintOutAllDetails();
		}

		public void PrintOutAllDetails()
		{
			Console.WriteLine("\r\n\r\nScan App Ship Load Information");
			Console.WriteLine($"Data Type: {DataType}");
			Console.WriteLine($"VoyageCode: {VoyageCode}");
			Console.WriteLine($"JobSheet: {JobSheet}");
			Console.WriteLine($"CargoCode: {CargoCode}");
			Console.WriteLine($"CargoItems: {CargoItems}");

		}

	}
}

