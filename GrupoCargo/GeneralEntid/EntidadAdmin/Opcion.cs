using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Data;
 
namespace GrupoCargo.GeneralEntid
{
    /// <summary>
    /// Represents a Opcion.
    /// NOTE: This class is generated from a T4 template - you should not modify it manually.
    /// </summary>
    public class Opcion : BaseDTO
    {
        [DbField]
        [DataMember]
        public int IdOpcion { get; set; }
 
		[DbField]
		[DataMember]
        public string NombreOpcion { get; set; }
 
		[DbField]
		[DataMember]
        public string URL { get; set; }
 
		[DbField]
		[DataMember]
        public int Orden { get; set; }
 
		[DbField]
		[DataMember]
        public string Descripcion { get; set; }
 
		[DbField]
		[DataMember]
        public int? IdOpcionPadre { get; set; }
 
		[DbField]
		[DataMember]
        public bool? Activa { get; set; }
 
		[DbField]
		[DataMember]
        public string URLImagen { get; set; }
 
		[DbField]
		[DataMember]
        public string CreatedBy { get; set; }
 
		[DbField]
		[DataMember]
        public DateTime? CreatedDate { get; set; }
 
		[DbField]
		[DataMember]
        public string UpdatedBy { get; set; }
 
		[DbField]
		[DataMember]
        public DateTime? UpdatedDate { get; set; }
    }
}      
