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

namespace GrupoCargo.ModBancos
{
    public partial class frmElaboraCheque : System.Web.UI.Page
    {
        GeneralDAO gendao = new GeneralDAO();
        string NomCab = "";
        string NomDet = "";
        string empresa = "";
        DataTable DsMovdet = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            CargarPropiedades();
            laEmpresa.Value = empresa;

            if (IsPostBack == false)
            {
                laEmpresa.Value = empresa;
                Session["DsMovdet"] = null;
                Rdfechaproceso.SelectedDate = DateTime.Now;

                string sqlSelectCommand = "SELECT DOCUMENTO, COD_CUENTA, MDE_CONCEP, TERCERO, LNA, CEN_COSTO, SUB_COSTO, CIUDAD, MDE_TMVTO, MDE_VALOR, MDE_DOCRE1, MDE_DOCRE2, FILE_NUM, CIT, COD_PRE, NUM_ITEM FROM MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString().Trim() + " WHERE 1=2";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);

                adapter.Fill(DsMovdet);

                RdDetalle.DataSource = DsMovdet;
                Session["DsMovdet"] = DsMovdet;

            }
            else
            {
                if (Session["DsMovdet"] != null)
                {
                    DsMovdet = (DataTable)Session["DsMovdet"];
                    RdDetalle.DataSource = DsMovdet;
                }
            }
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", XcboTERCERO,"TERCERO","");
            UcGeneralControl.Cargarlista("DOCUMENTO", "DOCUMENTO + '-'+RTRIM(DOC_DESCRI) as info", "DOCUMENT", cboDOCUMENTO, "DOCUMENTO like 'E%' ORDER BY DOC_DESCRI", true);
            UcGeneralControl.Cargarlistapor("BCO_CODIGO", "BCO_NOMBRE", "TAB_BCOS", cboBCO_CODIGO, "BCO_CODIGO","");
            UcGeneralControl.Cargarlista("CCP_CONC", "MGE_CONCPB", "CCP_CONC", "CONCEPTO", cboMGE_CONCPB);

            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void RadgvGeneralGrid_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

            RadGrid rgv = new RadGrid();
            rgv = ((Telerik.Web.UI.RadGrid)(sender));
            rgv.DataSource = DsMovdet;
        }

