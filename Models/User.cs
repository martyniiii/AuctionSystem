using System.Collections.Generic;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }

    public List<Auction> Auctions { get; set; }
    public List<Bid> Bids { get; set; }
}
