namespace MzansiPayrollSystem
{
    public class PayrollCalculator
    {
        public const double HourlyRate = 950.00;

        public double CalculateGrossPay(double hoursWorked)
        {
            return HourlyRate * hoursWorked;
        }

        public double CalculatorUIF(double grossPay) 
        {
            return grossPay * 0.01;
        }


        public double CalculatePAYE(double grossPay, int numberOfDependents)
        {
            double dependentRebate = grossPay * 0.0575 * numberOfDependents;

            double taxableIncome = grossPay - dependentRebate;

            double paye = taxableIncome * 0.25;
            return paye;
        }

        public double CalculateMembershipFee(double grossPay)
        {
            return grossPay * 0.13;
        }

        public double CalculateNetPay(double grossPay, double uif, double paye, double membershipFee)
        {
            return grossPay - uif - paye - membershipFee;
        }
    }//end PayrollCalculator
}//end MzansiPayrollSystem
