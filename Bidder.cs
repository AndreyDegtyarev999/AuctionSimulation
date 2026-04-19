using System;

namespace AuctionSimulation
{
	public class Bidder
	{
		public string Name { get; }

		public Bidder(string name)
		{
			Name = name;
		}

		public void OnBidPlaced(object? sender, BidEventArgs e)
		{
			if (e.BidderName != this.Name)
			{
				Console.WriteLine($" [{this.Name}]: Новая ставка на '{e.LotName}' - {e.NewPrice:F2} (от {e.BidderName}).");
			}
		}
	}
}