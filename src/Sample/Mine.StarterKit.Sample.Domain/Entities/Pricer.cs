using Mine.StarterKit.EntityFramework;
using System.ComponentModel.DataAnnotations;

namespace Mine.StarterKit.Sample.Domain.Entities
{
    public class Pricer : BaseEntity
    {
        [StringLength(250)]
        public string Name { get; set; } = string.Empty;

        public IList<Product> Products { get; set; } = [];
    }
}
