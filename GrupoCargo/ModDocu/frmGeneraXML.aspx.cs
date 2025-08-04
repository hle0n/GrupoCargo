using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;

using System.Configuration;
using System.Data;
using System.Data.OleDb;
using Telerik.Web.UI;
using GrupoCargo.GeneralDao;

namespace GrupoCargo.ModDocu
{
    public partial class frmGeneraXML : System.Web.UI.Page
    {


        DataSet DSXML = new DataSet();
        string empresa = "";
        GeneralDAO genraldat = new GeneralDAO();
        GeneraXMLBlHijos jj = new GeneraXMLBlHijos();

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            DSXML.Clear();
            RdDetalle.DataSource = null;

            //DSXML = genraldat.ConsultQuery("SELECT BLMASTER, NAV, BOOKING AS NEGOCIO, DISCH AS PTO, LINEA, SUBSTRING(CLT, 1, 60) AS SHIPPER FROM BL WHERE RTRIM(VIAJE) = '" + RtxtViaje.Text.Trim().ToUpper() + "' AND RTRIM(BL_ORIG) = RTRIM(BLMASTER)  and BL_ORIG NOT IN(SELECT C.BL_ORIG FROM CODIGOS_DIAN_RSV C)", empresa);
            DSXML = genraldat.ConsultQuery("SELECT BLMASTER, NAV, BOOKING AS NEGOCIO, DISCH AS PTO, LINEA, SUBSTRING(CLT, 1, 60) AS SHIPPER FROM BL WHERE RTRIM(VIAJE) = '" + RtxtViaje.Text.Trim().ToUpper() + "' AND RTRIM(BL_ORIG) = RTRIM(BLMASTER) ", empresa);

            if (DSXML.Tables[0].Rows.Count > 0)
            {
                RdDetalle.DataSource = DSXML.Tables[0];
                Session["DSXML"] = DSXML;
            }
            RdDetalle.DataBind();

        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            if (txtCodigos1166.Text != null && txtCodigos1166.Text.Trim() != "")
            {
                if (Session["DSXML"] != null)
                {
                    DSXML = (DataSet)Session["DSXML"];
                }

                //**************************
                string buscacod = "";

                foreach (GridDataItem item in RdDetalle.Items)
                {
                    string WMaster = Convert.ToString(item["BLMASTER"].Text).Trim();
                    RadCheckBox box = (RadCheckBox)item.FindControl("Sel");
                    if (box.Checked == true)
                    {
                        if (buscacod == "")
                        {
                            buscacod = "'" + WMaster.Trim().ToUpper() + "'";
                        }
                        else
                        {
                            buscacod = buscacod + ",'" + WMaster.Trim().ToUpper() + "'";
                        }
                    }
                }

                txtCodigos1166.Text.Trim().Replace("]", "");
                txtCodigos1166.Text.Trim().Replace("[", "");
                GeneralDAO GenDAO = new GeneralDAO();
                DataSet dsCuantosBL = new DataSet();
                dsCuantosBL = GenDAO.ConsultQuery("select BL_ORIG FROM BL WHERE BLMASTER IN (" + buscacod + ") ", empresa);
                rdnCodDIAN.Value = Convert.ToDouble(dsCuantosBL.Tables[0].Rows.Count);
                rdnCodDIAN.DataBind();

                string[] wcodigos = txtCodigos1166.Text.Trim().Split(',');
                if (wcodigos.Length < rdnCodDIAN.Value)
                {
                    RadNotification1.Show("La cantidad de codigos no corresponde a la requerida !!");
                }
                else
                {
                    try
                    {

                        string resp = jj.GeneraXMLDIAN(buscacod, empresa, txtCodigos1166.Text.Trim());

                        if (!resp.Contains("ERROR"))
                        {
                            lblRespuesta.ForeColor = System.Drawing.Color.Green;
                            lblRespuesta.Text = "Archivo generado correctamente en: " + resp;
                            DSXML.Clear();
                            Session["DSXML"] = null;
                        }
                        else
                        {
                            lblRespuesta.ForeColor = System.Drawing.Color.Red;
                            lblRespuesta.Text = $"Archivo con errores: {resp}";
                            DSXML.Clear();
                            Session["DSXML"] = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        RadNotification1.Show($"Error al generar el XML: {ex.Message}");
                    }
                }
            }
            else
            {
                RadNotification1.Show("La cantidad de codigos no corresponde a la requerida !!");
            }
        }

        protected void RdDetalle_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["DSXML"] != null)
            {
                DSXML = (DataSet)Session["DSXML"];
                RdDetalle.DataSource = DSXML.Tables[0];
            }
        }
    }
}