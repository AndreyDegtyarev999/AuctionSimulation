using System;

namespace AuctionSimulation
{
	public class AuctionLot
	{
		public string Name { get; }
		public decimal CurrentPrice { get; private set; }


		public event EventHandler<BidEventArgs>? BidPlaced;

		public AuctionLot(string name, decimal initialPrice)
		{
			Name = name;
			CurrentPrice = initialPrice;
		}


		public void PlaceBid(Bidder bidder, decimal newPrice)
		{
			Console.WriteLine($"{bidder.Name} делает ставку: {newPrice:F2}");

			if (newPrice > CurrentPrice)
			{
				CurrentPrice = newPrice;
				OnBidPlaced(new BidEventArgs(newPrice, Name, bidder.Name));
			}
			else
			{
				Console.WriteLine($" Ставка не принята. Сумма должна быть выше {CurrentPrice:F2}.");
			}
		}


		protected virtual void OnBidPlaced(BidEventArgs e)
		{
			BidPlaced?.Invoke(this, e);
		}
	}
}