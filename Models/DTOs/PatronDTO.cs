namespace Library.Models.DTOs;

public class PatronDTO
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string Email { get; set; }
    public bool IsActive { get; set; }
    public List<CheckoutWithLateFeeDTO> Checkouts { get; set; }
    public decimal? Balance => Checkouts?
    .Where(co => !co.Paid && co.LateFee.HasValue)
    .Sum(co => co.LateFee ?? 0);
}