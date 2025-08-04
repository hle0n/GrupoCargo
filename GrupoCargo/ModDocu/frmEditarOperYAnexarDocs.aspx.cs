using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.IO;
using GrupoCargo.GeneralEntid;
using GrupoCargo.GenaralDao;
using System.Data;
using System.Configuration;
using System.Reflection;
using Microsoft.SharePoint.Client.Discovery;
using System.Text.Json;
using System.Globalization;
using System.Text.RegularExpressions;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;
using System.Transactions;
using Convert = System.Convert;

namespace GrupoCargo.ModDocu

{
    public partial class frmEditarOperYAnexarDocs : System.Web.UI.Page
    {
        string empresa = "";
        string bl = "";
        private GeneralDAO genraldat;
        int valida = 1;      
        string new_observ1 = "";
        string usuario = "";
        string muelle_des = "",num_manifiesto="",fec_manifiesto="",bandera="";
        
        protected void Page_Load(object sender, EventArgs e)
        {      
            Session["descarga"] = false;
            genraldat = new GeneralDAO();
            if (Request.QueryString["NUMERO"] != null)
            {
                string codigo = Convert.ToString(Request.QueryString["NUMERO"].Replace("'", ""));
                DataSet DSwbl2 = new DataSet();
                DataSet DSwbl3 = new DataSet();
               
                valida = 2;
                if (!string.IsNullOrEmpty(codigo))
                {
                    RadMenu menu = (RadMenu)Master.FindControl("menu");
                    System.Web.UI.HtmlControls.HtmlGenericControl nav = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("navcabeza");
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    menu.Visible = false;
                    nav.Visible = false;
                    //cboFC_GEM.Text = codigo;
                    //cboFC_GEM.SelectedValue = codigo;  


                }
            }
            string fechadesco = "";
            string.Format("", fechadesco);           

            if (cboCOD_CUST.SelectedValue == "")
            {
                cboCOD_CUST.SelectedValue = "0";
            }

          

            string QueryStringparam = "?" + empresa;
            string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
            string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
            string ruta = urlserver + "/Adjuntos/CrearAgente.aspx" + QueryStringparam + "&nombreruta=" + NombreRuta;
            string myScript = @"<script type='text/javascript'>
                     function ShowExisting3()
                     {
                       window.radopen(""" + ruta + @""", 'RadWindow3', 500, 300); 
                     }
                  </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting3", myScript);



            UsuarioDTO persona1 = (UsuarioDTO)Session["Persona"];
            usuario = persona1.usuario.ToUpper();
            string usuario_fecha = DateTime.Now + " " + usuario + " ";

            string script = @"<script>
                 function OnDateSelected(sender, e) {
                     var se = sender._clientStateFieldID;
                     var index = se.replace('ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl', '').replace('_REAL_ClientState', '').replace('_ESTIMADA_ClientState', '');
                     var descrip = document.getElementById('ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl' + index + '_DESCRIP').value;
                     var observ = document.getElementById('ctl00_MainContent_RtxtObservaciones').value;
                     var descrip2 = '" + usuario_fecha + @"' + descrip;
                     document.getElementById('ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl' + index + '_USUARIO_ACI').value = '" + usuario + @"';
                     document.getElementById('ctl00_MainContent_RtxtObservaciones').value = descrip2 + '\n' + observ;
                     
                 }
             </script>";


            Page.ClientScript.RegisterStartupScript(this.GetType(), "OnDateSelected", script);





            if (RtxtCODIGO.Text.Trim() != "")
            {

            }

            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            Session["emp"] = empresa;


            Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadAsyncUpload rasl = (RadAsyncUpload)contr.FindControl("UcGeneralGrid").FindControl("RadAsyncUpadjun");

            var prueba123 = Request.Form["__EVENTTARGET"];       

            if (RtxtUSUARIO_ACI.Text == "")
            {
                RtxtUSUARIO_ACI.Text = persona1.usuario;
            }

            XRtxtUsuario.Text = persona1.usuario;

            if (RtxtBLEMI_ORIG.Text == "1")
            {
                RtxtBLEMI_ORIG.Text = "2";

            }


            if (rasl.UploadedFiles.Count > 0 || FlstListaRuta.Items.Count > 0)
            {
                var prueba = UcGeneralGrid.CampXDefectcab;
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";IFS=" + 1;
                prueba = UcGeneralGrid.CampXDefectcab;
            }
            else if (rasl.InitialFileInputsCount == 0 || FlstListaRuta.Items.Count == 0)
            {
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";IFS=" + 0;
            }




            if (persona1.usuario == RtxtUSUARIO_ACI.Text)
            {
                string format = "yyyy-MM-dd HH:mm:ss";    // modify the format depending upon input required in the column in database                             
                DateTime fecha2 = DateTime.Now;
                string fecha3 = fecha2.ToString(format);
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";DATE_ACT=" + fecha3;
            }

            if (!empresa.Equals("KNN"))
            {
                Label25.Visible = false;
                Label26.Visible = false;
                Label27.Visible = false;
                Label30.Visible = false;
                RtxtNUMERO_FORMULARIO.Visible = false;
                RtxtAUTO_COTINUA_VIAJE.Visible = false;
                RtxtNOM_TRANSPORTADOR.Visible = false;
                RtxtNUMERODEOTM.Visible = false;
            }
            
            CargarPropiedades();
        }
        protected void Page_Init(object sender, EventArgs e)
        {
            UsuarioDTO persona1 = (UsuarioDTO)Session["Persona"];
            var lista = FlstListaRuta.Items.Count;

            UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";POF=" + cboPORT_DEST.Text + ";POV=" + cboPORT_ORIG.Text;

        }
        protected void BtnCargaExcelFile(object sender, EventArgs e)
        {

            UcGeneralControl.recargar();

        }
        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboCOD_CUST, "TER_RAZONS", "");
            UcGeneralControl.Cargarlista("PRT", "PORT_ORIG", "NMB", "PUERTO", cboPORT_ORIG);
            UcGeneralControl.Cargarlista("PRT", "PORT_DEST", "NMB", "PUERTO", cboPORT_DEST);
            UcGeneralControl.Cargarlista("CODIGO", "DISPOSICION", "NOMBRE", "Disposicion_carga", cboDISPOSICION);
            UcGeneralControl.Cargarlista("CODIGO", "INSPE_AUTO", "DESCRIP", "TBL_INSPECCION", cboINSPE_AUTO);
            UcGeneralControl.Cargarlista("lna", "VOYAGE_APL", "NOL", "LINEAMAR", cboVOYAGE_APL);
            UcGeneralControl.Cargarlista("CODIGO", "INCOTER", "NOMBRE", "INCOTERM", cboINCOTER);
            UcGeneralControl.Cargarlista("ID_AGENTE", "AGENTE_ADUANA", "NOMBRE_AGENTE", "AGENTE_ADUANA", cboAGENTE_ADUANA);
            UcGeneralControl.Cargarlista("SITIO", "SITIODESCARGUE", "DESCRIP", "SITICNTR", cboSITIO_DESCARGUE);
            UcGeneralControl.Cargarlista("PAIS", "BANDERA", "NMP", "PAIS", cboORIGCARGA);
            //UcGeneralControl.Cargarlista("rtrim(tercero) as info", "TERCERO + ' - '+TER_RAZONS AS TER_RAZONS ", "TERCEROS", cboCOD_CUST, true);
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");

            //llenarcomboxmanu();

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            //if (IsPostBack || RtxtCODIGO.Text.Equals(string.Empty))
            //{
            //    img_adicionar.Enabled = true;
            //}
            Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadAsyncUpload rasl = (RadAsyncUpload)contr.FindControl("UcGeneralGrid").FindControl("RadAsyncUpadjun");
            if (rasl.UploadedFiles.Count > 0 || FlstListaRuta.Items.Count > 0)
            {
                var prueba = UcGeneralGrid.CampXDefectcab;
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";IFS=" + 1;
                prueba = UcGeneralGrid.CampXDefectcab;
            }
            else if (rasl.InitialFileInputsCount == 0 || FlstListaRuta.Items.Count == 0)
            {
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";IFS=" + 0;
            }
            if (RdteDATE_CRT.SelectedDate == null)
            {
                RdteDATE_CRT.SelectedDate = DateTime.Now;
            }

