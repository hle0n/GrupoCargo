using System.Runtime.Serialization; 
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class UsuarioDTO : BaseDTO
    {
        public UsuarioDTO()
        {
           
        }

        [DbField]
        [DataMember]
        public int idUsuario { get; set; }
        [DbField]
        [DataMember]
        public int idTipoIdentificacion { get; set; }
        [DbField]
        [DataMember]
        public string numeroIdentificacion { get; set; }
        [DbField]
        [DataMember]
        public string usuario { get; set; }
        [DbField]
        [DataMember]
        public string contrasena { get; set; }
        [DbField]
        [DataMember]

        public string contrasenacorreo { get; set; }
        [DbField]
        [DataMember]
        public string correo { get; set; }
        [DbField]
        [DataMember]
        public string usuarioCorreo { get; set; }
        [DbField]
        [DataMember]
        public string estado { get; set; }
        [DbField]
        [DataMember]
        public int intentos { get; set; }
        [DbField]
        [DataMember]
        public string cod_ciudad { get; set; }

        [DbField]
        [DataMember]
        public bool Act_Contrasena { get; set; }

        [DbField]
        [DataMember]
        public IList<RolDTO> roles { get; set; }
        [DbField]
        [DataMember]
        public string createdBy { get; set; }
        [DbField]
        [DataMember]
        public DateTime? createdDate { get; set; }
        [DbField]
        [DataMember]
        public string updatedBy { get; set; }
        [DbField]
        [DataMember]
        public DateTime? updatedDate { get; set; }
        [DbField]
        [DataMember]
        public string Empresa { get; set; }




    }
}