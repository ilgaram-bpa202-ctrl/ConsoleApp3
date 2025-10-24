using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class PremiumCard:Card
    {
        public PremiumCard(string cardNumber, string ownerName, decimal balance, decimal annualFee):base(cardNumber,ownerName,balance,annualFee)
        {
            
        }
        public override decimal WithDraw(decimal amount)
        {
            //ayliq qoya bilmirem tek seferlik limit qoymaga calisdim :(
            //if (amount > 5000)
            //{
            //    Console.WriteLine("limit kecildi");
            //}
            //else
            {
            decimal cashback = amount / 100*3;

            return base.WithDraw(amount) + cashback;

            }
        }
    }

}
