using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiPayrollSystem;

namespace MzansiPayrollTests
{
    [TestClass]
    public class PayrollCalculatorTest
    {

        public TestContext TestContext { get; set; }

        private PayrollCalculator _calculator;

        [TestInitialize]
        public void BeforeEachTest()
        {
            _calculator = new PayrollCalculator();

            TestContext.WriteLine("Starting test: " + TestContext.TestName);
        }

        [TestCleanup]
        public void AfterEachTest()
        {
            TestContext.WriteLine("Finished test: " + TestContext.TestName);

            _calculator = null;
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void GrossPay_40HoursWorked_ShouldReturnR38000()
        {
            double hoursWorked = 40;

            double expectedGrossPay = 38000.00;

            double actualGrossPay = _calculator.CalculateGrossPay(hoursWorked);

            // Assert
            Assert.AreEqual(expectedGrossPay, actualGrossPay, 0.01, "Gross Pay for 40 hours should be R38,000");

            TestContext.WriteLine($"Hours worked: {hoursWorked}");
            TestContext.WriteLine($"Expected Gross Pay: R{expectedGrossPay:F2}");
            TestContext.WriteLine($"Actual Gross Pay: R{actualGrossPay:F2}");

        }//end TestMethod1

        [TestMethod]
        [TestCategory("Unit Test")]
        public void UIF_GrossPayR38000_ShouldReturnR380()
        {
            double grossPay = 38000.00;

            double expectedUIF = 380.00;

            // ACT
            double actualUIF = _calculator.CalculatorUIF(grossPay);

            // Assert
            Assert.AreEqual(expectedUIF, actualUIF, 0.01, "UIF should be 1% of gross pay: R380.00");

            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"Expected UIF  (1%): R{expectedUIF:F2}");
            TestContext.WriteLine($"Actual UIF: R{actualUIF:F2}");
        }//end TestMethod2


        [TestMethod]
        [TestCategory("Unit Test")]
        public void MembershipFree_GrossPayR3800_ShouldReturn44940()
        {
            // Arrange
            double grossPay = 38000.00;
            double expectedFee = 4940.00;

            // Act
            double actualFee = _calculator.CalculateMembershipFee(grossPay);

            // Assert
            Assert.AreEqual(expectedFee, actualFee, 0.01, "Membership fee should be 13% of gross pay: R4940.00");

            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"Expected Membership Fee (13%): R{expectedFee:F2}");
            TestContext.WriteLine($"Actual Membership Fee: R{actualFee:F2}");
        }//end TestMethod3


        [TestMethod]
        [TestCategory("Unit Test")]
        public void PAYE_GrossR3800With2Dependents_ShouldReturnR8407_50()
        {
            // Arrange
            double grossPay = 38000.00;
            int numberOfDependents = 2;

            double expectedPAYE = 8407.50;

            // Act
            double actualPAYE = _calculator.CalculatePAYE(grossPay, numberOfDependents);

            // ASSERT
            Assert.AreEqual(expectedPAYE, actualPAYE, 0.01, "PAYE for R3800 gross with 2 dependents should be R8407.50");

            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"Number of Dependents: {numberOfDependents}");
            TestContext.WriteLine($"Rebate: R{(grossPay * 0.0575 * numberOfDependents):F2}");
            TestContext.WriteLine($"Taxable Income: R{(grossPay - (grossPay * 0.0575 * numberOfDependents)):F2}");
            TestContext.WriteLine($"Expected PAYE: R{expectedPAYE:F2}");
            TestContext.WriteLine($"Actual PAYE: R{actualPAYE:F2}");
        }//end TestMethod4

        [TestMethod]
        [TestCategory("Unit Test")]
        public void NetPay_AllDeductions_ShouldReturnR24272_50()
        {
            // Arrange
            double grossPay = 38000.00;
            double uif = 380.00; // from TestMethod2
            double paye = 8407.50; // from TestMethod4
            double membership = 4940.00; // from TestMethod3

            double expectedNetPay = 24272.50;

            // Act
            double actualNetPay = _calculator.CalculateNetPay(grossPay, uif, paye, membership);

            // Assert
            Assert.AreEqual(expectedNetPay, actualNetPay, 0.01, "Net Pay after deductions should be R24272.50");

            TestContext.WriteLine("=== NET PAY CALCULATION SUMMARY ===");
            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"UIF Deduction: R{uif:F2}");
            TestContext.WriteLine($"PAYE Deduction: R{paye:F2}");
            TestContext.WriteLine($"Membership Fee: R{membership:F2}");
            TestContext.WriteLine("--------------------------------------");
            TestContext.WriteLine($"Expected Net Pay: R{expectedNetPay:F2}");
            TestContext.WriteLine($"Actual Net Pay: R{actualNetPay:F2}");
        }//end TestMethod5

        [TestMethod]
        [TestCategory("Integration")]
        public void FullPayroll_40Hours2Dependents_AllValuesCorrect()
        {
            // Arrange
            double hoursWorked = 40;
            int dependents = 2;

            // ACT
            double grossPay = _calculator.CalculateGrossPay(hoursWorked);
            double uif = _calculator.CalculatorUIF(grossPay);
            double paye = _calculator.CalculatePAYE(grossPay, dependents);
            double membershipFee = _calculator.CalculateMembershipFee(grossPay);
            double netPay = _calculator.CalculateNetPay(grossPay, uif, paye, membershipFee);

            // Assert
            Assert.AreEqual(38000.00, grossPay, 0.01, "Gross pay incorrect");
            Assert.AreEqual(380.00, uif, 0.01, "UIF incorrect");
            Assert.AreEqual(8407.50, paye, 0.01, "PAYE incorrect");
            Assert.AreEqual(4940.00, membershipFee, 0.01, "Membership fee incorrect");
            Assert.AreEqual(24272.50, netPay, 0.01, "Net pay incorrect");

            TestContext.WriteLine("=== INTERGRATION TEST: FULL CHAIN ===");
            TestContext.WriteLine($"Input: {hoursWorked} hours, {dependents} dependents");
            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"UIF: R{uif:F2}");
            TestContext.WriteLine($"PAYE: R{paye:F2}");
            TestContext.WriteLine($"Membership Fee: R{membershipFee:F2}");
            TestContext.WriteLine($"Net Pay: R{netPay:F2}");
        }//end TestMethod6 (full payroll integration test)
    }//end PayrollCalculatorTest class
}//end namespace
