using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    using System;

    public class NullOperations
    {
        public void PerformNullChecks()
        {
            // Declare a string variable and assign null
            string username = null;

            // Check using Ternary Operator
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Check using Null-Coalescing Operator (??)
            Console.WriteLine(username ?? "Username is not available (using ??)");

            // Use Null-Coalescing Assignment Operator (??=)
            username ??= "DefaultUser";

            // Print updated value
            Console.WriteLine("Updated Username: " + username);
        }
    }

}
