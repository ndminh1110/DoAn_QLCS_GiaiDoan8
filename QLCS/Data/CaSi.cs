using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCS.Data
{
    public class CaSi
    {
        public string CaSiId { get; set; }
        public string TenCS { get; set; }
        public string? GTinh { get; set; }
        public DateTime? NgSinh { get; set; }
        public string SDT { get; set; }
        public string? DChi { get; set; }
        public long CatXe { get; set; }

        public virtual List<BaiHat> Singles { get; set; } = new List<BaiHat>();
        public virtual List<BaiHat> SinglesHoTro { get; set; } = new List<BaiHat>();
        public virtual List<Album> Albums { get; set; } = new List<Album>();
        public virtual List<ShowCaSi> ShowCaSis { get; set; } = new List<ShowCaSi>();
    }
}
