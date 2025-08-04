using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Text;
using GrupoCargo.GenaralDao;
using System.Collections;
using GrupoCargo.GeneralEntid;
using Telerik.Reporting.Processing;
using Telerik.ReportViewer.Html5.WebForms;
using ReportesCargo.ModContab;
using System.Web.Services;
using System.Web.Script.Services;

namespace GrupoCargo.ModContab
{
    public partial class frmMovContable : System.Web.UI.Page
    {
        GeneralDAO gendao = new GeneralDAO();
        string NomCab = "";
        string NomDet = "";
        string empresa = "";
        DataTable DsMovdet = new DataTable();
        DataTable DtMovgen = new DataTable();
        DataTable DtCuentas = new DataTable();
        DataTable DtCenCosto = new DataTable();


        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            if (IsPostBack == false)
            {
                laEmpresa.Value = empresa;
                Session["empresa"] = empresa;
                Session["DsMovdet"] = null;
                Rdfechaproceso.SelectedDate = DateTime.Now;

                string sqlSelectCommand = "SELECT DOCUMENTO, NUMERO_CPB, COD_CUENTA, MDE_CONCEP, TERCERO, LNA, CEN_COSTO, SUB_COSTO, CIUDAD, MDE_TMVTO, MDE_VALOR, MDE_DOCRE1, MDE_DOCRE2, FILE_NUM, CIT, COD_PRE, NUM_ITEM FROM MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString().Trim() + " WHERE 1=2";
                DsMovdet = GetData(sqlSelectCommand);
                DetalleMov.DataSource = DsMovdet;
                Session["DsMovdet"] = DsMovdet;

                sqlSelectCommand = "select rtrim(cod_cuenta) as cod_cuenta,rtrim(cod_cuenta)+'-'+rtrim(cue_descri) as nombre, CUE_NATURA,CUE_TASI_R, CUE_INTERF from CUENTAS where cue_activa='S' and CUE_TERMIN='S' order by cod_cuenta";
                DtCuentas = GetData(sqlSelectCommand);
                Session["DtCuentas"] = DtCuentas;

                AdicionaRegistro();

            }
            else
            {
                if (Session["DsMovdet"] != null)
                {
                    DsMovdet = (DataTable)Session["DsMovdet"];
                    DetalleMov.DataSource = DsMovdet;
                }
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


        protected void cboCuenta_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(COD_CUENTA) AS COD_CUENTA,(RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI)) AS NOMBRE FROM CUENTAS where CUE_TERMIN = 'S' AND COD_CUENTA like '" + e.Text + "%' OR CUE_DESCRI like '" + e.Text + "%'  ORDER BY CUE_DESCRI ";
            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "COD_CUENTA";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }


        protected void cbotercero_dt_Init(object sender, EventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            if (combo.Text == "")
            {
                if (XcboTERCERO.SelectedValue != null && XcboTERCERO.SelectedValue != "")
                {
                    combo.ClearSelection();
                    combo.Items.Clear();
                    DataTable DtExterna = new DataTable();
                    string sqlSelectCommand = "SELECT rtrim(TERCERO) as TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where TERCERO = '" + XcboTERCERO.SelectedValue + "'";
                    DtExterna = GetData(sqlSelectCommand);
                    combo.ClearSelection();
                    combo.Items.Clear();
                    combo.DataSource = DtExterna;
                    combo.DataTextField = "NOMBRE";
                    combo.DataValueField = "TERCERO";
                    combo.Font.Size = 8;
                    combo.Font.Name = "Tahoma";
                    combo.SelectedValue = XcboTERCERO.SelectedValue;

                    combo.DataBind();
                }
            }

        }

