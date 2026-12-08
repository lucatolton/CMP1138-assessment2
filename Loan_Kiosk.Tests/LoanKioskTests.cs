namespace Loan_Kiosk.Tests;

using Loan_Kiosk;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public sealed class LoanKioskTests
{
    // This test checks that the FindItemIndex method can return the correct value
    // depending on whether the item is valid or not. It tests the item name in various cases
    // and item numbers.
    [TestMethod]
    [DataRow("Camera", 0)] // valid
    [DataRow("2", 1)] // valid
    [DataRow("AudiO ReCORder", 2)] // valid
    [DataRow("phone", -1)] // invalid
    [DataRow("6", -1)] // invalid
    public void FindItemIndex_ReturnsCorrectValue(string itemName, int expectedValue)
    {
        int actualValue = Program.FindItemIndex(itemName);

        Assert.AreEqual(expectedValue, actualValue);
    }
}
