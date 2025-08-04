using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using GrupoCargo.GenaralDao;
using Telerik.Web.UI;
using GrupoCargo.GeneralEntid;
using System.Data.SqlClient;

namespace GrupoCargo.ModFact
{
    public partial class frmLiquidarFact : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        string empresa = "";
        decimal Total = 0;
        string valAdd = "";
        double sum = 0;
        string clientID;
        DataTable dt = new DataTable();
        DataTable DtFileSelcc = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            BtnGuardar.BackColor = System.Drawing.ColorTranslator.FromHtml(val);
            BtnNuevo.BackColor = System.Drawing.ColorTranslator.FromHtml(val);
            Page.Title = empresa;

            if (IsPostBack == false)
            {
                //dt.BeginLoadData();
                //dt.Columns.Add("ITEM");
                dt.Columns.Add("NUM_FILE");
                dt.Columns.Add("Kg");
                dt.Columns.Add("Kg/");
                dt.Columns.Add("M³");
                dt.Columns.Add("OPERACION");
                dt.Columns.Add("PORCENTAJE%");
                dt.Columns.Add("VALOR");
                dt.Columns.Add("LINEA");
                dt.Columns.Add("Eliminar");
                dt.Columns.Add("DESCRIP");
                dt.Columns.Add("CODIGO_CT");

                Session["DtSource"]= dt;
            }
            else
            {
                if (Session["DtSource"] != null)
                {
                    dt = (DataTable)Session["DtSource"];
                }
            }
        }

        protected void cboNUM_FAC_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            //DataSet DS = new DataSet();
            //DS = genraldat.ConsultGen("CAUGTCAB", " TOP(15) NUMERO_FAC", " NUMERO_FAC LIKE '%" + e.Text + "%' ORDER BY FECH_FAC DESC", empresa);
            //cboNUM_FAC.DataSource = DS;
            //cboNUM_FAC.DataTextField = "NUMERO_FAC";
            //cboNUM_FAC.DataValueField = "NUMERO_FAC";
            //cboNUM_FAC.DataBind();

            if (e.Text.Trim().Length > 0)
            {
                DataSet DS = new DataSet();
                DS = genraldat.Consulval("exec consulta_fact_CXP '" + e.Text + "'", empresa);
                cboNUM_FAC.DataSource = DS;
                cboNUM_FAC.DataTextField = "NOMBRE" ;
                cboNUM_FAC.DataValueField = "NUMERO_FAC";
                cboNUM_FAC.DataBind();
            }

        }

        void CargarDatos(string DescCgo, string coditem, int nitem)
        {
            if (Session["DtSource"] != null)
            {
                dt = (DataTable)Session["DtSource"];
            }

            GeneralDTO gd = new GeneralDTO();
            IList<GeneralDTO> gdtupt = new List<GeneralDTO>();
            gd.parametro = "BL_MASTER";
            gd.valor = cboProyecto.SelectedValue;
            gd.tipo = DbType.String;
            gdtupt.Add(gd);

            if (empresa == "ULS")
            {
                gd = new GeneralDTO();
                gd.parametro = "CIT";
                //gd.valor = DescCgo;
                gd.valor = coditem;
                gd.tipo = DbType.String;
                gdtupt.Add(gd);
            }
            else
            {
                string[] wcargos = DescCgo.Split('-');
                if(wcargos.Length > 1)
                {
                    gd = new GeneralDTO();
                    gd.parametro = "CIT";
                    //gd.valor = DescCgo;
                    gd.valor = wcargos[1];
                    gd.tipo = DbType.String;
                    gdtupt.Add(gd);
                }
            }

            gd = new GeneralDTO();
            gd.parametro = "empresa";
            gd.valor = empresa;
            gd.tipo = DbType.String;
            gdtupt.Add(gd);

            gd = new GeneralDTO();
            gd.parametro = "NUM_ITEM";
            gd.valor = nitem.ToString();
            gd.tipo = DbType.Int32;
            gdtupt.Add(gd);

            dt.Clear();
            dt.BeginLoadData();
            string[] WCAD = cboNUM_FAC.Text.Trim().Split('-');
            DataSet DSCAUCAB = new DataSet();
            DataTable DSCFILECAB = new DataTable();
            DSCAUCAB = genraldat.ConsultGen("CAUGTCAB ", " DOCUMENTO, NUMERO_CPB, FECH_FAC,  TASA", "(NUMERO_FAC= '" + cboNUM_FAC.SelectedValue + "') AND DOCUMENTO ='" + cboDOCUMENTO.SelectedValue + "' AND TERCERO = '" + WCAD[2].Trim() + "'", empresa);
            // DSCFILECAB = genraldat.ConsultGen("FILECAB fc inner join DETCARGAF df on fc.NUMERO = df.NUMERO", " CODIGO, GRW, MSM, CONVERT (NUMERIC(18, 2), (GRW / (SELECT SUM(GRW)TOTAL from FILECAB fc inner join DETCARGAF df on fc.NUMERO = df.NUMERO  where BL_MASTER = 'MSCUPC706236'))*100)  AS PORCENT", "BL_MASTER = '" + cboProyecto.SelectedValue + "'", empresa);
            DSCFILECAB = genraldat.ListarGeneral(gdtupt, "SP_consulfileLiquidaval", empresa);

            decimal Opera = 0;
            decimal GRWDiv = 0;
            decimal wpeso = 0;
            DataRow[] regCero;
            int ITEM = 0;


            if (DSCFILECAB.Rows.Count == 0)
            {
                wpeso = Convert.ToDecimal(DSCFILECAB.Rows[0]["GRW"]);
                if (wpeso == 0)
                    RadNotificationMensajes.Show("No hay peso y volumen relacionados en este FILE");
            }
            else
            {
                if (DSCFILECAB.Rows.Count > 0)
                {
                    regCero = DSCFILECAB.Select("GRW=0", "");
                    if (regCero.Length > 0)
                    {
                        RadNotificationMensajes.Show("Todos los FILES deben tener peso y volumen definidos");
                    }

                    else
                    {
                        foreach (DataRow row in DSCFILECAB.Rows)
                        {

                            object objempresa = (object)Activator.CreateInstance(System.Reflection.Assembly.Load("Parametros").GetType("Parametros.Empresa.Linea"));

                            string wlinea = row["CUENTA_C"].ToString().Trim();
                            string wcuenta = row["CUENTA_C"].ToString().Trim();

                            string dd = row["CODIGO"].ToString().Trim();
                            string tipo = row["CODIGO"].ToString().Trim().Substring(3, 1);

                            if (tipo == "M")
                            {
                                GRWDiv = decimal.Parse(row["GRW"].ToString().Trim()) / 1000;
                                GRWDiv = Convert.ToDecimal(string.Format("{0:F2}", GRWDiv));
                            }
                            else if (tipo == "A")
                            {
                                GRWDiv = decimal.Parse(row["GRW"].ToString().Trim()) / 6000;
                                GRWDiv = Convert.ToDecimal(string.Format("{0:F2}", GRWDiv));
                            }

                            if (GRWDiv > decimal.Parse(row["MSM"].ToString().Trim()))
                            {
                                Opera = GRWDiv;
                                var prueba = decimal.Parse(row["MSM"].ToString().Trim());
                                Opera = Convert.ToDecimal(string.Format("{0:F2}", GRWDiv));
                            }
                            else
                            {
                                Opera = decimal.Parse(row["MSM"].ToString().Trim());
                                Opera = Convert.ToDecimal(string.Format("{0:F2}", Opera));
                            }


                            ITEM += 1;
                            string val = "";
                            if (RtxtValor.Text == "")
                            {
                                RtxtValor.Text = "0";
                            }
                            val = RtxtValor.Text;
                            //decimal porcentaje = ((Decimal.Parse(row["OPERACION"].ToString().Trim())) / Total);
                            Decimal ValPorc = Decimal.Parse(val) * Decimal.Parse(row["PORCENT"].ToString().Trim()) / 100;
                            bool elim = true;
                            string[] datos = { row["CODIGO"].ToString().Trim(), row["GRW"].ToString().Trim(), GRWDiv.ToString(), row["MSM"].ToString().Trim(), Opera.ToString(), row["PORCENT"].ToString().Trim() + "%", ValPorc.ToString(), wlinea, elim.ToString(), DescCgo, coditem };
                            dt.Rows.Add(datos);
                        }

                        dt.EndLoadData();
                        dt.AcceptChanges();

                        Session["DtSource"] = dt;

                        RgvCausacion.DataSource = dt.DefaultView.AsParallel();
                        RgvCausacion.DataBind();
                    }
                }
            }
        }

        protected void cboProyecto_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            DataSet DS = new DataSet();
            //DS = genraldat.ConsultGen("FILECAB", "DISTINCT TOP(15)  BL_MASTER,DATE_CRT", " BL_MASTER LIKE '%" + e.Text + "%' AND BL_MASTER IS NOT NULL AND RTRIM(BL_MASTER) <> '' ORDER BY DATE_CRT DESC", empresa);
            DS = genraldat.ConsultGen("FILECAB", "DISTINCT TOP(15) PROYECTO, (RTRIM(PROYECTO) + '-' + RTRIM(BL_MASTER)) AS BL_MASTER", " (BL_MASTER LIKE '%" + e.Text + "%' OR PROYECTO LIKE '%" + e.Text + "%') AND BL_MASTER IS NOT NULL AND RTRIM(BL_MASTER) <> '' ORDER BY BL_MASTER DESC", empresa);
            cboProyecto.DataSource = DS;
            cboProyecto.DataTextField = "BL_MASTER";
            cboProyecto.DataValueField = "PROYECTO";
            cboProyecto.DataBind();
        }

        //protected void cboITEM_CAB_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        //{

        //    DataSet DS = new DataSet();
        //    DS = genraldat.ConsultGen("ITEM_CAB", "TOP(15) CIT, CIT+' - ' + DSC AS DESCRIP", " CIT+' - ' + DSC LIKE '%" + e.Text + "%' ", empresa);
        //    cboITEM_CAB.DataSource = DS;
        //    cboITEM_CAB.DataTextField = "DESCRIP";
        //    cboITEM_CAB.DataValueField = "CIT";
        //    cboITEM_CAB.DataBind();
        //}


        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (RgvCausaUltimo.MasterTableView.Items.Count == 0)
            {
                BtnGuardar.Visible = false;
                BtnNuevo.Visible = false;
            }
            else
            {
                BtnGuardar.Visible = true;
                BtnNuevo.Visible = true;
            }
        }



        protected void  BtnGuardar_Click(object sender, EventArgs e)
        {

            //if (RtxtValor.Value != 0)
            //{
            if (Rdbpesos.Checked == true || Rdbdolares.Checked == true)
            {
                string values = "";
                string svalues = "";
                string sep = "";
                string Pesos = "0";
                string Dolares = "0";


                if (RgvCausaUltimo.Items.Count > 0)
                {

                    int wnumitem = 1;

                    string wfecha = DateTime.Now.Date.Year.ToString() + DateTime.Now.Date.Month.ToString().PadLeft(2, '0') + DateTime.Now.Date.Day.ToString().PadLeft(2, '0');

                    string[] WCAD = cboNUM_FAC.Text.Trim().Split('-');

                    foreach (GridDataItem item in RgvCausaUltimo.Items)
                    {
                        //CheckBox chkelimina = (CheckBox)item["Eliminar"].Controls[1];
                        string wlinea = "OVS";
                        string NUM_FILE = item["NUM_FILE"].Text;

                        if (item["LINEA"].Text != null)
                        {
                            wlinea = item["LINEA"].Text.Trim();
                        }

                        //string CODIGO = item["CODIGO"].Text;
                        string VALOR = (item["Templateval"].FindControl("RtxtVALOR") as RadNumericTextBox).Text;// item["VALOR"].Text;

                        var septextgasto = item["GASTOS"].Text.Split('-');
                        var codTarifa = item["CODIGO_CT"].Text.Trim();
                        string txtCargo = septextgasto[1].Trim().ToString();
                        string GASTOS = septextgasto[0].Trim().ToString();
                        //string ga = item["VALOR"].Text;
                        //item["ITEM"].Text;

                        if (Rdbdolares.Checked == true)
                        {
                            Dolares = VALOR;
                        }
                        else if (Rdbpesos.Checked == true)
                        {
                            Pesos = VALOR;
                        }

                        values = "(" + "'" + cboDOCUMENTO.SelectedValue.Trim() + "',(SELECT NUMERO_CPB FROM CAUGTCAB WHERE TERCERO='" + WCAD[2].Trim() + "' AND NUMERO_FAC='" + cboNUM_FAC.SelectedValue.Trim() + "'),'" + wfecha + "','" + GASTOS + "'," + "''" + ",'" + wlinea + "','" + Pesos + "','" + wnumitem + "','N'," + "'','','','','','N','0','','0','" + Dolares + "','0','" + NUM_FILE + "'," + "'0','0','','','','','0','0','','"+ codTarifa + "','"+ txtCargo + "','','','0','N','0','0')";
                        svalues += sep + values;
                        sep = ",";
                        wnumitem++;
                    }
                    //svalues += "(" values;
                }

                string mensaje = genraldat.InsertarDatos("DOCUMENTO, NUMERO_CPB, FECH_FAC,CIT, RCL, LNA, VALOR, NUM_ITEM, IVA, CEN_COSTO,CUENTA_I, CUENTA_R, CUENTA_P, CEN_COST,RTE_FTE, PORCENTA, A_NULAR,SUB_COSTO,VALOR_USD,TASA, FILE_NUM,CONT_20,CONT_40, CUENTA_C_S, CUENTA_IC, CUENTA_R_S, TERCERO2,VR_BASE,PORC_B,RET_NAT, C_COSTO, DESCRIP, CIUDAD_DES, FACTURA2,IVA2, RET_CRE, COD_PRE, BLOQUEAR", svalues, "CAUGTDET", "", "", "", "", empresa, "");

                if (string.IsNullOrEmpty(mensaje))
                {
                    string mens = "Los Datos Fueron Cargados Correctamente";
                    RadNotificationMensajes.Title = "Ok";
                    RadNotificationMensajes.ContentIcon = "ok";
                    RadNotificationMensajes.Text = mens;
                    RadNotificationMensajes.Show();
                    cboDOCUMENTO.Items.Clear();
                    cboDOCUMENTO.SelectedValue = "";
                    cboNUM_FAC.SelectedValue = "";
                    cboNUM_FAC.Text = "";
                    //cboITEM_CAB.Text = "";
                    //cboITEM_CAB.SelectedValue = "";
                    cboProyecto.Text = "";
                    cboProyecto.SelectedValue = "";
                    RtxtValor.Value = 0;
                    Rdbdolares.Checked = false;
                    Rdbpesos.Checked = false;
                    RgvCausaUltimo.DataSource = null;
                    DataTable dt = new DataTable();
                    dt.BeginLoadData();
                    //dt.Columns.Add("ITEM");
                    dt.Columns.Add("NUM_FILE");
                    dt.Columns.Add("Kg");
                    dt.Columns.Add("Kg/");
                    dt.Columns.Add("M³");
                    dt.Columns.Add("OPERACION");
                    dt.Columns.Add("PORCENTAJE%");
                    dt.Columns.Add("VALOR");

                    RgvCausaUltimo.DataSource = dt;
                    RgvCausaUltimo.DataBind();

                    Session["DataSource"] = null;
                    //Session["DtSource"] = null;
                }
                else
                {

                    RadNotificationMensajes.Title = "Error Aplicacion";
                    RadNotificationMensajes.ContentIcon = "warning";
                    RadNotificationMensajes.Text = mensaje;
                    RadNotificationMensajes.Show();
                }
            }

            else
            {
                RadNotificationMensajes.Title = "Error Datos";
                RadNotificationMensajes.ContentIcon = "warning";
                RadNotificationMensajes.Text = "Debe seleccionar el tipo de Moneda Pesos O Dólares";
                RadNotificationMensajes.Show();
            }

    }

        protected void cboNUM_FAC_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboNUM_FAC.SelectedValue != null && cboNUM_FAC.SelectedValue != "")
            {
                string[] WCAD = cboNUM_FAC.Text.Trim().Split('-');
                DataSet DS = new DataSet();
                DS = genraldat.ConsultGen("DOCUMENT dco inner join CAUGTCAB cau  on cau.DOCUMENTO = dco.DOCUMENTO", "dco.DOCUMENTO, dco.DOCUMENTO +' - '+dco.DOC_DESCRI as DESCRIP", "NUMERO_FAC = '" + cboNUM_FAC.SelectedValue.Trim() + "' AND dco.DOCUMENTO LIKE 'P%' AND cau.TERCERO = '" + WCAD[2].Trim() + "' ORDER BY dco.DOCUMENTO ", empresa);
                cboDOCUMENTO.DataSource = DS;
                cboDOCUMENTO.DataTextField = "DESCRIP";
                cboDOCUMENTO.DataValueField = "DOCUMENTO";
                cboDOCUMENTO.DataBind();

                DtFileSelcc.Clear();
                grvItemsFile.DataSource = null;
                grvItemsFile.DataBind();
                Session["DtFileSelcc"] = null;
            }
        }

        //protected void RdbMedidakg_CheckedChanged(object sender, EventArgs e)
        //{
        //    CargarDatos();
        //}

        //protected void RdbMedicaMtr_CheckedChanged(object sender, EventArgs e)
        //{
        //    CargarDatos();
        //}

        protected void cboProyecto_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboProyecto.SelectedValue != "" && cboProyecto.SelectedValue != null)
            {
                string comando = "";
                int cuenta = 1;
                if (Session["DtFileSelcc"] != null)
                {
                    DtFileSelcc = (DataTable)Session["DtFileSelcc"];
                    foreach (DataRow rw in DtFileSelcc.Rows)
                    {
                        cuenta = Convert.ToInt32(rw["NUM_ITEM"]);
                    }
                    cuenta++;
                }
                else
                {
                    comando = "SELECT F.CODIGO, D.CGO, RTRIM(D.CGO)+'-'+RTRIM(D.DESCRIP) AS DESCRIP, D.COST_PRP, D.VENT_PRP, 0 CHK, 0 NUM_ITEM, MONEDA, RATE_PER AS CODIGO_CT FROM FILECAB F, FILEDET D WHERE F.CODIGO='' AND F.NUMERO=D.NUMERO AND D.ACEPTADO='S' ORDER BY D.CGO, D.DESCRIP";
                    DtFileSelcc = GetData(comando);
                }

                string proyecto = cboProyecto.SelectedValue.Trim();
                Session["DataSource"] = null;
                RgvCausaUltimo.DataSource = null;

                comando = "SELECT F.CODIGO, D.CGO, RTRIM(D.CGO)+'-'+RTRIM(D.DESCRIP) AS DESCRIP, D.COST_PRP, D.VENT_PRP, 0 CHK, NUM_ITEM, MONEDA, RATE_PER AS CODIGO_CT FROM FILECAB F, FILEDET D WHERE (F.CODIGO='" + proyecto + "' OR PROYECTO='" + proyecto + "') AND F.NUMERO=D.NUMERO AND D.ACEPTADO='S' ORDER BY D.CGO, D.DESCRIP";
                DataTable dtconsulta = new DataTable();
                dtconsulta = GetData(comando);
                if (dtconsulta.Rows.Count > 0)
                {

                    grvItemsFile.DataSource = dtconsulta;
                    grvItemsFile.DataBind();
                    Session["DtFileSelcc"] = dtconsulta;
                }
                else
                {
                    RadNotificationMensajes.Show("El file no tiene cargos aceptados, por favor verifique");
                }
            //CargarDatos();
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

        protected void BtnNuevo_Click(object sender, EventArgs e)
        {

            Response.Redirect("~/ModFact/frmLiquidarFact.aspx?EMPRESA=" + empresa);

        }

        protected void chkquitar_CheckedChanged(object sender, EventArgs e)
        {

            CargarDatoschkelim();
        }

        void CargarDatoschkelim()
        {

            if (Session["DtSource"] != null)
            {
                dt = (DataTable)Session["DtSource"];
                RgvCausacion.DataSource = dt;
            }

            GeneralDTO gd = new GeneralDTO();
            IList<GeneralDTO> gdtupt = new List<GeneralDTO>();
            gd.parametro = "BL_MASTER";
            gd.valor = cboProyecto.SelectedValue;
            gd.tipo = DbType.String;
            gdtupt.Add(gd);

            decimal Opera = 0;
            decimal GRWDiv = 0;

            int ITEM = 0;

            dt.Clear();
            dt.BeginLoadData();

            foreach (GridDataItem row in RgvCausacion.Items)
            {
                CheckBox chkelimina = (CheckBox)row["Eliminar"].Controls[1];
                if (chkelimina.Checked)
                {
                    Total += ((Decimal.Parse(row["OPERACION"].Text.Trim())));
                }
            }
            if (Total > 0)
            {
                foreach (GridDataItem row in RgvCausacion.Items)
                {
                    CheckBox chkelimina = (CheckBox)row["Eliminar"].Controls[1];

                    string wlinea = row["LINEA"].Text.Trim();

                    string dd = row["NUM_FILE"].Text.Trim();
                    string tipo = row["NUM_FILE"].Text.Trim().Substring(3, 1);

                    if (tipo == "M")
                    {
                        GRWDiv = decimal.Parse(row["Kg"].Text.Trim()) / 1000;
                    }
                    else if (tipo == "A")
                    {
                        GRWDiv = decimal.Parse(row["Kg"].Text.Trim()) / 6000;
                    }

                    if (GRWDiv > decimal.Parse(row["M³"].Text.Trim()))
                    {
                        Opera = GRWDiv;
                    }
                    else
                    {
                        Opera = decimal.Parse(row["M³"].Text.Trim());
                    }


                    ITEM += 1;
                    string val = RtxtValor.Text;
                    decimal porcentaje = ((Decimal.Parse(row["OPERACION"].Text.Trim())) / Total) * 100;
                    // Decimal ValPorc = Decimal.Parse(val) * Decimal.Parse(row["PORCENT"].ToString().Trim()) / 100;
                    Decimal ValPorc = Decimal.Parse(val) * porcentaje / 100;

                    if (chkelimina.Checked)
                    {
                        //string[] datos = { row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), GRWDiv.ToString(), row["M³"].Text.Trim(), Opera.ToString(), porcentaje.ToString() + "%", ValPorc.ToString(), wlinea, chkelimina.Checked.ToString() };
                        string[] datos = { row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), GRWDiv.ToString(), row["M³"].Text.Trim(), Opera.ToString(), porcentaje.ToString() + "%", ValPorc.ToString(), row["LINEA"].Text.Trim(), chkelimina.Checked.ToString(), row["DESCRIP"].Text.Trim(), row["CODIGO_CT"].Text.Trim() };
                        dt.Rows.Add(datos);
                    }
                    else
                    {
                        string[] datos = { row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), GRWDiv.ToString(), row["M³"].Text.Trim(), Opera.ToString(), "0" + "%", "0", wlinea, chkelimina.Checked.ToString() };
                        dt.Rows.Add(datos);
                    }
                }
                dt.EndLoadData();
                dt.AcceptChanges();

                Session["DtSource"] = dt;

                RgvCausacion.DataSource = dt.DefaultView.AsParallel();
                RgvCausacion.DataBind();
            }
            else
            {
                RadNotificationMensajes.Show("Tddos los FILES deben tener peso y volumen definidos.  Por favor verifique !");
            }

        }


        protected void RgvCausaUltimo_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            DataTable myDataTable;
            if (Session["DataSource"] != null)
            {
                myDataTable = (DataTable)Session["DataSource"];
               
                RgvCausaUltimo.DataSource = myDataTable;
               
            }
            if (Session["DtSource"] != null)
            {
                dt = (DataTable)Session["DtSource"];
                RgvCausacion.DataSource = dt;
            }
            //else
            //{
            //myDataTable = new DataTable();
            //myDataTable = RgvCausaUltimo.MasterTableView.Items();
            //Session["DataSource"] = myDataTable;
            //RgvCausaUltimo.DataSource = myDataTable;
            //}


            if (valAdd == "1")
                {

                    DataTable wdt = new DataTable();
                    wdt.BeginLoadData();
                    wdt.Columns.Add("ITEM");
                    wdt.Columns.Add("NUM_FILE");
                    wdt.Columns.Add("Kg");
                    wdt.Columns.Add("Kg/");
                    wdt.Columns.Add("M³");
                    wdt.Columns.Add("OPERACION");
                    wdt.Columns.Add("PORCENTAJE%");
                    wdt.Columns.Add("VALOR");
                    wdt.Columns.Add("GASTOS");
                    wdt.Columns.Add("LINEA");
                    wdt.Columns.Add("CODIGO_CT");


                int ITEM = 0;
                    string wcodcgo = hfCIT.Value;
                    foreach (GridDataItem row in RgvCausaUltimo.Items)
                    {
                        ITEM += 1;
                        string[] datos = { ITEM.ToString() , row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), row["Kg/"].Text.Trim(), row["M³"].Text.Trim(), row["OPERACION"].Text.Trim(), row["PORCENTAJE%"].Text.Trim(), (row["Templateval"].FindControl("RtxtVALOR") as RadNumericTextBox).Text, row["GASTOS"].Text, row["LINEA"].Text.Trim(), row["CODIGO_CT"].Text.Trim() };
                        wdt.Rows.Add(datos);
                    }

                    foreach (GridDataItem row in RgvCausacion.Items)
                    {
                        ITEM += 1;
                        
                        CheckBox chkelimina = (CheckBox)row["Eliminar"].Controls[1];
                        if (chkelimina.Checked)
                        {

                        //string[] datos = { ITEM.ToString(), row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), row["Kg/"].Text.Trim(), row["M³"].Text.Trim(), row["OPERACION"].Text.Trim(), row["PORCENTAJE%"].Text.Trim(), row["VALOR"].Text, cboITEM_CAB.Text, row["LINEA"].Text.Trim() };
                            string[] datos = { ITEM.ToString(), row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), row["Kg/"].Text.Trim(), row["M³"].Text.Trim(), row["OPERACION"].Text.Trim(), row["PORCENTAJE%"].Text.Trim(), row["VALOR"].Text, row["DESCRIP"].Text.Trim(), row["LINEA"].Text.Trim(), row["CODIGO_CT"].Text.Trim() };
                            wdt.Rows.Add(datos);
                        }
                    }

                    wdt.EndLoadData();
                    wdt.AcceptChanges();
                    RgvCausaUltimo.DataSource = wdt;
                }

            //RgvCausaUltimo.DataSource = myDataTable;
        }

        protected void RgvCausaUltimo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {
                GridDataItem dataItem = (GridDataItem)e.Item;
                sum += double.Parse((dataItem["Templateval"].FindControl("RtxtVALOR") as RadNumericTextBox).Text);

            }
            else if (e.Item is GridFooterItem)
            {
                GridFooterItem footer = (GridFooterItem)e.Item;
                (footer["Templateval"].FindControl("Rtxtfooter") as RadNumericTextBox).Text = sum.ToString();
                clientID = (footer["Templateval"].FindControl("Rtxtfooter") as RadNumericTextBox).ClientID;
            }
        }

        protected void RgvCausaUltimo_DeleteCommand(object sender, GridCommandEventArgs e)
        {
            string ID = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["ITEM"].ToString();
            //GridDataItem table = (GridDataItem)Session["DataSource"];
           
            DataTable wdt = new DataTable();
            wdt.BeginLoadData();
            //wdt.Columns.Add("ITEM");
            wdt.Columns.Add("NUM_FILE");
            wdt.Columns.Add("Kg");
            wdt.Columns.Add("Kg/");
            wdt.Columns.Add("M³");
            wdt.Columns.Add("OPERACION");
            wdt.Columns.Add("PORCENTAJE%");
            wdt.Columns.Add("VALOR");
            wdt.Columns.Add("GASTOS");
            wdt.Columns.Add("LINEA");
            wdt.Columns.Add("CODIGO_CT");

            wdt.PrimaryKey = new DataColumn[] { wdt.Columns["ITEM"] };

            int ITEM = 0;
            string wcodcgo = hfCIT.Value;

            foreach (GridDataItem row in RgvCausaUltimo.Items)
            {
                ITEM += 1;
                //string[] datos = { ITEM.ToString(), row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), row["Kg/"].Text.Trim(), row["M³"].Text.Trim(), row["OPERACION"].Text.Trim(), row["PORCENTAJE%"].Text.Trim(), (row["Templateval"].FindControl("RtxtVALOR") as RadNumericTextBox).Text, cboITEM_CAB.Text, row["LINEA"].Text.Trim() };
                string[] datos = { ITEM.ToString(), row["NUM_FILE"].Text.Trim(), row["Kg"].Text.Trim(), row["Kg/"].Text.Trim(), row["M³"].Text.Trim(), row["OPERACION"].Text.Trim(), row["PORCENTAJE%"].Text.Trim(), (row["Templateval"].FindControl("RtxtVALOR") as RadNumericTextBox).Text, wcodcgo, row["LINEA"].Text.Trim(), row["CODIGO_CT"].Text.Trim() };
                dt.Rows.Add(datos);
            }

            if (dt.Rows.Find(ID) != null)
            {
                wdt.Rows.Find(ID).Delete();
                wdt.EndLoadData();
                wdt.AcceptChanges();
                Session["DataSource"] = wdt;
            }

            //dt.EndLoadData();
            //dt.AcceptChanges();
            //RgvCausaUltimo.DataSource = dt;

        }
        protected void IBtnAgregaInfo_Click(object sender, ImageClickEventArgs e)
        {
            RtxtValor.Value = 0;
            valAdd = "1";
            RgvCausaUltimo.Rebind();
        }


       //protected void RtxtValor_TextChanged(object sender, EventArgs e)
       // {
       //     string ww = "";
       //     CargarDatos(ww);
       // }

        protected void cbolinea_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Session["DtSource"] != null)
            {
                dt = (DataTable)Session["DtSource"];
            }
            RadComboBox cbo = (RadComboBox)sender;
            GridDataItem item = (GridDataItem)cbo.NamingContainer;
            string wfile = item["NUM_FILE"].Text.Trim();
            DataRow[] dr = dt.Select("NUM_FILE='" + wfile + "'", "");
            if(dr.Length > 0)
            {
                dr[0]["LINEA"] = e.Value;
            }
            Session["DtSource"] = dt;
        }

        protected void RgvCausacion_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["DtSource"] != null)
            {
                dt = (DataTable)Session["DtSource"];
                RgvCausacion.DataSource = dt;
            }
        }

        //protected void cboITEM_CAB_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    if (cboITEM_CAB.SelectedValue != null && cboITEM_CAB.SelectedValue != "")
        //    {
        //        if (cboProyecto.SelectedValue != null && cboProyecto.SelectedValue != "")
        //        {

        //                Session["DataSource"] = null;
        //                RgvCausaUltimo.DataSource = null;
        //                Rdbpesos.Checked = false;
        //                Rdbpesos.DataBind();
        //                CargarDatos();
        //        }
        //    }
        //}

        protected void SelAdOpc_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;
            GridView grid = ((GridView)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer);
            System.Web.UI.WebControls.TextBox wcgo = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCODIGO_CT");
            System.Web.UI.WebControls.TextBox wcodigo = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCODIGO");
            System.Web.UI.WebControls.TextBox wNombreCgo = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNOMBRE");


            string Nitem = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_ITEM"]);

            if (Session["DtFileSelcc"] != null)
                DtFileSelcc = (DataTable)Session["DtFileSelcc"];

            if (chk.Checked)
            {
                DataRow[] RG = DtFileSelcc.Select("NUM_ITEM=" + Nitem.ToString() , "");
                RG[0]["CHK"] = 1;
                Session["DtFileSelcc"] = DtFileSelcc;
                //hfCIT.Value = wcgo.Text.Trim();
                hfCIT.Value = wNombreCgo.Text.Trim();
                CargarDatos(wNombreCgo.Text.Trim(), wcgo.Text.Trim(), Convert.ToInt32(Nitem));
            }

        }

        protected void grvItemsFile_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                DataRow[] Dr;

                //ActualizaGrillaFCL(0);

                if (Session["DtFileSelcc"] != null)
                { 
                    DtFileSelcc = (DataTable)Session["DtFileSelcc"];

                switch (e.CommandName)
                    {

                        //case "Eliminar":

                        //    index = Convert.ToInt32(e.CommandArgument);
                        //    GridViewRow itemD = grvItemsFile.Rows[index];

                        //    KeyValor = grvItemsFile.DataKeys[index].Value.ToString().Trim();
                        //    campos = string.Empty;
                        //    value = string.Empty;

                        //    Dr = DtFileSelcc.Select("NUMERO_CT='" + KeyValor + "'");
                        //    if (Dr.Length > 0)
                        //    {

                        //        Dr[0].Delete();         // Solo marca el registro como eliminado
                        //        Dr[0].AcceptChanges();

                        //        Session["DtFileSelcc"] = DtFileSelcc;
                        //        grvItemsFile.DataSource = DtFileSelcc;
                        //        grvItemsFile.DataBind();
                        //    }

                        //    break;
                        case "Seleccionar":

                            int indice = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemA = grvItemsFile.Rows[indice];
                            TextBox wcodigo = (TextBox)itemA.FindControl("txtCODIGO");
                            TextBox wcgo = (TextBox)itemA.FindControl("txtCODIGO_CT");

                            campos = string.Empty;
                            value = string.Empty;

                            if (wcgo.Text.Substring(0,2) == "GT")
                            {
                                DataTable DtCargosF = new DataTable();
                                DtCargosF = GetData("EXEC Sp_Busca_ALLIN_desglosado '" + wcodigo.Text.Trim() + "'");
                                if(DtCargosF.Rows.Count > 0)
                                {
                                    decimal total = Convert.ToDecimal(DtCargosF.Compute("SUM(VALOR)", ""));
                                    txtTotal.Text = total.ToString("0.00");
                                    grvCargosT.DataSource = DtCargosF;
                                    grvCargosT.DataBind();
                                    //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "mdCargos", "$('#mdCargos').modal({backdrop: 'static', keyboard: false});", true);
                                    string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                                }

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

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            //string scrptbatch = @"function closeRadWindow() {
            //        var radwindow = $find('<%=RadAdicionFCL.ClientID %>');
            //        radwindow.close();
            //        }";
            //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "closeRadWindow()", scrptbatch, true);

            string script = "function f(){closeWin(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

            
        }
    }
}
