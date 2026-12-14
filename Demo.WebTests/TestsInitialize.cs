using Bellatrix;
using NUnit.Framework;
using OpenQA.Selenium;

namespace Demo.WebTests;

[SetUpFixture]
public class TestsInitialize
{
    [OneTimeTearDown]
    public void AssemblyCleanUp()
    {
        // BELLATRIX registers each browser on its test container and on ServicesCollection.Current. App.Dispose()
        // disposes the test containers' browsers (DisposeAll) and then the Current one (Dispose), which is the same,
        // already disposed driver: ObjectDisposedException. Drop the Current reference so each driver is disposed once.
        ServicesCollection.Current.UnregisterSingleInstance<IWebDriver>();

        var webApp = ServicesCollection.Current.Resolve<Bellatrix.Web.App>();
        webApp?.Dispose();
    }
}
