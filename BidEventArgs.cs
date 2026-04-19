using System;

namespace AuctionSimulation
{
    public class BidEventArgs : EventArgs
    {
        public decimal NewPrice { get; }
        public string LotName { get; }
        public string BidderName { get; }

        public BidEventArgs(decimal newPrice, string lotName, string bidderName)
        {
            NewPrice = newPrice;
            LotName = lotName;
            BidderName = bidderName;
        }
    }
}