using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using GrupoCargo.GenaralDao;
using System.IO;
using System.Net;

namespace GrupoCargo.ModCXP
{
    public partial class frmRecFactProveedor : System.Web.UI.Page
    {
        GeneralDAO GenDAO = new GeneralDAO();
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));   
            CargarPropiedades();
            

            if (RdteFECH_FAC.SelectedDate == null || RdteFECH_FAC.SelectedDate.ToString().Length == 0)
            {
                RdteFECH_FAC.SelectedDate = DateTime.Today.Date;
            }

            if (!IsPostBack)
            {
                cboTPO_PAGO.Text = "30 DIAS";
                RdteFECH_VEN.SelectedDate = RdteFECH_FAC.SelectedDate.Value.AddDays(30);
            }

        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TERCERO", "");
            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboDOCUMENTO, "DOCUMENTO", "");
            //UcGeneralControl.Cargarlista("CODIGO", "CIUDAD", "DESCRIPC", "CIUDAD", cboCIUDAD);
            UcGeneralControl.Cargarlista("TIPO_PAGO", "TPO_PAGO", "NOM_TIPO", "PAGOS", cboTPO_PAGO);
            //UcGeneralControl.Cargarlista("CEN_COSTO", "CCO_DESCRI", "TABCCOST", cboCEN_COST,"SUB_COSTO=''",true);
            //UcGeneralControl.Cargarlista("SUCURSAL", "SUCURSAL", "HOJAPROV", cboCIUDAD, "TERCERO ='" + cboTERCERO.SelectedValue.Trim() + "'");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {           
            if (RdteFECH_FAC.SelectedDate == null || RdteFECH_FAC.SelectedDate.ToString().Length == 0)
            {
                RdteFECH_FAC.SelectedDate = DateTime.Today.Date;

            }

            if (RtxtNUMERO_FAC.Text == "")
            {
                Button BtnGuardar = (Button)UcGeneralGrid.FindControl("BtnGuardar");
                BtnGuardar.Enabled = true;
            }
           
            UcGeneralControl.SPConsulta("SP_TipoPago_Proveedor",empresa);
            UcGeneralControl.AddParamConsulta("TERCERO", cboTERCERO.SelectedValue.ToString(), DbType.String);
            UcGeneralControl.AddParamConsulta("FECHA_FACT", RdteFECH_FAC.SelectedDate.ToString(), DbType.Date);

            if (cboDOCUMENTO.Text != "" && RtxtNUMERO_CPB.Text != "" && RtxtNUMERO_FAC.Text != "")
            {
                DataSet ds = new DataSet();
                Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
                RadGrid grv = (RadGrid)contr.FindControl("UcGeneralControl").FindControl("RadgvGeneral");
                var llaves = grv.MasterTableView.DataKeyValues;
                string documento = cboDOCUMENTO.Text;
                string numcpb = RtxtNUMERO_CPB.Text;
                string numfac = RtxtNUMERO_FAC.Text;                   
                ds = GenDAO.ConsultGen("CAUGTCAB", "NUMERO_FAC", "DOCUMENTO='" + documento + "' and NUMERO_CPB='" + numcpb + "'", empresa);   
                string rutaFacturas = ConfigurationManager.AppSettings["RutaFacturasProveedor"];
                string nombreFactura = documento.Trim() + "-" + numcpb.Trim() + "-" + numfac.Trim();
                string qsempresa = "EMPRESA=" + empresa;
                string QueryStringparam = "?" + qsempresa;
                string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
                string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
                string ruta = urlserver + "/Adjuntos/AdjuntarArchivos.aspx" + QueryStringparam + "&nombreruta=" + NombreRuta + "&nombrefactura=" + nombreFactura;
                String rootPath = Server.MapPath("~");
                rutaFacturas = rootPath + rutaFacturas + "\\" + empresa;
                if (!System.IO.Directory.Exists(rutaFacturas))
                {
                    System.IO.Directory.CreateDirectory(rutaFacturas);
                }
                string myScript = @"<script type='text/javascript'>
                 function ShowExisting()
                 {
                   window.radopen(""" + ruta + @""", 'RadWindow2', 1000, 300); 
                 }
               </script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting", myScript);
               
            }

        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {

            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboTERCERO_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            validarfact();
        }



        void validarfact()
        {
            DataSet DS = new DataSet();

            if (Session["buscar"] == null)
            {
                DS = GenDAO.ConsultQuery("select * from caugtcab where tercero = '" + cboTERCERO.SelectedValue.Trim() + "' and numero_fac ='" + RtxtNUMERO_FAC.Text.Trim() + "'", empresa);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    RadNotificationMensajesgrd.Show("YA EXISTE UNA CAUSACION CON ESTE TERCERO Y FACTURA ...  !!!");

                    Button BtnGuardar = (Button)UcGeneralGrid.FindControl("BtnGuardar");
                    BtnGuardar.Enabled = false;

                    return;
                }
                else
                {
                    Button BtnGuardar = (Button)UcGeneralGrid.FindControl("BtnGuardar");
                    BtnGuardar.Enabled = true;

                }
            }
        }

        protected void RtxtNUMERO_FAC_TextChanged(object sender, EventArgs e)
        {
            validarfact();
        }

        protected void cboDOCUMENTO_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            validarfact();
        }

        protected void Btnuevo_Click(object sender, EventArgs e)
        {
            if (cboDOCUMENTO.Text == "" || RtxtNUMERO_CPB.Text == "" || RtxtNUMERO_FAC.Text == "")
            {
                RadNotificationMensajesgrd.Show("VERIFIQUE QUE EL DOCUMENTO, CONSECUTIVO Y NUMERO DE FACTURA NO ESTEN VACIOS...  !!!");
            }
                     
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (cboDOCUMENTO.Text != "" && RtxtNUMERO_CPB.Text != "" && RtxtNUMERO_FAC.Text != "")
            {
                WebClient cliente = new WebClient();
                string carpetaRuta = ConfigurationManager.AppSettings["RutaFacturasProveedor"];

                String rootPath = Server.MapPath("~");
                string ruta = rootPath + carpetaRuta + "\\" + empresa;
                if (!System.IO.Directory.Exists(ruta))
                {
                    System.IO.Directory.CreateDirectory(ruta);
                }
                DirectoryInfo di = new DirectoryInfo(ruta);

                string nombreFactura = cboDOCUMENTO.Text.Trim() + "-" + RtxtNUMERO_CPB.Text.Trim() + "-" + RtxtNUMERO_FAC.Text.Trim();

                int valida = 0;
                string descarga = "", ext = "";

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
                    string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
                    RadWindow1.NavigateUrl = urlserver + "/" + carpetaRuta + "/" + empresa + "/" + descarga;
                    string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);                 

                }
            }
           
        }

        protected void cboTPO_PAGO_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            string dias = e.Text.Trim();
            int num_dias = 0;
            if (dias != "CONTADO")
            {
                if (dias == "")
                {
                    RdteFECH_VEN.SelectedDate = null;
                    RdteFECH_VEN.Enabled = false;
                }
                else
                {
                    dias = dias.Remove(dias.Length - 4, 4);
                    num_dias = Int32.Parse(dias);
                    RdteFECH_VEN.SelectedDate = RdteFECH_FAC.SelectedDate.Value.AddDays(num_dias);
                    RdteFECH_VEN.Enabled = false;
                }
            }
            else
            {
                RdteFECH_VEN.Enabled = true;
                RdteFECH_VEN.SelectedDate = null;
            }
            

        }
    }
}