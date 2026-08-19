using BaptistPoints2.Common;

namespace BaptistPoints2.DTOs.Churches
{
    public class GetChurchRequest : PagedRequest
    {
        public string? ChurchName { get; set; }
        public string? ChurchCode { get; set; }
        public string? Address { get; set; }
        public string? ContactNumber { get; set; }
        public string? PastorName { get; set; }
        public string? Status { get; set; }
    }
}
