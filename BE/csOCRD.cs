using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class csOCRD
    {
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string CardType { get; set; }
        public string FederalTaxID { get; set; }
        public int? GroupCode { get; set; }

        public List<csCRD1> BPAddresses = new List<csCRD1>();

        public List<csOCPR> ContactEmployees = new List<csOCPR>();
    }

}
