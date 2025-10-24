using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class Card
    {
        private string CardNumber { get; }
        private string OwnerName { get; set; }
        private decimal Balance { get; set; }
        private decimal AnnualFee { get; set; }

        public Card(string cardNumber, string ownerName, decimal balance, decimal annualFee)
        {
            CardNumber = cardNumber;
            OwnerName = ownerName;
            Balance = balance;
            AnnualFee = annualFee;
        }
        public void Deposit(decimal amount)
        {
            Balance += amount;
        }
        public virtual decimal WithDraw(decimal amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance");
                return Balance;
            }
            else { Balance -= amount; return Balance; }
        }


    }
}
