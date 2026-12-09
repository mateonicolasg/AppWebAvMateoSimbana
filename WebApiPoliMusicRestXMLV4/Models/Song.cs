using System.ComponentModel.DataAnnotations;

namespace WebApiPoliMusicRestXMLV4.Models
{
    public class Song
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(255)]
        public string Path { get; set; }

        public int? Plays { get; set; }
    }
}
