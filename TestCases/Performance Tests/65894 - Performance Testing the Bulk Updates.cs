using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNForms.Controls;
using MTNUtilityClasses.Classes;
using DataObjects.LogInOutBO;
using DataObjects;
using System.IO;
using System;
using System.Linq;
using MTNForms.FormObjects;
using MTNDesktopFlaUI.Classes;
using MTNForms.FormObjects.General_Functions.Cargo_Enquiry;
using PERFAutomationTests.DataObjects;
using FlaUI.Core.Tools;
using System.Threading.Tasks;
using MTNForms.FormObjects.Yard_Functions.Road_Operations;
using MTNForms.Controls.Button;
using MTNGlobal;
using MTNGlobal.EnumsStructs;

namespace PERFAutomationTests.TestCases.Performance_Tests
{
    [TestClass, TestCategory(TestCategories.MTN)]
    public class TestCase65894 : MTNBase
    {

        TimingDetails _overallTimings = new TimingDetails();
        TimingDetails _sectionTimings = new TimingDetails();

        static string _csvFilePath = string.Empty;
        const string TerminalId = "MTNQ";


        static ControlData _controlData;

        const string DataSourceFullPath = @".\Data\BulkUpdates.csv";

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            BaseClassInitialize_New(testContext);

            var machineName = Environment.MachineName;

            GetControlData(testContext);

            if (!_controlData.Run)
                return;

            var performanceDataLocation =
                testContext.GetRunSettingValue("PerformanceTestingLocationEUPBulkUpdates");
            var fullPath = $"{performanceDataLocation}{machineName}.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            if (!Directory.Exists(@".\Data"))
                Directory.CreateDirectory(@".\Data");


            File.Copy(fullPath, DataSourceFullPath, true);

            if (!File.Exists(DataSourceFullPath))
                throw new Exception("File 'BulkUpdates.csv' does not exist in the Data directory");

            _csvFilePath = $"{saveDirectory}TimingsLog_{Environment.MachineName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.csv";


            Miscellaneous.WaitForSeconds(_controlData.DelayStartingByXSeconds + 61);  //120);

            Miscellaneous.GetCreateSaveCompareDirectoryName(testContext);

            // Delete the existing CSV file if it exists
            Miscellaneous.DeleteFile(_csvFilePath);

            // Create a header for the CSV file
            var header = "Start time of searching the cargo items,End time of searching the cargo items" +
                         ",Difference of time for searching the cargo items,Start time of updating the mark,End time of updating the mark" +
                         ",Difference of time for updating the mark,Total time taken for the whole process (seconds)\r\n";
            File.AppendAllText(_csvFilePath, header);
        }

