namespace Mine.StarterKit.Sample.Api.Controllers.Models
{
    public class CreatePricerModel
    {
        public string? Name { get; set; }

        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }
}
