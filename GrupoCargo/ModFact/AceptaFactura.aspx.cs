using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using GrupoCargo.GeneralEntid;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModFact
{
    public partial class AceptaFactura : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


            string EMPRESA = Convert.ToString(Request.QueryString["emp"].Replace("'", ""));
            string NUM_FAC = Convert.ToString(Request.QueryString["nf"].Replace("'", ""));
            string RECHAZO = Convert.ToString(Request.QueryString["rec"].Replace("'", ""));
            string DOCUMENTO = Convert.ToString(Request.QueryString["doc"].Replace("'", ""));



            GeneralDAO gedao = new GeneralDAO();
            GeneralDTO geto = new GeneralDTO();
            GeneralDTO gd = new GeneralDTO();

            IList<GeneralDTO> gdtupt = new List<GeneralDTO>();
            gd.parametro = "DOCUMENTO";
            gd.valor = DOCUMENTO;
            gd.tipo = DbType.String;
            gdtupt.Add(gd);

            gd = new GeneralDTO();
            gd.parametro = "NUM_FAC";
            gd.valor = NUM_FAC;
            gd.tipo = DbType.String;
            gdtupt.Add(gd);

            gd = new GeneralDTO();
            gd.parametro = "RECHAZO";
            gd.valor = RECHAZO;
            gd.tipo = DbType.String;
            gdtupt.Add(gd);

            gd = new GeneralDTO();
            gd.parametro = "EMPRESA";
            gd.valor = EMPRESA;
            gd.tipo = DbType.String;
            gdtupt.Add(gd);

            DataSet DS = new DataSet();
            gedao.InsGeneral(gdtupt, "Sp_Aceptar_Fact_Eletro");


                Response.Write("<script language='JavaScript'>alert('La Informacion Fue Enviada con Exito...!!!');</script>");



        }





    }
}