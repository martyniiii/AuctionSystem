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

    [HttpGet]
    public IActionResult GetAuctions([FromQuery] string? category)
    {
        var query = _context.Auctions
            .Include(a => a.Bids)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(a => a.Category == category);
        }

        return Ok(query.ToList());
    }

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

    [HttpPost]
    public IActionResult CreateAuction([FromBody] CreateAuctionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.StartingPrice <= 0)
            return BadRequest("Tytuł i cena wywoławcza są wymagane.");

        var user = _context.Users.Find(dto.UserId);

        if (user == null)
            return BadRequest("Użytkownik nie istnieje.");

        var auction = new Auction
        {
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            StartingPrice = dto.StartingPrice,
            CurrentPrice = dto.StartingPrice,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            UserId = dto.UserId
        };

        _context.Auctions.Add(auction);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetAuction), new { id = auction.Id }, auction);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateAuction(int id, [FromBody] CreateAuctionDto dto)
    {
        var auction = _context.Auctions.Find(id);

        if (auction == null)
            return NotFound();

        auction.Title = dto.Title;
        auction.Description = dto.Description;
        auction.Category = dto.Category;
        auction.StartingPrice = dto.StartingPrice;
        auction.StartDate = dto.StartDate;
        auction.EndDate = dto.EndDate;

        _context.SaveChanges();

        return NoContent();
    }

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

    [HttpPost("{id}/bids")]
    public IActionResult AddBid(int id, [FromBody] CreateBidDto dto)
    {
        var auction = _context.Auctions
            .Include(a => a.Bids)
            .FirstOrDefault(a => a.Id == id);

        if (auction == null)
            return NotFound("Aukcja nie istnieje.");

        if (DateTime.Now > auction.EndDate)
            return BadRequest("Aukcja zakończona.");

        if (dto.Amount <= auction.CurrentPrice)
            return BadRequest("Oferta musi być wyższa niż aktualna.");

        var user = _context.Users.Find(dto.UserId);

        if (user == null)
            return BadRequest("Użytkownik nie istnieje.");

        var bid = new Bid
        {
            Amount = dto.Amount,
            UserId = dto.UserId,
            AuctionId = id,
            CreatedAt = DateTime.Now
        };

        auction.CurrentPrice = dto.Amount;

        _context.Bids.Add(bid);
        _context.SaveChanges();

        return Ok(bid);
    }
}