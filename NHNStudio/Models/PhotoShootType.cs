using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NHNStudio.Models
{
public class PhotoShootType
    {
        public int ShootTypeID { get; set; }
        public string TypeName { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
        public int Duration { get; set; }
        public bool IsActive { get; set; }
    }
}
