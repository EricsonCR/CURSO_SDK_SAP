using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class csCRD1
    {
        public string AddressName { get; set; }
        public string AddressName2 { get; set; }
        public string Street { get; set; }
        public string Block { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public string County { get; set; }
        public string Country { get; set; }
        public string AddressType { get; set; }
        //Campos para actualización
        public string BPCode { get; set; }
        public int? RowNum { get; set; }
    }

}
