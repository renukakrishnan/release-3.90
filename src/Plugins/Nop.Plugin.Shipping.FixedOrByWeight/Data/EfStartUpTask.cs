using Nop.Core.Infrastructure;

namespace Nop.Plugin.Shipping.FixedOrByWeight.Data
{
    public class EfStartUpTask : IStartupTask
    {
        public void Execute()
        {
            // EF Core does not require database initializer configuration.
            // No action needed.
        }

        public int Order
        {
            get { return 0; }
        }
    }
}
