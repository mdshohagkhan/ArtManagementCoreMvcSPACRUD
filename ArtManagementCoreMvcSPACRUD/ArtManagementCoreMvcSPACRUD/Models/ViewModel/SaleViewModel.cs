using System.ComponentModel.DataAnnotations;

namespace ArtManagementCoreMvcSPACRUD.Models.ViewModel
{
    public class SaleViewModel
    {
        public int SaleId { get; set; }
        public string CustomerName { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public string? InvoiceNo { get; set; }
        public bool Ispaid { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime InvoiceDate { get; set; }
        public int CustomerTypeId { get; set; }
        public virtual CustomerType? CustomerType { get; set; }
        public ICollection<SaleDetaile> SaleDetailes { get; set; } = new List<SaleDetaile>();
        public ICollection<CustomerType> CustomerTypes { get; set; } = new List<CustomerType>();
        public IFormFile? ProFilefile { get; set; }
    }
}
