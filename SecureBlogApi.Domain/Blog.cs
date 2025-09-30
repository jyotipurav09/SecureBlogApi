

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecureBlogApi.Domain
{
    public class Blog
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(250)]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        public bool IsPublished { get; set; }= true;
        public DateTime CreatedDate{ get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate{ get; set; }
       
        [ForeignKey("Employee")]
        public int  CreatedByEmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
