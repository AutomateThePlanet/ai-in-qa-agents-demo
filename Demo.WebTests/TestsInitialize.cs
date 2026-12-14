using Bellatrix;
using NUnit.Framework;

namespace Demo.WebTests;

[SetUpFixture]
public class TestsInitialize
{
    [OneTimeTearDown]
    public void AssemblyCleanUp()
    {
        var webApp = ServicesCollection.Current.Resolve<Bellatrix.Web.App>();
        webApp?.Dispose();
    }
}
