using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Data;
 
namespace GrupoCargo.GeneralEntid
{
    /// <summary>
    /// Represents a Persona.
    /// NOTE: This class is generated from a T4 template - you should not modify it manually.
    /// </summary>
    public class Persona : BaseDTO
    {
		[DbField]
		[DataMember]
        public int idTipoIdentificacion { get; set; }
 
		[DbField]
		[DataMember]
        public string numeroIdentificacion { get; set; }
 
		[DbField]
		[DataMember]
        public string primerNombre { get; set; }
 
		[DbField]
		[DataMember]
        public string segundoNombre { get; set; }
 
		[DbField]
		[DataMember]
        public string primerApellido { get; set; }
 
		[DbField]
		[DataMember]
        public string segundoApellido { get; set; }
 
		[DbField]
		[DataMember]
        public DateTime fechaNacimiento { get; set; }
 
		[DbField]
		[DataMember]
        public string celular { get; set; }
 
		[DbField]
		[DataMember]
        public string telefonoFijo { get; set; }
 
		[DbField]
		[DataMember]
        public string correo { get; set; }
 
		[DbField]
		[DataMember]
        public DateTime createdDate { get; set; }
 
		[DbField]
		[DataMember]
        public string createdBy { get; set; }
 
		[DbField]
		[DataMember]
        public DateTime? updatedDate { get; set; }
 
		[DbField]
		[DataMember]
        public string updatedBy { get; set; }

        [DbField]
        [DataMember]
        public string codciudad { get; set; }

    }
}      
