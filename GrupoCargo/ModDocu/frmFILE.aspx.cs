using System;
using System.Web.UI.WebControls;
using System.Web;
using System.Data;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;
using GrupoCargo.GenaralDao;
using System.Data.SqlClient;
namespace GrupoCargo.ModDocu

{
    public partial class frmFILE : System.Web.UI.Page
    {
        string empresa = "";
        private GeneralDAO adminNegocio;
        protected void Page_Load(object sender, EventArgs e)
        {
            adminNegocio = new GeneralDAO();
            empresa = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            ChkAPROBADO.Enabled = true;
            ChkENVIO_FACT.Enabled = true;
            //oo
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


            CargarPropiedades();



            //if (IsPostBack)
            //{
            //    if (RtxtPROYECTO.Text.Trim() == "")
            //    {
            //        if (RtxtBL_MASTER.Text.Trim() != "")
            //        {

            //            string proyecto = "";
            //            GeneralDAO Genra = new GeneralDAO();
            //            DataSet ds = new DataSet();
                        
            //            ds = Genra.ConsultGen("filecab", "top(1) PROYECTO", "BL_MASTER='" + RtxtBL_MASTER.Text.Trim() + "'", empresa);


            //            if (ds.Tables[0].Rows.Count>0)
            //            {
            //                proyecto = ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
            //            }
            //            else
            //            {
            //                ds = new DataSet();
            //                ds = Genra.ConsultGen("filecab", "max(convert(int,PROYECTO))+1 as PROYECTO ",  empresa);
            //                proyecto= ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
            //            }
                       
            //            if (proyecto != "")
            //            {                          
            //                RtxtPROYECTO.Text = proyecto;
            //            }
            //        }
            //    }
            //}


            //if (ChkAPROBADO.Checked && XRdteFECH_ENVIO.SelectedDate.ToString() == "01/01/1900 0:00:00")
            //{
            //    UcGeneralGrid.CampXDefectcab += UcGeneralGrid.CampXDefectcab + ";FECH_ENVIO=?D";
            //}

            //if (ChkENVIO_FACT.Checked && XRdteFECHA_ENVIO_FACT.SelectedDate.ToString() == "01/01/1900 0:00:00")
            //{
            //    UcGeneralGrid.CampXDefectcab += UcGeneralGrid.CampXDefectcab + ";FECHA_ENVIO_FACT=?D";
            //}



        }

        protected void Page_Init(object sender, EventArgs e)
        {

        }



        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboCOD_CUST, "TER_RAZONS", "");
            //UcGeneralControl.Cargarlista("PRT", "PORT_ORIG", "NMB", "PUERTO", cboPORT_ORIG);
            UcGeneralControl.Cargarlista("CODDIAN", "PORT_ORIG", "NOMBRE", "LUGAREMB_DIAN", cboPORT_ORIG);
            //UcGeneralControl.Cargarlista("PRT", "PORT_DEST", "NMB", "PUERTO", cboPORT_DEST);
            UcGeneralControl.Cargarlista("CODDIAN", "PORT_DEST", "NOMBRE", "LUGAREMB_DIAN", cboPORT_DEST);
            UcGeneralControl.Cargarlista("CODIGO", "DISPOSICION", "NOMBRE", "Disposicion_carga", cboDISPOSICION);
            UcGeneralControl.Cargarlista("CODIGO", "INSPE_AUTO", "DESCRIP", "TBL_INSPECCION", cboINSPE_AUTO);
            UcGeneralControl.Cargarlista("lna", "VOYAGE_APL", "NOL", "LINEAMAR", cboVOYAGE_APL);
            UcGeneralControl.Cargarlista("COD_VEND", "COD_VEND", "NOMBRE", "VENDEDOR", cboCOD_VEND);
            UcGeneralControl.Cargarlista("CODIGO", "OPERATIVO", "NOMBRE", "OPERATIVO", cboOPERATIVO);
            //UcGeneralControl.Cargarlista("CODIGO", "AIR_ORIG", "DESCRIPC", "CIUDAD", cboAIR_ORIG);
            //UcGeneralControl.Cargarlista("CODIGO", "AIR_DEST", "DESCRIPC", "CIUDAD", cboAIR_DEST);
            //UcGeneralControl.Cargarlista("CODIGO", "INCOTER", "NOMBRE", "INCOTERM", cboINCOTER);
            //UcGeneralControl.Cargarlista("CODIGO", "BQ_MADRE", "DESCRIP", "TIPFILE", XcboBQ_MADRE);
            //UcGeneralControl.Cargarlista("rtrim(tercero) as info", "TERCERO + ' - '+TER_RAZONS AS TER_RAZONS ", "TERCEROS", cboCOD_CUST, true);

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        //public event EventHandler SaveStateComplete;


        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (ChkAPROBADO.Checked)
            {
                ChkAPROBADO.Enabled = false;
            }

