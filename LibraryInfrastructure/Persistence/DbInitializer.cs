using LibraryDomain.Entities;
using LibraryDomain.Enums;
using LibraryDomain.ValueObjects;
using System;
using System.Linq;

namespace LibraryInfrastructure.Persistence
{
    public static class DbInitializer
    {
        public static void Seed(LibraryDbContext context)
        {
            if (context.Accounts.Any()) return;
            var passwordHasher = new LibraryInfrastructure.Security.PasswordHasher();
            var hashedPw = passwordHasher.Hash("123");

            // --- 1. SEED ACCOUNTS & PROFILE ---
            var staffAccount = new Account("librarian01", hashedPw, "staff@library.com", UserRole.Librarian, false);
            var directorAccount = new Account("director_admin", hashedPw, "director@library.com", UserRole.Director, false);
            var readerAccount = new Account("reader01", hashedPw, "reader@library.com", UserRole.Reader, false);
            context.Accounts.Add(staffAccount);
            context.Accounts.Add(directorAccount);
            context.Accounts.Add(readerAccount);

            var staffInfo = new Staff("STF001", "Nguyễn Văn Thủ Thư", new Gender("Male",1), new DateOnly(1990, 5, 20),
                new Address("123 Lê Lợi", "Phường Bến Thành", "Quận 1", "TP. Hồ Chí Minh"), "0123456781", staffAccount.Id, false);
            context.Staffs.Add(staffInfo);

            var directorInfo = new Staff("ADMIN", "Trần Hoàng Phát", new Gender("Male",1), new DateOnly(2005, 11, 23),
                                new Address("280 An Dương Vương", "Phường Chợ Quán", "Quận 5", "TP. Hồ Chí Minh"), "0123456789", directorAccount.Id, false);
            context.Staffs.Add(directorInfo);

            var readerInfo = new Reader("LIB20261123", "Nguyễn Văn Độc Giả", new Gender("Male",1), new DateOnly(2003, 01, 30),
                            new Address("456 Nguyễn Huệ", "Phường Bến Nghé", "Quận 1", "TP. Hồ Chí Minh"), "0909123456", readerAccount.Id, ReaderType.Student, false, 2);
            context.Readers.Add(readerInfo);

            // --- 2. SEED CATEGORY (Thể loại) ---
            var catTieuThuyet = new Category("Tiểu thuyết", "Các tác phẩm văn học tự sự hình tượng");
            var catTrietHoc = new Category("Triết học", "Các tác phẩm về tư tưởng và lý luận");
            context.Categories.AddRange(catTieuThuyet, catTrietHoc);

            // --- 3. SEED PUBLISHER (Nhà xuất bản) ---
            var pubVanHoc = new Publisher("Nhà xuất bản Văn Học", "info@nxbvanhoc.com.vn");
            var pubTre = new Publisher("Nhà xuất bản Trẻ", "hopthubandoc@nxbtre.com.vn");
            context.Publishers.AddRange(pubVanHoc, pubTre);

            // --- 4. SEED SUPPLIER (Nhà cung cấp) ---
            var supNhaNam = new Supplier("Nhã Nam", "Liên hệ Nhã Nam", "bookstore@nhanam.vn");
            var supADong = new Supplier("Á Đông", "Liên hệ Á Đông", "contact@adong.com");
            context.Suppliers.AddRange(supNhaNam, supADong);

            // --- 5. SEED BOOKS (Sách) ---
            // Sách 1: Steppenwolf (Sói Thảo Nguyên)
            var bookSteppenwolf = new Book(
                title: "Steppenwolf",
                isbn: new Isbn("978-0312278670"),
                publisher: pubVanHoc,
                supplier: supNhaNam,
                category: catTieuThuyet
            )
            { Author = "Hermann Hesse", Description = "Một tác phẩm kinh điển về sự cô độc và bản ngã." };

            // Sách 2: Crime and Punishment (Tội ác và Hình phạt)
            var bookCrime = new Book(
                title: "Crime and Punishment",
                isbn: new Isbn("978-0140449136"),
                publisher: pubVanHoc,
                supplier: supADong,
                category: catTieuThuyet
            )
            { Author = "Fyodor Dostoevsky", Description = "Kiệt tác về tâm lý tội phạm và sự chuộc lỗi." };

            // Sách 3: Kafka on the Shore (Kafka bên bờ biển)
            var bookKafka = new Book(
                title: "Kafka on the Shore",
                isbn: new Isbn("978-1400079278"),
                publisher: pubTre, // Giả định NXB Trẻ giữ bản quyền Murakami
                supplier: supNhaNam,
                category: catTieuThuyet
            )
            { Author = "Haruki Murakami", Description = "Hành trình siêu thực của cậu bé Kafka." };

            context.Books.AddRange(bookSteppenwolf, bookCrime, bookKafka);

            // --- 6. SEED BOOK ITEMS (Bản sao vật lý để có thể mượn) ---
            // Mỗi đầu sách tạo ra 2 bản sao ở các vị trí kệ khác nhau
            bookSteppenwolf.AddBookItem("BC-STEP-001", "Kệ A1-01");
            bookSteppenwolf.AddBookItem("BC-STEP-002", "Kệ A1-02");

            bookCrime.AddBookItem("BC-CRIM-001", "Kệ B2-05");
            bookCrime.AddBookItem("BC-CRIM-002", "Kệ B2-06");

            bookKafka.AddBookItem("BC-KAFK-001", "Kệ C1-10");

            // --- 7. AUDIT LOG ---
            context.AuditLogs.Add(new AuditLog(null, "System", "SeedData", "Database", "All", "None", "Full Seed Data (Accounts, Books, Categories) Created"));

            // --- 8. SAVE CHANGES ---
            context.SaveChanges();
        }
    }
}