        protected void cboBCO_CODIGO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "select RTRIM(BCO_CODIGO) AS CODIGO,(RTRIM(BCO_NOMBRE) + '*' + RTRIM(COD_CUENTA) + '*' + RTRIM(BCO_CTVO)) AS NOMBRE from TAB_BCOS WHERE BCO_CODIGO like '" + e.Text + "%' OR BCO_NOMBRE like '" + e.Text + "%'  ORDER BY NOMBRE";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            cboBCO_CODIGO.ClearSelection();
            cboBCO_CODIGO.Items.Clear();
            cboBCO_CODIGO.DataSource = GetData(sqlSelectCommand);
            cboBCO_CODIGO.DataTextField = "NOMBRE";
            cboBCO_CODIGO.DataValueField = "CODIGO";
            cboBCO_CODIGO.Font.Size = 8;
            cboBCO_CODIGO.Font.Name = "Tahoma";
            cboBCO_CODIGO.DataBind();
        }

        protected void RdbCXC_Click(object sender, EventArgs e)
        {
            try
            {

                if (XcboTERCERO.SelectedValue != null && XcboTERCERO.SelectedValue != "")
                {

                    string sqlSelectCommand = "EXEC Sp_Consulta_OblCXP '" + XcboTERCERO.SelectedValue.Trim() + "'";

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
                    DataTable DTOblig = new DataTable();
                    adapter.Fill(DTOblig);
                    RdQueryCXP.DataSource = null;
                    RdQueryCXP.DataSource = DTOblig;
                    RdQueryCXP.DataBind();

                    string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                }
                else
                {
                    RadNotification1.Show("Los datos del tercero y linea son obligatorios !!");
                }
            }
            catch (Exception ex)
            {
                RadNotification1.Show("Se presento un error : " + ex.Message);
            }
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            try
            {

                double Subtotalcxp = 0;
                XRtxnCREDITO.Value = 0;
                XRtxnDEBITO.Value = 0;
                if (RdQueryCXP.Items.Count > 0)
                {

                    DsMovdet.Clear();

                    int consec = 1;
                    foreach (GridItem Dr in RdQueryCXP.Items)
                    {

                        RadCheckBox RcTab = Dr.FindControl("SEL") as RadCheckBox;
                        if (RcTab.Checked == true)
                        {
                            DataRow DrT;
                            DrT = DsMovdet.NewRow();
                            double Valcxc = 0;
                            RadTextBox RdNum = Dr.FindControl("OBLIGACION") as RadTextBox;
                            RadNumericTextBox RdVal = Dr.FindControl("VALOR") as RadNumericTextBox;
                            RadTextBox Rdtipfac = Dr.FindControl("DCTO") as RadTextBox;
                            RadTextBox RdCuenta = Dr.FindControl("COD_CUENTA") as RadTextBox;
                            RadTextBox RdNg = Dr.FindControl("FILE") as RadTextBox;
                            RadTextBox RdLNA = Dr.FindControl("LNA") as RadTextBox;
                            RadTextBox RdCENCOSTO = Dr.FindControl("CEN_COSTO") as RadTextBox;
                            RadTextBox RdSUBCOSTO = Dr.FindControl("SUB_COSTO") as RadTextBox;
                            RadTextBox RdCIT = Dr.FindControl("CIT") as RadTextBox;
                            RadTextBox RdCIUDAD = Dr.FindControl("CIUDAD") as RadTextBox;

                            Valcxc = Convert.ToDouble(RdVal.Value);
                            Subtotalcxp = Subtotalcxp + Valcxc;

                            DrT["COD_CUENTA"] = Convert.ToString(RdCuenta.Text).Trim(); 
                            DrT["MDE_CONCEP"] = cboMGE_CONCPB.Text.Trim().ToUpper() ;
                            DrT["TERCERO"] = XcboTERCERO.SelectedValue.Trim();
                            DrT["FILE_NUM"] = Convert.ToString(RdNg.Text).Trim();
                            DrT["MDE_DOCRE1"] = Convert.ToString(RdNum.Text).Trim();
                            DrT["MDE_DOCRE2"] = Convert.ToString(Rdtipfac.Text).Trim();
                            DrT["MDE_TMVTO"] = "D";
                            if(Valcxc < 0)
                                DrT["MDE_VALOR"] = Valcxc * -1;
                            else
                                DrT["MDE_VALOR"] = Convert.ToDouble(RdVal.Value);

                            DrT["LNA"] = Convert.ToString(RdLNA.Text).Trim();
                            DrT["CEN_COSTO"] = Convert.ToString(RdCENCOSTO.Text).Trim();
                            DrT["SUB_COSTO"] = Convert.ToString(RdSUBCOSTO.Text).Trim();
                            DrT["CIUDAD"] = Convert.ToString(RdCIUDAD.Text).Trim();
                            DrT["CIT"] = Convert.ToString(RdCIT.Text).Trim();
                            DrT["COD_PRE"]="";
                            DrT["DOCUMENTO"]=cboDOCUMENTO.SelectedValue.Trim();
                            DrT["NUM_ITEM"]= consec;

                            DsMovdet.Rows.Add(DrT);
                            consec++;
                        }
                    }

                    var TotOblig = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO = 'D'");
                    Decimal ValOblig = Convert.ToDecimal(TotOblig);

                    XRtxnDEBITO.Value = Convert.ToDouble(ValOblig);
                    XRtxnCREDITO.Value = Convert.ToDouble(ValOblig);

                    DataRow Drb = DsMovdet.NewRow();

                    Drb["COD_CUENTA"] = XRtxtCTABANCO__COD_CUENTA.Text.Trim();
                    Drb["MDE_CONCEP"] = "PAGO DE OBLIGACION " + cboBCO_CODIGO.SelectedValue.Trim();
                    Drb["TERCERO"] = XcboTERCERO.SelectedValue.Trim();
                    Drb["FILE_NUM"] = "";
                    Drb["MDE_DOCRE1"] = RtxtNUMERO_CPB.Text.Trim();
                    Drb["MDE_DOCRE2"] = "E1";
                    Drb["MDE_TMVTO"] = "C";
                    Drb["MDE_VALOR"] = ValOblig;
                    Drb["LNA"] = "ULS";
                    Drb["CEN_COSTO"] = "01";
                    Drb["SUB_COSTO"] = "000";
                    Drb["CIUDAD"] = "BOG";
                    Drb["CIT"] = "";
                    Drb["COD_PRE"] = "";
                    Drb["DOCUMENTO"] = cboDOCUMENTO.SelectedValue.Trim();
                    Drb["NUM_ITEM"] = consec;

                    DsMovdet.Rows.Add(Drb);

                    RdDetalle.DataSource = DsMovdet;
                    Session["DsMovdet"] = DsMovdet;

                }

                string scrptbatch = @"function closeRadWindow() {
                    var radwindow = $find('<%=RadWdCXC.ClientID %>');
                    radwindow.close();
                    }";

                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "closeRadWindow()", scrptbatch, true);
                RdDetalle.DataBind();

            }
            catch (Exception ex)
            {
                RadNotification1.Show("Se presento un error : " + ex.Message);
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

        protected void RdDetalle_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];
                RdDetalle.DataSource = DsMovdet;
            }
        }

        protected void RdDetalle_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];
            }

            GridEditableItem editableItem = e.Item as GridEditableItem;


            RadTextBox txtConcep = editableItem.FindControl("txtConceptoG") as RadTextBox;
            RadTextBox txtRef2 = editableItem.FindControl("txtRef2") as RadTextBox;
            RadNumericTextBox txtval = editableItem.FindControl("txtValorG") as RadNumericTextBox;

            RadComboBox cbocta = editableItem.FindControl("cboCuenta") as RadComboBox;
            RadComboBox cboRef1 = editableItem.FindControl("cboRef01") as RadComboBox;
            RadComboBox cboTerc = editableItem.FindControl("cbotercero_dt") as RadComboBox;
            RadComboBox cboline = editableItem.FindControl("cbolinea") as RadComboBox;
            RadComboBox cbociud = editableItem.FindControl("cbociudades") as RadComboBox;
            RadComboBox cboCC = editableItem.FindControl("cbocosto") as RadComboBox;
            RadComboBox cbosubC = editableItem.FindControl("cbosubcosto") as RadComboBox;
            RadComboBox cbofile = editableItem.FindControl("cboFile_num") as RadComboBox;
            RadComboBox cboitem = editableItem.FindControl("cboitem") as RadComboBox;
            RadComboBox cboppto = editableItem.FindControl("cboPresupuesto") as RadComboBox;
            RadComboBox cbotmvto = editableItem.FindControl("cboMovimiento") as RadComboBox;

            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];
                RdDetalle.DataSource = DsMovdet;

                DataRow rgd = DsMovdet.NewRow();

                rgd["DOCUMENTO"] = cboDOCUMENTO.SelectedValue.Trim();
                rgd["COD_CUENTA"] = cbocta.SelectedValue;
                rgd["MDE_CONCEP"] = txtConcep.Text.Trim().ToUpper();
                rgd["TERCERO"] = cboTerc.SelectedValue;
                rgd["LNA"] = cboline.SelectedValue;
                if (cboCC.SelectedValue != null && cboCC.SelectedValue != "")
                {
                    rgd["CEN_COSTO"] = cboCC.SelectedValue;
                    if (cbosubC.SelectedValue != null && cbosubC.SelectedValue != "")
                    {
                        rgd["SUB_COSTO"] = cbosubC.SelectedValue;
                    }
                }
                else
                {
                    rgd["CEN_COSTO"] = "01";
                    rgd["SUB_COSTO"] = "000";

                }

                if (cbociud.SelectedValue != null && cbociud.SelectedValue != "")
                {
                    rgd["CIUDAD"] = cbociud.SelectedValue;
                }
                else
                {
                    rgd["CIUDAD"] = "BOG";
                }

                rgd["MDE_TMVTO"] = cbotmvto.SelectedValue;
                rgd["MDE_VALOR"] = Convert.ToDecimal(txtval.Value);
                rgd["MDE_DOCRE1"] = cboRef1.Text;
                rgd["MDE_DOCRE2"] = txtRef2.Text;

                if (cbofile.SelectedValue != null && cbofile.SelectedValue != "")
                {
                    rgd["FILE_NUM"] = cbofile.SelectedValue;
                }
                else
                {
                    rgd["FILE_NUM"] = "";
                }

                if (cboitem.SelectedValue != null && cboitem.SelectedValue != "")
                {
                    rgd["CIT"] = cboitem.SelectedValue;
                }
                else
                {
                    rgd["CIT"] = "";
                }

                if (cboppto.SelectedValue != null && cboppto.SelectedValue != "")
                {
                    rgd["COD_PRE"] = cboppto.SelectedValue;
                }
                else
                {
                    rgd["COD_PRE"] = "";
                }

                rgd["NUM_ITEM"] = 1;

                DsMovdet.Rows.Add(rgd);

                int jj = 1;
                foreach (DataRow i in DsMovdet.Rows)
                {
                    rgd["NUM_ITEM"] = jj;
                    jj++;
                }

                Session["DsMovdet"] = DsMovdet;

                var wwcred = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'");
                var wwdeb = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'");
                if (wwcred.GetType().ToString() != "System.DBNull")
                {
                    decimal totcrd = Convert.ToDecimal(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'"));
                    XRtxnCREDITO.Value = Convert.ToDouble(totcrd);
                }
                else
                {
                    XRtxnCREDITO.Value = Convert.ToDouble(0);
                }
                if (wwdeb.GetType().ToString() != "System.DBNull")
                {
                    decimal totdbt = Convert.ToDecimal(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'"));
                    XRtxnDEBITO.Value = Convert.ToDouble(totdbt);
                }
                else
                {
                    XRtxnDEBITO.Value = Convert.ToDouble(0);
                }

                XRtDiferencia.Value = XRtxnDEBITO.Value - XRtxnCREDITO.Value;
            }

        }

        protected void RdDetalle_UpdateCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];
            }

            GridEditableItem editItem = e.Item as GridEditableItem;

            Hashtable newValues = new Hashtable();
            Hashtable oldValues = new Hashtable();

            e.Item.OwnerTableView.ExtractValuesFromItem(newValues, editItem);
            if (newValues.Count == 0)
            {

                GridEditableItem editableItem = e.Item as GridEditableItem;

                RadTextBox wtxtConcep = editableItem.FindControl("txtConceptoG") as RadTextBox;
                RadTextBox wtxtRef2 = editableItem.FindControl("txtRef2") as RadTextBox;
                RadNumericTextBox wtxtval = editableItem.FindControl("txtValorG") as RadNumericTextBox;

                RadComboBox wcbocta = editableItem.FindControl("cboCuenta") as RadComboBox;
                RadComboBox wcboRef1 = editableItem.FindControl("cboRef01") as RadComboBox;
                RadComboBox wcboTerc = editableItem.FindControl("cbotercero_dt") as RadComboBox;
                RadComboBox wcboline = editableItem.FindControl("cbolinea") as RadComboBox;
                RadComboBox wcbociud = editableItem.FindControl("cbociudades") as RadComboBox;
                RadComboBox wcbosubC = editableItem.FindControl("cbosubcosto") as RadComboBox;
                RadComboBox wcboCC = editableItem.FindControl("cbocosto") as RadComboBox;
                RadComboBox wcbofile = editableItem.FindControl("cboFile_num") as RadComboBox;
                RadComboBox wcboitem = editableItem.FindControl("cboitem") as RadComboBox;
                RadComboBox wcboppto = editableItem.FindControl("cboPresupuesto") as RadComboBox;
                RadComboBox wcbotmvto = editableItem.FindControl("cboMovimiento") as RadComboBox;
                RadNumericTextBox witem = editableItem.FindControl("txtnumitem") as RadNumericTextBox;

                if (Session["DsMovdet"] != null)
                {
                    DsMovdet = (DataTable)Session["DsMovdet"];
                    RdDetalle.DataSource = DsMovdet;
                    int pos = e.Item.RowIndex - 2;
                    DataRow[] rw = DsMovdet.Select("NUM_ITEM=" + witem.Text.Trim(), "");
                    //DataRow rgd = DsMovdet.Rows[pos];
                    DataRow rgd = rw[0];

                    rgd["COD_CUENTA"] = wcbocta.SelectedValue.Trim();
                    rgd["MDE_CONCEP"] = wtxtConcep.Text.Trim().ToUpper();
                    rgd["TERCERO"] = wcboTerc.SelectedValue.Trim();
                    rgd["LNA"] = wcboline.SelectedValue.Trim();
                    if (wcboCC.SelectedValue != null && wcboCC.SelectedValue != "")
                    {
                        rgd["CEN_COSTO"] = wcboCC.SelectedValue;
                        if (wcbosubC.SelectedValue != null && wcbosubC.SelectedValue != "")
                        {
                            rgd["SUB_COSTO"] = wcbosubC.SelectedValue.Trim();
                        }
                    }
                    else
                    {
                        rgd["CEN_COSTO"] = "01";
                        rgd["SUB_COSTO"] = "000";

                    }

                    if (wcbociud.SelectedValue != null && wcbociud.SelectedValue != "")
                    {
                        rgd["CIUDAD"] = wcbociud.SelectedValue.Trim();
                    }
                    else
                    {
                        rgd["CIUDAD"] = "BOG";
                    }

                    rgd["MDE_TMVTO"] = wcbotmvto.SelectedValue;
                    rgd["MDE_VALOR"] = Convert.ToDecimal(wtxtval.Value);
                    rgd["MDE_DOCRE1"] = wcboRef1.SelectedValue.Trim();
                    rgd["MDE_DOCRE2"] = wtxtRef2.Text;

                    if (wcbofile.SelectedValue != null && wcbofile.SelectedValue != "")
                    {
                        rgd["FILE_NUM"] = wcbofile.SelectedValue.Trim();
                    }
                    else
                    {
                        rgd["FILE_NUM"] = "";
                    }

                    if (wcboitem.SelectedValue != null && wcboitem.SelectedValue != "")
                    {
                        rgd["CIT"] = wcboitem.SelectedValue.Trim();
                    }
                    else
                    {
                        rgd["CIT"] = "";
                    }

                    if (wcboppto.SelectedValue != null && wcboppto.SelectedValue != "")
                    {
                        rgd["COD_PRE"] = wcboppto.SelectedValue;
                    }
                    else
                    {
                        rgd["COD_PRE"] = "";
                    }

                    //rgd["NUM_ITEM"] = 1;

                    //int jj = 1;
                    //foreach (DataRow i in DsMovdet.Rows)
                    //{
                    //    rgd["NUM_ITEM"] = jj;
                    //    jj++;
                    //}

                    Session["DsMovdet"] = DsMovdet;

                }
            }
            else
            {
                string txtConcep = newValues["MDE_CONCEP"].ToString().Trim();
                string txtRef2 = newValues["MDE_DOCRE2"].ToString().Trim();
                decimal txtval = Convert.ToDecimal(newValues["MDE_VALOR"]);

                string cbocta = newValues["COD_CUENTA"].ToString().Trim();
                string cboRef1 = newValues["MDE_DOCRE1"].ToString().Trim();
                string cboTerc = newValues["TERCERO"].ToString().Trim();
                string cboline = newValues["LNA"].ToString().Trim();
                string cbociud = newValues["CIUDAD"].ToString().Trim();
                string cbosubC = newValues["SUB_COSTO"].ToString().Trim();
                string cboCC = newValues["CEN_COSTO"].ToString().Trim();
                string cbofile = newValues["FILE_NUM"].ToString();
                string cboitem = newValues["CIT"].ToString().Trim();
                string cboppto = newValues["COD_PRE"].ToString().Trim();
                string cbotmvto = newValues["MDE_TMVTO"].ToString();

                if (Session["DsMovdet"] != null)
                {
                    DsMovdet = (DataTable)Session["DsMovdet"];
                    RdDetalle.DataSource = DsMovdet;

                    DataRow rgd = DsMovdet.NewRow();

                    rgd["COD_CUENTA"] = cbocta;
                    rgd["MDE_CONCEP"] = txtConcep.Trim().ToUpper();
                    rgd["TERCERO"] = cboTerc;
                    rgd["LNA"] = cboline;
                    if (cboCC != null)
                    {
                        rgd["CEN_COSTO"] = cboCC;
                        if (cbosubC != null && cbosubC != "")
                        {
                            rgd["SUB_COSTO"] = cbosubC;
                        }
                    }
                    else
                    {
                        rgd["CEN_COSTO"] = "01";
                        rgd["SUB_COSTO"] = "000";

                    }

                    if (cbociud != null && cbociud != "")
                    {
                        rgd["CIUDAD"] = cbociud;
                    }
                    else
                    {
                        rgd["CIUDAD"] = "BOG";
                    }

                    rgd["MDE_TMVTO"] = cbotmvto;
                    rgd["MDE_VALOR"] = Convert.ToDecimal(txtval);
                    rgd["MDE_DOCRE1"] = cboRef1;
                    rgd["MDE_DOCRE2"] = txtRef2;

                    if (cbofile != null && cbofile != "")
                    {
                        rgd["FILE_NUM"] = cbofile;
                    }
                    else
                    {
                        rgd["FILE_NUM"] = "";
                    }

                    if (cboitem != null && cboitem != "")
                    {
                        rgd["CIT"] = cboitem;
                    }
                    else
                    {
                        rgd["CIT"] = "";
                    }

                    if (cboppto != null && cboppto != "")
                    {
                        rgd["COD_PRE"] = cboppto;
                    }
                    else
                    {
                        rgd["COD_PRE"] = "";
                    }

                    DsMovdet.Rows.Add(rgd);

                    Session["DsMovdet"] = DsMovdet;
                }

            }

            var wwcred = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'");
            var wwdeb = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'");
            if (wwcred.GetType().ToString() != "System.DBNull")
            {
                decimal totcrd = Convert.ToDecimal(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'"));
                XRtxnCREDITO.Value = Convert.ToDouble(totcrd);
            }
            else
            {
                XRtxnCREDITO.Value = Convert.ToDouble(0);
            }
            if (wwdeb.GetType().ToString() != "System.DBNull")
            {
                decimal totdbt = Convert.ToDecimal(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'"));
                XRtxnDEBITO.Value = Convert.ToDouble(totdbt);
            }
            else
            {
                XRtxnDEBITO.Value = Convert.ToDouble(0);
            }

            XRtDiferencia.Value = XRtxnDEBITO.Value - XRtxnCREDITO.Value;
        }

        protected void cboCuenta_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(COD_CUENTA) AS COD_CUENTA,(RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI)) AS NOMBRE FROM CUENTAS where CUE_TERMIN = 'S' AND COD_CUENTA like '" + e.Text + "%' OR CUE_DESCRI like '" + e.Text + "%'  ORDER BY CUE_DESCRI ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "COD_CUENTA";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void cbolinea_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 LNA,(RTRIM(LNA) + '-' + RTRIM(NOL)) AS NOMBRE FROM LINEAMAR where PAIS = 'CO' AND LNA like '" + e.Text + "%' OR NOL like '" + e.Text + "%' ORDER BY NOL ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "LNA";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";
            Session["TablaTipo"] = DtExterna;

            combo.DataBind();


            DataTable DtRef = new DataTable();
            RadComboBox cboref = new RadComboBox();
            RadComboBox RcCod = new RadComboBox();
            RadComboBox cboRef1 = new RadComboBox();
            RadComboBox cboTerc = new RadComboBox();
            RadComboBox cboline = new RadComboBox();


            if (RdDetalle.MasterTableView.GetColumn("COD_CUENTA") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("COD_CUENTA") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    RcCod = (RadComboBox)c;
                }
            }

            if (RdDetalle.MasterTableView.GetColumn("TERCERO") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("TERCERO") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    cboTerc = (RadComboBox)c;
                }
            }
            if (RdDetalle.MasterTableView.GetColumn("LNA") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("LNA") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    cboline = (RadComboBox)c;
                }
            }

            if (RdDetalle.MasterTableView.GetColumn("MDE_DOCRE1") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("MDE_DOCRE1") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    cboref = (RadComboBox)c;
                }
            }

            sqlSelectCommand = "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30),ABS(TOT_CREDIT-TOT_DEBITO)) AS NOMBRE FROM HOJACXP WHERE TOT_CREDIT<>TOT_DEBITO AND COD_CUENTA='" + RcCod.SelectedValue.Trim() + "' AND TERCERO = '" + cboTerc.SelectedValue + "' AND LNA = '" + cboline.SelectedValue.Trim() + "'" +
            " UNION " + "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30), ABS(TOT_DEBITO - TOT_CREDIT)) AS NOMBRE FROM HOJACXC WHERE TOT_CREDIT<>TOT_DEBITO AND  COD_CUENTA = '" + RcCod.SelectedValue.Trim() + "' AND TERCERO = '" + cboTerc.SelectedValue + "' AND LNA = '" + cboline.SelectedValue.Trim() + "'";

            adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            cboref.ClearSelection();
            cboref.Items.Clear();

            adapter.Fill(DtRef);
            cboref.DataSource = DtRef;
            cboref.DataTextField = "NOMBRE";
            cboref.DataValueField = "CODIGO";
            cboref.Font.Size = 8;
            cboref.Font.Name = "Tahoma";

            cboref.DataBind();
        }

        //protected void cboMovimiento_Init(object sender, EventArgs e)
        //{
        //    RadComboBox cboppto = (RadComboBox)sender;
        //    DataTable DtExterna = new DataTable();
        //    string sqlSelectCommand = "select valorcd AS CODIGO, NombreCD AS NOMBRE from Tbl_EstadoGen ";

        //    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //    cboppto.Items.Clear();
        //    adapter.Fill(DtExterna);
        //    cboppto.DataSource = DtExterna;
        //    cboppto.DataTextField = "NOMBRE";
        //    cboppto.DataValueField = "CODIGO";
        //    cboppto.Font.Size = 8;
        //    cboppto.Font.Name = "Tahoma";

        //    cboppto.DataBind();
        //}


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

        protected void cbotercero_dt_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(TERCERO) AS TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where ACTIVO = 1 AND TERCERO like '" + e.Text + "%' OR TER_RAZONS like '" + e.Text + "%' ORDER BY TER_RAZONS ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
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

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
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

        protected void cbosubcosto_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            RadComboBox cbocc = new RadComboBox();
            if (RdDetalle.MasterTableView.GetColumn("CEN_COSTO") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("CEN_COSTO") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    cbocc = (RadComboBox)c;
                }
            }

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(SUB_COSTO) AS SUB_COSTO,(RTRIM(SUB_COSTO) + '-' + RTRIM(CCO_DESCRI)) AS NOMBRE FROM TABCCOST where CEN_COSTO = '" + cbocc.SelectedValue.Trim() + "' AND SUB_COSTO like '" + e.Text + "%' OR CCO_DESCRI like '" + e.Text + "%' ORDER BY CCO_DESCRI ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "SUB_COSTO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }


        protected void cboRef01_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;
            DataTable DtExterna = new DataTable();

            RadComboBox RcCod = new RadComboBox();
            RadComboBox cboRef1 = new RadComboBox();
            RadComboBox cboTerc = new RadComboBox();
            RadComboBox cboline = new RadComboBox();


            if (RdDetalle.MasterTableView.GetColumn("COD_CUENTA") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("COD_CUENTA") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    RcCod = (RadComboBox)c;
                }
            }

            if (RdDetalle.MasterTableView.GetColumn("TERCERO") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("TERCERO") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    cboTerc = (RadComboBox)c;
                }
            }
            if (RdDetalle.MasterTableView.GetColumn("LNA") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("LNA") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    cboline = (RadComboBox)c;
                }
            }

            string sqlSelectCommand = "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30),ABS(TOT_CREDIT-TOT_DEBITO)) AS NOMBRE FROM HOJACXP WHERE TOT_CREDIT<>TOT_DEBITO AND COD_CUENTA='" + RcCod.SelectedValue.Trim() + "' AND TERCERO = '" + cboTerc.SelectedValue + "' AND LNA = '" + cboline.SelectedValue.Trim() + "' AND NUMERO_OBL LIKE '%" + e.Text + "%'" +
            " UNION " + "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30), ABS(TOT_DEBITO - TOT_CREDIT)) AS NOMBRE FROM HOJACXC WHERE TOT_CREDIT<>TOT_DEBITO AND COD_CUENTA = '" + RcCod.SelectedValue.Trim() + "' AND TERCERO = '" + cboTerc.SelectedValue + "' AND LNA = '" + cboline.SelectedValue.Trim() + "' AND NUMERO_OBL  LIKE '%" + e.Text + "%'";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CODIGO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void cboitem_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 CIT,(RTRIM(CIT) + '-' + RTRIM(DSC)) AS NOMBRE FROM ITEM_CAB where CIT like '" + e.Text + "%' OR DSC like '" + e.Text + "%' ORDER BY DSC ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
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

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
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

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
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

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "TERCERO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void cboMovimiento_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;
            DataTable DtExterna = new DataTable();
            //string sqlSelectCommand = "select valorcd AS CODIGO, NombreCD AS NOMBRE from ULS.DBO.Tbl_EstadoGen WHERE VALORCD = '" + e.Text + "'";
            string sqlSelectCommand = "select valorcd AS CODIGO, NombreCD AS NOMBRE from ULS.DBO.Tbl_EstadoGen";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CODIGO";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";
            combo.DataBind();
        }
        protected void RdDetalle_PreRender(object sender, EventArgs e)
        {
            RadGrid Rg = (RadGrid)sender;

            if (Session["DsMovdet"] != null)
            {
                DsMovdet = (DataTable)Session["DsMovdet"];
            }


            int cont = 0;
            foreach (Telerik.Web.UI.GridDataItem item in Rg.Items)
            {

                DataRow dr = DsMovdet.Rows[cont];
                if (!dr.RowState.Equals(DataRowState.Deleted))
                {

                    RadComboBox RcCod = item.FindControl("cboCuenta") as RadComboBox;
                    RadTextBox TCod = item.FindControl("txtCuenta") as RadTextBox;
                    RadComboBox cboRef1 = item.FindControl("cboRef01") as RadComboBox;
                    RadComboBox cboTerc = item.FindControl("cbotercero_dt") as RadComboBox;
                    RadComboBox cboline = item.FindControl("cbolinea") as RadComboBox;
                    RadComboBox cbociud = item.FindControl("cbociudades") as RadComboBox;
                    RadComboBox cbocc = item.FindControl("cbocosto") as RadComboBox;
                    RadComboBox cbosubC = item.FindControl("cbosubcosto") as RadComboBox;
                    RadComboBox cbofile = item.FindControl("cboFile_num") as RadComboBox;
                    RadComboBox cboitem = item.FindControl("cboitem") as RadComboBox;
                    RadComboBox cboppto = item.FindControl("cboPresupuesto") as RadComboBox;
                    RadComboBox cbotmvto = item.FindControl("cboMovimiento") as RadComboBox;

                    string wcodigo = Convert.ToString(dr["COD_CUENTA"]).Trim();
                    string wcboTerc = Convert.ToString(dr["TERCERO"]).Trim();
                    string wcboline = Convert.ToString(dr["LNA"]).Trim();

                    string wcboRef = "";
                    if (dr["MDE_DOCRE1"] != null)
                    {
                        wcboRef = Convert.ToString(dr["MDE_DOCRE1"]).Trim();
                    }
                    string wcbociud = Convert.ToString(dr["CIUDAD"]).Trim();
                    string wcenCC = Convert.ToString(dr["CEN_COSTO"]).Trim();
                    string wcbosubC = Convert.ToString(dr["SUB_COSTO"]).Trim();
                    string wcbofile = Convert.ToString(dr["FILE_NUM"]).Trim();
                    string wcbomtv = Convert.ToString(dr["MDE_TMVTO"]);
                    string wcboitem = Convert.ToString(dr["CIT"]).Trim();
                    string wcboppto = Convert.ToString(dr["COD_PRE"]).Trim();

                    if (RcCod != null)
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "SELECT TOP 20 RTRIM(COD_CUENTA) AS COD_CUENTA,(RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI)) AS NOMBRE FROM CUENTAS where COD_CUENTA ='" + wcodigo.Trim() + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        RcCod.ClearSelection();
                        RcCod.Items.Clear();
                        adapter.Fill(DtExterna);
                        RcCod.DataSource = DtExterna;
                        RcCod.DataTextField = "NOMBRE";
                        RcCod.DataValueField = "COD_CUENTA";
                        RcCod.Font.Size = 8;
                        RcCod.Font.Name = "Tahoma";
                        RcCod.SelectedValue = wcodigo.Trim();
                        RcCod.DataBind();

                    }

                    if (cboTerc != null && wcboTerc != null && wcboTerc != "")
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "SELECT TOP 20 RTRIM(TERCERO) AS TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where TERCERO ='" + wcboTerc.Trim() + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        cboTerc.ClearSelection();
                        cboTerc.Items.Clear();
                        adapter.Fill(DtExterna);
                        cboTerc.DataSource = DtExterna;
                        cboTerc.DataTextField = "NOMBRE";
                        cboTerc.DataValueField = "TERCERO";
                        cboTerc.Font.Size = 8;
                        cboTerc.Font.Name = "Tahoma";
                        cboTerc.SelectedValue = wcboTerc.Trim();
                        cboTerc.DataBind();

                    }


                    if (cboline != null && wcboline != null && wcboline.Trim() != "")
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "SELECT TOP 20 RTRIM(LNA) LNA,(RTRIM(LNA) + '-' + RTRIM(NOL)) AS NOMBRE FROM LINEAMAR where LNA ='" + wcboline.Trim() + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        cboline.ClearSelection();
                        cboline.Items.Clear();
                        adapter.Fill(DtExterna);
                        cboline.DataSource = DtExterna;
                        cboline.DataTextField = "NOMBRE";
                        cboline.DataValueField = "LNA";
                        cboline.Font.Size = 8;
                        cboline.Font.Name = "Tahoma";
                        cboline.SelectedValue = wcboline;
                        cboline.DataBind();

                    }

                    if (cbociud != null && wcbociud != null && wcbociud.Trim() != "")
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "SELECT TOP 20 RTRIM(CODIGO) CODIGO,(RTRIM(CODIGO) + '-' + RTRIM(DESCRIPC)) AS NOMBRE FROM CIUDAD where CODIGO ='" + wcbociud.Trim() + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        cbociud.ClearSelection();
                        cbociud.Items.Clear();
                        adapter.Fill(DtExterna);
                        cbociud.DataSource = DtExterna;
                        cbociud.DataTextField = "NOMBRE";
                        cbociud.DataValueField = "CODIGO";
                        cbociud.Font.Size = 8;
                        cbociud.Font.Name = "Tahoma";
                        cbociud.SelectedValue = wcbociud;
                        cbociud.DataBind();

                    }

                    if (cbocc != null)
                    {

                        DataTable DtExterna = new DataTable();
                        string sqlcomm = "SELECT TOP 20 RTRIM(CEN_COSTO) AS CEN_COSTO,(RTRIM(CCO_DESCRI)) AS NOMBRE FROM TABCCOST where CEN_COSTO ='" + wcenCC.Trim() + "'";

                        cbocc.ClearSelection();
                        cbocc.Items.Clear();
                        cbocc.DataSource = GetData(sqlcomm);
                        cbocc.DataTextField = "NOMBRE";
                        cbocc.DataValueField = "CEN_COSTO";
                        cbocc.Font.Size = 8;
                        cbocc.Font.Name = "Tahoma";
                        cbocc.SelectedValue = wcenCC.Trim();
                        cbocc.DataBind();

                    }

                    if (cbocc != null && cbosubC != null && wcbosubC != null && wcbosubC.Trim() != "")
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "SELECT TOP 20 RTRIM(SUB_COSTO) AS SUB_COSTO,(RTRIM(SUB_COSTO) + '-' + RTRIM(CCO_DESCRI)) AS NOMBRE FROM TABCCOST where CEN_COSTO = '" + cbocc.SelectedValue.Trim() + "' AND SUB_COSTO ='" + wcbosubC.Trim() + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        cbosubC.ClearSelection();
                        cbosubC.Items.Clear();
                        adapter.Fill(DtExterna);
                        cbosubC.DataSource = DtExterna;
                        cbosubC.DataTextField = "NOMBRE";
                        cbosubC.DataValueField = "SUB_COSTO";
                        cbosubC.Font.Size = 8;
                        cbosubC.Font.Name = "Tahoma";
                        cbosubC.SelectedValue = wcbosubC.Trim();
                        cbosubC.DataBind();

                    }

                    if (cbofile != null && wcbofile != null && wcbofile.Trim() != "")
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "SELECT TOP 20 RTRIM(CODIGO) AS CODIGO,RTRIM(CODIGO) AS NOMBRE FROM FILECAB where CODIGO ='" + wcbofile + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        cbofile.ClearSelection();
                        cbofile.Items.Clear();
                        adapter.Fill(DtExterna);
                        cbofile.DataSource = DtExterna;
                        cbofile.DataTextField = "NOMBRE";
                        cbofile.DataValueField = "CODIGO";
                        cbofile.Font.Size = 8;
                        cbofile.Font.Name = "Tahoma";
                        cbofile.SelectedValue = wcbofile.Trim();
                        cbofile.DataBind();

                    }

                    if (cboitem != null && wcboitem != null && wcboitem.Trim() != "")
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "SELECT TOP 20 CIT AS CODIGO,(RTRIM(CIT) + '-' + RTRIM(DSC)) AS NOMBRE FROM ITEM_CAB where CIT ='" + wcboitem + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        cboitem.ClearSelection();
                        cboitem.Items.Clear();
                        adapter.Fill(DtExterna);
                        cboitem.DataSource = DtExterna;
                        cboitem.DataTextField = "NOMBRE";
                        cboitem.DataValueField = "CODIGO";
                        cboitem.Font.Size = 8;
                        cboitem.Font.Name = "Tahoma";
                        cboitem.SelectedValue = wcboitem;
                        cboitem.DataBind();

                    }

                    if (cboppto != null && wcboppto != null && wcboppto.Trim() != "")
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "SELECT TOP 20 RTRIM(CODIGO) CODIGO,(RTRIM(CODIGO) + '-' + RTRIM(DESCRIP)) AS NOMBRE FROM PRE_FAM2 where CODIGO ='" + wcboppto + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        cboppto.ClearSelection();
                        cboppto.Items.Clear();
                        adapter.Fill(DtExterna);
                        cboppto.DataSource = DtExterna;
                        cboppto.DataTextField = "NOMBRE";
                        cboppto.DataValueField = "CODIGO";
                        cboppto.Font.Size = 8;
                        cboppto.Font.Name = "Tahoma";
                        cboppto.SelectedValue = wcboppto.Trim();
                        cboppto.DataBind();

                    }

                    if (cboRef1 != null && wcboRef != null && wcboRef.Trim() != "")
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "SELECT TOP 20 rtrim(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30),ABS(TOT_CREDIT-TOT_DEBITO)) AS NOMBRE FROM HOJACXP WHERE COD_CUENTA='" + wcodigo + "' AND TERCERO = '" + wcboTerc + "' AND LNA = '" + wcboline + "' AND NUMERO_OBL ='" + wcboRef + "'" +
                        " UNION " + "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30), ABS(TOT_DEBITO - TOT_CREDIT)) AS NOMBRE FROM HOJACXC WHERE COD_CUENTA = '" + wcodigo + "' AND TERCERO = '" + wcboTerc + "' AND LNA = '" + wcboline + "' AND NUMERO_OBL ='" + wcboRef + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        cboRef1.ClearSelection();
                        cboRef1.Items.Clear();
                        adapter.Fill(DtExterna);
                        cboRef1.DataSource = DtExterna;
                        cboRef1.DataTextField = "NOMBRE";
                        cboRef1.DataValueField = "CODIGO";
                        cboRef1.Font.Size = 8;
                        cboRef1.Font.Name = "Tahoma";
                        if (DtExterna.Rows.Count > 0)
                        {
                            cboRef1.SelectedValue = wcboRef;
                        }
                        else
                        {
                            if (wcboRef != "")
                            {
                                cboRef1.Text = wcboRef;
                            }
                        }
                        cboRef1.DataBind();
                    }

                    if (cbotmvto != null)
                    {
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "select valorcd AS CODIGO, NombreCD AS NOMBRE from Tbl_EstadoGen WHERE VALORCD = '" + wcbomtv + "'";

                        SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        cbotmvto.Items.Clear();
                        adapter.Fill(DtExterna);
                        cbotmvto.DataSource = DtExterna;
                        cbotmvto.DataTextField = "NOMBRE";
                        cbotmvto.DataValueField = "CODIGO";
                        cbotmvto.Font.Size = 8;
                        cbotmvto.Font.Name = "Tahoma";
                        cbotmvto.SelectedValue = wcbomtv;
                        cbotmvto.DataBind();
                    }
                }           // fin del if Deleted

                cont++;

            }       //  fin del FOReach
        }

        protected void RdDetalle_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (Session["DsMovdet"] != null)
                {
                    DsMovdet = (DataTable)Session["DsMovdet"];
                    RdDetalle.DataSource = DsMovdet;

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

                            //string Nomtabla = RcbTablas.SelectedValue.Trim();

                            GridEditableItem itemD = (GridEditableItem)e.Item;
                            string campos = string.Empty, value = string.Empty;
                            foreach (string i in RdDetalle.MasterTableView.DataKeyNames)
                            {
                                if (!campos.Equals(string.Empty))
                                    campos += " and ";
                                if (itemD.GetDataKeyValue(i).GetType().ToString().Equals("System.DateTime"))
                                    campos += "(DATEADD(ms, -DATEPART(ms," + i + "), " + i + ")) = ";
                                else
                                    campos += i + " = ";
                                value = itemD.GetDataKeyValue(i).GetType().ToString();
                                switch (value)
                                {
                                    case "System.DateTime":
                                    case "System.String":
                                        campos += "'" + itemD.GetDataKeyValue(i).ToString().Trim() + "'";
                                        break;
                                    case "System.Int32":
                                        campos += itemD.GetDataKeyValue(i).ToString().Trim();
                                        break;
                                    default:
                                        campos += "'" + itemD.GetDataKeyValue(i).ToString().Trim() + "'";
                                        break;
                                }
                            }

                            DataRow[] Dr = DsMovdet.Select("" + campos, "");
                            if (Dr.Length > 0)
                            {
                                Dr[0]["MDE_VALOR"] = 0;
                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                Dr[0].AcceptChanges();
                                DsMovdet.AcceptChanges();
                                //DsMovdet.Rows.Remove(Dr[0]);
                                Session["DsMovdet"] = DsMovdet;
                                RdDetalle.DataSource = DsMovdet;
                                RdDetalle.DataBind();

                                var wwcred = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'");
                                var wwdeb = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'");
                                if (wwcred.GetType().ToString() != "System.DBNull")
                                {
                                    decimal totcrd = Convert.ToDecimal(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'"));
                                    XRtxnCREDITO.Value = Convert.ToDouble(totcrd);
                                }
                                else
                                {
                                    XRtxnCREDITO.Value = Convert.ToDouble(0);
                                }
                                if (wwdeb.GetType().ToString() != "System.DBNull")
                                {
                                    decimal totdbt = Convert.ToDecimal(DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'"));
                                    XRtxnDEBITO.Value = Convert.ToDouble(totdbt);
                                }
                                else
                                {
                                    XRtxnDEBITO.Value = Convert.ToDouble(0);
                                }

                                XRtDiferencia.Value = XRtxnDEBITO.Value - XRtxnCREDITO.Value;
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
                    DsMovdet = (DataTable)Session["DsMovdet"];

                    if (DsMovdet.Rows.Count > 0)      // VERIFICA SI HAY REGISTROS 
                    {
                        if (XRtDiferencia.Value > 0)
                        {
                            DataRow rgd = DsMovdet.NewRow();

                            rgd["DOCUMENTO"] = cboDOCUMENTO.SelectedValue.Trim();
                            rgd["COD_CUENTA"] = XRtxtCTABANCO__COD_CUENTA.Text.Trim();
                            rgd["MDE_CONCEP"] = cboMGE_CONCPB.Text.Trim();
                            rgd["TERCERO"] = XcboTERCERO.SelectedValue.Trim();
                            rgd["LNA"] = "";
                            rgd["CEN_COSTO"] = "01";
                            rgd["SUB_COSTO"] = "000";
                            rgd["CIUDAD"] = "BOG";
                            rgd["MDE_TMVTO"] = "C";
                            rgd["MDE_VALOR"] = Convert.ToDecimal(XRtDiferencia.Value);
                            rgd["MDE_DOCRE1"] = RtxtNUMERO_CPB.Text.Trim();
                            rgd["MDE_DOCRE2"] = "";
                            rgd["FILE_NUM"] = "";
                            rgd["CIT"] = "";
                            rgd["COD_PRE"] = "";
                            rgd["NUM_ITEM"] = 1;

                            DsMovdet.Rows.Add(rgd);
                            int nitem = 1;
                            foreach (DataRow wr in DsMovdet.Rows)
                            {
                                wr["NUM_ITEM"] = nitem;
                                nitem++;
                            }

                            var wwcred = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='C'");
                            var wwdeb = DsMovdet.Compute("SUM(MDE_VALOR)", "MDE_TMVTO='D'");
                            XRtxnCREDITO.Value = Convert.ToDouble(wwcred);
                            XRtxnDEBITO.Value = Convert.ToDouble(wwdeb);
                            Session["DsMovdet"] = DsMovdet;
                            RdDetalle.DataSource = DsMovdet;
                            RdDetalle.DataBind();
                        }

                        string verificaCmpb = validaformulariogrid();

                        if (verificaCmpb == "")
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

                                //string sqlInserMovgT = "DELETE FROM " + NomGen + " WHERE DOCUMENTO='" + doc + "' AND NUMERO_CPB='" + num + "' ";
                                string sqlInserMovgT = "INSERT INTO " + NomGen + "(DOCUMENTO,NUMERO_CPB,MGE_CONCPB,APLICA_CRE,FECHA_CREA,OPER_CREA,FECHA_UACT,OPER_UACT,MGE_LOTE,FRAUDE,CHEQUE,MES,TERCERO,BCO_CODIGO,ANULADO,LINEA,DCTO_REF,BLOQUEAR,YEAR)";
                                sqlInserMovgT = sqlInserMovgT + " VALUES('" + doc + "','" + Numdoc + "', '" + Conc + "',2,'" + fecha + "','" + persona.usuario.Trim() + "','" + fecha + "','" + persona.usuario.Trim() + "',0,'',''" +
                                    ",'" + wmes + "','" + Terc + "','',0,'','',0,'" + xano.ToString().Trim() + "') ";

                                string CadValores = "";
                                string sqlUpdateCommandDET = "";
                                string wdcRf = "";

                                foreach (DataRow RgP in DsMovdet.Rows)
                                {
                                    if (Convert.ToDecimal(RgP["MDE_VALOR"]) > 0)
                                    {
                                        if (RgP["MDE_DOCRE1"].ToString().Trim().Contains("-"))
                                        {
                                            string[] cadena;
                                            cadena = RgP["MDE_DOCRE1"].ToString().Trim().Split('-');
                                            wdcRf = cadena[0].Trim();        // usar este campo para el proveedor
                                        }
                                        else
                                            wdcRf = RgP["MDE_DOCRE1"].ToString().Trim();

                                        sqlUpdateCommandDET = sqlUpdateCommandDET + "INSERT INTO " + NomDet + "(DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO,SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE," +
                                        "IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR,ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,EXP_IMP," +
                                        "CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR) VALUES";

                                        CadValores = "";

                                        CadValores = CadValores + "('" + doc + "','" + Numdoc + "', '" + fecha + "','" + RgP["LNA"].ToString().Trim() + "','','" + RgP["CEN_COSTO"].ToString().Trim() + "','" + RgP["SUB_COSTO"].ToString().Trim() + "','" +
                                            RgP["TERCERO"].ToString() + "','" + RgP["COD_CUENTA"].ToString().Trim() + "',0" + ",'" + RgP["MDE_CONCEP"].ToString().Trim() + "','',''," + cont.ToString().Trim() + ",'" +
                                            RgP["MDE_TMVTO"].ToString().Trim() + "'," + RgP["MDE_VALOR"].ToString().Trim() + ",'" + wdcRf + "','" + RgP["MDE_DOCRE2"].ToString().Trim() + "','','','" +
                                            wmes + "','',0,'" + RgP["LNA"].ToString().Trim() + "','','" + "','" + RgP["CIT"].ToString().Trim() + "',0,'',0,'','','','','','','" + RgP["CIUDAD"].ToString().Trim() + "','','" +
                                            RgP["FILE_NUM"].ToString().Trim() + "','" + RgP["COD_PRE"].ToString().Trim() + "',0,'" + xano.ToString().Trim() + "') ";

                                        cont++;

                                        sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;
                                    }

                                    if (RgP["MDE_DOCRE2"].ToString() != "")
                                    {
                                        if (RgP["MDE_DOCRE2"].ToString().Trim() == "NR" || RgP["MDE_DOCRE2"].ToString().Trim() == "NC" || RgP["MDE_DOCRE2"].ToString().Substring(0, 1) == "D" || RgP["MDE_DOCRE2"].ToString().Substring(0, 1) == "F")
                                        {
                                            DataTable DtNotasCR = new DataTable();
                                            DtNotasCR = GetData("SELECT COD_CUENTA,LNA,TERCERO,(TOT_CREDIT-TOT_DEBITO) AS TOTAL FROM HOJACXC WHERE NUMERO_OBL='" + wdcRf + "' AND TERCERO='" + RgP["TERCERO"].ToString() + "' AND (DOCUMENTO = 'CU' OR DOCUMENTO LIKE 'D%') AND TOT_CREDIT <> TOT_DEBITO");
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
                                                rn["TOTAL"].ToString().Trim() + ",'" + wdcRf + "','" + RgP["MDE_DOCRE2"].ToString().Trim() + "','','','" +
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
                                                RgP["TERCERO"].ToString() + "','" + wcodcuentanc + "',0" + ",'CRUZA DCTO DOLARES EGRESO','',''," + cont.ToString().Trim() + ",'C'," +
                                                rn["TOTAL"].ToString().Trim() + ",'" + wdcRf + "','" + RgP["MDE_DOCRE2"].ToString().Trim() + "','','','" +
                                                wmes + "','',0,'" + RgP["LNA"].ToString().Trim() + "','','" + "','" + RgP["CIT"].ToString().Trim() + "',0,'',0,'','','','','','','" + RgP["CIUDAD"].ToString().Trim() + "','','" +
                                                RgP["FILE_NUM"].ToString().Trim() + "','" + RgP["COD_PRE"].ToString().Trim() + "',0,'" + xano.ToString().Trim() + "') ";

                                                cont++;

                                                sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;
                                            }
                                        }
                                    }
                                }

                                sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + Numdoc + "' + 1 WHERE DOCUMENTO = '" + doc + "' SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + doc + "'";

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
                                    string mensaje = "Transferencia contabilizada correctamente !!! " + " -- " + doc + "-" + Numdoc;
                                    fecha = Rdfechaproceso.SelectedDate.Value.Year +"/"+ Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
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
                        else
                        {
                            RadNotification1.Show("EL VALOR DE LOS DEBITOS Y CREDITOS NO SON IGUALES");
                        }
                    }
                }

                }
                else
                {
                    RadNotification1.Show("EL PERIODO ESTA CERRADO . !!!");
                }

        }

        void limpiarDatos()
        {

            Session["DsMovdet"] = null;
            RdDetalle.DataSource = null;
            RdDetalle.DataBind();
            cboDOCUMENTO.ClearSelection();
            cboDOCUMENTO.Text = "";
            RtxtNUMERO_CPB.Text = "";
            XcboTERCERO.ClearSelection();
            cboDOCUMENTO.Text = "";
            XRtxnCREDITO.Value = 0;
            XRtxnDEBITO.Value = 0;
        }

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
                    string sqlSelectCommand = "SELECT * FROM CUENTAS WHERE CUE_TERMIN = 'S' ";

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTCuentas = new DataTable();
                    adapter.Fill(DTCuentas);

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
                                if (Convert.ToString(Wdr[0]["CUE_ACUCCO"]).Trim().Equals('S') && Convert.ToString(Dr["CEN_COSTO"]).Trim() == "")
                                    resultado = resultado + "CUENTA " + Convert.ToString(Dr["COD_CUENTA"]).Trim() + " ACUMULA POR CENTRO DE COSTO /n";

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

        protected void cboRef01_TextChanged(object sender, EventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            if (!combo.Text.Contains("-") && combo.Text != "" && combo.Text != null)
            {
                DataTable DtExterna = new DataTable();
                RadComboBox wcbocta = combo.NamingContainer.FindControl("cboCuenta") as RadComboBox;
                RadComboBox wcboRef1 = combo.NamingContainer.FindControl("cboRef01") as RadComboBox;
                RadComboBox wcboTerc = combo.NamingContainer.FindControl("cbotercero_dt") as RadComboBox;
                RadComboBox wcboline = combo.NamingContainer.FindControl("cbolinea") as RadComboBox;

                string sqlSelectCommand = "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30),ABS(TOT_CREDIT-TOT_DEBITO)) AS NOMBRE FROM " +
                    "HOJACXP WHERE TOT_CREDIT<>TOT_DEBITO AND COD_CUENTA='" + wcbocta.SelectedValue.Trim() + "' AND TERCERO = '" + wcboTerc.SelectedValue +
                    "' AND LNA = '" + wcboline.SelectedValue.Trim() + "' AND NUMERO_OBL LIKE '%" + combo.SelectedValue.Trim() + "%'" +
                    " UNION " + "SELECT TOP 20 RTRIM(NUMERO_OBL) AS CODIGO,RTRIM(NUMERO_OBL) + ' - ' + CONVERT(varchar(30), ABS(TOT_DEBITO - TOT_CREDIT)) AS NOMBRE FROM HOJACXC WHERE TOT_CREDIT<>TOT_DEBITO AND COD_CUENTA = '" +
                    wcbocta.SelectedValue.Trim() + "' AND TERCERO = '" + wcboTerc.SelectedValue + "' AND LNA = '" + wcboline.SelectedValue.Trim() + "' AND NUMERO_OBL  LIKE '%" + combo.SelectedValue.Trim() + "%'";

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
    }
}