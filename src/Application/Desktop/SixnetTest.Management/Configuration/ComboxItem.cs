// "Company © 2025. All rights reserved."

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SixnetTest.Management.Configuration
{
    /// <summary>
    /// ComboxItem
    /// </summary>
    public class ComboxItem
    {
        public string Name { get; set; }

        public string Value { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
