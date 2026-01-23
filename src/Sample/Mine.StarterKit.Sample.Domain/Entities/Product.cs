using Mine.StarterKit.EntityFramework;
using System.ComponentModel.DataAnnotations;

namespace Mine.StarterKit.Sample.Domain.Entities
{
    public class Product : BaseEntity
    {
        [StringLength(250)]
        public string Name { get; set; } = string.Empty;

        public Guid PricerId { get; set; }

        public Pricer? Pricer { get; set; }

    }
}
