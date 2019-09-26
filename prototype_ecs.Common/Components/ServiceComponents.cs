using Entitas;
using Entitas.CodeGeneration.Attributes;

using prototype_services.Interfaces;

namespace prototype_ecs.Components
{
    [Core, Unique]
    public sealed class AiServiceComponent : IComponent
    {
        public IAiService Instance { get; set; }
    }
    
    [Core, Unique]
    public sealed class ApplicationServiceComponent : IComponent
    {
        public IApplicationService Instance { get; set; }
    }
    
    [Core, Unique]
    public sealed class CameraServiceComponent : IComponent
    {
        public ICameraService Instance { get; set; }
    }
    
    [Core, Unique]
    public sealed class ConfigurationServiceComponent : IComponent
    {
        public IConfigurationService Instance { get; set; }
    }
    
    [Core, Unique]
    public sealed class InputServiceComponent : IComponent
    {
        public IInputService Instance { get; set; }
    }
    
    [Core, Unique]
    public sealed class LogServiceComponent : IComponent
    {
        public ILogService Instance { get; set; }
    }
    
    [Core, Unique]
    public sealed class NetworkServiceComponent : IComponent
    {
        public INetworkService Instance { get; set; }
    }
    
    [Core, Unique]
    public sealed class PhysicsServiceComponent : IComponent
    {
        public IPhysicsService Instance { get; set; }
    }
    
    [Core, Unique]
    public sealed class TimeServiceComponent : IComponent
    {
        public ITimeService Instance { get; set; }
    }
    
    [Core, Unique]
    public sealed class ViewServiceComponent : IComponent
    {
        public IViewService Instance { get; set; }
    }
}