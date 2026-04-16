using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCS.Data
{
    public class TacGia
    {
        public string TacGiaId { get; set; }
        public string TenTG { get; set; }
        public string SDT { get; set; }
        public string? GTinh { get; set; }
        public DateTime? NgSinh { get; set; }
        public string? DChi { get; set; }

        // Navigation
        public virtual List<BaiHat> Singles { get; set; } = new List<BaiHat>();
    }
}
