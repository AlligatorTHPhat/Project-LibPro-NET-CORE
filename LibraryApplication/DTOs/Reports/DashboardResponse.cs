using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApplication.DTOs.Reports
{
    public class DashboardResponse
    {
        public int TotalBooks { get; set; }
        public int TotalReaders { get; set; }
        public int ActiveLoans { get; set; }
        public int OverdueLoans { get; set; }
        public decimal TotalRevenue { get; set; }
        public int NewReadersThisMonth { get; set; }
    }
}
