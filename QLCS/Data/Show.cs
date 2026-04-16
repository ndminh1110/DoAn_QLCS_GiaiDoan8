using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCS.Data
{
    public class Show
    {
        public string ShowId { get; set; }
        public string TenShow { get; set; }
        public DateTime NgDien { get; set; }
        public int GiaVe { get; set; }
        public int SoLuong { get; set; }

        // Navigation
        public virtual List<ShowCaSi> ShowCaSis { get; set; } = new List<ShowCaSi>();
    }
}
