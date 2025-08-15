using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class csOJDT
    {
        public int? JdtNum { get; set; }
        public string ReferenceDate { get; set; }
        public string TaxDate { get; set; }
        public string DueDate { get; set; }
        public string Memo { get; set; }

        public List<csJDT1> JournalEntryLines = new List<csJDT1>();
    }

}
