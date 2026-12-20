namespace Service.Api
{
    /// <summary>
    /// Represents a base class for plugins that can be used with the Service Orchestrator.
    /// </summary>
    public abstract class PluginBase : IPlugin
    {
        private static int _pluginCounter = 0;

        /// <summary>
        /// ID of the plugin
        /// </summary>
        public virtual Guid Id => Guid.Empty;

        /// <summary>
        /// Name of the plugin
        /// </summary>
        public virtual string Name { get; protected set; } = "";

        /// <summary>
        /// Constructor
        /// </summary>
        public PluginBase()
        {
            Name = $"Plugin_{GetType().Name}_{_pluginCounter++}";
        }

        /// <summary>
        /// Called on plugin load
        /// </summary>
        /// <param name="app">Application</param>
        public virtual void OnLoad(IApplication app)
        {
            
        }

        /// <summary>
        /// Called before the plugin gets unloaded
        /// </summary>
        public virtual void OnUnload()
        {
            
        }
    }
}
