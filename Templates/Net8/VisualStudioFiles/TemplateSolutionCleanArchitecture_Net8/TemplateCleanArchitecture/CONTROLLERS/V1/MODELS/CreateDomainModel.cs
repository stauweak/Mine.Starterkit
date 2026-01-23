namespace $ext_safeprojectname$.Controllers.v1.Models
{
    public class CreateDomainModel
    {
        public CreateDomainModel() { }
        public CreateDomainModel(string name)
        {
            Name = name;
        }
        public string? Name { get; private set; }
    }
}
