using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class FILECAB : BaseDTO
    {
        [DbField]
        [DataMember]
        public string CODIGO { get; set; }

        [DbField]
        [DataMember]
        public string DELI_CUS { get; set; }
        
    }
}