            if (ChkENVIO_FACT.Checked)
            {
                ChkENVIO_FACT.Enabled = false;
            }
            //string top = "";
            //if (RtxtCODIGO.Text.Trim()=="")
            //{
            //   top = "TOP (1)";
            //}
            //   UcGeneralGrid.RadgvCargarGrillaVali("SELECT "+ top+" FILE_NUM,B.TERCERO,C.TER_RAZONS AS nombre,B.NUMERO_FAC,B.FECH_FAC,B.APROBADO,A.VALOR AS VALOR FROM CAUGTDET A, CAUGTCAB B, TERCEROS1 C WHERE FILE_NUM LIKE '"+ RtxtCODIGO .Text.Trim()+ "' AND A.NUMERO_CPB = B.NUMERO_CPB AND A.DOCUMENTO = B.DOCUMENTO AND B.TERCERO = C.TERCERO", "CAUGTCAB");
        }


        protected void IBtnAgregaDetCargo_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            agregardetallecago();
        }

        void agregardetallecago()
        {

            string query = @" SELECT ROW_NUMBER() OVER(ORDER BY NUM_ITEM ASC) NUM_ITEM,DOCUMEN, NUMERO, CGO, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR from (SELECT DOCUMEN, NUMERO, CGO, NUM_ITEM, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR
                           FROM FILEDET
                           WHERE(NUMERO = " + RtxtNUMERO.Text.Trim() + @")
                           UNION ALL
                           SELECT 'FL'AS DOCUMEN," + RtxtNUMERO.Text.Trim() + @" as NUMERO,CGO,(NUM_ITEM)*100, COST_COLL,COST_PRP,0 AS VENT_COLL, VENT_PRP,0 MARG_COLL, (VENT_PRP - COST_PRP) MARG_PRP,'' FACTURA,TIPOACT,MONEDA,DESCR as DESCRIP,RATE,RATE_PER,(CASE WHEN COBRO_POR IS NULL OR COBRO_POR = '' THEN RATE_PER ELSE COBRO_POR END) COBRO_POR,'' AS TERCERO2, ITEM_NO AS COMENTARIO,0 AS FACTURADO,0 AS COMISION,0 AS NETO,0 AS BLOQUEAR
                           FROM DETCARGOC WHERE BLS = " + RtxtNUM_QUOTE.Text.Trim() + ")TAB1";

            UcGeneralGrid.RadgvCargarGrillaVali(query, "FILEDET");
        }

        protected void ChkCONSOLIDADO_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkCONSOLIDADO.Checked == true)
            {
                RtxtNOM_COLOAD.ReadOnly = false;
            }
            else
            {
                RtxtNOM_COLOAD.ReadOnly = true;
            }
        }

        protected void ChkAPROBADO_CheckedChanged(object sender, EventArgs e)
        {
            DateTime fecha = DateTime.Parse(RdteFECH_ENVIO.SelectedDate.ToString()); ;
            if (ChkAPROBADO.Checked && fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 00:00:00.000")
            {
                RdteFECH_ENVIO.SelectedDate = DateTime.Now;
            }
        }

        protected void ChkENVIO_FACT_CheckedChanged(object sender, EventArgs e)
        {

            DateTime fecha =DateTime.Parse(RdteFECHA_ENVIO_FACT.SelectedDate.ToString());

            if (ChkENVIO_FACT.Checked && fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 00:00:00.000")
            {
                RdteFECHA_ENVIO_FACT.SelectedDate = DateTime.Now;
            }
        }


        protected void RtxtBL_MASTER_TextChanged(object sender, EventArgs e)
        {
            if (RtxtBL_MASTER.Text.Trim() != "")
            {

                string proyecto = "";
                GeneralDAO Genra = new GeneralDAO();
                DataSet ds = new DataSet();

                ds = Genra.ConsultGen("filecab", "top(1) PROYECTO", "BL_MASTER='" + RtxtBL_MASTER.Text.Trim() + "'", empresa);


                if (ds.Tables[0].Rows.Count > 0)
                {
                    proyecto = ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
                }
                else
                {
                    ds = new DataSet();
                    ds = Genra.ConsultGen("filecab", "max(convert(int,PROYECTO))+1 as PROYECTO ", empresa);
                    proyecto = ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
                }

                if (proyecto != "")
                {
                    RtxtPROYECTO.Text = proyecto;
                }
            }
        }
    }
}
