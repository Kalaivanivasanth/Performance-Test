using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNForms.Controls;
using MTNUtilityClasses.Classes;
using DataObjects.LogInOutBO;
using DataObjects;
using MTNForms.FormObjects.Yard_Functions.Work_Order;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MTNForms.FormObjects;
using PERFAutomationTests.DataObjects;
using MTNGlobal.EnumsStructs;
using FlaUI.Core.Tools;

namespace PERFAutomationTests.TestCases.Performance_Tests
{
	[TestClass, TestCategory(TestCategories.MTN)]
	public class TestCase66688 : MTNBase
	{
		WorkOrderOperationsForm _workOrderOperationsForm;
		ScanAppShipLoadReceive scanAppShipLoad;

		TimingDetails _overallTimings = new TimingDetails();
		TimingDetails _sectionTimings = new TimingDetails();

		static ControlData _controlData;

		const string TerminalId = "MTNQ";
		const string DataSourceFullPath = @".\Data\EUPScanAppShipLoad.csv";

		static string _csvFilePath = string.Empty;

		[ClassInitialize]
		public static void ClassInitialize(TestContext testContext)
		{
			BaseClassInitialize_New(testContext);

			GetControlData(testContext);

			if (!_controlData.Run)
				return;

			var machineName = Environment.MachineName;
			var performanceDataLocation = testContext.GetRunSettingValue("PerformanceTestingLocationEUPScanAppShipLoad");
			var fullPath = $"{performanceDataLocation}{machineName}.csv";
			Console.WriteLine($"Control data fullPath: {fullPath}");

			if (!Directory.Exists(@".\Data"))
				Directory.CreateDirectory(@".\Data");

			File.Copy(fullPath, DataSourceFullPath, true);

			if (!File.Exists(DataSourceFullPath))
				throw new Exception("File 'EUPScanAppShipLoad.csv' does not exist in the Data directory");

			_csvFilePath = $"{saveDirectory}TimingsLog_{Environment.MachineName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.csv";

			var jmeterPath =
						   $"{testContext.GetRunSettingValue("PerformanceTestingLocationEUPScanAppShipLoad")}EUPScanAppShipLoad.jmx";
			StartJMeter(jmeterPath);

			Miscellaneous.WaitForSeconds(_controlData.DelayStartingByXSeconds + 61);

			Miscellaneous.GetCreateSaveCompareDirectoryName(testContext);

			// Delete the existing CSV file if it exists
			Miscellaneous.DeleteFile(_csvFilePath);

			// Create a header for the CSV file
			var header = "Start time of searching the Ship Job with Remaining Quanity as 500,End time of searching the Ship Job with Remaining Quanity as 500,Difference of time searching the Ship Job with Remaining Quanity as 500";

			File.AppendAllText(_csvFilePath, header);

		}

		[TestInitialize]
		public new void TestInitialize()
		{
			Console.WriteLine("********TestInitialize");
			MTNInitialize();
		}

		[TestCleanup]
		public new void TestCleanup()
		{
			if (!string.IsNullOrEmpty(_csvFilePath))
				TestContext.AddResultFile(_csvFilePath);
			base.TestCleanup();
		}

		void MTNInitialize()
		{
			Console.WriteLine("********MTNInitialize - Start");
			Console.WriteLine($"user: {_controlData.User}");
			TestRunDO.GetInstance().SetDoResetConfigsToFalse();
			TestRunDO.GetInstance().SetKillBPGToFalse();
			LogInto<MTNLogInOutBO>(_controlData.User, terminal: TerminalId);
			Console.WriteLine("********MTNInitialize - End");
		}

