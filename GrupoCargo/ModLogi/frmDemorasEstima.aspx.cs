using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;
using System.Configuration;
using System.Data;

namespace GrupoCargo.ModLogi
{
    public partial class frmDemorasEstima : System.Web.UI.Page
    {

        string empresa = "";
        private GeneralDAO genraldat;
        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();            
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));                       
            string val = ConfigurationManager.AppSettings[empresa];
            //ClientScript.RegisterStartupScript(GetType(), "DefinirAncho", "anchoColumnas();", true);
            panelcabezagen.Style.Add("background-color", val);
            Page.Title = empresa;
                     

            if (!IsPostBack)
            {
                RdteFECHADE.SelectedDate = DateTime.Today.AddDays(-60);// DateTime.Parse( DateTime.Now.Month+DateTime.Now.Day-7+DateTime.Now.Year.ToString());
                RdteFECHASTA.SelectedDate = DateTime.Now;

                string[] llaves = { "IDEN", "BL_HIJO", "Dias_Mora" }; // RadgvFILE.MasterTableView.DataKeyNames;
                RadgvDemoEstima.MasterTableView.DataKeyNames = llaves;
                foreach (RadComboBoxItem it in cboColumnas.Items)
                {
                    it.Checked = true;
                }
            }
        }

        protected void RadgvDemoEstima_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

            IList<GeneralDTO> ConsultarIt = new List<GeneralDTO>();
            DataSet DS = new DataSet();
            GeneralDTO paramdto = new GeneralDTO();
            genraldat = new GeneralDAO();
            DataTable dt = new DataTable();


            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "FECHA_DE";

            if (string.IsNullOrEmpty(RdteFECHADE.SelectedDate.ToString()))
            {
                DateTime fechad = DateTime.Parse("1900-01-01");
                paramdto.valor = "";// fechad.ToString("MM-dd-yyyy");
            }
            else
            {
                paramdto.valor = RdteFECHADE.SelectedDate.Value.ToString("MM-dd-yyyy");
            }

            ConsultarIt.Add(paramdto);

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "FECHA_HASTA";
            if (string.IsNullOrEmpty(RdteFECHASTA.SelectedDate.ToString()))
            {
                DateTime fechah = DateTime.Now;
                paramdto.valor = "";// fechah.ToString("MM-dd-yyyy");
            }
            else
            {
                paramdto.valor = RdteFECHASTA.SelectedDate.Value.ToString("MM-dd-yyyy");
            }

            ConsultarIt.Add(paramdto);

            if (ChkTodo.Checked)
            {

                paramdto = new GeneralDTO();
                paramdto.tipo = DbType.String;
                paramdto.parametro = "Motras_Todo";
                paramdto.valor = "1";
                ConsultarIt.Add(paramdto);
            }
            else
            {
                paramdto = new GeneralDTO();
                paramdto.tipo = DbType.String;
                paramdto.parametro = "Motras_Todo";
                paramdto.valor = "0";
                ConsultarIt.Add(paramdto);

            }
            RadgvDemoEstima.DataSource = genraldat.ListarGeneral(ConsultarIt, "SP_Info_ConsultContenedor", empresa);
        }

        protected void RadgvDemoEstima_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if (e.CommandName.Equals("Mocntr"))
            {

                var llaves = RadgvDemoEstima.MasterTableView.DataKeyNames;
                GridEditableItem item = e.Item as GridEditableItem;
                string llaveValor = item.GetDataKeyValue(llaves[0]).ToString().Trim();
                string idcntr = "IDEN='" + item.GetDataKeyValue(llaves[0]).ToString().Trim() + "'";

                string QueryStringparam = "";
                string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
                QueryStringparam = qsempresa + "&" + idcntr;


                RadWindow1.NavigateUrl = "~/ModLogi/frmMoviCntr.aspx?" + QueryStringparam;


                string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }

            if (e.CommandName.Equals("Demoras"))
            {
                var llaves = RadgvDemoEstima.MasterTableView.DataKeyNames;
                GridEditableItem item = e.Item as GridEditableItem;
                string llaveValor = item.GetDataKeyValue(llaves[1]).ToString().Trim();
                string idcntr = "BL_HIJO=" + item.GetDataKeyValue(llaves[1]).ToString().Trim();


                string QueryStringparam = "";
                string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
                QueryStringparam = qsempresa + "&" + idcntr;


                RadWindow1.NavigateUrl = "~/ModLogi/frmDemoras.aspx?" + QueryStringparam;
                string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {

            //string  QueryStringparam="";
            // string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
            // string ruta = urlserver + "/ModLogi/frmMovi.aspx" + QueryStringparam;
            // string myScript = @"<script type='text/javascript'>
            //          function ShowExisting1()
            //          {
            //            window.radopen(""" + ruta + @""", 'RadWindow1', 1300, 930); 
            //          }
            //       </script>";
            // Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting1", myScript);
        }

        protected void Imbexcel_Click(object sender, ImageClickEventArgs e)
        {
            RadgvDemoEstima.ExportSettings.Excel.Format = (GridExcelExportFormat)Enum.Parse(typeof(GridExcelExportFormat), "Xlsx");
            RadgvDemoEstima.ExportSettings.IgnorePaging = true;
            RadgvDemoEstima.ExportSettings.ExportOnlyData = true;
            RadgvDemoEstima.ExportSettings.OpenInNewWindow = true;
            RadgvDemoEstima.MasterTableView.ExportToExcel();
        }

        protected void RadgvDemoEstima_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridEditableItem item = e.Item as GridEditableItem;
                var llaves = RadgvDemoEstima.MasterTableView.DataKeyNames;
                int Dias_Mora = int.Parse(item.GetDataKeyValue(llaves[2]).ToString().Trim());
                if (Dias_Mora > 0)
                {
                    item.BackColor = System.Drawing.ColorTranslator.FromHtml("#F6CEEC");// System.Drawing.Color.Orange
                    item["btnDemoras"].BackColor = System.Drawing.Color.White;
                    item["btnMocntr"].BackColor = System.Drawing.Color.White;
                }
            }
        }

        protected void ChkTodo_CheckedChanged(object sender, EventArgs e)
        {
            RdteFECHADE.Visible = true;
            RdteFECHASTA.Visible = true;
            LblFechaHasta.Visible = true;
            LblFechaHasta.Visible = true;
            RadgvDemoEstima.Rebind();
        }

        protected void RdteFECHASTA_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            RadgvDemoEstima.Rebind();
        }

        protected void RdteFECHADE_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            RadgvDemoEstima.Rebind();
        }

        protected void RtxtChkNoContieneAct_CheckedChanged(object sender, EventArgs e)
        {
            RadgvDemoEstima.Rebind();
        }

        protected void cboColumnas_ItemChecked(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            int numitems = cboColumnas.CheckedItems.Count;
            if (numitems != 0)
            {
                string[] cadena = new string[numitems];
                string cadenaevaluar, cadenaevaluar2;

                for (int i = 0; i < numitems; i++)
                {
                    cadena[i] = cboColumnas.CheckedItems[i].Text;
                }

                for (int i = 0; i < cadena.Length; i++)
                {
                    cadenaevaluar = cadena[i].Trim(' ');
                    foreach (GridColumn col in RadgvDemoEstima.Columns)
                    {
                        if (cadenaevaluar == col.HeaderText || col.HeaderText== "Dem" || col.HeaderText == "Cnt")
                        {
                            col.Visible = true;
                            break;
                        }                       
                    }
                }
                foreach (GridColumn col in RadgvDemoEstima.Columns)
                {
                    if (col.HeaderText == "Dem" || col.HeaderText == "Cnt")
                    {
                        col.Visible = true;
                    }
                    else
                    {
                        int aux = 0;
                        for (int i = 0; i < cadena.Length; i++)
                        {
                            cadenaevaluar2 = cadena[i].Trim(' ');
                            if (col.HeaderText == cadenaevaluar2)
                            {
                                aux = aux + 1;
                            }
                            if (aux == 0)
                            {
                                col.Visible = false;
                            }
                            else
                            {
                                col.Visible = true;
                            }
                        }
                    }
                }
                RadgvDemoEstima.Rebind();
            }
            else
            {
                foreach (GridColumn col in RadgvDemoEstima.Columns)
                {
                    col.Visible = false;
                }
                RadgvDemoEstima.Rebind();
            }

        }

        protected void cboColumnas_CheckAllCheck(object sender, RadComboBoxCheckAllCheckEventArgs e)
        {
            string text = e.CheckAllChecked.ToString();
            RadComboBoxItem item = cboColumnas.SelectedItem;
            string text2 = e.CheckAllChecked.ToString();

        }
    }
}