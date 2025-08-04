
using System;
using System.Web;
using Telerik.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using GrupoCargo.GeneralEntid;
using GrupoCargo.GenaralDao;
using System.Collections;

namespace GrupoCargo.ModDocu
{
    public partial class frmRecalada : System.Web.UI.Page
    {

        GeneralDAO gendao = new GeneralDAO();
        string qsempresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            string empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            qsempresa = "?EMPRESA=" + empresa;
            string qnombrebuque = "&NMQ=" + cboNAV.Text;
            string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
            string ruta = urlserver + "/ModParametros/frmBuque.aspx" + qsempresa+ qnombrebuque;
            string myScript = @"<script type='text/javascript'>
                     function ShowExisting1()
                     {
                       window.radopen(""" + ruta + @""", 'RadWindow1', 1000, 320); 
                     }
                  </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting1", myScript);

            CargarPropiedades();

            if (IsPostBack == true)
            {

                if (RdteFCA.SelectedDate == null || RdteFCA.SelectedDate.ToString().Length == 0)
                {
                    RdteFCA.SelectedDate = DateTime.Today.Date;
                }
                if (RdteATRAQUE.SelectedDate == null || RdteATRAQUE.SelectedDate.ToString().Length == 0)
                {
                    RdteATRAQUE.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFCCLEAR.SelectedDate == null || RdteFCCLEAR.SelectedDate.ToString().Length == 0)
                {
                    RdteFCCLEAR.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFCF.SelectedDate == null || RdteFCF.SelectedDate.ToString().Length == 0)
                {
                    RdteFCF.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFCNEXPOR.SelectedDate == null || RdteFCNEXPOR.SelectedDate.ToString().Length == 0)
                {
                    RdteFCNEXPOR.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFCR.SelectedDate == null || RdteFCR.SelectedDate.ToString().Length == 0)
                {
                    RdteFCR.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFCZ.SelectedDate == null || RdteFCZ.SelectedDate.ToString().Length == 0)
                {
                    RdteFCZ.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFIF.SelectedDate == null || RdteFIF.SelectedDate.ToString().Length == 0)
                {
                    RdteFIF.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFTF.SelectedDate == null || RdteFTF.SelectedDate.ToString().Length == 0)
                {
                    RdteFTF.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFCTERDOC.SelectedDate == null || RdteFCTERDOC.SelectedDate.ToString().Length == 0)
                {
                    RdteFCTERDOC.SelectedDate = DateTime.Today.Date;
                }
                // *********************  Time **************************
                if (RdtmHRA.SelectedTime == null || RdtmHRA.SelectedTime.ToString().Length == 0)
                {
                    RdtmHRA.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHATRAQUE.SelectedTime == null || RdtmHATRAQUE.SelectedTime.ToString().Length == 0)
                {
                    RdtmHATRAQUE.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHCCLEAR.SelectedTime == null || RdtmHCCLEAR.SelectedTime.ToString().Length == 0)
                {
                    RdtmHCCLEAR.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHCNEXPOR.SelectedTime == null || RdtmHCNEXPOR.SelectedTime.ToString().Length == 0)
                {
                    RdtmHCNEXPOR.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHIF.SelectedTime == null || RdtmHIF.SelectedTime.ToString().Length == 0)
                {
                    RdtmHIF.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHRF.SelectedTime == null || RdtmHRF.SelectedTime.ToString().Length == 0)
                {
                    RdtmHRF.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHRR.SelectedTime == null || RdtmHRR.SelectedTime.ToString().Length == 0)
                {
                    RdtmHRR.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHRTERDOC.SelectedTime == null || RdtmHRTERDOC.SelectedTime.ToString().Length == 0)
                {
                    RdtmHRTERDOC.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHRZ.SelectedTime == null || RdtmHRZ.SelectedTime.ToString().Length == 0)
                {
                    RdtmHRZ.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHTF.SelectedTime == null || RdtmHTF.SelectedTime.ToString().Length == 0)
                {
                    RdtmHTF.SelectedTime = DateTime.Today.TimeOfDay;
                }

                
            }
        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("LNA", "NOL", "LINEAMAR", cboLNA, "LNA", "");
            UcGeneralControl.Cargarlista("PRT", "NMB", "PUERTO", cboPRT);
            UcGeneralControl.Cargarlista("CODIGO", "TRL", "DESCRIP", "TIPIMPOEXPO", cboTRL);
            UcGeneralControl.Cargarlista("CODIGO", "AGENAV", "DESCRIP", "AGENNAVI", cboAGENAV);
            UcGeneralControl.Cargarlista("NAV", "NMQ", "BUQUES", cboNAV);
            UcGeneralControl.Cargarlista("SRV", "NOS", "RUTASERV", cboSRV);
            UcGeneralControl.Cargarlista("CODIGO", "TGM", "NOMBRE", "TIPO_AGENCIAMIENTO", cboTGM);

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }


        protected void cboNAV_TextChanged(object sender, EventArgs e)
        {
            //UcGeneralControl.CargarDatosSelect(cboNAV.SelectedValue, ((Telerik.Web.UI.RadComboBox)(sender)));
            if (cboNAV.SelectedValue == "")
            {
                Session["llave"] = null;

                Session["tabla"] = "BUQUES";
                registrardatos();
            }
        }

        protected void cboPRT_TextChanged(object sender, EventArgs e)
        {
            UcGeneralControl.CargarDatosSelect(cboPRT.SelectedValue, ((Telerik.Web.UI.RadComboBox)(sender)));
        }



        void registrardatos()
        {
            RadNoti.Animation = NotificationAnimation.Slide;
            RadNoti.Title = "la informacion del buque no existe desea crearla?";
            RadNoti.ContentIcon = "warning";
     
            RadNoti.Show(); ;
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            Session["tabla"] = "BUQUES";

            Hashtable llave = new Hashtable();
            Response.Redirect("~/ModAdmin/frmControlDinamico.aspx" + qsempresa);
        }
    }
}