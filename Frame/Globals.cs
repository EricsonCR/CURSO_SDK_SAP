using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frame
{
    public class Globals
    {
        public static void Release(object obj)
        {
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
        }
        public static DateTime GetFecha(string sFecha)
        {
            DateTime dt = DateTime.Parse(sFecha.Substring(6, 2) + "/" + sFecha.Substring(4, 2) + "/" + sFecha.Substring(0, 4));
            return dt;
        }
    }
}
