using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using GrupoCargo.GenaralDao;
using System.Data;
using System.Configuration;

namespace GrupoCargo.ModDocu
{
    public partial class frmPrintDIAN660 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            GeneralDAO gendao = new GeneralDAO();
            string empresa = "";
            if (!IsPostBack)
            {
                if (Request.QueryString["BL"] != null)
                {
                    empresa = Request.QueryString["EMPRESA"];
                    string wbl = Request.QueryString["BL"];
                    string wc1165 = Request.QueryString["CODDI"]; 
                    string wcad = Request.QueryString["CodDep"];
                    string[] wcad2 = wcad.Split('-');
                    string wcoddepo = wcad2[0];
                    string wnomdepo = wcad2[1];
                    string wfob = Request.QueryString["FOB"];
                    wcad = Request.QueryString["TRANSP"];
                    wcad2 = wcad.Split('-');
                    string wcodtr = wcad2[0];
                    string wnomtr = wcad2[1];
                    string wdgvtr = wcad2[2];
                    string wtertr = wcad2[3];
                    string wfec = Request.QueryString["FEC"];
                    string wADorg = Request.QueryString["ADorg"];
                    string wADdst = Request.QueryString["ADdst"];
                    string wcns = Request.QueryString["CnsAge"];

                    wcad = Request.QueryString["Operad"];
                    string[] wOper = wcad.Split('*');
                    wcad = Request.QueryString["UsDian"];
                    string[] wUsrDian = wcad.Split('*');

                    DataTable DtExterna = new DataTable();
                    string sqlSelectCommand = "SELECT BL_ORIG,BL.PESO_ORIG AS PQT,KG_CNTR,BOOKING,FCB,DISCH,P.NMB,D.*,T.DESCRIP as TAM,G.DESCRIP as CARGA,S.NUMERO FROM BL INNER JOIN PUERTO P ON BL.PRT = P.CODEISO INNER JOIN DETCARGA D ON BL.BLS = D.BLS inner join TAMCNTR T ON D.TAMANO = T.CODIGO INNER JOIN TIPCARGA G ON D.TIPOCARGA = G.TIPOCARGA INNER JOIN PAIS S ON P.PAIS = S.PAIS WHERE BL_ORIG = '" + wbl.Trim() +"'";
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.Fill(DtExterna);

                    if (DtExterna.Rows.Count > 0)
                    {
                        string wpto = DtExterna.Rows[0]["NMB"].ToString().Trim();
                        DateTime wfecha = Convert.ToDateTime(DtExterna.Rows[0]["FCB"]);
                        string wfcb = wfecha.Year.ToString() + "-" + wfecha.Month.ToString().PadLeft(2,'0') + "-" + wfecha.Day.ToString().PadLeft(2, '0');
                        string wpais = DtExterna.Rows[0]["NUMERO"].ToString().Trim();
                        string wbult = DtExterna.Rows[0]["PQT"].ToString().Trim();
                        string wcntr = DtExterna.Rows[0]["IDEN"].ToString().Trim();
                        string wpeso = DtExterna.Rows[0]["KG_CNTR"].ToString().Trim();
                        string wcarga = DtExterna.Rows[0]["CARGA"].ToString().Trim();
                        string wdcp = DtExterna.Rows[0]["DCP"].ToString().Trim();
                        string wsello = DtExterna.Rows[0]["SELLO"].ToString().Trim();
                        string wfile = DtExterna.Rows[0]["BOOKING"].ToString().Trim();
                        string descr = "1X" + DtExterna.Rows[0]["TAM"].ToString().Trim() + " " + wbult + " " + wcarga + "(S) " + wdcp + " " + wsello + " DTM No." + wcns + " DO No. " + wfile;

                        lbl_nit_35.Text = wtertr; //Nit Transportador
                        lbl_dv_36.Text = wdgvtr; // Dv Nit Transportador
                        lbl_razonsocial_37.Text = wnomtr; //Razon social transportador
                        lbl_codigo_38.Text = wcodtr; // Codigo Usiario transportador
                        lbl_embarque_48.Text = wpto; //Puerto Embarque
                        lbl_codigo_50.Text = wADorg; //Aduana Origen
                        lbl_codigo_51.Text = wADdst; //Aduana destino
                        lbl_manifiesto_52.Text = wc1165; //Manifiesto.
                        lbl_fecha_53.Text = wfec; //Fecha llegada
                        lbl_documento_54.Text = wbl; //Documento de transporte
                        lbl_fecha_55.Text = wfcb; //aaaa-MM-dd fecha
                        lbl_razon_56.Text = wnomdepo; //Razon social o zona franca
                        lbl_codigo_57.Text = wcoddepo;//Codigo de razón social?
                        lbl_fob_58.Text = wfob; //FOB
                        lbl_pais_59.Text = wpais; //Codigo pais procedencia
                        lbl_bultos_60.Text = wbult; //Cantidad de bultos.
                        lbl_numero_61.Text = wcntr; //Identificación unidad de carga
                        lbl_peso_64.Text = wpeso; //Peso bruto declarado
                        lbl_descripcion_66.Text = descr;

                        lbl_nit_24.Text = wOper[0];     //Nit Operador
                        lbl_razon_26.Text = wOper[1];     //Nit Operador
                        lbl_dv_25.Text = wOper[2];     //Nit Operador
                        lbl_registro_27.Text = wOper[3];     //Nit Operador
                        lbl_codigo_28.Text = wOper[4];     //Nit Operador

                        lbl_nit_29.Text = wUsrDian[0];     //Nit usuario DIAN
                        lbl_apellido1_31.Text = wUsrDian[3];     //dig V USUARIO DIAN
                        lbl_apellido2_32.Text = wUsrDian[4];     // USUARIO DIAN
                        lbl_nombre1_33.Text = wUsrDian[1];     // USUARIO DIAN
                        lbl_nombre2.Text = wUsrDian[2];     // USUARIO DIAN

                        if (DtExterna.Rows.Count > 0)
                        {
                            string cntrs = "";
                            foreach (DataRow dr in DtExterna.Rows)
                            {
                                cntrs = cntrs + dr["IDEN"].ToString().Trim() + ",";
                            }
                            if (DtExterna.Rows.Count > 1)
                            {
                                string url = "/ModDocu/PrintDIAN660_2.aspx?cntrs=" + cntrs;
                                string coms = "window.open('" + url + "','_blank', 'popup_window', 'fullscreen=yes,height=900,left=0,top=0,resizable=yes');";
                                Page.ClientScript.RegisterStartupScript(this.GetType(), "closeRadWindow()", coms, true);
                            }
                        }
                    }

                }

            }
        }
    }
}