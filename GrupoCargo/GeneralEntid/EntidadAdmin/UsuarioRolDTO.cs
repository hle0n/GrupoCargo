using System.Runtime.Serialization;
using System;
using System.Collections.Generic;

namespace GrupoCargo.GeneralEntid
{
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class UsuarioRolDTO : BaseDTO
    {
        public UsuarioRolDTO()
        {

        }

        [DbField]
        [DataMember]
        public int idUsuario { get; set; }
        [DbField]
        [DataMember]
        public int rolId { get; set; }
    }
}