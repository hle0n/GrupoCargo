using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class ITEM_CAB : BaseDTO
    {
        [DbField]
        [DataMember]
        public string CIT { get; set; }

        [DbField]
        [DataMember]
        public string DSC { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_R { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_I { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_P { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_C { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_L { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_R_S { get; set; }

        [DbField]
        [DataMember]
        public string CUENTA_C_S { get; set; }

    }
}