using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace GrupoCargo.GeneralEntid
{
    public class PlanAccion : BaseDTO
    {
         [DbField]
         [DataMember]
         public string IdPlanAccion {get; set;}
         
         [DbField]
         [DataMember]
         public string NombrePlanAccion {get; set;}
         
         [DbField]
         [DataMember]
         public string CreatedBy {get; set;}
         
         [DbField]
         [DataMember]
         public string CreatedDate { get; set; }
         
         [DbField]
         [DataMember]
         public string UpdatedBy { get; set; }
         
         [DbField]
         [DataMember]
         public string UpdatedDate { get; set; }
         
         [DbField]
         [DataMember]
         public string Estado { get; set; }
    }
}