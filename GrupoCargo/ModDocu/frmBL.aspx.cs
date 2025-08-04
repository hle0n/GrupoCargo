using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using Telerik.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System.Collections;
using GrupoCargo.GeneralDao;


namespace GrupoCargo.ModDocu
{
	public partial class frmBL : System.Web.UI.Page
	{

        RadGrid rgvDGA = new RadGrid();
        RadGrid rgvDGO = new RadGrid();
        string empresa = "";
        string qsempresa = "";     
        GeneraXMLBlHijos jj = new GeneraXMLBlHijos();
        GeneralDAO GenDAO = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
           

            qsempresa = "?EMPRESA=" + empresa;
            //string qnombrebuque = "&NMQ=" + cboNAV.Text;                  se deshabilita porque el buque no tiene codigo sino nombre  HL 20190228
            //string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
            //string ruta = urlserver + "/ModParametros/frmBuque.aspx" + qsempresa + qnombrebuque;
            //string myScript = @"<script type='text/javascript'>
            //         function ShowExisting1()
            //         {
            //           window.radopen(""" + ruta + @""", 'RadWindow1', 1000, 320); 
            //         }
            //      </script>";
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting1", myScript);
            if (Request.QueryString["NUMERO"] != null)
            {
               string valuecolor = ConfigurationManager.AppSettings[empresa];
                BtnVolver.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);
                BtnVolver.Visible = true;
            }
                


            if (Request.QueryString["BL"] != null)
            {
                string codigo = Convert.ToString(Request.QueryString["BL"].Replace("'", ""));
                if (!string.IsNullOrEmpty(codigo))
                {
                    RadMenu menu = (RadMenu)Master.FindControl("menu");
                    System.Web.UI.HtmlControls.HtmlGenericControl nav = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("navcabeza");
                    menu.Visible = false;
                    nav.Visible = false;
                    //cboFC_GEM.Text = codigo;
                    //cboFC_GEM.SelectedValue = codigo;
                }
            }

            CargarPropiedades();

