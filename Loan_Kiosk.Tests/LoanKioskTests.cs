namespace Loan_Kiosk.Tests;

using Loan_Kiosk;
using Microsoft.VisualStudio.TestTools.UnitTesting;

// 6th test - complete loan

[TestClass]
public sealed class LoanKioskTests
{
    // This test checks that the FindItemIndex function can return the correct item index
    // depending on whether the item is valid or not. It tests the item name in various cases
    // and item numbers, both valid and invalid.
    [TestMethod]
    [DataRow("Camera", 0)] // valid
    [DataRow("2", 1)] // valid
    [DataRow("AudiO ReCORder     ", 2)] // valid
    [DataRow("Phone", -1)] // invalid
    [DataRow("6", -1)] // invalid
    public void FindItemIndex_ReturnsCorrectValue(string itemName, int expectedValue)
    {
        int actualValue = Program.FindItemIndex(itemName);

        Assert.AreEqual(expectedValue, actualValue);
    }

    // This test checks that the CalculateCharge function returns the correct rate
    // depending on the item index and the amount of days.
    [TestMethod]
    [DataRow(0, 3, 900)] // valid, camera for 3 days
    [DataRow(1, 7, 1050)] // valid, tripod for 7 days
    [DataRow(2, 1, 250)] // valid, audio recorder for 1 day
    [DataRow(0, 8, -1)] // invalid, camera for 8 days
    [DataRow(5, 3, -1)] // invalid, unknown item for 3 days
    public void CalculateCharge_ReturnsCorrectRate(int itemIndex, int days, int expectedValue)
    {
        int actualValue = Program.CalculateCharge(itemIndex, days);

        Assert.AreEqual(expectedValue, actualValue);
    }

    // This test checks that the IsValidToken function returns if the token is valid or not
    // based on the items which are in the VALID_TOKENS array.
    [TestMethod]
    [DataRow(50, true)] // valid
    [DataRow(100, true)] // valid
    [DataRow(200, true)] // valid
    [DataRow(500, true)] // valid
    [DataRow(25, false)] // invalid
    [DataRow(300, false)] // invalid
    public void IsValidToken_ReturnsCorrectValue(int tokenValue, bool expectedValue)
    {
        bool actualValue = Program.IsValidToken(tokenValue);

        Assert.AreEqual(expectedValue, actualValue);
    }

    // This test checks that the AddToken function returns true when a token is added successfully
    // Used same test tokens as before
    [TestMethod]
    [DataRow(50, true)] // valid
    [DataRow(100, true)] // valid
    [DataRow(200, true)] // valid
    [DataRow(500, true)] // valid
    [DataRow(25, false)] // invalid
    [DataRow(300, false)] // invalid
    public void AddToken_ReturnsCorrectValue(int token, bool expectedValue)
    {
        bool actualValue = Program.AddToken(token);

        Assert.AreEqual(expectedValue, actualValue);
    }

    // This test checks that the MakeRefund function to ensure it returns
    // the correct amount of tokens based on the refund amount
    [TestMethod]
    [DataRow(50, 1)] // valid, 1 token of 50
    [DataRow(200, 1)] // valid, 1 token of 200
    [DataRow(150, 2)] // valid, 2 tokens of 50 and 100
    [DataRow(0, 0)] // valid, should return 0 tokens
    public void MakeRefund_ReturnsCorrectTokens(int refundAmount, int expectedValue)
    {
        int[] tokenAmount = Program.MakeRefund(refundAmount);
        int actualValue = tokenAmount.Length;

        Assert.AreEqual(expectedValue, actualValue);
    }

    // This test checks that the TotalPaid function returns the correct amount of
    // tokens inserted. This will be done by calling AddToken a number of times
    // and then checking it's output
    [TestMethod]
    [DataRow(3, 50, 150)] // 50 tokens x3, should be 150
    [DataRow(10, 50, 500)] // 50 tokens x10, should be 500
    [DataRow(21, 200, 4000)] // 200 tokens x21, should be 4000, as only 20 tokens can be added
    public void TotalPaid_ReturnsCorrectAmount(int addRuns, int amountToAdd, int expectedValue)
    {
        Program.ResetPayment(); // MUST reset as still contains balance from previous tests

        for (int i = 0; i < addRuns; i++)
            Program.AddToken(amountToAdd);

        int actualValue = Program.TotalPaid();

        Assert.AreEqual(expectedValue, actualValue);
    }
}
