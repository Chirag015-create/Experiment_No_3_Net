using System;
using System.Collections.Generic;

namespace Experiment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Expense expense = new Expense();
            expense.ShowMenu();
        }
    }

    public class Expense
    {
        public int ExpenseId;
        public string Category;
        public double Amount;
        public string PaymentMode;
        public DateTime ExpenseDate;

        // List to store all expenses
        private List<Expense> expenses = new List<Expense>();

        // Default Constructor
        public Expense()
        {
        }

        // Parameterized Constructor
        public Expense(int expenseId, string category, double amount,
                       string paymentMode, DateTime expenseDate)
        {
            ExpenseId = expenseId;
            Category = category;
            Amount = amount;
            PaymentMode = paymentMode;
            ExpenseDate = expenseDate;
        }

        // Display Menu
        public void ShowMenu()
        {
            int choice;

            do
            {
                Console.Clear();

                Console.WriteLine("***************************************");
                Console.WriteLine("        EXPENSE TRACKING MODULE        ");
                Console.WriteLine("***************************************");
                Console.WriteLine();
                Console.WriteLine("1. ADD EXPENSE");
                Console.WriteLine("2. VIEW ALL EXPENSES");
                Console.WriteLine("3. VIEW TOTAL EXPENSE");
                Console.WriteLine("4. EXIT");
                Console.WriteLine();

                try
                {
                    Console.Write("ENTER YOUR CHOICE : ");
                    choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            AddExpenses();
                            break;

                        case 2:
                            DisplayExpense();
                            break;

                        case 3:
                            DisplayTotalExpense();
                            break;

                        case 4:
                            Console.WriteLine("\nThank you for using Expense Tracking Module.");
                            break;

                        default:
                            Console.WriteLine("\nInvalid choice!");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nPlease enter a valid number.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();

                    choice = 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nError : " + ex.Message);
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();

                    choice = 0;
                }

            } while (choice != 4);
        }

        // Add Expense
        public void AddExpenses()
        {
            Console.Clear();

            Console.WriteLine("***************************************");
            Console.WriteLine("             ADD EXPENSE               ");
            Console.WriteLine("***************************************");
            Console.WriteLine();

            try
            {
                Console.Write("Enter Expense ID : ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Category : ");
                string category = Console.ReadLine();

                Console.Write("Enter Amount : ");
                double amount = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Payment Mode : ");
                string paymentMode = Console.ReadLine();

                Console.Write("Enter Expense Date (dd-MM-yyyy) : ");
                DateTime expenseDate =
                    DateTime.ParseExact(
                        Console.ReadLine(),
                        "dd-MM-yyyy",
                        null
                    );

                Expense newExpense = new Expense(
                    id,
                    category,
                    amount,
                    paymentMode,
                    expenseDate
                );

                expenses.Add(newExpense);

                Console.WriteLine();
                Console.WriteLine("Expense added successfully!");
            }
            catch (FormatException)
            {
                Console.WriteLine();
                Console.WriteLine("Invalid input! Please enter correct values.");
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Error : " + ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        // Display All Expenses
        public void DisplayExpense()
        {
            Console.Clear();

            Console.WriteLine("***********************************************************************");
            Console.WriteLine("                         ALL EXPENSES                                  ");
            Console.WriteLine("***********************************************************************");

            if (expenses.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No expenses found.");
            }
            else
            {
                Console.WriteLine();

                Console.WriteLine(
                    "{0,-12} {1,-15} {2,-12} {3,-15} {4,-15}",
                    "Expense ID",
                    "Category",
                    "Amount",
                    "Payment Mode",
                    "Expense Date"
                );

                Console.WriteLine(
                    "-----------------------------------------------------------------------"
                );

                foreach (Expense exp in expenses)
                {
                    Console.WriteLine(
                        "{0,-12} {1,-15} {2,-12:F2} {3,-15} {4,-15}",
                        exp.ExpenseId,
                        exp.Category,
                        exp.Amount,
                        exp.PaymentMode,
                        exp.ExpenseDate.ToString("dd-MM-yyyy")
                    );
                }
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        // Calculate and Display Total Expense
        public void DisplayTotalExpense()
        {
            Console.Clear();

            Console.WriteLine("***************************************");
            Console.WriteLine("          TOTAL EXPENSE                ");
            Console.WriteLine("***************************************");
            Console.WriteLine();

            double total = 0;

            foreach (Expense exp in expenses)
            {
                total += exp.Amount;
            }

            Console.WriteLine("Number of Expenses : " + expenses.Count);
            Console.WriteLine("Total Expense     : " + total.ToString("F2"));

            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}