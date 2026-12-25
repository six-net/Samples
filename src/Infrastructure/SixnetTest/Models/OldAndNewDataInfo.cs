using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SixnetTest.Models
{
    public class OldAndNewDataInfo<T>
    {
        /// <summary>
        /// Gets or sets the old data
        /// </summary>
        public T Old { get; set; }

        /// <summary>
        /// Gets or sets the new data
        /// </summary>
        public T New { get; set; }
    }
}
