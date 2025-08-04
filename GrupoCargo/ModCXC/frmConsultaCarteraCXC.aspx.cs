using GrupoCargo.GenaralDao;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace GrupoCargo.ModCXC
{
    public partial class frmConsultaCarteraCXC : System.Web.UI.Page
    {
        string empresa = "";
        DataTable DtFiltro = new DataTable();
        DataTable DtDetalle = new DataTable();
        DataTable DtCaugtdet = new DataTable();
        GeneralDAO gendao = new GeneralDAO();
        DataSet DsCArtera = new DataSet();

        protected void Page_Load(object sender, EventArgs e)
        {

            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            CargarPropiedades();

            if (IsPostBack == false)
            {
                Session["DtFiltro"] = null;
                Session["DtDetalle"] = null;

                DtDetalle.Columns.Add("DOCUMENTO", typeof(string));
                DtDetalle.Columns.Add("NUMERO_CPB", typeof(string));
                DtDetalle.Columns.Add("NUMERO_OBL", typeof(string));
                DtDetalle.Columns.Add("FECHA", typeof(DateTime));
                DtDetalle.Columns.Add("TERCERO", typeof(string));
                DtDetalle.Columns.Add("TER_RAZONS", typeof(string));
                DtDetalle.Columns.Add("SALDO", typeof(Decimal));
                DtDetalle.Columns.Add("CONCEPTO", typeof(string));
                DtDetalle.Columns.Add("COD_CUENTA", typeof(string));
                DtDetalle.Columns.Add("LNA", typeof(string));
                DtDetalle.Columns.Add("WFILE", typeof(string));
                DtDetalle.Columns.Add("CABECERA", typeof(string));
                DtDetalle.Columns.Add("MVOCD", typeof(string));

                Session["DtDetalle"] = DtDetalle;

                DtCaugtdet.Columns.Add("DOCUMENTO", typeof(string));
                DtCaugtdet.Columns.Add("NUMERO_CPB", typeof(string));
                DtCaugtdet.Columns.Add("NUMERO_OBL", typeof(string));
                DtCaugtdet.Columns.Add("FECHA", typeof(DateTime));
                DtCaugtdet.Columns.Add("SALDO", typeof(Decimal));
                DtCaugtdet.Columns.Add("CONCEPTO", typeof(string));
                DtCaugtdet.Columns.Add("WFILE", typeof(string));
                DtCaugtdet.Columns.Add("MVOCD", typeof(string));

                Session["DtCaugtdet"] = DtCaugtdet;
            }
            else
            {
                if (Session["DtDetalle"] != null)
                {
                    DtDetalle = (DataTable)Session["DtDetalle"];
                }

                if (Session["DtCaugtdet"] != null)
                {
                    DtCaugtdet = (DataTable)Session["DtCaugtdet"];
                }
            }
        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TERCERO", "");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }
        protected void btnConsulta_Click(object sender, EventArgs e)
        {
            string wter = "";
            string woblig = "";

            if(cboTERCERO.SelectedValue != null && cboTERCERO.SelectedValue != "")
            {
                wter = cboTERCERO.SelectedValue.Trim();
                woblig = "";
            }
            if (txtObligacion.Text != null && txtObligacion.Text != "")
            {
                woblig = txtObligacion.Text.Trim().ToUpper();
                wter = "";
            }

            DsCArtera.Clear();
            DtDetalle.Clear();
            RdDetalle.DataSource = null;
            RdDetalle.DataBind();
            DsCArtera = gendao.ConsultQuery("EXEC Sp_ConsultaCXC_Detalle '" + wter + "','" + woblig + "'", empresa);

            if(DsCArtera.Tables[0].Rows.Count > 0)
            {

                if (Session["DtDetalle"] != null)
                {
                    DtDetalle = (DataTable)Session["DtDetalle"];
                    DataRow[] drHead;
                    drHead = DsCArtera.Tables[0].Select("CABECERA='H'");
                    if(drHead.Length > 0)
                    {
                        foreach(DataRow wr in drHead)
                        {
                            DataRow rg = DtDetalle.NewRow();
                            rg["DOCUMENTO"] = wr["DOCUMENTO"];
                            rg["NUMERO_CPB"] = wr["NUMERO_CPB"];
                            rg["NUMERO_OBL"] = wr["NUMERO_OBL"];
                            rg["FECHA"] = wr["FECHA"];
                            rg["TERCERO"] = wr["TERCERO"];
                            rg["TER_RAZONS"] = wr["TER_RAZONS"];
                            rg["SALDO"] = wr["SALDO"];
                            rg["CONCEPTO"] = wr["CONCEPTO"];
                            rg["COD_CUENTA"] = wr["COD_CUENTA"];
                            rg["LNA"] = wr["LNA"];
                            rg["WFILE"] = wr["WFILE"];
                            rg["CABECERA"] = wr["CABECERA"];
                            rg["MVOCD"] = wr["MVOCD"];

                            DtDetalle.Rows.Add(rg);
                        }

                        Session["DsCArtera"] = DsCArtera;

                        if (woblig != "")
                        {
                            string wterc = drHead[0]["TERCERO"].ToString().Trim();
                            string wcod = drHead[0]["COD_CUENTA"].ToString().Trim();
                            string woblg = drHead[0]["NUMERO_OBL"].ToString().Trim();
                            string wLNA = drHead[0]["LNA"].ToString().Trim();
                            buscadetalle(wterc, wcod, woblg, wLNA);
                        }
                    }

                }
            }

            Session["DtDetalle"] = DtDetalle;
            FiltroRevisar.DataSource = DtDetalle;
            FiltroRevisar.DataBind();
            

        }

        protected void FiltroRevisar_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (Session["DsCArtera"] != null)
                {
                    DsCArtera = (DataSet)Session["DsCArtera"];

                    switch (e.CommandName)
                    {
                        case "Selected":
                            GridEditableItem item = (GridEditableItem)e.Item;
                            Hashtable llave = new Hashtable();
                            string wter = item["TERCERO"].Text.Trim();
                            string wcod = item["COD_CUENTA"].Text.Trim();
                            string woblg = item["NUMERO_OBL"].Text.Trim();
                            string wLNA = item["LNA"].Text.Trim();
                            buscadetalle(wter, wcod, woblg, wLNA);
                            break;

                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }
        }

        void buscadetalle(string wter, string wcod, string woblg, string wLNA)
        {
            if (Session["DsCArtera"] != null)
            {
                DsCArtera = (DataSet)Session["DsCArtera"];
                DtCaugtdet.Clear();
                DataRow[] drHead;
                drHead = DsCArtera.Tables[0].Select("TERCERO='" + wter + "' AND COD_CUENTA='" + wcod + "' AND NUMERO_OBL='" + woblg + "' AND LNA='" + wLNA + "' AND CABECERA = 'M'");
                if (drHead.Length > 0)
                {
                    foreach (DataRow wr in drHead)
                    {
                        DataRow rg = DtCaugtdet.NewRow();
                        rg["DOCUMENTO"] = wr["DOCUMENTO"];
                        rg["NUMERO_CPB"] = wr["NUMERO_CPB"];
                        rg["NUMERO_OBL"] = wr["NUMERO_OBL"];
                        rg["FECHA"] = wr["FECHA"];
                        rg["SALDO"] = wr["SALDO"];
                        rg["CONCEPTO"] = wr["CONCEPTO"];
                        rg["WFILE"] = wr["WFILE"];
                        rg["MVOCD"] = wr["MVOCD"];

                        DtCaugtdet.Rows.Add(rg);
                    }

                    Session["DtCaugtdet"] = DtCaugtdet;
                    RdDetalle.DataSource = DtCaugtdet;
                    RdDetalle.DataBind();
                }
            }
        }
    }
}