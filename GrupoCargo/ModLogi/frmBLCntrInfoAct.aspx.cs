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

namespace GrupoCargo.ModLogi
{
    public partial class frmBLCntrInfoAct : System.Web.UI.Page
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
                RdteFECHADE.SelectedDate = DateTime.Today.AddDays(-60);// DateTime.Parse( DateTime.Now.Month+DateTime.Now.Day-7+DateTime.Now.Year.ToString());
                RdteFECHASTA.SelectedDate = DateTime.Now;

                string[] llaves = { "TIPDOC", "NUMDOC", "BL_ORIG"}; // RadgvFILE.MasterTableView.DataKeyNames;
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

                var llaves = RadgvFILE.MasterTableView.DataKeyNames;

              
                string consulidCabeza = "";

                //foreach (string i in llaves)
                //{
                llaveValor = item.GetDataKeyValue(llaves[0]).ToString().Trim();
                consulta = "TIPDOC ='" + item.GetDataKeyValue(llaves[0]).ToString().Trim() + "' AND NUMDOC='" + item.GetDataKeyValue(llaves[1]).ToString().Trim() + "' AND BL_ORIG='" + item.GetDataKeyValue(llaves[2]).ToString().Trim()+"'";

                consulidCabeza = "TIPDOC ='" + item.GetDataKeyValue(llaves[0]).ToString().Trim() + "',NUMDOC='" + item.GetDataKeyValue(llaves[1]).ToString().Trim() + "',BL_ORIG='" + item.GetDataKeyValue(llaves[2]).ToString().Trim()+"'";


                Session["idCabeza"] = consulidCabeza;

                Session["CargarGrilla"] = true;
                consultaQ += "TIPDOC ='" + item.GetDataKeyValue(llaves[0]).ToString().Trim() + "'& NUMDOC='" + item.GetDataKeyValue(llaves[1]).ToString().Trim() + "'& BL_ORIG='" + item.GetDataKeyValue(llaves[2]).ToString().Trim()+"'";

                string querystring = consultaQ;
                Session["DatakeyCabeza"] = "?" + consultaQ.ToString();
                //}
                Session["ConsulWher"] = consulta;

                DataSet dt = new DataSet();
                dt = genraldat.ConsultGen("ENCANOV", "*", consulta, empresa);
                Session["DatosEXTERNOS"] = dt;

                Response.Redirect("~/ModLogi/frmMoviCntr.aspx?EMPRESA=" + empresa);
            }

            //else
            //{
            //    var llaves = RadgvFILE.MasterTableView.DataKeyNames;
            //    GridEditableItem item = e.Item as GridEditableItem;
            //    string llaveValor = item.GetDataKeyValue(llaves[3]).ToString().Trim();


            //    llaveValor = item.GetDataKeyValue(llaves[4]).ToString().Trim();
            //    Session["idCabeza"] = "INFO" + llaveValor;
            //    Response.Redirect("~/ModLogi/frmMoviCntr.aspx?EMPRESA=" + empresa);
            //}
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




            for (int i = 0; i < cboACTIVIDAD.Items.Count; i++)
            {
                if (cboACTIVIDAD.Items[i].Value == "FLC.ANULADO" && cboACTIVIDAD.Items[i].Checked == true)
                {
                    strestado = cboACTIVIDAD.Items[i].Value.ToString() + "=1";
                    cboACTIVIDAD.ClearCheckedItems();
                    cboACTIVIDAD.Items[i].Checked = true;
                    break;
                }
                else if (cboACTIVIDAD.Items[i].Checked == true)
                {
                    if (cboACTIVIDAD.Items[i].Text == "NO FACTURADO" && cboACTIVIDAD.Items[i].Checked == true)
                    {
                        strestado += cond + cboACTIVIDAD.Items[i].Value.ToString() + "=0";
                    }
                    else
                    {
                        strestado += cond + cboACTIVIDAD.Items[i].Value.ToString() + "=1";
                        cond = " OR ";
                    }
                }
            }

            string valorcontien = "";
            if (RtxtChkNoContieneAct.Checked == false)
            {
                valorcontien = "0";
            }
            else
            {
                valorcontien = "1";
            }

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "CODIGO";
            paramdto.valor = cboACTIVIDAD.SelectedValue.Trim();
            ConsultarIt.Add(paramdto);

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "CONTIENE";
            paramdto.valor = valorcontien;
            ConsultarIt.Add(paramdto);

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "CONTENEDOR";
            paramdto.valor = "";
            ConsultarIt.Add(paramdto);




            //DataTable DST = new DataTable();
            //DST = genraldat.ListarGeneral(ConsultarIt, "SP_INFO_FILEFECH", empresa);
            RadgvFILE.DataSource = genraldat.ListarGeneral(ConsultarIt, "SP_Info_ConsultContenedor", empresa);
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

        protected void cboACTIVIDAD_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtChkNoContieneAct.Checked = false;
            RadgvFILE.Rebind();
        }

        protected void cboACTIVIDAD_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataSet DS = new DataSet();
            genraldat = new GeneralDAO();
            DS = genraldat.ConsultGen("FILEFECH", " DISTINCT  CODIGO,UPPER(DESCRIP) AS DESCRIP ", "UPPER(DESCRIP) like'%" + e.Text + "%' ORDER BY CODIGO", empresa);
            cboACTIVIDAD.DataSource = DS;
            cboACTIVIDAD.DataTextField = "DESCRIP";
            cboACTIVIDAD.DataValueField = "CODIGO";
            cboACTIVIDAD.DataBind();
        }

        protected void Imbexcel_Click(object sender, ImageClickEventArgs e)
        {
            RadgvFILE.ExportSettings.Excel.Format = (GridExcelExportFormat)Enum.Parse(typeof(GridExcelExportFormat), "Xlsx");
            RadgvFILE.ExportSettings.IgnorePaging = true;
            RadgvFILE.ExportSettings.ExportOnlyData = true;
            RadgvFILE.ExportSettings.OpenInNewWindow = true;
            RadgvFILE.MasterTableView.ExportToExcel();
        }

        protected void RadgvFILE_ItemDataBound(object sender, GridItemEventArgs e)
        {

            //if (e.Item is GridDataItem)
            //{
            //    GridEditableItem item = e.Item as GridEditableItem;
            //    var llaves = RadgvFILE.MasterTableView.DataKeyNames;
            //    int NFECH_DEV = int.Parse(item.GetDataKeyValue(llaves[3]).ToString().Trim());
            //    if (NFECH_DEV == 0)
            //    {
            //        item.BackColor = System.Drawing.ColorTranslator.FromHtml("#F6CEEC");// System.Drawing.Color.Orange;
            //        item["btnBuscarDEMO"].BackColor = System.Drawing.Color.White;
            //        item["btnBuscarDEMO"].BackColor = System.Drawing.Color.White;
            //        item["btnBuscarBL"].BackColor = System.Drawing.Color.White;
            //    }
            //}
        }

        protected void RtxtChkNoContieneAct_CheckedChanged(object sender, EventArgs e)
        {
            RadgvFILE.Rebind();
        }
    }
}