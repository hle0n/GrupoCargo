using GrupoCargo.GenaralDao;
using System;
using System.Collections.Generic;
using System.Data;
using GrupoCargo.GeneralEntid;
using System.Net;
using Telerik.Web.UI;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Configuration;


namespace GrupoCargo.ModCXP
{
    public partial class frmBandejaConsultaFactProveedor : System.Web.UI.Page
    {
        GeneralDAO gendao = new GeneralDAO();
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {

        }

        protected void radGridBandejaFacProvee_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (!txtDOCUMENTO.Text.Equals(string.Empty) || !txtFACTURA.Text.Equals(string.Empty) || !txtTERCERO.Text.Equals(string.Empty) || !txtFACTPROVEE.Text.Equals(string.Empty) || !txtFECHA.Text.Equals(string.Empty))
                {
                    string documento = txtDOCUMENTO.Text;
                    string num_cpb = txtFACTURA.Text;
                    string tercero = txtTERCERO.Text;
                    string factproveedor = txtFACTPROVEE.Text;
                    string fecha = txtFECHA.Text;                    
                    if (Request.QueryString["NOTA"] != null)
                        radGridBandejaFacProvee.DataSource = gendao.FiltrarFactProveedor(documento.Trim(), num_cpb.Trim(), tercero.Trim(), factproveedor.Trim(), fecha.Trim(),empresa);
                    else
                        radGridBandejaFacProvee.DataSource = gendao.FiltrarFactProveedor(documento.Trim(), num_cpb.Trim(), tercero.Trim(), factproveedor.Trim(), fecha.Trim(),empresa);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void radGridBandejaFacProvee_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("VerFactura"))
                {
                    WebClient cliente = new WebClient();
                    EmpresaDTO empres = (EmpresaDTO)Session["EmpresaDTO"];                 
                    string carpetaRuta = ConfigurationManager.AppSettings["RutaFacturasProveedor"];
                    string ruta = carpetaRuta;
                    GridEditableItem item = e.Item as GridEditableItem;

                    string doc = item.GetDataKeyValue("DOCUMENTO").ToString();
                    string numero_cpb = item.GetDataKeyValue("NUMERO_CPB").ToString();
                    string numeroFactura = item.GetDataKeyValue("NUMERO_FAC").ToString();
                    string nombreFactura = doc.Trim() + "-" + numero_cpb.Trim() + "-" + numeroFactura.Trim();
                    string descarga = "", ext = "";
                    int valida = 0;
                    nombreFactura = nombreFactura.Trim();
                    String rootPath = Server.MapPath("~");
                    ruta = rootPath + ruta + "\\" + empresa;
                    if (!System.IO.Directory.Exists(ruta))
                    {
                        System.IO.Directory.CreateDirectory(ruta);
                    }
                    DirectoryInfo di = new DirectoryInfo(ruta);
                    //string str = tercero;
                    char[] delimiterChars = { ' ' };
                    //string[] arr = str.Split(delimiterChars);
                    //string a = arr[0];
                    foreach (var fi in di.GetFiles())
                    {
                        string nombreArchivo = fi.Name;
                        string extension = fi.Extension;
                        nombreArchivo = nombreArchivo.Replace(extension, "").Trim();
                        if (nombreArchivo == nombreFactura)
                        {
                            ruta = System.IO.Path.Combine(ruta + "\\" + nombreArchivo + extension);
                            descarga = nombreArchivo + extension;
                            ext = extension;
                            valida = 1;
                        }

                    }
                    if (valida == 1)
                    {
                        //string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
                        //ruta = urlserver + "/" + carpetaRuta + "/" + empresa + "/" + descarga;
                        //abrirVentana(ruta);
                        string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
                        RadWindow1.NavigateUrl = urlserver + "/" + carpetaRuta + "/" + empresa + "/" + descarga;
                        string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

                    }

                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void radGridBandejaFacProvee_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("Delete"))
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    bool facturado = Convert.ToBoolean(item.GetDataKeyValue("FACTURA"));
                    if (!facturado)
                    {
                        string BLS = item.GetDataKeyValue("BLS").ToString();
                        string BL_ORIG = item.GetDataKeyValue("BL_ORIG").ToString();                       
                        
                        EliminarCargasBl(BLS, BL_ORIG);                       
                        
                        RadNotificationMensajes.Show("El bl se eliminó correctamente");
                    }
                    else
                        RadNotificationMensajes.Show("El bl se encuentra facturado");
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void EliminarCargasBl(string BLS, string BL_ORIG)
        {
            try
            {
                string sql = "DELETE FROM DETCARGA WHERE BLS = '" + BLS + "'" +
                    " DELETE FROM DETCARGO WHERE BLS = '" + BLS + "'" +
                    " DELETE FROM BL WHERE BLS = '" + BLS + "' AND BL_ORIG = '" + BL_ORIG + "'";               
                gendao.ConsultQuery(sql, empresa);
            }
            catch (Exception ex)
            {
                throw;
            }
           
        }

        protected void Imbexcel_Click(object sender, ImageClickEventArgs e)
        {
            radGridBandejaFacProvee.ExportSettings.Excel.Format = (GridExcelExportFormat)Enum.Parse(typeof(GridExcelExportFormat), "Xlsx");
            radGridBandejaFacProvee.ExportSettings.IgnorePaging = true;
            radGridBandejaFacProvee.ExportSettings.ExportOnlyData = true;
            radGridBandejaFacProvee.ExportSettings.OpenInNewWindow = true;
            radGridBandejaFacProvee.MasterTableView.ExportToExcel();
        }






    }
}