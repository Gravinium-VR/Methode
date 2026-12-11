namespace Gravinium.Methode.API
{
    public interface IMethodePlugin
    {
        string Id { get; }
        string DisplayName { get; }
        string Authors { get; }
        string Description { get; }

        bool IsAvailable(MethodeEnvironment environment);
        void Register(MethodeRegistration registration);
    }
}