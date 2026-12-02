using System.ComponentModel.DataAnnotations.Schema;

namespace DMS.CORE.Common
{
    public interface ISoftDeleteEntity
    {
        [Column(TypeName = "bit")]
        public bool? IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }
        public string? DeleteBy { get; set; }
    }
}
