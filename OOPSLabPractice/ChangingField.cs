//Question 5: Changing a Static Field Value (Bank Account)
//Problem Statement:
//Write a C# program to understand that a change made to a static field is visible to every instance of the class. Create a class named Account with a static field for the rate of interest and non-static fields for the account number and balance.
//Steps:
//1.Create a class Account with a static field InterestRate and non-static fields AccountNo and Balance.
//2.	Set InterestRate to 5 in the Main method and create two instances of the Account class with different account numbers and balances.
//3.	Display the account details of both instances along with the interest rate.
//4.	Now change the InterestRate to 8 and display the account details of both instances again.
//Expected Output:
//Interest Rate : 5
//Account No : 1001, Balance: 20000
//Account No : 1002, Balance: 35000


//Interest Rate : 8
//Account No : 1001, Balance: 20000
//Account No : 1002, Balance: 35000


namespace OOPSLabPractice
{
    internal class ChangingField
    {
        static double? interest;
        double? balance;
        int? accno;

        public ChangingField(int? accno, double? balance)
        {
            this.balance = balance;
            this.accno = accno;
            Console.WriteLine($"Account No: {accno}");
            Console.WriteLine($"Balance: {balance}");
        }

        static void Main(string[] args)
        {
            interest = 5;
            Console.WriteLine($"Interest Rate: {interest}");
            ChangingField cf1 = new ChangingField(101, 20000);
            ChangingField cf2 = new ChangingField(102, 35000);
            Console.WriteLine();

            interest = 8;
            Console.WriteLine($"Interest Rate: {interest}");
            ChangingField cf3 = new ChangingField(101, 20000);
            ChangingField cf4 = new ChangingField(102, 35000);

        }
    }
}
