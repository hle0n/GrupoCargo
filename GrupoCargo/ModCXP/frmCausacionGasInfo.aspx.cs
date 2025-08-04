using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;
using System.Data;
using System.Configuration;

namespace GrupoCargo.ModCXP
{
    public partial class frmCausacionGasInfo : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        string empresa = "";
        string ciudad = "";
       
        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            Page.Title = empresa;
            

            if (!IsPostBack)
            {
                string[] llaves = { "DOCUMENTO", "NUMERO_CPB" }; // RadgvFILE.MasterTableView.DataKeyNames;
                RadgvCausaGastoInfo.MasterTableView.DataKeyNames = llaves;
            }
        }

        public void RadgvCausaGastoInfo_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if (e.CommandName.Equals("Buscar"))
            {

                genraldat = new GeneralDAO();
                // var llaves = RadgvFILE.MasterTableView.DataKeyNames;

                Session["buscar"] = true;
                GridEditableItem item = e.Item as GridEditableItem;
                string llaveValor = "";
                string consulta = "";
                string consultaQ = "";
                string condicionQ = "";
                string condicion = "";

                var llaves = RadgvCausaGastoInfo.MasterTableView.DataKeyNames;

                string separ = "";
                string consulidCabeza = "";

                foreach (string i in llaves)
                {
                    llaveValor = item.GetDataKeyValue(i).ToString().Trim();
                    consulta += condicion + i + "='" + llaveValor + "'";
                    condicion = " AND ";
                    
                    consulidCabeza += separ + i + "=" + llaveValor;

                    separ = ",";
                    Session["idCabeza"] = consulidCabeza;

                    Session["CargarGrilla"] = true;
                    consultaQ += condicionQ + i + "='" + llaveValor + "'";
                    condicionQ = "&";
                    string querystring = consultaQ;
                    Session["DatakeyCabeza"] = "?" + consultaQ.ToString();
                }
                Session["ConsulWher"] = consulta;

                DataSet dt = new DataSet();
                dt = genraldat.ConsultGen("CAUGTCAB", "*", consulta, empresa);
                consulta = consulta.Replace(" AND ", ":");
                consulta = consulta.Replace("'", "");
                string[] parametros = consulta.Split(':');
                Session["DatosEXTERNOS"] = dt;

                Response.Redirect("~/ModCXP/frmCausacionGasto.aspx?EMPRESA=" + genraldat.EncriptarQurEmp(empresa) + "&WDOCUMENTO=" + parametros[0] + "&WNUMERO=" + parametros[1]);
            }
        }


        protected void RadgvCausaGastoInfo_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            IList<GeneralDTO> ConsultarIt = new List<GeneralDTO>();
            DataSet DS = new DataSet();
            genraldat = new GeneralDAO();
            DataTable dt = new DataTable();
            RadgvCausaGastoInfo.DataSource = genraldat.ConsultQuery ("SELECT DOCUMENTO, NUMERO_CPB, TERCERO, FECH_FAC, TPO_PAGO, FECH_VEN, NUMERO_FAC,CEN_COST, TASA,  RESPONSABL, OBSERVACIO, NO_ORDEN, FACT_USD, FECHA_CREA FROM CAUGTCAB where DOCUMENTO='p1' AND  CIUDAD=''", empresa);
        }




        protected void cboCIUDAD_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
           
            genraldat = new GeneralDAO();
            DataSet DS = new DataSet();
            DS = genraldat.ConsultQuery("SELECT TOP(10) CODIGO, DESCRIPC FROM CIUDAD WHERE PAIS = 'COL' AND  DESCRIPC LIKE '%" + e.Text + "%'", empresa);
            cboCIUDAD.DataSource = DS;
            cboCIUDAD.DataTextField = "DESCRIPC";
            cboCIUDAD.DataValueField = "CODIGO";
            cboCIUDAD.DataBind();
        }

        protected void cboCIUDAD_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ciudad = cboCIUDAD.SelectedValue.Trim();
            RadgvCausaGastoInfo.Rebind();
        }
    }
}