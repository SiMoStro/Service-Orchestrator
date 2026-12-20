using System.Reflection;
using System.Runtime.Loader;

namespace SvcOktTester
{
    internal static class Program
    {
        private static DirectoryInfo _baseBinPath;
        private static string[] _extraPaths;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            List<string> paths = new List<string>();
            FileInfo fi = new FileInfo(Assembly.GetEntryAssembly()!.Location);
            _baseBinPath = new DirectoryInfo(fi.DirectoryName);
            paths.Add(Path.Combine(_baseBinPath.FullName, "bin"));
            paths.Add(Path.Combine(_baseBinPath.FullName, "bin\\plugins"));
            _extraPaths = paths.ToArray();

            AssemblyLoadContext.Default.Resolving += ResolveAssembly;
            
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }

        private static Assembly? ResolveAssembly(AssemblyLoadContext context, AssemblyName name)
        {
            foreach(string path in _extraPaths)
            {
                string fileTryPath = Path.Combine(path, name.Name + ".dll");
                if (File.Exists(fileTryPath))
                {
                    return AssemblyLoadContext.Default.LoadFromAssemblyPath(fileTryPath);
                }
            }

            return null;
        }
    }
}