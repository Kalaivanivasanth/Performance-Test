using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNUtilityClasses.Classes;

namespace PERFAutomationTests.TestCases.Playground
{
    //[TestClass, TestCategory(TestCategories.MTN)]
    public class DateTesting : MTNBase
    {
        /*WorkOrderEnquiryForm _workOrderEnquiryForm;
        WorkOrderOperationsForm _workOrderOperationsForm;
        ConfirmationFormYesNo _confirmationFormYesNo;
        RoadGatePickerForm _roadGatePickerForm;
        NewWorkOrderForm _newWorkOrderForm;*/

        TimingDetails _overallTimings = new TimingDetails();
        TimingDetails _sectionTimings = new TimingDetails();
        TimingDetails _gateInTimings = new TimingDetails();

        string _csvFilePath = string.Empty;
        const string TerminalId = "MTNQ";

        //ControlData _performanceTestData;

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext) => BaseClassInitialize_New(testContext);
        
        [TestInitialize]
        public new void TestInitialize() {  }
        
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

        [TestMethod]
        public void PerformanceTestingGateInProcessUsingWorkOrders()
        {

            _overallTimings.SetStartTime();
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
                .WriteStartTime("Start time of actioning the Work Order: ");
            
            Miscellaneous.WaitForSeconds(1);
            
            _sectionTimings.SetEndTime()
                .WriteEndTime("End time of actioning the Work Order: ")
                .WriteDifference("Difference of time to action the Work Order: ")
                .AppendToFile(_csvFilePath);

          
        }

