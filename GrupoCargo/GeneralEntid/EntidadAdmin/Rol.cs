using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Data;
 
namespace GrupoCargo.GeneralEntid
{
    /// <summary>
    /// Represents a Rol.
    /// NOTE: This class is generated from a T4 template - you should not modify it manually.
    /// </summary>
    public class Rol : BaseDTO
    {
        [DbField]
        [DataMember]
        public int idRol { get; set; }
 
		[DbField]
		[DataMember]
        public string nombre { get; set; }
 
		[DbField]
		[DataMember]
        public bool soloConsulta { get; set; }
        [DbField]
        [DataMember]
        public string persmisos { get; set; }
        [DbField]
		[DataMember]
        public string createdBy { get; set; }
 
		[DbField]
		[DataMember]
        public DateTime createdDate { get; set; }
 
		[DbField]
		[DataMember]
        public string updatedBy { get; set; }
 
		[DbField]
		[DataMember]
        public DateTime? updatedDate { get; set; }
    }
}      
