using System.Runtime.Serialization;
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class PersonaUsuario : BaseDTO
    {
        public PersonaUsuario()
        {
           
        }
        [DbField]
        [DataMember]
        public int idTipoIdentificacion { get; set; }
        [DbField]
        [DataMember]
        public string numeroIdentificacion { get; set; }
        [DbField]
        [DataMember]
        public string nombresPersona { get; set; }
        [DbField]
        [DataMember]
        public string apellidosPersona { get; set; }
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
        public int idUsuario { get; set; }
        [DbField]
        [DataMember]
        public string usuario { get; set; }
        [DbField]
        [DataMember]
        public string contrasena { get; set; }
        [DbField]
        [DataMember]
        public string estado { get; set; }
        [DbField]
        [DataMember]
        public IList<RolDTO> roles { get; set; }
        [DbField]
        [DataMember]
        public DateTime createdDate { get; set; }
        [DbField]
        [DataMember]
        public string createdBy { get; set; }
        [DbField]
        [DataMember]
        public string Cod_Ciudad { get; set; }

        [DbField]
        [DataMember]
        public bool Act_Contrasena { get; set; }

        [DbField]
        [DataMember]
        public string Empresa { get; set; }

        [DbField]
        [DataMember]
        public string rol { get; set; }

    }
}      
