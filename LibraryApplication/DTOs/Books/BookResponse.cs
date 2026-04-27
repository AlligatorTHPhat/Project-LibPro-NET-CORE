using System;
using System.Collections.Generic;

namespace LibraryApplication.DTOs
{
    public class BookResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;

        // Trả về tên Category và Publisher thay vì trả về nguyên Object Entity
        public string CategoryName { get; set; } = string.Empty;
        public string PublisherName { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;
        public int PublishYear { get; set; }
        public string Language { get; set; } = string.Empty;

        // Thống kê số lượng nhanh cho UI
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public bool IsDigital { get; set; }

        public bool IsDeleted { get; set; }
        public string StatusDescription => IsDigital ? "E-Book (Sẵn sàng)" : $"{AvailableCopies}/{TotalCopies} bản vật lý";

        // Danh sách các ID của BookItems thuộc đầu sách này (nếu cần truy xuất chi tiết)
        public List<Guid> BookItemIds { get; set; } = new List<Guid>();
    }
}