using System;

namespace AuctionSimulation
{
    class Program
    {
        static void Main(string[] args)
        {

            var lot = new AuctionLot("Старинная ваза", 1000m);
            Console.WriteLine($"--- Аукцион начинается! Лот: '{lot.Name}'. Начальная цена: {lot.CurrentPrice:F2} ---");

            var ivan = new Bidder("Иван");
            var petr = new Bidder("Петр");
            var anna = new Bidder("Анна");

            lot.BidPlaced += ivan.OnBidPlaced;
            Console.WriteLine($"Участник '{ivan.Name}' подписался на лот.");
            lot.BidPlaced += petr.OnBidPlaced;
            Console.WriteLine($"Участник '{petr.Name}' подписался на лот.");
            lot.BidPlaced += anna.OnBidPlaced;
            Console.WriteLine($"Участник '{anna.Name}' подписался на лот.");

            Console.WriteLine();
            lot.PlaceBid(ivan, 1200m);
            Console.WriteLine();
            lot.PlaceBid(anna, 1500m);
            Console.WriteLine();
            lot.PlaceBid(petr, 1300m);
            Console.ReadKey();
        }
    }
}