        protected void cbotercero_dt_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(TERCERO) AS TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where ACTIVO = 1 AND TERCERO like '" + e.Text + "%' OR TER_RAZONS like '" + e.Text + "%' ORDER BY TER_RAZONS ";

            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "TERCERO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void cbociudades_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 CODIGO,(RTRIM(CODIGO) + '-' + RTRIM(DESCRIPC)) AS NOMBRE FROM CIUDAD where PAIS='CO' AND CODIGO like '" + e.Text + "%' OR DESCRIPC like '" + e.Text + "%' ORDER BY DESCRIPC ";

            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CODIGO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void cbocosto_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            string sqlcomm = "SELECT TOP 20 RTRIM(CEN_COSTO) AS CEN_COSTO,(RTRIM(CCO_DESCRI)) AS NOMBRE FROM TABCCOST where SUB_COSTO='' AND CEN_COSTO LIKE '%" + e.Text + "%' OR CCO_DESCRI LIKE '%" + e.Text + "%'  ORDER BY CEN_COSTO ";
            combo.DataSource = GetData(sqlcomm);
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CEN_COSTO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";
            combo.DataBind();
        }


        protected void cboitem_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 CIT,(RTRIM(CIT) + '-' + RTRIM(DSC)) AS NOMBRE FROM ITEM_CAB where CIT like '" + e.Text + "%' OR DSC like '" + e.Text + "%' ORDER BY DSC ";

            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CIT";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void cboPresupuesto_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 CODIGO,(RTRIM(CODIGO) + '-' + RTRIM(DESCRIP)) AS NOMBRE FROM PRE_FAM2 where CODIGO like '" + e.Text + "%' OR DESCRIP like '" + e.Text + "%' ORDER BY DESCRIP ";

            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CODIGO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void cboFile_num_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(CODIGO) AS CODIGO,RTRIM(CODIGO) AS NOMBRE FROM FILECAB where CODIGO like '" + e.Text + "%' ORDER BY CODIGO ";
            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CODIGO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void XcboTERCERO_dt_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(TERCERO) AS TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where ACTIVO = 1 AND TERCERO like '" + e.Text + "%' OR TER_RAZONS like '" + e.Text + "%' ORDER BY TER_RAZONS ";

            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "TERCERO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void DetalleMov_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (Session["DsMovdet"] != null)
                {
                    DsMovdet = (DataTable)Session["DsMovdet"];

                    switch (e.CommandName)
                    {
                        //case "Selected":

                        //    break;
                        //case "Edit":
                        //    GridEditableItem item = (GridEditableItem)e.Item;
                        //    Hashtable llave = new Hashtable();
                        //    foreach (string i in RadGridAutomatica.MasterTableView.DataKeyNames)
                        //    {
                        //        llave.Add(i, item.GetDataKeyValue(i).ToString());
                        //    }
                        //    Session["llave"] = llave;
                        //    Session["tabla"] = cboListaTablas.SelectedValue;
                        //    Response.Redirect("~/ModAdmin/frmControlDinamico.aspx");
                        //    break;
                        case "Eliminar":

                            int index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = DetalleMov.Rows[index];

                            string KeyValor = DetalleMov.DataKeys[index].Value.ToString();
                            string campos = string.Empty, value = string.Empty;

                            DataRow[] Dr = DsMovdet.Select("NUM_ITEM='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                //Dr[0].Delete();         // Solo marca el registro como eliminado
                                //Dr[0].AcceptChanges();
                                DsMovdet.Rows.Remove(Dr[0]);
                                Session["DsMovdet"] = DsMovdet;
                                DetalleMov.DataSource = DsMovdet;
                                DetalleMov.DataBind();
                            }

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

        protected void cboMovimiento_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;
            DataTable DtExterna = new DataTable();
            //string sqlSelectCommand = "select valorcd AS CODIGO, NombreCD AS NOMBRE from ULS.DBO.Tbl_EstadoGen WHERE VALORCD = '" + e.Text + "'";
            string sqlSelectCommand = "select valorcd AS CODIGO, NombreCD AS NOMBRE from ULS.DBO.Tbl_EstadoGen";
            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CODIGO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";
            combo.DataBind();
        }
        //protected void RdDetalle_PreRender(object sender, EventArgs e)
        //{
        //    RadGrid Rg = (RadGrid)sender;

        //    if (Session["DsMovdet"] != null)
        //    {
        //        DsMovdet = (DataTable)Session["DsMovdet"];
        //    }


        //    int cont = 0;
        //    foreach (Telerik.Web.UI.GridDataItem item in Rg.Items)
        //    {

        //        DataRow dr = DsMovdet.Rows[cont];
        //        if (!dr.RowState.Equals(DataRowState.Deleted))
        //        {

        //            RadComboBox RcCod = item.FindControl("cboCuenta") as RadComboBox;
        //            RadTextBox TCod = item.FindControl("txtCuenta") as RadTextBox;
        //            RadComboBox cboRef1 = item.FindControl("cboRef01") as RadComboBox;
        //            RadComboBox cboTerc = item.FindControl("cbotercero_dt") as RadComboBox;
        //            RadComboBox cboline = item.FindControl("cbolinea") as RadComboBox;
        //            RadComboBox cbociud = item.FindControl("cbociudades") as RadComboBox;
        //            RadComboBox cbocc = item.FindControl("cbocosto") as RadComboBox;
        //            RadComboBox cbosubC = item.FindControl("cbosubcosto") as RadComboBox;
        //            RadComboBox cbofile = item.FindControl("cboFile_num") as RadComboBox;
        //            RadComboBox cboitem = item.FindControl("cboitem") as RadComboBox;
        //            RadComboBox cboppto = item.FindControl("cboPresupuesto") as RadComboBox;
        //            RadComboBox cbotmvto = item.FindControl("cboMovimiento") as RadComboBox;

        //            string wcodigo = Convert.ToString(dr["COD_CUENTA"]).Trim();
        //            string wcboTerc = Convert.ToString(dr["TERCERO"]).Trim();
        //            string wcboline = Convert.ToString(dr["LNA"]).Trim();

        //            string wcboRef = "";
        //            if (dr["MDE_DOCRE1"] != null)
        //            {
        //                wcboRef = Convert.ToString(dr["MDE_DOCRE1"]).Trim();
        //            }
        //            string wcbociud = Convert.ToString(dr["CIUDAD"]).Trim();
        //            string wcenCC = Convert.ToString(dr["CEN_COSTO"]).Trim();
        //            string wcbosubC = Convert.ToString(dr["SUB_COSTO"]).Trim();
        //            string wcbofile = Convert.ToString(dr["FILE_NUM"]).Trim();
        //            string wcbomtv = Convert.ToString(dr["MDE_TMVTO"]);
        //            string wcboitem = Convert.ToString(dr["CIT"]).Trim();
        //            string wcboppto = Convert.ToString(dr["COD_PRE"]).Trim();

        //            if (RcCod != null)
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "SELECT TOP 20 RTRIM(COD_CUENTA) AS COD_CUENTA,(RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI)) AS NOMBRE FROM CUENTAS where COD_CUENTA ='" + wcodigo.Trim() + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                RcCod.ClearSelection();
        //                RcCod.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                RcCod.DataSource = DtExterna;
        //                RcCod.DataTextField = "NOMBRE";
        //                RcCod.DataValueField = "COD_CUENTA";
        //                RcCod.Font.Size = 8;
        //                RcCod.Font.Name = "Tahoma";
        //                RcCod.SelectedValue = wcodigo.Trim();
        //                RcCod.DataBind();

        //            }

        //            if (cboTerc != null && wcboTerc != null && wcboTerc != "")
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "SELECT TOP 20 RTRIM(TERCERO) AS TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where TERCERO ='" + wcboTerc.Trim() + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                cboTerc.ClearSelection();
        //                cboTerc.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                cboTerc.DataSource = DtExterna;
        //                cboTerc.DataTextField = "NOMBRE";
        //                cboTerc.DataValueField = "TERCERO";
        //                cboTerc.Font.Size = 8;
        //                cboTerc.Font.Name = "Tahoma";
        //                cboTerc.SelectedValue = wcboTerc.Trim();
        //                cboTerc.DataBind();

        //            }


        //            if (cboline != null && wcboline != null && wcboline.Trim() != "")
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "SELECT TOP 20 RTRIM(LNA) LNA,(RTRIM(LNA) + '-' + RTRIM(NOL)) AS NOMBRE FROM LINEAMAR where LNA ='" + wcboline.Trim() + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                cboline.ClearSelection();
        //                cboline.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                cboline.DataSource = DtExterna;
        //                cboline.DataTextField = "NOMBRE";
        //                cboline.DataValueField = "LNA";
        //                cboline.Font.Size = 8;
        //                cboline.Font.Name = "Tahoma";
        //                cboline.SelectedValue = wcboline;
        //                cboline.DataBind();

        //            }

        //            if (cbociud != null && wcbociud != null && wcbociud.Trim() != "")
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "SELECT TOP 20 RTRIM(CODIGO) CODIGO,(RTRIM(CODIGO) + '-' + RTRIM(DESCRIPC)) AS NOMBRE FROM CIUDAD where CODIGO ='" + wcbociud.Trim() + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                cbociud.ClearSelection();
        //                cbociud.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                cbociud.DataSource = DtExterna;
        //                cbociud.DataTextField = "NOMBRE";
        //                cbociud.DataValueField = "CODIGO";
        //                cbociud.Font.Size = 8;
        //                cbociud.Font.Name = "Tahoma";
        //                cbociud.SelectedValue = wcbociud;
        //                cbociud.DataBind();

        //            }

        //            if (cbocc != null)
        //            {

        //                DataTable DtExterna = new DataTable();
        //                string sqlcomm = "SELECT TOP 20 RTRIM(CEN_COSTO) AS CEN_COSTO,(RTRIM(CCO_DESCRI)) AS NOMBRE FROM TABCCOST where CEN_COSTO ='" + wcenCC.Trim() + "'";

        //                cbocc.ClearSelection();
        //                cbocc.Items.Clear();
        //                cbocc.DataSource = GetData(sqlcomm);
        //                cbocc.DataTextField = "NOMBRE";
        //                cbocc.DataValueField = "CEN_COSTO";
        //                cbocc.Font.Size = 8;
        //                cbocc.Font.Name = "Tahoma";
        //                cbocc.SelectedValue = wcenCC.Trim();
        //                cbocc.DataBind();

        //            }

        //            if (cbocc != null && cbosubC != null && wcbosubC != null && wcbosubC.Trim() != "")
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "SELECT TOP 20 RTRIM(SUB_COSTO) AS SUB_COSTO,(RTRIM(SUB_COSTO) + '-' + RTRIM(CCO_DESCRI)) AS NOMBRE FROM TABCCOST where CEN_COSTO = '" + cbocc.SelectedValue.Trim() + "' AND SUB_COSTO ='" + wcbosubC.Trim() + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                cbosubC.ClearSelection();
        //                cbosubC.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                cbosubC.DataSource = DtExterna;
        //                cbosubC.DataTextField = "NOMBRE";
        //                cbosubC.DataValueField = "SUB_COSTO";
        //                cbosubC.Font.Size = 8;
        //                cbosubC.Font.Name = "Tahoma";
        //                cbosubC.SelectedValue = wcbosubC.Trim();
        //                cbosubC.DataBind();

        //            }

        //            if (cbofile != null && wcbofile != null && wcbofile.Trim() != "")
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "SELECT TOP 20 RTRIM(CODIGO) AS CODIGO,RTRIM(CODIGO) AS NOMBRE FROM FILECAB where CODIGO ='" + wcbofile + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                cbofile.ClearSelection();
        //                cbofile.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                cbofile.DataSource = DtExterna;
        //                cbofile.DataTextField = "NOMBRE";
        //                cbofile.DataValueField = "CODIGO";
        //                cbofile.Font.Size = 8;
        //                cbofile.Font.Name = "Tahoma";
        //                cbofile.SelectedValue = wcbofile.Trim();
        //                cbofile.DataBind();

        //            }

        //            if (cboitem != null && wcboitem != null && wcboitem.Trim() != "")
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "SELECT TOP 20 CIT AS CODIGO,(RTRIM(CIT) + '-' + RTRIM(DSC)) AS NOMBRE FROM ITEM_CAB where CIT ='" + wcboitem + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                cboitem.ClearSelection();
        //                cboitem.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                cboitem.DataSource = DtExterna;
        //                cboitem.DataTextField = "NOMBRE";
        //                cboitem.DataValueField = "CODIGO";
        //                cboitem.Font.Size = 8;
        //                cboitem.Font.Name = "Tahoma";
        //                cboitem.SelectedValue = wcboitem;
        //                cboitem.DataBind();

        //            }

        //            if (cboppto != null && wcboppto != null && wcboppto.Trim() != "")
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "SELECT TOP 20 RTRIM(CODIGO) CODIGO,(RTRIM(CODIGO) + '-' + RTRIM(DESCRIP)) AS NOMBRE FROM PRE_FAM2 where CODIGO ='" + wcboppto + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                cboppto.ClearSelection();
        //                cboppto.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                cboppto.DataSource = DtExterna;
        //                cboppto.DataTextField = "NOMBRE";
        //                cboppto.DataValueField = "CODIGO";
        //                cboppto.Font.Size = 8;
        //                cboppto.Font.Name = "Tahoma";
        //                cboppto.SelectedValue = wcboppto.Trim();
        //                cboppto.DataBind();

        //            }

        //            if (cboRef1 != null && wcboRef != null && wcboRef.Trim() != "")
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "SELECT TOP 20 rtrim(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30),ABS(TOT_CREDIT-TOT_DEBITO)) AS NOMBRE FROM HOJACXP WHERE COD_CUENTA='" + wcodigo + "' AND TERCERO = '" + wcboTerc + "' AND LNA = '" + wcboline + "' AND NUMERO_OBL ='" + wcboRef + "'" +
        //                " UNION " + "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30), ABS(TOT_DEBITO - TOT_CREDIT)) AS NOMBRE FROM HOJACXC WHERE COD_CUENTA = '" + wcodigo + "' AND TERCERO = '" + wcboTerc + "' AND LNA = '" + wcboline + "' AND NUMERO_OBL ='" + wcboRef + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                cboRef1.ClearSelection();
        //                cboRef1.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                cboRef1.DataSource = DtExterna;
        //                cboRef1.DataTextField = "NOMBRE";
        //                cboRef1.DataValueField = "CODIGO";
        //                cboRef1.Font.Size = 8;
        //                cboRef1.Font.Name = "Tahoma";
        //                if (DtExterna.Rows.Count > 0)
        //                {
        //                    cboRef1.SelectedValue = wcboRef;
        //                }
        //                else
        //                {
        //                    if (wcboRef != "")
        //                    {
        //                        cboRef1.Text = wcboRef;
        //                    }
        //                }
        //                cboRef1.DataBind();
        //            }

        //            if (cbotmvto != null)
        //            {
        //                DataTable DtExterna = new DataTable();
        //                string sqlSelectCommand = "select valorcd AS CODIGO, NombreCD AS NOMBRE from Tbl_EstadoGen WHERE VALORCD = '" + wcbomtv + "'";

        //                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //                cbotmvto.Items.Clear();
        //                adapter.Fill(DtExterna);
        //                cbotmvto.DataSource = DtExterna;
        //                cbotmvto.DataTextField = "NOMBRE";
        //                cbotmvto.DataValueField = "CODIGO";
        //                cbotmvto.Font.Size = 8;
        //                cbotmvto.Font.Name = "Tahoma";
        //                cbotmvto.SelectedValue = wcbomtv;
        //                cbotmvto.DataBind();
        //            }
        //        }           // fin del if Deleted

        //        cont++;

        //    }       //  fin del FOReach
        //}

        //protected void RdDetalle_ItemCommand(object sender, GridCommandEventArgs e)
        //{
        //    try
        //    {
        //        if (Session["DsMovdet"] != null)
        //        {
        //            DsMovdet = (DataTable)Session["DsMovdet"];
        //            RdDetalle.DataSource = DsMovdet;

        //            switch (e.CommandName)
        //            {
        //                //case "Selected":

        //                //    break;
        //                //case "Edit":
        //                //    GridEditableItem item = (GridEditableItem)e.Item;
        //                //    Hashtable llave = new Hashtable();
        //                //    foreach (string i in RadGridAutomatica.MasterTableView.DataKeyNames)
        //                //    {
        //                //        llave.Add(i, item.GetDataKeyValue(i).ToString());
        //                //    }
        //                //    Session["llave"] = llave;
        //                //    Session["tabla"] = cboListaTablas.SelectedValue;
        //                //    Response.Redirect("~/ModAdmin/frmControlDinamico.aspx");
        //                //    break;
        //                case "Eliminar":

        //                    //string Nomtabla = RcbTablas.SelectedValue.Trim();

        //                    GridEditableItem itemD = (GridEditableItem)e.Item;
        //                    string campos = string.Empty, value = string.Empty;
        //                    foreach (string i in RdDetalle.MasterTableView.DataKeyNames)
        //                    {
        //                        if (!campos.Equals(string.Empty))
        //                            campos += " and ";
        //                        if (itemD.GetDataKeyValue(i).GetType().ToString().Equals("System.DateTime"))
        //                            campos += "(DATEADD(ms, -DATEPART(ms," + i + "), " + i + ")) = ";
        //                        else
        //                            campos += i + " = ";
        //                        value = itemD.GetDataKeyValue(i).GetType().ToString();
        //                        switch (value)
        //                        {
        //                            case "System.DateTime":
        //                            case "System.String":
        //                                campos += "'" + itemD.GetDataKeyValue(i).ToString().Trim() + "'";
        //                                break;
        //                            case "System.Int32":
        //                                campos += itemD.GetDataKeyValue(i).ToString().Trim();
        //                                break;
        //                            default:
        //                                campos += "'" + itemD.GetDataKeyValue(i).ToString().Trim() + "'";
        //                                break;
        //                        }
        //                    }

        //                    DataRow[] Dr = DsMovdet.Select("" + campos, "");
        //                    if (Dr.Length > 0)
        //                    {
        //                        Dr[0]["MDE_VALOR"] = 0;
        //                        Dr[0].Delete();         // Solo marca el registro como eliminado
        //                        Dr[0].AcceptChanges();
        //                        DsMovdet.AcceptChanges();
        //                        //DsMovdet.Rows.Remove(Dr[0]);
        //                        Session["DsMovdet"] = DsMovdet;
        //                        RdDetalle.DataSource = DsMovdet;
        //                        RdDetalle.DataBind();

        //                        var wwcred = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'");
        //                        var wwdeb = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'");
        //                        if (wwcred.GetType().ToString() != "System.DBNull")
        //                        {
        //                            decimal totcrd = Convert.ToDecimal(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'"));
        //                            XRtxnCREDITO.Value = Convert.ToDouble(totcrd);
        //                        }
        //                        else
        //                        {
        //                            XRtxnCREDITO.Value = Convert.ToDouble(0);
        //                        }
        //                        if (wwdeb.GetType().ToString() != "System.DBNull")
        //                        {
        //                            decimal totdbt = Convert.ToDecimal(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'"));
        //                            XRtxnDEBITO.Value = Convert.ToDouble(totdbt);
        //                        }
        //                        else
        //                        {
        //                            XRtxnDEBITO.Value = Convert.ToDouble(0);
        //                        }

        //                        XRtDiferencia.Value = XRtxnDEBITO.Value - XRtxnCREDITO.Value;
        //                    }

        //                    break;
        //                default:
        //                    break;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string error = ex.Message;

        //    }
        //}
        protected void btnGrabar_Click(object sender, EventArgs e)
        {
            int xmes = Rdfechaproceso.SelectedDate.Value.Date.Month;
            int xano = Rdfechaproceso.SelectedDate.Value.Date.Year;

            string sqlSelectCommand = "select CERRADO = substring(ACT_PERIOD, " + xmes.ToString() + ", 1) from APL_EST1 where ANO = " + xano.ToString();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtPerCerrado = new DataTable();
            adapter.Fill(DtPerCerrado);
            DataRow xwr = DtPerCerrado.Rows[0];


            if (xwr["CERRADO"].ToString() == "N")
            {
                if (Session["DsMovdet"] != null)
                {
                    foreach (GridViewRow row in DetalleMov.Rows)
                    {
                        string nume = Convert.ToString(DetalleMov.DataKeys[row.RowIndex].Values["NUM_ITEM"]);
                        DataRow[] Dr = DsMovdet.Select("NUM_ITEM='" + nume + "' AND COD_CUENTA = '' AND MDE_VALOR = 0");
                        if (Dr.Length > 0)
                        {
                            //Dr[0].Delete();
                            DsMovdet.Rows.Remove(Dr[0]);         // Solo marca el registro como eliminado
                            Session["DsMovdet"] = DsMovdet;
                            DetalleMov.DataSource = DsMovdet;
                            DetalleMov.DataBind();
                        }
                        //int posi = Convert.ToInt32(nume);
                        //Actualiza_Registro(row, posi);

                    }
                    DsMovdet = (DataTable)Session["DsMovdet"];

                    if (DsMovdet.Rows.Count > 0)      // VERIFICA SI HAY REGISTROS 
                    {
                        string Numdoc = RtxtNUMERO_CPB.Text;
                        string resulValida = validaformulariogrid();
                        if (resulValida == "")
                        {
                            string doc = cboDOCUMENTO.SelectedValue;
                            string num = Numdoc;
                            string NomGen = "MOVG" + Rdfechaproceso.SelectedDate.Value.Year.ToString().Trim();
                            string NomDet = "MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString().Trim();
                            string Conc = "";
                            string Terc = "";
                            string elimina = "";
                            if (XcboTERCERO.SelectedValue.Trim() != "")
                            {
                                Terc = XcboTERCERO.SelectedValue;
                            }
                            if (cboMGE_CONCPB.Text.Trim() != "")
                            {
                                Conc = cboMGE_CONCPB.Text.Trim().ToUpper();
                            }
                            string fecha = Rdfechaproceso.SelectedDate.Value.Year + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                            string wmes = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                            int cont = 1;


                            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

                            string sqlInserMovgT = "DELETE FROM " + NomGen + " WHERE DOCUMENTO='" + doc + "' AND NUMERO_CPB='" + num + "' ";
                            sqlInserMovgT = sqlInserMovgT + "INSERT INTO " + NomGen + "(DOCUMENTO,NUMERO_CPB,MGE_CONCPB,APLICA_CRE,FECHA_CREA,OPER_CREA,FECHA_UACT,OPER_UACT,MGE_LOTE,FRAUDE,CHEQUE,MES,TERCERO,BCO_CODIGO,ANULADO,LINEA,DCTO_REF,BLOQUEAR,YEAR)";
                            sqlInserMovgT = sqlInserMovgT + " VALUES('" + doc + "','" + Numdoc + "', '" + Conc + "',2,'" + fecha + "','" + persona.usuario.Trim() + "','" + fecha + "','" + persona.usuario.Trim() + "',0,'',''" +
                                ",'" + wmes + "','" + Terc + "','',0,'','',0,'" + xano.ToString().Trim() + "') ";

                            string CadValores = "";

                            string sqlUpdateCommandDET = "DELETE FROM " + NomDet + " WHERE DOCUMENTO = '" + doc + "' AND NUMERO_CPB = '" + num + "' " +
                                                            "DELETE FROM MOVICXC WHERE DOCUMENTO = '" + doc + "' AND NUMERO_CPB = '" + num + "' " +
                                                            "DELETE FROM MOVICXP WHERE DOCUMENTO = '" + doc + "' AND NUMERO_CPB = '" + num + "' " +
                                                            "DELETE FROM HOJACXP WHERE DOCUMENTO = '" + doc + "' AND NUMERO_CPB = '" + num + "' " +
                                                            "DELETE FROM HOJACXC WHERE DOCUMENTO = '" + doc + "' AND NUMERO_CPB = '" + num + "' " +
                                                            "DELETE FROM MOVGXLIQ WHERE DOCUMENTO = '" + doc + "' AND NUMERO_CPB = '" + num + "' ";
                            foreach (DataRow RgP in DsMovdet.Rows)
                            {
                                if (Convert.ToDecimal(RgP["MDE_VALOR"]) > 0)
                                {
                                    sqlUpdateCommandDET = sqlUpdateCommandDET + "INSERT INTO " + NomDet + "(DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO,SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE," +
                                    "IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR,ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,EXP_IMP," +
                                    "CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR) VALUES";

                                    CadValores = "";

                                    CadValores = CadValores + "('" + doc + "','" + Numdoc + "', '" + fecha + "','" + RgP["LNA"].ToString().Trim() + "','','" + RgP["CEN_COSTO"].ToString().Trim() + "','" + RgP["SUB_COSTO"].ToString().Trim() + "','" +
                                        RgP["TERCERO"].ToString() + "','" + RgP["COD_CUENTA"].ToString().Trim() + "',0" + ",'" + RgP["MDE_CONCEP"].ToString().Trim() + "','',''," + cont.ToString().Trim() + ",'" +
                                        RgP["MDE_TMVTO"].ToString().Trim() + "'," + RgP["MDE_VALOR"].ToString().Trim() + ",'" + RgP["MDE_DOCRE1"].ToString().Trim() + "','" + RgP["MDE_DOCRE2"].ToString().Trim() + "','','','" +
                                        wmes + "','',0,'" + RgP["LNA"].ToString().Trim() + "','','" + "','" + RgP["CIT"].ToString().Trim() + "',0,'',0,'','','','','','','" + RgP["CIUDAD"].ToString().Trim() + "','','" +
                                        RgP["FILE_NUM"].ToString().Trim() + "','" + RgP["COD_PRE"].ToString().Trim() + "',0,'" + xano.ToString().Trim() + "') ";

                                    cont++;

                                    sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;
                                }

                                if (RgP["MDE_DOCRE2"].ToString().Trim() == "NR" || RgP["MDE_DOCRE2"].ToString().Trim() == "NC")
                                {
                                    DataTable DtNotasCR = new DataTable();
                                    DtNotasCR = GetData("SELECT COD_CUENTA,LNA,TERCERO,(TOT_CREDIT-TOT_DEBITO) AS TOTAL FROM HOJACXC WHERE NUMERO_OBL='" + RgP["MDE_DOCRE1"].ToString().Trim() + "' AND TERCERO='" + RgP["TERCERO"].ToString() + "' AND DOCUMENTO = 'CU' AND TOT_CREDIT <> TOT_DEBITO");
                                    if (DtNotasCR.Rows.Count > 0)
                                    {
                                        DataRow rn = DtNotasCR.Rows[0];
                                        string wcodcuentanc = rn["COD_CUENTA"].ToString().Trim().Replace("83", "86");

                                        sqlUpdateCommandDET = sqlUpdateCommandDET + "INSERT INTO " + NomDet + "(DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO,SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE," +
                                        "IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR,ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,EXP_IMP," +
                                        "CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR) VALUES";

                                        CadValores = "";

                                        CadValores = CadValores + "('EU','" + Numdoc + "', '" + fecha + "','" + RgP["LNA"].ToString().Trim() + "','','" + RgP["CEN_COSTO"].ToString().Trim() + "','" + RgP["SUB_COSTO"].ToString().Trim() + "','" +
                                        RgP["TERCERO"].ToString() + "','" + rn["COD_CUENTA"].ToString().Trim() + "',0" + ",'CRUZA NC DOLARES EGRESO','',''," + cont.ToString().Trim() + ",'D'," +
                                        rn["TOTAL"].ToString().Trim() + ",'" + RgP["MDE_DOCRE1"].ToString().Trim() + "','CU','','','" +
                                        wmes + "','',0,'" + RgP["LNA"].ToString().Trim() + "','','" + "','" + RgP["CIT"].ToString().Trim() + "',0,'',0,'','','','','','','" + RgP["CIUDAD"].ToString().Trim() + "','','" +
                                        RgP["FILE_NUM"].ToString().Trim() + "','" + RgP["COD_PRE"].ToString().Trim() + "',0,'" + xano.ToString().Trim() + "') ";

                                        cont++;

                                        sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;

                                        // Contrapartida en dolares 

                                        sqlUpdateCommandDET = sqlUpdateCommandDET + "INSERT INTO " + NomDet + "(DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO,SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE," +
                                        "IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR,ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,EXP_IMP," +
                                        "CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR) VALUES";

                                        CadValores = "";

                                        CadValores = CadValores + "('EU','" + Numdoc + "', '" + fecha + "','" + RgP["LNA"].ToString().Trim() + "','','" + RgP["CEN_COSTO"].ToString().Trim() + "','" + RgP["SUB_COSTO"].ToString().Trim() + "','" +
                                        RgP["TERCERO"].ToString() + "','" + wcodcuentanc + "',0" + ",'CRUZA NC DOLARES EGRESO','',''," + cont.ToString().Trim() + ",'C'," +
                                        rn["TOTAL"].ToString().Trim() + ",'" + RgP["MDE_DOCRE1"].ToString().Trim() + "','CU','','','" +
                                        wmes + "','',0,'" + RgP["LNA"].ToString().Trim() + "','','" + "','" + RgP["CIT"].ToString().Trim() + "',0,'',0,'','','','','','','" + RgP["CIUDAD"].ToString().Trim() + "','','" +
                                        RgP["FILE_NUM"].ToString().Trim() + "','" + RgP["COD_PRE"].ToString().Trim() + "',0,'" + xano.ToString().Trim() + "') ";

                                        cont++;

                                        sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;
                                    }
                                }
                            }

                            sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + Numdoc + "' + 1 WHERE DOCUMENTO = '" + doc + "' SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + doc + "'";
                            sqlUpdateCommandDET = sqlUpdateCommandDET + " exec Sp_ActualizaOblg_MovCnt '" + Terc + "','" + Numdoc + "' ";
                            string Comando = sqlInserMovgT + elimina + sqlUpdateCommandDET;

                            string sqlTrans = @"BEGIN TRANSACTION

                            SET NOCOUNT off
                            BEGIN TRY  
                                    " + Comando + @"             
                                    COMMIT TRANSACTION
                                END TRY  
                            BEGIN CATCH 
                                                ROLLBACK TRANSACTION
                                    SELECT ERROR_MESSAGE() AS ErrorNumber;
                            END CATCH ";

                            SqlConnection Connection = new SqlConnection();
                            Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                            SqlCommand Command = new SqlCommand(sqlTrans, Connection);
                            Command.CommandTimeout = 10;
                            string result = "";

                            if (Connection.State.Equals(ConnectionState.Closed))
                                Connection.Open();
                            Command.CommandText = sqlTrans;
                            Object resultadoEscalar = Command.ExecuteScalar();

                            if (resultadoEscalar != null)
                            {
                                string mensaje = "Documento contabilizado correctamente !!! " + " -- " + doc + "-" + Numdoc;
                                RadNotification1.Show(mensaje);
                                fecha = Rdfechaproceso.SelectedDate.Value.Year + "/" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                                var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                                reportSource.IdentifierType = IdentifierType.TypeReportSource;
                                reportSource.Identifier = typeof(Rep_DctoContable).AssemblyQualifiedName;

                                reportSource.Parameters.Add("Dcto", doc);
                                reportSource.Parameters.Add("Numero", Numdoc);
                                reportSource.Parameters.Add("fecha", fecha);
                                reportSource.Parameters.Add("empresa", empresa);

                                ReportViewer1.ReportSource = reportSource;
                                ReportViewer1.DataBind();
                                ReportViewer1.Visible = true;

                            }

                        }
                        else
                        {
                            RadNotification1.Show(resulValida);
                        }
                    }
                }

            }
            else
            {
                RadNotification1.Show("EL PERIODO ESTA CERRADO . !!!");
            }

        }

        //void limpiarDatos()
        //{

        //    Session["DsMovdet"] = null;
        //    RdDetalle.DataSource = null;
        //    RdDetalle.DataBind();
        //    cboDOCUMENTO.ClearSelection();
        //    cboDOCUMENTO.Text = "";
        //    RtxtNUMERO_CPB.Text = "";
        //    XcboTERCERO.ClearSelection();
        //    cboDOCUMENTO.Text = "";
        //    XRtxnCREDITO.Value = 0;
        //    XRtxnDEBITO.Value = 0;
        //}

        protected void RdPrinter_Click(object sender, ImageButtonClickEventArgs e)
        {

            GeneralDAO genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (cboDOCUMENTO.SelectedValue != null && cboDOCUMENTO.SelectedValue != "" && RtxtNUMERO_CPB.Text.Trim() != null && RtxtNUMERO_CPB.Text.Trim() != "")
            {
                Telerik.Reporting.Report Reporte1 = new ReportesCargo.ModContab.Rep_DctoContable();

                ReportProcessor reportProcessor = new ReportProcessor();
                Telerik.Reporting.InstanceReportSource instanceReportSource = new Telerik.Reporting.InstanceReportSource();
                Reporte1.ReportParameters[0].Value = cboDOCUMENTO.SelectedValue.Trim();
                Reporte1.ReportParameters[1].Value = RtxtNUMERO_CPB.Text.Trim();
                Reporte1.ReportParameters[2].Value = Rdfechaproceso.SelectedDate;
                Reporte1.ReportParameters[3].Value = empresa;

                instanceReportSource.ReportDocument = Reporte1;
                RenderingResult ReciboPDF = reportProcessor.RenderReport("PDF", instanceReportSource, null);


                string fileName = "DCTOCONTAB_" + cboDOCUMENTO.SelectedValue.Trim() + "_" + RtxtNUMERO_CPB.Text.Trim() + "." + ReciboPDF.Extension;

                Response.Clear();
                Response.ContentType = ReciboPDF.MimeType;
                Response.Cache.SetCacheability(HttpCacheability.Private);
                Response.Expires = -1;
                Response.Buffer = true;

                Response.AddHeader("Content-Disposition", string.Format("{0};FileName=\"{1}\"", "attachment", fileName));

                Response.BinaryWrite(ReciboPDF.DocumentBytes);
                Response.End();
            }
            else
            {
                RadNotification1.Show("No existen datos con estos requerimientos !!!");
            }
        }

        protected void XcboTERCERO_dt_Init(object sender, EventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            if (combo.Text == "")
            {
                if (XcboTERCERO.SelectedValue != null && XcboTERCERO.SelectedValue != "")
                {
                    combo.ClearSelection();
                    combo.Items.Clear();
                    empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    DataTable DtExterna = new DataTable();
                    string sqlSelectCommand = "SELECT rtrim(TERCERO) as TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where TERCERO = '" + XcboTERCERO.SelectedValue + "'";

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    combo.ClearSelection();
                    combo.Items.Clear();
                    adapter.Fill(DtExterna);
                    combo.DataSource = DtExterna;
                    combo.DataTextField = "NOMBRE";
                    combo.DataValueField = "TERCERO";
                    combo.Font.Size = 8;
                    combo.Font.Name = "Tahoma";
                    combo.SelectedValue = XcboTERCERO.SelectedValue;

                    combo.DataBind();
                }
            }

        }

        protected string validaformulariogrid()
        {
            string resultado = "";

            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];

                if (DsMovdet.Rows.Count > 0)
                {
                    DataTable Dtlna = new DataTable();
                    string sqlSelectCommand = "SELECT * FROM CUENTAS WHERE CUE_TERMIN = 'S' ";

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTCuentas = GetData(sqlSelectCommand);
                    sqlSelectCommand = "SELECT LNA, NOL FROM LINEAMAR ORDER BY LNA";
                    Dtlna = GetData(sqlSelectCommand);
                    DataTable DTValida = new DataTable();
                    DTValida = DsMovdet;

                    if (DTCuentas.Rows.Count > 0)
                    {

                        decimal TotC = 0;
                        decimal TotD = 0;

                        foreach (DataRow Dr in DTValida.Rows)
                        {
                            if (Convert.ToString(Dr["MDE_TMVTO"]) == "C")
                                TotC = TotC + Convert.ToDecimal(Dr["MDE_VALOR"]);
                            else
                                TotD = TotD + Convert.ToDecimal(Dr["MDE_VALOR"]);

                            DataRow[] Wdr = DTCuentas.Select("COD_CUENTA = '" + Convert.ToString(Dr["COD_CUENTA"]).Trim() + "'", "");
                            if (Wdr.Length > 0)
                            {
                                DataRow[] Registro = Dtlna.Select("LNA='" + Convert.ToString(Dr["LNA"]).Trim() + "'", "");
                                if (Registro.Length == 0)
                                {
                                    resultado = resultado + "LA LINEA " + Convert.ToString(Dr["LNA"]).Trim() + " NO EXISTE /n";
                                }
                                if (Convert.ToString(Wdr[0]["CUE_ACUCCO"]).Trim().Equals('S') && Convert.ToString(Dr["CEN_COSTO"]).Trim() == "")
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " ACUMULA POR CENTRO DE COSTO /n";

                                if (Convert.ToString(Wdr[0]["CUE_ACUCCO"]).Trim().Equals('S') && (Convert.ToString(Dr["SUB_COSTO"]).Trim() == ""))
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " OBLIGA SUB CENTRO DE COSTO /n";

                                if (Convert.ToString(Wdr[0]["CUE_ACUCCO"]).Trim().Equals('S') && (Convert.ToString(Dr["COD_CUENTA"]).Trim().Substring(0, 4) == "5155" || Convert.ToString(Dr["COD_CUENTA"]).Trim().Substring(0, 6) == "519520") && (Convert.ToString(Dr["SUB_COSTO"]).Trim() == "" || Convert.ToString(Dr["SUB_COSTO"]).Trim() == "000"))
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " OBLIGA SUB CENTRO DE COSTO DIFERENTE A '000' /n";

                                if (Convert.ToString(Wdr[0]["CUE_ACUTER"]).Trim().Equals('S') && Convert.ToString(Dr["TERCERO"]).Trim() == "")
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " OBLIGA NIT - TERCERO /n";

                                if (!Convert.ToString(Wdr[0]["CUE_IVRETO"]).Trim().Equals('O') && Convert.ToString(Dr["TERCERO"]).Trim() == "")
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " ES DE IMPUESTO OBLIGA NIT - TERCERO /n";

                                if (Convert.ToString(Wdr[0]["CUE_TEROBL"]).Trim().Equals('S') && Convert.ToString(Dr["TERCERO"]).Trim() == "")
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " OBLIGA  NIT - TERCERO /n";

                                if (Convert.ToString(Wdr[0]["CUE_OBLDR1"]).Trim().Equals('S') && Convert.ToString(Dr["MDE_DOCRE1"]).Trim() == "")
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " OBLIGA DOCUMENTO DE REFERENCIA 1 /n";

                                if (Convert.ToString(Wdr[0]["CUE_OBLDR2"]).Trim().Equals('S') && Convert.ToString(Dr["MDE_DOCRE2"]).Trim() == "")
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " OBLIGA DOCUMENTO DE REFERENCIA 2 /n";

                                if (Convert.ToString(Wdr[0]["CUE_OBLLNA"]).Trim().Equals('S') && Convert.ToString(Dr["LNA"]).Trim() == "")
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " OBLIGA CODIGO DE LINEA /n";

                                if (Convert.ToString(Dr["MDE_TMVTO"]).Trim() == "")
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " NO TIENE ESPECIFICADO CR O DB /n";

                                if (Convert.ToString(Dr["COD_CUENTA"]).Trim().Length >= 8)
                                {
                                    if (Convert.ToString(Dr["LNA"]).Trim() == "ULS" && (Convert.ToString(Dr["COD_CUENTA"]).Trim().Substring(0, 6) == "131020" || Convert.ToString(Dr["COD_CUENTA"]).Trim().Substring(0, 8) == "28150501"))
                                        resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " NO PUEDE LLEVAR LA LINEA ULS /n";
                                }
                            }
                            else
                            {
                                resultado = resultado + "LA CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " NO EXISTE /n";
                            }
                        }

                        if (TotC != TotD)
                        {
                            decimal Difer = TotC - TotD;
                            resultado = resultado + "EL DOCUMENTO SE ENCUENTRA DESCUADRADO en " + Difer.ToString() + " /n";
                        }
                    }
                }
            }

            return resultado;
        }

        protected void cbotercero_dt_TextChanged(object sender, EventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            if (!combo.Text.Contains("-") && combo.Text != "" && combo.Text != null)
            {
                DataTable DtExterna = new DataTable();
                string sqlSelectCommand = "SELECT rtrim(TERCERO) as TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where TERCERO = '" + combo.Text.Trim() + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                adapter.Fill(DtExterna);
                if (DtExterna.Rows.Count == 0)
                {
                    RadWindow1.NavigateUrl = "~/GeneralDatos/frmTerceros.aspx?";
                    string script = "function f(){alerta(); }Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                }
            }
        }

        //protected void cboRef01_TextChanged(object sender, EventArgs e)
        //{
        //    RadComboBox combo = (RadComboBox)sender;

        //    if (!combo.Text.Contains("-") && combo.Text != "" && combo.Text != null)
        //    {
        //        DataTable DtExterna = new DataTable();
        //        RadComboBox wcbocta = combo.NamingContainer.FindControl("cboCuenta") as RadComboBox;
        //        RadComboBox wcboRef1 = combo.NamingContainer.FindControl("cboRef01") as RadComboBox;
        //        RadComboBox wcboTerc = combo.NamingContainer.FindControl("cbotercero_dt") as RadComboBox;
        //        RadComboBox wcboline = combo.NamingContainer.FindControl("cbolinea") as RadComboBox;

        //        string sqlSelectCommand = "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30),ABS(TOT_CREDIT-TOT_DEBITO)) AS NOMBRE FROM " +
        //            "HOJACXP WHERE TOT_CREDIT<>TOT_DEBITO AND COD_CUENTA='" + wcbocta.SelectedValue.Trim() + "' AND TERCERO = '" + wcboTerc.SelectedValue +
        //            "' AND LNA = '" + wcboline.SelectedValue.Trim() + "' AND NUMERO_OBL LIKE '%" + combo.SelectedValue.Trim() + "%'" +
        //            " UNION " + "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30), ABS(TOT_DEBITO - TOT_CREDIT)) AS NOMBRE FROM HOJACXC WHERE TOT_CREDIT<>TOT_DEBITO AND COD_CUENTA = '" +
        //            wcbocta.SelectedValue.Trim() + "' AND TERCERO = '" + wcboTerc.SelectedValue + "' AND LNA = '" + wcboline.SelectedValue.Trim() + "' AND NUMERO_OBL  LIKE '%" + combo.SelectedValue.Trim() + "%'";

        //        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //        adapter.Fill(DtExterna);
        //        if (DtExterna.Rows.Count == 0)
        //        {
        //            RadWindow1.NavigateUrl = "~/GeneralDatos/frmTerceros.aspx?";
        //            string script = "function f(){alerta(); }Sys.Application.add_load(f);";
        //            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        //        }
        //    }
        //}

        protected void cboDOCUMENTO_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboDOCUMENTO.SelectedValue != null && cboDOCUMENTO.SelectedValue != "")
            {
                DataTable dtDcto = new DataTable();
                string sqlSelectCommand1 = "SELECT DOC_NUMDOC AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = '" + cboDOCUMENTO.SelectedValue.Trim() + "'";
                dtDcto = GetData(sqlSelectCommand1);
                if (dtDcto.Rows.Count > 0)
                {
                    string Numdoc = dtDcto.Rows[0]["NUMERO"].ToString().Trim();
                    RtxtNUMERO_CPB.Text = Numdoc;
                }
            }
        }
        void AdicionaRegistro()
        {

            if (Session["DsMovdet"] != null)
            {


                DsMovdet = (DataTable)Session["DsMovdet"];

                int numit = 0;
                if (DsMovdet.Rows.Count == 0)
                {
                    numit = 1;
                }
                else
                {
                    numit = Convert.ToInt32(DsMovdet.Compute("max([NUM_ITEM])", string.Empty));
                    numit++;
                }

                DataRow dr = DsMovdet.NewRow();
                dr["DOCUMENTO"] = string.Empty;
                dr["COD_CUENTA"] = string.Empty;
                dr["MDE_CONCEP"] = string.Empty;
                dr["TERCERO"] = string.Empty;
                dr["LNA"] = string.Empty;
                dr["CEN_COSTO"] = string.Empty;
                dr["SUB_COSTO"] = string.Empty;
                dr["CIUDAD"] = string.Empty;
                dr["MDE_TMVTO"] = string.Empty;
                dr["MDE_VALOR"] = 0;
                dr["MDE_DOCRE1"] = string.Empty;
                dr["MDE_DOCRE2"] = string.Empty;
                dr["FILE_NUM"] = string.Empty;
                dr["CIT"] = string.Empty;
                dr["COD_PRE"] = string.Empty;
                dr["NUM_ITEM"] = numit;

                DsMovdet.Rows.Add(dr);
                DetalleMov.DataSource = DsMovdet;
                DetalleMov.DataBind();
                Session["DsMovdet"] = DsMovdet;
            }
        }

        protected void AdicReg_Click(object sender, EventArgs e)
        {
            AdicionaRegistro();
        }

        protected void drpcuenta_Init(object sender, EventArgs e)
        {
            if (Session["DtCuentas"] != null)
                DtCuentas = (DataTable)Session["DtCuentas"];

            DropDownList combo = (DropDownList)sender;
            combo.DataSource = DtCuentas;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "COD_CUENTA";
            combo.Font.Size = 8;
            combo.Font.Name = "Verdana";

            combo.DataBind();
        }


        protected void drpDctoRef_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];
            }
            string[] cadenas;

            System.Web.UI.WebControls.DropDownList wRefer = (System.Web.UI.WebControls.DropDownList)sender;

            GridView grid = ((GridView)((System.Web.UI.WebControls.DropDownList)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.DropDownList)sender).NamingContainer);

            if (wRefer.SelectedItem.Text.Contains("-"))
            {
                System.Web.UI.WebControls.TextBox elvalor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtValor");
                cadenas = wRefer.SelectedItem.Text.Trim().Split('-');
                decimal wvalor = Convert.ToDecimal(cadenas[1].Trim());
                elvalor.Text = wvalor.ToString("0,0");
            }
        }


        protected void cboDOCUMENTO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(DOCUMENTO) AS CODIGO,(RTRIM(DOCUMENTO) + '-' + RTRIM(DOC_DESCRI)) AS NOMBRE FROM DOCUMENT where DOCUMENTO like '" + e.Text + "%' OR DOC_DESCRI like '" + e.Text + "%' ORDER BY NOMBRE ";

            DtExterna = GetData(sqlSelectCommand);
            cboDOCUMENTO.ClearSelection();
            cboDOCUMENTO.Items.Clear();
            cboDOCUMENTO.DataSource = DtExterna;
            cboDOCUMENTO.DataSource = DtExterna;
            cboDOCUMENTO.DataTextField = "NOMBRE";
            cboDOCUMENTO.DataValueField = "CODIGO";
            cboDOCUMENTO.Font.Size = 8;
            cboDOCUMENTO.Font.Name = "Tahoma";

            cboDOCUMENTO.DataBind();
        }

        protected void XcboTERCERO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(TERCERO) AS TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where ACTIVO = 1 AND TERCERO like '" + e.Text + "%' OR TER_RAZONS like '" + e.Text + "%' ORDER BY TER_RAZONS ";

            DtExterna = GetData(sqlSelectCommand);
            XcboTERCERO.ClearSelection();
            XcboTERCERO.Items.Clear();
            XcboTERCERO.DataSource = DtExterna;
            XcboTERCERO.DataSource = DtExterna;
            XcboTERCERO.DataTextField = "NOMBRE";
            XcboTERCERO.DataValueField = "TERCERO";
            XcboTERCERO.Font.Size = 8;
            XcboTERCERO.Font.Name = "Tahoma";

            XcboTERCERO.DataBind();
        }

        protected void txtLinea_TextChanged(object sender, EventArgs e)
        {
            string[] cadenas;

            System.Web.UI.WebControls.TextBox wLinea = (System.Web.UI.WebControls.TextBox)sender;

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            string nume = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_ITEM"]);
            int posi = Convert.ToInt32(nume);

            if (wLinea.Text.Contains("-"))
            {
                cadenas = wLinea.Text.Trim().Split('-');
                Codlna.Value = cadenas[0];
            }
            else
            {
                Codlna.Value = wLinea.Text.Trim();
            }

            Actualiza_Registro(row, posi);
        }

        protected void txtCCosto_TextChanged(object sender, EventArgs e)
        {
            string[] cadenas;

            System.Web.UI.WebControls.TextBox wCOSTO = (System.Web.UI.WebControls.TextBox)sender;
            if (wCOSTO.Text.Contains("-"))
            {
                cadenas = wCOSTO.Text.Trim().Split('-');
                CCosto.Value = cadenas[0];
            }
            else
            {
                CCosto.Value = wCOSTO.Text.Trim();
            }
            //System.Web.UI.WebControls.TextBox wCCosto = (System.Web.UI.WebControls.TextBox)sender;
            //string wcos = ""; ;
            //if (wCCosto.Text.Contains("-"))
            //{
            //    string[] cadenas = wCCosto.Text.Trim().Split('-');
            //    wcos = cadenas[0];
            //}
            //else
            //{
            //    wcos = wCCosto.Text.Trim();
            //}
            //GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            //GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            //System.Web.UI.WebControls.DropDownList cboScosto = (System.Web.UI.WebControls.DropDownList)row.FindControl("drpSCosto");

            //DataTable DtExterna = new DataTable();
            //string sqlSelectCommand = "SELECT TOP 20 RTRIM(SUB_COSTO) AS SUB_COSTO,(RTRIM(SUB_COSTO) + '-' + RTRIM(CCO_DESCRI)) AS NOMBRE FROM TABCCOST where CEN_COSTO = '" + wcos + "' AND SUB_COSTO<>'' ORDER BY CEN_COSTO, SUB_COSTO ";
            //DtExterna = GetData(sqlSelectCommand);
            //cboScosto.ClearSelection();
            //cboScosto.Items.Clear();
            //cboScosto.DataSource = DtExterna;
            //cboScosto.DataTextField = "NOMBRE";
            //cboScosto.DataValueField = "SUB_COSTO";
            //cboScosto.Font.Size = 8;
            //cboScosto.Font.Name = "Tahoma";

            //cboScosto.DataBind();
        }

        protected void txtValor_TextChanged(object sender, EventArgs e)
        {
            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];

                System.Web.UI.WebControls.TextBox wvaor = (System.Web.UI.WebControls.TextBox)sender;
                GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
                GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

                int posi = 0;
                string nume = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_ITEM"]);
                posi = Convert.ToInt32(nume);
                DataRow[] rg = DsMovdet.Select("NUM_ITEM=" + nume + "", "");

                Actualiza_Registro(row, posi);

            }
        }

        protected void txtCuenta_TextChanged(object sender, EventArgs e)
        {
            string[] cadenas;

            System.Web.UI.WebControls.TextBox wcuenta = (System.Web.UI.WebControls.TextBox)sender;
            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            System.Web.UI.WebControls.TextBox wConcepto = (System.Web.UI.WebControls.TextBox)row.FindControl("txtConcepto");
            System.Web.UI.WebControls.TextBox wTercero = (System.Web.UI.WebControls.TextBox)row.FindControl("txtTercero");

            string nume = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_ITEM"]);
            int posi = Convert.ToInt32(nume);


            if (wcuenta.Text.Contains("-"))
            {
                cadenas = wcuenta.Text.Trim().Split('-');
                CodCta.Value = cadenas[0];
            }
            else
            {
                CodCta.Value = wcuenta.Text.Trim();
            }

            if (cboMGE_CONCPB.Text.Trim() != "")
            {
                wConcepto.Text = cboMGE_CONCPB.Text.Trim().ToUpper();
            }

            if (XcboTERCERO.Text.Trim() != "")
            {
                if (XcboTERCERO.Text.Trim().Contains("-"))
                {
                    cadenas = XcboTERCERO.Text.Trim().Split('-');
                    wTercero.Text = cadenas[0];
                    CodTercero.Value = wTercero.Text.Trim();
                }
            }
            Actualiza_Registro(row, posi);

        }

        protected void txtTercero_TextChanged(object sender, EventArgs e)
        {
            string[] cadenas;

            System.Web.UI.WebControls.TextBox wTercero = (System.Web.UI.WebControls.TextBox)sender;
            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            int posi = 0;
            string nume = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_ITEM"]);
            posi = Convert.ToInt32(nume);

            if (wTercero.Text.Contains("-"))
            {
                cadenas = wTercero.Text.Trim().Split('-');
                CodTercero.Value = cadenas[0];
            }
            else
            {
                CodTercero.Value = wTercero.Text.Trim();
            }

            Actualiza_Registro(row, posi);
        }

        //protected void AdicTercero_Click(object sender, EventArgs e)
        //{
        //    //RadWindow1.NavigateUrl = "~/GeneralDatos/frmTerceros.aspx?";
        //    String pageurl = "/GeneralDatos/frmTerceros.aspx?";
        //    //string script = "function f(){alerta(); }Sys.Application.add_load(f);";
        //    //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

        //    Response.Write("<script> window.open('" + pageurl + "','_blank'); </script>");
        //}

        protected void txtDctoRef_TextChanged(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.TextBox wDctoref = (System.Web.UI.WebControls.TextBox)sender;
            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            int posi = 0;
            string nume = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_ITEM"]);
            posi = Convert.ToInt32(nume);
            string[] cadenas;
            if (wDctoref.Text.Contains("-"))
            {
                System.Web.UI.WebControls.TextBox elvalor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtValor");
                System.Web.UI.WebControls.TextBox wnatur = (System.Web.UI.WebControls.TextBox)row.FindControl("txtDC");     //  AQUI HAY QUE VALIDAR SI ESTA VACIO O NO  OJOOOOOOOOOOOOOOOOOOOO

                cadenas = wDctoref.Text.Trim().Split('-');
                decimal wvalor = Convert.ToDecimal(cadenas[1].Trim());
                string natur = cadenas[2].Trim().ToString();
                //elvalor.Text = wvalor.ToString();
                if (wnatur.Text == "")
                {
                    wnatur.Text = natur;
                }
                Actualiza_Registro(row, posi);
            }
        }

        private void Actualiza_Registro(GridViewRow reg, int nume)
        {
            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];
                DataRow[] rg = DsMovdet.Select("NUM_ITEM=" + nume + "", "");

                if (rg.Length > 0)
                {
                    bool nuevo = false;
                    if (rg[0]["COD_CUENTA"].ToString() == "")
                    {
                        nuevo = true;
                    }
                    string cuenta = "", concep = "", terc = "", lna = "", costo = "", scosto = "", cit = "", wfile = "", ref1 = "", ref2 = "", dc = "", ciud = "BOG";
                    decimal valor = 0;
                    string[] cad;
                    System.Web.UI.WebControls.TextBox wcuenta = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtCuenta");
                    cad = wcuenta.Text.Trim().Split('-');
                    cuenta = cad[0];
                    System.Web.UI.WebControls.TextBox wConcepto = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtConcepto");
                    concep = wConcepto.Text.Trim().ToUpper();
                    System.Web.UI.WebControls.TextBox wTercero = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtTercero");
                    cad = wTercero.Text.Trim().Split('-');
                    terc = cad[0];
                    System.Web.UI.WebControls.TextBox wLinea = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtLinea");
                    if (wLinea.Text.Contains('-'))
                    {
                        cad = wLinea.Text.Trim().Split('-');
                        lna = cad[0];
                    }
                    else
                    {
                        lna = wLinea.Text.Trim();
                    }
                    System.Web.UI.WebControls.TextBox wCosto = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtCCosto");
                    if (wCosto.Text.Contains('-'))
                    {
                        cad = wCosto.Text.Trim().Split('-');
                        costo = cad[0];
                    }
                    else
                    {
                        costo = wCosto.Text.Trim();
                    }
                    System.Web.UI.WebControls.TextBox wScosto = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtSCosto");
                    if (wScosto.Text.Contains('-'))
                    {
                        cad = wScosto.Text.Trim().Split('-');
                        scosto = cad[0];
                    }
                    else
                    {
                        scosto = wScosto.Text.Trim();
                    }

                    System.Web.UI.WebControls.TextBox wCIT = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtCIT");
                    if (wCIT.Text.Contains('-'))
                    {
                        cad = wCIT.Text.Trim().Split('-');
                        cit = cad[0];
                    }
                    System.Web.UI.WebControls.TextBox wFile = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtFile");
                    wfile = wFile.Text.Trim();
                    System.Web.UI.WebControls.TextBox wTRefer1 = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtDctoRef");
                    if (wTRefer1.Text.Contains('-'))
                    {
                        cad = wTRefer1.Text.Trim().Split('-');
                        ref1 = cad[0];
                    }
                    else
                    {
                        ref1 = wTRefer1.Text.Trim();
                    }
                    System.Web.UI.WebControls.TextBox wRefer2 = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtCDctoRef2");
                    ref2 = wRefer2.Text;
                    System.Web.UI.WebControls.DropDownList wDC = (System.Web.UI.WebControls.DropDownList)reg.FindControl("txtDC");
                    dc = wDC.Text.Trim();
                    System.Web.UI.WebControls.TextBox wvalor = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtValor");
                    valor = Convert.ToDecimal(wvalor.Text);

                    switch (costo)
                    {
                        case "01":
                            ciud = "BOG";
                            break;
                        case "02":
                            ciud = "MED";
                            break;
                        case "03":
                            ciud = "CTG";
                            break;
                        case "04":
                            ciud = "BRQ";
                            break;
                        case "05":
                            ciud = "CAL";
                            break;
                        case "06":
                            ciud = "SMA";
                            break;
                        case "07":
                            ciud = "BUN";
                            break;
                    }

                    rg[0]["DOCUMENTO"] = cboDOCUMENTO.SelectedValue.Trim();
                    rg[0]["NUMERO_CPB"] = RtxtNUMERO_CPB.Text.Trim();
                    rg[0]["COD_CUENTA"] = cuenta;
                    rg[0]["MDE_CONCEP"] = concep;
                    rg[0]["TERCERO"] = terc;
                    rg[0]["LNA"] = lna;
                    rg[0]["CEN_COSTO"] = costo;
                    rg[0]["SUB_COSTO"] = scosto;
                    rg[0]["CIUDAD"] = ciud;
                    rg[0]["MDE_TMVTO"] = dc;
                    rg[0]["MDE_VALOR"] = valor;
                    rg[0]["MDE_DOCRE1"] = ref1;
                    rg[0]["MDE_DOCRE2"] = ref2;
                    rg[0]["FILE_NUM"] = wfile;
                    rg[0]["CIT"] = cit;
                    rg[0]["COD_PRE"] = "";

                    Session["DsMovdet"] = DsMovdet;
                    DetalleMov.DataSource = DsMovdet;
                    DetalleMov.DataBind();

                    double Debitos = 0;
                    double Creditos = 0;

                    DataRow[] dr = DsMovdet.Select("MDE_TMVTO='D'", "");
                    if (dr.Length > 0)
                    {
                        Debitos = Convert.ToDouble(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'"));
                    }

                    dr = DsMovdet.Select("MDE_TMVTO='C'", "");
                    if (dr.Length > 0)
                    {
                        Creditos = Convert.ToDouble(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'"));
                    }


                    XRtxnDEBITO.Value = Debitos;
                    XRtxnCREDITO.Value = Creditos;
                    XRtDiferencia.Value = Debitos - Creditos;

                    if (Session["DtCuentas"] != null)
                    {
                        DtCuentas = (DataTable)Session["DtCuentas"];

                    }

                    DataRow[] rv = DtCuentas.Select("COD_CUENTA='" + rg[0]["COD_CUENTA"].ToString() + "'", "");
                    if (rv.Length == 0)
                    {
                        RadNotification1.Show("EL CODIGO DE LA CUENTA NO EXISTE !!!");
                    }
                    else
                    {
                        if (rg[0]["MDE_DOCRE1"].ToString() != "" && (rv[0]["CUE_INTERF"].ToString() == "4" || rv[0]["CUE_INTERF"].ToString() == "3"))
                        {
                            DataTable DtDctoR = GetData("EXEC Sp_ConsultaDctoRef '" + rg[0]["COD_CUENTA"].ToString() + "','" + rg[0]["TERCERO"].ToString() + "', '" + rg[0]["LNA"].ToString() + "','" + rg[0]["MDE_DOCRE1"].ToString() + "'");
                            if (DtDctoR.Rows.Count == 0)
                            {
                                RadNotification1.Show("LA OBLIGACION NO EXIXTE EN ESTA CUENTA Y LINEA, VERIFIQUE");
                            }
                        }
                    }

                    if (nuevo)
                    {
                        AdicionaRegistro();

                    }
                }
            }
        }

        protected void RtxtNUMERO_CPB_TextChanged(object sender, EventArgs e)
        {
            int xmes = Rdfechaproceso.SelectedDate.Value.Date.Month;
            int xano = Rdfechaproceso.SelectedDate.Value.Date.Year;

            string sqlSelectCommand = "select CERRADO = substring(ACT_PERIOD, " + xmes.ToString() + ", 1) from APL_EST1 where ANO = " + xano.ToString();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtPerCerrado = new DataTable();
            adapter.Fill(DtPerCerrado);
            DataRow xwr = DtPerCerrado.Rows[0];


            if (xwr["CERRADO"].ToString() == "N")
            {
                sqlSelectCommand = "SELECT * FROM MOVG" + Rdfechaproceso.SelectedDate.Value.Year.ToString().Trim() + " WHERE DOCUMENTO='" + cboDOCUMENTO.SelectedValue.Trim() + "' AND NUMERO_CPB = '" + RtxtNUMERO_CPB.Text.Trim() + "'";
                DtMovgen = GetData(sqlSelectCommand);

                sqlSelectCommand = "SELECT DOCUMENTO, NUMERO_CPB, COD_CUENTA, MDE_CONCEP, TERCERO, LNA, CEN_COSTO, SUB_COSTO, CIUDAD, MDE_TMVTO, MDE_VALOR, MDE_DOCRE1, MDE_DOCRE2, FILE_NUM, CIT, COD_PRE, NUM_ITEM FROM MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString().Trim() + " WHERE DOCUMENTO='" + cboDOCUMENTO.SelectedValue.Trim() + "' AND NUMERO_CPB = '" + RtxtNUMERO_CPB.Text.Trim() + "'";
                DsMovdet = GetData(sqlSelectCommand);
                if (DsMovdet.Rows.Count > 0)
                {
                    Rdfechaproceso.SelectedDate = Convert.ToDateTime(DtMovgen.Rows[0]["FECHA_CREA"]);
                    DetalleMov.DataSource = DsMovdet;
                    Session["DsMovdet"] = DsMovdet;
                    Session["DtMovgen"] = DtMovgen;
                    llenaFormulario();
                }
            }
            else
            {
                RadNotification1.Show("EL PERIODO SE ENCUENTRA CERRADO");
            }
        }

        protected void llenaFormulario()
        {
            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];
                DetalleMov.DataSource = DsMovdet;
                DetalleMov.DataBind();
                DtMovgen = (DataTable)Session["DtMovgen"];

                DataTable DtExterna = new DataTable();
                string sqlSelectCommand = "SELECT TOP 20 RTRIM(TERCERO) AS TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where TERCERO ='" + DtMovgen.Rows[0]["TERCERO"].ToString() + "'";
                DtExterna = GetData(sqlSelectCommand);
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);

                XcboTERCERO.DataSource = DtExterna;
                XcboTERCERO.DataTextField = "NOMBRE";
                XcboTERCERO.DataValueField = "TERCERO";
                XcboTERCERO.Font.Size = 8;
                XcboTERCERO.Font.Name = "Tahoma";
                XcboTERCERO.SelectedValue = DtMovgen.Rows[0]["TERCERO"].ToString().Trim();
                XcboTERCERO.DataBind();

                cboMGE_CONCPB.Text = DtMovgen.Rows[0]["MGE_CONCPB"].ToString();

            }

        }

        protected void txtDC_TextChanged(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.DropDownList wCD = (System.Web.UI.WebControls.DropDownList)sender;
            GridView grid = ((GridView)((System.Web.UI.WebControls.DropDownList)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.DropDownList)sender).NamingContainer);

            if (wCD.Text.Trim() != "C" && wCD.Text.Trim() != "D")
            {
                RadNotification1.Show("El valor debe ser C o D");
                wCD.Focus();
            }
        }

        protected void DetalleMov_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onkeydown"] = "if(event.keyCode==13){return false;}";
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            DsMovdet.Clear();
            Session["DsMovdet"] = DsMovdet;

            DetalleMov.DataSource = DsMovdet;
            DetalleMov.DataBind();
            cboDOCUMENTO.ClearSelection();
            cboDOCUMENTO.Text = "";
            XcboTERCERO.ClearSelection();
            XcboTERCERO.Text = "";
            RtxtNUMERO_CPB.Text = "";
            cboMGE_CONCPB.ClearSelection();
            cboMGE_CONCPB.Text = "";
            XRtxnCREDITO.Value = 0;
            XRtxnDEBITO.Value = 0;
            XRtDiferencia.Value = 0;

            AdicionaRegistro();
            ReportViewer1.Dispose();
            ReportViewer1.Visible = false;
        }

        protected void cboCuenta_ItemsRequested1(object sender, RadComboBoxItemsRequestedEventArgs e)
        {

        }
    }
}