        /// <summary>
        /// Test steps to execute
        /// </summary>
        /// <param name="vehicleId">Vehicle to run for</param>
        /*private void ExecuteTestForWorkOrderId(string vehicleId)
         {
             //Start Time to action the work order using Work Order Enquiry form
            _overallTimings.SetStartTime();
            _sectionTimings.SetStartTime(_overallTimings.GetStartTime())
                .WriteStartTime("Start time of actioning the Work Order: ");

             _workOrderEnquiryForm = MainFormToolbarWorkOrderEnquiry(TerminalId);

             _workOrderEnquiryForm.txtWorkOrderId.SetValue($"WO{vehicleId}");

             _workOrderEnquiryForm.lstStatus.BtnAllLeft.DoClick();
             _workOrderEnquiryForm.lstStatus.MoveItemsBetweenList(_workOrderEnquiryForm.lstStatus.LstLeft,
                 new[] { "Pending Approval" });
             _workOrderEnquiryForm.DoSearch();

             MTNControlBase.FindClickRowInTable(_workOrderEnquiryForm.tblData,
                 $"Work Order #^WO{vehicleId}~Work Order Description^Receive Cargo - Road Task #1",
                 ClickType.ContextClick);
             _workOrderEnquiryForm.ContextMenuSelect(@"Set Approved");

             _workOrderEnquiryForm.DoEdit();
             _newWorkOrderForm = new NewWorkOrderForm($"Cargo Work Order New Screen {TerminalId}");
             _newWorkOrderForm.btnSave.DoClick();

             MTNControlBase.FindClickRowInTable(_workOrderEnquiryForm.tblData,
                 $"Work Order #^WO{vehicleId}~Work Order Description^Receive Cargo - Road Task #1",
               ClickType.ContextClick);

             _workOrderEnquiryForm.ContextMenuSelect("Action Task | Receive Cargo - Road Task #1");

             //End time to action the work order  using Work Order Enquiry form
             _sectionTimings.SetEndTime()
                 .WriteEndTime("End time of actioning the Work Order: ")
                 .WriteDifference("Difference of time to action the Work Order: ")
                 .AppendToFile(_csvFilePath);

             //Start time of the gate in process
            _gateInTimings.SetStartTime()
                .WriteStartTime("Start Time of Truck Gate In Process:");
            _sectionTimings.SetStartTime(_gateInTimings.GetStartTime())
                .WriteStartTime("Start Time of Enter Rego Details:");

             roadGateForm = MainFormToolbarRoadGate(TerminalId);
             roadGateForm.SetRegoCarrierGate(vehicleId);
             roadGateForm.txtNewItem.SetValue("VBS" + vehicleId);

             _roadGatePickerForm = new RoadGatePickerForm("Picker");
             _roadGatePickerForm.chkMatchPrenotesByBookingItem.DoClick();
             _roadGatePickerForm.btnSelectAll.DoClick();
             _roadGatePickerForm.btnCreateJobsForSelected.DoClick();

             //End time to enter the rego details and create jobs for selected items
            _sectionTimings.SetEndTime()
                 .WriteEndTime("endTime to enter Registration details:")
                 .WriteDifference("Difference of time to enter registration details:")
                 .AppendToFile(_csvFilePath);

             //Start time before big save on the road gate form
             _sectionTimings.SetStartTime()
                 .WriteStartTime("Start Time before save:");

             roadGateForm.btnSave.DoClick();

             //End time before big save on the road gate form
             _sectionTimings.SetEndTime()
                 .WriteEndTime("End Time after save:")
                 .WriteDifference("Difference of time for the Big Save:")
                 .AppendToFile(_csvFilePath);

             roadGateForm.CloseForm();

             //End time of the gate in process
            _gateInTimings.SetEndTime()
                 .WriteEndTime("End Time of the Truck Gate In Process:")
                 .WriteDifference("Difference of time for the Truck Gate in Process:")
                 .AppendToFile(_csvFilePath);

             //Assigning jobs to gangs using WO Opeartions form
            _sectionTimings.SetStartTime()
                 .WriteStartTime("Start time to assign the jobs to gangs:");

             _workOrderEnquiryForm.SetFocusToForm();
             _workOrderEnquiryForm.DoWorkOrderOperations();

             _workOrderOperationsForm = new WorkOrderOperationsForm($"Work Order Operations {terminalId}");

             _workOrderOperationsForm.SetFocusToForm();
             _workOrderOperationsForm.cmbOperationMode.SetValue(@"Road");
             _workOrderOperationsForm.GetTabTableGeneric(@"Unallocated");
             MTNControlBase.FindClickRowInTable(_workOrderOperationsForm.tblGeneric, @"Job Type^Receive Cargo - Road~Vehicle Id^" + vehicleId + "", ClickType.ContextClick, rowHeight: 16);
             _workOrderOperationsForm.ContextMenuSelect(@"Allocate to job sheet...|ROADGANG");

             _confirmationFormYesNo = new ConfirmationFormYesNo(@"Allocate to job sheet...");
             _confirmationFormYesNo.btnYes.DoClick();

             // End Time processing for jobs to gangs
             _sectionTimings.SetEndTime()
                 .WriteEndTime("End time to assign the jobs to gangs:")
                 .WriteDifference("Total time taken to assign jobs to gangs:")
                 .AppendToFile(_csvFilePath);

             _workOrderOperationsForm.CloseForm();
             _workOrderEnquiryForm.SetFocusToForm();
             _workOrderEnquiryForm.CloseForm();

             //Start time for processing the Road Exit
             _sectionTimings.SetStartTime()
                 .WriteStartTime("Start time to process the road exit:");

             Miscellaneous.WaitForSeconds(25);
             roadOperationsForm = MainFormToolbarRoadOperations(terminalId);

             MTNControlBase.FindClickRowInTable(roadOperationsForm.tblYard, "Vehicle Id^" + vehicleId, rowHeight: 16);
             roadOperationsForm.DoRoadExit();
             roadOperationsForm.CloseForm();

             // End Time processing for Road Exit
             _sectionTimings.SetEndTime()
                 .WriteEndTime("End time to process the road exit:")
                 .WriteDifference("Total time taken to process the road exit:")
                 .AppendToFile(_csvFilePath);

             // End Time processing for Whole Process
             _overallTimings.SetEndTime(_sectionTimings.GetEndTime())
                 .SetDoFirstTotalToTrue()
                 .WriteDifference("Total time taken for the whole process: ")
                 .AppendToFile(_csvFilePath);

         }

     }*/

  

