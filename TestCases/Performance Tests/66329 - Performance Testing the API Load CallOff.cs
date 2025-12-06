using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNForms.Controls;
using MTNUtilityClasses.Classes;
using DataObjects.LogInOutBO;
using DataObjects;
using System.IO;
using System;
using System.Linq;
using FlaUI.Core.Tools;
using PERFAutomationTests.DataObjects;
using MTNForms.FormObjects;
using MTNForms.FormObjects.EDI_Functions;
using System.Threading.Tasks;
using MTNGlobal.EnumsStructs;

namespace PERFAutomationTests.TestCases.Performance_Tests
{
    [TestClass, TestCategory(TestCategories.MTN)]
    public class TestCase66329 : MTNBase
    {
        EDIOperationsForm _ediOperationsForm;

        TimingDetails _overallTimings = new TimingDetails();
        TimingDetails _sectionTimings = new TimingDetails();

        static string _csvFilePath = string.Empty;
        const string TerminalId = "MTNQ";

        static ControlData _controlData;

        const string DataSourceFullPath = @".\Data\APILoadCallOff.csv";

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            BaseClassInitialize_New(testContext);

            var machineName = Environment.MachineName;

            GetControlData(testContext);

            if (!_controlData.Run)
                return;

            var performanceDataLocation =
                testContext.GetRunSettingValue("PerformanceTestingLocationEUPAPILoadCallOff");
            var fullPath = $"{performanceDataLocation}{machineName}.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            if (!Directory.Exists(@".\Data"))
                Directory.CreateDirectory(@".\Data");

            File.Copy(fullPath, DataSourceFullPath, true);

            if (!File.Exists(DataSourceFullPath))
                throw new Exception("File 'APILoadCallOff.csv' does not exist in the Data directory");

            _csvFilePath = $"{saveDirectory}TimingsLog_{Environment.MachineName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.csv";

            var jmeterPath =
                $"{testContext.GetRunSettingValue("PerformanceTestingLocationEUPAPILoadCallOff")}EUPAPILoadCallOff.jmx";
            StartJMeter(jmeterPath);

            Miscellaneous.WaitForSeconds(_controlData.DelayStartingByXSeconds + 61);

            Miscellaneous.GetCreateSaveCompareDirectoryName(testContext);

            // Delete the existing CSV file if it exists
            Miscellaneous.DeleteFile(_csvFilePath);

            // Create a header for the CSV file
            var header = "Start time of searching the CallOff file which is DB Loaded,End time of searching the CallOff file which is DB Loaded,Difference of time searching the CallOff file which is DB Loaded";
                            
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

        [TestMethod]
        public void PerformanceTestingTheAPILoadCallOff()
        {
            Console.WriteLine("************************* PerformanceTestingTheAPILoadCallOff");

            var loadCallOffData = new APILoadCallOffData();
            loadCallOffData.FromCSV(TestContext);
            Console.WriteLine($"DataType: {loadCallOffData.DataType}");
            Console.WriteLine($"Value: {loadCallOffData.Value}");
            var lastMessageNumber = GetLastMessageNumberFromCSV(DataSourceFullPath);
            Console.WriteLine($"Last Message Number: {lastMessageNumber}");
            ExecuteTestForWorkOrderId(lastMessageNumber);

            TestContext.AddResultFile(_csvFilePath);

        }

        /// <summary>
        /// Get the control data row based on machine name and column Run set to true
        /// </summary>
        static void GetControlData(TestContext testContext)
        {
            var performanceDataLocation = testContext.GetRunSettingValue("PerformanceTestingLocationEUPAPILoadCallOff");
            var fullPath = $"{performanceDataLocation}EUPAPILoadCallOffControl.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            var performanceTestData =
            ControlData.ConvertCSVToList(fullPath);

            _controlData = performanceTestData.FirstOrDefault(c => c.MachineToRunOn == Environment.MachineName);

            _controlData?.PrintDetails();
        }

        /// <summary>
        /// Test steps to execute
        /// </summary>
        /// <param name="messageNumber">MessageNumber to run for</param>
        private void ExecuteTestForWorkOrderId(string messageNumber)
        {
            // Open EDI Operations form
            Console.WriteLine("Opening EDI Operations form...");
            FormObjectBase.MainForm.OpenEDIOperationsFromToolbar();
            Retry.WhileException(() =>
            {
                _ediOperationsForm = new EDIOperationsForm($"{EDIOperationsForm.FormTitle} {TerminalId}");
            }, TimeSpan.FromSeconds(30), null, true);

            MTNControlBase.SetValueInEditTable(_ediOperationsForm.tblEDISearch, @"Data Type", @"CallOff",
            rowDataType: EditRowDataType.ComboBox);

            MTNControlBase.SetValueInEditTable(_ediOperationsForm.tblEDISearch, @"Message Number", $"WO{messageNumber}",
            rowDataType: EditRowDataType.Text);

            //Start time of searching the CallOff file which is DB Loaded
            _overallTimings.SetStartTime();
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
                .WriteStartTime("Start time of searching the CallOff file which is DB Loaded: ");

            WaitForRowToAppear($"WO{messageNumber}");

            _sectionTimings.SetEndTime()
                .SetDoFirstTotalToTrue()
                .WriteEndTime("End time of searching the CallOff file which is DB Loaded: ")
                .WriteDifference("Difference of time searching the CallOff file which is DB Loaded: ")
                .AppendToFile(_csvFilePath)
                .SetDoFirstTotalToFalse();
        }

        /// <summary>
        /// This method will check if the row is found on the EDI operations form lopping every 5min for max 2 hours and exit if the row not found
        /// </summary>
        /// <param name="messageNumber"></param>
        /// <exception cref="TimeoutException"></exception>
        public void WaitForRowToAppear(string messageNumber)
        {
            const int timeoutInMinutes = 120; // 2 hours
            const int checkIntervalInMinutes = 5; // 5 minutes
            int elapsedTime = 0;
            string rowFound = string.Empty;

            while (elapsedTime < timeoutInMinutes)
            {
                try
                {
                    _ediOperationsForm.DoSearch();

                    rowFound = _ediOperationsForm.TblMessages.FindClickRow(
                        [$"Status^DB Loaded~Message Number^{messageNumber}" ],
                        clickType: ClickType.Click, doAssert: false);
                    

                    Console.WriteLine($"Row found: {rowFound}");

                    if (string.IsNullOrEmpty(rowFound))
                    {
                        // Row is found, exit the loop
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception during search: {ex.Message}");
                }

                // Wait for the specified interval before checking again
                Task.Delay(checkIntervalInMinutes * 60 * 1000).Wait();
                elapsedTime += checkIntervalInMinutes;
            }

            if (!string.IsNullOrEmpty(rowFound) && elapsedTime >= timeoutInMinutes)
            {
                throw new TimeoutException("The row was not found in the table after waiting for 2 hours.");
            }

            _ediOperationsForm.CloseForm();
        }

        /// <summary>
        /// Get the last message number from the CSV file
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private static string GetLastMessageNumberFromCSV(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            if (lines.Length < 2) // Ensure there's at least a header and one data row
            {
                throw new InvalidOperationException("CSV file does not contain enough data.");
            }

            var lastLine = lines.Last();
            var values = lastLine.Split(',');

            return values.Length > 1 ? values[1].Trim() : throw new InvalidOperationException("Invalid CSV format.");
        }
    }
}



