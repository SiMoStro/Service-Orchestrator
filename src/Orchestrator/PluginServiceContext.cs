using Service.Api;
using Service.PluginImpl;
using System;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;


namespace ServiceOrchestrator
{
    /// <summary>
    /// Represents a custom assembly load context for loading plugin assemblies in the Service Orchestrator.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="PluginServiceContext"/> class with the specified plugin path.
    /// </remarks>
    /// <param name="assemblyFilename">The path to the plugin for which to create a load context.</param>
    public class PluginServiceContext(string assemblyFilename) : AssemblyLoadContext(isCollectible: true)
    {
        private readonly string _assemblyFilename = assemblyFilename;

        private readonly List<IPlugin> _loadedPlugins = [];

        private readonly AssemblyDependencyResolver _resolver = new(assemblyFilename);

        /// <summary>
        /// Occurs before the load operation on a plugin begins.
        /// </summary>
        public static event EventHandler<string>? PreLoad;

        /// <summary>
        /// Loads all the plugins in the assembly
        /// </summary>
        /// <returns>The number of found and loaded plugins</returns>
        public int LoadPlugins()
        {
            /// searches for all types that implement the IPlugin interface in the assembly and creates instances of them, invoking their OnLoad method.
            Assembly assembly = LoadFromAssemblyPath(_assemblyFilename);
            IEnumerable<Type> pluginTypes = assembly.GetTypes().Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
            if (pluginTypes == null || !pluginTypes.Any())
            {
                return 0;
            }

            foreach (Type pluginType in pluginTypes)
            {
                IPlugin plugin = (IPlugin)Activator.CreateInstance(pluginType)!;
                _loadedPlugins.Add(plugin);
                ServicePluginImpl pai = new ServicePluginImpl(plugin, Orchestrator.Instance.RestApi);
                plugin.OnLoad(pai);
            }

            assembly = null!;
            pluginTypes = null!;

            return _loadedPlugins.Count;
        }

        /// <summary>
        /// Loads the assembly with the specified <see cref="AssemblyName"/> into the load context.
        /// </summary>
        /// <param name="assemblyName">The name of the assembly to load.</param>
        /// <returns>The loaded assembly, or <c>null</c> if the assembly could not be loaded.</returns>
        protected override Assembly? Load(AssemblyName assemblyName)
        {
            string? assemblyPath = _resolver.ResolveAssemblyToPath(assemblyName);

            if (assemblyPath != null)
            {
                return LoadFromAssemblyPath(assemblyPath);
            }

            return null;
        }

        /// <summary>
        /// Unloads the plugins
        /// </summary>
        public new void Unload()
        {
            foreach (var plugin in _loadedPlugins)
            {
                plugin.OnUnload();
            }
            _loadedPlugins.Clear();

            base.Unload();
        }
    }
}
