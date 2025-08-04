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

namespace GrupoCargo.ModFact
{
    public partial class frmInfoExogena : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        string empresa = "";
        string valAdd = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            Page.Title = empresa;

            if (!IsPostBack)
            {
                cboEmpresa.SelectedValue = empresa;
                cboEmpresa.Text = empresa;
            }


        }

        protected void RadgvInfoExo_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

            if (IsPostBack)
            {
                //consultainfo();
            }
        }



        void consultainfo()
        {
            IList<GeneralDTO> ConsultarIt = new List<GeneralDTO>();

            DataSet DS = new DataSet();
            GeneralDTO paramdto = new GeneralDTO();
            genraldat = new GeneralDAO();
            DataTable dt = new DataTable();


            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "Movimiento";
            paramdto.valor = cboMovimiento.SelectedValue.ToString();
            ConsultarIt.Add(paramdto);

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "Tipo";
            paramdto.valor = cbotipoConsult.SelectedValue.ToString();
            ConsultarIt.Add(paramdto);


            if (RnTxtConcepto.Text.Trim() == "")
            {
                RnTxtConcepto.Text = "0";
            }
            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "Formato";
            paramdto.valor = RnTxtConcepto.Text;
            ConsultarIt.Add(paramdto);


            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "Cuentas";
            paramdto.valor = RtxtCuentas.Text;
            ConsultarIt.Add(paramdto);

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "SinCuentas";
            paramdto.valor = RtxtCuentasEXT.Text;
            ConsultarIt.Add(paramdto);


            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "Cta_Iva";
            paramdto.valor = RNIva.Text;
            ConsultarIt.Add(paramdto);


            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "Cta_RetIva";
            paramdto.valor = RnReteIva.Text;
            ConsultarIt.Add(paramdto);


            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.String;
            paramdto.parametro = "Cta_Retencion";
            paramdto.valor = RNRetención.Text;
            ConsultarIt.Add(paramdto);

            if (RNtxtCuantiaMinima.Text.Trim() == "")
            {
                RNtxtCuantiaMinima.Text = "0";
            }

            paramdto = new GeneralDTO();
            paramdto.tipo = DbType.Decimal;
            paramdto.parametro = "CuantiaMinima";
            paramdto.valor = RNtxtCuantiaMinima.Text;
            ConsultarIt.Add(paramdto);


            DataTable dsmed = new DataTable();
            dsmed = genraldat.ListarGeneral(ConsultarIt, "Medios_dian", cboEmpresa.SelectedValue.ToString().Trim());

            if (dsmed.Rows.Count > 0 && cbotipoConsult.SelectedValue != "")
            {
                RadgvInfoExo.DataSource = genraldat.ListarGeneral(ConsultarIt, "Medios_dian", cboEmpresa.SelectedValue.ToString().Trim());
                RadgvInfoExo.DataBind();
            }
            else
            {
                RadgvInfoExo.DataSource = null;
            }
        }

        protected void Imbexcel_Click(object sender, ImageClickEventArgs e)
        {
            RgvCausaUltimo.ExportSettings.Excel.Format = (GridExcelExportFormat)Enum.Parse(typeof(GridExcelExportFormat), "Xlsx");
            RgvCausaUltimo.ExportSettings.IgnorePaging = true;
            RgvCausaUltimo.ExportSettings.ExportOnlyData = true;
            RgvCausaUltimo.ExportSettings.OpenInNewWindow = true;
            RgvCausaUltimo.MasterTableView.ExportToExcel();
        }

        protected void cboEmpresa_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataSet DS = new DataSet();
            DS = genraldat.ConsultGen("EMPRESA", " TOP(15) NOMBRE", " NOMBRE LIKE '%" + e.Text + "%' AND ACTIVA='A'", "ULS");
            cboEmpresa.DataSource = DS;
            cboEmpresa.DataTextField = "NOMBRE";
            cboEmpresa.DataValueField = "NOMBRE";
            cboEmpresa.DataBind();
        }

        protected void cbotipoConsult_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataSet DS = new DataSet();
            DS = genraldat.ConsultGen("Formato_Dian", "Codigo,Descripcion", " Descripcion LIKE '%" + e.Text + "%'", "ULS");
            cbotipoConsult.DataSource = DS;
            cbotipoConsult.DataTextField = "Descripcion";
            cbotipoConsult.DataValueField = "Codigo";
            cbotipoConsult.DataBind();
        }

        protected void btnconsultar_Click(object sender, ImageButtonClickEventArgs e)
        {
            consultainfo();
        }


        protected void IBtnAgregaInfo_Click(object sender, ImageClickEventArgs e)
        {
            valAdd = "1";
            RgvCausaUltimo.Rebind();
        }


        protected void RgvCausaUltimo_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            DataTable myDataTable;
            if (Session["DataSource"] != null)
            {
                myDataTable = (DataTable)Session["DataSource"];

                RgvCausaUltimo.DataSource = myDataTable;

            }
            //else
            //{
            //myDataTable = new DataTable();
            //myDataTable = RgvCausaUltimo.MasterTableView.Items();
            //Session["DataSource"] = myDataTable;
            //RgvCausaUltimo.DataSource = myDataTable;
            //}


            if (valAdd == "1")
            {
                DataTable dt = new DataTable();
                dt.BeginLoadData();
                dt.Columns.Add("ITEM");
                foreach (GridTableView.PersistableColumnSetting coli in RadgvInfoExo.MasterTableView.ColumnSettings)
                {

                    if (coli.UniqueName != "ExpandColumn" && coli.UniqueName != "RowIndicator")
                    {
                        dt.Columns.Add(coli.UniqueName);
                    }

                }

                //    dt.Columns.Add("ITEM");
                //dt.Columns.Add("NUM_FILE");
                //dt.Columns.Add("Kg");
                //dt.Columns.Add("Kg/");
                //dt.Columns.Add("M³");
                //dt.Columns.Add("OPERACION");
                //dt.Columns.Add("PORCENTAJE%");
                //dt.Columns.Add("VALOR");
                //dt.Columns.Add("GASTOS");

                int ITEM = 0;

                foreach (GridDataItem row in RgvCausaUltimo.Items)
                {

                    string[] datos = new string[RadgvInfoExo.MasterTableView.ColumnSettings.Count];
                    int countcolum = 0;
                    foreach (DataColumn coli in RadgvInfoExo.Columns)
                    {
                        datos[countcolum] = row[coli.ColumnName].Text;
                        countcolum += 1;
                    }

                    //ITEM += 1;
                    //string[] datos = { ITEM.ToString(), row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), row["Kg/"].Text.Trim(), row["M³"].Text.Trim(), row["OPERACION"].Text.Trim(), row["PORCENTAJE%"].Text.Trim(), (row["Templateval"].FindControl("RtxtVALOR") as RadNumericTextBox).Text, row["GASTOS"].Text };
                    dt.Rows.Add(datos);
                }

                foreach (GridDataItem row in RadgvInfoExo.Items)
                {
                    ITEM += 1;
                    //CheckBox chkelimina = (CheckBox)row["Eliminar"].Controls[1];
                    //if (chkelimina.Checked)
                    //{
                    string[] datos = new string[RadgvInfoExo.MasterTableView.ColumnSettings.Count-1];
                    int countcolum = 0;
                    datos[countcolum] = ITEM.ToString();

                    foreach (GridTableView.PersistableColumnSetting coli in RadgvInfoExo.MasterTableView.ColumnSettings)
                    {
                        if (coli.UniqueName != "ExpandColumn" && coli.UniqueName != "RowIndicator")
                        {
                            countcolum += 1;
                            datos[countcolum] = row[coli.UniqueName].Text;
                        }
                    }
                    //= { ITEM.ToString(), row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), row["Kg/"].Text.Trim(), row["M³"].Text.Trim(), row["OPERACION"].Text.Trim(), row["PORCENTAJE%"].Text.Trim(), row["VALOR"].Text.Trim(), "" };
                    dt.Rows.Add(datos);
                    //}
                }

                dt.EndLoadData();
                dt.AcceptChanges();
                RgvCausaUltimo.DataSource = dt;
            }
            //RgvCausaUltimo.DataSource = myDataTable;
        }


        protected void RgvCausaUltimo_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            string ID = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["ITEM"].ToString();
            //GridDataItem table = (GridDataItem)Session["DataSource"];

            DataTable dt = new DataTable();
            dt.BeginLoadData();
            dt.Columns.Add("ITEM");
            dt.Columns.Add("NUM_FILE");
            dt.Columns.Add("Kg");
            dt.Columns.Add("Kg/");
            dt.Columns.Add("M³");
            dt.Columns.Add("OPERACION");
            dt.Columns.Add("PORCENTAJE%");
            dt.Columns.Add("VALOR");
            dt.Columns.Add("GASTOS");
            dt.PrimaryKey = new DataColumn[] { dt.Columns["ITEM"] };

            int ITEM = 0;

            foreach (GridDataItem row in RgvCausaUltimo.Items)
            {
                ITEM += 1;
                //string[] datos = { ITEM.ToString(), row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), row["Kg/"].Text.Trim(), row["M³"].Text.Trim(), row["OPERACION"].Text.Trim(), row["PORCENTAJE%"].Text.Trim(), (row["Templateval"].FindControl("RtxtVALOR") as RadNumericTextBox).Text, cboITEM_CAB.Text };
                //dt.Rows.Add(datos);
            }

            if (dt.Rows.Find(ID) != null)
            {
                dt.Rows.Find(ID).Delete();
                dt.EndLoadData();
                dt.AcceptChanges();
                Session["DataSource"] = dt;
            }

            //dt.EndLoadData();
            //dt.AcceptChanges();
            //RgvCausaUltimo.DataSource = dt;

        }

        protected void RgvCausaUltimo_PreRender(object sender, EventArgs e)
        {

            //foreach (GridDataItem dataItem in RgvCausaUltimo.MasterTableView.Items)
            //{

            //}
        }

        protected void RgvCausaUltimo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //if (e.Item is GridDataItem)
            //{
            //    GridDataItem dataItem = (GridDataItem)e.Item;
            //    //sum += double.Parse((dataItem["Templateval"].FindControl("RtxtVALOR") as RadNumericTextBox).Text);
            //}
            //else if (e.Item is GridFooterItem)
            //{
            //    GridFooterItem footer = (GridFooterItem)e.Item;
            //    (footer["Templateval"].FindControl("Rtxtfooter") as RadNumericTextBox).Text = sum.ToString();
            //    //clientID = (footer["Templateval"].FindControl("Rtxtfooter") as RadNumericTextBox).ClientID;
            //}
        }

        protected void chkquitar_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}