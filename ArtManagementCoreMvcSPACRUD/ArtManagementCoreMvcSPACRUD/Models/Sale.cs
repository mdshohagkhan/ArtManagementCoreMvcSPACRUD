using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ArtManagementCoreMvcSPACRUD.Models
{
    public class Sale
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
    }

    public class SaleDetaile
    {
        public int SaleDetaileId { get; set; }
        public string ArtName { get; set; } = null!;
        public int Qauntity { get; set; }
        public int SaleId { get; set; }
        public virtual Sale? Sale { get; set; }
    }

    public class CustomerType
    {
        public int CustomerTypeId { get; set; }
        public string CustomerTypeName { get; set; } = null!;
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> op) : base(op)
        {

        }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetaile> SaleDetailes { get; set; }
        public DbSet<CustomerType> CustomerTypes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerType>().HasData(
                new CustomerType { CustomerTypeId = 1, CustomerTypeName = "Regular" },
                 new CustomerType { CustomerTypeId = 2, CustomerTypeName = "Vip" },
                  new CustomerType { CustomerTypeId = 3, CustomerTypeName = "EXclusive" }
                );
        }
    }
}
