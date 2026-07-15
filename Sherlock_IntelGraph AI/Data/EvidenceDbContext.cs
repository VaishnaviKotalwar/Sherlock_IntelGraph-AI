using EvidenceRelationship.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EvidenceRelationship.API.Data;

public class EvidenceDbContext : DbContext
{
    public EvidenceDbContext(DbContextOptions<EvidenceDbContext> options) : base(options)
    {
    }

    public DbSet<Case> Cases => Set<Case>();
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Phone> Phones => Set<Phone>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<CasePerson> CasePersons => Set<CasePerson>();
    public DbSet<CaseVehicle> CaseVehicles => Set<CaseVehicle>();
    public DbSet<CasePhone> CasePhones => Set<CasePhone>();
    public DbSet<CaseLocation> CaseLocations => Set<CaseLocation>();
    public DbSet<Relationship> Relationships => Set<Relationship>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Case>(entity =>
        {
            entity.HasIndex(c => c.CaseNumber).IsUnique();

            entity.HasMany(c => c.Relationships)
                .WithOne(r => r.Case)
                .HasForeignKey(r => r.CaseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CasePerson>(entity =>
        {
            entity.ToTable("CasePersons");
            entity.HasKey(cp => new { cp.CaseId, cp.PersonId });
            entity.HasIndex(cp => cp.PersonId);

            entity.Property(cp => cp.CaseRole)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(cp => cp.ConfidenceScore)
                .HasPrecision(5, 2);

            entity.HasOne(cp => cp.Case)
                .WithMany(c => c.CasePersons)
                .HasForeignKey(cp => cp.CaseId)
                .HasConstraintName("FK_CasePersons_Cases_CaseId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cp => cp.Person)
                .WithMany(p => p.CasePersons)
                .HasForeignKey(cp => cp.PersonId)
                .HasConstraintName("FK_CasePersons_Persons_PersonId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CaseVehicle>(entity =>
        {
            entity.ToTable("CaseVehicles");
            entity.HasKey(cv => new { cv.CaseId, cv.VehicleId });
            entity.HasIndex(cv => cv.VehicleId);

            entity.Property(cv => cv.CaseRole)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(cv => cv.ConfidenceScore)
                .HasPrecision(5, 2);

            entity.HasOne(cv => cv.Case)
                .WithMany(c => c.CaseVehicles)
                .HasForeignKey(cv => cv.CaseId)
                .HasConstraintName("FK_CaseVehicles_Cases_CaseId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cv => cv.Vehicle)
                .WithMany(v => v.CaseVehicles)
                .HasForeignKey(cv => cv.VehicleId)
                .HasConstraintName("FK_CaseVehicles_Vehicles_VehicleId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CasePhone>(entity =>
        {
            entity.ToTable("CasePhones");
            entity.HasKey(cp => new { cp.CaseId, cp.PhoneId });
            entity.HasIndex(cp => cp.PhoneId);

            entity.Property(cp => cp.CaseRole)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(cp => cp.ConfidenceScore)
                .HasPrecision(5, 2);

            entity.HasOne(cp => cp.Case)
                .WithMany(c => c.CasePhones)
                .HasForeignKey(cp => cp.CaseId)
                .HasConstraintName("FK_CasePhones_Cases_CaseId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cp => cp.Phone)
                .WithMany(p => p.CasePhones)
                .HasForeignKey(cp => cp.PhoneId)
                .HasConstraintName("FK_CasePhones_Phones_PhoneId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CaseLocation>(entity =>
        {
            entity.ToTable("CaseLocations");
            entity.HasKey(cl => new { cl.CaseId, cl.LocationId });
            entity.HasIndex(cl => cl.LocationId);

            entity.Property(cl => cl.CaseRole)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(cl => cl.ConfidenceScore)
                .HasPrecision(5, 2);

            entity.HasOne(cl => cl.Case)
                .WithMany(c => c.CaseLocations)
                .HasForeignKey(cl => cl.CaseId)
                .HasConstraintName("FK_CaseLocations_Cases_CaseId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cl => cl.Location)
                .WithMany(l => l.CaseLocations)
                .HasForeignKey(cl => cl.LocationId)
                .HasConstraintName("FK_CaseLocations_Locations_LocationId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Relationship>(entity =>
        {
            entity.Property(r => r.ConfidenceScore).HasPrecision(5, 2);

            entity.HasOne(r => r.SourcePerson)
                .WithMany(p => p.SourceRelationships)
                .HasForeignKey(r => r.SourcePersonId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.TargetPerson)
                .WithMany(p => p.TargetRelationships)
                .HasForeignKey(r => r.TargetPersonId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.SourceVehicle)
                .WithMany(v => v.SourceRelationships)
                .HasForeignKey(r => r.SourceVehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.TargetVehicle)
                .WithMany(v => v.TargetRelationships)
                .HasForeignKey(r => r.TargetVehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.SourcePhone)
                .WithMany(p => p.SourceRelationships)
                .HasForeignKey(r => r.SourcePhoneId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.TargetPhone)
                .WithMany(p => p.TargetRelationships)
                .HasForeignKey(r => r.TargetPhoneId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.SourceLocation)
                .WithMany(l => l.SourceRelationships)
                .HasForeignKey(r => r.SourceLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.TargetLocation)
                .WithMany(l => l.TargetRelationships)
                .HasForeignKey(r => r.TargetLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Relationship_SourceEntity",
                "[SourcePersonId] IS NOT NULL OR [SourceVehicleId] IS NOT NULL OR [SourcePhoneId] IS NOT NULL OR [SourceLocationId] IS NOT NULL"));

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Relationship_TargetEntity",
                "[TargetPersonId] IS NOT NULL OR [TargetVehicleId] IS NOT NULL OR [TargetPhoneId] IS NOT NULL OR [TargetLocationId] IS NOT NULL"));
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.Property(l => l.Latitude).HasPrecision(9, 6);
            entity.Property(l => l.Longitude).HasPrecision(9, 6);
        });

        modelBuilder.Entity<Case>().HasData(
            new Case { CaseId = 1, CaseNumber = "PSJ-2025-0001", Title = "South District Pharmacy Burglary", Description = "Late-night pharmacy burglary via rear alley entry.", OpenedOn = new DateTime(2025, 1, 5), Status = "Open" },
            new Case { CaseId = 2, CaseNumber = "PSJ-2025-0002", Title = "Transit Hub Pickpocket Ring", Description = "Coordinated distraction theft near ticket kiosks.", OpenedOn = new DateTime(2025, 1, 9), Status = "Open" },
            new Case { CaseId = 3, CaseNumber = "PSJ-2025-0003", Title = "Warehouse Copper Theft", Description = "Targeted nighttime metal theft from industrial lots.", OpenedOn = new DateTime(2025, 1, 14), Status = "Open" },
            new Case { CaseId = 4, CaseNumber = "PSJ-2025-0004", Title = "ATM Skimming Cluster", Description = "Portable skimmer deployment on suburban ATMs.", OpenedOn = new DateTime(2025, 1, 22), Status = "Open" },
            new Case { CaseId = 5, CaseNumber = "PSJ-2025-0005", Title = "School Zone Narcotics Delivery", Description = "Short-duration curbside handoffs near schools.", OpenedOn = new DateTime(2025, 2, 1), Status = "Open" },
            new Case { CaseId = 6, CaseNumber = "PSJ-2025-0006", Title = "Northside Pharmacy Burglary", Description = "Late-night pharmacy burglary via rear alley entry.", OpenedOn = new DateTime(2025, 2, 8), Status = "Open" },
            new Case { CaseId = 7, CaseNumber = "PSJ-2025-0007", Title = "Fraudulent Tow Truck Activity", Description = "Impersonation of licensed towing operators.", OpenedOn = new DateTime(2025, 2, 15), Status = "Open" },
            new Case { CaseId = 8, CaseNumber = "PSJ-2025-0008", Title = "Mobile Phone Snatch Pattern", Description = "Fast grab-and-run theft near nightlife zones.", OpenedOn = new DateTime(2025, 2, 20), Status = "Open" },
            new Case { CaseId = 9, CaseNumber = "PSJ-2025-0009", Title = "Commercial Arson Attempt", Description = "Ignition accelerants placed at service entrances.", OpenedOn = new DateTime(2025, 2, 25), Status = "Open" },
            new Case { CaseId = 10, CaseNumber = "PSJ-2025-0010", Title = "Auto Parts Chop Shop", Description = "VIN swapping and resale of stripped vehicles.", OpenedOn = new DateTime(2025, 3, 2), Status = "Open" },
            new Case { CaseId = 11, CaseNumber = "PSJ-2025-0011", Title = "Card Cloning at Fuel Stations", Description = "Card data theft from unattended pumps.", OpenedOn = new DateTime(2025, 3, 9), Status = "Open" },
            new Case { CaseId = 12, CaseNumber = "PSJ-2025-0012", Title = "West End Pharmacy Burglary", Description = "Late-night pharmacy burglary via rear alley entry.", OpenedOn = new DateTime(2025, 3, 15), Status = "Open" },
            new Case { CaseId = 13, CaseNumber = "PSJ-2025-0013", Title = "Payroll Robbery Crew", Description = "Surveillance of cash pickups before interception.", OpenedOn = new DateTime(2025, 3, 22), Status = "Open" },
            new Case { CaseId = 14, CaseNumber = "PSJ-2025-0014", Title = "Online Extortion Cell", Description = "Threat messaging backed by doxxed personal data.", OpenedOn = new DateTime(2025, 3, 28), Status = "Open" },
            new Case { CaseId = 15, CaseNumber = "PSJ-2025-0015", Title = "Port Cargo Diversion", Description = "Container tampering and manifest manipulation.", OpenedOn = new DateTime(2025, 4, 4), Status = "Open" });

        modelBuilder.Entity<Person>().HasData(
            new Person { PersonId = 1, FirstName = "Darius", LastName = "Mills", Alias = "Lockpick", DateOfBirth = new DateOnly(1991, 4, 13), GovernmentId = "TX-491-22-7781", IsPersonOfInterest = true },
            new Person { PersonId = 2, FirstName = "Elena", LastName = "Ruiz", Alias = "CrowdFox", DateOfBirth = new DateOnly(1994, 8, 9), GovernmentId = "TX-332-54-9103", IsPersonOfInterest = true },
            new Person { PersonId = 3, FirstName = "Mason", LastName = "Doyle", Alias = "Copper Jack", DateOfBirth = new DateOnly(1988, 2, 20), GovernmentId = "TX-774-10-2674", IsPersonOfInterest = true },
            new Person { PersonId = 4, FirstName = "Priya", LastName = "Nair", Alias = "Patch", DateOfBirth = new DateOnly(1990, 12, 17), GovernmentId = "TX-668-08-5145", IsPersonOfInterest = true },
            new Person { PersonId = 5, FirstName = "Troy", LastName = "Bennett", Alias = "Coach", DateOfBirth = new DateOnly(1986, 11, 2), GovernmentId = "TX-510-90-6112", IsPersonOfInterest = true },
            new Person { PersonId = 6, FirstName = "Kellan", LastName = "Shaw", Alias = "Rear Door", DateOfBirth = new DateOnly(1992, 6, 27), GovernmentId = "TX-918-33-2004", IsPersonOfInterest = true },
            new Person { PersonId = 7, FirstName = "Renee", LastName = "Park", Alias = "Tow Queen", DateOfBirth = new DateOnly(1989, 9, 4), GovernmentId = "TX-204-73-9910", IsPersonOfInterest = true },
            new Person { PersonId = 8, FirstName = "Jalen", LastName = "Ibarra", Alias = "Runner J", DateOfBirth = new DateOnly(1998, 1, 12), GovernmentId = "TX-602-71-1448", IsPersonOfInterest = true },
            new Person { PersonId = 9, FirstName = "Noah", LastName = "Vega", Alias = "Spark", DateOfBirth = new DateOnly(1987, 7, 5), GovernmentId = "TX-720-66-4330", IsPersonOfInterest = true },
            new Person { PersonId = 10, FirstName = "Brent", LastName = "Kim", Alias = "VIN Doc", DateOfBirth = new DateOnly(1985, 3, 14), GovernmentId = "TX-310-77-8820", IsPersonOfInterest = true },
            new Person { PersonId = 11, FirstName = "Sofia", LastName = "Lane", Alias = "PumpGhost", DateOfBirth = new DateOnly(1993, 5, 30), GovernmentId = "TX-808-20-7406", IsPersonOfInterest = true },
            new Person { PersonId = 12, FirstName = "Mikhail", LastName = "Orlov", Alias = "Alley Key", DateOfBirth = new DateOnly(1991, 10, 18), GovernmentId = "TX-453-21-6613", IsPersonOfInterest = true },
            new Person { PersonId = 13, FirstName = "Dana", LastName = "Cole", Alias = "Ledger", DateOfBirth = new DateOnly(1988, 4, 22), GovernmentId = "TX-167-49-5201", IsPersonOfInterest = true },
            new Person { PersonId = 14, FirstName = "Isaac", LastName = "Moore", Alias = "Cipher", DateOfBirth = new DateOnly(1995, 2, 8), GovernmentId = "TX-902-02-3399", IsPersonOfInterest = true },
            new Person { PersonId = 15, FirstName = "Leah", LastName = "Tran", Alias = "Manifest", DateOfBirth = new DateOnly(1990, 1, 25), GovernmentId = "TX-285-39-1108", IsPersonOfInterest = true });

        modelBuilder.Entity<Vehicle>().HasData(
            new Vehicle { VehicleId = 1, PlateNumber = "TX-LM2-7714", Vin = "1FTNE2CM1FKA12101", Make = "Ford", Model = "Transit", Color = "White", Year = 2019, IsStolen = false },
            new Vehicle { VehicleId = 2, PlateNumber = "TX-QR8-1193", Vin = "3N1AB7AP4HY287661", Make = "Nissan", Model = "Sentra", Color = "Gray", Year = 2017, IsStolen = false },
            new Vehicle { VehicleId = 3, PlateNumber = "TX-JD3-9045", Vin = "1C4RJFCG8KC617253", Make = "Jeep", Model = "Grand Cherokee", Color = "Black", Year = 2019, IsStolen = true },
            new Vehicle { VehicleId = 4, PlateNumber = "TX-AG1-4438", Vin = "2T1BURHE0JC041215", Make = "Toyota", Model = "Corolla", Color = "Blue", Year = 2018, IsStolen = false },
            new Vehicle { VehicleId = 5, PlateNumber = "TX-KN6-2209", Vin = "1GNSKCKC8GR402114", Make = "Chevrolet", Model = "Tahoe", Color = "Black", Year = 2016, IsStolen = false },
            new Vehicle { VehicleId = 6, PlateNumber = "TX-LM2-7714", Vin = "1FTNE2CM1FKA12101", Make = "Ford", Model = "Transit", Color = "White", Year = 2019, IsStolen = false },
            new Vehicle { VehicleId = 7, PlateNumber = "TX-TW5-3321", Vin = "1FDXF46S12EC58321", Make = "Ford", Model = "F-450", Color = "White", Year = 2020, IsStolen = false },
            new Vehicle { VehicleId = 8, PlateNumber = "TX-NP7-5610", Vin = "2HGFC2F68JH550201", Make = "Honda", Model = "Civic", Color = "Red", Year = 2018, IsStolen = false },
            new Vehicle { VehicleId = 9, PlateNumber = "TX-HR4-7318", Vin = "1GKS2HKJ0GR179155", Make = "GMC", Model = "Yukon", Color = "Silver", Year = 2016, IsStolen = false },
            new Vehicle { VehicleId = 10, PlateNumber = "TX-VC9-6488", Vin = "1C6RR7LT7HS808431", Make = "Ram", Model = "1500", Color = "Black", Year = 2017, IsStolen = true },
            new Vehicle { VehicleId = 11, PlateNumber = "TX-PM2-8840", Vin = "1N4AL3AP5GC205410", Make = "Nissan", Model = "Altima", Color = "White", Year = 2016, IsStolen = false },
            new Vehicle { VehicleId = 12, PlateNumber = "TX-LM2-7714", Vin = "1FTNE2CM1FKA12101", Make = "Ford", Model = "Transit", Color = "White", Year = 2019, IsStolen = false },
            new Vehicle { VehicleId = 13, PlateNumber = "TX-RB3-1407", Vin = "5NPE34AF6FH182340", Make = "Hyundai", Model = "Sonata", Color = "Gray", Year = 2015, IsStolen = false },
            new Vehicle { VehicleId = 14, PlateNumber = "TX-EX1-2569", Vin = "1HGCR2F56FA145601", Make = "Honda", Model = "Accord", Color = "Black", Year = 2015, IsStolen = false },
            new Vehicle { VehicleId = 15, PlateNumber = "TX-CG4-9902", Vin = "1XPWD49X7DD182265", Make = "Peterbilt", Model = "579", Color = "Blue", Year = 2021, IsStolen = false });

        modelBuilder.Entity<Phone>().HasData(
            new Phone { PhoneId = 1, PhoneNumber = "+1-555-0131", Imei = "356938035643809", Imsi = "310150123450001", Carrier = "MetroNet", IsBurner = true },
            new Phone { PhoneId = 2, PhoneNumber = "+1-555-0199", Imei = "353490067821194", Imsi = "310150123450002", Carrier = "MetroNet", IsBurner = true },
            new Phone { PhoneId = 3, PhoneNumber = "+1-555-0173", Imei = "861181042775431", Imsi = "310150123450003", Carrier = "AmeriCell", IsBurner = false },
            new Phone { PhoneId = 4, PhoneNumber = "+1-555-0128", Imei = "356996104221578", Imsi = "310150123450004", Carrier = "AmeriCell", IsBurner = true },
            new Phone { PhoneId = 5, PhoneNumber = "+1-555-0186", Imei = "354120090045672", Imsi = "310150123450005", Carrier = "SkyMobile", IsBurner = true },
            new Phone { PhoneId = 6, PhoneNumber = "+1-555-0131", Imei = "356938035643809", Imsi = "310150123450006", Carrier = "MetroNet", IsBurner = true },
            new Phone { PhoneId = 7, PhoneNumber = "+1-555-0144", Imei = "353918051006314", Imsi = "310150123450007", Carrier = "SkyMobile", IsBurner = false },
            new Phone { PhoneId = 8, PhoneNumber = "+1-555-0199", Imei = "353490067821194", Imsi = "310150123450008", Carrier = "MetroNet", IsBurner = true },
            new Phone { PhoneId = 9, PhoneNumber = "+1-555-0167", Imei = "860924054199005", Imsi = "310150123450009", Carrier = "AmeriCell", IsBurner = false },
            new Phone { PhoneId = 10, PhoneNumber = "+1-555-0112", Imei = "355764090223511", Imsi = "310150123450010", Carrier = "MetroNet", IsBurner = false },
            new Phone { PhoneId = 11, PhoneNumber = "+1-555-0179", Imei = "353490061112507", Imsi = "310150123450011", Carrier = "SkyMobile", IsBurner = true },
            new Phone { PhoneId = 12, PhoneNumber = "+1-555-0131", Imei = "356938035643809", Imsi = "310150123450012", Carrier = "MetroNet", IsBurner = true },
            new Phone { PhoneId = 13, PhoneNumber = "+1-555-0155", Imei = "359875106023590", Imsi = "310150123450013", Carrier = "AmeriCell", IsBurner = false },
            new Phone { PhoneId = 14, PhoneNumber = "+1-555-0199", Imei = "353490067821194", Imsi = "310150123450014", Carrier = "MetroNet", IsBurner = true },
            new Phone { PhoneId = 15, PhoneNumber = "+1-555-0103", Imei = "356789109921440", Imsi = "310150123450015", Carrier = "SkyMobile", IsBurner = false });

        modelBuilder.Entity<Location>().HasData(
            new Location { LocationId = 1, Name = "Hillcrest Pharmacy", Address = "412 Hillcrest Ave", Latitude = 29.760421m, Longitude = -95.369804m, ObservedAt = new DateTime(2025, 1, 4, 23, 40, 0) },
            new Location { LocationId = 2, Name = "Central Transit Hub", Address = "1200 Union St", Latitude = 29.755500m, Longitude = -95.362100m, ObservedAt = new DateTime(2025, 1, 8, 18, 15, 0) },
            new Location { LocationId = 3, Name = "Bayline Warehouse 7", Address = "88 Dockside Rd", Latitude = 29.732200m, Longitude = -95.329900m, ObservedAt = new DateTime(2025, 1, 13, 2, 10, 0) },
            new Location { LocationId = 4, Name = "Maple ATM Plaza", Address = "905 Maple Dr", Latitude = 29.811200m, Longitude = -95.401100m, ObservedAt = new DateTime(2025, 1, 21, 20, 5, 0) },
            new Location { LocationId = 5, Name = "Oakridge High Perimeter", Address = "77 Oakridge Blvd", Latitude = 29.702300m, Longitude = -95.450800m, ObservedAt = new DateTime(2025, 1, 31, 16, 20, 0) },
            new Location { LocationId = 6, Name = "Northside Care Pharmacy", Address = "990 North Main", Latitude = 29.821200m, Longitude = -95.355200m, ObservedAt = new DateTime(2025, 2, 7, 23, 58, 0) },
            new Location { LocationId = 7, Name = "Interstate Lot C", Address = "450 Beltway S", Latitude = 29.665200m, Longitude = -95.322200m, ObservedAt = new DateTime(2025, 2, 14, 11, 35, 0) },
            new Location { LocationId = 8, Name = "Riverwalk Night District", Address = "33 Lantern Row", Latitude = 29.748500m, Longitude = -95.358700m, ObservedAt = new DateTime(2025, 2, 19, 22, 45, 0) },
            new Location { LocationId = 9, Name = "Fulton Auto Center", Address = "610 Fulton St", Latitude = 29.773600m, Longitude = -95.347500m, ObservedAt = new DateTime(2025, 2, 24, 3, 25, 0) },
            new Location { LocationId = 10, Name = "Eastline Salvage Yard", Address = "1401 Cargo Way", Latitude = 29.690200m, Longitude = -95.280300m, ObservedAt = new DateTime(2025, 3, 1, 1, 50, 0) },
            new Location { LocationId = 11, Name = "North Fuel Stop", Address = "1990 I-45 Service Rd", Latitude = 29.842100m, Longitude = -95.374300m, ObservedAt = new DateTime(2025, 3, 8, 4, 10, 0) },
            new Location { LocationId = 12, Name = "West End Pharmacy", Address = "2400 Briar St", Latitude = 29.739100m, Longitude = -95.422900m, ObservedAt = new DateTime(2025, 3, 14, 23, 30, 0) },
            new Location { LocationId = 13, Name = "Civic Payroll Office", Address = "501 Treasury Ln", Latitude = 29.757700m, Longitude = -95.365200m, ObservedAt = new DateTime(2025, 3, 21, 9, 10, 0) },
            new Location { LocationId = 14, Name = "Midtown Co-Work Suite", Address = "275 Code Ave", Latitude = 29.742200m, Longitude = -95.390700m, ObservedAt = new DateTime(2025, 3, 27, 13, 5, 0) },
            new Location { LocationId = 15, Name = "Port Gate 4", Address = "1 Harbor Point", Latitude = 29.715400m, Longitude = -95.267600m, ObservedAt = new DateTime(2025, 4, 3, 5, 45, 0) });

        modelBuilder.Entity<CasePerson>().HasData(
            new CasePerson { CaseId = 1, PersonId = 1, CaseRole = "Suspect", ConfidenceScore = 96.40m },
            new CasePerson { CaseId = 1, PersonId = 6, CaseRole = "Accomplice", ConfidenceScore = 81.25m },
            new CasePerson { CaseId = 2, PersonId = 2, CaseRole = "Suspect", ConfidenceScore = 92.10m },
            new CasePerson { CaseId = 2, PersonId = 8, CaseRole = "Witness", ConfidenceScore = 63.50m },
            new CasePerson { CaseId = 3, PersonId = 3, CaseRole = "Suspect", ConfidenceScore = 90.30m },
            new CasePerson { CaseId = 3, PersonId = 10, CaseRole = "Associate", ConfidenceScore = 72.80m },
            new CasePerson { CaseId = 4, PersonId = 4, CaseRole = "Suspect", ConfidenceScore = 88.00m },
            new CasePerson { CaseId = 4, PersonId = 11, CaseRole = "PersonOfInterest", ConfidenceScore = 69.40m },
            new CasePerson { CaseId = 5, PersonId = 5, CaseRole = "Suspect", ConfidenceScore = 94.10m },
            new CasePerson { CaseId = 6, PersonId = 6, CaseRole = "Suspect", ConfidenceScore = 95.60m },
            new CasePerson { CaseId = 6, PersonId = 1, CaseRole = "Associate", ConfidenceScore = 84.75m },
            new CasePerson { CaseId = 7, PersonId = 7, CaseRole = "Suspect", ConfidenceScore = 91.10m },
            new CasePerson { CaseId = 8, PersonId = 8, CaseRole = "Suspect", ConfidenceScore = 86.20m },
            new CasePerson { CaseId = 8, PersonId = 2, CaseRole = "Associate", ConfidenceScore = 70.95m },
            new CasePerson { CaseId = 9, PersonId = 9, CaseRole = "Suspect", ConfidenceScore = 89.45m },
            new CasePerson { CaseId = 10, PersonId = 10, CaseRole = "Suspect", ConfidenceScore = 90.85m },
            new CasePerson { CaseId = 11, PersonId = 11, CaseRole = "Suspect", ConfidenceScore = 93.15m },
            new CasePerson { CaseId = 12, PersonId = 12, CaseRole = "Suspect", ConfidenceScore = 96.75m },
            new CasePerson { CaseId = 12, PersonId = 1, CaseRole = "Associate", ConfidenceScore = 80.30m },
            new CasePerson { CaseId = 13, PersonId = 13, CaseRole = "Suspect", ConfidenceScore = 87.55m },
            new CasePerson { CaseId = 14, PersonId = 14, CaseRole = "Suspect", ConfidenceScore = 92.90m },
            new CasePerson { CaseId = 14, PersonId = 2, CaseRole = "Associate", ConfidenceScore = 74.00m },
            new CasePerson { CaseId = 15, PersonId = 15, CaseRole = "Suspect", ConfidenceScore = 89.95m });

        modelBuilder.Entity<CaseVehicle>().HasData(
            new CaseVehicle { CaseId = 1, VehicleId = 1, CaseRole = "Getaway", ConfidenceScore = 95.10m },
            new CaseVehicle { CaseId = 2, VehicleId = 2, CaseRole = "Primary", ConfidenceScore = 88.45m },
            new CaseVehicle { CaseId = 3, VehicleId = 3, CaseRole = "Primary", ConfidenceScore = 90.20m },
            new CaseVehicle { CaseId = 4, VehicleId = 4, CaseRole = "Primary", ConfidenceScore = 87.75m },
            new CaseVehicle { CaseId = 5, VehicleId = 5, CaseRole = "Distribution", ConfidenceScore = 91.35m },
            new CaseVehicle { CaseId = 6, VehicleId = 1, CaseRole = "Getaway", ConfidenceScore = 96.00m },
            new CaseVehicle { CaseId = 7, VehicleId = 7, CaseRole = "Primary", ConfidenceScore = 92.65m },
            new CaseVehicle { CaseId = 8, VehicleId = 8, CaseRole = "Primary", ConfidenceScore = 85.15m },
            new CaseVehicle { CaseId = 9, VehicleId = 9, CaseRole = "Primary", ConfidenceScore = 83.95m },
            new CaseVehicle { CaseId = 10, VehicleId = 10, CaseRole = "Primary", ConfidenceScore = 89.80m },
            new CaseVehicle { CaseId = 11, VehicleId = 11, CaseRole = "Primary", ConfidenceScore = 88.90m },
            new CaseVehicle { CaseId = 12, VehicleId = 1, CaseRole = "Getaway", ConfidenceScore = 96.85m },
            new CaseVehicle { CaseId = 13, VehicleId = 13, CaseRole = "Primary", ConfidenceScore = 84.70m },
            new CaseVehicle { CaseId = 14, VehicleId = 14, CaseRole = "Primary", ConfidenceScore = 82.25m },
            new CaseVehicle { CaseId = 15, VehicleId = 15, CaseRole = "Primary", ConfidenceScore = 90.55m });

        modelBuilder.Entity<CasePhone>().HasData(
            new CasePhone { CaseId = 1, PhoneId = 1, CaseRole = "Coordinator", ConfidenceScore = 94.60m },
            new CasePhone { CaseId = 2, PhoneId = 2, CaseRole = "Coordinator", ConfidenceScore = 89.30m },
            new CasePhone { CaseId = 3, PhoneId = 3, CaseRole = "Coordinator", ConfidenceScore = 84.25m },
            new CasePhone { CaseId = 4, PhoneId = 4, CaseRole = "Coordinator", ConfidenceScore = 86.70m },
            new CasePhone { CaseId = 5, PhoneId = 5, CaseRole = "Coordinator", ConfidenceScore = 93.20m },
            new CasePhone { CaseId = 6, PhoneId = 1, CaseRole = "Coordinator", ConfidenceScore = 95.90m },
            new CasePhone { CaseId = 7, PhoneId = 7, CaseRole = "Coordinator", ConfidenceScore = 82.55m },
            new CasePhone { CaseId = 8, PhoneId = 2, CaseRole = "Coordinator", ConfidenceScore = 91.05m },
            new CasePhone { CaseId = 9, PhoneId = 9, CaseRole = "Coordinator", ConfidenceScore = 80.35m },
            new CasePhone { CaseId = 10, PhoneId = 10, CaseRole = "Coordinator", ConfidenceScore = 87.10m },
            new CasePhone { CaseId = 11, PhoneId = 11, CaseRole = "Coordinator", ConfidenceScore = 91.40m },
            new CasePhone { CaseId = 12, PhoneId = 1, CaseRole = "Coordinator", ConfidenceScore = 96.20m },
            new CasePhone { CaseId = 13, PhoneId = 13, CaseRole = "Coordinator", ConfidenceScore = 86.45m },
            new CasePhone { CaseId = 14, PhoneId = 2, CaseRole = "Coordinator", ConfidenceScore = 94.15m },
            new CasePhone { CaseId = 15, PhoneId = 15, CaseRole = "Coordinator", ConfidenceScore = 85.95m });

        modelBuilder.Entity<CaseLocation>().HasData(
            new CaseLocation { CaseId = 1, LocationId = 1, CaseRole = "PrimaryScene", ConfidenceScore = 97.00m },
            new CaseLocation { CaseId = 1, LocationId = 6, CaseRole = "LinkedScene", ConfidenceScore = 76.80m },
            new CaseLocation { CaseId = 2, LocationId = 2, CaseRole = "PrimaryScene", ConfidenceScore = 90.15m },
            new CaseLocation { CaseId = 2, LocationId = 8, CaseRole = "LinkedScene", ConfidenceScore = 71.40m },
            new CaseLocation { CaseId = 3, LocationId = 3, CaseRole = "PrimaryScene", ConfidenceScore = 92.60m },
            new CaseLocation { CaseId = 4, LocationId = 4, CaseRole = "PrimaryScene", ConfidenceScore = 89.55m },
            new CaseLocation { CaseId = 5, LocationId = 5, CaseRole = "PrimaryScene", ConfidenceScore = 94.25m },
            new CaseLocation { CaseId = 6, LocationId = 6, CaseRole = "PrimaryScene", ConfidenceScore = 96.10m },
            new CaseLocation { CaseId = 7, LocationId = 7, CaseRole = "PrimaryScene", ConfidenceScore = 88.30m },
            new CaseLocation { CaseId = 8, LocationId = 8, CaseRole = "PrimaryScene", ConfidenceScore = 87.45m },
            new CaseLocation { CaseId = 8, LocationId = 2, CaseRole = "LinkedScene", ConfidenceScore = 68.20m },
            new CaseLocation { CaseId = 9, LocationId = 9, CaseRole = "PrimaryScene", ConfidenceScore = 84.90m },
            new CaseLocation { CaseId = 10, LocationId = 10, CaseRole = "PrimaryScene", ConfidenceScore = 91.75m },
            new CaseLocation { CaseId = 11, LocationId = 11, CaseRole = "PrimaryScene", ConfidenceScore = 90.40m },
            new CaseLocation { CaseId = 12, LocationId = 12, CaseRole = "PrimaryScene", ConfidenceScore = 97.35m },
            new CaseLocation { CaseId = 12, LocationId = 1, CaseRole = "LinkedScene", ConfidenceScore = 79.60m },
            new CaseLocation { CaseId = 13, LocationId = 13, CaseRole = "PrimaryScene", ConfidenceScore = 86.55m },
            new CaseLocation { CaseId = 14, LocationId = 14, CaseRole = "PrimaryScene", ConfidenceScore = 93.80m },
            new CaseLocation { CaseId = 15, LocationId = 15, CaseRole = "PrimaryScene", ConfidenceScore = 89.10m });

        modelBuilder.Entity<Relationship>().HasData(
            new Relationship { RelationshipId = 1, CaseId = 1, RelationshipType = "Operates", Description = "Suspect observed driving white van.", ConfidenceScore = 91.20m, DetectedOn = new DateTime(2025, 1, 5), SourcePersonId = 1, TargetVehicleId = 1 },
            new Relationship { RelationshipId = 2, CaseId = 1, RelationshipType = "Uses", Description = "Burner phone active during burglary window.", ConfidenceScore = 89.10m, DetectedOn = new DateTime(2025, 1, 5), SourcePersonId = 1, TargetPhoneId = 1 },
            new Relationship { RelationshipId = 3, CaseId = 2, RelationshipType = "Operates", Description = "Driver circles transit exits repeatedly.", ConfidenceScore = 84.50m, DetectedOn = new DateTime(2025, 1, 9), SourcePersonId = 2, TargetVehicleId = 2 },
            new Relationship { RelationshipId = 4, CaseId = 2, RelationshipType = "Uses", Description = "Shared pickup coordination number.", ConfidenceScore = 86.40m, DetectedOn = new DateTime(2025, 1, 9), SourcePersonId = 2, TargetPhoneId = 2 },
            new Relationship { RelationshipId = 5, CaseId = 3, RelationshipType = "Operates", Description = "SUV used for tool transport.", ConfidenceScore = 88.00m, DetectedOn = new DateTime(2025, 1, 14), SourcePersonId = 3, TargetVehicleId = 3 },
            new Relationship { RelationshipId = 6, CaseId = 3, RelationshipType = "Uses", Description = "Primary coordination device seized.", ConfidenceScore = 82.70m, DetectedOn = new DateTime(2025, 1, 14), SourcePersonId = 3, TargetPhoneId = 3 },
            new Relationship { RelationshipId = 7, CaseId = 4, RelationshipType = "Operates", Description = "Sedan parked near skimming target ATM.", ConfidenceScore = 90.25m, DetectedOn = new DateTime(2025, 1, 22), SourcePersonId = 4, TargetVehicleId = 4 },
            new Relationship { RelationshipId = 8, CaseId = 4, RelationshipType = "Uses", Description = "Device setup instructions via disposable line.", ConfidenceScore = 85.80m, DetectedOn = new DateTime(2025, 1, 22), SourcePersonId = 4, TargetPhoneId = 4 },
            new Relationship { RelationshipId = 9, CaseId = 5, RelationshipType = "Operates", Description = "SUV seen in three delivery stops.", ConfidenceScore = 87.95m, DetectedOn = new DateTime(2025, 2, 1), SourcePersonId = 5, TargetVehicleId = 5 },
            new Relationship { RelationshipId = 10, CaseId = 5, RelationshipType = "Uses", Description = "Encrypted messages from burner line.", ConfidenceScore = 92.60m, DetectedOn = new DateTime(2025, 2, 1), SourcePersonId = 5, TargetPhoneId = 5 },
            new Relationship { RelationshipId = 11, CaseId = 6, RelationshipType = "Operates", Description = "Same van pattern as case PSJ-2025-0001.", ConfidenceScore = 94.10m, DetectedOn = new DateTime(2025, 2, 8), SourcePersonId = 6, TargetVehicleId = 6 },
            new Relationship { RelationshipId = 12, CaseId = 6, RelationshipType = "Uses", Description = "Phone matches prior burglary contact list.", ConfidenceScore = 93.75m, DetectedOn = new DateTime(2025, 2, 8), SourcePersonId = 6, TargetPhoneId = 6 },
            new Relationship { RelationshipId = 13, CaseId = 7, RelationshipType = "Operates", Description = "Tow truck used in unauthorized removals.", ConfidenceScore = 89.90m, DetectedOn = new DateTime(2025, 2, 15), SourcePersonId = 7, TargetVehicleId = 7 },
            new Relationship { RelationshipId = 14, CaseId = 7, RelationshipType = "Uses", Description = "Dispatch impersonation calls traced.", ConfidenceScore = 84.90m, DetectedOn = new DateTime(2025, 2, 15), SourcePersonId = 7, TargetPhoneId = 7 },
            new Relationship { RelationshipId = 15, CaseId = 8, RelationshipType = "Operates", Description = "Escape vehicle seen near nightlife strip.", ConfidenceScore = 86.20m, DetectedOn = new DateTime(2025, 2, 20), SourcePersonId = 8, TargetVehicleId = 8 },
            new Relationship { RelationshipId = 16, CaseId = 8, RelationshipType = "Uses", Description = "Phone number overlaps transit ring case.", ConfidenceScore = 91.85m, DetectedOn = new DateTime(2025, 2, 20), SourcePersonId = 8, TargetPhoneId = 8 },
            new Relationship { RelationshipId = 17, CaseId = 9, RelationshipType = "Operates", Description = "SUV recorded circling targeted site.", ConfidenceScore = 80.40m, DetectedOn = new DateTime(2025, 2, 25), SourcePersonId = 9, TargetVehicleId = 9 },
            new Relationship { RelationshipId = 18, CaseId = 9, RelationshipType = "Uses", Description = "Call records align with ignition timeline.", ConfidenceScore = 83.15m, DetectedOn = new DateTime(2025, 2, 25), SourcePersonId = 9, TargetPhoneId = 9 },
            new Relationship { RelationshipId = 19, CaseId = 10, RelationshipType = "Operates", Description = "Pickup used to move stripped parts.", ConfidenceScore = 90.60m, DetectedOn = new DateTime(2025, 3, 2), SourcePersonId = 10, TargetVehicleId = 10 },
            new Relationship { RelationshipId = 20, CaseId = 10, RelationshipType = "Uses", Description = "Phone active at chop shop overnight.", ConfidenceScore = 88.15m, DetectedOn = new DateTime(2025, 3, 2), SourcePersonId = 10, TargetPhoneId = 10 },
            new Relationship { RelationshipId = 21, CaseId = 11, RelationshipType = "Operates", Description = "Sedan at multiple compromised pumps.", ConfidenceScore = 87.00m, DetectedOn = new DateTime(2025, 3, 9), SourcePersonId = 11, TargetVehicleId = 11 },
            new Relationship { RelationshipId = 22, CaseId = 11, RelationshipType = "Uses", Description = "Frequent SIM swaps from burner line.", ConfidenceScore = 92.25m, DetectedOn = new DateTime(2025, 3, 9), SourcePersonId = 11, TargetPhoneId = 11 },
            new Relationship { RelationshipId = 23, CaseId = 12, RelationshipType = "Operates", Description = "Identical van and route as other pharmacy burglaries.", ConfidenceScore = 95.10m, DetectedOn = new DateTime(2025, 3, 15), SourcePersonId = 12, TargetVehicleId = 12 },
            new Relationship { RelationshipId = 24, CaseId = 12, RelationshipType = "Uses", Description = "Common IMEI with prior burglary events.", ConfidenceScore = 96.00m, DetectedOn = new DateTime(2025, 3, 15), SourcePersonId = 12, TargetPhoneId = 12 },
            new Relationship { RelationshipId = 25, CaseId = 13, RelationshipType = "Operates", Description = "Sedan tails payroll transport routes.", ConfidenceScore = 85.60m, DetectedOn = new DateTime(2025, 3, 22), SourcePersonId = 13, TargetVehicleId = 13 },
            new Relationship { RelationshipId = 26, CaseId = 13, RelationshipType = "Uses", Description = "Phone used for look-out timing updates.", ConfidenceScore = 88.90m, DetectedOn = new DateTime(2025, 3, 22), SourcePersonId = 13, TargetPhoneId = 13 },
            new Relationship { RelationshipId = 27, CaseId = 14, RelationshipType = "Operates", Description = "Vehicle linked to SIM purchase locations.", ConfidenceScore = 81.10m, DetectedOn = new DateTime(2025, 3, 28), SourcePersonId = 14, TargetVehicleId = 14 },
            new Relationship { RelationshipId = 28, CaseId = 14, RelationshipType = "Uses", Description = "Phone number reused from two earlier cases.", ConfidenceScore = 94.40m, DetectedOn = new DateTime(2025, 3, 28), SourcePersonId = 14, TargetPhoneId = 14 },
            new Relationship { RelationshipId = 29, CaseId = 15, RelationshipType = "Operates", Description = "Truck enters restricted cargo lane before diversion.", ConfidenceScore = 89.35m, DetectedOn = new DateTime(2025, 4, 4), SourcePersonId = 15, TargetVehicleId = 15 },
            new Relationship { RelationshipId = 30, CaseId = 15, RelationshipType = "Uses", Description = "Device tracks shipment interception checkpoints.", ConfidenceScore = 86.75m, DetectedOn = new DateTime(2025, 4, 4), SourcePersonId = 15, TargetPhoneId = 15 });

    }
}
