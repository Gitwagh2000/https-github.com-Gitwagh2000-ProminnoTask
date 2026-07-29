namespace Prominno.Application.DTOs.Seller
{
    public class SellerListDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string MobileNumber { get; set; }

        public string Country { get; set; }

        public string State { get; set; }

        public List<string> Skills { get; set; }
    }
}
