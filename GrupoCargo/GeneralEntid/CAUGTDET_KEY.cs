using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class CAUGTDET_KEY: BaseDTO
    {
        [DbField]
        [DataMember]
        public string DOCUMENTO { get; set; }

        [DbField]
        [DataMember]
        public string NUMERO_CPB { get; set; }     

        [DbField]
        [DataMember]
        public decimal NUM_ITEM { get; set; }
    }
}