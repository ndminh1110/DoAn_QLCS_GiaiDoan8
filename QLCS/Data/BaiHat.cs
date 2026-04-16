using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCS.Data
{
    public class BaiHat
    {
        public string BaiHatId { get; set; }
        public string TenBH { get; set; }
        public string CaSiId { get; set; }
        public string TacGiaId { get; set; }
        public DateTime NgPhatHanh { get; set; }
        public string? CaSiHoTroId { get; set; } 

        // Navigation
        public virtual CaSi CaSi { get; set; } = null!;
        public virtual TacGia TacGia { get; set; } = null!;
        public virtual CaSi? CaSiHoTro { get; set; }
        public virtual List<AlbumSingle> AlbumSingles { get; set; } = new List<AlbumSingle>();
    }
}
