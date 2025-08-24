namespace APIKaninii.DTOs
{
    public class DonationDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime DonationDate { get; set; }

        // Optional details
        public string DonorName { get; set; } = string.Empty;
        public string CampaignTitle { get; set; } = string.Empty;
    }
}
