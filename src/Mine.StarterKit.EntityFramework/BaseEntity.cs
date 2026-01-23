using System.ComponentModel.DataAnnotations;

namespace Mine.StarterKit.EntityFramework
{
    public abstract class BaseEntity
    {
        protected BaseEntity()
        {
        }

        protected BaseEntity(Guid id)
        {
            Id = id;
        }

        [Key]
        public Guid Id { get; }
    }
}