        /// <summary>
        /// Class that holds the start / end timings for a section / sub section / overall and all the methods required to
        /// to set, write specific messages and append to the timings file
        /// All methods return TimingDetails so that we can chain methods together
        /// </summary>
        public  class TimingDetails
        {
            /// <summary>
            /// Start Time
            /// </summary>
            DateTime StartTime { get; set; }
            /// <summary>
            /// End Time
            /// </summary>
            DateTime EndTime { get; set; }
            /// <summary>
            /// Do the final total
            /// </summary>
            bool DoFinalTotal { get; set; } = false;
         
            /// <summary>
            ///  Set Start Date to Now
            /// </summary>
            /// <returns>TimingDetails</returns>
            public TimingDetails SetStartTime()
            {
                StartTime = DateTime.Now;
                return this;
            }
         
            /// <summary>
            /// Set Start Date to a specific Date / Time
            /// </summary>
            /// <param name="dateTime">Specific date / time to set to</param>
            /// <returns>TimingDetails</returns>
            public TimingDetails SetStartTime(DateTime dateTime)
            {
                StartTime = dateTime;
                return this;
            }

            /// <summary>
            /// Get the Start Date
            /// </summary>
            /// <returns>TimingDetails</returns>
            public DateTime GetStartTime() => StartTime;

            /// <summary>
            /// Write the Start Time message and details
            /// </summary>
            /// <param name="message">Message to write</param>
            /// <returns>TimingDetails</returns>
            public TimingDetails WriteStartTime(string message)
            {
                Console.WriteLine($"{message} {StartTime}");
                return this;
            }

            /// <summary>
            /// Set the End Time to Now
            /// </summary>
            /// <returns>TimingDetails</returns>
            public TimingDetails SetEndTime()
            {
                EndTime = DateTime.Now;
                return this;
            }
         
            /// <summary>
            /// Set the End Time to a specific Date / Time
            /// </summary>
            /// <param name="dateTime">Specific date / time to set to</param>
            /// <returns>TimingDetails</returns>
            public TimingDetails SetEndTime(DateTime dateTime)
            {
                EndTime = dateTime;
                return this;
            }
         
            /// <summary>
            /// Get End Time
            /// </summary>
            /// <returns>TimingDetails</returns>
            public DateTime GetEndTime() => EndTime;

            public TimingDetails WriteEndTime(string message)
            {
                Console.WriteLine($"{message} {EndTime}");
                return this;
            }
         
            /// <summary>
            /// Write the difference between the end and start times
            /// </summary>
            /// <param name="message">Difference message to display</param>
            /// <returns>TimingDetails</returns>
            public TimingDetails WriteDifference(string message)
            {
                Console.WriteLine($"EndTime: {EndTime}");
                Console.WriteLine($"StartTime: {StartTime}");
                Console.WriteLine($"{message} {DifferenceInSecondsAsString(EndTime, StartTime)}");
                return this;
            }
         
            /// <summary>
            /// Append the start, end, and difference to the supplied filed
            /// </summary>
            /// <param name="fileName">File to append the start, end and difference to</param>
            /// <returns>TimingDetails</returns>
            public TimingDetails AppendToFile(string fileName)
            {
                var line = $"{StartTime},{EndTime},{DifferenceInSecondsAsString(EndTime, StartTime)}";
             
                // If DoFinalTotal then need CRLF for next run otherwise just a ,
                line += DoFinalTotal ? "\r\n" : ",";
                 
                //File.AppendAllText(fileName, line);
                 
                return this;
             
            }

            /// <summary>
            /// Set DoFinalTotal to true 
            /// </summary>
            /// <returns>TimingDetails</returns>
            public TimingDetails SetDoFinalTotalToTrue()
            {
                DoFinalTotal = true;
                return this;
            }
         
            string DifferenceInSecondsAsString(DateTime endTime, DateTime startTime, string formatTo = "F2") =>
                endTime.Subtract(startTime).TotalSeconds.ToString(formatTo);
         
        }

    
    
    }
}