        [TestInitialize]
        public new void TestInitialize()
        {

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


        [DataTestMethod]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV",
            DataSourceFullPath,
            "BulkUpdates#csv", DataAccessMethod.Sequential)]
        [TestMethod]
        public void PerformanceTestingTheBulkUpdates()
        {
            Console.WriteLine("************************* PerformanceTestingTheBulkUpdates");

            var bulkUpdatesTestData = new BulkUpdatesData();
            bulkUpdatesTestData.FromCSV(TestContext);

            Console.WriteLine($"Value: {bulkUpdatesTestData.Value}");

            if (int.TryParse(bulkUpdatesTestData.Value, out int numberOfExecutions))
            {
                for (int i = 0; i <= numberOfExecutions; i++)
                {

                    MTNInitialize();
                    ExecuteBulkUpdatesTest();
                    try
                    {
                        LogOut<MTNLogInOutBO>();
                    }

                    catch
                    {
                        MTNDesktop.theApp?.Close();
                    }
                    TestContext.AddResultFile(_csvFilePath);
                }
            }
            else
            {
                Console.WriteLine("Invalid Value for number of executions");
            }
        }
        /// <summary>
        /// Get the control data row based on machine name and column Run set to true
        /// </summary>
        static void GetControlData(TestContext testContext)
        {
            var performanceDataLocation = testContext.GetRunSettingValue("PerformanceTestingLocationEUPBulkUpdates");
            var fullPath = $"{performanceDataLocation}EUPBulkUpdatesControl.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            var performanceTestData =
            ControlData.ConvertCSVToList(fullPath);

            _controlData = performanceTestData.FirstOrDefault(c => c.MachineToRunOn == Environment.MachineName);

            _controlData?.PrintDetails();

        }
        /// <summary>
        /// Generating a random number
        /// </summary>
        static string GenerateNewId()
        {
            Random random = new Random();
            int randomNumber = random.Next(0, 100000);

            string formattedNumber = randomNumber.ToString("D5");

            return "BULK" + formattedNumber;
        }
        /// <summary>
        /// Test steps to execute
        /// </summary>
        private void ExecuteBulkUpdatesTest()
        {
            // Start time of searching the cargo items
            _overallTimings.SetStartTime();
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime()).
             WriteStartTime("Start time of searching the cargo items: ");

            FormObjectBase.MainForm.OpenCargoEnquiryFromToolbar();
            cargoEnquiryForm = new CargoEnquiryForm();

            Retry.WhileException(() =>
            {
                MTNControlBase.SetValueInEditTable(cargoEnquiryForm.tblSearchCriteria, "Cargo Type", "Paper", EditRowDataType.ComboBoxEdit, fromCargoEnquiry: true);
            }, TimeSpan.FromSeconds(30), null, true);

            Retry.WhileException(() =>
            {
                MTNControlBase.SetValueInEditTable(cargoEnquiryForm.tblSearchCriteria, "Terminal Area", "BUBS01", EditRowDataType.ComboBoxEdit, fromCargoEnquiry: true, doDownArrow: true, searchSubStringTo: 4);
            }, TimeSpan.FromSeconds(30), null, true);

            cargoEnquiryForm.DoToolbarClick(cargoEnquiryForm.SearchToolbar,
                (int)CargoEnquiryForm.Toolbar.SearcherToolbar.Search, "Search");

            // Timer is set to wait for the status bar total to be 5000
            WaitForStatusBarTotalToBe5000();

            _sectionTimings.SetEndTime()
                .SetDoFirstTotalToTrue()
                .WriteEndTime("End Time of searching the cargo items: ")
                .WriteDifference("Difference of time for searching the cargo items: ")
                .AppendToFile(_csvFilePath)
                .SetDoFirstTotalToFalse();

            // Start Time of updating the mark
            _sectionTimings.SetStartTime()
            .WriteStartTime("Start time of updating the mark: ");

            cargoEnquiryForm.DoToolbarClick(cargoEnquiryForm.MainToolbar,
            (int)CargoEnquiryForm.Toolbar.MainToolbar.SelectAll, "Select All");

            Miscellaneous.WaitForSeconds(5);

            cargoEnquiryForm.DoToolbarClick(cargoEnquiryForm.MainToolbar,
                (int)CargoEnquiryForm.Toolbar.MainToolbar.Edit, "Edit");

            Miscellaneous.WaitForMinutes(2);
            string newMark = GenerateNewId();

            cargoEnquiryForm.CargoEnquiryGeneralTab();
            MTNControlBase.SetValueInEditTable(cargoEnquiryForm.tblGeneralEdit, @"Mark", newMark);

            cargoEnquiryForm.DoToolbarClick(cargoEnquiryForm.MainToolbar,
                            (int)CargoEnquiryForm.Toolbar.MainToolbar.Save, "Save");

            Miscellaneous.WaitForSeconds(10);

            cargoEnquiryForm.CargoEnquiryComboEdit();
            cargoEnquiryForm.btnOK.DoClick();

            Miscellaneous.WaitForMinutes(12);
            
            // Validate the updated details
            cargoEnquiryForm.SetFocusToForm();
            cargoEnquiryForm.CargoEnquiryGeneralTab();

            MTNControlBase.ValidateValueInEditTable(cargoEnquiryForm.tblGeneralEdit, @"Mark", newMark);
            cargoEnquiryForm.CloseForm();

            // End time of updating the marks
            _sectionTimings.SetEndTime()
          .WriteEndTime("End Time of updating the marks: ")
          .WriteDifference("Difference of time for updating the marks: ")
          .AppendToFile(_csvFilePath);

            // End Time taken for Whole Process
            _overallTimings.SetEndTime(_sectionTimings.GetEndTime())
                    //.SetDoFirstTotalToTrue()
                    .WriteDifference("Total time taken for the whole process: ")
                    .AppendToFileOverall(_csvFilePath)
                    .SetDoFirstTotalToTrue();

        }

      /*  /// <summary>
        /// This method will get the value from the edit table on the cargo enquiry form by waiting max 20 minutes and exit if the value is found
        /// </summary>
        public void WaitForValueToAppear(string newMark)
        {
            const int timeoutInMinutes = 15; // 15 minutes
            const int checkIntervalInSeconds = 30; // 30 seconds
            int elapsedTime = 0;

            while (elapsedTime < timeoutInMinutes * 60)
            {
                string mark = MTNControlBase.GetValueInEditTable(cargoEnquiryForm.tblGeneralEdit, @"Mark");

                if (mark == newMark)
                {
                    break;
                }

                // Wait for the specified interval before checking again
                Task.Delay(checkIntervalInSeconds * 1000).Wait();
                elapsedTime += checkIntervalInSeconds;
            }

            if (elapsedTime >= timeoutInMinutes * 60)
            {
                throw new TimeoutException("The mark was not found in the edit table after waiting for 15 minutes.");
            }

        }
        /// <summary>
        /// This method will get the value from the edit table on the cargo enquiry form by waiting max 20 minutes and exit if the value is found
        /// </summary>
        public void WaitForTableToAppear(string newMark)
        {
            const int timeoutInMinutes = 15; // 15 minutes
            const int checkIntervalInSeconds = 30; // 30 seconds
            int elapsedTime = 0;

            while (elapsedTime < timeoutInMinutes * 60)
            {
                cargoEnquiryForm.CargoEnquiryGeneralTab();
                MTNControlBase.SetValueInEditTable(cargoEnquiryForm.tblGeneralEdit, @"Mark", newMark);

                string mark = MTNControlBase.GetValueInEditTable(cargoEnquiryForm.tblGeneralEdit, @"Mark");

                if (mark == newMark)
                {
                    break;
                }

                // Wait for the specified interval before checking again
                Task.Delay(checkIntervalInSeconds * 1000).Wait();
                elapsedTime += checkIntervalInSeconds;
            }

            if (elapsedTime >= timeoutInMinutes * 60)
            {
                throw new TimeoutException("The mark was not found in the edit table after waiting for 15 minutes.");
            }

        }
*/
        /// <summary>
        /// This method will wait until the status bar total is 5000
        /// </summary>
        public void WaitForStatusBarTotalToBe5000()
        {
            const int timeoutInMinutes = 15; // 15 minutes
            const int checkIntervalInSeconds = 5; // 5 seconds
            int elapsedTime = 0;
            var mismatchFound = string.Empty;

            while (elapsedTime < timeoutInMinutes * 60)
            {
                // Check the status bar total
                cargoEnquiryForm.CheckStatusBarTotal(@"2125", 5000, ref mismatchFound);

                // If no mismatch is found, the total is 5000
                if (string.IsNullOrEmpty(mismatchFound))
                {
                    break;
                }

                // Wait for the specified interval before checking again
                Task.Delay(checkIntervalInSeconds * 1000).Wait();
                elapsedTime += checkIntervalInSeconds;
            }

            if (elapsedTime >= timeoutInMinutes * 60)
            {
                // Throw an exception if the total was not 5000 within the timeout period
                throw new TimeoutException("The status bar total did not reach 5000 after waiting for 15 minutes.");
            }
        }


    }

}
