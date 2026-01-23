namespace Mine.StarterKit.UnitTests
{
    public interface IDumbService : IService
    {
        /// <summary>
        /// Returns a message that says "HelloWorld"
        /// </summary>
        /// <returns>"HelloWorld"</returns>
        string GetHelloWorld();
    }
}
