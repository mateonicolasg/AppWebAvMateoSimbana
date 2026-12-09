using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace WebAppPoliMusicV4.Models
{
    [DataContract(Name = "Song", Namespace = "http://schemas.datacontract.org/2004/07/WebApiPoliMusicRestXMLV4.Models")]
    public class SongModel
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [DataMember]
        [Required]
        [StringLength(255)]
        public string Path { get; set; }

        [DataMember]
        public int? Plays { get; set; }
    }
}
