using System;
using System.Linq;
using AutoServicePro.Core.Context;
using AutoServicePro.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.UI
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    try
                    {
                        context.Database.Migrate();

                        if (!context.Managers.Any())
                        {
                            EnsureDataExists(context);
                        }
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            context.Database.EnsureDeleted();
                            context.Database.Migrate();
                            EnsureDataExists(context);
                        }
                        catch (Exception fallbackEx)
                        {
                            System.Windows.Forms.MessageBox.Show(
                                $"Database initialization error:\n{fallbackEx.Message}",
                                "Critical Error",
                                System.Windows.Forms.MessageBoxButtons.OK,
                                System.Windows.Forms.MessageBoxIcon.Error);
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Failed to initialize database:\n{ex.Message}",
                    "Database Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private static void EnsureDataExists(AppDbContext context)
        {
            try
            {
                if (!context.Managers.Any())
                {
                    context.Managers.AddRange(
                        new Manager
                        {
                            FullName = "Petro Ivanovych Bakumenko",
                            Phone = "+380971234567",
                            Email = "petro.bakumenko@autoservice.ua",
                            PasswordHash = "hashed_password_admin_123",
                            Role = "Admin",
                            IsActive = true,
                            CreatedAt = new DateTime(2024, 1, 15, 9, 0, 0)
                        },
                        new Manager
                        {
                            FullName = "Maria Serhiivna Kovalenko",
                            Phone = "+380951234568",
                            Email = "maria.kovalenko@autoservice.ua",
                            PasswordHash = "hashed_password_manager_123",
                            Role = "Manager",
                            IsActive = true,
                            CreatedAt = new DateTime(2024, 2, 20, 10, 30, 0)
                        },
                        new Manager
                        {
                            FullName = "Ivan Mykolaiovych Hordienko",
                            Phone = "+380931234569",
                            Email = "ivan.hordienko@autoservice.ua",
                            PasswordHash = "hashed_password_accountant_123",
                            Role = "Accountant",
                            IsActive = true,
                            CreatedAt = new DateTime(2024, 3, 10, 8, 0, 0)
                        },
                        new Manager
                        {
                            FullName = "Olha Mykhailivna Shevchenko",
                            Phone = "+380671234570",
                            Email = "olha.shevchenko@autoservice.ua",
                            PasswordHash = "hashed_password_manager_124",
                            Role = "Manager",
                            IsActive = true,
                            CreatedAt = new DateTime(2024, 4, 5, 11, 15, 0)
                        },
                        new Manager
                        {
                            FullName = "Viktor Yuriiovych Levytsky",
                            Phone = "+380501234571",
                            Email = "viktor.levytsky@autoservice.ua",
                            PasswordHash = "hashed_password_manager_125",
                            Role = "Manager",
                            IsActive = true,
                            CreatedAt = new DateTime(2024, 5, 12, 7, 45, 0)
                        },
                        new Manager
                        {
                            FullName = "Irina Volodymyrivna Marchenko",
                            Phone = "+380631234572",
                            Email = "irina.marchenko@autoservice.ua",
                            PasswordHash = "hashed_password_accountant_124",
                            Role = "Accountant",
                            IsActive = true,
                            CreatedAt = new DateTime(2024, 6, 8, 13, 20, 0)
                        },
                        new Manager
                        {
                            FullName = "Dmytro Serhiyovych Karpenko",
                            Phone = "+380501234573",
                            Email = "dmytro.karpenko@autoservice.ua",
                            PasswordHash = "hashed_password_manager_126",
                            Role = "Manager",
                            IsActive = true,
                            CreatedAt = new DateTime(2024, 7, 1, 14, 30, 0)
                        }
                    );
                    context.SaveChanges();
                }

                if (!context.Mechanics.Any())
                {
                    context.Mechanics.AddRange(
                        new Mechanic
                        {
                            FullName = "Sergiy Hennadiiovych Shevchenko",
                            Phone = "+380671234501",
                            Email = "sergiy.shevchenko@autoservice.ua",
                            Specialization = "Engine and transmission",
                            Qualification = "5 grade",
                            HourlyRate = 250,
                            IsActive = true,
                            HireDate = new DateTime(2023, 6, 1),
                            Notes = "Experienced mechanic with 15 years of practice"
                        },
                        new Mechanic
                        {
                            FullName = "Oleksandr Viktorovych Morozov",
                            Phone = "+380671234502",
                            Email = "alex.morozov@autoservice.ua",
                            Specialization = "Electrical and diagnostics",
                            Qualification = "4 grade",
                            HourlyRate = 200,
                            IsActive = true,
                            HireDate = new DateTime(2023, 9, 15),
                            Notes = "Computer diagnostics specialist"
                        },
                        new Mechanic
                        {
                            FullName = "Kostiantyn Pavlovych Lytvynenko",
                            Phone = "+380671234503",
                            Email = "kostya.lytvynenko@autoservice.ua",
                            Specialization = "Body work and painting",
                            Qualification = "3 grade",
                            HourlyRate = 180,
                            IsActive = true,
                            HireDate = new DateTime(2024, 1, 10),
                            Notes = "New apprentice with development potential"
                        },
                        new Mechanic
                        {
                            FullName = "Andriy Ihorovych Bondarenko",
                            Phone = "+380671234504",
                            Email = "andriy.bondarenko@autoservice.ua",
                            Specialization = "Suspension and steering",
                            Qualification = "4 grade",
                            HourlyRate = 220,
                            IsActive = true,
                            HireDate = new DateTime(2023, 3, 20),
                            Notes = "Specialist in suspension repairs"
                        },
                        new Mechanic
                        {
                            FullName = "Mykhailo Oleksandrovych Pidvysotskyy",
                            Phone = "+380671234505",
                            Email = "mykhailo.pidvysotsky@autoservice.ua",
                            Specialization = "Cooling and heating systems",
                            Qualification = "4 grade",
                            HourlyRate = 210,
                            IsActive = true,
                            HireDate = new DateTime(2023, 11, 5),
                            Notes = "Expert in air conditioning systems"
                        }
                    );
                    context.SaveChanges();
                }

                if (!context.Clients.Any())
                {
                    context.Clients.AddRange(
                        new Client
                        {
                            FullName = "Anatoly Vyacheslavovych Korotkov",
                            Phone = "+380961234567",
                            Email = "anatoly.korotkov@gmail.com",
                            Address = "Kyiv, Khreshchatyk St., 25",
                            RegistrationDate = new DateTime(2023, 5, 12),
                            Notes = "Regular client, reliable payer",
                            DiscountPercent = 5
                        },
                        new Client
                        {
                            FullName = "Nataliia Olehivna Polishchuk",
                            Phone = "+380971234570",
                            Email = "natalia.polishchuk@gmail.com",
                            Address = "Kyiv, Lisova St., 45",
                            RegistrationDate = new DateTime(2023, 8, 25),
                            Notes = "Credit arrangement possible",
                            DiscountPercent = 0
                        },
                        new Client
                        {
                            FullName = "Volodymyr Yuriiovych Hladkyi",
                            Phone = "+380951234571",
                            Email = "volodya.gladkiy@gmail.com",
                            Address = "Kyiv, Batumi St., 12",
                            RegistrationDate = new DateTime(2024, 1, 30),
                            Notes = "VIP client, corporate service",
                            DiscountPercent = 10
                        },
                        new Client
                        {
                            FullName = "Tetiana Mykolaivna Sokolova",
                            Phone = "+380961234572",
                            Email = "tetiana.sokolova@gmail.com",
                            Address = "Kyiv, Pushkinska St., 78",
                            RegistrationDate = new DateTime(2023, 12, 10),
                            Notes = "Regular maintenance client",
                            DiscountPercent = 3
                        },
                        new Client
                        {
                            FullName = "Serhiy Olehovych Havrylenko",
                            Phone = "+380961234573",
                            Email = "serhiy.havrylenko@gmail.com",
                            Address = "Kyiv, Shevchenka Blvd., 55",
                            RegistrationDate = new DateTime(2024, 2, 14),
                            Notes = "New client, needs evaluation",
                            DiscountPercent = 0
                        },
                        new Client
                        {
                            FullName = "Yulia Ivanivna Marchenko",
                            Phone = "+380961234574",
                            Email = "yulia.marchenko@gmail.com",
                            Address = "Kyiv, Heroiv St., 33",
                            RegistrationDate = new DateTime(2023, 7, 22),
                            Notes = "Fleet owner, multiple cars",
                            DiscountPercent = 8
                        },
                        new Client
                        {
                            FullName = "Pavlo Stanyslavovych Kovalenko",
                            Phone = "+380961234575",
                            Email = "pavlo.kovalenko@gmail.com",
                            Address = "Kyiv, Akademika St., 91",
                            RegistrationDate = new DateTime(2024, 3, 5),
                            Notes = "Premium service client",
                            DiscountPercent = 7
                        }
                    );
                    context.SaveChanges();
                }

                if (!context.Suppliers.Any())
                {
                    context.Suppliers.AddRange(
                        new Supplier
                        {
                            Name = "DP Avtopalats",
                            ContactPerson = "Ivan Petrenko",
                            Phone = "+380441234567",
                            Email = "sales@avtopalats.ua",
                            Address = "Kyiv, Promyslova St., 100",
                            PaymentTerms = "Net 30"
                        },
                        new Supplier
                        {
                            Name = "OOO SoniXTrade",
                            ContactPerson = "Anna Morozova",
                            Phone = "+380503456789",
                            Email = "info@sonixtrade.ua",
                            Address = "Kharkiv, Heroiv Ave., 250",
                            PaymentTerms = "Net 45"
                        },
                        new Supplier
                        {
                            Name = "PP Autozapchastyny",
                            ContactPerson = "Pavlo Koval",
                            Phone = "+380675678901",
                            Email = "orders@autospare.ua",
                            Address = "Kyiv, Nauky St., 75",
                            PaymentTerms = "Prepayment"
                        },
                        new Supplier
                        {
                            Name = "TOV AutoSupply Plus",
                            ContactPerson = "Natalia Ivanova",
                            Phone = "+380443456789",
                            Email = "supply@autopluss.ua",
                            Address = "Kyiv, Industrialna St., 200",
                            PaymentTerms = "Net 60"
                        },
                        new Supplier
                        {
                            Name = "ZP Avtodetali",
                            ContactPerson = "Vasyl Sydorenko",
                            Phone = "+380675567890",
                            Email = "info@avtodetali.ua",
                            Address = "Dnipro, Lenjina Ave., 150",
                            PaymentTerms = "Net 30"
                        },
                        new Supplier
                        {
                            Name = "DP Automall",
                            ContactPerson = "Oksana Yermolenko",
                            Phone = "+380661234567",
                            Email = "sales@automall.ua",
                            Address = "Lviv, Svobody Ave., 45",
                            PaymentTerms = "Prepayment"
                        },
                        new Supplier
                        {
                            Name = "LLC CarParts Import",
                            ContactPerson = "Bohdan Marchuk",
                            Phone = "+380505678901",
                            Email = "import@carparts.ua",
                            Address = "Odesa, Shampansky Per., 88",
                            PaymentTerms = "Net 45"
                        }
                    );
                    context.SaveChanges();
                }

                if (!context.Garages.Any())
                {
                    context.Garages.AddRange(
                        new Garage
                        {
                            Name = "Post 1",
                            Description = "Main repair section",
                            Equipment = "3-ton lift, compressor, welding, diagnostic complex",
                            IsAvailable = true,
                            MaxCarsPerDay = 4
                        },
                        new Garage
                        {
                            Name = "Post 2",
                            Description = "Specialized body work section",
                            Equipment = "Paint chamber, body PRESS, frame straightener, pneumatic tools",
                            IsAvailable = true,
                            MaxCarsPerDay = 2
                        },
                        new Garage
                        {
                            Name = "Post 3",
                            Description = "Electrical and diagnostics work",
                            Equipment = "Computer diagnostics, scanner, battery tester, oscillograph",
                            IsAvailable = true,
                            MaxCarsPerDay = 3
                        },
                        new Garage
                        {
                            Name = "Post 4",
                            Description = "Suspension and steering repairs",
                            Equipment = "Alignment machine, suspension lift, torque tools",
                            IsAvailable = true,
                            MaxCarsPerDay = 3
                        },
                        new Garage
                        {
                            Name = "Post 5",
                            Description = "Cooling and heating systems",
                            Equipment = "AC machine, coolant flusher, thermal imaging",
                            IsAvailable = true,
                            MaxCarsPerDay = 2
                        }
                    );
                    context.SaveChanges();
                }

                if (!context.ServiceCatalogs.Any())
                {
                    context.ServiceCatalogs.AddRange(
                        new ServiceCatalog
                        {
                            ServiceCode = "SRV001",
                            Name = "TO-1 (oil and filter change)",
                            Category = "Maintenance",
                            Description = "Engine oil change, oil filter, air filter, cabin filter",
                            StandardDurationMinutes = 60,
                            BasePrice = 2500,
                            IsActive = true
                        },
                        new ServiceCatalog
                        {
                            ServiceCode = "SRV002",
                            Name = "Brake pad replacement",
                            Category = "Brakes",
                            Description = "Front and rear brake pad replacement, disc inspection",
                            StandardDurationMinutes = 120,
                            BasePrice = 1800,
                            IsActive = true
                        },
                        new ServiceCatalog
                        {
                            ServiceCode = "SRV003",
                            Name = "Tire replacement",
                            Category = "Tires and wheels",
                            Description = "Old tire removal, new tire installation, wheel balancing",
                            StandardDurationMinutes = 90,
                            BasePrice = 3200,
                            IsActive = true
                        },
                        new ServiceCatalog
                        {
                            ServiceCode = "SRV004",
                            Name = "Wheel alignment",
                            Category = "Suspension",
                            Description = "Full wheel alignment and suspension check",
                            StandardDurationMinutes = 75,
                            BasePrice = 2200,
                            IsActive = true
                        },
                        new ServiceCatalog
                        {
                            ServiceCode = "SRV005",
                            Name = "Air conditioning service",
                            Category = "Climate control",
                            Description = "AC gas refill, filter replacement, system cleaning",
                            StandardDurationMinutes = 90,
                            BasePrice = 1600,
                            IsActive = true
                        },
                        new ServiceCatalog
                        {
                            ServiceCode = "SRV006",
                            Name = "Battery replacement",
                            Category = "Electrical",
                            Description = "Old battery removal, new battery installation and testing",
                            StandardDurationMinutes = 45,
                            BasePrice = 1200,
                            IsActive = true
                        },
                        new ServiceCatalog
                        {
                            ServiceCode = "SRV007",
                            Name = "Computer diagnostics",
                            Category = "Diagnostics",
                            Description = "Full computer diagnostics and error code analysis",
                            StandardDurationMinutes = 60,
                            BasePrice = 800,
                            IsActive = true
                        }
                    );
                    context.SaveChanges();
                }

                if (!context.Parts.Any())
                {
                    context.Parts.AddRange(
                        new Part
                        {
                            PartCode = "OIL001",
                            Name = "Motor oil Shell Helix Ultra 5W-30",
                            Category = "Oils and liquids",
                            Unit = "l",
                            QuantityInStock = 45,
                            MinQuantity = 10,
                            PurchasePrice = 250,
                            RetailPrice = 350,
                            SupplierId = 1,
                            Location = "Shelf A-5"
                        },
                        new Part
                        {
                            PartCode = "FLT002",
                            Name = "Oil filter Bosch 0 451 103 264",
                            Category = "Filters",
                            Unit = "pcs",
                            QuantityInStock = 30,
                            MinQuantity = 5,
                            PurchasePrice = 180,
                            RetailPrice = 280,
                            SupplierId = 2,
                            Location = "Shelf B-2"
                        },
                        new Part
                        {
                            PartCode = "PAD003",
                            Name = "Front brake pads Ferodo DS2500",
                            Category = "Brakes",
                            Unit = "set",
                            QuantityInStock = 12,
                            MinQuantity = 3,
                            PurchasePrice = 1200,
                            RetailPrice = 1800,
                            SupplierId = 3,
                            Location = "Shelf C-8"
                        },
                        new Part
                        {
                            PartCode = "BAT004",
                            Name = "Car battery 12V 55Ah Optima",
                            Category = "Electrical",
                            Unit = "pcs",
                            QuantityInStock = 8,
                            MinQuantity = 2,
                            PurchasePrice = 2500,
                            RetailPrice = 3500,
                            SupplierId = 4,
                            Location = "Shelf D-1"
                        },
                        new Part
                        {
                            PartCode = "FLT005",
                            Name = "Air filter replacement set",
                            Category = "Filters",
                            Unit = "set",
                            QuantityInStock = 25,
                            MinQuantity = 5,
                            PurchasePrice = 150,
                            RetailPrice = 250,
                            SupplierId = 2,
                            Location = "Shelf B-4"
                        },
                        new Part
                        {
                            PartCode = "COOL006",
                            Name = "Coolant concentrate G12+ (1L)",
                            Category = "Oils and liquids",
                            Unit = "l",
                            QuantityInStock = 50,
                            MinQuantity = 10,
                            PurchasePrice = 120,
                            RetailPrice = 200,
                            SupplierId = 5,
                            Location = "Shelf A-2"
                        },
                        new Part
                        {
                            PartCode = "WIPER007",
                            Name = "Windshield wiper blades set",
                            Category = "Body parts",
                            Unit = "set",
                            QuantityInStock = 20,
                            MinQuantity = 5,
                            PurchasePrice = 200,
                            RetailPrice = 350,
                            SupplierId = 6,
                            Location = "Shelf E-3"
                        }
                    );
                    context.SaveChanges();
                }

                if (!context.ClientCars.Any())
                {
                    context.ClientCars.AddRange(
                        new ClientCar
                        {
                            ClientId = 1,
                            Brand = "Toyota",
                            Model = "Camry",
                            Year = 2020,
                            LicensePlate = "AA1234AA",
                            VIN = "4T1BF1AK5CU123456",
                            Color = "Grey",
                            Mileage = 85500,
                            NextMaintenanceDate = new DateTime(2025, 3, 15),
                            Notes = "Regular maintenance, no problems"
                        },
                        new ClientCar
                        {
                            ClientId = 1,
                            Brand = "Honda",
                            Model = "Civic",
                            Year = 2019,
                            LicensePlate = "AA1235AA",
                            VIN = "2HGFC1F50KH123456",
                            Color = "Blue",
                            Mileage = 102300,
                            NextMaintenanceDate = new DateTime(2025, 2, 20),
                            Notes = "Regular client second car"
                        },
                        new ClientCar
                        {
                            ClientId = 2,
                            Brand = "BMW",
                            Model = "X5",
                            Year = 2019,
                            LicensePlate = "BM5678BB",
                            VIN = "WBADH5454KG987654",
                            Color = "Black",
                            Mileage = 125600,
                            NextMaintenanceDate = new DateTime(2025, 2, 28),
                            Notes = "Suspected driveshaft problem"
                        },
                        new ClientCar
                        {
                            ClientId = 2,
                            Brand = "Audi",
                            Model = "A4",
                            Year = 2021,
                            LicensePlate = "BM5679BB",
                            VIN = "WAUBH9EL5MN123456",
                            Color = "White",
                            Mileage = 45200,
                            NextMaintenanceDate = new DateTime(2025, 5, 10),
                            Notes = "Low mileage, excellent condition"
                        },
                        new ClientCar
                        {
                            ClientId = 3,
                            Brand = "Mercedes-Benz",
                            Model = "E-Class",
                            Year = 2021,
                            LicensePlate = "MB9012CC",
                            VIN = "WBADT43482G123456",
                            Color = "Silver",
                            Mileage = 62300,
                            NextMaintenanceDate = new DateTime(2025, 4, 10),
                            Notes = "Service only with original parts"
                        },
                        new ClientCar
                        {
                            ClientId = 3,
                            Brand = "Porsche",
                            Model = "911",
                            Year = 2020,
                            LicensePlate = "MB9013CC",
                            VIN = "WP0ZZZ91ZLS123456",
                            Color = "Red",
                            Mileage = 38500,
                            NextMaintenanceDate = new DateTime(2025, 6, 15),
                            Notes = "Premium sports car"
                        },
                        new ClientCar
                        {
                            ClientId = 4,
                            Brand = "Volkswagen",
                            Model = "Passat",
                            Year = 2018,
                            LicensePlate = "AA2000AA",
                            VIN = "3G1BF5SH4ES123456",
                            Color = "Black",
                            Mileage = 145800,
                            NextMaintenanceDate = new DateTime(2025, 1, 25),
                            Notes = "High mileage, regular maintenance"
                        },
                        new ClientCar
                        {
                            ClientId = 4,
                            Brand = "Skoda",
                            Model = "Octavia",
                            Year = 2020,
                            LicensePlate = "AA2001AA",
                            VIN = "TMBJD7PA8L1123456",
                            Color = "Grey",
                            Mileage = 78900,
                            NextMaintenanceDate = new DateTime(2025, 3, 30),
                            Notes = "Family car, well maintained"
                        },
                        new ClientCar
                        {
                            ClientId = 5,
                            Brand = "Hyundai",
                            Model = "Sonata",
                            Year = 2019,
                            LicensePlate = "AA3000AA",
                            VIN = "5NPEB4AC0KH123456",
                            Color = "White",
                            Mileage = 98500,
                            NextMaintenanceDate = new DateTime(2025, 2, 10),
                            Notes = "Good condition, first owner"
                        },
                        new ClientCar
                        {
                            ClientId = 5,
                            Brand = "Kia",
                            Model = "Cerato",
                            Year = 2021,
                            LicensePlate = "AA3001AA",
                            VIN = "KNMAT4A9XM1123456",
                            Color = "Blue",
                            Mileage = 52300,
                            NextMaintenanceDate = new DateTime(2025, 4, 20),
                            Notes = "New car, warranty coverage"
                        },
                        new ClientCar
                        {
                            ClientId = 6,
                            Brand = "Mazda",
                            Model = "CX-5",
                            Year = 2020,
                            LicensePlate = "AA4000AA",
                            VIN = "JM2DJ15K8K1123456",
                            Color = "Silver",
                            Mileage = 73400,
                            NextMaintenanceDate = new DateTime(2025, 3, 25),
                            Notes = "SUV, family use"
                        },
                        new ClientCar
                        {
                            ClientId = 6,
                            Brand = "Subaru",
                            Model = "Outback",
                            Year = 2019,
                            LicensePlate = "AA4001AA",
                            VIN = "4S3BS096K91123456",
                            Color = "Green",
                            Mileage = 96200,
                            NextMaintenanceDate = new DateTime(2025, 2, 14),
                            Notes = "All-wheel drive, off-road capable"
                        },
                        new ClientCar
                        {
                            ClientId = 7,
                            Brand = "Ford",
                            Model = "Focus",
                            Year = 2021,
                            LicensePlate = "AA5000AA",
                            VIN = "3FODE6F3XMS123456",
                            Color = "Black",
                            Mileage = 48900,
                            NextMaintenanceDate = new DateTime(2025, 5, 5),
                            Notes = "Compact car, daily use"
                        },
                        new ClientCar
                        {
                            ClientId = 7,
                            Brand = "Chevrolet",
                            Model = "Cruze",
                            Year = 2020,
                            LicensePlate = "AA5001AA",
                            VIN = "3G1RF1E34KS123456",
                            Color = "White",
                            Mileage = 71500,
                            NextMaintenanceDate = new DateTime(2025, 4, 8),
                            Notes = "Reliable sedan"
                        }
                    );
                    context.SaveChanges();
                }

                if (!context.Orders.Any())
                {
                    context.Orders.AddRange(
                        new Order
                        {
                            OrderNumber = "ORD001",
                            ClientId = 1,
                            ClientCarId = 1,
                            ManagerId = 1,
                            GarageId = 1,
                            MechanicId = 1,
                            Status = "Completed",
                            CreatedAt = new DateTime(2025, 1, 5, 9, 30, 0),
                            PlannedStart = new DateTime(2025, 1, 5, 10, 0, 0),
                            ActualStart = new DateTime(2025, 1, 5, 10, 15, 0),
                            ActualEnd = new DateTime(2025, 1, 5, 11, 45, 0),
                            TotalAmount = 4500,
                            PaidAmount = 4500,
                            DiscountAmount = 225,
                            Notes = "TO-1 completed well, client satisfied"
                        },
                        new Order
                        {
                            OrderNumber = "ORD002",
                            ClientId = 2,
                            ClientCarId = 3,
                            ManagerId = 2,
                            GarageId = 2,
                            MechanicId = 2,
                            Status = "In Progress",
                            CreatedAt = new DateTime(2025, 1, 10, 14, 0, 0),
                            PlannedStart = new DateTime(2025, 1, 11, 8, 0, 0),
                            ActualStart = new DateTime(2025, 1, 11, 8, 30, 0),
                            ActualEnd = null,
                            TotalAmount = 2800,
                            PaidAmount = 1400,
                            DiscountAmount = 0,
                            Notes = "Awaiting driveshaft diagnostics"
                        },
                        new Order
                        {
                            OrderNumber = "ORD003",
                            ClientId = 3,
                            ClientCarId = 5,
                            ManagerId = 1,
                            GarageId = 1,
                            MechanicId = 3,
                            Status = "Accepted",
                            CreatedAt = new DateTime(2025, 1, 15, 11, 0, 0),
                            PlannedStart = new DateTime(2025, 1, 20, 9, 0, 0),
                            ActualStart = null,
                            ActualEnd = null,
                            TotalAmount = 3500,
                            PaidAmount = 0,
                            DiscountAmount = 350,
                            Notes = "Waiting for available post"
                        },
                        new Order
                        {
                            OrderNumber = "ORD004",
                            ClientId = 4,
                            ClientCarId = 7,
                            ManagerId = 3,
                            GarageId = 3,
                            MechanicId = 4,
                            Status = "Completed",
                            CreatedAt = new DateTime(2025, 1, 8, 10, 15, 0),
                            PlannedStart = new DateTime(2025, 1, 8, 11, 0, 0),
                            ActualStart = new DateTime(2025, 1, 8, 11, 30, 0),
                            ActualEnd = new DateTime(2025, 1, 8, 13, 00, 0),
                            TotalAmount = 2200,
                            PaidAmount = 2200,
                            DiscountAmount = 0,
                            Notes = "Wheel alignment completed"
                        },
                        new Order
                        {
                            OrderNumber = "ORD005",
                            ClientId = 5,
                            ClientCarId = 9,
                            ManagerId = 4,
                            GarageId = 5,
                            MechanicId = 5,
                            Status = "Completed",
                            CreatedAt = new DateTime(2025, 1, 12, 13, 45, 0),
                            PlannedStart = new DateTime(2025, 1, 12, 14, 30, 0),
                            ActualStart = new DateTime(2025, 1, 12, 14, 45, 0),
                            ActualEnd = new DateTime(2025, 1, 12, 16, 15, 0),
                            TotalAmount = 1600,
                            PaidAmount = 1600,
                            DiscountAmount = 0,
                            Notes = "AC service completed, system working well"
                        },
                        new Order
                        {
                            OrderNumber = "ORD006",
                            ClientId = 6,
                            ClientCarId = 11,
                            ManagerId = 5,
                            GarageId = 1,
                            MechanicId = 1,
                            Status = "In Progress",
                            CreatedAt = new DateTime(2025, 1, 14, 9, 0, 0),
                            PlannedStart = new DateTime(2025, 1, 14, 10, 0, 0),
                            ActualStart = new DateTime(2025, 1, 14, 10, 30, 0),
                            ActualEnd = null,
                            TotalAmount = 3200,
                            PaidAmount = 1600,
                            DiscountAmount = 320,
                            Notes = "Tire replacement in progress"
                        },
                        new Order
                        {
                            OrderNumber = "ORD007",
                            ClientId = 7,
                            ClientCarId = 13,
                            ManagerId = 6,
                            GarageId = 3,
                            MechanicId = 2,
                            Status = "Accepted",
                            CreatedAt = new DateTime(2025, 1, 16, 15, 30, 0),
                            PlannedStart = new DateTime(2025, 1, 18, 8, 0, 0),
                            ActualStart = null,
                            ActualEnd = null,
                            TotalAmount = 800,
                            PaidAmount = 0,
                            DiscountAmount = 0,
                            Notes = "Computer diagnostics scheduled"
                        }
                    );
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error adding data: {ex.Message}",
                    "Data Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                throw;
            }
        }
    }
}
