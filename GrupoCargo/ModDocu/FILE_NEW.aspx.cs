using AjaxControlToolkit.HtmlEditor.ToolbarButtons;
using Fam.Entidades;
using GoogleApi.Entities.Maps.AerialView.Common;
using GoogleApi.Entities.Maps.Routes.Common;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Microsoft.SharePoint.Client;
using ReportesCargo.ModFact;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Web.UI.Calendar;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;
using UsuarioDTO = GrupoCargo.GeneralEntid.UsuarioDTO;
namespace GrupoCargo.ModDocu
{
    public partial class FILE_NEW : System.Web.UI.Page
    {
        string empresa = "";
        private GeneralDAO genraldat;
        DataTable CargaTable, CargosTable, DocumentosTable, ActividadesTable, FacturasTable;
        protected void Page_Load(object sender, EventArgs e)

        {
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(System.Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            if (cboCOD_CUST.SelectedValue == "")
            {
                cboCOD_CUST.SelectedValue = "0";
            }

            UsuarioDTO persona1 = (UsuarioDTO)Session["Persona"];
            string script = @"<script>
                function OnDateSelected(sender, e)
                {
                    var se = sender._clientStateFieldID;
                    var index = se.replace('ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl', '').replace('_REAL_ClientState', '').replace('_ESTIMADA_ClientState','');
                    document.getElementById('ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl' + index + '_USUARIO_ACI').value = '" + persona1.usuario.ToUpper() + @"'
                }


            </script> ";
            //document.getElementById('ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl04_ChkDel').style.visibility = 'hidden';
            Page.ClientScript.RegisterStartupScript(this.GetType(), "OnDateSelected", script);

            genraldat = new GeneralDAO();

            if (!IsPostBack)
            {
                RdteDATE_CRT.SelectedDate = DateTime.Now;
                Session["observacion"] = null;

                InicializarTablas();
                //BindDetalleCarga();
                //BindDetalleCargos();
                //BindRelacionDocumentos();

                //BindActividades();
                //BindFacturas();
            }
            else
            {
                if (!string.IsNullOrEmpty(RtxtCODIGO.Text) && !string.IsNullOrEmpty(RtxtNUMERO.Text) && gvDetalleCargos.Rows.Count == 0)
                {
                    RtxtCODIGO_TextChanged(RtxtCODIGO, EventArgs.Empty);
                }
            }

            Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadAsyncUpload rasl = (RadAsyncUpload)contr.FindControl("UcGeneralGrid").FindControl("RadAsyncUpadjun");

            var prueba123 = Request.Form["__EVENTTARGET"];
            //if (XRtxtObservaciones.Text.Trim() != "" && cboDISPOSICION.Text.Trim() != "")
            if (XRtxtObservaciones.Text.Trim() != "")
            {

                RtxtObservaciones.Text = DateTime.Now + " - " + persona1.usuario + " - " + XRtxtObservaciones.Text.Trim() + Environment.NewLine + RtxtObservaciones.Text;
                XRtxtObservaciones.Text = "";
            }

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

            CargarPropiedades();

        }


        protected void Page_Init(object sender, EventArgs e)
        {
            UsuarioDTO persona1 = (UsuarioDTO)Session["Persona"];

            UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";POF=" + cboPORT_DEST.Text + ";POV=" + cboPORT_ORIG.Text;
        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboCOD_CUST, "TER_RAZONS", "");
            UcGeneralControl.Cargarlista("CODEISO", "PORT_ORIG", "NMB", "PUERTO", cboPORT_ORIG);
            //UcGeneralControl.Cargarlista("CODDIAN", "PORT_ORIG", "NOMBRE", "LUGAREMB_DIAN", cboPORT_ORIG);
            UcGeneralControl.Cargarlista("CODEISO", "PORT_DEST", "NMB", "PUERTO", cboPORT_DEST);
            //UcGeneralControl.Cargarlista("CODDIAN", "PORT_DEST", "NOMBRE", "LUGAREMB_DIAN", cboPORT_DEST);
            UcGeneralControl.Cargarlista("CODIGO", "DISPOSICION", "NOMBRE", "Disposicion_carga", cboDISPOSICION);
            UcGeneralControl.Cargarlista("CODIGO", "INSPE_AUTO", "DESCRIP", "TBL_INSPECCION", cboINSPE_AUTO);
            UcGeneralControl.Cargarlista("lna", "VOYAGE_APL", "NOL", "LINEAMAR", cboVOYAGE_APL);
            UcGeneralControl.Cargarlista("COD_VEND", "COD_VEND", "NOMBRE", "VENDEDOR", cboCOD_VEND);
            UcGeneralControl.Cargarlista("CODIGO", "OPERATIVO", "NOMBRE", "OPERATIVO", cboOPERATIVO);
            UcGeneralControl.Cargarlista("CODIGO", "AIR_ORIG", "DESCRIPC", "CIUDAD", cboAIR_ORIG);
            UcGeneralControl.Cargarlista("CODIGO", "AIR_DEST", "DESCRIPC", "CIUDAD", cboAIR_DEST);
            UcGeneralControl.Cargarlista("CODIGO", "INCOTER", "NOMBRE", "INCOTERM", cboINCOTER);
            UcGeneralControl.Cargarlista("SIGLA_MOD", "SIGLA_MOD", "SIGLA_MOD", "MODLCNTR", cboTOM);
            //UcGeneralControl.Cargarlista("CODIGO", "BQ_MADRE", "DESCRIP", "TIPFILE", XcboBQ_MADRE);
            //UcGeneralControl.Cargarlista("rtrim(tercero) as info", "TERCERO + ' - '+TER_RAZONS AS TER_RAZONS ", "TERCEROS", cboCOD_CUST, true);

            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboCLT, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboNTF, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboCONSIG, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboFWDAGREFER, true);

            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            //llenarcomboxmanu();
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            //RtxtCODIGO.ReadOnly = true;
            RtxtSITIO_DESCARGUE.ReadOnly = true;
            RtxtUSUARIO_ACI.ReadOnly = true;
            RtxtBLEMI_ORIG.Visible = false;
            XRtxtUsuario.Visible = false;
            RtxtDOCUMEN.Visible = false;

            XcboBQ_MADRE.Items.Clear();
            XcboBQ_MADRE.DataSource = genraldat.ConsultGen("TIPFILE", "RTRIM(CODIGO)AS CODIGO,DESCRIP", empresa);
            XcboBQ_MADRE.DataTextField = "DESCRIP";
            XcboBQ_MADRE.DataValueField = "CODIGO";
            XcboBQ_MADRE.DataBind();

