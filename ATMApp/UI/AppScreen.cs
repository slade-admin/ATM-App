using ATMApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMApp.UI
{
    public class AppScreen
    {
        internal const string cur = "K";
        internal static void Welcome()
        {
            Console.Clear();
            Console.Title = "Slade's ATM App";
            Console.ForegroundColor = ConsoleColor.Gray;

            Console.WriteLine("\n\n-----------------Welcome to my ATM App-----------------\n\n");

            Console.WriteLine("Please Insert Your ATM card");
            Console.WriteLine("NOTE: This Machine only accepts cards with the Mastercard logo on it.");
            Utility.PressEnterToContinue();
        }
        internal static UserAccounts UserLoginForm()
        {
            UserAccounts tempUserAccount = new UserAccounts();

            tempUserAccount.CardNumber = Validator.Convert<long>("your card number.");
            tempUserAccount.CardPin = Convert.ToInt32(Utility.GetSecretInput("Enter your card PIN"));
            return tempUserAccount;

        }

        internal static void LoginProgress()
        {
            Console.WriteLine("\nChecking card number and PIN...");
            Utility.PrintDotAnimation();
        }

        internal static void PrintLockScreen()
        {
            Console.Clear();
            Utility.PrintMessage("Your Account Is Locked. Please go " +
                "to the nearest branch to unlock you Account.", true);
            Utility.PressEnterToContinue();
            Environment.Exit(1);
        }

        internal static void WelcomeCustomer(string fullName)
        {
            Console.WriteLine($"Welcome back, {fullName}");
            Utility.PressEnterToContinue();
        }

        internal static void DisplayAppMenu()
        {
            Console.Clear();
            Console.WriteLine("-----------------My ATM App Menu------------------");
            Console.WriteLine(":                                                :");
            Console.WriteLine(":1. Account Balance                              :");
            Console.WriteLine(":2. Cash Deposit                                 :");
            Console.WriteLine(":3. Withdrawal                                   :");
            Console.WriteLine(":4.Transfer                                      :");
            Console.WriteLine(":5. Transactions                                 :");
            Console.WriteLine(":6. Logout                                       :");
        }

        internal static void LogoutProgress()
        {
            Console.WriteLine("Thank you for using my ATM App.");
            Utility.PrintDotAnimation();
            Console.Clear();
        }

        internal static int SelectAmount()
        {
            Console.WriteLine("");
            Console.WriteLine(":1.{0}500     5.{0}10,000", cur);
            Console.WriteLine(":2.{0}1000    6.{0}15,000", cur);
            Console.WriteLine(":3.{0}2000    7.{0}20,000", cur);
            Console.WriteLine(":4.{0}5000    8.{0}40,000", cur);
            Console.WriteLine(":0.Other");
            Console.WriteLine("");

            int selectedAmount = Validator.Convert<int>("option:");
            switch (selectedAmount)
            {
                case 1:
                    return 500;
                    break;
                case 2:
                    return 1000;
                    break;
                case 3:
                    return 2000;
                    break;
                case 4:
                    return 5000;
                    break;
                case 5:
                    return 10000;
                    break;
                case 6:
                    return 15000;
                    break;
                case 7:
                    return 20000;
                    break;
                case 8:
                    return 40000;
                    break;
                case 0:
                    return 0;
                default:
                    Utility.PrintMessage("Invalid input. Try again.", false);
                    return SelectAmount();
                    return -1;
                    break;
            }
        }
        internal InternalTransfer InternalTransferForm()
        {
            var internalTransfer = new InternalTransfer();
            internalTransfer.RecipientBankAccountNumber = Validator.Convert<long>("recipient's account number:");
            internalTransfer.TransferAmount = Validator.Convert<decimal>($"amount{cur}");
            internalTransfer.RecipientBankAccountName = Utility.GetUserInput("recipient's name:");
            return internalTransfer;
        }

    }
}
    

