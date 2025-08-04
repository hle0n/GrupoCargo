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
    public partial class frmFileInfoAct : System.Web.UI.Page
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
                RdteFECHADE.SelectedDate = DateTime.Today.AddDays(-30);// DateTime.Parse( DateTime.Now.Month+DateTime.Now.Day-7+DateTime.Now.Year.ToString());
                RdteFECHASTA.SelectedDate = DateTime.Today.AddDays(+40);

                string[] llaves = { "DOCUMEN", "NUMERO", "VALIDA" }; // RadgvFILE.MasterTableView.DataKeyNames;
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
                    if (i != "VALIDA")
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
                }
                Session["ConsulWher"] = consulta;

                DataSet dt = new DataSet();
                dt = genraldat.ConsultGen("FILECAB", "*", consulta, empresa);
                Session["DatosEXTERNOS"] = dt;

                //Response.Redirect("~/ModDocu/frmFILE.aspx?EMPRESA=" + empresa);

                //Response.Redirect("~/ModDocu/frmFILEKeyLog.aspx?EMPRESA=" + genraldat.EncriptarQurEmp(empresa));


                var llaves1 = RadgvFILE.MasterTableView.DataKeyNames;
                 item = e.Item as GridEditableItem;
                string llaveValor1 = item.GetDataKeyValue(llaves[1]).ToString().Trim();
                string idcntr = "NUMERO=" + item.GetDataKeyValue(llaves[1]).ToString().Trim();


                string QueryStringparam = "";
                string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
                QueryStringparam = qsempresa + "&" + idcntr;





                RadWindow1.NavigateUrl = "~/ModDocu/frmEditarOperYAnexarDocs.aspx?" + QueryStringparam;
                string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);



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

            //string strestado = "";
            //string cond = "";




            //for (int i = 0; i < cboACTIVIDAD.Items.Count; i++)
            //{
            //    if (cboACTIVIDAD.Items[i].Value == "FLC.ANULADO" && cboACTIVIDAD.Items[i].Checked == true)
            //    {
            //        strestado = cboACTIVIDAD.Items[i].Value.ToString() + "=1";
            //        cboACTIVIDAD.ClearCheckedItems();
            //        cboACTIVIDAD.Items[i].Checked = true;
            //        break;
            //    }
            //    else if (cboACTIVIDAD.Items[i].Checked == true)
            //    {
            //        if (cboACTIVIDAD.Items[i].Text == "NO FACTURADO" && cboACTIVIDAD.Items[i].Checked == true)
            //        {
            //            strestado += cond + cboACTIVIDAD.Items[i].Value.ToString() + "=0";
            //        }
            //        else
            //        {
            //            strestado += cond + cboACTIVIDAD.Items[i].Value.ToString() + "=1";
            //            cond = " OR ";
            //        }
            //    }
            //}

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

            //DataTable DST = new DataTable();
            //DST= genraldat.ListarGeneral(ConsultarIt, "SP_INFO_FILEFECH", empresa);
            RadgvFILE.DataSource = genraldat.ListarGeneral(ConsultarIt, "SP_INFO_FILEFECH", empresa);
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
            //DS = genraldat.ConsultGen("FILEFECH", " DISTINCT  CODIGO,UPPER(DESCRIP) AS DESCRIP ", "UPPER(DESCRIP) like'%" + e.Text + "%' ORDER BY CODIGO", empresa);
            DS = genraldat.ConsultGen("FECHAS_ULS", " DISTINCT  CODIGO,UPPER(NOMBRE) AS DESCRIP ", "CODIGO > '3' AND UPPER(NOMBRE) like'%" + e.Text + "%' ORDER BY CODIGO", empresa);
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



        protected void RtxtChkNoContieneAct_CheckedChanged(object sender, EventArgs e)
        {
            RadgvFILE.Rebind();
        }

        protected void RadgvFILE_ItemDataBound(object sender, GridItemEventArgs e)
        {

            var llaves = RadgvFILE.MasterTableView.DataKeyNames;


            if (e.Item is GridDataItem)
            {
                GridEditableItem item = e.Item as GridEditableItem;
                DateTime real = DateTime.Parse(item["Fecha_Actividad"].Text);
                DateTime ATA = DateTime.Parse(item["ATA"].Text);
                string VALIDA = item.GetDataKeyValue("VALIDA").ToString().Trim();

                if (VALIDA == "1")
                {
                    item.BackColor = System.Drawing.ColorTranslator.FromHtml("#01DF3A");// System.Drawing.Color.Orange;
                    item["btnBuscar"].BackColor = System.Drawing.Color.White;
                }

                if (real.Year.ToString() == "1900")
                {
                    item["Fecha_Actividad"].Text = "";
                    item["Fecha_Actividad"].BackColor = System.Drawing.ColorTranslator.FromHtml("#F8E0F7");
                }

                if (ATA.Year.ToString() == "1900")
                {
                    item["ATA"].Text = "";
                    item["ATA"].BackColor = System.Drawing.ColorTranslator.FromHtml("#F8E0F7");
                }


            }
        }
    }
}