            if (RtxtCODIGO.Text.Trim() != "")
            {
                string tipo_file = RtxtCODIGO.Text.Substring(3, 1);
                XcboBQ_MADRE.SelectedValue = tipo_file;
                XcboBQ_MADRE.Enabled = false;
            }
            Control contr2 = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadGrid grv = (RadGrid)contr2.FindControl("UcGeneralControl").FindControl("RadgvGeneral");
            var llaves2 = grv.MasterTableView.DataKeyValues;
            //yy
            if (llaves2.Count == 1)
            {
                foreach (Telerik.Web.UI.DataKey i in llaves2)
                {
                    string llaveValor = i["NUMERO"].ToString().Trim();
                    DataSet DSwbl2 = new DataSet();
                    DataSet DSwbl3 = new DataSet();
                    genraldat = new GeneralDAO();
                    empresa = genraldat.DesEncriptarQurEmp(System.Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    string url;
                    if (empresa == "KEY")
                    {
                        url = "tracking.agpagencia.com/KEY/";
                    }
                    else if (empresa == "BVL")
                    {
                        url = "tracking.bvlcolombia.com/BVL/";
                    }
                    else if (empresa == "OVERSEAS")
                    {
                        url = "tracking.overseas.com.co/OVS/";
                    }
                    else if (empresa == "ULS")
                    {
                        url = "tracking.ulscargo.com/ULS/";
                    }
                    else
                    {
                        url = "tracking.bvlcolombia.com/BVL/";
                    }
                    string sql;
                    if (Request.QueryString["NUMERO"] != null && !IsPostBack)
                    {
                        llaveValor = Request.QueryString["NUMERO"].ToString().Trim();
                        sql = "SELECT CODIGO FROM FILECAB WHERE NUMERO = '" + llaveValor + "'";
                    }
                    else
                    {
                        sql = "SELECT CODIGO FROM FILECAB WHERE NUMERO = '" + llaveValor + "'";
                        Cargar_info_Grillas(llaveValor);
                    }
                    DSwbl2 = genraldat.ConsultQuery(sql, empresa);
                    int validar2 = DSwbl2.Tables[0].Rows.Count;
                    if (validar2 > 0)
                    {
                        string file = DSwbl2.Tables[0].Rows[0]["CODIGO"].ToString().Trim();
                        sql = "SELECT COD_CUST FROM FILECAB WHERE CODIGO= '" + file + "'";
                        DSwbl3 = genraldat.ConsultQuery(sql, empresa);
                        validar2 = DSwbl3.Tables[0].Rows.Count;
                        if (validar2 > 0)
                        {
                            if (DSwbl3.Tables[0].Rows[0]["COD_CUST"].ToString().Trim() != null && DSwbl3.Tables[0].Rows[0]["COD_CUST"].ToString().Trim() != "")
                            {


                                if (!IsPostBack)
                                {
                                    LinkButton1.Text = "";
                                }

                                if (Request.QueryString["NUMERO"] != null || IsPostBack)
                                {
                                    string urlserver = "http://";
                                    int valor1 = 333333333;
                                    string nit1 = DSwbl3.Tables[0].Rows[0]["COD_CUST"].ToString().Trim();
                                    if (nit1.All(char.IsNumber))
                                    {
                                        double valor2 = double.Parse(nit1);
                                        double valor3 = valor1 + valor2;
                                        string nit = valor3.ToString();
                                        string ruta = urlserver + url + "TrackFile?file=" + file + "&nit=" + nit;
                                        LinkButton1.Text = ruta;
                                    }
                                    else
                                    {
                                        LinkButton1.Text = "";
                                    }
                                }
                            }
                            else
                            {
                                LinkButton1.Text = "";
                            }
                        }

                    }
                }
            }
            else
            {
                LinkButton1.Text = "";
            }

            if (btnCorreo.Visible == true)
            {
                //carga poput de la pagina para enviar Email             
                string QueryStringparam = "";
                string empresa = genraldat.DesEncriptarQurEmp(System.Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                string qsempresa = "EMPRESA=" + empresa;
                if (Session["DatakeyCabeza"] != null)
                {
                    QueryStringparam = Session["DatakeyCabeza"].ToString().Trim();

                    QueryStringparam = QueryStringparam + "&" + qsempresa;
                }
                else
                {
                    QueryStringparam = "?" + qsempresa;
                }

                string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
                string protocol = HttpContext.Current.Request.Url.Scheme;
                string urlserver = HttpContext.Current.Request.Url.Authority;
                string ruta = $"{protocol}://{urlserver}/Email/EnviarEmailGen.aspx{QueryStringparam}&nombreruta={NombreRuta}";
                string myScript = @"<script type='text/javascript'>
                     function ShowExisting1()
                     {
                       window.radopen(""" + ruta + @""", 'RadWindow1', 1300, 930); 
                     }
                  </script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting1", myScript);
            }

        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void FlstListaRuta_SelectedIndexChanged(object sender, EventArgs e)
        {
            var ConsulKey = Session["ConsulWher"].ToString().Replace("AND", ",").Split(',');
            DataSet codigo = new DataSet();
            var KEY = ConsulKey[1].Split('=');
            if (XRchkDescarga.Checked == true)
            {
                string nfile = FlstListaRuta.SelectedValue;
                var ext = FlstListaRuta.SelectedValue.Split('.');
                string llave = "CODIGO";// Session["idCabeza"].ToString();
                string extension = Path.GetExtension(nfile);
                Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
                RadGrid grv = (RadGrid)contr.FindControl("UcGeneralControl").FindControl("RadgvGeneral");
                Response.ClearContent();
                Response.Clear();


                //GridEditableItem item = grv.MasterTableView.Items[0] as GridEditableItem;

                string llaveValor = KEY[1].ToString().Trim().Replace("'", ""); //item.GetDataKeyValue(llave).ToString().Trim();
                string sql = "SELECT CODIGO FROM FILECAB WHERE NUMERO= '" + llaveValor + "'";
                codigo = genraldat.ConsultQuery(sql, empresa);
                int validarCod = codigo.Tables[0].Rows.Count;
                if (validarCod > 0)
                {
                    string llavecod = codigo.Tables[0].Rows[0]["CODIGO"].ToString().Trim();
                    Response.ContentType = "application/" + extension;// ext[1].ToString(); //+ ext[1].ToString();
                    Response.AppendHeader("content-disposition", "inline; filename=" + nfile);
                    string NombreRutaPag = "ArchivosFile";
                    //Response.WriteFile(Server.MapPath("~/DATOS" + empresa + "/FILEKeyLog/" + llaveValor + "/" + nfile));
                    string RUTA = Server.MapPath("~/DATOS" + empresa + "/" + NombreRutaPag + "/" + llavecod + "/" + nfile);   // TRAER DE FLA RUTA DE AGP               
                    Response.TransmitFile(RUTA);
                    Response.Flush();

                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    Response.ClearContent();
                    Response.Clear();

                    FlstListaRuta.ClearSelection();
                    //RtxtObservaciones.Text = "adada";
                    //Response.Close();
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
            if (NumeroBL != "")
            {
                genraldat = new GeneralDAO();
                // var llaves = RadgvFILE.MasterTableView.DataKeyNames;

                Session["buscar"] = true;
                //GridEditableItem item = e.Item as GridEditableItem;
                string llaveValor = "";
                string consulta = "";
                string consultaQ = "";
                string consulidCabeza = "";
                consulta = "BL_ORIG='" + NumeroBL + "'";
                DataSet dt = new DataSet();
                dt = genraldat.ConsultGen("BL", "*", consulta, empresa);
                if (dt.Tables[0].Rows.Count > 0)
                {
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

                    //Response.Redirect("~/ModDocu/frmFILE.aspx?EMPRESA=" + empresa);

                    Response.Redirect("~/ModDocu/frmBL.aspx?EMPRESA=" + genraldat.EncriptarQurEmp(empresa));
                }
                else
                {
                    RNotifi.Animation = NotificationAnimation.Slide;
                    RNotifi.Title = "Revisar";
                    RNotifi.ContentIcon = "warning";
                    RNotifi.Text = "No se Encontro Información para el BL Consultado";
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

        protected void ImbBuscarHBL_Click(object sender, ImageClickEventArgs e)
        {
            BuscarBL(RtxtBl_Hijo.Text.Trim());
        }

        protected void IBtnAgregaDetCargo_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            agregardetallecago();
        }

        void agregardetallecago()
        {
            string query = "";
            int cotiza = System.Convert.ToInt32(RtxtNUM_QUOTE.Text);       //validar si la cotizacion es del tarifario nuevo
            if (cotiza < 30000)
            {
                query = @" SELECT ROW_NUMBER() OVER(ORDER BY NUM_ITEM ASC) NUM_ITEM,DOCUMEN, NUMERO, CGO, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR, INGRESO, IVA, ACEPTADO, NRO_COTIZACION from (SELECT DOCUMEN, NUMERO, CGO, NUM_ITEM, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR, INGRESO, IVA, ACEPTADO, NRO_COTIZACION
                           FROM FILEDET
                           WHERE (NUMERO = '" + RtxtNUMERO.Text.Trim() + @"')
                           UNION ALL
                           SELECT 'FL' AS DOCUMEN,'" + RtxtNUMERO.Text.Trim() + @"' as NUMERO,CGO,(NUM_ITEM)*100, COST_COLL,COST_PRP,0 AS VENT_COLL, VENT_PRP,0 MARG_COLL, (VENT_PRP - COST_PRP) MARG_PRP,'' FACTURA,TIPOACT,MONEDA,DESCR as DESCRIP,RATE,RATE_PER,(CASE WHEN COBRO_POR IS NULL OR COBRO_POR = '' THEN RATE_PER ELSE COBRO_POR END) COBRO_POR,'' AS TERCERO2, ITEM_NO AS COMENTARIO,0 AS FACTURADO,0 AS COMISION,0 AS NETO,0 AS BLOQUEAR, INGRESO,IVA, 'N' ACEPTADO, BLS
                           FROM DETCARGOC WHERE TDC='QN' AND BLS = '" + RtxtNUM_QUOTE.Text.Trim() + "') TAB1";

                //query = @" DELETE FROM FILEDET WHERE (NUMERO = '" + RtxtNUMERO.Text.Trim() + @"' )
                //           SELECT 'FL' AS DOCUMEN,'" + RtxtNUMERO.Text.Trim() + @"' as NUMERO,CGO,ROW_NUMBER() OVER(ORDER BY CGO) NUM_ITEM, COST_COLL,COST_PRP,0 AS VENT_COLL, VENT_PRP,0 MARG_COLL, (VENT_PRP - COST_PRP) MARG_PRP,'' FACTURA,TIPOACT,MONEDA,DESCR as DESCRIP,RATE,RATE_PER,
                //            (CASE WHEN COBRO_POR IS NULL OR COBRO_POR = '' THEN RATE_PER ELSE COBRO_POR END) COBRO_POR,'' AS TERCERO2, ITEM_NO AS COMENTARIO,0 AS FACTURADO,0 AS COMISION,0 AS NETO,0 AS BLOQUEAR, INGRESO,IVA, 'S' ACEPTADO, BLS AS NRO_COTIZACION
                //           FROM DETCARGOC WHERE TDC='QN' AND BLS = '" + RtxtNUM_QUOTE.Text.Trim() + "'";
            }
            else
            {
                query = @" SELECT ROW_NUMBER() OVER(ORDER BY NUM_ITEM ASC) NUM_ITEM,DOCUMEN, NUMERO, CGO, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR, INGRESO, IVA, ACEPTADO, NRO_COTIZACION from (SELECT DOCUMEN, NUMERO, CGO, NUM_ITEM, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR, INGRESO,IVA, ACEPTADO, NRO_COTIZACION
                           FROM FILEDET
                           WHERE (NUMERO = '" + RtxtNUMERO.Text.Trim() + @"')
                           UNION ALL
                           SELECT 'FL' AS DOCUMEN,'" + RtxtNUMERO.Text.Trim() + @"' as NUMERO,CGO,(NUM_ITEM)*100, COST_COLL,COST_PRP,0 AS VENT_COLL, VENT_PRP,0 MARG_COLL, (VENT_PRP - COST_PRP) MARG_PRP,'' FACTURA,TIPOACT,MONEDA,DESCR as DESCRIP,RATE,RATE_PER,(CASE WHEN COBRO_POR IS NULL OR COBRO_POR = '' THEN RATE_PER ELSE COBRO_POR END) COBRO_POR,'' AS TERCERO2, ITEM_NO AS COMENTARIO,0 AS FACTURADO,0 AS COMISION,0 AS NETO,0 AS BLOQUEAR, INGRESO,IVA, 'N' ACEPTADO, BLS
                           FROM DETCARGOC WHERE BLS = '" + RtxtNUM_QUOTE.Text.Trim() + "') TAB1";

                //query = @" DELETE FROM FILEDET WHERE (NUMERO = '" + RtxtNUMERO.Text.Trim() + @"' )
                //           SELECT 'FL' AS DOCUMEN,'" + RtxtNUMERO.Text.Trim() + @"' as NUMERO,CGO,ROW_NUMBER() OVER(ORDER BY CGO) NUM_ITEM, COST_COLL,COST_PRP,0 AS VENT_COLL, VENT_PRP,0 MARG_COLL, (VENT_PRP - COST_PRP) MARG_PRP,'' FACTURA,TIPOACT,MONEDA,DESCR as DESCRIP,RATE,RATE_PER,
                //            (CASE WHEN COBRO_POR IS NULL OR COBRO_POR = '' THEN RATE_PER ELSE COBRO_POR END) COBRO_POR,'' AS TERCERO2, ITEM_NO AS COMENTARIO,0 AS FACTURADO,0 AS COMISION,0 AS NETO,0 AS BLOQUEAR, INGRESO,IVA, 'S' ACEPTADO, BLS AS NRO_COTIZACION
                //           FROM DETCARGOC WHERE BLS = '" + RtxtNUM_QUOTE.Text.Trim() + "'";

            }

            UcGeneralGrid.RadgvCargarGrillaVali(query, "FILEDET");
        }



        protected void ChkAPROBADO_CheckedChanged(object sender, EventArgs e)
        {
            DateTime fecha = DateTime.Parse(RdteFECH_ENVIO.SelectedDate.ToString());
            if (ChkAPROBADO.Checked == true && (fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 00:00:00.000" || fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 12:00:00.000"))
            {
                RdteFECH_ENVIO.SelectedDate = DateTime.Now;
                RdteFECH_ENVIO.DataBind();
            }
        }

        protected void ChkENVIO_FACT_CheckedChanged(object sender, EventArgs e)
        {

            DateTime fecha = DateTime.Parse(RdteFECHA_ENVIO_FACT.SelectedDate.ToString());

            if (ChkENVIO_FACT.Checked && (fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 00:00:00.000" || fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 12:00:00.000"))
            {
                RdteFECHA_ENVIO_FACT.SelectedDate = DateTime.Now;
            }
        }


        protected void XcboCLT_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtCLT.Text = XcboCLT.SelectedValue.ToString();
        }

        protected void XcboNTF_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtNTF.Text = XcboNTF.SelectedValue.ToString();
        }

        protected void XcboCONSIG_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtCONSIG.Text = XcboCONSIG.SelectedValue.ToString();

        }

        protected void XcboFWDAGREFER_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtFWDAGREFER.Text = XcboFWDAGREFER.SelectedValue.ToString();
        }

