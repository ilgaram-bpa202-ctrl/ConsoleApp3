using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class StandartCard:Card
    {
        public StandartCard(string cardNumber, string ownerName, decimal balance, decimal annualFee):base(cardNumber,ownerName,balance,annualFee)
        {
            
        }
        public override decimal WithDraw(decimal amount)
        {
            decimal cashback = amount / 100;

            return base.WithDraw(amount)+cashback;
        }
    }
}
