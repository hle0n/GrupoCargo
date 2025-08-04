using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CboCiudad : BaseDTO
    {
        [DbField]
        [DataMember]
        public string IdCiudad { get; set; }

        [DbField]
        [DataMember]
        public string nombre { get; set; }


    }
}