using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCS.Data
{
    public class AlbumSingle
    {
        public string AlbumId { get; set; }
        public string BaiHatId { get; set; }

        // Navigation
        public virtual Album Album { get; set; } = null!;
        public virtual BaiHat Single { get; set; } = null!;
    }
}
