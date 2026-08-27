// Implemented by any MonoBehaviour that needs services injected instead of
// reaching for a static Instance. GameBootstrapper finds every consumer in
// the scene on startup and calls Inject() once, with the fully built graph.
public interface IServiceConsumer
{
    void Inject(IGameServices services);
}
