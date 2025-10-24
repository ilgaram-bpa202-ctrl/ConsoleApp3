using ConsoleApp3;
using System;


StandartCard scard = new StandartCard("123456789012", "yusif", 2, 1);
scard.WithDraw(5);
PremiumCard pcard=new PremiumCard("234567890123", "yaqut", 995, 20);
pcard.WithDraw(1);
BusinessCard bcard = new BusinessCard("345678901234", "ferhad", 23, 5);
bcard.WithDraw(3);