        protected void RtxtBL_MASTER_TextChanged(object sender, EventArgs e)
        {
            if (RtxtBL_MASTER.Text.Trim() != "")
            {

                string proyecto = "";
                GeneralDAO Genra = new GeneralDAO();
                DataSet ds = new DataSet();

                //ds = Genra.ConsultGen("filecab", "top(1) PROYECTO", "BL_MASTER='" + RtxtBL_MASTER.Text.Trim() + "' AND (PROYECTO IS NOT NULL AND PROYECTO <> '')", empresa);
                ds = Genra.ConsultGen("filecab", "top(1) PROYECTO", "BL_MASTER='" + RtxtBL_MASTER.Text.Trim() + "'", empresa);


                if (ds.Tables[0].Rows.Count > 0)
                {
                    proyecto = ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
                }
                else
                {
                    if (empresa == "ULS" || empresa == "ULSZF")
                    {
                        proyecto = RtxtCODIGO.Text.Trim().ToUpper();
                    }
                    else
                    {
                        ds = new DataSet();
                        ds = Genra.ConsultGen("filecab", "max(convert(int,PROYECTO))+1 as PROYECTO ", empresa);
                        proyecto = ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
                    }
                }

                if (proyecto != "")
                {
                    RtxtPROYECTO.Text = proyecto;
                }
            }
        }

        protected void LinkButtonClick(object sender, EventArgs e)
        {
            string ruta = LinkButton1.Text;
            string myScript = @"function openPopUp()
             {
               var popup;
               popup=window.open(""" + ruta + @""", ""My Window"");
             }";
            ScriptManager.RegisterStartupScript(this, typeof(Page), "script", myScript, true);
            ClientScript.RegisterStartupScript(GetType(), "MostrarVentana", "openPopUp();", true);
        }
        protected void BtnCargaExcelFile(object sender, EventArgs e)
        {

            UcGeneralControl.recargar();

        }


        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            if (RtxtCODIGO.Text != string.Empty)
            {
                string codigo = $"CODIGO={RtxtCODIGO.Text.Trim()}";
                string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
                string QueryStringparam = $"{qsempresa}&{codigo}";
                RadWindow1.NavigateUrl = "~/ModDocu/frmDatosAdicionalesFL.aspx?" + QueryStringparam;
                string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }


        }

