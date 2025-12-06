using System;
using System.IO;
using DataObjects.LogInOutBO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses.MasterTerminal;
using MTNForms.FormObjects;
using MTNForms.FormObjects.General_Functions.Cargo_Enquiry;
using MTNUtilityClasses.Classes;

namespace PERFAutomationTests.TestCases.Playground
{
    //[TestClass, TestCategory(TestCategories.MTN)]
    public class JMeterTesting : MTNBase
    {
      

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext) => BaseClassInitialize_New(testContext);
        
        [TestInitialize]
        public new void TestInitialize() {  }
        
        [TestCleanup]
        public new void TestCleanup()
        {
            //TestContext.AddResultFile(_csvFilePath);
             base.TestCleanup();
        }


        void MTNInitialize()
        {
            LogInto<MTNLogInOutBO>("PERFUSER");
        }

        [TestMethod]
        public void JMeterStartTest()
        {

           //StartJMeter(@"\\cnwchcm24\cnwpod$\Releases\JMTFiles\PerformanceTesting\EUPGateProcess\EUPGateProcess.jmx");
           var jmeterPath =
               $"{TestContext.GetRunSettingValue("PerformanceTestingLocationEUPGateProcess")}EUPGateProcess.jmx";
           StartJMeter(jmeterPath);
           
           Console.WriteLine($"IsJMeterRunning: {IsJMeterRunning}");
           
           Miscellaneous.WaitForSeconds(10);
           
           MTNInitialize();
           
           FormObjectBase.MainForm.OpenCargoEnquiryFromToolbar();
           cargoEnquiryForm = new CargoEnquiryForm();
           
           Miscellaneous.WaitForSeconds(10);

        }

     
    
    }
}
