using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class AuctionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuctionsController(AppDbContext context)
    {
        _context = context;
    }

    // GET api/auctions
    [HttpGet]
    public IActionResult GetAuctions()
    {
        var auctions = _context.Auctions
            .Include(a => a.Bids)
            .ToList();

        return Ok(auctions);
    }

    // GET api/auctions/1
    [HttpGet("{id}")]
    public IActionResult GetAuction(int id)
    {
        var auction = _context.Auctions
            .Include(a => a.Bids)
            .FirstOrDefault(a => a.Id == id);

        if (auction == null)
            return NotFound();

        return Ok(auction);
    }

    // POST api/auctions
    [HttpPost]
    public IActionResult CreateAuction([FromBody] Auction auction)
    {
        var user = _context.Users.Find(auction.UserId);

        if (user == null)
            return BadRequest("Użytkownik nie istnieje.");

        auction.CurrentPrice = auction.StartingPrice;

        _context.Auctions.Add(auction);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetAuction), new { id = auction.Id }, auction);
    }

    // PUT api/auctions/1
    [HttpPut("{id}")]
    public IActionResult UpdateAuction(int id, [FromBody] Auction updatedAuction)
    {
        var auction = _context.Auctions.Find(id);

        if (auction == null)
            return NotFound();

        auction.Title = updatedAuction.Title;
        auction.Description = updatedAuction.Description;
        auction.Category = updatedAuction.Category;
        auction.StartingPrice = updatedAuction.StartingPrice;
        auction.StartDate = updatedAuction.StartDate;
        auction.EndDate = updatedAuction.EndDate;

        _context.SaveChanges();

        return NoContent();
    }

    // DELETE api/auctions/1
    [HttpDelete("{id}")]
    public IActionResult DeleteAuction(int id)
    {
        var auction = _context.Auctions.Find(id);

        if (auction == null)
            return NotFound();

        _context.Auctions.Remove(auction);
        _context.SaveChanges();

        return NoContent();
    }

    // POST api/auctions/1/bids
    [HttpPost("{id}/bids")]
    public IActionResult AddBid(int id, [FromBody] Bid bid)
    {
        var auction = _context.Auctions
            .Include(a => a.Bids)
            .FirstOrDefault(a => a.Id == id);

        if (auction == null)
            return NotFound("Aukcja nie istnieje.");

        if (DateTime.Now > auction.EndDate)
            return BadRequest("Aukcja zakończona.");

        if (bid.Amount <= auction.CurrentPrice)
            return BadRequest("Oferta musi być wyższa niż aktualna.");

        bid.AuctionId = id;
        bid.CreatedAt = DateTime.Now;

        auction.CurrentPrice = bid.Amount;

        _context.Bids.Add(bid);
        _context.SaveChanges();

        return Ok(bid);
    }
}
