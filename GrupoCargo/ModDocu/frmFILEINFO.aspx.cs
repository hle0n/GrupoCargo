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

namespace GrupoCargo.ModDocu
{

    public partial class frmFILEINFO : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            Page.Title = empresa;

            if (!IsPostBack)
            {
                RdteFECHADE.SelectedDate = DateTime.Today.AddDays(-7);// DateTime.Parse( DateTime.Now.Month+DateTime.Now.Day-7+DateTime.Now.Year.ToString());
                RdteFECHASTA.SelectedDate = DateTime.Now.AddDays(+1);
                habilitarItems();

                string[] llaves = { "DOCUMEN", "NUMERO" }; // RadgvFILE.MasterTableView.DataKeyNames;
                RadgvFILE.MasterTableView.DataKeyNames = llaves;
            }
        }

        public void RadgvFILE_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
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


                var llaves = RadgvFILE.MasterTableView.DataKeyNames;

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
                dt = genraldat.ConsultGen("FILECAB", "*", consulta, empresa);
                Session["DatosEXTERNOS"] = dt;

                //Response.Redirect("~/ModDocu/frmFILE_.aspx?EMPRESA=" + genraldat.EncriptarQurEmp(empresa));

                var llaves1 = RadgvFILE.MasterTableView.DataKeyNames;
                item = e.Item as GridEditableItem;
                string llaveValor1 = item.GetDataKeyValue(llaves[1]).ToString().Trim();
                string idcntr = "NUMERO=" + item.GetDataKeyValue(llaves[1]).ToString().Trim();


                string QueryStringparam = "";
                string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
                QueryStringparam = qsempresa + "&" + idcntr;

                //RadWindow1.NavigateUrl = "~/ModDocu/frmFILEKeyLog.aspx?" + QueryStringparam;
                RadWindow1.NavigateUrl = "~/ModDocu/frmFILE_.aspx?" + QueryStringparam;
                string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }
        }

        protected void habilitarItems()
        {
            for(int i = 0; i < cboESTADO.Items.Count; i++)
            {
                if(cboESTADO.Items[i].Text == "ANULADO")
                {
                    cboESTADO.Items[i].Checked = false;
                }
                else
                {
                    cboESTADO.Items[i].Checked = true;
                }
            }
        }
        protected void RadgvFILE_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {

            IList<GeneralDTO> ConsultarIt = new List<GeneralDTO>();

            DataSet DS = new DataSet();
            GeneralDTO paramdto = new GeneralDTO();
            genraldat = new GeneralDAO();
            DataTable dt = new DataTable();

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "FECHA_DE";
            paramdto.valor = RdteFECHADE.SelectedDate.Value.ToString("MM-dd-yyyy");
            ConsultarIt.Add(paramdto);

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "FECHA_HASTA";
            paramdto.valor = RdteFECHASTA.SelectedDate.Value.ToString("MM-dd-yyyy");
            ConsultarIt.Add(paramdto);

            string strestado = "";
            string cond = "";

            for (int i = 0; i < cboESTADO.Items.Count; i++)
            {
                if (cboESTADO.Items[i].Value == "FLC.ANULADO" && cboESTADO.Items[i].Checked == true)
                {
                    strestado = cboESTADO.Items[i].Value.ToString() + "=1";
                    cboESTADO.ClearCheckedItems();
                    cboESTADO.Items[i].Checked = true;
                    break;
                }
                else if (cboESTADO.Items[i].Checked == true)
                {
                    if (cboESTADO.Items[i].Text == "NO FACTURADO" && cboESTADO.Items[i].Checked == true)
                    {
                        strestado += cond + cboESTADO.Items[i].Value.ToString() + "=0";
                    }
                    else
                    {
                        cond = " OR ";
                        strestado += cond + cboESTADO.Items[i].Value.ToString() + "=1";                        
                    }
                }
            }
            //Quita el OR inicial
            if (!strestado.Equals(""))
            {
                if (strestado.Substring(1, 2).Contains("OR"))
                    strestado = strestado.Remove(1, 3);
            }

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "ESTADO";
            paramdto.valor = strestado;
            ConsultarIt.Add(paramdto);

            RadgvFILE.DataSource = genraldat.ListarGeneral(ConsultarIt, "SP_INFO_FILE", empresa);
            //DS = genraldat.ConsultGen("FILECAB", "TOP(10) CODIGO, NUMERO, DATE_CRT, COD_CUST,'' AS TIPO, PORT_ORIG, PORT_DEST, '' AS VALOR" , "ULS");
            //RadgvFILE.MasterTableView.DataSource = dt;
         
         
        }

        protected void RdteFECHADE_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            RadgvFILE.Rebind();
        }

        protected void RdteFECHASTA_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            RadgvFILE.Rebind();
        }

        protected void cboESTADO_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RadgvFILE.Rebind();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            //RadgvFILE.MasterTableView.GetColumn("DOCUMEN").Visible = false;
            //RadgvFILE.DataBind();
        }
        protected void Imbexcel_Click(object sender, ImageClickEventArgs e)
        {
            RadgvFILE.ExportSettings.Excel.Format = (GridExcelExportFormat)Enum.Parse(typeof(GridExcelExportFormat), "Xlsx");
            RadgvFILE.ExportSettings.IgnorePaging = true;
            RadgvFILE.ExportSettings.ExportOnlyData = true;
            RadgvFILE.ExportSettings.OpenInNewWindow = true;
            RadgvFILE.MasterTableView.ExportToExcel();
        }

    }
}