using System.Collections.Generic;

namespace Nop.Web.Framework.UI
{
    /// <summary>
    /// Preserved for backward compatibility. In ASP.NET Core, bundling is handled
    /// externally (e.g., via WebOptimizer middleware or build-time tools).
    /// </summary>
    public partial class AsIsBundleOrderer
    {
        public virtual IEnumerable<string> OrderFiles(IEnumerable<string> files)
        {
            return files;
        }
    }
}
