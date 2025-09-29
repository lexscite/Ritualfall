using VContainer;
using VContainer.Unity;

namespace Ritualfall
{
public class MainLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<CameraManager>();
        builder.RegisterComponentInHierarchy<GameManager>();
        builder.RegisterComponentInHierarchy<MainMenuScreenController>();
        builder.RegisterComponentInHierarchy<SessionScreenController>();
        builder.RegisterComponentInHierarchy<GameOverScreenController>();
        builder.RegisterComponentInHierarchy<UIManager>();
    }
}
}