using Oqtane.Models;
using Oqtane.Modules;

namespace Viventa.Login
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "Viventa Login",
            Description = "Branded login experience for the Viventa administrative platform.",
            Version = "1.0.0",
            ServerManagerType = ""
        };
    }
}
