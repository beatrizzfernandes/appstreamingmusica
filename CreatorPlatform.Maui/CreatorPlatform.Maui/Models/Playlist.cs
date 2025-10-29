using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreatorPlatform.Maui.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public int CreatorId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Content> Items { get; set; } = new();
    }
}

