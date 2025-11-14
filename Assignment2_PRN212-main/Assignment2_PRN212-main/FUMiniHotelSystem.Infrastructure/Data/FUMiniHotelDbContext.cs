using FUMiniHotelSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FUMiniHotelSystem.Infrastructure.Data;

public class FUMiniHotelDbContext : DbContext
{
    public FUMiniHotelDbContext(DbContextOptions<FUMiniHotelDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<RoomInformation> RoomInformations => Set<RoomInformation>();
    public DbSet<BookingReservation> BookingReservations => Set<BookingReservation>();
    public DbSet<BookingDetail> BookingDetails => Set<BookingDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customer");
            entity.HasKey(e => e.CustomerID);
            entity.Property(e => e.CustomerID).ValueGeneratedOnAdd();
            entity.Property(e => e.CustomerFullName).HasMaxLength(50);
            entity.Property(e => e.Telephone).HasMaxLength(12);
            entity.Property(e => e.EmailAddress).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.EmailAddress).IsUnique();
            entity.Property(e => e.CustomerStatus);
            entity.Property(e => e.Password).HasMaxLength(50);
        });

        modelBuilder.Entity<RoomType>(entity =>
        {
            entity.ToTable("RoomType");
            entity.HasKey(e => e.RoomTypeID);
            entity.Property(e => e.RoomTypeID).ValueGeneratedOnAdd();
            entity.Property(e => e.RoomTypeName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.TypeDescription).HasMaxLength(250);
            entity.Property(e => e.TypeNote).HasMaxLength(250);
        });

        modelBuilder.Entity<RoomInformation>(entity =>
        {
            entity.ToTable("RoomInformation");
            entity.HasKey(e => e.RoomID);
            entity.Property(e => e.RoomID).ValueGeneratedOnAdd();
            entity.Property(e => e.RoomNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.RoomDetailDescription).HasMaxLength(220);
            entity.Property(e => e.RoomPricePerDay).HasPrecision(19, 4);

            entity.HasOne(e => e.RoomType)
                  .WithMany(t => t.RoomInformations)
                  .HasForeignKey(e => e.RoomTypeID)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BookingReservation>(entity =>
        {
            entity.ToTable("BookingReservation");
            entity.HasKey(e => e.BookingReservationID);
            entity.Property(e => e.BookingReservationID).ValueGeneratedNever();
            entity.Property(e => e.TotalPrice).HasPrecision(19, 4);

            entity.HasOne(e => e.Customer)
                  .WithMany(c => c.BookingReservations)
                  .HasForeignKey(e => e.CustomerID)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BookingDetail>(entity =>
        {
            entity.ToTable("BookingDetail");
            entity.HasKey(e => new { e.BookingReservationID, e.RoomID });
            entity.Property(e => e.ActualPrice).HasPrecision(19, 4);

            entity.HasOne(d => d.BookingReservation)
                  .WithMany(r => r.BookingDetails)
                  .HasForeignKey(d => d.BookingReservationID)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.RoomInformation)
                  .WithMany(r => r.BookingDetails)
                  .HasForeignKey(d => d.RoomID)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed data equivalent to SQL script
        modelBuilder.Entity<RoomType>().HasData(
            new RoomType { RoomTypeID = 1, RoomTypeName = "Standard room", TypeDescription = "This is typically the most affordable option and provides basic amenities such as a bed, dresser, and TV.", TypeNote = "N/A" },
            new RoomType { RoomTypeID = 2, RoomTypeName = "Suite", TypeDescription = "Suites usually offer more space and amenities than standard rooms, such as a separate living area, kitchenette, and multiple bathrooms.", TypeNote = "N/A" },
            new RoomType { RoomTypeID = 3, RoomTypeName = "Deluxe room", TypeDescription = "Deluxe rooms offer additional features such as a balcony or sea view, upgraded bedding, and improved décor.", TypeNote = "N/A" },
            new RoomType { RoomTypeID = 4, RoomTypeName = "Executive room", TypeDescription = "Executive rooms are designed for business travelers and offer perks such as free breakfast, evening drink, and high-speed internet.", TypeNote = "N/A" },
            new RoomType { RoomTypeID = 5, RoomTypeName = "Family Room", TypeDescription = "A room specifically designed to accommodate families, often with multiple beds and additional space for children.", TypeNote = "N/A" },
            new RoomType { RoomTypeID = 6, RoomTypeName = "Connecting Room", TypeDescription = "Two or more rooms with a connecting door, providing flexibility for larger groups or families traveling together.", TypeNote = "N/A" },
            new RoomType { RoomTypeID = 7, RoomTypeName = "Penthouse Suite", TypeDescription = "An extravagant, top-floor suite with exceptional views and exclusive amenities, typically chosen for special occasions or VIP guests.", TypeNote = "N/A" },
            new RoomType { RoomTypeID = 8, RoomTypeName = "Bungalow", TypeDescription = "A standalone cottage-style accommodation, providing privacy and a sense of seclusion often within a resort setting", TypeNote = "N/A" }
        );

        modelBuilder.Entity<RoomInformation>().HasData(
            new RoomInformation { RoomID = 1, RoomNumber = "2364", RoomDetailDescription = "A basic room with essential amenities, suitable for individual travelers or couples.", RoomMaxCapacity = 3, RoomTypeID = 1, RoomStatus = 1, RoomPricePerDay = 149.0000m },
            new RoomInformation { RoomID = 2, RoomNumber = "3345", RoomDetailDescription = "Deluxe rooms offer additional features such as a balcony or sea view, upgraded bedding, and improved décor.", RoomMaxCapacity = 5, RoomTypeID = 3, RoomStatus = 1, RoomPricePerDay = 299.0000m },
            new RoomInformation { RoomID = 3, RoomNumber = "4432", RoomDetailDescription = "A luxurious and spacious room with separate living and sleeping areas, ideal for guests seeking extra comfort and space.", RoomMaxCapacity = 4, RoomTypeID = 2, RoomStatus = 1, RoomPricePerDay = 199.0000m },
            new RoomInformation { RoomID = 5, RoomNumber = "3342", RoomDetailDescription = "Foor 3, Window in the North West ", RoomMaxCapacity = 5, RoomTypeID = 5, RoomStatus = 1, RoomPricePerDay = 219.0000m },
            new RoomInformation { RoomID = 7, RoomNumber = "4434", RoomDetailDescription = "Floor 4, main window in the South ", RoomMaxCapacity = 4, RoomTypeID = 1, RoomStatus = 1, RoomPricePerDay = 179.0000m }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerID = 3, CustomerFullName = "William Shakespeare", Telephone = "0903939393", EmailAddress = "WilliamShakespeare@FUMiniHotel.org", CustomerBirthday = new DateOnly(1990, 2, 2), CustomerStatus = 1, Password = "123@" },
            new Customer { CustomerID = 5, CustomerFullName = "Elizabeth Taylor", Telephone = "0903939377", EmailAddress = "ElizabethTaylor@FUMiniHotel.org", CustomerBirthday = new DateOnly(1991, 3, 3), CustomerStatus = 1, Password = "144@" },
            new Customer { CustomerID = 8, CustomerFullName = "James Cameron", Telephone = "0903946582", EmailAddress = "JamesCameron@FUMiniHotel.org", CustomerBirthday = new DateOnly(1992, 11, 10), CustomerStatus = 1, Password = "443@" },
            new Customer { CustomerID = 9, CustomerFullName = "Charles Dickens", Telephone = "0903955633", EmailAddress = "CharlesDickens@FUMiniHotel.org", CustomerBirthday = new DateOnly(1991, 12, 5), CustomerStatus = 1, Password = "563@" },
            new Customer { CustomerID = 10, CustomerFullName = "George Orwell", Telephone = "0913933493", EmailAddress = "GeorgeOrwell@FUMiniHotel.org", CustomerBirthday = new DateOnly(1993, 12, 24), CustomerStatus = 1, Password = "177@" },
            new Customer { CustomerID = 11, CustomerFullName = "Victoria Beckham", Telephone = "0983246773", EmailAddress = "VictoriaBeckham@FUMiniHotel.org", CustomerBirthday = new DateOnly(1990, 9, 9), CustomerStatus = 1, Password = "654@" }
        );

        modelBuilder.Entity<BookingReservation>().HasData(
            new BookingReservation { BookingReservationID = 1, BookingDate = new DateOnly(2023, 12, 20), TotalPrice = 378.0000m, CustomerID = 3, BookingStatus = 1 },
            new BookingReservation { BookingReservationID = 2, BookingDate = new DateOnly(2023, 12, 21), TotalPrice = 1493.0000m, CustomerID = 3, BookingStatus = 1 }
        );

        modelBuilder.Entity<BookingDetail>().HasData(
            new BookingDetail { BookingReservationID = 1, RoomID = 3, StartDate = new DateOnly(2024, 1, 1), EndDate = new DateOnly(2024, 1, 2), ActualPrice = 199.0000m },
            new BookingDetail { BookingReservationID = 1, RoomID = 7, StartDate = new DateOnly(2024, 1, 1), EndDate = new DateOnly(2024, 1, 2), ActualPrice = 179.0000m },
            new BookingDetail { BookingReservationID = 2, RoomID = 3, StartDate = new DateOnly(2024, 1, 5), EndDate = new DateOnly(2024, 1, 6), ActualPrice = 199.0000m },
            new BookingDetail { BookingReservationID = 2, RoomID = 5, StartDate = new DateOnly(2024, 1, 5), EndDate = new DateOnly(2024, 1, 9), ActualPrice = 219.0000m }
        );
    }
}
