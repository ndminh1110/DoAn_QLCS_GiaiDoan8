using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCS.Data
{
    public class ShowCaSi
    {
        public string ShowId { get; set; }
        public string CaSiId { get; set; }

        // Navigation
        public virtual Show Show { get; set; } = null!;
        public virtual CaSi CaSi { get; set; } = null!;
    }
}
