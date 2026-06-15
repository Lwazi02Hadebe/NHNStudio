using System;

namespace NHNStudio.Models
{ 


    public class PricePackage
    {
        public int PackageID { get; set; }
        public string PackageName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int ShootTypeID { get; set; }
        public string Includes { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation property
        public string ShootTypeName { get; set; }
    }
}
