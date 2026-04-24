using System.Collections.Generic;

public class Auction
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }

    public decimal StartingPrice { get; set; }
    public decimal CurrentPrice { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }

    public List<Bid> Bids { get; set; }
}