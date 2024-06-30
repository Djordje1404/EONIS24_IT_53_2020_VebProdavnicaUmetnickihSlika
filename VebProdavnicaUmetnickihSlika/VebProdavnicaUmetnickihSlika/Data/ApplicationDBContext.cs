using VebProdavnicaUmetnickihSlika.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Reflection.Emit;
using VebProdavnicaUmetnickihSlika.Data.Repositories;
using System.Security.Cryptography;

namespace VebProdavnicaUmetnickihSlika.Data
{
    public class ApplicationDBContext : DbContext
    {
        private readonly IConfiguration configuration;
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options, IConfiguration configuration) : base(options)
        {
            this.configuration = configuration;
        }


        #region GalleryWebShopDB
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer(configuration.GetConnectionString("GalleryWebShopDB"));
        //    //optionsBuilder.UseSqlServer(configuration.GetConnectionString("ArtWebShopDB"));
        //}
        #endregion


        #region GalleryWebShopDB3


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnectionString"));
        }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<ArtPeriod> ArtPeriods { get; set; }
        public DbSet<CoverType> CoverTypes { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {

            builder.Entity<Admin>()
                .HasIndex(a => a.UserName)
                .IsUnique();
            builder.Entity<Admin>()
                .HasIndex(a => a.Email)
                .IsUnique();
            builder.Entity<Customer>()
                .HasIndex(c => c.UserName)
                .IsUnique();

            builder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();



            builder.Entity<OrderHeader>()
            .Property(o => o.OrderTotal)
            .HasColumnType("decimal(18,2)");
            builder.Entity<Product>()
            .Property(o => o.ListPrice)
            .HasColumnType("decimal(18,2)");
            builder.Entity<Product>()
             .Property(o => o.Price)
             .HasColumnType("decimal(18,2)");
            builder.Entity<Product>()
            .Property(o => o.Price5)
            .HasColumnType("decimal(18,2)");
            builder.Entity<Product>()
            .Property(o => o.Price10)
            .HasColumnType("decimal(18,2)");

            builder.Entity<OrderDetail>()
            .HasOne(od => od.Order)
            .WithMany()
            .HasForeignKey(od => od.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<OrderDetail>()
            .HasOne(od => od.Product)
            .WithMany()
            .HasForeignKey(od => od.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Admin>().ToTable("Admins");
            builder.Entity<Admin>().HasCheckConstraint("CHK_Admin_Role", "Role IN (0)");
            builder.Entity<Admin>()
                .HasIndex(a => a.UserName)
                .IsUnique();
            builder.Entity<Admin>()
                .HasIndex(a => a.Email)
                .IsUnique();

            builder.Entity<ArtPeriod>().ToTable("ArtPeriods");

            builder.Entity<CoverType>().ToTable("CoverTypes");

            builder.Entity<Customer>().ToTable("Customers");
            builder.Entity<Customer>().HasCheckConstraint("CHK_Customer_Role", "Role IN (1)");
            builder.Entity<Customer>()
                .HasIndex(c => c.UserName)
                .IsUnique();
            builder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();

            builder.Entity<OrderHeader>().ToTable("OrderHeaders");
            builder.Entity<OrderHeader>().HasCheckConstraint("CHK_Order_Status", "OrderStatus IN (0,1,2,3,4,5)");
            builder.Entity<OrderHeader>().HasCheckConstraint("CHK_Order_PaymentStatus", "PaymentStatus IN (0,1,2)");
            builder.Entity<OrderHeader>().HasCheckConstraint("CHK_Order_PaymentMethod", "PaymentMethod IN (0,1,2)");

            builder.Entity<OrderDetail>().ToTable("OrderDetails");

            builder.Entity<Product>().ToTable("Products");

            builder.Entity<Artist>().ToTable("Artists");



            builder.Entity<CoverType>()
                .HasData(new
                {
                    CoverTypeId = Guid.Parse("3bf7e1b8-0d38-4f03-91c1-8b5b3c7c8750"),
                    Name = "Wood",
                    Description = "Wooden frame"
                });
            builder.Entity<CoverType>()
                .HasData(new
                {
                    CoverTypeId = Guid.Parse("7d9b98af-6c30-4a29-860d-540df012c67e"),
                    Name = "Metal",
                    Description = "Metal frame"
                });
            builder.Entity<CoverType>()
                .HasData(new
                {
                    CoverTypeId = Guid.Parse("f4ee79bf-9b4a-4cf5-a66f-2e2f94e0cb17"),
                    Name = "Plastic",
                    Description = "Plastic frame"
                });
            builder.Entity<Artist>()
                .HasData(new
                {
                    ArtistId = Guid.Parse("c127dd32-9958-4922-803e-8a157e79f1c5"),
                    ArtistFirstName = "Leonardo",
                    ArtistLastName = "da Vinci",
                    DateOfBirth = new DateTime(1452, 04, 15),
                    Desc = "Leonardo da Vinci, a Renaissance polymath born on April 15, 1452, in Vinci, Italy, is renowned for his remarkable contributions to various fields including art, science, and engineering. His masterpieces, such as the iconic \"Mona Lisa\" and \"The Last Supper,\" reflect his unparalleled skill and creativity in the realm of visual arts. Beyond his artistic prowess, da Vinci's innovative ideas and inventions continue to inspire and influence generations to this day. He passed away on May 2, 1519, leaving behind a legacy that transcends time and disciplines.",
                    ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSyHfVbRa7fOzbIpvWSyQ274tIK9Tc3zTB5lg&s"

                });
            builder.Entity<Artist>()
                .HasData(new
                {
                    ArtistId = Guid.Parse("8f59ebdc-1d1d-4a01-8de1-8d25a903d1d4"),
                    ArtistFirstName = "Michelangelo",
                    ArtistLastName = "Buonarroti",
                    DateOfBirth = new DateTime(1475, 03, 06),
                    Desc = "Michelangelo Buonarroti, an Italian sculptor, painter, and architect, was born on March 6, 1475, in Caprese, Italy. Renowned for his iconic sculptures such as \"David\" and the \"Pietà,\" as well as his breathtaking frescoes in the Sistine Chapel, Michelangelo is celebrated as one of the greatest artists of the Italian Renaissance. His works embody unparalleled skill, emotional intensity, and a profound understanding of human anatomy. Michelangelo's artistic legacy continues to captivate and inspire countless individuals around the world.",
                    ImageUrl = "https://cdn.britannica.com/46/75046-050-0973B0E8/Michelangelo.jpg"

                });
            builder.Entity<Artist>()
                .HasData(new
                {
                    ArtistId = Guid.Parse("b452a2a9-7b61-4322-9965-84446d1f6ef0"),
                    ArtistFirstName = "Claude",
                    ArtistLastName = "Monet",
                    DateOfBirth = new DateTime(1840, 11, 14),
                    Desc = "Claude Monet (14.11.1840. - 05.12.1926.) was a French painter and founder of impressionism painting who is seen as a key precursor to modernism, especially in his attempts to paint nature as he perceived it. During his long career, he was the most consistent and prolific practitioner of impressionism's philosophy of expressing one's perceptions of nature, especially as applied to plein air (outdoor) landscape painting. The term \"Impressionism\" is derived from the title of his painting Impression, soleil levant, exhibited in 1874 (the exhibition of rejects) initiated by Monet and his associates as an alternative to the Salon.",
                    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a4/Claude_Monet_1899_Nadar_crop.jpg/220px-Claude_Monet_1899_Nadar_crop.jpg"
                });
            builder.Entity<ArtPeriod>()
                .HasData(new
                {
                    ArtPeriodId = Guid.Parse("68272436-86d1-49cb-b892-54765629a063"),
                    ArtPeriodName = "Renaissance",
                    StartDate = new DateTime(1400, 01, 01),
                    EndDate = new DateTime(1600, 12, 31)

                });
            builder.Entity<Admin>()
                .HasData(new
                {
                    AdminId = Guid.Parse("52436e2e-38b0-4f4b-9469-86b6e0f71f56"),
                    FirstName = "Marko",
                    LastName = "Markovic",
                    UserName = "MarkoMarkovic",
                    State = "Serbia",
                    City = "Beograd",
                    StreetAddress = "Knez Mihailova 13",
                    PostalCode = "11000",
                    Role = RoleEnum.Admin,
                    Email = "markomarkovic@gmail.com",
                    PhoneNumber = "0111234567",
                    Password = "password",
                    //Password = BCrypt.Net.BCrypt.HashPassword("password"),
                    Salt = "salt"

                });
            builder.Entity<Admin>()
                .HasData(new
                {
                    AdminId = Guid.Parse("88436e2e-38b0-4f4b-9469-86b6e0f71f56"),
                    FirstName = "Milan",
                    LastName = "Milanovic",
                    UserName = "MilanMilanovic",
                    State = "Serbia",
                    City = "Beograd",
                    StreetAddress = "Knez Mihailova 13",
                    PostalCode = "11000",
                    Role = RoleEnum.Admin,
                    Email = "milanmilanovic@gmail.com",
                    PhoneNumber = "0111234567",
                    Password = "password",
                    //Password = BCrypt.Net.BCrypt.HashPassword("password"),
                    Salt = "salt"

                });
            builder.Entity<Customer>()
                .HasData(new
                {
                    CustomerId = Guid.Parse("90a3b671-6489-4984-b40d-ec38e8c579aa"),
                    FirstName = "Stefan",
                    LastName = "Stefanovic",
                    UserName = "StefanStefanovic",
                    State = "Serbia",
                    City = "Novi Sad",
                    StreetAddress = "Trg Mladenaca 47",
                    PostalCode = "22000",
                    Role = RoleEnum.Customer,
                    Email = "stefanstefanovic@gmail.com",
                    PhoneNumber = "01112346234",
                    Password = "password2",
                    Salt = "salt2"

                });
            builder.Entity<OrderHeader>()
                .HasData(new
                {
                    OrderId = Guid.Parse("dda25e9a-8d2f-4b1b-99ff-8b1454b6f455"),
                    AdminId = Guid.Parse("52436e2e-38b0-4f4b-9469-86b6e0f71f56"),
                    CustomerId = Guid.Parse("90a3b671-6489-4984-b40d-ec38e8c579aa"),
                    OrderDate = new DateTime(2024, 03, 14),
                    ShippingDate = new DateTime(2024, 03, 14),
                    OrderTotal = 62000m,
                    OrderStatus = OrderStatusEnum.Shipped,
                    PaymentMethod = PaymentMethodEnum.Paypal,
                    PaymentStatus = PaymentStatusEnum.Approved,
                    PaymentDate = new DateTime(2024, 03, 14),
                    TrackingNumber = "DHLEXP123456",
                    Carrier = "DHL Express",
                    PhoneNumber = "01112346234",
                    StreetAddress = "Trg Mladenaca 47",
                    City = "Novi Sad",
                    State = "Serbia",
                    PostalCode = "22000",
                    PaymentIntentId = (string?)null

                });
            builder.Entity<Product>()
                .HasData(new
                {
                    ProductId = Guid.Parse("afe7e36e-3b41-4d87-ba86-5b9c4b4c91d9"),
                    ProductName = "Mona Lisa",
                    Description = "Painting by da Vinci",
                    Code = "ML001",
                    ListPrice = 110000m,
                    Price = 100000m,
                    Price5 = 90000m,
                    Price10 = 60000m,
                    Technique = "Oil on canvas",
                    QuantityOnStock = 10,
                    ArtPeriodId = Guid.Parse("68272436-86d1-49cb-b892-54765629a063"),
                    CoverTypeId = Guid.Parse("3bf7e1b8-0d38-4f03-91c1-8b5b3c7c8750"),
                    ArtistId = Guid.Parse("c127dd32-9958-4922-803e-8a157e79f1c5"),
                    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/e/ec/Mona_Lisa%2C_by_Leonardo_da_Vinci%2C_from_C2RMF_retouched.jpg/450px-Mona_Lisa%2C_by_Leonardo_da_Vinci%2C_from_C2RMF_retouched.jpg"

                });
            builder.Entity<Product>()
                .HasData(new
                {
                    ProductId = Guid.Parse("6c2ab8b4-fac4-4f33-a49b-7e8e06e868a6"),
                    ProductName = "The Creation of Adam",
                    Description = "Painting by Michelangelo",
                    Code = "DV003",
                    ListPrice = 7000m,
                    Price = 6500m,
                    Price5 = 4000m,
                    Price10 = 3300m,
                    Technique = "Oil on canvas",
                    QuantityOnStock = 10,
                    ArtPeriodId = Guid.Parse("68272436-86d1-49cb-b892-54765629a063"),
                    CoverTypeId = Guid.Parse("3bf7e1b8-0d38-4f03-91c1-8b5b3c7c8750"),
                    ArtistId = Guid.Parse("c127dd32-9958-4922-803e-8a157e79f1c5"),
                    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5b/Michelangelo_-_Creation_of_Adam_%28cropped%29.jpg/405px-Michelangelo_-_Creation_of_Adam_%28cropped%29.jpg"

                });
            builder.Entity<Product>()
                .HasData(new
                {
                    ProductId = Guid.Parse("2a29c6e1-3003-4bb7-a628-9bb632cf0e30"),
                    ProductName = "Sunrise",
                    Description = "Painting by Claude Monet",
                    Code = "KM024",
                    ListPrice = 35000m,
                    Price = 31000m,
                    Price5 = 26500m,
                    Price10 = 21200m,
                    Technique = "Impressionistic technique",
                    QuantityOnStock = 10,
                    ArtPeriodId = Guid.Parse("68272436-86d1-49cb-b892-54765629a063"),
                    CoverTypeId = Guid.Parse("f4ee79bf-9b4a-4cf5-a66f-2e2f94e0cb17"),
                    ArtistId = Guid.Parse("b452a2a9-7b61-4322-9965-84446d1f6ef0"),
                    ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/59/Monet_-_Impression%2C_Sunrise.jpg/450px-Monet_-_Impression%2C_Sunrise.jpg"

                });
            builder.Entity<OrderDetail>()
                .HasData(new
                {
                    OrderDetailId = Guid.Parse("59fb5fa1-2b76-4aae-9fae-d1b88c5d9b77"),
                    OrderId = Guid.Parse("dda25e9a-8d2f-4b1b-99ff-8b1454b6f455"),
                    ProductId = Guid.Parse("2a29c6e1-3003-4bb7-a628-9bb632cf0e30"),
                    Quantity = 1
                });
        }

        //private readonly static int iterations = 1000;
        //public Tuple<string, string> HashPassword(string password)
        //{

        //    var sBytes = new byte[password.Length];
        //    new RNGCryptoServiceProvider().GetNonZeroBytes(sBytes);
        //    var salt = Convert.ToBase64String(sBytes);

        //    var derivedBytes = new Rfc2898DeriveBytes(password, sBytes, iterations);

        //    return new Tuple<string, string>
        //    (
        //        Convert.ToBase64String(derivedBytes.GetBytes(256)),
        //        salt
        //    );
        //}


        #endregion


    }
}
