using System;

namespace Demo.WebTests;

/// <summary>
/// Links an automated test to a SPECTRA manual test case for traceability.
/// Unlike NUnit's [TestCase], this attribute does not affect test parameterization —
/// it is purely a metadata marker used by SPECTRA coverage scanning.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class ManualTestCaseAttribute : Attribute
{
    public string TestCaseId { get; }

    public ManualTestCaseAttribute(string testCaseId)
    {
        TestCaseId = testCaseId;
    }
}
