namespace Service.Api
{
    /// <summary>
    /// Represents a plugin that can be used with the Service Orchestrator.
    /// </summary>
    public interface IPlugin
    {
        /// <summary>
        /// Gets the unique identifier for the plugin.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Gets the name of the plugin.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Called whan the plugin is loaded.
        /// </summary>
        void OnLoad(IApplication app);

        /// <summary>
        /// Called when the plugin is unloaded.
        /// </summary>
        void OnUnload();
    }
}
