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
using System.Collections;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.Reporting.Processing;
using Telerik.ReportViewer.Html5.WebForms;

namespace GrupoCargo.ModBancos
{
    public partial class frm_GiroAnticipos : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        DataTable Anticipo = new DataTable();
        DataTable Negocio = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            CargarPropiedades();
            if (IsPostBack == false)
            {
                Anticipo.Columns.Add("FILE_NUM", typeof(string));
                Anticipo.Columns.Add("TERCERO", typeof(string));
                Anticipo.Columns.Add("VALOR", typeof(Decimal));
                Session["Anticipo"] = Anticipo;
                RdDetalle.DataSource = Anticipo;
                RdDetalle.DataBind();

                if(Rdfechaproceso.SelectedDate==null)
                {
                    Rdfechaproceso.SelectedDate = DateTime.Now.Date;
                }
            }

            if (Session["Anticipo"] != null)
            {
                Anticipo = (DataTable)Session["Anticipo"];
            }

        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlista("BCO_CODIGO", "(RTRIM(BCO_CODIGO) + '-' + RTRIM(BCO_NOMBRE)) as info", "TAB_BCOS", cboBANCO, "BCO_CODIGO<>''", true);
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void File_Num_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 CODIGO,RTRIM(CODIGO) AS NOMBRE FROM FILECAB where CODIGO like '" + e.Text + "%' ORDER BY CODIGO ";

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


