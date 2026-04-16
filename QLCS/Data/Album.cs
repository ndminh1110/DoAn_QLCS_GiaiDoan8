using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCS.Data
{
    public class Album
    {
        public string AlbumId { get; set; }
        public string TenAlbum { get; set; }
        public string CSId { get; set; }
        public DateTime NgPhatHanh { get; set; }

        public virtual CaSi CaSi { get; set; } = null!;
        public virtual List<AlbumSingle> AlbumSingles { get; set; } = new List<AlbumSingle>();
    }
}