        #region  Inicializar Tablas
        private void InicializarTablas()
        {
            CargaTable = new DataTable();
            CargaTable.Columns.Add("DESCRIPCION");
            CargaTable.Columns.Add("CONTENEDOR");
            CargaTable.Columns.Add("PQT", typeof(decimal));
            CargaTable.Columns.Add("PESO", typeof(decimal));
            CargaTable.Columns.Add("VOLUMEN", typeof(decimal));
            CargaTable.Columns.Add("TAMANO");
            CargaTable.Columns.Add("TYPO");
            CargaTable.Columns.Add("TIPOCARGA");
            CargaTable.Columns.Add("UNDPESO");
            CargaTable.Columns.Add("UNDMEDID");
            CargaTable.Columns.Add("NUM_ITEM", typeof(Int32));
            Session["CargaTable"] = CargaTable;
            ViewState["Carga"] = CargaTable;

            CargosTable = new DataTable();
            CargosTable.Columns.Add("ACEPTADO", typeof(bool));
            CargosTable.Columns.Add("DESCRIP");
            CargosTable.Columns.Add("COBRO_POR");
            CargosTable.Columns.Add("UNIDADES", typeof(int));
            CargosTable.Columns.Add("MONEDA");
            CargosTable.Columns.Add("COST_PRP", typeof(decimal));
            CargosTable.Columns.Add("VENT_PRP", typeof(decimal));
            CargosTable.Columns.Add("MARG_PRP", typeof(decimal));
            CargosTable.Columns.Add("INGRESO");
            CargosTable.Columns.Add("IVA");
            CargosTable.Columns.Add("COD_TARIFA");
            CargosTable.Columns.Add("COMENTARIO");
            CargosTable.Columns.Add("FACTURADO", typeof(int));
            CargosTable.Columns.Add("NRO_COTIZACION");
            CargosTable.Columns.Add("NUM_ITEM", typeof(Int32));
            CargosTable.Columns.Add("CGO", typeof(Int32));
            Session["CargosTable"] = CargosTable;
            ViewState["Cargos"] = CargosTable;

            DocumentosTable = new DataTable();
            DocumentosTable.Columns.Add("CODIGO");
            DocumentosTable.Columns.Add("DESCRIP");
            DocumentosTable.Columns.Add("FACTURA");
            DocumentosTable.Columns.Add("VALOR", typeof(decimal));
            Session["DocumentosTable"] = DocumentosTable;
            ViewState["Documentos"] = DocumentosTable;

            ActividadesTable = new DataTable();
            ActividadesTable.Columns.Add("CODIGO", typeof(int));
            ActividadesTable.Columns.Add("DESCRIP");
            ActividadesTable.Columns.Add("ESTIMADA", typeof(DateTime));
            ActividadesTable.Columns.Add("REAL", typeof(DateTime));
            ActividadesTable.Columns.Add("ALARMA", typeof(bool));
            ActividadesTable.Columns.Add("MOSTRAR", typeof(bool));
            ActividadesTable.Columns.Add("OBSERVACIO");
            Session["ActividadesTable"] = ActividadesTable;
            ViewState["Actividades"] = ActividadesTable;

            FacturasTable = new DataTable();
            FacturasTable.Columns.Add("TERCERO");
            FacturasTable.Columns.Add("NOMBRE");
            FacturasTable.Columns.Add("NUMERO_FAC");
            FacturasTable.Columns.Add("FECHA", typeof(DateTime));
            FacturasTable.Columns.Add("APROBADO");
            FacturasTable.Columns.Add("VALOR", typeof(decimal));
            Session["FacturasTable"] = FacturasTable;
            ViewState["Facturas"] = FacturasTable;
        }

        private void BindDetalleCarga()
        {
            if (Session["CargaTable"] != null)
            {
                CargaTable = (DataTable)Session["CargaTable"];
                if (CargaTable.Rows.Count == 0)
                {
                    AdicionaReg_Carga();
                }

                gvDetalleCarga.DataSource = CargaTable;
                gvDetalleCarga.DataBind();

            }
        }

        private void AdicionaReg_Carga()
        {
            if (Session["CargaTable"] != null)
            {
                CargaTable = (DataTable)Session["CargaTable"];

                DataRow dr = CargaTable.NewRow();
                dr["CONTENEDOR"] = "";
                CargaTable.Rows.Add(dr);
                Session["CargaTable"] = CargaTable;
                BindDetalleCarga();
            }
        }

        private void BindDetalleCargos()
        {
            if (Session["CargosTable"] != null)
            {
                CargosTable = (DataTable)Session["CargosTable"];
                if (CargosTable.Rows.Count == 0)
                {
                    AdicionaReg_Cargos();
                }

                gvDetalleCargos.DataSource = CargosTable;
                gvDetalleCargos.DataBind();

            }
        }

        private void AdicionaReg_Cargos()
        {
            if (Session["CargosTable"] != null)
            {
                CargosTable = (DataTable)Session["CargosTable"];

                DataRow dr = CargosTable.NewRow();
                dr["COMENTARIO"] = "";
                CargosTable.Rows.Add(dr);
                Session["CargosTable"] = CargosTable;
                BindDetalleCargos();
            }
        }

        private void BindRelacionDocumentos()
        {
            if (Session["DocumentosTable"] != null)
            {
                DocumentosTable = (DataTable)Session["DocumentosTable"];
                if (DocumentosTable.Rows.Count == 0)
                {
                    AdicionaReg_Documentos();
                }

                gvRelacionDocumentos.DataSource = DocumentosTable;
                gvRelacionDocumentos.DataBind();

            }
        }

        private void AdicionaReg_Documentos()
        {
            if (Session["DocumentosTable"] != null)
            {
                DocumentosTable = (DataTable)Session["DocumentosTable"];

                DataRow dr = DocumentosTable.NewRow();
                dr["CODIGO"] = "";
                DocumentosTable.Rows.Add(dr);
                Session["DocumentosTable"] = DocumentosTable;
                BindDetalleCargos();
            }
        }

        private void BindActividades()
        {
            if (Session["ActividadesTable"] != null)
            {
                ActividadesTable = (DataTable)Session["ActividadesTable"];
                if (ActividadesTable.Rows.Count == 0)
                {
                    AdicionaReg_Actividades();
                }
                gvActividades.DataSource = ActividadesTable;
                gvActividades.DataBind();
            }
        }

        private void AdicionaReg_Actividades()
        {
            if (Session["ActividadesTable"] != null)
            {
                ActividadesTable = (DataTable)Session["ActividadesTable"];

                DataRow dr = ActividadesTable.NewRow();
                dr["CODIGO"] = 0;
                ActividadesTable.Rows.Add(dr);
                Session["ActividadesTable"] = ActividadesTable;
                BindActividades();
            }
        }

        private void BindFacturas()
        {
            if (Session["FacturasTable"] != null)
            {
                FacturasTable = (DataTable)Session["FacturasTable"];
                if (FacturasTable.Rows.Count == 0)
                {
                    AdicionaReg_Facturas();
                }
                gvFacturasProveedores.DataSource = FacturasTable;
                gvFacturasProveedores.DataBind();
            }
        }

        private void AdicionaReg_Facturas()
        {
            if (Session["FacturasTable"] != null)
            {
                FacturasTable = (DataTable)Session["FacturasTable"];

                DataRow dr = FacturasTable.NewRow();
                dr["TERCERO"] = "";
                FacturasTable.Rows.Add(dr);
                Session["FacturasTable"] = FacturasTable;
                BindFacturas();

            }
        }

        private void RebindGrid(GridView gv)
        {
            string key = gv.ID.Replace("gv", "");
            gv.DataSource = ViewState[key] as DataTable;
            gv.DataBind();
        }

        protected void RadTabStrip1_TabClick(object sender, RadTabStripEventArgs e)
        {
            int tabpos = RadTabStrip1.SelectedIndex;
            switch (tabpos)
            {
                case 0:
                    RadTabStrip1.Tabs[0].Selected = true;
                    break;
                case 1:
                    RadTabStrip1.Tabs[1].Selected = true;
                    break;
                case 2:
                    RadTabStrip1.Tabs[2].Selected = true;
                    break;
                case 3:
                    RadTabStrip1.Tabs[3].Selected = true;
                    break;
                case 4:
                    RadTabStrip1.Tabs[4].Selected = true;
                    break;

            }
        }