            //bool resp = jj.GeneraXMLDIAN("'TSXH005305'", empresa);
        }

        //protected void Page_PreInit(object sender, EventArgs e)
        //{
        //    Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
        //    rgvDGA = (RadGrid)contr.FindControl("UcGeneralGrid").FindControl("rgvDETCARGA");
        //    rgvDGO = (RadGrid)contr.FindControl("UcGeneralGrid").FindControl("rgvDETCARGO");
        //}

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (empresa == "ULS")
            {
                UcGeneralControl.SPConsulta("sp_busca_file_BL", empresa);
                UcGeneralControl.AddParamConsulta("FILENUM", cboBOOKING.SelectedValue.ToString(), DbType.String);
            }
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlista("DOCUMENTO", "RTRIM(DOCUMENTO + '-' + DOC_DESCRI) as info", "DOCUMENT", cboTDC,"DOCUMENTO='BL'",true);
            UcGeneralControl.Cargarlista("CODIGO", "CODIGO", "FILECAB", cboBOOKING);
            UcGeneralControl.Cargarlista("LNA", "LINEA", "NOL", "LINEAMAR", cboLINEA);
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTER_FACT,"TERCERO","");
            UcGeneralControl.Cargarlista("SUCURSAL", "LGE", "DESCRIP", "SUCURSAL", cboPCR);
            UcGeneralControl.Cargarlista("CODEISO", "DISCH", "NMB", "PUERTO", cboDISCH);
            UcGeneralControl.Cargarlista("CODEISO", "PRT", "NMB", "PUERTO", cboPRT);
            UcGeneralControl.Cargarlista("CODEISO", "POV", "NMB", "PUERTO", cboPOV);
            UcGeneralControl.Cargarlista("CODEISO", "POF", "NMB", "PUERTO", cboPOF);
            UcGeneralControl.Cargarlista("CODEISO", "POF", "NMB", "PUERTO", cboLGE);
            //UcGeneralControl.Cargarlista("PRT", "PRT_RCL", "NMB", "PUERTO", cboPRT_RCL);      Si se alimenta la recalada por el usuario, habilitar esta opcion (Usuario no lo hace)
            //UcGeneralControl.Cargarlistapor("NAV", "NMQ", "BUQUES", cboNAV,"NAV","");
            UcGeneralControl.Cargarlista("SIGLA_MOD", "TOM", "SIGLA_MOD", "MODLCNTR", cboTOM);
            UcGeneralControl.Cargarlista("CODIGO", "EXP_IMP", "DESCRIP", "TIPIMPOEXPO", cboEXP_IMP);
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "DEPOSITOS_ZFRANCA", cboPAYA, "CODIGO","");
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "DISPOSICION_CARGA", cboBQ_MADRE, "CODIGO", "");
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboCLT, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboNTF, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboCONSIG, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboFWDAGREFER, true);
            //UcGeneralControl.Cargarlista("RCL", "RCL", "RCL", "RECALADA", cboRCL);        Si se alimenta la recalada por el usuario, habilitar esta opcion (Usuario no lo hace)

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");

        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //if (empresa == "ULS")
            //{
                string sqlSelectCommand = "exec sp_busca_file_BL '" + cboBOOKING.SelectedValue.Trim() + "'";

                GeneralDAO genraldat = new GeneralDAO();

                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
                ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DtTraeDatos = new DataTable();
                DataTable DtCargos = new DataTable();

                adapter.Fill(DtTraeDatos);
                if (DtTraeDatos.Rows.Count > 0)
                {
                    DataRow rg = DtTraeDatos.Rows[0];
                    RtxtCLT.Text = rg["CLT"].ToString().Trim();
                    RtxtNTF.Text = rg["NTF"].ToString().Trim();
                    RtxtCONSIG.Text = rg["CONSIG"].ToString().Trim();
                    
                    RtxtVIAJE.Text = rg["VOYAGE"].ToString().Trim();
                    RtxtNAV.Text = rg["VESSEL"].ToString().Trim();
                    UcGeneralGrid.RadgvCargarGrillaVali("select 'BL' AS TDC,'1' AS BLS, ABS(NUM_ITEM) AS NUM_ITEM, MRS, PQT, DCP, GRW, MSM, ESTC, FLAG, IDEN, TYPO, SHPOWND, DESCRIP, TIPOCARGA, IMO, COD_IMO, UNDPESO, UNDMEDID, FLAG_REPOR, PESO_ORIG, MED_ORIG, SELLO, PESONETO, CNTRSIZE AS TAMANO from DETCARGAF  where numero = '" + rg["NUMERO"].ToString().Trim() + "':select 'BL' AS TDC,'1' AS BLS,ABS(NUM_ITEM) AS NUM_ITEM,CGO,VENT_COLL AS COLL,VENT_PRP AS PRP,o.DESCRIPC AS DESCR,f.RATE,f.RATE_PER,''AS PAGA,'' AS ITEM_NO,f.COBRO_POR from FILEDET f,OTR_CONCP o where NUMERO = '" + rg["NUMERO"].ToString().Trim() + "' and f.CGO = o.CODIGO", "DETCARGA,DETCARGO", "", "", 1, 1);

            }


            //}
 
        }


        //protected void cboRCL_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    UcGeneralControl.CargarDatosSelect(cboRCL.SelectedValue, ((Telerik.Web.UI.RadComboBox)(sender)));
        //}
        //protected void cboNAV_TextChanged(object sender, EventArgs e)
        //{
        //    //UcGeneralControl.CargarDatosSelect(cboNAV.SelectedValue, ((Telerik.Web.UI.RadComboBox)(sender)));
        //    if (cboNAV.SelectedValue == "")
        //    {
        //        Session["llave"] = null;

        //        Session["tabla"] = "BUQUES";
        //        registrardatos();
        //    }
        //}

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

        protected void BtnCargaExcelBL(object sender, EventArgs e)
        {
            //if (RtxtBLS.Text != "")
            //{
            //    string qsempresa = "EMPRESA=" + GenDAO.EncriptarQurEmp(empresa);
            //    string bls = RtxtBLS.Text;
            //    Response.Redirect("~/ModLogi/frmCargaBlDesdeExcel.aspx?" + qsempresa + "&bls=" + bls);
            //}
            //else
            //{
            //    RadNoti.Title = "No se encuentra informacion del BL: ";
            //    RadNoti.Show();

            //}           
            if (RtxtBLS.Text != "")
            {
                string bls = RtxtBLS.Text;
                string qsempresa = "EMPRESA=" + GenDAO.EncriptarQurEmp(empresa);
                string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
                string ruta = urlserver + "/ModLogi/frmCargaBlDesdeExcel.aspx?" + qsempresa + "&bls=" + bls;
                string myScript = @"function openPopUp()
                     {
                       var popup;                       
                       popup=window.open(""" + ruta + @""", ""My Window"", ""height =700,width =800"");
                     }";
                ScriptManager.RegisterStartupScript(this, typeof(Page), "script", myScript, true);

                ClientScript.RegisterStartupScript(GetType(), "MostrarVentana", "openPopUp();", true);
            }
            else
            {
                RadNoti.Title = "No se encuentra informacion del BL: ";
                RadNoti.Show();

            }

        }


        protected void BtnVolver_Click(object sender, EventArgs e)
        {
            string QueryStringparam = "";
            string qsempresa = "EMPRESA=" + GenDAO.EncriptarQurEmp(empresa);

            string querystrfile = "";
            if (Request.QueryString["NUMERO"] != null)
            {
                string codigo = Convert.ToString(Request.QueryString["NUMERO"].Replace("'", ""));
                querystrfile = "NUMERO=" + codigo;
            }
            QueryStringparam = qsempresa + "&" + querystrfile;
            string prueb = "~/ModDocu/frmFILEKeyLog.aspx?" + QueryStringparam;
            Response.Redirect("~/ModDocu/frmFILEKeyLog.aspx?" + QueryStringparam);
            //Response.Redirect("~/ModDocu/frmFILEKeyLog.aspx" + qsempresa);
            //string cadena = HttpContext.Current.Request.Url.AbsoluteUri;
        }


        protected void XcboCLT_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (XcboCLT.SelectedValue != null && XcboCLT.SelectedValue != "")
            {
                RtxtCLT.Text = XcboCLT.SelectedValue.ToString();
            }
            
        }
        protected void XcboNTF_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (XcboNTF.SelectedValue != null && XcboNTF.SelectedValue != "")
            {
                RtxtNTF.Text = XcboNTF.SelectedValue.ToString();
            }
        }

        protected void XcboCONSIG_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (XcboCONSIG.SelectedValue != null && XcboCONSIG.SelectedValue != "")
            {
                RtxtCONSIG.Text = XcboCONSIG.SelectedValue.ToString();
            }

        }

        protected void XcboFWDAGREFER_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (XcboFWDAGREFER.SelectedValue != null && XcboFWDAGREFER.SelectedValue != "")
            {
                RtxtFWDAGREFER.Text = XcboFWDAGREFER.SelectedValue.ToString();

                //GeneralDAO genraldat = new GeneralDAO();
                //DataSet DsTemp = new DataSet();
                //DsTemp = genraldat.ConsultGen("TERCEROS", "TER_RAZONS,TERCERO,TER_DIRECC,TER_CIUDAD,TER_TELEFO", "TERCERO='" + XcboCLT.SelectedValue.Trim(), empresa);
                //if (DsTemp.Tables[0].Rows.Count > 0)
                //{
                //    RtxtFWDAGREFER.Text = DsTemp.Tables[0].Rows[0]["TER_RAZONS"].ToString().Trim() + "\n\r" + "NIT: " + DsTemp.Tables[0].Rows[0]["TERCERO"].ToString().Trim() + "\n\r" + DsTemp.Tables[0].Rows[0]["TER_DIRECC"].ToString().Trim() + "\n\r" + DsTemp.Tables[0].Rows[0]["TER_CIUDAD"].ToString().Trim();
                //}
            }
        }



    }
}