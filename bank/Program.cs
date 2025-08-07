using System;

namespace ConsoleApp3 // أو اسم المشروع بتاعك
{
    class Program
    {
        static void Main(string[] args)
        {
            // إنشاء حساب جديد باستخدام BankAccount
            BankAccount acc1 = new BankAccount();
            acc1.FullName = "Asmaa";
            acc1.NationID = "12345678901234";
            acc1.PhoneNumber = "01012345678";
            acc1.Address = "Cairo";
            acc1.Balance = 5000;

            acc1.ShowAccountDetails();

            // ممكن كمان حساب تاني باستخدام constructor مختلف
            BankAccount acc2 = new BankAccount("Ahmed", "12345678901234", "01098765432", "Alex");
            acc2.ShowAccountDetails();
        }
    }
}