            if (RdteREAL_ARR.SelectedDate == null)
            {
                RdteREAL_ARR.SelectedDate = DateTime.Parse("01 / 01 / 1900 12:00:00 AM");
            }

            if ((bool)Session["descarga"])
                descargarArchivo();
       
            RtxtBLEMI_ORIG.Visible = false;
            XRtxtUsuario.Visible = false;

            RNtxVALOR_DEPOSITO.Value = 0;
            RNtxVALOR_DROP.Value = 0;
            RNtxVALOR_DROP.Text = "0";
            RNtxVALOR_DEPOSITO.Text = "0";

            Control contr2 = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadGrid grv = (RadGrid)contr2.FindControl("UcGeneralControl").FindControl("RadgvGeneral");
            deshabilitarLiberaciones();
            if (!IsPostBack && Request.QueryString["NUMERO"] == null)
            {
                valida = 1;
                Session["validarLiberacion"] = false;
            }
            else
            {
                valida = 2;
                Session["validarLiberacion"] = true;
            }
            if ((bool)Session["validarLiberacion"])
                validarLiberaciones(contr2, grv);

            if (Session["DatosDetalle"] != null)
            {

                DataTable data_file = (DataTable)Session["DatosDetalle"];
                if (data_file.Rows.Count > 0 && IsPostBack)
                {
                    if ((string)Session["id_agente"] != null)
                        //CargarCboAgente(((string)Session["id_agente"]).Trim());

                        Session["id_agente"] = null;
                }
            }



        }

        protected void validarLiberaciones(Control contr2, RadGrid grv)
        {
            DataSet ds = new DataSet();
            string sql = "";
            var llaves2 = grv.MasterTableView.DataKeyValues;
            string llaveValor = "";
            if (llaves2.Count == 1 && valida == 2)
            {

                foreach (Telerik.Web.UI.DataKey i in llaves2)
                {
                    if (Request.QueryString["NUMERO"] != null && (!IsPostBack))
                    {
                        llaveValor = Request.QueryString["NUMERO"].ToString().Trim();
                    }
                    else
                    {
                        llaveValor = i["NUMERO"].ToString().Trim();
                    }
                    genraldat = new GeneralDAO();
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    sql = "SELECT * FROM FILEFECH WHERE NUMERO = '" + llaveValor + "' AND CODIGO IN (63,64) ORDER BY CODIGO ASC";
                    ds = genraldat.ConsultQuery(sql, empresa);
                    if (ds.Tables[0].Rows.Count > 1)
                    {
                        DateTime date = Convert.ToDateTime(ds.Tables[0].Rows[0]["REAL"].ToString());
                        string fecha = date.ToString("dd/MM/yyyy").Trim();
                        if (fecha == "01/01/1900")
                        {
                            XRCpruebabox.Checked = false;
                            XRCpruebabox.Enabled = true;
                            XRCheckBox2.Checked = false;
                            XRCheckBox2.Enabled = false;
                        }
                        else
                        {
                            XRCpruebabox.Checked = true;
                            XRCpruebabox.Enabled = false;
                        }
                        date = Convert.ToDateTime(ds.Tables[0].Rows[1]["REAL"].ToString());
                        fecha = date.ToString("dd/MM/yyyy").Trim();
                        if (fecha == "01/01/1900")
                        {
                            XRCheckBox2.Checked = false;
                            XRCheckBox2.Enabled = true;
                        }
                        else
                        {
                            XRCheckBox2.Checked = true;
                            XRCheckBox2.Enabled = false;
                        }
                    }
                    else if (ds.Tables[0].Rows.Count == 1)
                    {
                        string codigo = ds.Tables[0].Rows[0]["CODIGO"].ToString().Trim();
                        if (codigo == "63")
                        {
                            DateTime date = Convert.ToDateTime(ds.Tables[0].Rows[0]["REAL"].ToString());
                            string fecha = date.ToString("dd/MM/yyyy").Trim();
                            if (fecha == "01/01/1900")
                            {
                                XRCpruebabox.Checked = false;
                                XRCpruebabox.Enabled = true;
                                XRCheckBox2.Checked = false;
                                XRCheckBox2.Enabled = false;
                            }
                            else
                            {
                                XRCpruebabox.Checked = true;
                                XRCpruebabox.Enabled = false;
                            }
                        }
                        else
                        {
                            deshabilitarLiberaciones();
                        }
                    }
                    else
                    {
                        deshabilitarLiberaciones();
                    }
                }
            }
            else
            {
                deshabilitarLiberaciones();
            }

        }

        protected void deshabilitarLiberaciones()
        {
            XRCpruebabox.Checked = false;
            XRCpruebabox.Enabled = false;
            XRCheckBox2.Checked = false;
            XRCheckBox2.Enabled = false;
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void FlstListaRuta_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["descarga"] = true;
        }


        protected void descargarArchivo()
        {
            var ConsulKey = Session["ConsulWher"].ToString().Replace("AND", ",").Split(',');
            DataSet codigo = new DataSet();
            var KEY = ConsulKey[1].Split('=');

            string nfile = FlstListaRuta.SelectedValue;
            var ext = FlstListaRuta.SelectedValue.Split('.');
            string llave = Session["idCabeza"].ToString();
            string extension = Path.GetExtension(nfile);
            Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadGrid grv = (RadGrid)contr.FindControl("UcGeneralControl").FindControl("RadgvGeneral");
            Response.ClearContent();
            Response.Clear();

            string llaveValor = KEY[1].ToString().Trim().Replace("'", ""); //item.GetDataKeyValue(llave).ToString().Trim();
            string sql = "SELECT CODIGO,BL_HIJO FROM FILECAB WHERE NUMERO= '" + llaveValor + "'";
            codigo = genraldat.ConsultQuery(sql, empresa);
            int validarCod = codigo.Tables[0].Rows.Count;
            if (validarCod > 0)
            {
                string blhijo= codigo.Tables[0].Rows[0]["BL_HIJO"].ToString().Trim();
                string llavecod = codigo.Tables[0].Rows[0]["CODIGO"].ToString().Trim();
                if (extension.Equals(".xlsx"))
                {
                    Response.ContentType = "application / vnd.openxmlformats - officedocument.spreadsheetml.sheet";
                    Response.AppendHeader("content-disposition", "attachment; filename=" + nfile);
                }
                else
                {
                    Response.ContentType = "application/" + extension;// ext[1].ToString(); //+ ext[1].ToString();
                    Response.AppendHeader("content-disposition", "inline; filename=" + nfile);
                }
                //Response.WriteFile(Server.MapPath("~/DATOS" + empresa + "/FILEKeyLog/" + llaveValor + "/" + nfile));     
                string RUTA = Server.MapPath("~/DATOS" + empresa + "/ArchivosFile/" + llavecod + "/" + nfile);

                if(empresa.Equals("LCH"))
                    RUTA = Server.MapPath("~/DATOS" + empresa + "/ArchivosFile/" + llavecod + "/" + blhijo + "/"+ nfile);
                Response.TransmitFile(RUTA);
                Response.Flush();
                if (extension.Equals(".xlsx"))
                {
                    Response.End();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    Response.ClearContent();
                    Response.Clear();
                    FlstListaRuta.ClearSelection();
                }
                else
                {
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    Response.ClearContent();
                    Response.Clear();
                    Response.End();
                    FlstListaRuta.ClearSelection();
                }
            }
            else
            {
                FlstListaRuta.ClearSelection();
            }

        }

        protected void ImbBucarMBL_Click(object sender, ImageClickEventArgs e)
        {
            BuscarBL(RtxtBL_MASTER.Text.Trim());
        }

        protected void BuscarBL(string NumeroBL)
        {
            bl = NumeroBL;
            if (NumeroBL != "")
            {
                genraldat = new GeneralDAO();
                Session["buscar"] = true;
                string consulta = "";

                consulta = "BL_ORIG='" + NumeroBL + "'";
                DataSet dt = new DataSet();
                dt = genraldat.ConsultGen("BL", "*", consulta, empresa);
                if (dt.Tables[0].Rows.Count > 0)
                {
                    visualizarBL(dt);
                }
                else
                {
                    RNotifi.Animation = NotificationAnimation.Slide;
                    RNotifi.Title = "Revisar";
                    RNotifi.ContentIcon = "warning";
                    RNotifi.Text = "No se encontro informacion del BL";
                    RNotifi.Show(); ;
                }
            }
            else
            {
                RNotifi.Animation = NotificationAnimation.Slide;
                RNotifi.Title = "Revisar";
                RNotifi.ContentIcon = "warning";
                RNotifi.Text = "Debe Escribir un BL";
                RNotifi.Show();
            }
        }



        void visualizarBL(DataSet dt)
        {
            string llaveValor = "";
            string consulta = "";
            string consultaQ = "";
            string consulidCabeza = "";
            foreach (DataRow i in dt.Tables[0].Rows)
            {
                llaveValor = RtxtBL_MASTER.Text; //item.GetDataKeyValue(i).ToString().Trim();
                consulta = "TDC='" + i["TDC"] + "' AND " + "BLS=" + i["BLS"];

                consulidCabeza = "TDC='" + i["TDC"] + "'," + "BLS=" + i["BLS"];

                Session["idCabeza"] = consulidCabeza;

                Session["CargarGrilla"] = true;
                consultaQ = "TDC='" + i["TDC"] + "'&" + "BLS=" + i["BLS"];

                string querystring = consultaQ;
                Session["DatakeyCabeza"] = "?" + consultaQ.ToString();
            }
            Session["ConsulWher"] = consulta;

            Session["DatosEXTERNOS"] = dt;

            string idcntr = "BL=" + bl;


            string QueryStringparam = "";
            string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
            QueryStringparam = qsempresa + "&" + idcntr;

            string querystrfile = "";
            if (Request.QueryString["NUMERO"] != null)
            {
                string codigo = Convert.ToString(Request.QueryString["NUMERO"].Replace("'", ""));
                querystrfile = "&" + "NUMERO=" + codigo;
            }

            Response.Redirect("~/ModDocu/frmBL.aspx?" + QueryStringparam + querystrfile);


        }
        protected void ImbBuscarHBL_Click(object sender, ImageClickEventArgs e)
        {
            BuscarBL(RtxtBl_Hijo.Text.Trim());
        }

        protected void ImgCrearMBL_Click(object sender, ImageClickEventArgs e)
        {
            genraldat = new GeneralDAO();
            Session["descarga"] = false;
            Session["buscar"] = true;
            string consulta = "";

            consulta = "BL_ORIG='" + RtxtBL_MASTER.Text + "'";
            DataSet dt = new DataSet();
            dt = genraldat.ConsultGen("BL", "*", consulta, empresa);

            if (dt.Tables[0].Rows.Count > 0)
            {
                RNotifi.Animation = NotificationAnimation.Slide;
                RNotifi.Title = "Revisar";
                RNotifi.ContentIcon = "warning";
                RNotifi.Text = "El BL ya existe!";
                RNotifi.Show(); ;
            }
            else
            {
                genraldat = new GeneralDAO();
                DataTable dtbl = new DataTable();
                GeneralDTO paramdto = new GeneralDTO();

                GeneralDTO gd = new GeneralDTO();
                IList<GeneralDTO> gdt = new List<GeneralDTO>();
                IList<GeneralDTO> gdtupt = new List<GeneralDTO>();
                gd = new GeneralDTO();
                gd.parametro = "bl";
                gd.valor = RtxtBL_MASTER.Text;
                gd.tipo = DbType.String;
                gdtupt.Add(gd);


                gd = new GeneralDTO();
                gd.parametro = "numfile";
                gd.valor = RtxtCODIGO.Text.Trim();
                gd.tipo = DbType.String;
                gdtupt.Add(gd);


                dtbl = genraldat.ListarGeneral(gdtupt, "Sp_Genera_bl_File", empresa);
                //valida = dtbl.Rows[0][""].ToString();
                if (dtbl.Rows.Count == 0)
                {
                    dt = genraldat.ConsultGen("BL", "*", consulta, empresa);
                    visualizarBL(dt);
                }
                else
                {
                    RNotifi.Animation = NotificationAnimation.Slide;
                    RNotifi.Title = "Revisar";
                    RNotifi.ContentIcon = "warning";
                    RNotifi.Text = "El BL no pudo ser creado";
                    RNotifi.Show(); ;
                }
            }
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {          
            UsuarioDTO persona2 = (UsuarioDTO)Session["Persona"];
            Session["descarga"] = false;
            DataSet DSwbl = new DataSet();
            string sql = "";
            int validar = 0;
            string actualizar = "";
            genraldat = new GeneralDAO();
            string CODIGO = RtxtCODIGO.Text.Trim();
            string FILE_APLL = RtxtFILE_APLL.Text.Trim();
            string COD_CUST = cboCOD_CUST.SelectedValue;
            if (COD_CUST == "0")
            {
                COD_CUST = cboCOD_CUST.Text.Trim();
            }
            string DATE_CRT = RdteDATE_CRT.SelectedDate.ToString();
            string EST_ARRIVE = RdteEST_ARRIVE.SelectedDate.ToString();
            string REAL_ARR = RdteREAL_ARR.SelectedDate.ToString();
            var fechaActArrivo2 = DateTime.Parse(REAL_ARR);
            string PORT_ORIG = cboPORT_ORIG.SelectedValue;
            string PORT_DEST = cboPORT_DEST.SelectedValue;
            string VOYAGE = RtxtVOYAGE.Text.Trim();
            string VOYAGE_APL = cboVOYAGE_APL.SelectedValue;
            string Bl_Hijo = RtxtBl_Hijo.Text.Trim();
            string BL_MASTER = RtxtBL_MASTER.Text.Trim();
            string SERVICE_LEVEL = RtxtSERVICE_LEVEL.Text.Trim();
            string VESSEL = RtxtVESSEL.Text.Trim();
            string DISPOSICION = cboDISPOSICION.SelectedValue;
            string DIAS_LIBRES = RNtxDIAS_LIBRES.Text.Trim();//numerico
            string NOM_COLOAD = RtxtNOM_COLOAD.Text.Trim();
            string INCOTER = cboINCOTER.SelectedValue;
            string INSPE_AUTO = cboINSPE_AUTO.SelectedValue;//numerico
            string SITIO_DESCARGUE = cboSITIO_DESCARGUE.SelectedValue;
            string USUARIO_ACI = RtxtUSUARIO_ACI.Text.Trim();
            string TOM = RtxtTOM.Text.Trim();
            //string AGENTE_ADUANA = RtxtAGENTE_ADUANA.Text.Trim();
            string AGENTE_ADUANA = cboAGENTE_ADUANA.SelectedValue.ToString().Trim();
            string PERSONA_ADUANA = RtxtPERSONA_ADUANA.Text.Trim();
            string VALOR_DROP = RNtxVALOR_DROP.Text.Trim();//numerico  
            string Observaciones = new_observ1 == string.Empty ? ObtenerObservaciones(CODIGO).TrimStart(Environment.NewLine.ToCharArray()).TrimEnd(Environment.NewLine.ToCharArray()) : new_observ1.TrimEnd(Environment.NewLine.ToCharArray()).TrimStart(Environment.NewLine.ToCharArray()) + (ObtenerObservaciones(CODIGO)==string.Empty ? string.Empty : (Environment.NewLine + ObtenerObservaciones(CODIGO)));    
            string VALOR_DEPOSITO = RNtxVALOR_DEPOSITO.Text.Trim();//numerico 
            string BLEMI_ORIG = RtxtBLEMI_ORIG.Text.Trim();
            string NUMERO_FORMULARIO = RtxtNUMERO_FORMULARIO.Text.Trim();
            string AUTO_COTINUA_VIAJE = RtxtAUTO_COTINUA_VIAJE.Text.Trim();
            string NOM_TRANSPORTADOR = RtxtNOM_TRANSPORTADOR.Text.Trim();
            string NUMERODEOTM = RtxtNUMERODEOTM.Text.Trim();
            string NUM_MANIFIESTO = RtxtNUM_MANIFIESTO.Text.Trim();
            string FEC_MANIFIESTO = Convert.ToDateTime(RdteFEC_MANIFIESTO.SelectedDate).ToString("yyyy-MM-dd") == "0001-01-01" ? "1900-01-01" : Convert.ToDateTime(RdteFEC_MANIFIESTO.SelectedDate).ToString("yyyy-MM-dd");
            string ORIGCARGA = cboORIGCARGA.SelectedValue.Trim();
            if (VALOR_DROP == "")
                VALOR_DROP = "0.00";
            if (VALOR_DEPOSITO == "")
                VALOR_DEPOSITO = "0.00";
            int CNS = 0;
            if (ChkCNS.Checked)
                CNS = 1;


            if (CODIGO == "" || COD_CUST == "" || DATE_CRT == "" || EST_ARRIVE == "" || PORT_ORIG == "" || PORT_DEST == "" || VOYAGE == "" || VOYAGE_APL == "" || Bl_Hijo == "" || BL_MASTER == "" || VESSEL == "" || TOM == "")
            {
                resultado("Verificar", "warning", "Verificar Campos Obligatorios!!");
            }
            else
            {
                var fechaFile2 = DateTime.Parse(DATE_CRT);
                var fechaEstArrivo2 = DateTime.Parse(EST_ARRIVE);
                sql = "SELECT * FROM FILECAB WHERE CODIGO = '" + CODIGO + "'";
                DSwbl = genraldat.ConsultQuery(sql, empresa);
                validar = DSwbl.Tables[0].Rows.Count;
                if (validar > 0)
                {
                    sql = "FILE_APLL='" + FILE_APLL + "', COD_CUST='" + COD_CUST + "',DATE_CRT='" + fechaFile2.ToString("yyyy-MM-dd") + "',EST_ARRIVE='" + fechaEstArrivo2.ToString("yyyy-MM-dd") + "', REAL_ARR='" + fechaActArrivo2.ToString("yyyy-MM-dd") + "'," +
                    "PORT_ORIG='" + PORT_ORIG + "', PORT_DEST='" + PORT_DEST + "', VOYAGE='" + VOYAGE + "',VOYAGE_APL='" + VOYAGE_APL + "',Bl_Hijo='" + Bl_Hijo + "',BL_MASTER='" + BL_MASTER + "', SERVICE_LEVEL='" + SERVICE_LEVEL + "'," +
                    "VESSEL='" + VESSEL + "', DISPOSICION='" + DISPOSICION + "',DIAS_LIBRES='" + DIAS_LIBRES + "',NOM_COLOAD='" + NOM_COLOAD + "',INCOTER='" + INCOTER + "',INSPE_AUTO='" + INSPE_AUTO + "',SITIO_DESCARGUE='" + SITIO_DESCARGUE + "'," +
                    "TOM='" + TOM + "',AGENTE_ADUANA='" + AGENTE_ADUANA + "',PERSONA_ADUANA='" + PERSONA_ADUANA + "',VALOR_DROP='" + VALOR_DROP + "',OBSERVACIONES='" + Observaciones + "',VALOR_DEPOSITO='" + VALOR_DEPOSITO +
                    "',CNS=" + CNS + ",BLEMI_ORIG='" + BLEMI_ORIG + "',NUM_MANIFIESTO='" + NUM_MANIFIESTO + "',FEC_MANIFIESTO='" + FEC_MANIFIESTO + "',ORIGCARGA='" + ORIGCARGA + "',USUARIO_ACI='"+USUARIO_ACI+"'";

                    if (empresa.Equals("KNN"))
                    {
                        sql = sql + ", NUMERO_FORMULARIO='" + NUMERO_FORMULARIO + "', AUTO_COTINUA_VIAJE='" + AUTO_COTINUA_VIAJE + "', NOM_TRANSPORTADOR='" + NOM_TRANSPORTADOR + "', NUMERODEOTM='" + NUMERODEOTM + "'";
                    }

                    string filtro = "CODIGO='" + CODIGO + "' ";

                    if (empresa.Equals("LCH"))
                    {
                        filtro = "CODIGO='" + CODIGO + "' AND BL_MASTER='" + BL_MASTER + "' AND BL_HIJO='" + Bl_Hijo + "'";
                    }

                    DataSet anterior = new DataSet();
                    anterior = DSwbl;
                    actualizar = (string)genraldat.ActualizaDatosFile("FILECAB", sql, filtro, empresa);
                    if (actualizar == null)
                    {
                        try
                        {
                            RadGrid rg = UcGeneralGrid.RadgvGeneralGrid;
                            VALIDA_ACTIVIDADES validarArribo = new VALIDA_ACTIVIDADES();
                            VALIDA_ACTIVIDADES validarDesconsolidacion = new VALIDA_ACTIVIDADES();


                            if (rg.Items.Count > 0)
                            {
                                GridDataItem fila = rg.Items[0];
                                GridEditableItem editedItem = fila as GridEditableItem;
                                var prueba = fila.OwnerTableView;//.GetBatchColumnEditor("DIAS_ANTES");
                                GridEditableItem editer = rg.Items[0] as GridEditableItem;
                                editer.FireCommandEvent("EditAll", String.Empty);
                                string campos = UcGeneralGrid.campos;
                                string valores = UcGeneralGrid.strvaluesI;
                                string filtro2, result, solicitudLiberacion;                     
                                if (empresa.Equals("LCH") || empresa.Equals("KNN") || empresa.Equals("JAS"))
                                {
                                    var filefech_new = ConvertirStringALista(valores, USUARIO_ACI);
                                    var filefech_old = genraldat.ListarDocumentos<FILEFECH>(filefech_new[0].NUMERO, "SP_ObtenerActividades");


                                    validarArribo = validar_arribo(new List<FILEFECH> { filefech_old.FirstOrDefault(ff => ff.CODIGO == "48"), filefech_new.FirstOrDefault(fn => fn.CODIGO == "48") }, validarArribo);

                                    if(validarArribo.Validado)
                                        validarDesconsolidacion = validar_desconsolidacion(new List<FILEFECH> { filefech_old.FirstOrDefault(ff => ff.CODIGO == "66"), filefech_new.FirstOrDefault(fn => fn.CODIGO == "66") }, validarDesconsolidacion);

                                    if (validarArribo.Validado && validarDesconsolidacion.Validado)
                                    {
                                        filtro2 = UcGeneralGrid.filtroI;
                                        result = genraldat.contrucInsertarDatos(campos, valores, "FILEFECH", filtro2, "", "", "");
                                        actualizar = genraldat.InsertarQuery(result, empresa);
                                        solicitudLiberacion = actualizarLiberaciones(CODIGO, persona2.usuario);
                                    }
                                }
                                else
                                {
                                    filtro2 = UcGeneralGrid.filtroI;
                                    result = genraldat.contrucInsertarDatos(campos, valores, "FILEFECH", filtro2, "", "", "");
                                    actualizar = genraldat.InsertarQuery(result, empresa);
                                    solicitudLiberacion = actualizarLiberaciones(CODIGO, persona2.usuario);
                                    validarArribo.Validado=true;
                                    validarDesconsolidacion.Validado=true;
                                }

                                //var filefech = JsonSerializer.Serialize<FILEFECH>(valores);
                             

                            }
                            if (actualizar == null && validarArribo.Validado && validarDesconsolidacion.Validado)
                            {
                                Session["validarLiberacion"] = false;
                                UcGeneralGrid.limpiarfomulario();
                                deshabilitarLiberaciones();
                                //verificarCambios(anterior, CODIGO, persona2.usuario, empresa);
                                resultado("Ok", "ok", "Los Datos Fueron Cargados Correctamente!!");
                            }
                            else
                            {
                                if (!validarArribo.Validado)
                                {
                                    resultado("Verificar", "warning", validarArribo.Mensaje);                                  
                                }

                                else if (!validarDesconsolidacion.Validado)
                                {
                                    resultado("Verificar", "warning", validarDesconsolidacion.Mensaje);
                                }

                                else
                                    resultado("Verificar", "warning", "Error al ingresar los datos!!");
                            }
                        }
                        catch (Exception ex)
                        {
                            resultado("Verificar", "warning", "Error al ingresar los datos!!");

                        }
                    }
                    else
                    {
                        resultado("Verificar", "warning", "Error al ingresar los datos!!");

                    }
                }
                else
                {
                    sql = "SELECT [DOC_NUMDOC] FROM DOCUMENT WHERE DOCUMENTO = 'FL'";
                    DSwbl = genraldat.ConsultQuery(sql, empresa);
                    string numero = DSwbl.Tables[0].Rows[0]["DOC_NUMDOC"].ToString().Trim();

                    if (empresa.Equals("KNN"))
                    {
                        sql = "INSERT INTO [dbo].[FILECAB] (CODIGO,NUMERO,FILE_APLL,COD_CUST,DATE_CRT,EST_ARRIVE,REAL_ARR,PORT_ORIG,PORT_DEST,VOYAGE,VOYAGE_APL,Bl_Hijo,BL_MASTER,SERVICE_LEVEL,VESSEL," +
                               "DISPOSICION,DIAS_LIBRES,NOM_COLOAD,INCOTER,INSPE_AUTO,SITIO_DESCARGUE,USUARIO_ACI,TOM,AGENTE_ADUANA,PERSONA_ADUANA,VALOR_DROP,Observaciones,VALOR_DEPOSITO,CNS,NUMERO_FORMULARIO,AUTO_COTINUA_VIAJE,NOM_TRANSPORTADOR,NUMERODEOTM)" +
                               "VALUES('" + CODIGO + "','" + numero + "','" + FILE_APLL + "','" + COD_CUST + "','" + fechaFile2.ToString("yyyy-MM-dd") + "','" + fechaEstArrivo2.ToString("yyyy-MM-dd") + "','" + fechaActArrivo2.ToString("yyyy-MM-dd") + "','" + PORT_ORIG + "','" + PORT_DEST + "','" + VOYAGE + "','" +
                               VOYAGE_APL + "','" + Bl_Hijo + "','" + BL_MASTER + "','" + SERVICE_LEVEL + "','" + VESSEL + "','" + DISPOSICION + "','" + DIAS_LIBRES + "','" + NOM_COLOAD + "','" + INCOTER + "','" +
                               INSPE_AUTO + "','" + SITIO_DESCARGUE + "','" + USUARIO_ACI + "','" + TOM + "','" + AGENTE_ADUANA + "','" + PERSONA_ADUANA + "','" + VALOR_DROP + "','" + Observaciones + "','" +
                               VALOR_DEPOSITO + "','" + CNS + "','" + NUMERO_FORMULARIO + "','" + AUTO_COTINUA_VIAJE + "','" + NOM_TRANSPORTADOR + "','" + NUMERODEOTM + "')";
                    }
                    else
                    {
                        sql = "INSERT INTO [dbo].[FILECAB] (CODIGO,NUMERO,FILE_APLL,COD_CUST,DATE_CRT,EST_ARRIVE,REAL_ARR,PORT_ORIG,PORT_DEST,VOYAGE,VOYAGE_APL,Bl_Hijo,BL_MASTER,SERVICE_LEVEL,VESSEL," +
                               "DISPOSICION,DIAS_LIBRES,NOM_COLOAD,INCOTER,INSPE_AUTO,SITIO_DESCARGUE,USUARIO_ACI,TOM,AGENTE_ADUANA,PERSONA_ADUANA,VALOR_DROP,Observaciones,VALOR_DEPOSITO,CNS,NUM_MANIFIESTO,FEC_MANIFIESTO,ORIGCARGA)" +
                               "VALUES('" + CODIGO + "','" + numero + "','" + FILE_APLL + "','" + COD_CUST + "','" + fechaFile2.ToString("yyyy-MM-dd") + "','" + fechaEstArrivo2.ToString("yyyy-MM-dd") + "','" + fechaActArrivo2.ToString("yyyy-MM-dd") + "','" + PORT_ORIG + "','" + PORT_DEST + "','" + VOYAGE + "','" +
                               VOYAGE_APL + "','" + Bl_Hijo + "','" + BL_MASTER + "','" + SERVICE_LEVEL + "','" + VESSEL + "','" + DISPOSICION + "','" + DIAS_LIBRES + "','" + NOM_COLOAD + "','" + INCOTER + "','" +
                               INSPE_AUTO + "','" + SITIO_DESCARGUE + "','" + USUARIO_ACI + "','" + TOM + "','" + AGENTE_ADUANA + "','" + PERSONA_ADUANA + "','" + VALOR_DROP + "','" + Observaciones + "','" +
                               VALOR_DEPOSITO + "','" + CNS + "','" + NUM_MANIFIESTO + "','" + FEC_MANIFIESTO + "','" + ORIGCARGA + "')";
                    }
                    actualizar = genraldat.InsertarQuery(sql, empresa);
                    if (actualizar == null)
                    {
                        int numeroNuevo = Int32.Parse(numero) + 1;
                        sql = "DOC_NUMDOC=" + numeroNuevo;
                        actualizar = (string)genraldat.ActualizaDatosFile("DOCUMENT", sql, "DOCUMENTO='FL'", empresa);
                        if (actualizar == null)
                        {
                            Session["validarLiberacion"] = false;
                            UcGeneralGrid.limpiarfomulario();
                            deshabilitarLiberaciones();
                            resultado("Ok", "ok", "Los Datos Fueron Cargados Correctamente, consecutivo: " + numero);

                        }
                        else
                        {
                            resultado("Verificar", "warning", "Error al ingresar los datos!!");

                        }
                    }
                    else
                    {
                        resultado("Verificar", "warning", "Error al ingresar los datos!!");

                    }

                }

            }
        }    

        private string ObtenerObservaciones(string codigo)
        {
            var observaciones = HiddenObservaciones.Value;
            string observ1 = XRtxtObservaciones.Text;

            if (string.IsNullOrEmpty(observ1))
                return observaciones;

            string nuevaObservacion = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} {usuario} Observaciones: {observ1}";
            return string.IsNullOrEmpty(observaciones) ? nuevaObservacion : $"{nuevaObservacion}{Environment.NewLine}{observaciones}";
        }

        protected VALIDA_ACTIVIDADES validar_arribo(List<FILEFECH> valArribo, VALIDA_ACTIVIDADES validaArribo)
        {
            if ((valArribo[0].REAL != valArribo[1].REAL) && valArribo[1].REAL.Value.Year!=1900 && valArribo[1].REAL.Value.Year != 1)
            {

                if (cboSITIO_DESCARGUE.SelectedValue == "")
                {
                    validaArribo.Validado = false;
                    validaArribo.Mensaje = $"Debe completar los siguientes campos para actualizar la fecha de arribo: Muelle descargue";
                    return validaArribo;
                }

                if (RtxtNUM_MANIFIESTO.Text == "")
                {
                    validaArribo.Validado = false;
                    validaArribo.Mensaje = $"Debe completar los siguientes campos para actualizar la fecha de arribo: No.Manifiesto";
                    return validaArribo;
                }

                if (Convert.ToDateTime(RdteFEC_MANIFIESTO.SelectedDate).ToString("yyyy-MM-dd") == "0001-01-01" || Convert.ToDateTime(RdteFEC_MANIFIESTO.SelectedDate).ToString("yyyy-MM-dd") == "1900-01-01" || Convert.ToDateTime(RdteFEC_MANIFIESTO.SelectedDate).Year==1900)
                {
                    validaArribo.Validado = false;
                    validaArribo.Mensaje = $"Debe completar los siguientes campos para actualizar la fecha de arribo: Fecha manifiesto";
                    return validaArribo;
                }

                if (cboORIGCARGA.SelectedValue == "")
                {
                    validaArribo.Validado = false;
                    validaArribo.Mensaje = $"Debe completar los siguientes campos para actualizar la fecha de arribo: Bandera";
                    return validaArribo;
                }

                if(Convert.ToDateTime(valArribo[1].REAL)> DateTime.Now)
                {
                    validaArribo.Validado = false;
                    validaArribo.Mensaje = $"La fecha de arribo no puede ser mayor a la fecha actual";
                    return validaArribo;
                }

                if (Convert.ToDateTime(valArribo[1].REAL).Hour==0 && Convert.ToDateTime(valArribo[1].REAL).Minute==0)
                {
                    validaArribo.Validado = false;
                    validaArribo.Mensaje = $"La hora de la fecha de arribo no es valida";
                    return validaArribo;
                }

                if (Convert.ToDateTime(valArribo[1].REAL).Year<2024)
                {
                    validaArribo.Validado = false;
                    validaArribo.Mensaje = $"La fecha de arribo no es valida";
                    return validaArribo;
                }
            }
            validaArribo.Validado = true;
            validaArribo.Mensaje = "";
            return validaArribo;
        }

        protected VALIDA_ACTIVIDADES validar_desconsolidacion(List<FILEFECH> valDesconsolidacion, VALIDA_ACTIVIDADES validaDesconsolidacion)
        {
            if (valDesconsolidacion[0] != null && valDesconsolidacion[1] != null)
            {
                if ((valDesconsolidacion[0].REAL != valDesconsolidacion[1].REAL) && (valDesconsolidacion[1].REAL.Value.Year != 1 && valDesconsolidacion[1].REAL.Value.Year!=1900))
                {

                    if (Convert.ToDateTime(valDesconsolidacion[1].REAL) > DateTime.Now)
                    {
                        validaDesconsolidacion.Validado = false;
                        validaDesconsolidacion.Mensaje = $"La fecha de desconsolidacion no puede ser mayor a la fecha actual";
                        return validaDesconsolidacion;
                    }

                    if (Convert.ToDateTime(valDesconsolidacion[1].REAL).Hour == 0 && Convert.ToDateTime(valDesconsolidacion[1].REAL).Minute == 0)
                    {
                        validaDesconsolidacion.Validado = false;
                        validaDesconsolidacion.Mensaje = $"La hora de la fecha de desconsolidacion no es valida";
                        return validaDesconsolidacion;
                    }

                    if (Convert.ToDateTime(valDesconsolidacion[1].REAL).Year < 2024)
                    {
                        validaDesconsolidacion.Validado = false;
                        validaDesconsolidacion.Mensaje = $"La fecha de valDesconsolidacion no es valida";
                        return validaDesconsolidacion;
                    }
                }
            }
            validaDesconsolidacion.Validado = true;
            validaDesconsolidacion.Mensaje = "";
            return validaDesconsolidacion;
        }

        protected void verificarCambios(DataSet datos, string codigo, string usuario, string empresa)
        {
            DataSet ds = new DataSet();
            DataSet observaciones = new DataSet();
            string sql = "";
            sql = "SELECT * FROM FILECAB WHERE CODIGO = '" + codigo + "'";
            ds = genraldat.ConsultQuery(sql, empresa);
            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
            {
                string columna = datos.Tables[0].Columns[i].ToString().Trim();
                string dato1 = datos.Tables[0].Rows[0][columna].ToString().Trim();
                string dato2 = ds.Tables[0].Rows[0][columna].ToString().Trim();
                string fecha1 = "";
                string fecha2 = "";
                DateTime date;
                if (dato1.Contains("12:00:00 p. m.") || dato1.Contains("12:00:00 a. m."))
                {
                    date = Convert.ToDateTime(dato1.ToString());
                    fecha1 = date.ToString("dd/MM/yyyy").Trim();
                    date = Convert.ToDateTime(dato2.ToString());
                    fecha2 = date.ToString("dd/MM/yyyy").Trim();
                    if (fecha1 == fecha2)
                    {
                        dato2 = dato1;
                    }
                }
                if (!dato1.Equals(dato2) && !columna.Equals("OBSERVACIONES") && !dato2.Equals("0") && !dato2.Equals("0,00") && !dato1.Equals("") && !dato1.Equals(null))
                {
                    observaciones = genraldat.ConsultQuery("SELECT OBSERVACIONES FROM FILECAB WHERE CODIGO = '" + codigo + "'", empresa);
                    string cadObervaciones = observaciones.Tables[0].Rows[0]["OBSERVACIONES"].ToString().Trim();

                    switch (columna)
                    {
                        case "COD_CUST":
                            columna = "Nit Cliente";
                            break;
                        case "DATE_CRT":
                            columna = "Fecha del File";
                            break;
                        case "PORT_ORIG":
                            columna = "Puerto Origen";
                            break;
                        case "PORT_DEST":
                            columna = "Puerto Destino";
                            break;
                        case "EST_ARRIVE":
                            columna = "Fecha Estimada de Arrivo";
                            break;
                        case "VOYAGE":
                            columna = "Viaje";
                            break;
                        case "VESSEL":
                            columna = "Buque";
                            break;
                        case "CNS":
                            columna = "OTM";
                            break;
                        case "VOYAGE_APL":
                            columna = "Linea Maritima";
                            break;
                        case "FILE_APLL":
                            columna = "Cliente ID";
                            break;
                        case "BL_MASTER":
                            columna = "BL MASTER";
                            break;
                        case "NOM_COLOAD":
                            columna = "Nombre Coloader";
                            break;
                        case "DISPOSICION":
                            columna = "Disposición";
                            break;
                        case "DIAS_LIBRES":
                            columna = "Dias Libres";
                            break;
                        case "USUARIO_ACI":
                            columna = "Usuario";
                            break;
                        case "SERVICE_LEVEL":
                            columna = "Service";
                            break;
                        case "INSPE_AUTO":
                            columna = "Inspección";
                            break;
                        case "SITIO_DESCARGUE":
                            columna = "Muelle Descargue";
                            break;
                        case "AGENTE_ADUANA":
                            columna = "Agente Aduana";
                            break;
                        case "VALOR_DEPOSITO":
                            columna = "Valor Deposito";
                            break;
                        case "VALOR_DROP":
                            columna = "Valor Drop";
                            break;
                        case "PERSONA_ADUANA":
                            columna = "Persona Aduana";
                            break;
                        case "REAL_ARR":
                            columna = "Fecha Actual Arrivo";
                            break;
                        case "INCOTER":
                            columna = "Incoterm";
                            break;
                        case "TOM":
                            columna = "Modalidad";
                            break;
                        default:
                            break;
                    }

                    sql = "UPDATE [dbo].[FILECAB] SET OBSERVACIONES = '" + DateTime.Now + " - " + usuario + " " + columna + " = " + dato2 + " " + Environment.NewLine + cadObervaciones + "' WHERE CODIGO='" + codigo + "'";
                    genraldat.ActualizaDatos(sql, empresa);
                }
            }
        }

        public void resultado(string titulo, string icono, string texto)
        {
            RNotifi.Animation = NotificationAnimation.Slide;
            RNotifi.Title = titulo;
            RNotifi.ContentIcon = icono;
            RNotifi.Text = texto;
            RNotifi.Show();

        }

        protected void Btnuevo_Click(object sender, EventArgs e)
        {
            Session["validarLiberacion"] = false;
            Session["descarga"] = false;
            UcGeneralGrid.limpiarfomulario();
            deshabilitarLiberaciones();
        }

        protected string actualizarLiberaciones(string codigo, string usuario)
        {
            DataSet DSwbl = new DataSet();
            string resultado = "";
            DSwbl = genraldat.ConsultQuery("SELECT NUMERO FROM FILECAB WHERE CODIGO = '" + codigo + "'", empresa);
            if (DSwbl.Tables[0].Rows.Count > 0)
            {
                string numero = DSwbl.Tables[0].Rows[0]["NUMERO"].ToString().Trim();
                string descripcion = "";
                DSwbl = genraldat.ConsultQuery("SELECT REAL,DESCRIP FROM FILEFECH WHERE NUMERO = '" + numero.Trim() + "'" + " AND CODIGO=63", empresa);
                if (DSwbl.Tables[0].Rows.Count > 0)
                {
                    DateTime date = Convert.ToDateTime(DSwbl.Tables[0].Rows[0]["REAL"].ToString());
                    descripcion = DSwbl.Tables[0].Rows[0]["DESCRIP"].ToString();
                    string fechaSolicitud = date.ToString("dd/MM/yyyy").Trim();
                    if (fechaSolicitud == "01/01/1900" && XRCpruebabox.Checked)
                    {
                        actualizarFechasFileFech(DSwbl, codigo, "63", usuario, numero, descripcion);
                    }
                    else
                    {
                        DSwbl = genraldat.ConsultQuery("SELECT REAL,DESCRIP FROM FILEFECH WHERE NUMERO = '" + numero.Trim() + "'" + " AND CODIGO=64", empresa);
                        if (DSwbl.Tables[0].Rows.Count > 0)
                        {
                            date = Convert.ToDateTime(DSwbl.Tables[0].Rows[0]["REAL"].ToString());
                            descripcion = DSwbl.Tables[0].Rows[0]["DESCRIP"].ToString();
                            string fechaConfirmacion = date.ToString("dd/MM/yyyy").Trim();
                            if (fechaConfirmacion == "01/01/1900" && XRCheckBox2.Checked)
                            {
                                actualizarFechasFileFech(DSwbl, codigo, "64", usuario, numero, descripcion);
                            }

                        }
                    }

                }

            }
            return resultado;
        }

        protected void actualizarFechasFileFech(DataSet datos, string codigoFile, string codigoFileFech, string usuario, string numero, string descrip)
        {
            string sql = "";
            datos = genraldat.ConsultQuery("SELECT OBSERVACIONES FROM FILECAB WHERE CODIGO = '" + codigoFile + "'", empresa);
            string observaciones = datos.Tables[0].Rows[0]["OBSERVACIONES"].ToString().Trim();
            sql = "UPDATE [dbo].[FILECAB] SET OBSERVACIONES = '" + DateTime.Now + " - " + usuario + " " + descrip + " " + Environment.NewLine + observaciones + "' WHERE CODIGO='" + codigoFile + "'";
            genraldat.ActualizaDatos(sql, empresa);
            string format = "yyyy-MM-dd HH:mm:ss";    // modify the format depending upon input required in the column in database                             
            DateTime fecha2 = DateTime.Now;
            sql = "UPDATE [dbo].[FILEFECH] SET REAL = '" + fecha2.ToString(format) + "', USUARIO_ACI='" + usuario + "' WHERE NUMERO='" + numero.Trim() + "'" + " AND CODIGO='" + codigoFileFech + "'";
            string resultado = genraldat.ActualizaDatos(sql, empresa);
        }

        protected void BtnAdjuntarArchivos(object sender, EventArgs e)
        {
            if (RtxtCODIGO.Text != "")
            {
                string codigo = RtxtCODIGO.Text;
                string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
                string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
                string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
                string emp = empresa.ToString().Trim();
                string ruta = urlserver + "/ModFact/frmAdjuntar.aspx?" + qsempresa + "&codigo=" + codigo + "&nombreruta=" + NombreRuta + "&empresa2=" + emp;
                string myScript = @"function openPopUp()
                     {
                       var popup;
                       popup=window.open(""" + ruta + @""", ""My Window"", ""height =300,width =1000"");
                     }";
                ScriptManager.RegisterStartupScript(this, typeof(Page), "script", myScript, true);

                ClientScript.RegisterStartupScript(GetType(), "MostrarVentana", "openPopUp();", true);
            }
            else
            {
                RNotifi.Title = "No se encuentra informacion del File: ";
                RNotifi.Show();

            }

        }
        protected void ImgcrearHBL_Click(object sender, ImageClickEventArgs e)
        {
            genraldat = new GeneralDAO();
            Session["descarga"] = false;
            Session["buscar"] = true;
            string consulta = "";

            consulta = "BL_ORIG='" + RtxtBl_Hijo.Text + "'";
            DataSet dt = new DataSet();
            dt = genraldat.ConsultGen("BL", "*", consulta, empresa);

            if (dt.Tables[0].Rows.Count > 0)
            {
                RNotifi.Animation = NotificationAnimation.Slide;
                RNotifi.Title = "Revisar";
                RNotifi.ContentIcon = "warning";
                RNotifi.Text = "El BL ya existe!";
                RNotifi.Show(); ;
            }
            else
            {
                genraldat = new GeneralDAO();
                DataTable dtbl = new DataTable();
                GeneralDTO paramdto = new GeneralDTO();

                GeneralDTO gd = new GeneralDTO();
                IList<GeneralDTO> gdt = new List<GeneralDTO>();
                IList<GeneralDTO> gdtupt = new List<GeneralDTO>();
                gd = new GeneralDTO();
                gd.parametro = "bl";
                gd.valor = RtxtBl_Hijo.Text;
                gd.tipo = DbType.String;
                gdtupt.Add(gd);


                gd = new GeneralDTO();
                gd.parametro = "numfile";
                gd.valor = RtxtCODIGO.Text.Trim();
                gd.tipo = DbType.String;
                gdtupt.Add(gd);


                dtbl = genraldat.ListarGeneral(gdtupt, "Sp_Genera_bl_File", empresa);
                //valida = dtbl.Rows[0][""].ToString();
                if (dtbl.Rows.Count == 0)
                {
                    dt = genraldat.ConsultGen("BL", "*", consulta, empresa);
                    visualizarBL(dt);
                }
                else
                {
                    RNotifi.Animation = NotificationAnimation.Slide;
                    RNotifi.Title = "Revisar";
                    RNotifi.ContentIcon = "warning";
                    RNotifi.Text = "El BL no pudo ser creado";
                    RNotifi.Show(); ;
                }
            }
        }

        protected void cboAGENTE_ADUANA_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //string cboid = ((RadComboBox)sender).SelectedValue.ToString();


            //if (cboid == "0")
            //{
            //    try
            //    {
            //        cboAGENTE_ADUANA.Text = string.Empty;
            //        cboAGENTE_ADUANA.SelectedValue = "-1";
            //        cboAGENTE_ADUANA.ClearSelection();

            //        RadWindow3.VisibleOnPageLoad = true;
            //        RadWindow3.Modal = true;

            //    }
            //    catch (Exception ex)
            //    {
            //        RNotifi.Show($"Error al guardar el agente {ex.Message}");
            //    }
            //}

        }

        protected void cboAGENTE_ADUANA_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox rcb = (RadComboBox)sender;
            List<AGENTE_ADUANA> agentes = Get_Lista_Cbo<AGENTE_ADUANA>(e.Text, rcb, "NOMBRE_AGENTE", "ID_AGENTE", "SP_Listar_AgenteAduana");
            //AGENTE_ADUANA nuevo_agente = new AGENTE_ADUANA { ID_AGENTE = "0", NIT_AGENTE = string.Empty, NOMBRE_AGENTE = "AGREGAR NUEVO ELEMENTO" };
            //agentes.Add(nuevo_agente);
            CargarCombo(rcb, agentes, "ID_AGENTE", "NOMBRE_AGENTE");

        }

        protected List<T> Get_Lista_Cbo<T>(string filtro, RadComboBox cbo, string descrip, string codigo, string sp)
        {
            try
            {
                filtro = filtro == null ? string.Empty : filtro;
                List<T> documentos = genraldat.ListarDocumentos<T>(filtro.ToString().Trim(), sp);
                List<T> documentos2 = new List<T>();
                foreach (T doc in documentos)
                {
                    PropertyInfo prop = typeof(T).GetProperty(codigo);
                    PropertyInfo prop2 = typeof(T).GetProperty(descrip);

                    if (prop != null)
                    {
                        string docCodigo = prop.GetValue(doc) as string;
                        string docDescrip = prop2.GetValue(doc) as string;
                        prop.SetValue(doc, docCodigo);
                        prop2.SetValue(doc, docDescrip.Trim());

                        documentos2.Add(doc);
                    }
                }

                return documentos2;
            }
            catch (Exception)
            {
                return null;
            }
        }

        protected void CargarCombo<T>(RadComboBox cbo, List<T> list, string datavalue, string datatext)
        {
            try
            {
                cbo.Items.Clear();
                cbo.DataSource = list;
                cbo.DataValueField = datavalue;
                cbo.DataTextField = datatext;
                cbo.DataBind();
            }
            catch (Exception)
            {

            }
        }

        //protected void CargarCboAgente(string id_agente)
        //{
        //    List<AGENTE_ADUANA> agentes=null;
        //    try
        //    {
        //        agentes = Get_Lista_Cbo<AGENTE_ADUANA>(id_agente, cboAGENTE_ADUANA, "NOMBRE_AGENTE", "ID_AGENTE", "SP_Listar_AgenteAduana");
        //        CargarCombo(cboAGENTE_ADUANA, agentes, "ID_AGENTE", "NOMBRE_AGENTE");
        //        cboAGENTE_ADUANA.SelectedValue = id_agente;               
        //        cboAGENTE_ADUANA.Text = agentes[0].NOMBRE_AGENTE;
        //        agente = agentes[0].NOMBRE_AGENTE;
        //        Session["id_agente"] = null;
        //    }
        //    catch (Exception ex)
        //    {                

        //    }
        //}

        //protected void btn_add_agente_Click(object sender, EventArgs e)
        //{          
        //    try
        //    {
        //        AGENTE_ADUANA agente_aduana = new AGENTE_ADUANA
        //        {
        //            ID_AGENTE = "0",
        //            NOMBRE_AGENTE = rdtxtNOM_AGENTE.Text.ToString().Trim(),
        //            NIT_AGENTE = rdtxtNIT_AGENTE.Text.ToString().Trim()
        //        };
        //        DataSet ds = genraldat.ConsultQuery($"SELECT 1 FROM AGENTE_ADUANA WHERE NIT_AGENTE='{agente_aduana.NIT_AGENTE}'", empresa);
        //        if (ds.Tables[0].Rows.Count > 0)
        //        {
        //            RNotifi.Show("El agente ya existe, debe seleccionarlo en la lista");   
        //            RadWindow3.Modal = true;
        //            agente_aduana = null;
        //            Session["id_agente"] = null;
        //        }
        //        else
        //        {
        //            genraldat.InsertarRegistro(agente_aduana, "Key_agencia.dbo.AGENTE_ADUANA");            
        //            string id_agente = genraldat.ConsultQuery("SELECT MAX(CONVERT(INT,ID_AGENTE)) ID_AGENTE FROM AGENTE_ADUANA", empresa).Tables[0].Rows[0]["ID_AGENTE"].ToString().Trim();
        //            Session["id_agente"] = id_agente;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        RNotifi.Show($"Error al guardar los datos: {ex.Message}");

        //    }

        //}

        protected void img_adicionar_Click(object sender, ImageClickEventArgs e)
        {
            RadWindow3.VisibleOnPageLoad = true;
            RadWindow3.Modal = true;
        }

        protected void RtxtNUM_MANIFIESTO_TextChanged(object sender, EventArgs e)
        {
            if (num_manifiesto.Equals(string.Empty))
            {
                num_manifiesto = $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} No. manifiesto: {((RadTextBox)sender).Text.Trim()}";
                new_observ1 += Environment.NewLine + num_manifiesto;
            }
            else
            {
                new_observ1.Replace(num_manifiesto, $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} No. manifiesto: {((RadTextBox)sender).Text.Trim()}");
                num_manifiesto = $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} No. manifiesto: {((RadTextBox)sender).Text.Trim()}";
            }
        }

        protected void RdteFEC_MANIFIESTO_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            if (fec_manifiesto.Equals(string.Empty))
            {
                fec_manifiesto = $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} Fecha manifiesto: {((RadDateTimePicker)sender).SelectedDate.ToString().Trim()}";
                new_observ1 += Environment.NewLine + fec_manifiesto;
            }
            else
            {
                new_observ1.Replace(fec_manifiesto, $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} Fecha manifiesto: {((RadDateTimePicker)sender).SelectedDate.ToString().Trim()}");
                fec_manifiesto = $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} Fecha manifiesto: {((RadDateTimePicker)sender).SelectedDate.ToString().Trim()}";
            }
        }

        protected void cboORIGCARGA_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (bandera.Equals(string.Empty))
            {
                bandera = $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} Bandera: {((RadComboBox)sender).Text.Trim()}";
                new_observ1 += Environment.NewLine + bandera;
            }
            else
            {
                new_observ1.Replace(bandera, $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} Bandera: {((RadComboBox)sender).Text.Trim()}");
                bandera = $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} Bandera: {((RadComboBox)sender).Text.Trim()}";
            }
        }

        static List<FILEFECH> ConvertirStringALista(string data, string persona)
        {
            List<FILEFECH> registros = new List<FILEFECH>();

            // Expresión regular para extraer valores entre paréntesis
            string pattern = @"\('([^']*)','([^']*)',(\d+),'([^']*)','([^']*)','([^']*)','([^']*)','([^']*)','([^']*)','([^']*)'\)";
            MatchCollection matches = Regex.Matches(data, pattern);

            foreach (Match match in matches)
            {
                registros.Add(new FILEFECH
                {
                    DOCUMEN = match.Groups[1].Value,
                    NUMERO = match.Groups[2].Value,
                    NUM_ITEM = int.Parse(match.Groups[3].Value).ToString(),
                    CODIGO = match.Groups[4].Value,
                    DESCRIP = match.Groups[5].Value,
                    ESTIMADA = ConvertirFecha(match.Groups[6].Value),
                    REAL = ConvertirFecha(match.Groups[7].Value),
                    ALARMA = match.Groups[8].Value,
                    MOSTRAR = match.Groups[9].Value,
                    OBSERVACIO = match.Groups[10].Value,
                    BLOQUEAR=0,
                    USUARIO_ACI=persona                    
                });
            }

            return registros;
        }

        static DateTime ConvertirFecha(string fecha)
        {         
            if (fecha == "01-01-1900 00:00:00")
                return DateTime.MinValue; 
            return DateTime.ParseExact(fecha, "MM-dd-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
        }

        protected void cboSITIO_DESCARGUE_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (muelle_des.Equals(string.Empty))
            {
                muelle_des = $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} Muelle descargue: {((RadComboBox)sender).Text.Trim()}";
                new_observ1 += Environment.NewLine + muelle_des;
            }
            else
            {
                new_observ1.Replace(muelle_des, $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} Muelle descargue: {((RadComboBox)sender).Text.Trim()}");
                muelle_des = $"{DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss")} {usuario} Muelle descargue: {((RadComboBox)sender).Text.Trim()}";
            }
            
        }
    }
}
