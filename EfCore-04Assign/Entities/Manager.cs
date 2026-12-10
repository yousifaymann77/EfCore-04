using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_04Assign.Entities
{
    internal class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }

        public string BranchCode { get; set; } = null!;

        public Branch Branch { get; set; } = null!;
    }
}
