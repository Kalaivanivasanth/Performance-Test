using System.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MTNBaseClasses.BaseClasses;

namespace MTNAutomationTests
{
    [TestClass]
    class InitializationClass
    {

        [AssemblyInitialize]
        public static void AssemblyInitialize(TestContext testContext)
        {
            Trace.TraceInformation(@"AssemblyInitialize - WOOHOO we got here");
            BaseCommon.AssemblyInitialize(testContext);
        }


        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            BaseCommon.AssemblyCleanup();
        }

    }
}
