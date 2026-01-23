namespace Mine.StarterKit.UnitTests
{
    public class DumbService : IDumbService
    {
        public DumbService(IDumbProvider dumbProvider)
        {
            DumbProvider = dumbProvider ?? throw new ArgumentNullException(nameof(dumbProvider));
        }

        public IDumbProvider DumbProvider { get; }

        /// <inheritdoc/>
        public string GetHelloWorld()
        {
            return "HelloWorl";
        }
    }
}