        // Para evitar duplicación, aquí se agregan los eventos básicos para todas las grillas
        protected void gvDetalleCarga_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = e.NewEditIndex;
            RebindGrid(gv);
        }
        protected void gvDetalleCargos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = e.NewEditIndex;
            RebindGrid(gv);
        }
        protected void gvRelacionDocumentos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = e.NewEditIndex;
            RebindGrid(gv);
        }
        protected void gvActividades_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = e.NewEditIndex;
            RebindGrid(gv);
        }
        protected void gvFacturasProveedores_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = e.NewEditIndex;
            RebindGrid(gv);
        }


        protected void gvDetalleCarga_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }
        protected void gvDetalleCargos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }
        protected void gvRelacionDocumentos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }
        protected void gvActividades_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }
        protected void gvFacturasProveedores_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            var gv = sender as GridView;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }


        protected void gvDetalleCarga_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            var gv = sender as GridView;
            var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
            var row = gv.Rows[e.RowIndex];

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                string colName = dt.Columns[i].ColumnName;
                var ctrl = row.FindControl("txt" + colName) as TextBox;
                if (ctrl != null)
                    dt.Rows[e.RowIndex][colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);

                var chk = row.FindControl("chk" + colName) as CheckBox;
                if (chk != null)
                    dt.Rows[e.RowIndex][colName] = chk.Checked;
            }

            ViewState[gv.ID.Replace("gv", "")] = dt;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }
        protected void gvDetalleCargos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            var gv = sender as GridView;
            var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
            var row = gv.Rows[e.RowIndex];

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                string colName = dt.Columns[i].ColumnName;
                var ctrl = row.FindControl("txt" + colName) as TextBox;
                if (ctrl != null)
                {
                    if (string.IsNullOrWhiteSpace(ctrl.Text))
                        dt.Rows[e.RowIndex][colName] = DBNull.Value;
                    else
                        dt.Rows[e.RowIndex][colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);
                }

                var chk = row.FindControl("chk" + colName) as CheckBox;
                if (chk != null)
                    dt.Rows[e.RowIndex][colName] = chk.Checked;
            }

            ViewState[gv.ID.Replace("gv", "")] = dt;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }
        protected void gvRelacionDocumentos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            var gv = sender as GridView;
            var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
            var row = gv.Rows[e.RowIndex];

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                string colName = dt.Columns[i].ColumnName;
                var ctrl = row.FindControl("txt" + colName) as TextBox;
                if (ctrl != null)
                    dt.Rows[e.RowIndex][colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);

                var chk = row.FindControl("chk" + colName) as CheckBox;
                if (chk != null)
                    dt.Rows[e.RowIndex][colName] = chk.Checked;
            }

            ViewState[gv.ID.Replace("gv", "")] = dt;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }
        protected void gvActividades_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            var gv = sender as GridView;
            var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
            var row = gv.Rows[e.RowIndex];

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                string colName = dt.Columns[i].ColumnName;
                var ctrl = row.FindControl("txt" + colName) as TextBox;
                if (ctrl != null)
                    dt.Rows[e.RowIndex][colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);

                var chk = row.FindControl("chk" + colName) as CheckBox;
                if (chk != null)
                    dt.Rows[e.RowIndex][colName] = chk.Checked;
            }

            ViewState[gv.ID.Replace("gv", "")] = dt;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }
        protected void gvFacturasProveedores_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            var gv = sender as GridView;
            var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
            var row = gv.Rows[e.RowIndex];

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                string colName = dt.Columns[i].ColumnName;
                var ctrl = row.FindControl("txt" + colName) as TextBox;
                if (ctrl != null)
                    dt.Rows[e.RowIndex][colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);

                var chk = row.FindControl("chk" + colName) as CheckBox;
                if (chk != null)
                    dt.Rows[e.RowIndex][colName] = chk.Checked;
            }

            ViewState[gv.ID.Replace("gv", "")] = dt;
            gv.EditIndex = -1;
            RebindGrid(gv);
        }
        protected void gvDetalleCarga_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddNew")
            {
                var gv = sender as GridView;
                var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
                var row = gv.FooterRow;
                var dr = dt.NewRow();

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string colName = dt.Columns[i].ColumnName;
                    var ctrl = row.FindControl("txt" + colName + "Footer") as TextBox;
                    if (ctrl != null)
                        dr[colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);

                    var chk = row.FindControl("chk" + colName + "Footer") as CheckBox;
                    if (chk != null)
                        dr[colName] = chk.Checked;
                }

                dt.Rows.Add(dr);
                ViewState[gv.ID.Replace("gv", "")] = dt;
                RebindGrid(gv);
            }
        }
        protected void gvDetalleCargos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddNew")
            {
                var gv = sender as GridView;
                var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
                var row = gv.FooterRow;
                var dr = dt.NewRow();

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string colName = dt.Columns[i].ColumnName;
                    var ctrl = row.FindControl("txt" + colName + "Footer") as TextBox;
                    if (ctrl != null)
                    {
                        if (string.IsNullOrWhiteSpace(ctrl.Text))
                            dr[colName] = DBNull.Value;
                        else
                            dr[colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);
                    }

                    var chk = row.FindControl("chk" + colName + "Footer") as CheckBox;
                    if (chk != null)
                        dr[colName] = chk.Checked;
                }

                dt.Rows.Add(dr);
                ViewState[gv.ID.Replace("gv", "")] = dt;
                RebindGrid(gv);
            }
        }

        protected void RtxtCODIGO_TextChanged(object sender, EventArgs e)
        {
            if (RtxtNUMERO.Text != "" && RtxtNUMERO.Text != "")
            {
                CargaTable = GetData("EXEC Sp_Consulta_DetcargaFile '" + RtxtNUMERO.Text + "'");
                CargosTable = GetData("EXEC Sp_Consulta_DetcargosFile '" + RtxtNUMERO.Text + "'");
                FacturasTable = GetData("EXEC Sp_Consulta_FacturasFile '" + RtxtNUMERO.Text + "'");
                ActividadesTable = GetData("EXEC Sp_Consulta_ActividadesFile '" + RtxtNUMERO.Text + "'");

                Session["CargaTable"] = CargaTable;
                Session["CargosTable"] = CargosTable;
                Session["FacturasTable"] = FacturasTable;
                Session["ActividadesTable"] = ActividadesTable;

                BindDetalleCarga();
                BindDetalleCargos();
                BindFacturas();
                BindActividades();

                btnCorreo.Visible = true;

            }
        }

        protected void btnAdCarga_Click(object sender, EventArgs e)
        {
            AdicionaReg_Carga();
        }

        protected void btnAdCargos_Click(object sender, EventArgs e)
        {
            AdicionaReg_Cargos();
        }

        protected void btnAdDocumentos_Click(object sender, EventArgs e)
        {
            AdicionaReg_Documentos();
        }

        protected void btnAdActividad_Click(object sender, EventArgs e)
        {
            AdicionaReg_Actividades();
        }

        protected void btnAdFacturas_Click(object sender, EventArgs e)
        {
            AdicionaReg_Facturas();
        }

        protected void btnGrabarInf_Click(object sender, EventArgs e)
        {
            bool resultado = false;
            resultado = Grabar_Informacion();
        }

        private bool Grabar_Informacion()
        {

            if (Session["CargosTable"] != null)
            {
                string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                string numero = RtxtNUMERO.Text.Trim();
                CargosTable = (DataTable)Session["CargosTable"];

                if (CargosTable.Rows.Count > 0)
                {
                    DataTable DetFiledet = new DataTable();
                    DataTable Detcargaf = new DataTable();
                    DataTable DetActiv = new DataTable();

                    DetFiledet = GetData("SELECT * FROM FILEDET WHERE 1=2");
                    Detcargaf = GetData("SELECT * FROM DETCARGAF WHERE 1=2");
                    DetActiv = GetData("SELECT * FROM FILEFECH WHERE 1=2");

                    if (Session["CargaTable"] != null)
                    {
                        CargaTable = (DataTable)Session["CargaTable"];
                    }

                    int Numitem = 1;

                    foreach (GridViewRow row in gvDetalleCarga.Rows)
                    {
                        System.Web.UI.WebControls.TextBox descr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtDESCRIPCION");
                        System.Web.UI.WebControls.TextBox cntr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCONTENEDOR");
                        System.Web.UI.WebControls.TextBox pqt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtPQT");
                        System.Web.UI.WebControls.TextBox peso = (System.Web.UI.WebControls.TextBox)row.FindControl("txtPESO");
                        System.Web.UI.WebControls.TextBox vol = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVOLUMEN");
                        System.Web.UI.WebControls.TextBox tam = (System.Web.UI.WebControls.TextBox)row.FindControl("txtTAMANO");
                        System.Web.UI.WebControls.TextBox tipo = (System.Web.UI.WebControls.TextBox)row.FindControl("txtTYPO");
                        System.Web.UI.WebControls.DropDownList tipoCga = (System.Web.UI.WebControls.DropDownList)row.FindControl("txtTIPOCARGA");

                        int wpt = pqt.Text == "" ? 0 : System.Convert.ToInt32(pqt.Text.Trim());
                        decimal wpeso = peso.Text.Trim() == "" ? 0 : System.Convert.ToDecimal(peso.Text.Trim());
                        decimal wvol = vol.Text.Trim() == "" ? 0 : System.Convert.ToDecimal(vol.Text.Trim());

                        if (wpt > 0 || wpeso > 0 || wvol > 0)
                        {
                            DataRow rcga = Detcargaf.NewRow();
                            rcga["DOCUMEN"] = "FL";
                            rcga["NUMERO"] = numero;
                            rcga["NUM_ITEM"] = Numitem;
                            rcga["MRS"] = "";
                            rcga["PQT"] = wpt;
                            rcga["DCP"] = descr.Text.Trim().ToUpper();
                            rcga["GRW"] = wpeso;
                            rcga["MSM"] = wvol;
                            rcga["ESTC"] = cboTOM.SelectedValue;
                            rcga["FLAG"] = "";
                            rcga["IDEN"] = cntr.Text.Trim().ToUpper();
                            rcga["TYPO"] = tipo.Text;
                            rcga["SHPOWND"] = "";
                            rcga["DESCRIP"] = descr.Text.Trim().ToUpper();
                            rcga["TIPOCARGA"] = tipoCga.SelectedValue.Trim();
                            rcga["IMO"] = "";
                            rcga["COD_IMO"] = "";
                            rcga["UNDPESO"] = "";
                            rcga["UNDMEDID"] = "";
                            rcga["FLAG_REPOR"] = "";
                            rcga["PESO_ORIG"] = 0;
                            rcga["MED_ORIG"] = "";
                            rcga["SELLO"] = "";
                            rcga["PESONETO"] = 0;
                            rcga["CNTRSIZE"] = tam.Text.Trim().ToUpper();
                            rcga["CANT_CNTR"] = 1;
                            rcga["BLOQUEAR"] = 0;

                            Detcargaf.Rows.Add(rcga);
                            Numitem++;

                        }
                    }

                    Numitem = 1;
                    foreach (GridViewRow row in gvDetalleCargos.Rows)
                    {
                        System.Web.UI.WebControls.TextBox descr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtDescrip");
                        System.Web.UI.WebControls.TextBox cobro = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCobroPor");
                        System.Web.UI.WebControls.TextBox moneda = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMoneda");
                        System.Web.UI.WebControls.TextBox costo = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCosto");
                        System.Web.UI.WebControls.TextBox venta = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVenta");
                        System.Web.UI.WebControls.TextBox Marg = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMargen");
                        System.Web.UI.WebControls.DropDownList Ingreso = (System.Web.UI.WebControls.DropDownList)row.FindControl("cboIngreso");
                        System.Web.UI.WebControls.DropDownList IVA = (System.Web.UI.WebControls.DropDownList)row.FindControl("cboIVA");
                        System.Web.UI.WebControls.TextBox tarifa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtTarifa");
                        System.Web.UI.WebControls.TextBox comentario = (System.Web.UI.WebControls.TextBox)row.FindControl("txtComentario");
                        System.Web.UI.WebControls.TextBox facturado = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFacturado");
                        System.Web.UI.WebControls.TextBox Ncotiza = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCotizacion");
                        System.Web.UI.WebControls.TextBox cgo = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCGO");
                        System.Web.UI.WebControls.CheckBox Acept = (System.Web.UI.WebControls.CheckBox)row.FindControl("chkAceptado");



                        decimal costow = costo.Text == "" ? 0 : System.Convert.ToDecimal(costo.Text.Trim());
                        decimal ventaw = venta.Text.Trim() == "" ? 0 : System.Convert.ToDecimal(venta.Text.Trim());
                        decimal Margw = Marg.Text.Trim() == "" ? 0 : System.Convert.ToDecimal(Marg.Text.Trim());

                        if (descr.Text.Trim() != "" && ventaw != 0)
                        {
                            DataRow rcga = DetFiledet.NewRow();
                            rcga["DOCUMEN"] = "FL";
                            rcga["NUMERO"] = numero;
                            rcga["CGO"] = cgo.Text;
                            rcga["NUM_ITEM"] = Numitem;
                            rcga["COST_COLL"] = 0;
                            rcga["COST_PRP"] = costow;
                            rcga["VENT_COLL"] = 0;
                            rcga["VENT_PRP"] = ventaw;
                            rcga["MARG_COLL"] = 0;
                            rcga["MARG_PRP"] = Margw;
                            rcga["FACTURA"] = "";
                            rcga["TIPOACT"] = "";
                            rcga["MONEDA"] = moneda.Text.Trim().ToUpper();
                            rcga["DESCRIP"] = descr.Text.Trim().ToUpper();
                            rcga["RATE"] = ventaw;
                            rcga["RATE_PER"] = tarifa.Text.Trim().ToUpper();
                            rcga["COBRO_POR"] = cobro.Text.Trim().ToUpper();
                            rcga["TERCERO2"] = "";
                            rcga["COMENTARIO"] = comentario.Text.Trim().ToUpper();
                            rcga["FACTURADO"] = System.Convert.ToInt32(facturado.Text.Trim());
                            rcga["COMISION"] = 0;
                            rcga["NETO"] = 0;
                            rcga["BLOQUEAR"] = 0;
                            rcga["INGRESO"] = Ingreso.SelectedValue;
                            rcga["IVA"] = IVA.SelectedValue;
                            rcga["ACEPTADO"] = Acept.Checked == true ? "S" : "N";
                            rcga["NRO_COTIZACION"] = Ncotiza.Text.Trim();

                            DetFiledet.Rows.Add(rcga);
                            Numitem++;

                        }
                    }

                    Numitem = 1;
                    foreach (GridViewRow row in gvActividades.Rows)
                    {
                        System.Web.UI.WebControls.TextBox codigo = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCodigoAct");
                        System.Web.UI.WebControls.TextBox descr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtDescripcion");
                        System.Web.UI.WebControls.TextBox festim = (System.Web.UI.WebControls.TextBox)row.FindControl("txtEstimada");
                        System.Web.UI.WebControls.TextBox freal = (System.Web.UI.WebControls.TextBox)row.FindControl("txtReal");
                        System.Web.UI.WebControls.TextBox alarma = (System.Web.UI.WebControls.TextBox)row.FindControl("txtALARMA");
                        System.Web.UI.WebControls.TextBox mostrar = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMOSTRAR");
                        System.Web.UI.WebControls.TextBox observ = (System.Web.UI.WebControls.TextBox)row.FindControl("txtOBSERVACIO");

                        if (System.Convert.ToDateTime(festim.Text).Year != 1900)
                        {
                            DataRow rcga = Detcargaf.NewRow();
                            rcga["DOCUMEN"] = "FL";
                            rcga["NUMERO"] = numero;
                            rcga["NUM_ITEM"] = Numitem;
                            rcga["CODIGO"] = codigo.Text.Trim().ToUpper();
                            rcga["DESCRIP"] = descr.Text.Trim().ToUpper();
                            rcga["ESTIMADA"] = System.Convert.ToDateTime(festim.Text);
                            rcga["REAL"] = System.Convert.ToDateTime(freal.Text);
                            rcga["ALARMA"] = alarma.Text == "" ? 0 : System.Convert.ToInt32(alarma.Text);
                            rcga["MOSTRAR"] = mostrar.Text=="" ? 0 : System.Convert.ToInt32(mostrar.Text);
                            rcga["OBSERVACIO"] = observ.Text.Trim().ToUpper();
                            rcga["BLOQUEAR"] = 0;
                            rcga["USUARIO_ACI"] = "";


                            Detcargaf.Rows.Add(rcga);
                            Numitem++;

                        }
                    }
                    #region    // Crear DataTable con la estructura de FILECAB
                    DataTable dt = new DataTable("FILECAB");
                    dt.Columns.Add("NUMERO", typeof(string));
                    dt.Columns.Add("CODIGO", typeof(string));
                    dt.Columns.Add("DATE_CRT", typeof(DateTime));
                    dt.Columns.Add("FILE_APLL", typeof(string));
                    dt.Columns.Add("COD_CUST", typeof(string));
                    dt.Columns.Add("NUM_QUOTE", typeof(string));
                    dt.Columns.Add("DELI_CUS", typeof(string));
                    dt.Columns.Add("BQ_MADRE", typeof(string));
                    dt.Columns.Add("EXP_IMP", typeof(string));
                    dt.Columns.Add("MCIA", typeof(decimal));
                    dt.Columns.Add("REAL_SAIL", typeof(DateTime));
                    dt.Columns.Add("EST_ARRIVE", typeof(DateTime));
                    dt.Columns.Add("REAL_ARR", typeof(DateTime));
                    dt.Columns.Add("PORT_ORIG", typeof(string));
                    dt.Columns.Add("PORT_DEST", typeof(string));
                    dt.Columns.Add("TOM", typeof(string));
                    dt.Columns.Add("INCOTER", typeof(string));
                    dt.Columns.Add("AIR_ORIG", typeof(string));
                    dt.Columns.Add("AIR_DEST", typeof(string));
                    dt.Columns.Add("VOYAGE_APL", typeof(string));
                    dt.Columns.Add("VESSEL", typeof(string));
                    dt.Columns.Add("VOYAGE", typeof(string));
                    dt.Columns.Add("SITIO_DESCARGUE", typeof(string));
                    dt.Columns.Add("Bl_Hijo", typeof(string));
                    dt.Columns.Add("BL_MASTER", typeof(string));
                    dt.Columns.Add("CNS", typeof(bool));
                    dt.Columns.Add("SERVICE_LEVEL", typeof(string));
                    dt.Columns.Add("DIAS_LIBRES", typeof(decimal));
                    dt.Columns.Add("INSPE_AUTO", typeof(string));
                    dt.Columns.Add("PREALER", typeof(DateTime));
                    dt.Columns.Add("DISPOSICION", typeof(string));
                    dt.Columns.Add("OPERATIVO", typeof(string));
                    dt.Columns.Add("COD_VEND", typeof(string));
                    dt.Columns.Add("USUARIO_ACI", typeof(string));
                    dt.Columns.Add("AGENTE_ADUANA", typeof(string));
                    dt.Columns.Add("PERSONA_ADUANA", typeof(string));
                    dt.Columns.Add("OBSERVACIONES", typeof(string));
                    dt.Columns.Add("PROYECTO", typeof(string));
                    dt.Columns.Add("CLT", typeof(string));
                    dt.Columns.Add("NTF", typeof(string));
                    dt.Columns.Add("CONSIG", typeof(string));
                    dt.Columns.Add("FWDAGREFER", typeof(string));
                    dt.Columns.Add("FACTURA", typeof(bool));
                    dt.Columns.Add("CONSOLIDADO", typeof(bool));
                    dt.Columns.Add("CERRADO", typeof(bool));
                    dt.Columns.Add("ANULADO", typeof(bool));
                    dt.Columns.Add("TASA", typeof(decimal));
                    dt.Columns.Add("CURRENCY", typeof(string));
                    dt.Columns.Add("NOM_COLOAD", typeof(string));
                    dt.Columns.Add("APROBADO", typeof(bool));
                    dt.Columns.Add("FECH_ENVIO", typeof(DateTime));
                    dt.Columns.Add("ENVIO_FACT", typeof(bool));
                    dt.Columns.Add("FECHA_ENVIO_FACT", typeof(DateTime));
                    dt.Columns.Add("BLEMI_ORIG", typeof(string));
                    dt.Columns.Add("XRUsuario", typeof(string));
                    dt.Columns.Add("DOCUMEN", typeof(string));
                    dt.Columns.Add("XRtxtObservaciones", typeof(string));
                    dt.Columns.Add("XRchkDescarga", typeof(bool));

                    // Cargar datos
                    dt.Rows.Add(
                        numero,
                        RtxtCODIGO.Text,
                        RdteDATE_CRT.SelectedDate ?? (object)DBNull.Value,
                        RtxtFILE_APLL.Text,
                        cboCOD_CUST.SelectedValue,
                        RtxtNUM_QUOTE.Text,
                        RtxtDELI_CUS.Text,
                        XcboBQ_MADRE.SelectedValue,
                        RtxtEXP_IMP.Text,
                        (decimal)(RtxtMCIA.Value ?? 0),
                        RdteREAL_SAIL.SelectedDate ?? (object)DBNull.Value,
                        RdteEST_ARRIVE.SelectedDate ?? (object)DBNull.Value,
                        RdteREAL_ARR.SelectedDate ?? (object)DBNull.Value,
                        cboPORT_ORIG.SelectedValue,
                        cboPORT_DEST.SelectedValue,
                        cboTOM.SelectedValue,
                        cboINCOTER.SelectedValue,
                        cboAIR_ORIG.SelectedValue,
                        cboAIR_DEST.SelectedValue,
                        cboVOYAGE_APL.SelectedValue,
                        RtxtVESSEL.Text,
                        RtxtVOYAGE.Text,
                        RtxtSITIO_DESCARGUE.Text,
                        RtxtBl_Hijo.Text,
                        RtxtBL_MASTER.Text,
                        ChkCNS.Checked,
                        RtxtSERVICE_LEVEL.Text,
                        (decimal)(RNtxDIAS_LIBRES.Value ?? 0),
                        cboINSPE_AUTO.SelectedValue,
                        RdtePREALER.SelectedDate ?? (object)DBNull.Value,
                        cboDISPOSICION.SelectedValue,
                        cboOPERATIVO.SelectedValue,
                        cboCOD_VEND.SelectedValue,
                        RtxtUSUARIO_ACI.Text,
                        RtxtAGENTE_ADUANA.Text,
                        RtxtPERSONA_ADUANA.Text,
                        XRtxtObservaciones.Text,
                        RtxtPROYECTO.Text,
                        RtxtCLT.Text,
                        RtxtNTF.Text,
                        RtxtCONSIG.Text,
                        RtxtFWDAGREFER.Text,
                        ChkFACTURA.Checked,
                        ChkCONSOLIDADO.Checked,
                        ChkCERRADO.Checked,
                        ChkANULADO.Checked,
                        (decimal)(RNtxTASA.Value ?? 0),
                        RtxtCURRENCY.Text,
                        RtxtNOM_COLOAD.Text,
                        ChkAPROBADO.Checked,
                        RdteFECH_ENVIO.SelectedDate ?? (object)DBNull.Value,
                        ChkENVIO_FACT.Checked,
                        RdteFECHA_ENVIO_FACT.SelectedDate ?? (object)DBNull.Value,
                        RtxtBLEMI_ORIG.Text,
                        XRtxtUsuario.Text,
                        RtxtDOCUMEN.Text,
                        XRtxtObservaciones.Text,
                        XRchkDescarga.Checked
                    );
                    #endregion  //Final Graba Filecab

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlTransaction tr = conn.BeginTransaction(System.Data.IsolationLevel.Serializable))
                        {

                            try
                            {
                                SqlCommand deleteCmd = new SqlCommand("DELETE FROM FILECAB WHERE NUMERO = @NUMERO", conn);
                                deleteCmd.Parameters.AddWithValue("@NUMERO", numero);
                                deleteCmd.Transaction = tr;
                                deleteCmd.ExecuteNonQuery();

                                SqlCommand deleteCmdX = new SqlCommand("DELETE FROM FILEDET WHERE NUMERO = @NUMERO", conn);
                                deleteCmdX.Parameters.AddWithValue("@NUMERO", numero);
                                deleteCmdX.Transaction = tr;
                                deleteCmdX.ExecuteNonQuery();

                                SqlCommand deleteCmdY = new SqlCommand("DELETE FROM DETCARGAF WHERE NUMERO = @NUMERO", conn);
                                deleteCmdY.Parameters.AddWithValue("@NUMERO", numero);
                                deleteCmdY.Transaction = tr;
                                deleteCmdY.ExecuteNonQuery();

                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.Default, tr))
                                {
                                    bulkCopy.DestinationTableName = "FILECAB";
                                    bulkCopy.WriteToServer(dt);

                                    bulkCopy.DestinationTableName = "FILEDET";
                                    bulkCopy.WriteToServer(DetFiledet);

                                    bulkCopy.DestinationTableName = "DETCARGAF";
                                    bulkCopy.WriteToServer(Detcargaf);
                                }

                                tr.Commit();
                                conn.Close();
                                return true;
                            }
                            catch (Exception ex)
                            {
                                string error = ex.Message;
                                tr.Rollback();
                                conn.Close();
                                return false;
                            }
                        }
                    }
                }
                else
                    return false;
            }
            else
                return false;
        }

        protected void gvDetalleCarga_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddl = (DropDownList)e.Row.FindControl("cboTIPOCARGA");
                DropDownList ddlTipo = (DropDownList)e.Row.FindControl("cboTIPO");
                DropDownList ddlTam = (DropDownList)e.Row.FindControl("cboTAMANO");

                if (ddl != null)
                {
                    // Llenar el DropDownList
                    DataTable dtResul = GetData("SELECT DISTINCT TIPOCARGA AS CODIGO, RTRIM(DESCRIP) AS NOMBRE FROM TIPCARGA ORDER BY NOMBRE");
                    ddl.DataSource = dtResul;
                    ddl.DataTextField = "NOMBRE";
                    ddl.DataValueField = "CODIGO";
                    ddl.DataBind();

                    // Agregar ítem "Seleccione..."
                    ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seleccione...", ""));

                    // Preseleccionar valor si viene desde el DataItem
                    var dataItem = (DataRowView)e.Row.DataItem;
                    string valor = dataItem["TIPOCARGA"].ToString();

                    if (ddl.Items.FindByValue(valor) != null)
                    {
                        ddl.SelectedValue = valor;
                    }
                }

                if (ddlTipo != null)
                {
                    // Llenar el DropDownList
                    DataTable dtResul = GetData("SELECT RTRIM(CODIGO) AS CODIGO, RTRIM(NOMBRE) AS NOMBRE  FROM TIPOCNTR ORDER BY NOMBRE");
                    ddlTipo.DataSource = dtResul;
                    ddlTipo.DataTextField = "NOMBRE";
                    ddlTipo.DataValueField = "CODIGO";
                    ddlTipo.DataBind();

                    // Agregar ítem "Seleccione..."
                    ddlTipo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seleccione...", ""));

                    // Preseleccionar valor si viene desde el DataItem
                    var dataItem = (DataRowView)e.Row.DataItem;
                    string valor = dataItem["TYPO"].ToString();

                    if (ddlTipo.Items.FindByValue(valor) != null)
                    {
                        ddlTipo.SelectedValue = valor;
                    }
                }

            }
        }

        protected void btnCorreo_Click(object sender, EventArgs e)
        {
            //carga poput de la pagina para enviar Email y este evento se paso al Page.Prerender del formulario cuando se abilita el boton de correo  OJO ****  HLEON 2050729             
            string QueryStringparam = "";
            string empresa = genraldat.DesEncriptarQurEmp(System.Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string qsempresa = "EMPRESA=" + empresa;
            if (Session["DatakeyCabeza"] != null)
            {
                QueryStringparam = Session["DatakeyCabeza"].ToString().Trim();

                QueryStringparam = QueryStringparam + "&" + qsempresa;
            }
            else
            {
                QueryStringparam = "?" + qsempresa;
            }

            string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
            string protocol = HttpContext.Current.Request.Url.Scheme;
            string urlserver = HttpContext.Current.Request.Url.Authority;
            string ruta = $"{protocol}://{urlserver}/Email/EnviarEmailGen.aspx{QueryStringparam}&nombreruta={NombreRuta}";
            string myScript = @"<script type='text/javascript'>
                     function ShowExisting1()
                     {
                       window.radopen(""" + ruta + @""", 'RadWindow1', 1300, 930); 
                     }
                  </script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting1", myScript);
        }

        protected void gvRelacionDocumentos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddNew")
            {
                var gv = sender as GridView;
                var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
                var row = gv.FooterRow;
                var dr = dt.NewRow();

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string colName = dt.Columns[i].ColumnName;
                    var ctrl = row.FindControl("txt" + colName + "Footer") as TextBox;
                    if (ctrl != null)
                        dr[colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);

                    var chk = row.FindControl("chk" + colName + "Footer") as CheckBox;
                    if (chk != null)
                        dr[colName] = chk.Checked;
                }

                dt.Rows.Add(dr);
                ViewState[gv.ID.Replace("gv", "")] = dt;
                RebindGrid(gv);
            }
        }

        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.Fill(DtConsulta);
            return DtConsulta;
        }

        protected void gvActividades_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddNew")
            {
                var gv = sender as GridView;
                var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
                var row = gv.FooterRow;
                var dr = dt.NewRow();

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string colName = dt.Columns[i].ColumnName;
                    var ctrl = row.FindControl("txt" + colName + "Footer") as TextBox;
                    if (ctrl != null)
                        dr[colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);

                    var chk = row.FindControl("chk" + colName + "Footer") as CheckBox;
                    if (chk != null)
                        dr[colName] = chk.Checked;
                }

                dt.Rows.Add(dr);
                ViewState[gv.ID.Replace("gv", "")] = dt;
                RebindGrid(gv);
            }
        }
        protected void gvFacturasProveedores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddNew")
            {
                var gv = sender as GridView;
                var dt = ViewState[gv.ID.Replace("gv", "")] as DataTable;
                var row = gv.FooterRow;
                var dr = dt.NewRow();

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string colName = dt.Columns[i].ColumnName;
                    var ctrl = row.FindControl("txt" + colName + "Footer") as TextBox;
                    if (ctrl != null)
                        dr[colName] = System.Convert.ChangeType(ctrl.Text, dt.Columns[i].DataType);

                    var chk = row.FindControl("chk" + colName + "Footer") as CheckBox;
                    if (chk != null)
                        dr[colName] = chk.Checked;
                }

                dt.Rows.Add(dr);
                ViewState[gv.ID.Replace("gv", "")] = dt;
                RebindGrid(gv);
            }
        }

        #endregion

        private void Cargar_info_Grillas(string wnumero)
        {
            if (wnumero != "" && wnumero != "")
            {
                CargaTable = GetData("EXEC Sp_Consulta_DetcargaFile '" + wnumero + "'");
                CargosTable = GetData("EXEC Sp_Consulta_DetcargosFile '" + wnumero + "'");
                FacturasTable = GetData("EXEC Sp_Consulta_FacturasFile '" + wnumero + "'");
                ActividadesTable = GetData("EXEC Sp_Consulta_ActividadesFile '" + wnumero + "'");

                Session["CargaTable"] = CargaTable;
                Session["CargosTable"] = CargosTable;
                Session["FacturasTable"] = FacturasTable;
                Session["ActividadesTable"] = ActividadesTable;

                BindDetalleCarga();
                BindDetalleCargos();
                BindFacturas();
                BindActividades();

                btnCorreo.Visible = true;

            }
        }
    }

}