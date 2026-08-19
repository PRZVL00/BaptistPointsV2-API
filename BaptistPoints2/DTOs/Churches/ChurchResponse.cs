namespace BaptistPoints2.DTOs.Churches
{
    public class ChurchResponse
    {
        public int Id { get; set; }
        public string ChurhName { get; set; } = string.Empty;
        public string ChurchCode { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? ContactNumber { get; set; }
        public string? PastorName { get; set; }
        public string? LogoUrl { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
