using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Data;
 
namespace GrupoCargo.GeneralEntid
{
    /// <summary>
    /// Represents a CIUDAD.
    /// NOTE: This class is generated from a T4 template - you should not modify it manually.
    /// </summary>
    public class CIUDAD : BaseDTO
    {
        [DbField]
        [DataMember]
        public string CODIGO { get; set; } 

        [DbField]
        [DataMember]
        public string DESCRIPC { get; set; }

        [DbField]
        [DataMember]
        public decimal EXC_IVA { get; set; }
 
		 [DbField]
		[DataMember]
        public decimal EXC_RET { get; set; }
 
		 [DbField]
		[DataMember]
        public decimal EXC_OTROS { get; set; }
 
		 [DbField]
		[DataMember]
        public decimal EXC_ICA { get; set; }
 
		 [DbField]
		[DataMember]
        public string PAIS { get; set; }

        [DbField]
        [DataMember]
        public int BLOQUEAR { get; set; }
    }
}      
