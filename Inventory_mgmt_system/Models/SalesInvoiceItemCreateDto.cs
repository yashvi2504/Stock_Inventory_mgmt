public class SalesInvoiceItemCreateDto
{
    public int SalesInvoiceId { get; set; }
    public int VariantId { get; set; }
    public int? BatchId { get; set; }

    public int? Quantity { get; set; }
    public decimal? Rate { get; set; }
    public decimal? Gstamount { get; set; }
}