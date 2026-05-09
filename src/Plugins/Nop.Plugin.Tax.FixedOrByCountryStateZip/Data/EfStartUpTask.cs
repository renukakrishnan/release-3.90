using Nop.Core.Infrastructure;

namespace Nop.Plugin.Tax.FixedOrByCountryStateZip.Data
{
    public class EfStartUpTask : IStartupTask
    {
        public void Execute()
        {
            //EF6 initializer not needed in EF Core
        }

        public int Order
        {
            get { return 0; }
        }
    }
}
