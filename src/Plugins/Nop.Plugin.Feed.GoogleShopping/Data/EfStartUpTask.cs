using Nop.Core.Infrastructure;

namespace Nop.Plugin.Feed.GoogleShopping.Data
{
    public class EfStartUpTask : IStartupTask
    {
        public void Execute()
        {
            //EF6 initializer not needed in EF Core
        }

        public int Order
        {
            //ensure that this task is run first 
            get { return 0; }
        }
    }
}
