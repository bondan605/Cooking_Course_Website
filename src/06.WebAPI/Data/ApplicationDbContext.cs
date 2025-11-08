using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<CourseSchedule> CourseSchedules { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<MyClass> MyClasses { get; set; }
        public DbSet<PaymentMethod> PaymentMethod { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public DbSet<EmailVerification> EmailVerifications { get; set; }



        /// <summary>
        /// OnModelCreating - Method untuk configure entity models menggunakan Fluent API
        /// Dipanggil sekali saat DbContext pertama kali di-initialize
        /// Lebih powerful daripada Data Annotations untuk complex configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Call base implementation untuk ensure proper inheritance behavior
            base.OnModelCreating(modelBuilder);

            // ========== ENTITY CONFIGURATIONS ==========
            // Menggunakan separate methods untuk better organization dan readability
            ConfigureCourse(modelBuilder);
            ConfigureCategory(modelBuilder);
            ConfigureCourseSchedule(modelBuilder);
            ConfigureCart(modelBuilder);
            ConfigureInvoice(modelBuilder);
            ConfigureMyClass(modelBuilder);
            ConfigurePaymentMethod(modelBuilder);
            ConfigureUser(modelBuilder);
            ConfigureUserRole(modelBuilder);

            // ========== GLOBAL CONFIGURATIONS ==========
            ApplyGlobalConfigurations(modelBuilder);

            // ========== DATA SEEDING ==========
            // Seed initial data untuk development dan testing
            SeedData(modelBuilder);
        }

        private void ConfigureCategory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");

                entity.HasKey(e => e.CategoryId);

                // COLUMN CONFIGURATIONS
                entity.Property(e => e.CategoryName)
                      .IsRequired()
                      .HasMaxLength(100)
                      .HasComment("Category Name - Must be unique");

                entity.Property(e => e.Description)
                      .HasColumnType("nvarchar(max)")
                      .HasComment("Detailed Category Description");

                // IsActivated Column
                entity.Property(e => e.IsActivated)
                      .IsRequired()
                      //   .HasDefaultValue(true)
                      .HasComment("Indicates whether the payment method is active");

                entity.Property(e => e.ImageUrl)
                      .HasMaxLength(500)
                      .HasComment("URL path to Categories Image");

                // CreatedAt dengan default SQL function
                entity.Property(e => e.CreatedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETUTCDATE()")     // SQL Server function untuk current UTC time
                      .HasComment("Timestamp when category was created");

                // UpdatedAt akan di-handle di SaveChangesAsync override
                entity.Property(e => e.UpdatedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETUTCDATE()")
                      .HasComment("Timestamp when category was last updated");


                // ========== INDEXES ==========

                // Unique index pada Name column untuk prevent duplicates
                entity.HasIndex(e => e.CategoryName)
                      .IsUnique()                             // UNIQUE constraint
                      .HasDatabaseName("IX_Categories_Name"); // Custom index name


                // ========== RELATIONSHIPS ==========
                // One-to-Many relationship dengan Courses akan dikonfigurasi di ConfigureCourse

            });
        }

        private void ConfigureCourse(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(entity =>
            {
                entity.ToTable("Courses");
                entity.HasKey(e => e.Id);


                // COLUMN CONFIGURATIONS
                entity.Property(e => e.CourseName)
                      .IsRequired()
                      .HasMaxLength(200)
                      .HasComment("Course Name");

                // Description Column
                entity.Property(e => e.Description)
                      .IsRequired()
                      .HasColumnType("nvarchar(max)")
                      .HasComment("Detailed Course Description");

                // IsActivated Column
                entity.Property(e => e.IsActivated)
                      .IsRequired()
                      //   .HasDefaultValue(true)
                      .HasComment("Indicates whether the payment method is active");

                // Description Column
                entity.Property(e => e.ImageUrl)
                      .HasMaxLength(500)
                      .HasComment("URL path to Course Image");

                // Price Column
                entity.Property(e => e.CoursePrice)
                      .IsRequired()
                      .HasColumnType("decimal(18,2)")// 18 total digits, 2 decimal places
                      .HasComment("Course Price in Decimal format");

                // Timestamp columns
                entity.Property(e => e.CreatedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETUTCDATE()")
                      .HasComment("Timestamp when product was created");

                entity.Property(e => e.UpdatedAt)
                      .IsRequired()
                      .HasDefaultValueSql("GETUTCDATE()")
                      .HasComment("Timestamp when product was last updated");


                // Foreign Key

                // CategoryId foreign key
                entity.Property(e => e.CategoryId)
                      .IsRequired()
                      .HasComment("Foreign key reference to Category");


                // Index pada Name untuk search functionality
                entity.HasIndex(e => e.CourseName)
                      .HasDatabaseName("IX_Courses_Name");

                // Index pada CategoryId untuk join performance
                entity.HasIndex(e => e.CategoryId)
                      .HasDatabaseName("IX_Courses_CategoryId");

                // Index pada Price untuk range queries dan sorting
                entity.HasIndex(e => e.CoursePrice)
                      .HasDatabaseName("IX_Courses_Price");


                // ========== RELATIONSHIP CONFIGURATION ==========

                // Many-to-One relationship dengan Category
                entity.HasOne(e => e.Category)
                      .WithMany(e => e.Courses)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Cascade) // Cascade delete
                      .HasConstraintName("FK_Courses_Categories");

            });
        }

        private void ConfigureCourseSchedule(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CourseSchedule>(entity =>
            {
                entity.ToTable("CourseSchedules");
                entity.HasKey(e => e.ScheduleId);

                entity.Property(e => e.ScheduleDate)
                      .HasColumnType("datetime")
                      .HasComment("Course schedule date");


                entity.HasOne(e => e.Course)
                      .WithMany(c => c.CourseSchedule)
                      .HasForeignKey(e => e.CourseId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_CourseSchedules_Courses");

                entity.HasIndex(e => e.CourseId)
                      .HasDatabaseName("IX_CourseSchedules_CourseId");
            });
        }

        private void ConfigureCart(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.ToTable("Carts");
                entity.HasKey(e => e.CartId);

                entity.Property(e => e.IsSelected)
                      .HasDefaultValue(false)
                      .HasComment("Indicates whether course is selected in cart");

                entity.HasOne(e => e.Course)
                      .WithMany(c => c.Carts)
                      .HasForeignKey(e => e.CourseId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Category)
                      .WithMany()
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Carts)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.CourseSchedule)
                      .WithMany()
                      .HasForeignKey(e => e.ScheduleId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Invoice)
                      .WithMany()
                      .HasForeignKey(e => e.InvoiceId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CourseId);
            });
        }

        private void ConfigureInvoice(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(e => e.InvoiceId);

                entity.Property(e => e.TotalPaid)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired()
                      .HasComment("Total amount paid by user");

                entity.Property(e => e.ItemCount)
                      .IsRequired();

                entity.Property(e => e.InvoiceDate)
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(e => e.PaymentMethod)
                      .WithMany(p => p.Invoices)
                      .HasForeignKey(e => e.PaymentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Invoices)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.PaymentId);
            });
        }

        private void ConfigureMyClass(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MyClass>(entity =>
            {
                entity.ToTable("MyClasses");
                entity.HasKey(e => e.MyClassId);

                entity.Property(e => e.EnrolledAt)
                      .HasColumnType("datetime")
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(e => e.User)
                      .WithMany(u => u.MyClasses)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                      .WithMany(c => c.MyClasses)
                      .HasForeignKey(e => e.CourseId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.CourseSchedule)
                        .WithMany() // MyClass tidak perlu daftar balik ke CourseSchedule
                        .HasForeignKey(e => e.CourseScheduleId)
                        .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CourseId);
                entity.HasIndex(e => e.CourseScheduleId);
            });
        }

        private void ConfigurePaymentMethod(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PaymentMethod>(entity =>
            {
                entity.ToTable("PaymentMethods");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.PaymentName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.ImageUrl)
                      .HasMaxLength(255);

                entity.Property(e => e.IsActivated)
                      .IsRequired()
                      //   .HasDefaultValue(true)
                      .HasComment("Indicates whether the payment method is active");

                entity.HasIndex(e => e.PaymentName).IsUnique();
            });
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Username)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.Password)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(e => e.Email)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(e => e.IsActivated);
                //   .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt).IsRequired()
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.UpdatedAt).IsRequired()
                      .HasDefaultValueSql("GETUTCDATE()");

                // Menetapkan foreign key 'UserRoleId' (Many-to-One relationship)
                entity.Property(e => e.UserRoleId)
                      .IsRequired()
                      .HasComment("Foreign key reference to UserRole table");

                // User memiliki satu UserRole (e.UserRole), dan UserRole memiliki banyak User (WithMany)
                entity.HasOne(e => e.UserRole)
                      .WithMany()
                      .HasForeignKey(e => e.UserRoleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();
            });
        }

        private void ConfigureUserRole(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("UserRoles");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Role)
                      .IsRequired()
                      .HasMaxLength(50);

            });
        }


        /// <summary>
        /// Apply global configurations yang berlaku untuk semua entities
        /// Menggunakan conventions untuk consistency across database
        /// </summary>
        /// <param name="modelBuilder">ModelBuilder instance</param>

        private void ApplyGlobalConfigurations(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    // Set default max length untuk string properties yang belum dikonfigurasi
                    if (property.ClrType == typeof(string) && property.GetMaxLength() == null)
                    {
                        property.SetMaxLength(255); // Default max length
                    }

                    // Configure decimal properties untuk consistent precision
                    if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
                    {
                        if (property.GetColumnType() == null)
                        {
                            property.SetColumnType("decimal(18,2)"); // Default decimal precision

                        }
                    }
                }
            }

        }

        /// <summary>
        /// Seed initial data untuk development dan testing
        /// Data ini akan di-insert saat migration pertama kali dijalankan
        /// 
        /// Data Seeding Best Practices:
        /// - Use stable IDs untuk avoid conflicts
        /// - Provide realistic test data  
        /// - Keep seed data minimal tapi representative
        /// - Use meaningful data untuk development dan demo
        /// </summary>
        /// 

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Asian",
                    Description = "Asian merupakan kategori makanan yang mencakup cita rasa dari berbagai negara di Asia seperti Indonesia, Jepang, Korea, Thailand, dan China. Setiap hidangan memiliki karakteristik unik yang sering kali memadukan rasa manis, asin, pedas, dan gurih. Makanan Asia juga dikenal karena penggunaan rempah-rempah alami, saus fermentasi, serta bahan segar seperti sayuran, daging, dan seafood. Beberapa contoh populer meliputi sushi, ramen, rendang, pad thai, dan dim sum. Sajian ini sering diolah dengan teknik khas seperti menggoreng cepat, mengukus, atau memanggang di atas bara api untuk menjaga aroma dan rasa autentik.",
                    IsActivated = true,
                    ImageUrl = "images/category/rendangsapi.svg",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Cold Drink",
                    Description = "Cold Drink merupakan kategori kursus yang berfokus pada minuman dingin menyegarkan seperti jus, smoothies, milkshake, mocktail, dan minuman berbasis kopi atau teh es. Peserta akan mempelajari teknik pencampuran, penggunaan bahan alami, serta cara penyajian yang menarik untuk meningkatkan daya tarik visual dan rasa. Kelas ini juga mengajarkan dasar-dasar pembuatan sirup homemade, infused water, dan tips menjaga rasa minuman tetap stabil dalam penyimpanan. Cocok bagi pemula atau pelaku bisnis minuman yang ingin mengembangkan resep inovatif dengan bahan lokal maupun internasional.",
                    IsActivated = true,
                    ImageUrl = "images/category/colddrink.svg",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    CategoryId = 3,
                    CategoryName = "Cookies",
                    Description = "Cookies merupakan kategori kursus yang berfokus pada teknik pembuatan kue kering modern dan tradisional. Peserta akan belajar memahami jenis tepung, mentega, serta cara menciptakan tekstur yang renyah di luar namun lembut di dalam. Dalam kursus ini, Anda juga akan diajarkan cara menggunakan bahan tambahan seperti cokelat, kacang, buah kering, dan rempah untuk memperkaya rasa. Setiap sesi dirancang agar mudah diikuti, baik untuk kebutuhan rumahan maupun produksi skala kecil. Kursus ini membantu Anda menguasai resep cookies yang menarik dan layak jual.",
                    IsActivated = true,
                    ImageUrl = "images/category/cookies.svg",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    CategoryId = 4,
                    CategoryName = "Dessert",
                    Description = "Dessert merupakan kategori yang menghadirkan berbagai resep penutup manis dari seluruh dunia. Peserta akan belajar membuat puding, mousse, tart, dan berbagai kreasi plating modern yang menggugah selera. Kursus ini menekankan keseimbangan rasa dan estetika penyajian. Anda akan memahami teknik pembuatan dasar seperti custard, karamel, hingga penggunaan bahan premium seperti cokelat couverture dan vanilla bean. Kelas ini cocok untuk siapa saja yang ingin mengembangkan kreativitas di bidang pastry atau menambah menu andalan di bisnis kuliner modern.",
                    IsActivated = true,
                    ImageUrl = "images/category/desert.svg",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    CategoryId = 5,
                    CategoryName = "Eastern",
                    Description = "Eastern merupakan kategori kursus yang memperkenalkan cita rasa khas dari kawasan Timur Tengah dan sekitarnya. Peserta akan mempelajari resep seperti kebab, hummus, shawarma, dan roti pita dengan pendekatan autentik. Setiap sesi membahas pemilihan bahan, penggunaan rempah seperti jintan, kapulaga, dan kayu manis, serta teknik memanggang yang khas. Kursus ini juga menjelaskan filosofi di balik makanan Timur yang kaya rasa namun tetap seimbang. Cocok bagi Anda yang ingin mengeksplorasi keunikan kuliner oriental dan memperkaya keterampilan memasak lintas budaya.",
                     IsActivated = true,
                    ImageUrl = "images/category/eastern.svg",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    CategoryId = 6,
                    CategoryName = "Hot Drinks",
                    Description = "Hot Drinks merupakan kategori kursus yang berfokus pada minuman panas seperti kopi, teh, cokelat hangat, dan minuman herbal. Peserta akan belajar teknik penyeduhan, proporsi bahan, serta cara menciptakan aroma dan rasa yang konsisten. Kursus ini juga membahas dasar latte art, pembuatan sirup alami, dan kombinasi rempah yang cocok untuk minuman hangat. Sangat cocok bagi pecinta kopi, barista pemula, atau pengusaha kedai minuman. Anda akan memahami bagaimana suhu, waktu seduh, dan bahan memengaruhi cita rasa setiap racikan minuman.",
                    IsActivated = true,
                    ImageUrl = "images/category/hotdrink.svg",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    CategoryId = 7,
                    CategoryName = "Junkfood",
                    Description = "Junkfood merupakan kategori yang menghadirkan kursus memasak berbagai makanan cepat saji seperti burger, pizza, hotdog, dan kentang goreng. Peserta akan diajarkan cara membuat versi homemade yang lebih sehat tanpa kehilangan cita rasa khasnya. Kelas ini membahas pembuatan roti burger, saus spesial, hingga pengolahan daging dan sayuran dengan teknik praktis. Kursus ini juga cocok untuk pelaku bisnis kuliner cepat saji yang ingin meningkatkan kualitas dan tampilan produk. Setiap resep dirancang agar mudah diterapkan di dapur rumah maupun usaha kecil.",
 
                    IsActivated = true,
                    ImageUrl = "images/category/junkfood.svg",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    CategoryId = 8,
                    CategoryName = "Western",
                    Description = "Western merupakan kategori makanan yang berasal dari budaya kuliner Eropa dan Amerika. Hidangannya banyak menggunakan bahan utama seperti daging sapi, ayam, kentang, roti, serta keju. Cita rasanya cenderung kaya dan gurih dengan teknik memasak seperti panggang, rebus, dan bakar. Contoh makanan Western antara lain steak, pasta, burger, pizza, dan salad. Makanan ini sering disajikan dengan saus khas seperti BBQ, mushroom sauce, atau creamy sauce. Western food juga identik dengan porsi besar dan tampilan modern yang menggugah selera, cocok untuk santapan keluarga maupun acara formal.",
                    IsActivated = true,
                    ImageUrl = "images/category/western.svg",
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Seed Course
            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    CourseName = "Sushi Salmon with Mentai",
                    Description = "Sushi Salmon with Mentai menghadirkan kombinasi sempurna antara kesegaran salmon dan kelembutan nasi sushi khas Jepang. Potongan salmon dibakar perlahan di atas nasi yang telah dibumbui cuka beras, lalu dilapisi dengan saus mentai creamy berbasis mayones dan telur ikan. Aroma panggangan yang lembut berpadu dengan rasa gurih, pedas, dan manis menciptakan harmoni rasa yang memanjakan lidah. Hidangan ini cocok untuk siapa pun yang ingin menikmati cita rasa Jepang modern dengan sentuhan fusion. Dalam kelas ini, peserta akan belajar cara memilih salmon berkualitas, menyiapkan saus mentai yang seimbang, serta memanggang hingga menghasilkan tekstur sempurna di setiap gigitannya.",
                    IsActivated = true,
                    ImageUrl = "images/course/sushi-salmon.svg",
                    CoursePrice = 200000m,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 2,
                    CourseName = "Ichiraku Ramen",
                    Description = "Terinspirasi dari ramen legendaris asal Jepang, Ichiraku Ramen menawarkan pengalaman menyantap semangkuk ramen otentik dengan kuah kaldu yang dimasak selama berjam-jam. Kuah gurihnya berasal dari rebusan tulang dan rempah alami yang menghasilkan rasa umami mendalam, berpadu dengan mie kenyal dan topping seperti chashu, telur lembut, serta nori. Kelas ini mengajarkan rahasia pembuatan kuah ramen yang kaya rasa dan teknik pengolahan mie agar tetap kenyal. Nikmati pengalaman memasak dan menciptakan ramen yang tidak hanya lezat tetapi juga menghangatkan hati, seolah sedang bersantap di kedai Ichiraku asli Jepang.",
                    IsActivated = true,
                    ImageUrl = "images/course/ramen.svg",
                    CoursePrice = 300000m,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 3,
                    CourseName = "Rendang Sapi",
                    Description = "Rendang Sapi merupakan ikon kuliner Minangkabau yang terkenal hingga mancanegara. Daging sapi dimasak dalam santan kental dan rempah seperti serai, lengkuas, jahe, dan daun jeruk selama berjam-jam hingga bumbu meresap sempurna. Proses panjang ini menghasilkan tekstur empuk dengan lapisan rasa gurih, pedas, dan manis yang kaya. Dalam kelas ini, peserta akan mempelajari rahasia memasak rendang asli Padang — mulai dari pemilihan daging, penumisan bumbu, hingga teknik “mengeringkan” santan tanpa gosong. Rasakan kepuasan menciptakan rendang yang wangi dan berlapis rasa, simbol kekayaan kuliner Indonesia sejati.",
                    IsActivated = true,
                    ImageUrl = "images/course/rendang.svg",
                    CoursePrice = 200000m,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 4,
                    CourseName = "[Complit Package] Pempek Palembang",
                    Description = "Paket lengkap Pempek Palembang menyajikan berbagai varian seperti kapal selam, lenjer, adaan, dan kulit, semuanya dibuat dari campuran ikan tenggiri segar dan sagu berkualitas. Teksturnya kenyal dan gurih, semakin nikmat dengan siraman kuah cuko asam pedas yang segar dan menggugah selera. Kelas ini akan mengajarkan teknik mengolah ikan agar menghasilkan pempek yang kenyal sempurna, serta cara meracik cuko dengan keseimbangan rasa asam, manis, dan pedas khas Palembang. Sempurna bagi pecinta kuliner Nusantara yang ingin menghadirkan cita rasa Sumatera Selatan di dapur sendiri.",
                    IsActivated = true,
                    ImageUrl = "images/course/pempek.svg",
                    CoursePrice = 600000m,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 5,
                    CourseName = "Soto Banjar Limau Kuit",
                    Description = "Soto Banjar Limau Kuit merupakan sup khas Kalimantan Selatan dengan kuah bening berbumbu rempah lembut. Aroma khas dari limau kuit memberikan sensasi segar yang membedakannya dari soto daerah lain. Disajikan dengan ayam suwir, telur rebus, dan lontong, soto ini menghadirkan cita rasa hangat dan menenangkan. Dalam kelas ini, Anda akan mempelajari cara membuat kaldu ayam bening namun kaya rasa, serta bagaimana menyeimbangkan aroma rempah dan asam dari limau kuit. Hasilnya, soto tradisional yang segar, harum, dan penuh karakter khas Banjar.",
                    IsActivated = true,
                    ImageUrl = "images/course/soto-banjar.svg",
                    CoursePrice = 150000m,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 6,
                    CourseName = "Tom Yum Thailand",
                    Description = "Tom Yum adalah sup asam pedas khas Thailand yang menjadi favorit di seluruh dunia. Kuahnya terbuat dari kaldu udang berpadu dengan serai, daun jeruk, galangal, cabai, dan air jeruk nipis yang memberikan rasa segar luar biasa. Potongan udang dan jamur menambah kekayaan tekstur dan rasa. Kelas ini mengajarkan cara menyeimbangkan rasa pedas, asam, dan gurih khas Tom Yum, serta rahasia membuat aroma harum tanpa rasa getir. Peserta akan belajar langsung menciptakan sup Thailand autentik yang memikat dari suapan pertama hingga terakhir.",
                    IsActivated = true,
                    ImageUrl = "images/course/tomyum.svg",
                    CoursePrice = 450000m,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 7,
                    CourseName = "Takoyaki Octopus",
                    Description = "Takoyaki adalah jajanan khas Osaka yang berbentuk bola-bola adonan berisi potongan gurita lembut. Bagian luarnya renyah sementara dalamnya lembut dan creamy. Disajikan dengan saus takoyaki, mayones, dan taburan bonito flakes, takoyaki memberikan sensasi lezat yang khas dan menggoda. Dalam kelas ini, peserta akan diajarkan teknik memanggang takoyaki agar matang merata, tidak gosong, dan tetap lembut di dalam. Pelajari rahasia menciptakan takoyaki otentik yang selalu jadi favorit di festival Jepang dan kedai street food ternama.",
                    IsActivated = true,
                    ImageUrl = "images/course/takoyaki.svg",
                    CoursePrice = 150000m,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 8,
                    CourseName = "Jajangmeyon",
                    Description = "Jajangmyeon merupakan mie saus hitam khas Korea yang terbuat dari pasta kedelai fermentasi, disajikan dengan daging cincang dan sayuran. Rasa sausnya unik — perpaduan gurih, manis, dan sedikit pahit yang menambah kedalaman rasa di setiap gigitan. Teksturnya lembut dan mengenyangkan. Melalui kelas ini, Anda akan mempelajari cara membuat saus chunjang dari nol, menumis bahan hingga menghasilkan warna dan rasa sempurna, serta menyajikan jajangmyeon dengan tampilan menarik ala restoran Korea.",
                    IsActivated = true,
                    ImageUrl = "images/course/jajangmeyon.svg",
                    CoursePrice = 250000m,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 9,
                    CourseName = "Sate Padang",
                    Description = "Sate Padang terkenal dengan bumbunya yang kental dan kaya rempah. Daging sapi empuk dibakar di atas bara hingga harum, lalu disiram kuah kuning berbumbu kuat khas Minang. Perpaduan daging, kuah, dan lontong menciptakan sensasi rasa yang kuat dan menggugah selera. Peserta akan belajar rahasia pembuatan bumbu kental khas Padang dan teknik memanggang sate agar tetap juicy. Kelas ini menghadirkan pengalaman memasak sate autentik dari ranah Minang yang aromanya menggoda sejak pertama kali dimasak.",
                    IsActivated = true,
                    ImageUrl = "images/course/sate.svg",
                    CoursePrice = 300000m,
                    CategoryId = 1,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 10,
                    CourseName = "Strawberry Float",
                    Description = "Strawberry Float adalah minuman segar yang memadukan soda, sirup stroberi, dan es krim vanilla di atasnya. Perpaduan antara rasa manis dan asam berpadu dengan sensasi dingin yang menyegarkan. Minuman ini tampak cantik dan menggoda dengan gradasi warna merah muda yang cerah. Dalam kelas ini, peserta akan belajar cara menciptakan tampilan float yang menarik serta menyeimbangkan rasa manis agar tidak berlebihan. Sempurna untuk minuman penutup atau sajian spesial di hari panas.",
                    IsActivated = true,
                    ImageUrl = "images/course/strawberry-float.svg",
                    CoursePrice = 150000m,
                    CategoryId = 2,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 11,
                    CourseName = "Chocholate Cookies",
                    Description = "Chocolate Cookies klasik ini dibuat dari bahan-bahan berkualitas dengan campuran cokelat leleh dan choco chips di setiap gigitan. Teksturnya renyah di luar, namun tetap lembut dan sedikit chewy di dalam. Setiap cookies memancarkan aroma cokelat yang harum dan menenangkan. Di kelas ini, Anda akan mempelajari teknik pengadonan, pengovenan, dan cara menjaga kelembutan cookies setelah dingin. Hasilnya, cookies sempurna yang menggoda siapa pun untuk mengambil lagi dan lagi.",
                    IsActivated = true,
                    ImageUrl = "images/course/chocolatecookies.svg",
                    CoursePrice = 200000m,
                    CategoryId = 3,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 12,
                    CourseName = "Green Tea Cheesecake",
                    Description = "Green Tea Cheesecake adalah perpaduan lembut antara cheesecake klasik dan aroma matcha yang menenangkan. Rasa manis dan pahitnya berpadu seimbang, menciptakan sensasi elegan di lidah. Teksturnya halus, lembut, dan lumer di mulut. Dalam kelas ini, peserta akan belajar cara mencampur matcha agar tidak pahit serta teknik memanggang cheesecake yang lembut tanpa retak. Hidangan ini sempurna untuk pencinta dessert dengan cita rasa Jepang modern.",
                    IsActivated = true,
                    ImageUrl = "images/course/green-tea.svg",
                    CoursePrice = 400000m,
                    CategoryId = 4,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 13,
                    CourseName = "Italian Spaghetti Bolognese",
                    Description = "Spaghetti Bolognese menghadirkan cita rasa klasik Italia yang tak lekang oleh waktu. Saus daging cincang dimasak perlahan bersama tomat segar, bawang, dan rempah aromatik hingga menghasilkan rasa gurih yang kaya. Pasta al dente berpadu sempurna dengan sausnya yang kental dan beraroma harum. Kelas ini mengajarkan cara menyiapkan saus bolognese otentik serta trik memasak pasta dengan tingkat kematangan ideal. Setiap hidangan akan membawa Anda seolah sedang bersantap di trattoria khas Italia.",
                    IsActivated = true,
                    ImageUrl = "images/course/spaghetti.svg",
                    CoursePrice = 450000m,
                    CategoryId = 8,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 14,
                    CourseName = "Bandrek",
                    Description = "Master Cooked Bandrek",
                    IsActivated = true,
                    ImageUrl = "images/course/bandrek.png",
                    CoursePrice = 150000m,
                    CategoryId = 6,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 15,
                    CourseName = "Blueberry Cheesecake",
                    Description = "Master Cooked Blueberry Cheesecake",
                    IsActivated = true,
                    ImageUrl = "images/course/blueberry-cheesecake.png",
                    CoursePrice = 150000m,
                    CategoryId = 4,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 16,
                    CourseName = "Cheese Burger",
                    Description = "Master Cooked Cheese Burger",
                    IsActivated = true,
                    ImageUrl = "images/course/cheeseburger.png",
                    CoursePrice = 450000m,
                    CategoryId = 7,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 17,
                    CourseName = "Chocolate Lava Cake",
                    Description = "Master Cooked Chocolate Lava Cake",
                    IsActivated = true,
                    ImageUrl = "images/course/chocolate-lava-cake.png",
                    CoursePrice = 300000m,
                    CategoryId = 4,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 18,
                    CourseName = "Es Kopi Susu Gula Aren",
                    Description = "Master Cooked Es Kopi Susu Gula Aren",
                    IsActivated = true,
                    ImageUrl = "images/course/es-kopi-susu-gula-aren.png",
                    CoursePrice = 140000m,
                    CategoryId = 6,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 19,
                    CourseName = "Fish and Chips",
                    Description = "Master Cooked Fish and Chips",
                    IsActivated = true,
                    ImageUrl = "images/course/fish-and-chips.png",
                    CoursePrice = 450000m,
                    CategoryId = 8,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 20,
                    CourseName = "Fries",
                    Description = "Master Cooked Fries",
                    IsActivated = true,
                    ImageUrl = "images/course/fries.png",
                    CoursePrice = 200000m,
                    CategoryId = 7,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 21,
                    CourseName = "Hot Chocolate Caramel",
                    Description = "Master Cooked Hot Chocolate Caramel",
                    IsActivated = true,
                    ImageUrl = "images/course/hot-chocolate-caramel.png",
                    CoursePrice = 125000m,
                    CategoryId = 6,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 22,
                    CourseName = "Lebanese Mezze",
                    Description = "Master Cooked Lebanese Mezze",
                    IsActivated = true,
                    ImageUrl = "images/course/lebanese-mezze.png",
                    CoursePrice = 325000m,
                    CategoryId = 5,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 23,
                    CourseName = "Lemonade Mint",
                    Description = "Master Cooked Lemonade Mint",
                    IsActivated = true,
                    ImageUrl = "images/course/lemonade-mint.png",
                    CoursePrice = 225000m,
                    CategoryId = 5,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 24,
                    CourseName = "Matcha Boba",
                    Description = "Master Cooked Matcha Boba",
                    IsActivated = true,
                    ImageUrl = "images/course/matcha-boba.png",
                    CoursePrice = 175000m,
                    CategoryId = 2,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 25,
                    CourseName = "Matcha Latte",
                    Description = "Master Cooked Matcha Latte",
                    IsActivated = true,
                    ImageUrl = "images/course/matcha-latte.png",
                    CoursePrice = 185000m,
                    CategoryId = 6,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 26,
                    CourseName = "Moroccan Tagine",
                    Description = "Master Cooked Moroccan Tagine",
                    IsActivated = true,
                    ImageUrl = "images/course/moroccan-tagine.png",
                    CoursePrice = 375000m,
                    CategoryId = 5,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 27,
                    CourseName = "Nuggets",
                    Description = "Master Cooked Nuggets",
                    IsActivated = true,
                    ImageUrl = "images/course/nuggets.png",
                    CoursePrice = 375000m,
                    CategoryId = 7,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 28,
                    CourseName = "Oatmeal Raisin Cookies",
                    Description = "Master Cooked Oatmeal Raisin Cookies",
                    IsActivated = true,
                    ImageUrl = "images/course/oatmeal-raisin-cookies.png",
                    CoursePrice = 225000m,
                    CategoryId = 3,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 29,
                    CourseName = "Pasta",
                    Description = "Master Cooked Pasta",
                    IsActivated = true,
                    ImageUrl = "images/course/pasta.png",
                    CoursePrice = 250000m,
                    CategoryId = 8,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 30,
                    CourseName = "Peanut Butter Cookies",
                    Description = "Master Cooked Peanut Butter Cookies",
                    IsActivated = true,
                    ImageUrl = "images/course/peanut-butter-cookies.png",
                    CoursePrice = 130000m,
                    CategoryId = 3,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 31,
                    CourseName = "Persian Kebab",
                    Description = "Master Cooked Persian Kebab",
                    IsActivated = false,
                    ImageUrl = "images/course/persian-kebab.png",
                    CoursePrice = 430000m,
                    CategoryId = 5,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 32,
                    CourseName = "Pizza",
                    Description = "Master Cooked Pizza",
                    IsActivated = false,
                    ImageUrl = "images/course/pizza.png",
                    CoursePrice = 400000m,
                    CategoryId = 7,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 33,
                    CourseName = "Shawarma Falafel",
                    Description = "Master Cooked Shawarma Falafel",
                    IsActivated = true,
                    ImageUrl = "images/course/shawarma-falafel.png",
                    CoursePrice = 350000m,
                    CategoryId = 5,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 34,
                    CourseName = "Steak",
                    Description = "Master Cooked Steak",
                    IsActivated = true,
                    ImageUrl = "images/course/steak.png",
                    CoursePrice = 450000m,
                    CategoryId = 8,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 35,
                    CourseName = "Sugar Cookies",
                    Description = "Master Cooked Sugar Cookies",
                    IsActivated = false,
                    ImageUrl = "images/course/sugar-cookies.png",
                    CoursePrice = 150000m,
                    CategoryId = 3,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                },
                new Course
                {
                    Id = 36,
                    CourseName = "Wedang Jahe",
                    Description = "Master Cooked Wedang Jahe",
                    IsActivated = false,
                    ImageUrl = "images/course/wedang-jahe.png",
                    CoursePrice = 120000m,
                    CategoryId = 6,
                    CreatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Seed CourseSchedule
            modelBuilder.Entity<CourseSchedule>().HasData(
               new CourseSchedule
               {
                   ScheduleId = 1,
                   CourseId = 1,
                   ScheduleDate = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
               },
               new CourseSchedule
               {
                   ScheduleId = 2,
                   CourseId = 2,
                   ScheduleDate = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
               },
               new CourseSchedule
               {
                   ScheduleId = 3,
                   CourseId = 3,
                   ScheduleDate = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
               },
                new CourseSchedule
                {
                    ScheduleId = 4,
                    CourseId = 4,
                    ScheduleDate = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
                },
               new CourseSchedule
               {
                   ScheduleId = 5,
                   CourseId = 5,
                   ScheduleDate = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
               },
               new CourseSchedule
               {
                   ScheduleId = 6,
                   CourseId = 6,
                   ScheduleDate = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
               }
           );

            // Seed PaymentMethod
            modelBuilder.Entity<PaymentMethod>().HasData(
                new PaymentMethod { Id = 1, PaymentName = "Gopay", ImageUrl = "images/payment/gopay.svg", IsActivated = true },
                new PaymentMethod { Id = 2, PaymentName = "Dana", ImageUrl = "images/payment/dana.svg", IsActivated = true },
                new PaymentMethod { Id = 3, PaymentName = "OVO", ImageUrl = "images/payment/ovo.svg", IsActivated = true },
                new PaymentMethod { Id = 4, PaymentName = "BRI", ImageUrl = "images/payment/bri.svg", IsActivated = false },
                new PaymentMethod { Id = 5, PaymentName = "BCA", ImageUrl = "images/payment/bca.svg", IsActivated = true },
                new PaymentMethod { Id = 6, PaymentName = "Mandiri", ImageUrl = "images/payment/mandiri.svg", IsActivated = true },
                new PaymentMethod { Id = 7, PaymentName = "BNI", ImageUrl = "images/payment/bni.svg", IsActivated = true }
            );

            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { Id = 1, Role = "ADMIN" },
                new UserRole { Id = 2, Role = "USER" }
            );

            // Seed User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@example.com",
                    Password = "$2a$11$o4ebI7EnA0G0T6xlHVlnJOb2exYXI6vyLVjafHXGBOIEPEi8tNmmO",
                    IsActivated = true,
                    UserRoleId = 1, // Admin role
                    CreatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 2,
                    Username = "bondan",
                    Email = "bondan@example.com",
                    Password = "$2a$11$N8hbaz.j4nL4/XJhTUwS5.rb2xl2FjWiZ5JuCG/j9/MNS/AdqSTUi",
                    IsActivated = true,
                    UserRoleId = 2, // Regular user role
                    CreatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 3,
                    Username = "hana",
                    Email = "hana@example.com",
                    Password = "$2a$11$VAKvMteSRQbWCiJqim.MfuIU/JlU6VCOTTw2KMJqxTBfJCfHQF95y",
                    IsActivated = false,
                    UserRoleId = 2, // Regular user role
                    CreatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 4,
                    Username = "faisal",
                    Email = "faisal@example.com",
                    Password = "$2a$11$VqNJT6XHNg2A9jAun0mbcee7m0QkXruTgHv6T6vfwXTckV4qRXcI2",
                    IsActivated = true,
                    UserRoleId = 2, // Regular user role
                    CreatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 5,
                    Username = "bowo",
                    Email = "bowo@example.com",
                    Password = "$2a$11$PeqPe/WXJTSu6xiQCKRA8uCD6l6dybeEKFi/Pf63MucPc9HsPBQVC",
                    IsActivated = true,
                    UserRoleId = 2, // Regular user role
                    CreatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 6,
                    Username = "fadhlih",
                    Email = "fadhlih@example.com",
                    Password = "$2a$11$TUHc/5yJF1BA3yTZMX323.WJsXC0UeUM3EJfqlDeZ4FG5qS7wksyW",
                    IsActivated = true,
                    UserRoleId = 2, // Regular user role
                    CreatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 7,
                    Username = "niken",
                    Email = "niken@example.com",
                    Password = "$2a$11$QobUvGbLPJougi8wvDYNMOD7GMG89fWL1RYRYvMgrQHq0XFZT8owi",
                    IsActivated = true,
                    UserRoleId = 2, // Regular user role
                    CreatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2025, 10, 5, 0, 0, 0, DateTimeKind.Utc)
                }

            );

            // Seed UserInvoice
            modelBuilder.Entity<Invoice>().HasData(
                new Invoice { InvoiceId = 1, UserId = 2, PaymentId = 1, ItemCount = 2, TotalPaid = 500000m, InvoiceDate = new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Invoice { InvoiceId = 2, UserId = 3, PaymentId = 2, ItemCount = 1, TotalPaid = 200000m, InvoiceDate = new DateTime(2025, 10, 29, 0, 0, 0, DateTimeKind.Utc) },
                new Invoice { InvoiceId = 3, UserId = 4, PaymentId = 3, ItemCount = 1, TotalPaid = 600000m, InvoiceDate = new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Invoice { InvoiceId = 4, UserId = 5, PaymentId = 4, ItemCount = 1, TotalPaid = 150000m, InvoiceDate = new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Invoice { InvoiceId = 5, UserId = 2, PaymentId = 5, ItemCount = 1, TotalPaid = 150000m, InvoiceDate = new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc) }
            );

            // Seed Cart
            modelBuilder.Entity<Cart>().HasData(
                new Cart { CartId = 1, UserId = 2, CourseId = 1, CategoryId = 1, ScheduleId = 1, IsSelected = true, InvoiceId = 1 },
                new Cart { CartId = 2, UserId = 2, CourseId = 2, CategoryId = 1, ScheduleId = 2, IsSelected = true, InvoiceId = 1 },
                new Cart { CartId = 3, UserId = 3, CourseId = 3, CategoryId = 1, ScheduleId = 3, IsSelected = true, InvoiceId = 2 },
                new Cart { CartId = 4, UserId = 4, CourseId = 4, CategoryId = 1, ScheduleId = 4, IsSelected = true, InvoiceId = 3 },
                new Cart { CartId = 5, UserId = 5, CourseId = 5, CategoryId = 1, ScheduleId = 5, IsSelected = true, InvoiceId = 4 },
                new Cart { CartId = 6, UserId = 2, CourseId = 10, CategoryId = 2, ScheduleId = 6, IsSelected = true, InvoiceId = 5 }
            );

            // Seed MyClass
            modelBuilder.Entity<MyClass>().HasData(
                new MyClass { MyClassId = 1, UserId = 2, CourseId = 1, CourseScheduleId = 1, EnrolledAt = new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc) },
                new MyClass { MyClassId = 2, UserId = 2, CourseId = 2, CourseScheduleId = 2, EnrolledAt = new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc) },
                new MyClass { MyClassId = 3, UserId = 3, CourseId = 3, CourseScheduleId = 3, EnrolledAt = new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc) },
                new MyClass { MyClassId = 4, UserId = 4, CourseId = 4, CourseScheduleId = 4, EnrolledAt = new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc) },
                new MyClass { MyClassId = 5, UserId = 5, CourseId = 5, CourseScheduleId = 5, EnrolledAt = new DateTime(2025, 10, 28, 0, 0, 0, DateTimeKind.Utc) }
            );

        }


        /// <summary>
        /// Override SaveChangesAsync untuk implement audit trail functionality
        /// Automatically update UpdatedAt timestamps saat entities di-modify
        /// 
        /// ChangeTracker Features:
        /// - Tracks entity state changes (Added, Modified, Deleted, etc.)
        /// - Allows custom logic sebelum save ke database
        /// - Useful untuk audit trails, soft deletes, validation, etc.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token untuk async operations</param>
        /// <returns>Number of affected rows</returns>
        /// 

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                var prop = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "UpdatedAt");
                if (prop != null)
                {
                    prop.CurrentValue = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }


        private void LogEntityChanges(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
        {
            if (entry.State == EntityState.Modified)
            {
                foreach (var property in entry.Properties)
                {
                    if (property.IsModified)
                    {
                        var originalValue = property.OriginalValue;
                        var currentValue = property.CurrentValue;
                        // Log: Property {property.Metadata.Name} changed from {originalValue} to {currentValue}
                    }
                }
            }
        }

    }
}
