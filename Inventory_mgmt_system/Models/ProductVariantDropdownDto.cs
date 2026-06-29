namespace Inventory_mgmt_system.Models
{
    public class ProductVariantDropdownDto
    {
        public int VariantId { get; set; }
        public string? VariantName { get; set; }
        public string? ProductName { get; set; }

        public decimal? SellingPrice { get; set; }   // ✅ needed for auto rate
        public decimal? Gst { get; set; }            // ✅ needed for GST
    }
}