		/// <summary>
		/// Performance Testing the EUPScanAppShipLoad
		/// </summary>
		[TestMethod]
		public void PerformanceTestingTheEUPScanAppShipLoad()
		{
			Console.WriteLine("************************* PerformanceTestingTheEUPScanAppShipLoad");
		    scanAppShipLoad = new ScanAppShipLoadReceive();
			scanAppShipLoad.FromCSV(TestContext);
			Console.WriteLine($"DataType: {scanAppShipLoad.DataType}");
			Console.WriteLine($"VoyageCode: {scanAppShipLoad.VoyageCode}");
			Console.WriteLine($"JobSheet: {scanAppShipLoad.JobSheet}");
			Console.WriteLine($"CargoCode: {scanAppShipLoad.CargoCode}");
			Console.WriteLine($"CargoItems: {scanAppShipLoad.CargoItems}");

			// 2. Open WorkOrderOperationsForm in Ship mode
			Console.WriteLine("Opening Work Order Operations form...");
			Retry.WhileException(() =>
			{
				FormObjectBase.MainForm.OpenWorkOrderOperationsFromToolbar();
			}, TimeSpan.FromMinutes(1), null, true);

			Retry.WhileException(() =>
			{
				_workOrderOperationsForm = new WorkOrderOperationsForm($"{WorkOrderOperationsForm.FormTitle} {TerminalId}");
			}, TimeSpan.FromMinutes(1), null, true);

			Retry.WhileException(() =>
			{
				_workOrderOperationsForm.cmbOperationMode.SetValue("Ship");
			}, TimeSpan.FromMinutes(1), null, true);

			_workOrderOperationsForm.chkFilterCriteria.DoClick();
			_workOrderOperationsForm.GetFilterCriteria();

			_workOrderOperationsForm.cmbShiftFrom.SetValue(@" ");
			_workOrderOperationsForm.cmbShiftTo.SetValue(@" ");

			//Start time of searching the Ship Job with Remaining Quanity as 500
			_overallTimings.SetStartTime();
			_sectionTimings.SetStartTime(_overallTimings.GetStartTime())
				.WriteStartTime("Start time of searching the Ship Job with Remaining Quanity as 500: ");
			
			WaitForRemainingQuantityToUpdate();

			_sectionTimings.SetEndTime()
			.SetDoFirstTotalToTrue()
			.WriteEndTime("End time of searching the Ship Job with Remaining Quanity as 500: ")
			.WriteDifference("Difference of time searching the Ship Job with Remaining Quanity as 500: ")
			.AppendToFile(_csvFilePath)
			.SetDoFirstTotalToFalse();
		}

		/// <summary>
		/// Wait for the remaining quantity to update in the Allocated tab table.
		/// </summary>
		/// <param name="expectedRemaining"></param>
		/// <param name="timeoutMinutes"></param>
		/// <param name="pollIntervalSeconds"></param>
		/// <exception cref="TimeoutException"></exception>
		public void WaitForRemainingQuantityToUpdate()
		{
			// 4. Poll every 2 minutes for up to 60 minutes or until remaining quantity is met
			const int timeoutInMinutes = 60; // 60 minutes
			const int checkIntervalInSeconds = 120; // 120 seconds
			int elapsedTime = 0;

			while (elapsedTime < timeoutInMinutes * 60)
			{
				Retry.WhileException(() =>
				{
					_workOrderOperationsForm.GetTabTableGeneric("Allocated");
				}, TimeSpan.FromMinutes(1), null, true);

				_workOrderOperationsForm.btnSearch.DoClick();

				bool rowFound = MTNControlBase.FindClickRowInTable(_workOrderOperationsForm.TabGeneric.TableWithHeader.GetElement(),
				$"Work Order^{scanAppShipLoad.VoyageCode}~Remaining Quantity^500", doAssert: false);

				if (rowFound)
				{
					// Row is found, exit the loop
					break;
				}

				// Wait for the specified interval before checking again
				Task.Delay(checkIntervalInSeconds * 1000).Wait();
				elapsedTime += checkIntervalInSeconds;
			}

			if (elapsedTime >= timeoutInMinutes * 60)
			{
				throw new TimeoutException("The row was not found in the table after waiting for 60 minutes.");
			}

		}

		/// <summary>
		/// Get the control data row based on machine name and column Run set to true
		/// </summary>
		static void GetControlData(TestContext testContext)
		{
			var performanceDataLocation = testContext.GetRunSettingValue("PerformanceTestingLocationEUPScanAppShipLoad");
			var fullPath = $"{performanceDataLocation}EUPScanAppShipLoadControl.csv";
			Console.WriteLine($"fullPath: {fullPath}");

			var performanceTestData =
				 ControlData.ConvertCSVToList(fullPath);

			_controlData = performanceTestData.FirstOrDefault(c => c.MachineToRunOn == Environment.MachineName);
			_controlData?.PrintDetails();
		}
	}
}