        protected void RdDetalle_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["Anticipo"] != null)
            {
                Anticipo = (DataTable)Session["Anticipo"];
                RdDetalle.DataSource = Anticipo;
            }
        }

        protected void cboTercero_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(TERCERO) AS TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where TERCERO LIKE '%" + e.Text + "%' OR TER_RAZONS LIKE '%" + e.Text + "%' ORDER BY TER_RAZONS ";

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

        protected void RdDetalle_InsertCommand(object sender, GridCommandEventArgs e)
        {
            if (Session["Anticipo"] != null)
            {
                Anticipo = (DataTable)Session["Anticipo"];
            }

            GridEditableItem editableItem = e.Item as GridEditableItem;

            RadComboBox cboFile = editableItem.FindControl("cboFile_Num") as RadComboBox;
            RadComboBox cboTer = editableItem.FindControl("cboTercero") as RadComboBox;
            RadNumericTextBox txtval = editableItem.FindControl("txnValor") as RadNumericTextBox;

            DataRow rgd = Anticipo.NewRow();

            rgd["FILE_NUM"] = cboFile.SelectedValue;
            rgd["TERCERO"] = cboTer.SelectedValue.Trim();
            rgd["VALOR"] = txtval.Value;

            Anticipo.Rows.Add(rgd);

            Session["Anticipo"] = Anticipo;

        }



        protected void RdDetalle_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            if (Session["Anticipo"] != null)
            {
                Anticipo = (DataTable)Session["Anticipo"];
            }

            GridEditableItem editItem = e.Item as GridEditableItem;

            Hashtable newValues = new Hashtable();
            Hashtable oldValues = new Hashtable();

            e.Item.OwnerTableView.ExtractValuesFromItem(newValues, editItem);

            GridEditableItem editableItem = e.Item as GridEditableItem;

            RadComboBox cboFile = editableItem.FindControl("cboFile_Num") as RadComboBox;
            RadComboBox cboTer = editableItem.FindControl("cboTercero") as RadComboBox;
            RadNumericTextBox txtval = editableItem.FindControl("txnValor") as RadNumericTextBox;

            int pos = e.Item.RowIndex - 2;
            DataRow rgd = Anticipo.Rows[pos];
            rgd["FILE_NUM"] = cboFile.SelectedValue;
            rgd["TERCERO"] = cboTer.SelectedValue.Trim();
            rgd["VALOR"] = txtval.Value;

            Session["Anticipo"] = Anticipo;

        }

        protected void RdDetalle_PreRender(object sender, EventArgs e)
        {
            RadGrid Rg = (RadGrid)sender;

            if (Session["Anticipo"] != null)
            {
                Anticipo = (DataTable)Session["Anticipo"];
            }

            int cont = 0;
            foreach (GridDataItem item in Rg.Items)
            {
                DataRow dr = Anticipo.Rows[cont];

                RadComboBox cboFile = item.FindControl("cboFile_Num") as RadComboBox;
                RadComboBox cboTer = item.FindControl("cboTercero") as RadComboBox;
                RadNumericTextBox txtval = item.FindControl("txnValor") as RadNumericTextBox;

                string wFile = Convert.ToString(dr["FILE_NUM"]);
                string wTerc = Convert.ToString(dr["TERCERO"]);

                if (cboFile != null && wFile != null)
                {
                    DataTable DtExterna = new DataTable();
                    string sqlSelectCommand = "SELECT CODIGO,CODIGO AS NOMBRE FROM FILECAB where CODIGO ='" + wFile.Trim() + "'";

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    cboFile.ClearSelection();
                    cboFile.Items.Clear();
                    adapter.Fill(DtExterna);
                    cboFile.DataSource = DtExterna;
                    cboFile.DataTextField = "NOMBRE";
                    cboFile.DataValueField = "CODIGO";
                    cboFile.Font.Size = 8;
                    cboFile.Font.Name = "Tahoma";
                    cboFile.SelectedValue = wFile;
                    cboFile.DataBind();
                }

                if (cboTer != null && wTerc != null)
                {
                    DataTable DtExterna = new DataTable();
                    string sqlSelectCommand = "SELECT RTRIM(TERCERO) AS TERCERO,(RTRIM(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS where TERCERO ='" + wTerc.Trim() + "'";

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    cboTer.ClearSelection();
                    cboTer.Items.Clear();
                    adapter.Fill(DtExterna);
                    cboTer.DataSource = DtExterna;
                    cboTer.DataTextField = "NOMBRE";
                    cboTer.DataValueField = "TERCERO";
                    cboTer.Font.Size = 8;
                    cboTer.Font.Name = "Tahoma";
                    cboTer.SelectedValue = wTerc;
                    cboTer.DataBind();
                }
            }
        }

        protected void RdDetalle_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (Session["Anticipo"] != null)
                {
                    Anticipo = (DataTable)Session["Anticipo"];
                }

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

                        DataRow[] Dr = Anticipo.Select("" + campos, "");
                        if (Dr.Length > 0)
                        {
                            Dr[0].Delete();
                            //DsMovdet.AcceptChanges();
                            Session["Anticipo"] = Anticipo;
                            RdDetalle.DataSource = Anticipo;
                            RdDetalle.DataBind();
                        }

                        break;
                    default:
                        break;
                }

            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void RadSalvarInfo_Click(object sender, EventArgs e)
        {
            SqlDataAdapter adapter = new SqlDataAdapter();

            string NomCab = "MOVG" + Rdfechaproceso.SelectedDate.Value.Year.ToString();
            string NomDet = "MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString();

            string sqlSelectCommand1 = "SELECT * FROM " + NomCab + " WHERE 1=2 ";

            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.SelectCommand.Connection.Open();
            DataTable DTMovgen = new DataTable();
            adapter.Fill(DTMovgen);

            sqlSelectCommand1 = "SELECT * FROM " + NomDet + " WHERE 1=2 ";

            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.SelectCommand.Connection.Open();
            DataTable DTMovd = new DataTable();
            adapter.Fill(DTMovd);

            sqlSelectCommand1 = "SELECT CONVERT(INT,DOC_NUMDOC) AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = 'AP'";
            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.SelectCommand.Connection.Open();
            int ConsecG1 = Convert.ToInt32(adapter.SelectCommand.ExecuteScalar());
            string Numdoc = Convert.ToString(ConsecG1);

            string wctaBanco = "";
            sqlSelectCommand1 = "SELECT COD_CUENTA  FROM TAB_BCOS WHERE BCO_CODIGO = '" + cboBANCO.SelectedValue.Trim() + "'";
            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.SelectCommand.Connection.Open();
            wctaBanco = adapter.SelectCommand.ExecuteScalar().ToString().Trim();

            DataSet DS = new DataSet();
            //string wnit = "";


            //decimal totpago = Convert.ToDecimal(TotalPagar.Value);

            DataRow rMg = DTMovgen.NewRow();
            rMg["DOCUMENTO"] = "AP";
            rMg["NUMERO_CPB"] = Convert.ToString(ConsecG1);
            rMg["MGE_CONCPB"] = "ANTICIPO A PROVEEDORES";
            rMg["APLICA_CRE"] = 2;
            rMg["FECHA_CREA"] = Rdfechaproceso.SelectedDate.Value;
            rMg["OPER_CREA"] = "ULSWB";
            rMg["FECHA_UACT"] = Rdfechaproceso.SelectedDate.Value;
            rMg["OPER_UACT"] = "ULSWB";
            rMg["MGE_LOTE"] = 0;
            rMg["FRAUDE"] = "";
            rMg["CHEQUE"] = "";
            rMg["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
            rMg["TERCERO"] = "";
            rMg["BCO_CODIGO"] = cboBANCO.SelectedValue.Trim();
            rMg["ANULADO"] = 0;
            rMg["LINEA"] = "ANT";
            rMg["DCTO_REF"] = "";
            rMg["BLOQUEAR"] = 0;
            rMg["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

            DTMovgen.Rows.Add(rMg);  //  agrega el registro

            int nitem = 1;
            DataRow rMd;

            foreach (DataRow drp in Anticipo.Rows)
            {

                rMd = DTMovd.NewRow();

                rMd["DOCUMENTO"] = "AP";
                rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1);
                rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate.Value;
                rMd["CEN_UTILID"] = "ANT";
                rMd["SUB_UTILID"] = "";
                rMd["CEN_COSTO"] = "01";
                rMd["SUB_COSTO"] = "000";
                rMd["TERCERO"] = drp["TERCERO"];
                rMd["COD_CUENTA"] = "133005";
                rMd["MDE_BASE"] = 0;
                rMd["MDE_CONCEP"] = "ANTICIPO FILE " + drp["FILE_NUM"].ToString().Trim();
                rMd["IND_AJUSTE"] = "";
                rMd["IND_MAYOR"] = "";
                rMd["NUM_ITEM"] = nitem;
                rMd["MDE_TMVTO"] = "D";
                rMd["MDE_VALOR"] = drp["VALOR"];
                rMd["MDE_DOCRE1"] = drp["FILE_NUM"].ToString().Trim().Substring(drp["FILE_NUM"].ToString().Trim().Length - 6, 6);
                rMd["MDE_DOCRE2"] = "";
                rMd["COD_FLUJO"] = "";
                rMd["FACTVEND"] = "";
                rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                rMd["DESCRIPTOR"] = "";
                rMd["ANULADO"] = 0;
                rMd["LNA"] = "ANT";
                rMd["RCL"] = "";
                rMd["TERCERO2"] = "";
                rMd["CIT"] = "";
                rMd["MDE_VAL_MD"] = 0;
                rMd["MONEDA"] = "TRM";
                rMd["TASA"] = 0;
                rMd["TDC"] = "";
                rMd["BL"] = "";
                rMd["CNTR"] = "";
                rMd["CATCXC"] = "";
                rMd["GRPCXC"] = "";
                rMd["EXP_IMP"] = "";
                rMd["CIUDAD"] = "BOG";
                rMd["CREA_OBL"] = "N";
                rMd["FILE_NUM"] = drp["FILE_NUM"].ToString().Trim();
                rMd["COD_PRE"] = "";
                rMd["BLOQUEAR"] = 0;
                rMd["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

                DTMovd.Rows.Add(rMd);  //  agrega el registro

                nitem++;

                //****Registro del Banco  ***************
                rMd = DTMovd.NewRow();
                rMd["DOCUMENTO"] = "AP";
                rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1);
                rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate.Value;
                rMd["CEN_UTILID"] = "ANT";
                rMd["SUB_UTILID"] = "";
                rMd["CEN_COSTO"] = "01";
                rMd["SUB_COSTO"] = "000";
                rMd["TERCERO"] = drp["TERCERO"]; 
                rMd["COD_CUENTA"] = wctaBanco;
                rMd["MDE_BASE"] = 0;
                rMd["MDE_CONCEP"] = "PAGO ANTICIPO PROVEEDOR ";
                rMd["IND_AJUSTE"] = "";
                rMd["IND_MAYOR"] = "";
                rMd["NUM_ITEM"] = nitem;
                rMd["MDE_TMVTO"] = "C";
                rMd["MDE_VALOR"] = drp["VALOR"]; ;
                rMd["MDE_DOCRE1"] = drp["FILE_NUM"].ToString().Trim().Substring(drp["FILE_NUM"].ToString().Trim().Length - 6, 6);
                rMd["MDE_DOCRE2"] = "";
                rMd["COD_FLUJO"] = "";
                rMd["FACTVEND"] = "";
                rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                rMd["DESCRIPTOR"] = "";
                rMd["ANULADO"] = 0;
                rMd["LNA"] = "ANT";
                rMd["RCL"] = "";
                rMd["TERCERO2"] = "";
                rMd["CIT"] = "";
                rMd["MDE_VAL_MD"] = 0;
                rMd["MONEDA"] = "TRM";
                rMd["TASA"] = 0;
                rMd["TDC"] = "";
                rMd["BL"] = "";
                rMd["CNTR"] = "";
                rMd["CATCXC"] = "";
                rMd["GRPCXC"] = "";
                rMd["EXP_IMP"] = "";
                rMd["CIUDAD"] = "BOG";
                rMd["CREA_OBL"] = "N";
                rMd["FILE_NUM"] = drp["FILE_NUM"].ToString().Trim();
                rMd["COD_PRE"] = "";
                rMd["BLOQUEAR"] = 0;
                rMd["YEAR"] = DateTime.Now.Date.Year.ToString();

                DTMovd.Rows.Add(rMd);  //  agrega el registro

                nitem++;

            }

            //var distinctNames = (from row in Anticipo.AsEnumerable()  select row.Field<string>("TERCERO")).Distinct();               // Esto ya no va porque debe quedar registrado el file por cada anticipo

            //if (distinctNames != null)
            //{

            //    foreach (var name in distinctNames)
            //    {

            //        var Total = DTMovd.Compute("SUM(VALOR)", "TERCERO = '" + name.Trim() + "'");
            //        Decimal totTercero = Convert.ToDecimal(Total);

            //        DataRow[] drSel = DTMovd.Select("TERCERO = '" + name.Trim() + "'", "");

            //        if (drSel.Length > 0)
            //        {
            //            //****Registro del Banco  ***************
            //            rMd = DTMovd.NewRow();
            //            rMd["DOCUMENTO"] = "AP";
            //            rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1);
            //            rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate.Value;
            //            rMd["CEN_UTILID"] = "ANT";
            //            rMd["SUB_UTILID"] = "";
            //            rMd["CEN_COSTO"] = "01";
            //            rMd["SUB_COSTO"] = "000";
            //            rMd["TERCERO"] = name;
            //            rMd["COD_CUENTA"] = wctaBanco;
            //            rMd["MDE_BASE"] = 0;
            //            rMd["MDE_CONCEP"] = "PAGO ANTICIPO PROVEEDOR ";
            //            rMd["IND_AJUSTE"] = "";
            //            rMd["IND_MAYOR"] = "";
            //            rMd["NUM_ITEM"] = nitem;
            //            rMd["MDE_TMVTO"] = "C";
            //            rMd["MDE_VALOR"] = totTercero;
            //            rMd["MDE_DOCRE1"] = Convert.ToString(ConsecG1);
            //            rMd["MDE_DOCRE2"] = "";
            //            rMd["COD_FLUJO"] = "";
            //            rMd["FACTVEND"] = "";
            //            rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
            //            rMd["DESCRIPTOR"] = "";
            //            rMd["ANULADO"] = 0;
            //            rMd["LNA"] = "ANT";
            //            rMd["RCL"] = "";
            //            rMd["TERCERO2"] = "";
            //            rMd["CIT"] = "";
            //            rMd["MDE_VAL_MD"] = 0;
            //            rMd["MONEDA"] = "TRM";
            //            rMd["TASA"] = 0;
            //            rMd["TDC"] = "";
            //            rMd["BL"] = "";
            //            rMd["CNTR"] = "";
            //            rMd["CATCXC"] = "";
            //            rMd["GRPCXC"] = "";
            //            rMd["EXP_IMP"] = "";
            //            rMd["CIUDAD"] = "BOG";
            //            rMd["CREA_OBL"] = "N";
            //            rMd["FILE_NUM"] = "";
            //            rMd["COD_PRE"] = "";
            //            rMd["BLOQUEAR"] = 0;
            //            rMd["YEAR"] = DateTime.Now.Date.Year.ToString();

            //            DTMovd.Rows.Add(rMd);  //  agrega el registro

            //            nitem++;
            //        }

            //    }
            //}


            if (DTMovd.Rows.Count > 0)      // VERIFICA SI HAY REGISTROS DEL AT
            {

                int cont = 1;
                var TotCrd = DTMovd.Compute("SUM(MDE_VALOR)", "mde_tmvto = 'C'");
                var TotDeb = DTMovd.Compute("SUM(MDE_VALOR)", "mde_tmvto = 'D'");
                decimal TotCredito = Convert.ToDecimal(TotCrd);
                decimal TotDebito = Convert.ToDecimal(TotDeb);

                if (TotCredito == TotDebito)
                {
                    string sqlUpdateCommandDET = "";
                    string CadValores = "";

                    foreach (DataRow RgP in DTMovd.Rows)
                    {

                        sqlUpdateCommandDET = sqlUpdateCommandDET + "INSERT INTO " + NomDet + "(DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO,SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE," +
                        "IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR,ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,EXP_IMP," +
                        "CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR) VALUES";

                        CadValores = "";
                        //if (CadValores.Length > 0)
                        //{
                        //    CadValores = CadValores + ",";
                        //}

                        string wfecha = Rdfechaproceso.SelectedDate.Value.Year.ToString() + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

                        CadValores = CadValores + "('" + RgP["DOCUMENTO"].ToString().Trim() + "','" + RgP["NUMERO_CPB"].ToString().Trim() + "','" + wfecha + "','" + RgP["CEN_UTILID"].ToString().Trim() + "','" +
                        RgP["SUB_UTILID"].ToString().Trim() + "','" + RgP["CEN_COSTO"].ToString().Trim() + "','" + RgP["SUB_COSTO"].ToString().Trim() + "','" + RgP["TERCERO"].ToString().Trim() + "','" +
                        RgP["COD_CUENTA"].ToString().Trim() + "'," + RgP["MDE_BASE"].ToString().Trim() + ",'" + RgP["MDE_CONCEP"].ToString().Trim() + "','" + RgP["IND_AJUSTE"].ToString().Trim() + "','" +
                        RgP["IND_MAYOR"].ToString().Trim() + "'," + RgP["NUM_ITEM"].ToString().Trim() + ",'" + RgP["MDE_TMVTO"].ToString().Trim() + "'," + RgP["MDE_VALOR"].ToString().Trim() + ",'" +
                        RgP["MDE_DOCRE1"].ToString().Trim() + "','" + RgP["MDE_DOCRE2"].ToString().Trim() + "','" + RgP["COD_FLUJO"].ToString().Trim() + "','" + RgP["FACTVEND"].ToString().Trim() + "','" +
                        RgP["MES"].ToString().Trim() + "','" + RgP["DESCRIPTOR"].ToString().Trim() + "',0,'" + RgP["LNA"].ToString().Trim() + "','" + RgP["RCL"].ToString().Trim() + "','" +
                        RgP["TERCERO2"].ToString().Trim() + "','" + RgP["CIT"].ToString().Trim() + "'," + RgP["MDE_VAL_MD"].ToString().Trim() + ",'" + RgP["MONEDA"].ToString().Trim() + "'," +
                        RgP["TASA"].ToString().Trim() + ",'" + RgP["TDC"].ToString().Trim() + "','" + RgP["BL"].ToString().Trim() + "','" + RgP["CNTR"].ToString().Trim() + "','" + RgP["CATCXC"].ToString().Trim() + "','" +
                        RgP["GRPCXC"].ToString().Trim() + "','" + RgP["EXP_IMP"].ToString().Trim() + "','" + RgP["CIUDAD"].ToString().Trim() + "','" + RgP["CREA_OBL"].ToString().Trim() + "','" +
                        RgP["FILE_NUM"].ToString().Trim() + "','" + RgP["COD_PRE"].ToString().Trim() + "'," + RgP["BLOQUEAR"].ToString().Trim() + ",'" + RgP["YEAR"].ToString().Trim() + "') ";

                        cont++;

                        sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;
                    }


                    sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + (Convert.ToInt32(Numdoc) + 1).ToString() + "' WHERE DOCUMENTO = 'AP'";


                    SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    connection.Open();


                    using (SqlTransaction tr = connection.BeginTransaction())
                    {

                        try
                        {
                            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                            {
                                bulkCopy.DestinationTableName = NomCab;
                                bulkCopy.WriteToServer(DTMovgen);

                                string sqlUpdateCommand = sqlUpdateCommandDET;
                                SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                                Sqlcommand.Transaction = tr;
                                Sqlcommand.ExecuteNonQuery();

                                tr.Commit();
                                connection.Close();

                                tr.Dispose();

                            }
                        }

                        catch (Exception ex)
                        {
                            string error = ex.Message;
                            tr.Rollback();
                            connection.Close();
                            tr.Dispose();
                        }
                    }

                    string mensaje = "Anticipo a Proveedores contabilizados correctamente !!! " + " -- AP " + Numdoc;

                    RadNotification1.Show(mensaje);

                    Session["DtPagosdet"] = null;
                    RdDetalle.DataSource = null;
                    RdDetalle.DataBind();

                    string lafecha = Rdfechaproceso.SelectedDate.Value.Year.ToString() + "/" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Identifier = "ReportesCargo.ModContab.Rep_DctoContable" + ", ReportesCargo";
                    reportSource.Parameters.Add("Dcto", "AP");
                    reportSource.Parameters.Add("Numero", Numdoc);
                    reportSource.Parameters.Add("Fecha", lafecha);
                    reportSource.Parameters.Add("empresa", empresa);

                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;
                }
                else
                {
                    string mensaje = "Documento Descuadrado...";

                    RadNotification1.Show(mensaje);
                }

            }
        }
    }
}
