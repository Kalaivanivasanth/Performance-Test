using System;
using System.IO;
using FluentAssertions.Equivalency;
using LINQtoCSV;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNUtilityClasses.Classes;
using PERFAutomationTests.TestCases.Performance_Tests;

namespace PERFAutomationTests.TestCases.Playground
{
    //[TestClass, TestCategory(TestCategories.MTN)]
    public class DataSourceTesting : MTNBase
    {
        /*WorkOrderEnquiryForm _workOrderEnquiryForm;
        WorkOrderOperationsForm _workOrderOperationsForm;
        ConfirmationFormYesNo _confirmationFormYesNo;
        RoadGatePickerForm _roadGatePickerForm;
        NewWorkOrderForm _newWorkOrderForm;*/

        private const string MachineName = "NAVMH5C";

        const string DataSourceFullPath = @".\Data\RailRelease.csv";

        static ControlData _controlData;

        int _count = 0;

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            BaseClassInitialize_New(testContext);
            
            GetControlData();

            /*if (!_controlData.Run)
                return;*/

            var performanceDataLocation =
                testContext.GetRunSettingValue("PerformanceTestingLocationEUPRailProcessRelease");
            var fullPath = $"{performanceDataLocation}{MachineName}.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            if (!Directory.Exists(@".\Data"))
                Directory.CreateDirectory(@".\Data");

            File.Copy(fullPath, DataSourceFullPath, true);
        }

        [TestInitialize]
        public new void TestInitialize()
        {
            

        }

        [TestCleanup]
        public new void TestCleanup()
        {
            //TestContext.AddResultFile(_csvFilePath);
            // base.TestCleanup();
        }


        void MTNInitialize()
        {

            /*_csvFilePath = $"{saveDirectory}TimingsLog_{Environment.MachineName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.csv";

            GetPerformanceDataForMachineName();

            // Delay the start of the run
            if (_performanceTestData.DelayStartingByXSeconds > 0)
                Miscellaneous.WaitForSeconds(_performanceTestData.DelayStartingByXSeconds);

            TestRunDO.GetInstance().SetKillBPGToFalse();
            LogInto<MTNLogInOutBO>(_performanceTestData.User, terminal:TerminalId);

            Miscellaneous.GetCreateSaveCompareDirectoryName(TestContext);

            // Delete the existing CSV file if it exists
            Miscellaneous.DeleteFile(_csvFilePath);

            // Create a header for the CSV file
            var header = "Start time of actioning the Work Order,End time of actioning the Work Order" +
                            ",Difference of time to action the work order,startTime of Truck Gate In Process," +
                            "endTime to enter Registration details,Difference of time to enter registration details," +
                            "startTime before save,End Time after save,Time for Big Save,endTime of the Truck Gate In Process," +
                            "Total time for the Truck Gate in Process,Start time to assign the jobs to gangs,End time to assign the jobs to gangs," +
                            "Total time taken to assign jobs to gangs,Start time to process the road exit,End time to process the road exit," +
                            "Total time taken to process the road exit (seconds),Total time taken for the whole process (seconds)\r\n";
            File.AppendAllText(_csvFilePath, header );*/

        }

        /*[DataTestMethod]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV",
            DataSourceFullPath,
            $"RailRelease#csv", DataAccessMethod.Sequential)]*/
        [TestMethod]
        public void PerformanceTestingGateInProcess()
        {
            var data = new RailReleaseData();
            data.FromCSV(TestContext);
            data.PrintOutAllDetails();

            _count++;
            Assert.IsFalse(data.Rake == "2", " **************Asserting as data.Rake = 2 **************");
        }
        public void PerformanceTestingGateInProcessUsingWorkOrders()
        {

           /*RailReceiveReleaseData data;
            /*try
            {#1#
                data = new RailReceiveReleaseData
                {
                    DataType = TestContext.DataRow[0].ToString(),
                    Value = TestContext.DataRow[1].ToString(),
                    Rake = TestContext.DataRow[2].ToString(),
                    WagonClass = TestContext.DataRow[3].ToString(),
                };
            /*}
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }#1#*/
            var data = new RailReleaseData();
            data.FromCSV(TestContext);
            
            
            data.PrintOutAllDetails();

            _count++;
            Assert.IsFalse(data.Rake == "2", " **************Asserting as data.Rake = 2 **************");
            
        }



        static void GetControlData()
        {
            /*var performanceDataLocation = TestContext.GetRunSettingValue("PerformanceTestingLocationEUPRailProcessRelease");
            var fullPath = $"{performanceDataLocation}EUPRailProcessReleaseControl.csv";
            Console.WriteLine($"fullPath: {fullPath}");

            var performanceTestData =
                ControlData.ConvertCSVToList(fullPath);

            _controlData = performanceTestData.FirstOrDefault(c => c.MachineToRunOn == _machineName);

            _controlData?.PrintDetails();*/

        }


    }

    public class RailReleaseData
    {
        [CsvColumn(FieldIndex = 1, CanBeNull = false)]
        public string DataType { get; set; }
     
        [CsvColumn(FieldIndex = 2, CanBeNull = false)]
        public string Value { get; set; }

        [CsvColumn(Name ="rake", FieldIndex = 3, CanBeNull = false)]
        public string Rake { get; set; }
        /*{
            get => Rake; 
            set
            {
                Assert.IsTrue(!string.IsNullOrEmpty(value));
                Rake = value;
                
            }
            
        }*/
        
        [CsvColumn(FieldIndex = 4, CanBeNull = false)]
        public string WagonClass { get; set; }
        
        /*public static RailReceiveReleaseData FromCSV(string csvLine)
        {
            string[] values = csvLine.Split(',');

            RailReceiveReleaseData clientToUpgrade = new RailReceiveReleaseData();

            clientToUpgrade.DataType = values[0];
            clientToUpgrade.Value = values[1];
            clientToUpgrade.Rake = values[2];
            clientToUpgrade.WagonClass = values[3];
           
            return clientToUpgrade;
        }*/
        
        public RailReleaseData() {}
        
        public void FromCSV(TestContext testContext)
        {
            
            DataType = testContext.DataRow[0].ToString();
            Value = testContext.DataRow[1].ToString();
            Rake = testContext.DataRow[2].ToString();
            WagonClass = testContext.DataRow[3].ToString();
            
            PrintOutAllDetails();
        }
        
      


        public void PrintOutAllDetails()
        {
            Console.WriteLine("\r\n\r\nRail Release Information");
            Console.WriteLine($"Data Type: {DataType}");
            Console.WriteLine($"Value: {Value}");
            Console.WriteLine($"Rake: {Rake}");
            Console.WriteLine($"Wagon Class: {WagonClass}");
           


        }
        
    }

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

        ControlData() { }

        /// <summary>
        /// Convert the file to ControlData 
        /// </summary>
        /// <param name="csvFile">Full Path of csv file to convert</param>
        /// <returns>List of ControlData created from the csv file</returns>
        /*public static List<ControlData> ConvertCSVToList(string csvFile) => File
                .ReadAllLines( csvFile)
                .Skip(1) // Header row
                .Select(ControlData.FromCSV)
                .ToList();*/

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


