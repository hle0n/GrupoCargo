using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class VALIDA_ACTIVIDADES : BaseDTO
    {

        [DbField]
        [DataMember]
        public bool Validado { get; set; }

        [DbField]
        [DataMember]
        public string Mensaje { get; set; }
    }
}