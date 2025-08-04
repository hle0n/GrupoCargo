using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Collections;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System.Collections.Specialized;
using Telerik.Web.UI.PersistenceFramework;
using System.Drawing;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO; //pruebacambio2


namespace GrupoCargo.UserControl
{
    [Serializable()]
    public partial class GeneralGrid : System.Web.UI.UserControl
    {
        FormulaDTO StrformDTO = new FormulaDTO();
        GeneralDAO genraldat = new GeneralDAO();
        string nametablas, vlreglog, vlreglogtipdo, nametil, namellave, idgeneral, idcodigo, id, llcabe, llav, ngrid, vali, vcampo, vtabla, vfili, relgri, namequi, gactu, cct, Campxd, cmdef, vdef, Tipdoc, cmdefcab, vdefcab, Campxdcab, NombreR, campform, formu, resul, fproces, rsltdet, campformljs, gridjs, vgridjs, separjs, vnew, vconew, sig, totaliz, copygr, CampNov;
        string tabba = "";
        string empresa, valuecolor;
        bool valform = false;
        string septabba = "";
        String[] Auto;
        String[] llaves;
        //RadGrid gvgeneral ;
        DataTable datadt = new DataTable();
        DataTable dtvalgid = new DataTable();
        bool email = false;
        bool adjuntar = false;
        string filtcod = "";
        string CarArch = "";
        string GuardYNu = "";
        bool impri = false;
        bool enabgrid = false;
        string stik;
        DataTable dtgid = new DataTable();
        RadGrid grd;
        string separ = "";
        int contqc;
        int contpagevie = 0;
        ContentPlaceHolder cont = new ContentPlaceHolder();
        bool lp, rqs;
        bool mod;
        int RgDelete;
        static string tablaFech;
        AjaxSetting nAjaxSetting = new AjaxSetting();
        //bool guardar_caus = false;


        IList<GridDTO> listarEstructg = new List<GridDTO>();
        IList<FormulaDTO> listformul = new List<FormulaDTO>();
        IList<LogRegisTranDTO> Regis_Tran = new List<LogRegisTranDTO>();

        int ConAut;
        string valoreqs, campoeqs;


        public GeneralDAO GetgeneralDAO()
        {
            return genraldat;
        }

        public bool ModeNew
        {
            get { return mod; }
            set { mod = value; }
        }
        public int contq
        {
            get { return contqc; }
            set { contqc = value; }
        }
        public string CampXDefect
        {
            get { return Campxd; }
            set { Campxd = value; }
        }

        public string CampXDefectcab
        {
            get { return Campxdcab; }
            set { Campxdcab = value; }
        }

        public string CampNovisible
        {
            get { return CampNov; }
            set { CampNov = value; }
        }

        public string Empresa
        {
            get { return empresa; }
            set { empresa = value; }
        }

        public string TablaFech
        {
            get { return tablaFech; }
            set { tablaFech = value; }
        }

        public string FiltCod
        {
            get { return filtcod; }
            set { filtcod = value; }
        }

        public string NombreReport
        {
            get { return NombreR; }
            set { NombreR = value; }
        }


        public string valorllavesreglog
        {
            get { return vlreglog; }
            set { vlreglog = value; }
        }

        public string valorllavesreglogtipodoc
        {
            get { return vlreglogtipdo; }
            set { vlreglogtipdo = value; }
        }


        public string FechaProceso
        {
            get { return fproces; }
            set { fproces = value; }
        }

        public ContentPlaceHolder contr
        {
            get { return cont; }
            set { cont = value; }
        }

        public string Equivalenciacab
        {
            get { return namequi; }
            set { namequi = value; }
        }
        public bool limpiar
        {
            get { return lp; }
            set { lp = value; }
        }

        private bool NotRequested
        {
            get { return rqs; }
            set { rqs = value; }
        }

        public string IdGen
        {
            get { return idgeneral; }
            set { idgeneral = value; }
        }

        public IList<GridDTO> listarEstruct
        {
            get { return listarEstructg; }
            set { listarEstructg = value; }
        }

        public IList<FormulaDTO> listFormula
        {
            get { return listformul; }
            set { listformul = value; }
        }

        public string CodigosGen
        {
            get { return idcodigo; }
            set { idcodigo = value; }
        }

        public string Ntablas
        {
            get { return nametablas; }
            set { nametablas = value; }
        }


        public bool enablegrid
        {
            get { return enabgrid; }
            set { enabgrid = value; }
        }

        public string Ntitulos
        {
            get { return nametil; }
            set { nametil = value; }
        }


        public string llave
        {
            get { return namellave; }
            set { namellave = value; }
        }

        public bool Imprirmir
        {
            get { return impri; }
            set { impri = value; }
        }

        public bool EnviaEmail
        {
            get { return email; }
            set { email = value; }
        }
        public bool Adjuntar
        {
            get { return adjuntar; }
            set { adjuntar = value; }
        }

        public string CargaArchivo
        {
            get { return CarArch; }
            set { CarArch = value; }
        }

        public string GuardarYNuevo
        {
            get { return GuardYNu; }
            set { GuardYNu = value; }
        }

        public string Filtcod
        {
            get { return filtcod; }
            set { filtcod = value; }
        }

        public string Separ
        {
            get { return separ; }
            set { separ = value; }
        }

        public int Contpagevie
        {
            get { return contpagevie; }
            set { contpagevie = value; }
        }
        public string relagrid
        {
            get { return llcabe; }
            set { llcabe = value; }
        }

        public string CMPrelagrid
        {
            get { return relgri; }
            set { relgri = value; }
        }

        public string idCabeza
        {
            get { return id; }
            set { id = value; }
        }


        public string llaveCabeza
        {
            get { return llav; }
            set { llav = value; }
        }

        public string Ngrillas
        {
            get { return ngrid; }
            set { ngrid = value; }
        }


        public AjaxSetting AjaxSetting2
        {
            get { return nAjaxSetting; }
            set { nAjaxSetting = value; }
        }


        public string strvaluesI
        {
            get { return vali; }
            set { vali = value; }
        }

        public string campos
        {
            get { return vcampo; }
            set { vcampo = value; }
        }


        public string ntabla
        {
            get { return vtabla; }
            set { vtabla = value; }
        }


        public string filtroI
        {
            get { return vfili; }
            set { vfili = value; }
        }

        public string copygrilla
        {
            get { return copygr; }
            set { copygr = value; }
        }

        private DataTable dtg
        {
            get { return dtgid; }
            set { dtgid = value; }
        }

        public DataTable dtItemplate
        {
            get { return dtgid; }
            set { dtgid = value; }
        }
        public DataTable dtTvalgrid
        {
            get { return dtvalgid; }
            set { dtvalgid = value; }
        }

        public RadGrid RadgvGeneralGrid
        {
            get { return grd; }
            set { grd = value; }
        }


        public RadGrid RadgvGeneralGridItemplate
        {
            get { return grd; }
            set { grd = value; }
        }


        private int RBorra
        {
            get { return RgDelete; }
            set { RgDelete = value; }
        }


        private string campodefe
        {
            get { return cmdef; }
            set { cmdef = value; }
        }



        private string valxdefe
        {
            get { return vdef; }
            set { vdef = value; }
        }


        private string campodefecab
        {
            get { return cmdefcab; }
            set { cmdefcab = value; }
        }

        private string campforml
        {
            get { return campformljs; }
            set { campformljs = value; }
        }


        private string valxdefecab
        {
            get { return vdefcab; }
            set { vdefcab = value; }
        }


        public string TipoDocument
        {
            get { return Tipdoc; }
            set { Tipdoc = value; }
        }
        public string Ttabb
        {
            get { return tabba; }
            set { tabba = value; }
        }

        public string septabb
        {
            get { return septabba; }
            set { septabba = value; }
        }


        public string campoformula
        {
            get { return campform; }
            set { campform = value; }
        }
        public string formula
        {
            get { return formu; }
            set { formu = value; }
        }

        public string resulta
        {
            get { return resul; }
            set { resul = value; }
        }


        public string resultdet
        {
            get { return rsltdet; }
            set { rsltdet = value; }
        }


        public string Stiker
        {
            get { return stik; }
            set { stik = value; }
        }


        public string grillajsbath
        {
            get { return gridjs; }
            set { gridjs = value; }
        }

        public string varjsbath
        {
            get { return vgridjs; }
            set { vgridjs = value; }
        }

        public string varvalnew
        {
            get { return vnew; }
            set { vnew = value; }
        }


        public string separgridjs
        {
            get { return separjs; }
            set { separjs = value; }
        }

        public string signoII
        {
            get { return sig; }
            set { sig = value; }
        }

        public string vcondivalnew
        {
            get { return vconew; }
            set { vconew = value; }
        }

        public string totalizar
        {
            get { return totaliz; }
            set { totaliz = value; }
        }

        public bool validaformulagrid
        {
            get { return valform; }
            set { valform = value; }
        }

        public static class Globales
        {
            public static DataTable dtglobal1;
            public static DataTable dtglobal2;
            public static string empresaglobal;
            public static int ItenIndexCbo;
            public static IList<CboposbakAjaxSettingDTO> listaCboposbakAjaxSetting;
            public static DataSet DScaposvalidados;
            public static RadGrid GridActual;
            public static void Inicializar()
            {
                dtglobal1 = new DataTable();
                dtglobal2 = new DataTable();
                RadAjaxManager managerpage = new RadAjaxManager();
                listaCboposbakAjaxSetting = new List<CboposbakAjaxSettingDTO>();
                DScaposvalidados = new DataSet();
                ItenIndexCbo = -1;
                GridActual = new RadGrid();
                empresaglobal = "";
            }


        }

        public String[] CampoAutoincrental
        {
            get { return Auto; }
            set { Auto = value; }
        }

        public int contcrement
        {
            get { return ConAut; }
            set { ConAut = value; }
        }

        public string GridActual
        {
            get { return gactu; }
            set { gactu = value; }
        }

        public string Camposdtremplazo
        {
            get { return cct; }
            set { cct = value; }
        }


        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Persona"] == null)
            {
                Response.Redirect("~/Iniciar.aspx");
                return;
            }
            else
            {
                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                object objgenerales = (object)Activator.CreateInstance(System.Reflection.Assembly.Load("Parametros").GetType("Parametros.Generales.IMPUESTO"));
                string Iva = objgenerales.GetType().GetProperty("XPIVA").GetValue(objgenerales, null).ToString();
                string reteica = objgenerales.GetType().GetProperty("XPRETEICA" + persona.cod_ciudad).GetValue(objgenerales, null).ToString();
            }

            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            Globales.empresaglobal = empresa;
            valuecolor = ConfigurationManager.AppSettings[empresa];
            var valskin = ConfigurationManager.AppSettings[empresa + "Menu"];


            string skin = "Default";
            if (valskin != null)
            {
                skin = ConfigurationManager.AppSettings[empresa + "Menu"];
            }
            RadTabStrip1.Skin = skin;
            cbocopiargrid.Skin = skin;

            var pls = Request.Equals(BtnGuardar);
            var prueba = Request.Form["__EVENTTARGET"];
            var prueb2a = Request.Form["__VIEWSTATE"];
            if (Request.Form["__EVENTTARGET"] == "BtnGuardar")
            {

                //llamamos el metodo que queremos ejecutar, en este caso el evento onclick del boton Button2
                BtnGuardar_Click(this, new EventArgs());

            }



            if (CargaArchivo != "")
            {
                RadAsyncUpadjun.Visible = true;
            }

            if (GuardarYNuevo != "")
            {
                BtnGuardar.Visible = false;
                Btnuevo.Visible = false;
            }

            BtnEmail.Visible = EnviaEmail;
            BtnAdjuntar.Visible = Adjuntar;
            BtnReporte.Visible = Imprirmir;
            Globales.listaCboposbakAjaxSetting = new List<CboposbakAjaxSettingDTO>();
            contcrement = 1;
            varjsbath = " var ";
            varvalnew = " var ";
            separgridjs = "";
            if (Session["GridActual"] != null)
            {
                Globales.GridActual = (RadGrid)Session["GridActual"];
            }
            if (IsPostBack)
            {
                //llenarDatatable();
                AddControls();

            }
            else
            {
                NotRequested = true;

            }




        }

        public DataTable dt
        {
            get
            {
                return datadt;
            }
        }


        public void AddTabla(string Ntabla, string Llaves)
        {
            //var llaves= nametablas.Split(',');
            dt.Columns.Add(Ntabla);
            DataRow row = dt.NewRow();
            row[Ntabla] = Llaves;
            dt.Rows.Add(row);

        }


        public void Redbim()
        {
            Control vlLabelPrueba = BuscarControl(this, RadMultiPage1, "RadMultiPage1");
        }


        private Control BuscarControl(Control pForm, Control pControlPadre, string pControlNombre)
        {
            Control resultado = new Control();
            //Recorremos los controles que hayan dentro del control padre
            foreach (Control subControl in pControlPadre.Controls)
            {
                resultado = BuscarControl(this, subControl, pControlNombre);
                if (subControl.GetType().ToString().Equals("Telerik.Web.UI.RadPageView"))
                {
                    RadPageView rpv = new RadPageView();
                    rpv = (RadPageView)subControl.NamingContainer;
                    RadGrid radgrid = (RadGrid)subControl;
                    radgrid.DataSource = new string[] { };
                    radgrid.DataBind();
                    //Session["idCabeza"] = null;
                }
            }
            return resultado;
        }


        internal void LoadCodigo(String Codigos)
        {
            CodigosGen = Codigos;

        }

        public void AddControls()
        {
            var prueba = Session["CargarGrilla"];
            if (!string.IsNullOrEmpty(CodigosGen))
            {

                RadTabStrip1.Tabs.Clear();
                RadMultiPage1.PageViews.Clear();
                Ngrillas = "";
                int longitud = 0;
                int j = 0;
                int C = 0;
                string separgrid = "";
                string TituloTabla = "";
                var Codigos = CodigosGen.Split(',');

                foreach (string i in Codigos)
                {
                    RadGrid DinamyrGrid = new RadGrid();
                    RadTab Dinamyrtap = new RadTab();
                    RadPageView DinamyPageView = new RadPageView();

                    if (Session[i] == null)
                    {
                        listarEstruct = genraldat.TraerStrucTabla(i);
                        Session[i] = listarEstruct;// genraldat.TraerStrucTabla(i);
                    }
                    else
                    {
                        listarEstruct = Session[i] as IList<GridDTO>;
                    }

                    DinamyrGrid.MasterTableView.EditFormSettings.EditColumn.UniqueName = "EditCommandColumn" + Ntablas;
                    DinamyrGrid.Style.Add("Width", "100%");
                    DinamyrGrid.ClientSettings.Scrolling.AllowScroll = true;
                    GridSortExpression sort = new GridSortExpression();
                    sort.SortOrder = GridSortOrder.Descending;
                    DinamyrGrid.MasterTableView.SortExpressions.Add(sort);
                    DinamyrGrid.AllowPaging = false;
                    DinamyrGrid.BatchEditCommand += new GridBatchEditEventHandler(this.RadgvGeneralGrid_BatchEditCommand);
                    DinamyrGrid.NeedDataSource += new GridNeedDataSourceEventHandler(this.RadgvGeneralGrid_NeedDataSource);
                    DinamyrGrid.ItemCommand += new GridCommandEventHandler(this.RadgvGeneralGrid_ItemCommand);
                    DinamyrGrid.PreRender += new EventHandler(this.RadgvGeneralGrid_PreRender);
                    DinamyrGrid.Load += new EventHandler(this.RadgvGeneral_Load);
                    DinamyrGrid.EnableViewState = true;
                    DinamyrGrid.ItemInserted += new GridInsertedEventHandler(this.RadgvGeneralGrid_ItemInserted);
                    DinamyrGrid.ShowFooter = false;
                    DinamyrGrid.AutoGenerateColumns = false;
                    DinamyrGrid.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.TopAndBottom;
                    DinamyrGrid.MasterTableView.HorizontalAlign = HorizontalAlign.NotSet;
                    DinamyrGrid.MasterTableView.EditMode = GridEditMode.Batch;
                    DinamyrGrid.MasterTableView.BatchEditingSettings.EditType = GridBatchEditingType.Row;
                    DinamyrGrid.MasterTableView.BatchEditingSettings.OpenEditingEvent = GridBatchEditingEventType.Click;
                    DinamyrGrid.MasterTableView.CommandItemSettings.AddNewRecordText = "Nuevo registro";
                    DinamyrGrid.MasterTableView.CommandItemSettings.ShowSaveChangesButton = false;
                    DinamyrGrid.MasterTableView.CommandItemSettings.SaveChangesText = "Agregar registro";
                    DinamyrGrid.MasterTableView.CommandItemSettings.CancelChangesText = "Cancelar";
                    DinamyrGrid.MasterTableView.CommandItemSettings.ShowRefreshButton = false;
                    DinamyrGrid.MasterTableView.Font.Size = 8;


                    int cont = 0;
                restart:
                    string listcampAutoin = "";
                    string separcampAutoin = "";
                    string separ = "";
                    campforml = "";
                    //string spnovi = "";
                    foreach (GridDTO elemento in listarEstruct)
                    {
                        StrformDTO = new FormulaDTO();
                        if (!string.IsNullOrEmpty(elemento.expre_val))
                        {

                            if (elemento.expre_val != null)
                            {
                                var valcade = elemento.expre_val.Replace("}", "").Split(']');

                                foreach (string cade in valcade)
                                {
                                    if (cade != "")
                                    {

                                        int Iniindex = cade.IndexOf("[") + 1;
                                        int leng = cade.Length - Iniindex;
                                        string campoadd = cade.Substring(Iniindex, leng).Replace(".value", "").Replace(".val", "").Replace(".selectedIndex", "").Replace(".get_selectedItem().get_value()", "").Replace(".get_value", "");


                                        var verificcampo = campforml.Split(',');
                                        if (!verificcampo.Contains(campoadd) && Iniindex != 0)
                                        {
                                            campforml += separ + campoadd;
                                        }
                                        separ = ",";
                                        //recuerda que quede cada grilla con la informacion de la formulas 
                                    }
                                }

                                campoformula = campforml;
                                formula = elemento.expre_val.Replace("[", "Rtx").Replace("]", "");
                                resulta = elemento.nomcam;
                                StrformDTO.Formula = formula;
                                StrformDTO.Resultado = resulta;
                                StrformDTO.Campos = campoformula;
                                StrformDTO.tipo = elemento.tipo;
                                StrformDTO.validacampo = elemento.validacampo;
                                StrformDTO.tipo_valid = elemento.tipo_valid;
                                listformul.Add(StrformDTO);
                                //separformul = ";§";

                            }
                        }

                        if (!string.IsNullOrEmpty(elemento.totalizar))
                        {
                            totalizar = elemento.totalizar.Trim();
                        }

                        Ntablas = elemento.pestruc.ToString();
                        enablegrid = elemento.adic_cptp;
                        GridTemplateColumn ContenTemple = new GridTemplateColumn();
                        TituloTabla = elemento.titulo;
                        DinamyrGrid.ID = "rgv" + Ntablas;

                        string ProLlaves = elemento.tag_grilla.ToString().Trim();
                        llaves = ProLlaves.Split(',');

                        if (elemento.AutoIncremental == true)
                        {
                            listcampAutoin += separcampAutoin + elemento.nomcam;
                            CampoAutoincrental = listcampAutoin.Split(',');
                            separcampAutoin = ",";
                        }

                        longitud = int.Parse(elemento.longitud.ToString());
                        string ncolumna = elemento.nomcam;

                        llaveCabeza = elemento.llavgrilla.ToString().Trim();
                        CMPrelagrid = elemento.relac_grilla.ToString().Trim();
                        GridTemplateColumn templateColumn = new GridTemplateColumn();



                        //se agrega la columna de eliminacion
                        if (cont == 0)
                        {
                            //GridColumnGroup  templcolumgroupDel = new GridColumnGroup();
                            //templcolumgroupDel.HeaderText = "";
                            //templcolumgroupDel.Name = "Del";
                            //templcolumgroupDel.HeaderStyle.BackColor = ColorTranslator.FromHtml("#D0D3D4");
                            //templcolumgroupDel.HeaderStyle.Height = 20;
                            //DinamyrGrid.MasterTableView.ColumnGroups.Add(templcolumgroupDel);



                            ContenTemple.Display = false;
                            ContenTemple.HeaderText = elemento.llavgrilla.ToString().Trim();
                            DinamyrGrid.MasterTableView.Columns.Add(ContenTemple);
                            string ncolumnaDel = "ChkDel";
                            templateColumn.DataField = ncolumnaDel;
                            templateColumn.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);// Color.CadetBlue;
                            templateColumn.HeaderStyle.ForeColor = Color.White;
                            templateColumn.ItemStyle.Font.Size = FontUnit.Point(4);
                            templateColumn.HeaderText = "Borrar";
                            //templateColumn.IsBoundToFieldName(ncolumnaDel);
                            templateColumn.SortExpression = ncolumnaDel;
                            templateColumn.UniqueName = ncolumnaDel;
                            templateColumn.HeaderStyle.Width = 45;
                            templateColumn.ItemStyle.Width = 40;
                            //ChkeliminaBoxColumn Mtemple = new ChkeliminaBoxColumn(ncolumnaDel, ncolumnaDel, elemento, 1, llaves, false);
                            templateColumn.ItemTemplate = new ChkeliminaBoxColumn(ncolumnaDel, ncolumnaDel, elemento, 1, llaves, false); //Mtemple;
                            templateColumn.EditItemTemplate = templateColumn.ItemTemplate;
                            DinamyrGrid.MasterTableView.Columns.Add(templateColumn);
                            //templateColumn.ColumnGroupName = "Del";

                            cont = +1;
                            goto restart;
                        }

                        GridColumnGroup templcolumgroup = new GridColumnGroup();

                        //if (elemento.obliga == true)
                        //{

                        //    templcolumgroup.HeaderText = "requerido *";
                        //    templcolumgroup.Name = ncolumna;
                        //    templcolumgroup.HeaderStyle.BackColor = Color.Yellow;
                        //    templcolumgroup.HeaderStyle.Height = 10;
                        //    templcolumgroup.HeaderStyle.ForeColor = Color.Red;
                        //    DinamyrGrid.MasterTableView.ColumnGroups.Add(templcolumgroup);
                        //}

                        //else
                        //{
                        //    templcolumgroup = new GridColumnGroup();
                        //    templcolumgroup.HeaderText = "";
                        //    templcolumgroup.Name = ncolumna;
                        //    templcolumgroup.HeaderStyle.BackColor = ColorTranslator.FromHtml("#D0D3D4");
                        //    templcolumgroup.HeaderStyle.Height = 20;
                        //    DinamyrGrid.MasterTableView.ColumnGroups.Add(templcolumgroup);
                        //}





                        if (ncolumna != elemento.relac_grilla.ToString().Trim())
                        {
                            //valida si encuenta un campo autoincrmenteal no lo debe mostrar
                            if (elemento.AutoIncremental == false)
                            {
                                templateColumn.DataField = ncolumna;



                                templateColumn.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);// Color.CadetBlue;
                                templateColumn.HeaderStyle.ForeColor = Color.White;
                                templateColumn.ItemStyle.Font.Size = 8;


                                if (elemento.ex_visible == "0")
                                {
                                    templateColumn.HeaderText = "";
                                    templateColumn.HeaderStyle.Width = 1;
                                }
                                else
                                {
                                    templateColumn.HeaderText = elemento.tit_column;
                                    templateColumn.HeaderStyle.Width = int.Parse(elemento.lon_width.ToString()) + 6;
                                    templateColumn.HeaderStyle.Height = 20;
                                    //templateColumn.ColumnGroupName = ncolumna;
                                }


                                //templateColumn.IsBoundToFieldName(ncolumna);
                                templateColumn.SortExpression = ncolumna;
                                templateColumn.UniqueName = ncolumna;


                                //templateColumn.HeaderTooltip = "PRUEBA";
                                // templateColumn.HeaderImageUrl = "~/Images/BANDERITA.png";




                                //RadAjaxPanel rajaxpanel = new RadAjaxPanel();
                                //RadAjaxManager rajaxpanel = RadAjaxManager.GetCurrent(Page);
                                //rajaxpanel.ID = "rajaxpanelComboBox1";
                                RadAjaxManager manager = RadAjaxManager.GetCurrent(Page);

                                if (elemento.tipo == "C")
                                {
                                    templateColumn.ItemTemplate = new TextBoxColumn(ncolumna, elemento.tipo, elemento, 1, llaves, IsPostBack, contr, empresa, Page, RadMultiPage1);
                                }
                                else if (elemento.tipo == "D")
                                {
                                    templateColumn.ItemTemplate = new ComboBoxColumn(ncolumna, elemento.tipo, elemento, 1, llaves, IsPostBack, contr, RadMultiPage1, empresa);
                                }
                                else if (elemento.tipo == "N")
                                {
                                    templateColumn.ItemTemplate = new NumerTextBoxColumn(ncolumna, elemento.tipo, elemento, 1, llaves, IsPostBack, contr, empresa);
                                }
                                else if (elemento.tipo == "F")
                                {
                                    templateColumn.ItemTemplate = new FechaColumn(ncolumna, elemento.tipo, elemento, 1, llaves, IsPostBack, contr, empresa);
                                }







                                if (elemento.ex_visible == "0")
                                {
                                    //CampNovisible += spnovi + ncolumna;
                                    //spnovi = ",";
                                    templateColumn.ItemStyle.Width = 1;
                                    //templateColumn.Visible = false;
                                    // DinamyrGrid.MasterTableView.GetColumn(ncolumna).Visible = true;
                                }
                                else
                                {
                                    templateColumn.ItemStyle.Width = int.Parse(elemento.lon_width.ToString()) + 6;
                                }

                                templateColumn.EditItemTemplate = templateColumn.ItemTemplate;

                                DinamyrGrid.MasterTableView.Columns.Add(templateColumn);


                            }
                        }
                        //validacion de formula 
                    }

                    if (enablegrid)
                    {
                        Ngrillas += separgrid + DinamyrGrid.ID.ToString();
                    }
                    else
                    {
                        DinamyrGrid.Enabled = enablegrid;
                        DinamyrGrid.MasterTableView.CommandItemSettings.ShowAddNewRecordButton = enablegrid;
                        DinamyrGrid.MasterTableView.CommandItemSettings.ShowCancelChangesButton = enablegrid;
                    }

                    separgrid = ",";
                    DinamyrGrid.MasterTableView.DataKeyNames = llaves;
                    DinamyrGrid.AllowPaging = false;
                    Dinamyrtap.Text = TituloTabla;
                    RadTabStrip1.Tabs.Add(Dinamyrtap);

                    DinamyPageView.Controls.Add(DinamyrGrid);
                    if (!RadMultiPage1.Controls.Contains(DinamyPageView))
                    {
                        RadMultiPage1.PageViews.Add(DinamyPageView);

                    }

                    j += 1;
                    C += 1;
                }
            }
        }


        public class TextBoxColumn : IBindableTemplate, INamingContainer
        {
            protected RadTextBox rtxt;
            protected RadComboBox rcombo;
            private string colname;
            private GridDTO elemento;
            private String[] _llaves;
            private ContentPlaceHolder controles;
            private bool posk;
            private string _empresa;
            private Page _page;
            RadMultiPage _RadMultiPage1;
            //RadAjaxPanel rajaxpanel = new RadAjaxPanel();
            CboposbakAjaxSettingDTO cboAsett = new CboposbakAjaxSettingDTO();

            public System.Collections.Specialized.IOrderedDictionary ExtractValues(Control container)
            {
                OrderedDictionary dictionary = new OrderedDictionary();

                if (container.Controls[1].FindControl(colname).GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                {
                    dictionary.Add(colname, (container.Controls[1].FindControl(colname) as RadTextBox).Text);
                }
                else if (container.Controls[1].FindControl(colname).GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    dictionary.Add(colname, (container.Controls[1].FindControl(colname) as RadComboBox).Text);
                }
                return dictionary;
            }

            public TextBoxColumn(string cName, string tipo, GridDTO elementos, int tipocontrol, String[] llaves, bool ValInic, ContentPlaceHolder contr, string empresa, Page pagina, RadMultiPage RadMultiPage1)
            {
                colname = cName;
                elemento = elementos;
                _llaves = llaves;
                posk = ValInic;
                controles = contr;
                _empresa = empresa;
                _page = pagina;
                _RadMultiPage1 = RadMultiPage1;
            }

            void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
            {
                Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
            }

            void cboGeneral_TextChanged(object sender, EventArgs e)
            {

                RadTextBox ddlServer = (RadTextBox)sender;


                if (ddlServer.Text.Trim() != "")
                {
                    var RadGrid = ddlServer.NamingContainer.NamingContainer;


                    if (RadGrid.GetType().ToString().Equals("Telerik.Web.UI.RadGrid"))
                    {
                        RadGrid RadGr = (RadGrid)RadGrid;
                        var l = (RadGr.MasterTableView.GetBatchColumnEditor(elemento.nomcam).ContainerControl.Controls[1]);
                        var m = (RadGr.MasterTableView.GetBatchColumnEditor(elemento.nomcam).ContainerControl.Controls[2]);
                        RadToolTip rtol1 = (RadToolTip)l;
                        RadToolTip rtol2 = (RadToolTip)m;
                        rtol1.Visible = false;
                        rtol2.Visible = false;


                        cboAsett.Tipo = "C";
                        // cboAsett.ResqSelechag = elemento.validacampo.Substring(0, 3).ToString();
                        Globales.listaCboposbakAjaxSetting.Add(cboAsett);
                    }
                }




                //if (RGrid.GetType().ToString().Equals("Telerik.Web.UI.RadGrid"))
                //{

                //    RadGrid RadGridrg3 = (RadGrid)ddlServer.NamingContainer.NamingContainer;

                //    var V = (RadGridrg3.MasterTableView.GetBatchColumnEditor(elemento.nomcam).ContainerControl.Controls[0]);
                //var V1 = (RadGridrg3.MasterTableView.GetBatchColumnEditor(elemento.nomcam).ContainerControl.Controls[0]);


                //if (RadGridrg3.MasterTableView.GetBatchColumnEditor("") != null)
                //{

                //    var c = (RadGridrg3.MasterTableView.GetBatchColumnEditor("") as GridTemplateColumnEditor).ContainerControl.Controls[0];


                //if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                //{
                //    RadTextBox ctrltxt = (RadTextBox)c;
                //    Value = ctrltxt.Text.ToString().Trim();
                //    Campos += separ + ctrltxt.ID.ToString().Trim();

                //    if (Campos == nomcampo)
                //    {
                //        if (ctrltxt.Text == "")
                //        {
                //            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                //        }
                //    }
                //}

                //}
                //}

                //    string totaliz = "15000";
                //45546
            }


            public void InstantiateIn(Control container)
            {
                Telerik.Web.UI.GridDataItem _container;

                if (!container.NamingContainer.GetType().ToString().Equals("Telerik.Web.UI.GridEditFormInsertItem"))
                {
                    _container = (Telerik.Web.UI.GridDataItem)container.NamingContainer;
                }
                else
                {
                    _container = null;
                }







                if (elemento.validacampo != null && elemento.formula == "0" && elemento.AutoPostBack == false)
                {
                    rcombo = new RadComboBox();
                    rcombo.ID = colname;
                    rcombo.ShowDropDownOnTextboxClick = true;



                    rcombo.Width = int.Parse(elemento.lon_width.ToString());
                    rcombo.EnableLoadOnDemand = true;
                    rcombo.ShowToggleImage = false;
                    rcombo.ItemsRequested += new RadComboBoxItemsRequestedEventHandler(cboGeneral_ItemsRequested);
                    rcombo.DataTextField = elemento.tablatipoctr + ":" + elemento.valuetipoctr + ":" + elemento.textipoctr + ":" + elemento.filtrotipoctr;

                    rcombo.Font.Size = 8;
                    rcombo.DropDownWidth = 180;


                    container.Controls.Add(rcombo);

                    // CboposbakAjaxSetting cboAsett = new CboposbakAjaxSetting();
                    cboAsett.NombreCampo = colname;
                    cboAsett.Tipo = "D";
                    cboAsett.ResqSelechag = elemento.validacampo.Substring(0, 3).ToString();







                    if (cboAsett.ResqSelechag == ("(D"))
                    {
                        if (elemento.validacampo != null && elemento.AutoPostBack == false)
                        {
                            if (Globales.listaCboposbakAjaxSetting != null)
                            {
                                if (Globales.listaCboposbakAjaxSetting.Where(x => x.NombreCampo == cboAsett.NombreCampo).Count() == 0)
                                {
                                    Globales.listaCboposbakAjaxSetting.Add(cboAsett);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (elemento.AutoPostBack == true)
                        {
                            if (Globales.listaCboposbakAjaxSetting != null)
                            {
                                if (Globales.listaCboposbakAjaxSetting.Where(x => x.NombreCampo == cboAsett.NombreCampo).Count() == 0)
                                {
                                    Globales.listaCboposbakAjaxSetting.Add(cboAsett);
                                }
                            }
                        }
                    }
                }
                else
                {
                    rtxt = new RadTextBox();
                    rtxt.ID = colname;


                    if (elemento.ex_visible == "0")
                    {
                        rtxt.Width = Unit.Point(1);
                    }
                    else
                    {
                        rtxt.Width = int.Parse(elemento.lon_width.ToString());
                    }



                    rtxt.MaxLength = int.Parse(elemento.longitud.ToString());
                    rtxt.BorderWidth = 0;
                    rtxt.ReadOnly = elemento.Readonly;

                    rtxt.Font.Size = 8;
                    rtxt.Height = 23;
                    //rtxt.TextChanged+= new EventHandler (cboGeneral_TextChanged);

                    rtxt.Attributes.Add(colname, elemento.tablatipoctr + "," + elemento.valuetipoctr + "," + elemento.textipoctr + "," + elemento.filtrotipoctr);

                    //if (elemento.AutoPostBack == true)
                    //{
                    //rtxt.AutoPostBack = true;
                    //rtxt.TextChanged += new EventHandler(cboGeneral_TextChanged);
                    //}






                    if (elemento.tipocampo == "mul")
                    {
                        rtxt.TextMode = InputMode.MultiLine;
                    }
                    if (elemento.expre_val != null)
                    {
                        rtxt.ClientEvents.OnValueChanged = "demo.valueChanged";
                    }
                    container.Controls.Add(rtxt);

                    cboAsett.NombreCampo = colname;
                    if (!string.IsNullOrEmpty(elemento.validacampo))
                    {
                        cboAsett.Tipo = "C";
                        cboAsett.ResqSelechag = elemento.validacampo.Substring(0, 3).ToString();
                    }

                    if (cboAsett.ResqSelechag == ("(D)"))
                    {
                        if (elemento.validacampo != null && elemento.AutoPostBack == false)
                        {
                            if (Globales.listaCboposbakAjaxSetting != null)
                            {
                                if (Globales.listaCboposbakAjaxSetting.Where(x => x.NombreCampo == cboAsett.NombreCampo).Count() == 0)
                                {
                                    Globales.listaCboposbakAjaxSetting.Add(cboAsett);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (elemento.AutoPostBack == true)
                        {
                            if (Globales.listaCboposbakAjaxSetting != null)
                            {
                                if (Globales.listaCboposbakAjaxSetting.Where(x => x.NombreCampo == cboAsett.NombreCampo).Count() == 0)
                                {
                                    Globales.listaCboposbakAjaxSetting.Add(cboAsett);
                                }
                            }
                        }
                    }
                }


                if (_container != null)
                {
                    if (_container.DataItem != null)
                    {
                        if (rtxt != null)
                        {
                            rtxt.Text = DataBinder.Eval(_container.DataItem, colname).ToString().Trim();
                        }
                        else if (rcombo != null)
                        {
                            rcombo.Text = DataBinder.Eval(_container.DataItem, colname).ToString().Trim();
                        }
                    }
                }


                if (elemento.obliga == true)
                {

                    RequiredFieldValidator requi = new RequiredFieldValidator();
                    requi.ID = "rq" + colname;
                    requi.Display = ValidatorDisplay.Dynamic;
                    requi.ControlToValidate = colname;
                    requi.ErrorMessage = "*";
                    requi.ForeColor = Color.Red;
                    container.Controls.Add(requi);

                }
                //se añade tooltip
                //RadToolTip tootip = new RadToolTip();
                //tootip.ID = "tool" + elemento.nomcam;
                //tootip.TargetControlID = colname;
                //tootip.ShowEvent = ToolTipShowEvent.OnMouseOver;
                //tootip.Position = ToolTipPosition.MiddleRight;
                //tootip.RelativeTo = ToolTipRelativeDisplay.Mouse;
                //tootip.Skin = "Sunset";
                //tootip.Text = "El Campo " + elemento.nomcam + " es Requerido";
                //container.Controls.Add(tootip);

                //tootip = new RadToolTip();
                //tootip.ID = "toolfocus" + elemento.nomcam;
                //tootip.TargetControlID = colname;
                //tootip.ShowEvent = ToolTipShowEvent.OnFocus;
                //tootip.Position = ToolTipPosition.MiddleRight;
                //tootip.RelativeTo = ToolTipRelativeDisplay.Element;
                //tootip.Skin = "Sunset";
                //tootip.Text = "El Campo " + elemento.nomcam + " es Requerido";
                //container.Controls.Add(tootip);



            }
            void Cargarlista(string texto, RadComboBox rcombo)
            {

                string Tab = rcombo.DataTextField.ToString();
                var consult = Tab.Split(':');
                string filtro = "";


                if (elemento.validacampo != null)
                {
                    filtro = consultainfocamp(rcombo);
                    rcombo.AutoPostBack = true;
                }



                if (consult[3] != "")
                {
                    filtro = " and " + consult[3].ToString();
                }


                string sqlSelectCommand = sqlSelectCommand = "SELECT top(5) rtrim(" + consult[1].ToString() + ") as " + consult[1].ToString() + ", rtrim(" + consult[2].ToString() + ") as " + consult[2].ToString() + " from [" + consult[0].ToString() + "] WHERE [" + consult[2].ToString() + "] LIKE '%'+ @text + '%'" + filtro;

                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
                ConfigurationManager.ConnectionStrings[Globales.empresaglobal + "Connection"].ConnectionString);
                adapter.SelectCommand.Parameters.AddWithValue("@text", texto);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                rcombo.Items.Clear();

                if (dataTable.Rows.Count > 1)
                {
                    foreach (DataRow dataRow in dataTable.Rows)
                    {
                        RadComboBoxItem item = new RadComboBoxItem();
                        item.Text = (string)dataRow[consult[2].ToString()];
                        item.Value = dataRow[consult[1].ToString()].ToString();
                        rcombo.Items.Add(item);
                        rcombo.SelectedIndex = 0;
                        //item.DataBind();
                    }
                }
                else if (dataTable.Rows.Count == 1)
                {
                    foreach (DataRow dataRow in dataTable.Rows)
                    {
                        RadComboBoxItem item = new RadComboBoxItem();
                        item.Text = (string)dataRow[consult[2].ToString()];
                        item.Value = dataRow[consult[1].ToString()].ToString();
                        rcombo.Items.Add(item);
                        rcombo.SelectedIndex = 0;
                        //item.DataBind();
                    }
                }
                var rvg = rcombo.NamingContainer.NamingContainer;

            }
            public string consultainfocamp(RadComboBox rcombo)
            {

                string consulta = "";
                string wheredt = "";
                string condi = "";
                General gem = new General();

                DataSet ds = new DataSet();

                DataTable dtselec = new DataTable();
                string filtro = "";

                string tabvalide = elemento.validacampo.ToString();
                var SeptipValide = tabvalide.Split('/');
                foreach (string cadvalida in SeptipValide)
                {
                    string Tabdet = cadvalida;

                    string divid = ":";
                    string sepcam = "";
                    string cmp = "";
                    string sep = ",";
                    string listacampo = "";
                    string VALOR = "";

                    string parenini = "(";
                    string parencierr = ")";
                    string abre = "select ";
                    string TipoValida = cadvalida.Substring(0, 3);
                    Tabdet = Tabdet.Substring(3, Tabdet.Length - 3);
                    var SepTabla = Tabdet.Split(';');
                    if (TipoValida == "(A)")
                    {
                        //("(A)") valida la informacion de los campos que van relacionado a otro campo con un diferente nombre el dos puntos(:) separa los campos de la tabla y la coma(,) separa los campos que se relacionan dicho 
                        // campo se utilizara para filtrarlo por en campo que se le asigno la validacacion
                        foreach (string i in SepTabla)
                        {
                            string alias = "";
                            int iniindex = i.IndexOf(divid);
                            int finindex = i.LastIndexOf(divid);
                            int iniciar = finindex - iniindex;
                            int length = i.Length - finindex;
                            string tbl = i.Substring(iniciar, iniindex);
                            cmp = i.Substring(iniindex + 1, length - 1);
                            listacampo += sep + tbl;
                            var campovis = cmp.Split(',');


                            var campoalias = campovis[1].ToString();

                            alias = campoalias;


                            VALOR = gem.obtenerDtocontrolvalida(controles, campovis[0].ToString(), TipoValida);
                            if (VALOR != "")
                            {
                                consulta += sepcam + abre + parenini + "select " + campoalias.ToString() + " from " + tbl + " where " + campovis[0].ToString() + "=" + VALOR + parencierr + " as " + alias;
                                abre = "";
                                sepcam = ",";
                            }


                            VALOR = obtenerDtocontrolvalidaGrid(campovis[0].ToString(), rcombo);
                            if (VALOR != "")
                            {
                                consulta += sepcam + abre + parenini + "select " + campoalias.ToString() + " from " + tbl + " where " + campovis[0].ToString() + "=" + VALOR + parencierr + " as " + alias;
                                abre = "";
                                sepcam = ",";
                            }
                        }
                    }
                    else if (TipoValida == "(B)")
                    {
                        //(B) trae la informacion de los campos descritos para armar el filtro, estos campos pueden estar tanto en el cuerpo como en la grilla

                        foreach (string i in SepTabla)
                        {

                            var campos = i.Split('&');
                            VALOR = gem.obtenerDtocontrolvalida(controles, campos[0].ToString(), TipoValida);
                            if (VALOR != "")
                            {
                                wheredt += condi + campos[1].ToString() + "= " + VALOR + "";
                                condi = " AND ";
                            }


                            VALOR = obtenerDtocontrolvalidaGrid(campos[0].ToString(), rcombo);
                            if (VALOR != "")
                            {
                                wheredt += condi + campos[1].ToString() + "= " + VALOR + "";
                                condi = " AND ";
                            }
                        }
                        if (wheredt != "")
                        {
                            filtro = " and " + wheredt;
                        }
                    }
                }


                if (consulta != "")
                {
                    GeneralDAO genraldat = new GeneralDAO();
                    ds = genraldat.ConsultaSelected(consulta, Globales.empresaglobal);

                    dtselec = ds.Tables[0];

                    DataTable dt = dtselec;



                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        DataColumn colum = dt.Columns[i];
                        DataRow row = dt.Rows[i];
                        string ncolumna = colum.ColumnName.ToString();
                        wheredt += condi + ncolumna + "= '" + row[ncolumna].ToString() + "'";
                        condi = " AND ";
                    }
                    filtro = " and " + wheredt;
                }

                return filtro;
            }







            public string obtenerDtocontrolvalidaGrid(string nomcampo, RadComboBox rcombo)
            {
                string VALOR = "";
                string Campos = "";
                string Value = "";
                string separ = "";

                RadComboBox ddlServer = (RadComboBox)rcombo;
                var RadGridrg3 = ddlServer.NamingContainer.NamingContainer;

                if (RadGridrg3.GetType().ToString().Equals("Telerik.Web.UI.RadGrid"))
                {
                    RadGrid RadGridrg = (RadGrid)ddlServer.NamingContainer.NamingContainer;
                    if (RadGridrg.MasterTableView.GetBatchColumnEditor(nomcampo) != null)
                    {
                        var c = (RadGridrg.MasterTableView.GetBatchColumnEditor(nomcampo) as GridTemplateColumnEditor).ContainerControl.Controls[0];


                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;
                            string cmp;
                            string Ncamp = ctrlcbo.ID.ToString().Trim();

                            int iniindex = Ncamp.IndexOf("__");
                            int finindex = Ncamp.LastIndexOf("__");
                            int iniciar = finindex - iniindex;

                            if (finindex != -1)
                            {
                                cmp = Ncamp.Substring(iniciar, finindex);
                            }
                            else
                            {
                                cmp = Ncamp;
                            }

                            if (cmp == nomcampo)
                            {
                                Value = ctrlcbo.SelectedValue.ToString().Trim();

                                if (ctrlcbo.SelectedValue != "")
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                        {
                            RadCheckBox ctrlchk = (RadCheckBox)c;
                            Value = ctrlchk.Checked.ToString();
                            Campos = ctrlchk.ID.Substring(4).ToString().Trim();


                            if (Campos == nomcampo)
                            {
                                if (ctrlchk.Checked.ToString() == "")
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                        {
                            RadTextBox ctrltxt = (RadTextBox)c;
                            Value = ctrltxt.Text.ToString().Trim();
                            Campos += separ + ctrltxt.ID.Substring(4).ToString().Trim();

                            if (Campos == nomcampo)
                            {
                                if (ctrltxt.Text == "")
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                        {
                            RadNumericTextBox ctrlntxt = (RadNumericTextBox)c;
                            Value = ctrlntxt.Text.ToString().Trim();
                            Campos = ctrlntxt.ID.Substring(4).ToString().Trim();

                            if (ctrlntxt.Text == "")
                            {
                                if (Campos == nomcampo)
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                        {
                            RadDateTimePicker ctrldate = (RadDateTimePicker)c;
                            Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy HH:mm:ss");
                            //DateTime valuedate = Convert.ToDateTime(Value);
                            Campos = ctrldate.ID.Substring(4).ToString().Trim();

                            if (Campos == nomcampo)
                            {
                                if (ctrldate.SelectedDate.Value == null)
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                        {
                            RadDatePicker ctrldate = (RadDatePicker)c;
                            if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                            {
                                Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy");
                                //DateTime valuedate = Convert.ToDateTime(Value);
                                Campos = ctrldate.ID.Substring(4).ToString().Trim();

                                if (Campos == nomcampo)
                                {
                                    if (ctrldate.SelectedDate.Value == null)
                                    {
                                        VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                    }
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                        {
                            RadTimePicker ctrldate = (RadTimePicker)c;
                            Value = ctrldate.SelectedDate.Value.ToString("H:mm:ss");
                            //DateTime valuedate = Convert.ToDateTime(Value);
                            Campos = ctrldate.ID.Substring(4).ToString().Trim();

                            if (Campos == nomcampo)
                            {
                                if (ctrldate.SelectedDate.Value == null)
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }
                    }
                }
                else if (RadGridrg3.GetType().ToString().Equals("Telerik.Web.UI.GridTableView"))
                {
                    GridTableView tvw = (GridTableView)ddlServer.NamingContainer.NamingContainer;

                    foreach (GridDataItem ditem in tvw.Items)
                    {
                        foreach (GridTemplateColumn columna in tvw.Columns)
                        {
                            if (columna.DataField != "")
                            {
                                DataColumn col = new DataColumn(columna.UniqueName);
                                var c = ditem[columna.UniqueName].Controls[0];
                                var pruebaf = columna.ItemTemplate.GetType().ToString();
                                var chk = columna.ItemTemplate;

                                if (columna.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                                {
                                    RadComboBox ctrlcbo = (RadComboBox)c;
                                    string cmp;
                                    string Ncamp = ctrlcbo.ID.Substring(3).ToString().Trim();

                                    int iniindex = Ncamp.IndexOf("__");
                                    int finindex = Ncamp.LastIndexOf("__");
                                    int iniciar = finindex - iniindex;

                                    if (finindex != -1)
                                    {
                                        cmp = Ncamp.Substring(iniciar, finindex);
                                    }
                                    else
                                    {
                                        cmp = Ncamp;
                                    }

                                    if (cmp == nomcampo)
                                    {
                                        Value = ctrlcbo.SelectedValue.ToString().Trim();

                                        if (ctrlcbo.SelectedValue != "")
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }

                                    }
                                }

                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                                {
                                    RadCheckBox ctrlchk = (RadCheckBox)c;
                                    Value = ctrlchk.Checked.ToString();
                                    Campos = ctrlchk.ID.Substring(4).ToString().Trim();


                                    if (Campos == nomcampo)
                                    {
                                        if (ctrlchk.Checked.ToString() == "")
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }

                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                                {
                                    RadTextBox ctrltxt = (RadTextBox)c;
                                    Value = ctrltxt.Text.ToString().Trim();
                                    Campos = separ + ctrltxt.ID.ToString().Trim();

                                    if (Campos == nomcampo)
                                    {
                                        if (ctrltxt.Text == "")
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }

                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                                {
                                    RadNumericTextBox ctrlntxt = (RadNumericTextBox)c;
                                    Value = ctrlntxt.Text.ToString().Trim();
                                    Campos = ctrlntxt.ID.Substring(4).ToString().Trim();

                                    if (ctrlntxt.Text == "")
                                    {
                                        if (Campos == nomcampo)
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }


                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                                {
                                    RadDateTimePicker ctrldate = (RadDateTimePicker)c;
                                    Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy HH:mm:ss");
                                    //DateTime valuedate = Convert.ToDateTime(Value);
                                    Campos = ctrldate.ID.Substring(4).ToString().Trim();

                                    if (Campos == nomcampo)
                                    {
                                        if (ctrldate.SelectedDate.Value == null)
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }


                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                                {
                                    RadDatePicker ctrldate = (RadDatePicker)c;
                                    if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                                    {
                                        Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy");
                                        //DateTime valuedate = Convert.ToDateTime(Value);
                                        Campos = ctrldate.ID.Substring(4).ToString().Trim();

                                        if (Campos == nomcampo)
                                        {
                                            if (ctrldate.SelectedDate.Value == null)
                                            {
                                                VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                            }
                                        }
                                    }
                                }


                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                                {
                                    RadTimePicker ctrldate = (RadTimePicker)c;
                                    Value = ctrldate.SelectedDate.Value.ToString("H:mm:ss");
                                    //DateTime valuedate = Convert.ToDateTime(Value);
                                    Campos = ctrldate.ID.Substring(4).ToString().Trim();

                                    if (Campos == nomcampo)
                                    {
                                        if (ctrldate.SelectedDate.Value == null)
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return VALOR;
            }
        }


        public class ComboBoxColumn : IBindableTemplate, INamingContainer, ITemplate
        {
            protected RadComboBox rcmbc;
            protected RadComboBox rcmbc2;
            protected RadGrid rgvgen;
            protected Control cntrgen;
            protected Control controlsol;
            private string colname;
            protected string filtrobusq;
            protected string _empresa;
            private GridDTO elemento;
            protected ContentPlaceHolder controles;
            //OrderedDictionary dictionary52;
            private String[] _llaves;
            private bool posk;
            DataTable table = new DataTable();
            UpdatePanel up1 = new UpdatePanel();
            private RadAjaxManager manager = new RadAjaxManager();
            CboposbakAjaxSettingDTO cboAsett = new CboposbakAjaxSettingDTO();


            public System.Collections.Specialized.IOrderedDictionary ExtractValues(Control container)
            {
                OrderedDictionary dictionary = new OrderedDictionary();
                RadComboBox cbo = new RadComboBox();
                cbo = container.Controls[1].FindControl(colname) as RadComboBox;
                if (cbo.CheckBoxes)
                {
                    var collection = cbo.CheckedItems;
                    string cadena = "";
                    string sep = "";
                    foreach (var item in collection)
                    {
                        cadena += item.Text;
                        sep = ",";
                    }
                    dictionary.Add(colname, cadena);
                }
                else
                {
                    dictionary.Add(colname, (container.Controls[1].FindControl(colname) as RadComboBox).SelectedValue.ToString());
                }

                return dictionary;
            }

            void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
            {
                Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
            }
            public ComboBoxColumn(string cName, string tipo, GridDTO elementos, int tipocontrol, String[] llaves, bool ValInic, ContentPlaceHolder contr, Control controlete, string empresa)
            {
                colname = cName;
                elemento = elementos;
                _llaves = llaves;
                posk = ValInic;
                controles = contr;
                controlsol = controlete;
                up1.ID = "UpdatePanel1";
                _empresa = empresa;

            }

            public void InstantiateIn(Control container)
            {

                Telerik.Web.UI.GridDataItem _container;

                if (!container.NamingContainer.GetType().ToString().Equals("Telerik.Web.UI.GridEditFormInsertItem"))
                {
                    _container = (Telerik.Web.UI.GridDataItem)container.NamingContainer;
                }
                else
                {
                    _container = null;
                }


                rcmbc = new RadComboBox();
                rcmbc.ID = colname;
                rcmbc.Width = int.Parse(elemento.lon_width.ToString());
                rcmbc.AppendDataBoundItems = true;
                rcmbc.EnableLoadOnDemand = true;
                rcmbc.EmptyMessage = "Selecione...";
                rcmbc.EnableViewState = false;
                rcmbc.AutoPostBack = elemento.AutoPostBack;

                rcmbc.ItemsRequested += new RadComboBoxItemsRequestedEventHandler(cboGeneral_ItemsRequested);
                rcmbc.DataTextField = elemento.tablatipoctr + ":" + elemento.valuetipoctr + ":" + elemento.textipoctr + ":" + elemento.filtrotipoctr;

                rcmbc.Font.Size = 8;
                rcmbc.DropDownWidth = 180;

                if (elemento.CheckBoxes)
                {
                    rcmbc.CheckBoxes = true;
                    rcmbc.AppendDataBoundItems = false;
                    rcmbc.EnableLoadOnDemand = false;
                    rcmbc.CheckedItemsTexts = RadComboBoxCheckedItemsTexts.DisplayAllInInput;
                    SqlDataAdapter adapter = new SqlDataAdapter("select * from  Tbl_Lista_" + colname,
                    ConfigurationManager.ConnectionStrings[Globales.empresaglobal + "Connection"].ConnectionString);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    rcmbc.Items.Clear();
                    foreach (DataRow dataRow in dataTable.Rows)
                    {
                        RadComboBoxItem item = new RadComboBoxItem();
                        item.Text = (string)dataRow["Nombre"].ToString().Trim();
                        item.Value = dataRow["Nombre"].ToString().Trim();
                        rcmbc.Items.Add(item);
                        rcmbc.DataBind();
                    }
                }

                //cntrgen = container;
                //cntrgen.Controls.Add(rcmbc);
                string filtro = "";
                if (elemento.filtrotipoctr != null)
                {
                    filtro = " where " + elemento.filtrotipoctr;
                }
                Panel panel1 = new Panel();
                panel1.ID = "panel1";

                if (elemento.AutoPostBack == true)
                {
                    rcmbc.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cboGeneral_SelectedIndexChanged);

                }

                if (elemento.expre_val != null)
                {
                    rcmbc.OnClientSelectedIndexChanged = "demo.selectedIndexChanged";
                }





                if (elemento.validacampo != null && elemento.AutoPostBack == false)
                {

                    if (elemento.validacampo.Substring(0, 3) == "(D)")
                    {
                        CboposbakAjaxSettingDTO cboAsett = new CboposbakAjaxSettingDTO();
                        cboAsett.NombreCampo = colname;
                        cboAsett.Tipo = "D";
                        cboAsett.ResqSelechag = elemento.validacampo.Substring(0, 3).ToString();

                        if (Globales.listaCboposbakAjaxSetting != null)
                            if (Globales.listaCboposbakAjaxSetting.Where(x => x.NombreCampo == cboAsett.NombreCampo).Count() == 0)
                            {
                                Globales.listaCboposbakAjaxSetting.Add(cboAsett);
                            }
                    }
                    container.Controls.Add(rcmbc);
                }

                else if (elemento.validacampo != null && elemento.AutoPostBack == true)
                {
                    CboposbakAjaxSettingDTO cboAsett = new CboposbakAjaxSettingDTO();
                    cboAsett.NombreCampo = colname;
                    cboAsett.Tipo = "D";
                    cboAsett.ResqSelechag = elemento.validacampo.Substring(0, 3).ToString();

                    if (Globales.listaCboposbakAjaxSetting != null)
                        if (Globales.listaCboposbakAjaxSetting.Where(x => x.NombreCampo == cboAsett.NombreCampo).Count() == 0)
                        {
                            Globales.listaCboposbakAjaxSetting.Add(cboAsett);
                        }
                    container.Controls.Add(rcmbc);
                }
                else
                {
                    container.Controls.Add(rcmbc);
                }



                string value = "";
                string texto = colname;

                if (_container != null)
                {
                    if (DataBinder.Eval(_container.DataItem, colname) != null)
                    {
                        value = DataBinder.Eval(_container.DataItem, colname).ToString().Trim();



                        if (rcmbc.CheckBoxes)
                        {
                            string[] arr = { };
                            arr = value.Split(',');
                            for (int i = 0; i < rcmbc.Items.Count; i++)
                            {
                                foreach (string val in arr)
                                {
                                    if (rcmbc.Items[i].Value.ToString().ToUpper().Trim() == val.ToUpper().Trim())
                                    {

                                        rcmbc.Items[i].Value = val;
                                        rcmbc.Items[i].Checked = true;
                                    }

                                }
                            }
                        }
                        else
                        {
                            value = value.Replace(",", ".");
                            if (elemento.valuetipoctr != "0")
                            {
                                texto = elemento.valuetipoctr;
                                //se valida si la informacion es de tipo personaliza para separar el as 
                                if (elemento.personaliztipoctr)
                                {
                                    string cons1 = "";

                                    int iniid = texto.ToString().IndexOf("as");
                                    if (iniid != -1)
                                    {
                                        cons1 = texto.ToString().Remove(0, iniid + 3);
                                    }
                                    else
                                    {
                                        cons1 = texto.ToString();
                                    }
                                    texto = cons1;
                                }

                            }
                            if (filtro != "")
                            {

                                filtro = filtro + " and " + texto + "='" + value + "'";
                            }
                            else
                            {
                                filtro = " where " + texto + "='" + value + "'";
                            }

                            string sqlSelectCommand = "";



                            if (!string.IsNullOrEmpty(elemento.validacampo))
                            {
                                if (elemento.validacampo.Substring(0, 3) == "(D)")
                                {

                                    if (!string.IsNullOrEmpty(value))
                                    {
                                        filtrobusq = filtro;
                                    }
                                    sqlSelectCommand = consultainfocamprq(rcmbc);
                                    filtrobusq = "";
                                }
                            }


                            if (sqlSelectCommand == "")
                            {

                                if (!elemento.personaliztipoctr)
                                {
                                    sqlSelectCommand = "SELECT top(1)  rtrim(" + elemento.valuetipoctr.ToString().Trim() + ") as " + elemento.valuetipoctr.ToString().Trim() + " ,rtrim(" + elemento.textipoctr.ToString().Trim() + ")as " + elemento.textipoctr.ToString().Trim() + "  from [" + elemento.tablatipoctr.ToString().Trim() + "] " + filtro;
                                }
                                else
                                {
                                    sqlSelectCommand = "SELECT top(1)  " + elemento.valuetipoctr.ToString().Trim() + "," + elemento.textipoctr.ToString().Trim() + "  from [" + elemento.tablatipoctr.ToString().Trim() + "] " + filtro;
                                }

                            }

                            string txtip = "";
                            string valtip = "";
                            int iniindexid = elemento.textipoctr.ToString().IndexOf("as");
                            if (iniindexid != -1)
                            {
                                txtip = elemento.textipoctr.ToString().Remove(0, iniindexid + 3);
                            }
                            else
                            {
                                txtip = elemento.textipoctr.ToString();
                            }

                            int iniindexno = elemento.valuetipoctr.ToString().IndexOf("as");
                            if (iniindexno != -1)
                            {
                                valtip = elemento.valuetipoctr.ToString().Remove(0, iniindexno + 3);
                            }
                            else
                            {
                                valtip = elemento.valuetipoctr.ToString();
                            }


                            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
                            ConfigurationManager.ConnectionStrings[Globales.empresaglobal + "Connection"].ConnectionString);
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            rcmbc.Items.Clear();
                            foreach (DataRow dataRow in dataTable.Rows)
                            {
                                RadComboBoxItem item = new RadComboBoxItem();
                                item.Text = (string)dataRow[txtip.ToString().Trim()].ToString().Trim();
                                item.Value = dataRow[valtip.ToString().Trim()].ToString().Trim();
                                rcmbc.Items.Add(item);
                                rcmbc.DataBind();
                            }


                            if (value == "False")
                            {
                                value = "0";
                            }
                            else if (value == "True")
                            {
                                value = "1";
                            }


                            if (rcmbc.Items.Count > 0)
                            {
                                rcmbc.SelectedValue = value.Replace(",", ".");
                            }
                        }
                    }

                }
                if (elemento.obliga == true)
                {
                    RequiredFieldValidator requi = new RequiredFieldValidator();
                    requi.ID = "rq" + colname;
                    requi.Display = ValidatorDisplay.Dynamic;
                    requi.ControlToValidate = colname;
                    requi.ErrorMessage = "*";
                    requi.ForeColor = Color.Red;
                    requi.InitialValue = "";
                    container.Controls.Add(requi);
                }


                //Telerik.Web.UI.GridTableView _contaivi = (Telerik.Web.UI.GridTableView)_container.NamingContainer;
                //rgvgen = (RadGrid)_contaivi.NamingContainer;

            }

            void Cargarlista(string texto, RadComboBox rcombo)
            {
                string Tab = rcombo.DataTextField.ToString();
                var consult = Tab.Split(':');
                string filtro = "";
                bool swcomb = false;

                string tipo = "";
                if (elemento.validacampo != null)
                {

                    var consultrs = elemento.validacampo.Split('|');

                    foreach (string Tabdetq in consultrs)
                    {
                        tipo = Tabdetq.Substring(0, 3);
                        if (tipo != "(C)")
                        {
                            filtro = consultainfocamprq(rcombo);



                            if (tipo == "(D)")
                            {
                                var condiwhre = consult[2].ToString().Replace("as", ",").Split(',');
                                filtro = "select top (10) * from(" + filtro + ")as tb1 WHERE " + condiwhre[0].ToString() + " LIKE '%' + @text + '%'";

                                SqlDataAdapter adapter1 = new SqlDataAdapter(filtro,
                                ConfigurationManager.ConnectionStrings[Globales.empresaglobal + "Connection"].ConnectionString);
                                adapter1.SelectCommand.Parameters.AddWithValue("@text", texto);
                                DataTable dataTable1 = new DataTable();
                                adapter1.Fill(dataTable1);
                                rcombo.Items.Clear();


                                //if (dataTable1.Rows.Count > 1)
                                //{
                                foreach (DataRow dataRow in dataTable1.Rows)
                                {
                                    RadComboBoxItem item = new RadComboBoxItem();
                                    item.Text = dataRow[1].ToString();
                                    item.Value = dataRow[0].ToString();
                                    rcombo.Items.Add(item);
                                    item.DataBind();

                                }
                                swcomb = true;
                            }
                        }
                    }
                    rcombo.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cboGeneral_SelectedIndexChanged);
                    rcombo.AutoPostBack = true;
                }



                if (tipo == "(D)")
                {
                    var condiwhre = consult[2].ToString().Replace("as", ",").Split(',');
                    filtro = "select top (10) * from(" + filtro + ")as tb1 WHERE " + condiwhre[0].ToString() + " LIKE '%' + @text + '%'";

                    SqlDataAdapter adapter1 = new SqlDataAdapter(filtro,
                    ConfigurationManager.ConnectionStrings[Globales.empresaglobal + "Connection"].ConnectionString);
                    adapter1.SelectCommand.Parameters.AddWithValue("@text", texto);
                    DataTable dataTable1 = new DataTable();
                    adapter1.Fill(dataTable1);
                    rcombo.Items.Clear();


                    //if (dataTable1.Rows.Count > 1)
                    //{
                    foreach (DataRow dataRow in dataTable1.Rows)
                    {
                        RadComboBoxItem item = new RadComboBoxItem();
                        item.Text = dataRow[1].ToString();
                        item.Value = dataRow[0].ToString();
                        rcombo.Items.Add(item);
                        item.DataBind();

                    }
                    //}

                    //DataSet DS = new DataSet();
                    //GeneralDAO genraldat = new GeneralDAO();
                    //DS = genraldat.Consulval(filtro, Globales.empresaglobal);
                    //rcombo.DataSource = DS;
                    //rcombo.DataTextField = "NUMERO_OBL";
                    //rcombo.DataValueField = "NUMERO_OBL";
                    //rcombo.DataBind();
                }
                else if (swcomb == false)
                {

                    if (consult[3] != "")
                    {
                        filtro = " and " + consult[3].ToString();
                    }
                    string sqlSelectCommand = "";
                    if (!elemento.personaliztipoctr)
                    {
                        sqlSelectCommand = "SELECT  top(5) rtrim(" + consult[1].ToString() + ") as " + consult[1].ToString() + ", rtrim(" + consult[2].ToString() + ") as " + consult[2].ToString() + " from [" + consult[0].ToString() + "] WHERE [" + consult[2].ToString() + "] LIKE '%'+ @text + '%'" + filtro;
                    }
                    else
                    {
                        string where = "";
                        int iniindexid1 = consult[2].ToString().IndexOf("as");
                        if (iniindexid1 != -1)
                        {
                            int fin = (consult[2].ToString().Length) - iniindexid1;
                            where = consult[2].ToString().Remove(iniindexid1, fin).Trim();
                        }
                        else
                        {
                            where = consult[2].ToString();
                        }
                        sqlSelectCommand = "SELECT  top(5) " + consult[1].ToString() + ", " + consult[2].ToString() + " from [" + consult[0].ToString() + "] WHERE " + where + " LIKE '%'+ @text + '%'" + filtro;
                    }

                    string consult1 = "";
                    string consult2 = "";
                    int iniindexid = consult[1].ToString().IndexOf("as");
                    if (iniindexid != -1)
                    {
                        consult1 = consult[1].ToString().Remove(0, iniindexid + 3);
                    }
                    else
                    {
                        consult1 = consult[1].ToString();
                    }


                    int iniindexno = consult[2].ToString().IndexOf("as");

                    if (iniindexno != -1)
                    {
                        consult2 = consult[2].ToString().Remove(0, iniindexno + 3);
                    }
                    else
                    {
                        consult2 = consult[2].ToString();
                    }


                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
                    ConfigurationManager.ConnectionStrings[Globales.empresaglobal + "Connection"].ConnectionString);
                    adapter.SelectCommand.Parameters.AddWithValue("@text", texto.Trim());
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    rcombo.Items.Clear();

                    if (dataTable.Rows.Count > 1)
                    {
                        foreach (DataRow dataRow in dataTable.Rows)
                        {
                            RadComboBoxItem item = new RadComboBoxItem();
                            item.Text = (string)dataRow[consult2.ToString()];
                            item.Value = dataRow[consult1.ToString()].ToString();
                            rcombo.Items.Add(item);
                            item.DataBind();

                        }
                    }
                    else if (dataTable.Rows.Count == 1)
                    {
                        foreach (DataRow dataRow in dataTable.Rows)
                        {
                            RadComboBoxItem item = new RadComboBoxItem();
                            item.Text = (string)dataRow[consult2.ToString()].ToString().Trim();
                            item.Value = dataRow[consult1.ToString()].ToString().Trim();
                            rcombo.Items.Add(item);
                            item.DataBind();
                        }
                    }
                }
            }
            public string consultainfocamp(RadComboBox rcombo)
            {

                string consulta = "";
                string wheredt = "";
                string condi = "";
                General gem = new General();

                DataSet ds = new DataSet();

                DataTable dtselec = new DataTable();
                string filtro = "";


                string tabvalide = elemento.validacampo.ToString();
                string tipofiltroctr = elemento.filtrotipoctr;
                var SeptipValide = tabvalide.Split('/');
                foreach (string cadvalida in SeptipValide)
                {
                    string Tabdet = cadvalida;

                    string divid = ":";
                    string sepcam = "";
                    string cmp = "";
                    string sep = ",";
                    string listacampo = "";
                    string VALOR = "";

                    string parenini = "(";
                    string parencierr = ")";
                    string abre = "select ";

                    // Tabdet = Tabdet.Substring(3, Tabdet.Length - 3);
                    var consultrs = Tabdet.Split('|');
                    string Union = "";
                    foreach (string Tabdetq in consultrs)
                    {
                        string TipoValida = Tabdetq.Substring(0, 3);
                        var SepTabla = Tabdetq.Split(';');
                        if (TipoValida == "(A)")
                        {
                            foreach (string i in SepTabla)
                            {
                                string alias = "";
                                int iniindex = i.IndexOf(divid);
                                int finindex = i.LastIndexOf(divid);
                                int iniciar = finindex - iniindex;
                                int length = i.Length - finindex;
                                string tbl = i.Substring(iniciar, iniindex);
                                cmp = i.Substring(iniindex + 1, length - 1);
                                listacampo += sep + tbl;
                                var campovis = cmp.Split(',');


                                var campoalias = campovis[1].ToString();

                                alias = campoalias;


                                VALOR = gem.obtenerDtocontrolvalida(controles, campovis[0].ToString(), TipoValida);
                                if (VALOR != "")
                                {
                                    consulta += Union + sepcam + abre + parenini + "select " + campoalias.ToString() + " from " + tbl + " where " + campovis[0].ToString() + "=" + VALOR + parencierr + " as " + alias;
                                    abre = "";
                                    sepcam = ",";
                                    Union = " union ";
                                }
                                VALOR = obtenerDtocontrolvalidaGrid(campovis[0].ToString(), rcombo);
                                if (VALOR != "")
                                {
                                    consulta += Union + sepcam + abre + parenini + "select " + campoalias.ToString() + " from " + tbl + " where " + campovis[0].ToString() + "=" + VALOR + parencierr + " as " + alias;
                                    abre = "";
                                    sepcam = ",";
                                    Union = " union ";
                                }
                            }
                            consulta = "select * from (" + consulta + ")as tbgen";
                        }
                        else if (TipoValida == "(B)")
                        {

                            foreach (string i in SepTabla)
                            {

                                var campos = i.Split('&');
                                VALOR = gem.obtenerDtocontrolvalida(controles, campos[0].ToString(), TipoValida);
                                if (VALOR != "")
                                {
                                    wheredt += condi + campos[1].ToString() + "= " + VALOR + "";
                                    condi = " AND ";
                                }

                                VALOR = obtenerDtocontrolvalidaGrid(campos[0].ToString(), rcombo);
                                if (VALOR != "")
                                {
                                    wheredt += condi + campos[1].ToString() + "= " + VALOR + "";
                                    condi = " AND ";
                                }
                            }
                            if (wheredt != "")
                            {
                                filtro = " and " + wheredt;
                            }
                        }
                        else if (TipoValida == "(C)")
                        {

                            var tabb = SepTabla[0].Split(':');

                            string sele = "";
                            string separsele = "";

                            if (tabb.Count() == 1)
                            {
                                var busccamp = SepTabla[0].Replace("(C)", "").Split(',');
                                foreach (string camp in busccamp)
                                {
                                    string campo = camp;

                                    string alias = camp;
                                    //verificar si el campo se le identifico con un alias con el caracter "__"
                                    var valias = campo.Split('.');

                                    if (valias.Count() == 2)
                                    {
                                        campo = valias[0];
                                        alias = valias[1];
                                    }

                                    VALOR = gem.obtenerDtocontrolvalida(controles, campo, TipoValida);
                                    if (VALOR != "")
                                    {
                                        sele += separsele + VALOR + " as " + alias;
                                        separsele = ",";
                                    }

                                    VALOR = obtenerDtocontrolvalidaGrid(campo, rcombo);
                                    if (VALOR != "" && VALOR != "''")
                                    {
                                        sele += separsele + VALOR + " as " + alias;
                                        separsele = ",";
                                    }
                                }

                                if (sele != "")
                                {
                                    filtro += Union + "select " + sele;
                                }
                            }

                            else
                            {
                                wheredt = "";
                                // se arma el filtro que se va a buscar
                                condi = "";
                                var filtrar = tabb[1].Split('&');
                                foreach (string camp in filtrar)
                                {
                                    string campo = camp;
                                    string alias = camp;
                                    //verificar si el campo se le identifico con un alias con el caracter "__"
                                    var valias = campo.Split('.');

                                    if (valias.Count() == 2)
                                    {
                                        campo = valias[0];
                                        alias = valias[1];
                                    }

                                    VALOR = gem.obtenerDtocontrolvalida(controles, campo, TipoValida);
                                    if (VALOR != "")
                                    {
                                        wheredt += condi + alias + "= " + VALOR + "";
                                        condi = " AND ";
                                    }

                                    VALOR = obtenerDtocontrolvalidaGrid(campo, rcombo);
                                    if (VALOR != "" && VALOR != "''")
                                    {
                                        wheredt += condi + alias + "= " + VALOR + "";
                                        condi = " AND ";
                                    }
                                }
                                if (wheredt != "")
                                {
                                    wheredt = " where " + wheredt;
                                }

                                object objempresa = (object)Activator.CreateInstance(System.Reflection.Assembly.Load("Parametros").GetType("Parametros.Empresa.Linea"));
                                //filtro += Union + "select " + SepTabla[1].ToString() + " from " + tabb[0].ToString() + " where " + tabb[1].ToString() + " = '" + rcombo.SelectedValue + "'";
                                string empresa = objempresa.GetType().GetProperty(_empresa).GetValue(objempresa, null).ToString();






                                //se arma la consulta
                                filtro += Union + "select " + SepTabla[1].ToString().Replace("?", empresa) + " from " + tabb[0].Replace("(C)", "").ToString() + wheredt.Replace("(C)", "");
                                consulta = "";
                                Union = " union ";
                            }

                        }
                        //else if (TipoValida == "(D)")
                        //{
                        //    var tabb = SepTabla[0].Split(':');

                        //    wheredt = "";
                        //    condi = "";
                        //    // se arma el filtro que se va a buscar
                        //    if (string.IsNullOrEmpty(filtrobusq))
                        //    {


                        //        var filtrar = tabb[1].Split('&');
                        //        foreach (string camp in filtrar)
                        //        {
                        //            string campo = camp;
                        //            string alias = camp;
                        //            //verificar si el campo se le identifico con un alias con el caracter "__"
                        //            var valias = campo.Split('.');

                        //            if (alias.Count() == 2)
                        //            {
                        //                campo = valias[0];
                        //                alias = valias[1];
                        //            }

                        //            VALOR = gem.obtenerDtocontrolvalida(controles, campo);
                        //            if (VALOR != "")
                        //            {
                        //                wheredt += condi + alias + "= " + VALOR + "";
                        //                condi = " AND ";
                        //            }

                        //            VALOR = obtenerDtocontrolvalidaGrid(campo, rcombo);
                        //            if (VALOR != "" && VALOR != "''")
                        //            {
                        //                wheredt += condi + alias + "= " + VALOR + "";
                        //                condi = " AND ";
                        //            }
                        //        }
                        //        if (wheredt != "")
                        //        {
                        //            wheredt = " where " + wheredt;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        wheredt = filtrobusq;
                        //    }

                        //    if (tipofiltroctr != null)
                        //    {
                        //        wheredt += " AND " + tipofiltroctr;
                        //    }
                        //    //se arma la consulta
                        //    //filtro += Union + "select " + SepTabla[1].ToString() + " from " + tabb[0].ToString() + " where " + tabb[1].ToString() + " = '" + rcombo.SelectedValue + "'";
                        //    filtro += Union + "select " + SepTabla[1].ToString() + " from " + tabb[0].ToString() + wheredt.Replace("?","ULS");
                        //    consulta = "";
                        //    Union = " union ";
                        //}
                    }
                }

                if (consulta != "")
                {
                    GeneralDAO genraldat = new GeneralDAO();
                    ds = genraldat.ConsultaSelected(consulta, Globales.empresaglobal);

                    dtselec = ds.Tables[0];
                    DataTable dt = dtselec;
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        DataColumn colum = dt.Columns[i];
                        DataRow row = dt.Rows[i];
                        string ncolumna = colum.ColumnName.ToString();
                        wheredt += condi + ncolumna + "= '" + row[ncolumna].ToString() + "'";
                        condi = " AND ";
                    }
                    filtro = " and " + wheredt;
                }
                return filtro;
            }


            public string consultainfocamprq(RadComboBox rcombo)
            {

                string consulta = "";
                string wheredt = "";
                string condi = "";
                General gem = new General();

                DataSet ds = new DataSet();

                DataTable dtselec = new DataTable();
                string filtro = "";


                string tabvalide = elemento.validacampo.ToString();
                string tipofiltroctr = elemento.filtrotipoctr;
                var SeptipValide = tabvalide.Split('/');
                foreach (string cadvalida in SeptipValide)
                {
                    string Tabdet = cadvalida;

                    string divid = ":";
                    string sepcam = "";
                    string cmp = "";
                    string sep = ",";
                    string listacampo = "";
                    string VALOR = "";

                    string parenini = "(";
                    string parencierr = ")";
                    string abre = "select ";

                    Tabdet = Tabdet.Substring(3, Tabdet.Length - 3);
                    var consultrs = tabvalide.Split('|');
                    string Union = "";
                    foreach (string Tabdetq in consultrs)
                    {
                        string TipoValida = Tabdetq.Substring(0, 3);
                        var SepTabla = Tabdetq.Split(';');
                        if (TipoValida == "(A)")
                        {
                            foreach (string i in SepTabla)
                            {
                                string alias = "";
                                int iniindex = i.IndexOf(divid);
                                int finindex = i.LastIndexOf(divid);
                                int iniciar = finindex - iniindex;
                                int length = i.Length - finindex;
                                string tbl = i.Substring(iniciar, iniindex);
                                cmp = i.Substring(iniindex + 1, length - 1);
                                listacampo += sep + tbl;
                                var campovis = cmp.Split(',');


                                var campoalias = campovis[1].ToString();

                                alias = campoalias;


                                VALOR = gem.obtenerDtocontrolvalida(controles, campovis[0].ToString(), TipoValida);
                                if (VALOR != "")
                                {
                                    consulta += Union + sepcam + abre + parenini + "select " + campoalias.ToString() + " from " + tbl + " where " + campovis[0].ToString() + "=" + VALOR + parencierr + " as " + alias;
                                    abre = "";
                                    sepcam = ",";
                                    Union = " union ";
                                }
                                VALOR = obtenerDtocontrolvalidaGrid(campovis[0].ToString(), rcombo);
                                if (VALOR != "")
                                {
                                    consulta += Union + sepcam + abre + parenini + "select " + campoalias.ToString() + " from " + tbl + " where " + campovis[0].ToString() + "=" + VALOR + parencierr + " as " + alias;
                                    abre = "";
                                    sepcam = ",";
                                    Union = " union ";
                                }
                            }
                            consulta = "select * from (" + consulta + ")as tbgen";
                        }
                        else if (TipoValida == "(B)")
                        {

                            foreach (string i in SepTabla)
                            {

                                var campos = i.Split('&');
                                VALOR = gem.obtenerDtocontrolvalida(controles, campos[0].ToString(), TipoValida);
                                if (VALOR != "")
                                {
                                    wheredt += condi + campos[1].ToString() + "= " + VALOR + "";
                                    condi = " AND ";
                                }

                                VALOR = obtenerDtocontrolvalidaGrid(campos[0].ToString(), rcombo);
                                if (VALOR != "")
                                {
                                    wheredt += condi + campos[1].ToString() + "= " + VALOR + "";
                                    condi = " AND ";
                                }
                            }
                            if (wheredt != "")
                            {
                                filtro = " and " + wheredt;
                            }
                        }


                        else if (TipoValida == "(D)")
                        {
                            var tabb = SepTabla[0].Split(':');

                            wheredt = "";
                            condi = "";
                            // se arma el filtro que se va a buscar
                            if (string.IsNullOrEmpty(filtrobusq))
                            {


                                var filtrar = tabb[1].Split('&');
                                foreach (string camp in filtrar)
                                {
                                    string campo = camp;
                                    string alias = camp;
                                    //verificar si el campo se le identifico con un alias con el caracter "__"
                                    var valias = campo.Split('.');

                                    if (valias.Count() == 2)
                                    {
                                        campo = valias[0];
                                        alias = valias[1];
                                    }

                                    //busca valores en los controles del detalle
                                    VALOR = obtenerDtocontrolvalidaGrid(campo, rcombo);
                                    if (VALOR != "" && VALOR != "''")
                                    {
                                        wheredt += condi + alias + "= " + VALOR + "";
                                        condi = " AND ";
                                    }


                                    if (VALOR.Trim() == "" || VALOR == "''")
                                    {
                                        //busca valores en los controles de la cabeza
                                        VALOR = gem.obtenerDtocontrolvalida(controles, campo, TipoValida);
                                        if (VALOR != "")
                                        {
                                            wheredt += condi + alias + "= " + VALOR + "";
                                            condi = " AND ";
                                        }
                                    }
                                }
                                if (wheredt != "")
                                {
                                    wheredt = " where " + wheredt;
                                }
                            }
                            else
                            {
                                wheredt = filtrobusq;
                            }

                            if (tipofiltroctr != null)
                            {

                                if (wheredt == "")
                                {
                                    wheredt = " where " + tipofiltroctr;
                                }
                                else
                                {
                                    wheredt += " AND " + tipofiltroctr;
                                }

                            }
                            //se arma la consulta
                            //filtro += Union + "select " + SepTabla[1].ToString() + " from " + tabb[0].ToString() + " where " + tabb[1].ToString() + " = '" + rcombo.SelectedValue + "'";
                            string listcampos = SepTabla[1].ToString();


                            object objempresa = (object)Activator.CreateInstance(System.Reflection.Assembly.Load("Parametros").GetType("Parametros.Empresa.Linea"));

                            string empresa = "";
                            if (objempresa.GetType().GetProperty(_empresa) != null)
                            {
                                empresa = objempresa.GetType().GetProperty(_empresa).GetValue(objempresa, null).ToString();
                            }
                            else
                            {
                                empresa = _empresa;
                            }

                            string listtabla = tabb[0].ToString().Replace("(D)", "").Replace("?", empresa);

                            filtro += Union + "select " + listcampos + " from " + listtabla + wheredt;
                            consulta = "";
                            Union = " union ";

                        }
                        else if (TipoValida == "(E)")
                        {
                            var tabb = SepTabla[0].Split(':');

                            wheredt = "";
                            condi = "";
                            // se arma el filtro que se va a buscar
                            if (string.IsNullOrEmpty(filtrobusq))
                            {


                                var filtrar = tabb[1].Split('&');
                                foreach (string camp in filtrar)
                                {
                                    string campo = camp;
                                    string alias = camp;
                                    //verificar si el campo se le identifico con un alias con el caracter "__"
                                    var valias = campo.Split('.');

                                    if (valias.Count() == 2)
                                    {
                                        campo = valias[0];
                                        alias = valias[1];
                                    }

                                    VALOR = gem.obtenerDtocontrolvalida(controles, campo, TipoValida);
                                    if (VALOR != "")
                                    {
                                        wheredt += condi + alias + "= " + VALOR + "";
                                        condi = " AND ";
                                    }

                                    VALOR = obtenerDtocontrolvalidaGrid(campo, rcombo);
                                    if (VALOR != "" && VALOR != "''")
                                    {
                                        wheredt += condi + alias + "= " + VALOR + "";
                                        condi = " AND ";
                                    }
                                }
                                if (wheredt != "")
                                {
                                    wheredt = " where " + wheredt;
                                }
                            }
                            else
                            {
                                wheredt = filtrobusq;
                            }

                            if (tipofiltroctr != null)
                            {
                                wheredt += " AND " + tipofiltroctr;
                            }
                            //se arma la consulta
                            //filtro += Union + "select " + SepTabla[1].ToString() + " from " + tabb[0].ToString() + " where " + tabb[1].ToString() + " = '" + rcombo.SelectedValue + "'";
                            string listcampos = SepTabla[1].ToString();
                            string listtabla = tabb[0].ToString().Replace("(E)", "");

                            filtro += Union + "select " + listcampos + " from " + listtabla + wheredt;
                            consulta = "";
                            Union = " union ";

                        }
                    }
                }

                if (consulta != "")
                {
                    GeneralDAO genraldat = new GeneralDAO();
                    ds = genraldat.ConsultaSelected(consulta, Globales.empresaglobal);

                    dtselec = ds.Tables[0];
                    DataTable dt = dtselec;
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        DataColumn colum = dt.Columns[i];
                        DataRow row = dt.Rows[i];
                        string ncolumna = colum.ColumnName.ToString();
                        wheredt += condi + ncolumna + "= '" + row[ncolumna].ToString() + "'";
                        condi = " AND ";
                    }
                    filtro = " and " + wheredt;
                }
                return filtro;
            }



            public string obtenerDtocontrolvalidaGrid(string nomcampo, RadComboBox rcombo)
            {
                string VALOR = "";
                string Campos = "";
                string Value = "";
                string separ = "";

                RadComboBox ddlServer = (RadComboBox)rcombo;
                var RGrid = ddlServer.NamingContainer.NamingContainer;


                if (RGrid.GetType().ToString().Equals("Telerik.Web.UI.RadGrid"))
                {

                    RadGrid RadGridrg3 = (RadGrid)ddlServer.NamingContainer.NamingContainer;
                    if (RadGridrg3.MasterTableView.GetBatchColumnEditor(nomcampo) != null)
                    {
                        var c = (RadGridrg3.MasterTableView.GetBatchColumnEditor(nomcampo) as GridTemplateColumnEditor).ContainerControl.Controls[0];

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;
                            string cmp;
                            string Ncamp = ctrlcbo.ID.ToString().Trim();

                            int iniindex = Ncamp.IndexOf("__");
                            int finindex = Ncamp.LastIndexOf("__");
                            int iniciar = finindex - iniindex;

                            if (finindex != -1)
                            {
                                cmp = Ncamp.Substring(iniciar, finindex);
                            }
                            else
                            {
                                cmp = Ncamp;
                            }

                            if (cmp == nomcampo)
                            {
                                Value = ctrlcbo.SelectedValue.ToString().Trim();

                                //if (ctrlcbo.SelectedValue != "")
                                //{
                                VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                //}
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                        {
                            RadCheckBox ctrlchk = (RadCheckBox)c;
                            Value = ctrlchk.Checked.ToString();
                            Campos = ctrlchk.ID.ToString().Trim();


                            if (Campos == nomcampo)
                            {
                                if (ctrlchk.Checked.ToString() == "")
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                        {
                            RadTextBox ctrltxt = (RadTextBox)c;
                            Value = ctrltxt.Text.ToString().Trim();
                            Campos += separ + ctrltxt.ID.ToString().Trim();

                            if (Campos == nomcampo)
                            {
                                if (ctrltxt.Text == "")
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                        {
                            RadNumericTextBox ctrlntxt = (RadNumericTextBox)c;
                            Value = ctrlntxt.Text.ToString().Trim();
                            Campos = ctrlntxt.ID.ToString().Trim();

                            if (ctrlntxt.Text == "")
                            {
                                if (Campos == nomcampo)
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }


                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                        {
                            RadDateTimePicker ctrldate = (RadDateTimePicker)c;
                            Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy HH:mm:ss");
                            //DateTime valuedate = Convert.ToDateTime(Value);
                            Campos = ctrldate.ID.ToString().Trim();

                            if (Campos == nomcampo)
                            {
                                if (ctrldate.SelectedDate.Value == null)
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }


                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                        {
                            RadDatePicker ctrldate = (RadDatePicker)c;
                            if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                            {
                                Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy");
                                //DateTime valuedate = Convert.ToDateTime(Value);
                                Campos = ctrldate.ID.ToString().Trim();

                                if (Campos == nomcampo)
                                {
                                    if (ctrldate.SelectedDate.Value == null)
                                    {
                                        VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                    }
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                        {
                            RadTimePicker ctrldate = (RadTimePicker)c;
                            Value = ctrldate.SelectedDate.Value.ToString("H:mm:ss");
                            //DateTime valuedate = Convert.ToDateTime(Value);
                            Campos = ctrldate.ID.ToString().Trim();

                            if (Campos == nomcampo)
                            {
                                if (ctrldate.SelectedDate.Value == null)
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                            }
                        }
                    }
                }
                else if (RGrid.GetType().ToString().Equals("Telerik.Web.UI.GridTableView"))
                {
                    GridTableView RadGridrg3 = (GridTableView)ddlServer.NamingContainer.NamingContainer;
                    foreach (GridDataItem ditem in RadGridrg3.Items)
                    {
                        foreach (GridTemplateColumn columna in RadGridrg3.Columns)
                        {
                            if (columna.DataField != "")
                            {
                                DataColumn col = new DataColumn(columna.UniqueName);
                                var c = ditem[columna.UniqueName].Controls[0];

                                if (columna.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                                {
                                    RadComboBox ctrlcbo = (RadComboBox)c;
                                    string cmp;
                                    string Ncamp = ctrlcbo.ID.Substring(3).ToString().Trim();

                                    int iniindex = Ncamp.IndexOf("__");
                                    int finindex = Ncamp.LastIndexOf("__");
                                    int iniciar = finindex - iniindex;

                                    if (finindex != -1)
                                    {
                                        cmp = Ncamp.Substring(iniciar, finindex);
                                    }
                                    else
                                    {
                                        cmp = Ncamp;
                                    }

                                    if (cmp == nomcampo)
                                    {
                                        Value = ctrlcbo.SelectedValue.ToString().Trim();

                                        if (ctrlcbo.SelectedValue != "")
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }

                                    }
                                }

                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                                {
                                    RadComboBox ctrlcbo = (RadComboBox)c;
                                    Value = ctrlcbo.SelectedValue.ToString().Trim();
                                    Campos = ctrlcbo.ID.Substring(0).ToString().Trim();


                                    if (Campos == nomcampo)
                                    {
                                        if (ctrlcbo.SelectedValue.ToString() != "")
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }

                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                                {
                                    RadCheckBox ctrlchk = (RadCheckBox)c;
                                    Value = ctrlchk.Checked.ToString();
                                    Campos = ctrlchk.ID.Substring(0).ToString().Trim();


                                    if (Campos == nomcampo)
                                    {
                                        if (ctrlchk.Checked.ToString() == "")
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }

                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                                {
                                    RadTextBox ctrltxt = (RadTextBox)c;
                                    Value = ctrltxt.Text.ToString().Trim();
                                    Campos = separ + ctrltxt.ID.Substring(0).ToString().Trim();

                                    if (Campos == nomcampo)
                                    {
                                        if (ctrltxt.Text == "")
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }

                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                                {
                                    RadNumericTextBox ctrlntxt = (RadNumericTextBox)c;
                                    Value = ctrlntxt.Text.ToString().Trim();
                                    Campos = ctrlntxt.ID.Substring(0).ToString().Trim();

                                    if (ctrlntxt.Text == "")
                                    {
                                        if (Campos == nomcampo)
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }


                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                                {
                                    RadDateTimePicker ctrldate = (RadDateTimePicker)c;
                                    Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy HH:mm:ss");
                                    //DateTime valuedate = Convert.ToDateTime(Value);
                                    Campos = ctrldate.ID.Substring(4).ToString().Trim();

                                    if (Campos == nomcampo)
                                    {
                                        if (ctrldate.SelectedDate.Value == null)
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }


                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                                {
                                    RadDatePicker ctrldate = (RadDatePicker)c;
                                    if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                                    {
                                        Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy");
                                        //DateTime valuedate = Convert.ToDateTime(Value);
                                        Campos = ctrldate.ID.Substring(4).ToString().Trim();

                                        if (Campos == nomcampo)
                                        {
                                            if (ctrldate.SelectedDate.Value == null)
                                            {
                                                VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                            }
                                        }
                                    }
                                }

                                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                                {
                                    RadTimePicker ctrldate = (RadTimePicker)c;
                                    Value = ctrldate.SelectedDate.Value.ToString("H:mm:ss");
                                    //DateTime valuedate = Convert.ToDateTime(Value);
                                    Campos = ctrldate.ID.Substring(4).ToString().Trim();

                                    if (Campos == nomcampo)
                                    {
                                        if (ctrldate.SelectedDate.Value == null)
                                        {
                                            VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return VALOR;
            }



            protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
            {

                RadComboBox ddlServer = (RadComboBox)sender;
                var rvg = ddlServer.NamingContainer.NamingContainer;


                var ItenIndex = ddlServer.NamingContainer;

                if (ItenIndex.GetType().ToString().Equals("Telerik.Web.UI.GridDataItem"))
                {
                    GridDataItem ItenIndexCbo = (GridDataItem)ddlServer.NamingContainer;
                    Globales.ItenIndexCbo = ItenIndexCbo.ItemIndex;
                }

                string tipo = "";



                if (elemento.validacampo != null)
                {
                    //string validador = "";
                    var validcampo = elemento.validacampo.Split('|');

                    foreach (string tip in validcampo)
                    {
                        if (tip.Substring(0, 3) == "(C)")
                        {
                            tipo = tip.Substring(0, 3);
                        }
                        //if (validcampo.Count() > 1)
                        //{
                        //    validador = validcampo[1];
                        //    tipo = validador.Substring(0, 3);
                        //}
                        //else
                        //{
                        //    tipo = elemento.validacampo.Substring(0, 3);
                        //}
                    }
                }


                if (rvg.GetType().ToString().Equals("Telerik.Web.UI.GridTableView"))
                {
                    GridTableView tvw = (GridTableView)ddlServer.NamingContainer.NamingContainer;
                    int cont = 0;
                    RadGrid rg = (RadGrid)ddlServer.NamingContainer.NamingContainer.NamingContainer;
                    if (Globales.GridActual != null)
                    {
                        GeneralDAO genraldat = new GeneralDAO();
                        DataSet DS = new DataSet();
                        string Query = "";
                        RadGrid rgv = Globales.GridActual;
                        foreach (GridDataItem ditem in rgv.Items)
                        {
                            if (elemento.validacampo != null && tipo == "(C)")
                            {

                                if (cont != Globales.ItenIndexCbo)
                                {
                                    RadComboBox ctrlcbo = ditem[elemento.nomcam].Controls[0] as RadComboBox;
                                    string dl = ctrlcbo.SelectedValue.ToString();
                                    Query += " " + consultainfocamp(ctrlcbo);
                                }
                                else
                                {
                                    Query += " " + consultainfocamp(ddlServer);
                                }

                            }
                            cont += 1;
                        }
                        if (Query != "")
                        {
                            DS = genraldat.Consulval(Query, Globales.empresaglobal);
                            Globales.DScaposvalidados = DS;
                        }
                    }
                }
                else if (rvg.GetType().ToString().Equals("Telerik.Web.UI.RadGrid"))
                {
                    if (elemento.validacampo != null && tipo == "(C)")
                    {
                        //RadGrid RadG = (RadGrid)ddlServer.NamingContainer.NamingContainer;
                        GeneralDAO genraldat = new GeneralDAO();
                        DataSet DS = new DataSet();
                        string Query = consultainfocamp(ddlServer);
                        if (Query != "")
                        {
                            DS = genraldat.Consulval(Query, Globales.empresaglobal);
                            Globales.DScaposvalidados = DS;
                        }
                    }
                }
            }
        }


        public class NumerTextBoxColumn : IBindableTemplate, INamingContainer, ITemplate
        {
            protected RadNumericTextBox txtn;
            private string colname;
            private GridDTO elemento;
            private String[] _llaves;
            private ContentPlaceHolder controles;
            private bool posk;
            protected string _empresa;
            //private List<FormulaDTO> listformul;
            //private string campFormulas;

            public System.Collections.Specialized.IOrderedDictionary ExtractValues(Control container)
            {
                OrderedDictionary dictionary = new OrderedDictionary();
                dictionary.Add(colname, (container.Controls[1].FindControl(colname) as RadNumericTextBox).Text);
                return dictionary;
            }

            public NumerTextBoxColumn(string cName, string tipo, GridDTO elementos, int tipocontrol, String[] llaves, bool ValInic, ContentPlaceHolder contr, string empresa)
            {
                colname = cName;
                elemento = elementos;
                _llaves = llaves;
                posk = ValInic;
                controles = contr;
                //campFormulas = campFormul;
                //listformul = listformula;
                _empresa = empresa;
            }

            public void InstantiateIn(Control container)
            {

                Telerik.Web.UI.GridDataItem _container;

                if (!container.NamingContainer.GetType().ToString().Equals("Telerik.Web.UI.GridEditFormInsertItem"))
                {
                    _container = (Telerik.Web.UI.GridDataItem)container.NamingContainer;
                }
                else
                {
                    _container = null;
                }


                txtn = new RadNumericTextBox();
                txtn.ID = colname;
                txtn.Width = int.Parse(elemento.lon_width.ToString());
                txtn.MaxLength = int.Parse(elemento.longitud.ToString());
                txtn.BorderWidth = 0;
                txtn.Type = NumericType.Number;
                txtn.ReadOnly = elemento.Readonly;
                txtn.Font.Size = 8;
                txtn.Height = 23;


                if (elemento.expre_val != null)
                {
                    txtn.ClientEvents.OnValueChanged = "demo.valueChanged";
                }


                txtn.NumberFormat.DecimalDigits = int.Parse(elemento.decimales.ToString());
                if (elemento.tipocampo == "int")
                {
                    txtn.NumberFormat.ZeroPattern = "n";
                    txtn.NumberFormat.DecimalDigits = 0;
                    //txtn.NumberFormat.DecimalSeparator = "";
                }
                txtn.NumberFormat.GroupSeparator = "";
                txtn.Text = "0";
                txtn.Value = Convert.ToDouble(0);

                container.Controls.Add(txtn);
                if (_container != null)
                {
                    if (_container.DataItem != null)
                    {

                        string dtnum = "";
                        try
                        {
                            dtnum = DataBinder.Eval(_container.DataItem, colname).ToString().Replace(",", ".").Trim();
                        }
                        catch (Exception)
                        {

                        }


                        if (dtnum.Trim() == "NA" || dtnum.Trim() == "")
                        {
                            dtnum = "0";
                        }

                        txtn.Text = dtnum;// dtnum.ToString(); // DataBinder.Eval(_container.DataItem, colname).ToString();
                    }
                }

                string vaidakey = Array.Find(_llaves, element => element == colname);

                if (elemento.obliga == true)
                {
                    RequiredFieldValidator requi = new RequiredFieldValidator();
                    requi.ID = "rq" + colname;
                    requi.Display = ValidatorDisplay.Dynamic;
                    requi.ControlToValidate = colname;
                    requi.ErrorMessage = "*";
                    requi.ForeColor = Color.Red;
                    container.Controls.Add(requi);
                }
            }
        }


        public class FechaColumn : IBindableTemplate, INamingContainer, ITemplate
        {
            protected RadDateTimePicker rdate;
            private string colname;
            private GridDTO elemento;
            private String[] _llaves;
            private ContentPlaceHolder controles;
            private bool posk;
            private string _empresa;
            public System.Collections.Specialized.IOrderedDictionary ExtractValues(Control container)
            {
                OrderedDictionary dictionary = new OrderedDictionary();
                dictionary.Add(colname, (container.Controls[1].FindControl(colname) as RadDatePicker).SelectedDate);
                return dictionary;
            }

            public FechaColumn(string cName, string tipo, GridDTO elementos, int tipocontrol, String[] llaves, bool ValInic, ContentPlaceHolder contr, string empresa)
            {
                colname = cName;
                elemento = elementos;
                _llaves = llaves;
                posk = ValInic;
                controles = contr;
                _empresa = empresa;
            }

            public void InstantiateIn(Control container)
            {

                Telerik.Web.UI.GridDataItem _container;

                if (!container.NamingContainer.GetType().ToString().Equals("Telerik.Web.UI.GridEditFormInsertItem"))
                {
                    _container = (Telerik.Web.UI.GridDataItem)container.NamingContainer;
                }
                else
                {
                    _container = null;
                }

                rdate = new RadDateTimePicker();
                rdate.ID = colname;
                rdate.DateInput.MaxLength = 20;

                if (tablaFech == "FILEFECH")
                {
                    rdate.DateInput.MaxLength = 20;
                    rdate.Width = 200;

                    rdate.MinDate = DateTime.Parse("1899-01-01 00:00:00");
                    rdate.MaxDate = DateTime.Parse("2599-12-31 00:00:00");
                    rdate.DateInput.DateFormat = "MM-dd-yyyy HH:mm:ss";
                    rdate.DateInput.DisplayDateFormat = "MM-dd-yyyy HH:mm:ss";
                    rdate.DateInput.ReadOnly = false;
                    rdate.EnableTyping = true;

                    rdate.Enabled = true;
                }
                else
                {
                    rdate.Width = int.Parse(elemento.lon_width.ToString());
                    rdate.MinDate = DateTime.Parse("1899-01-01");
                    rdate.MaxDate = DateTime.Parse("2599-12-31");
                    rdate.DateInput.DateFormat = "MM-dd-yyyy";
                    rdate.DateInput.DisplayDateFormat = "MM-dd-yyyy";
                    rdate.DateInput.ReadOnly = true;
                }

                rdate.Font.Size = 8;
                rdate.Height = 23;

                container.Controls.Add(rdate);

                if (_container != null)
                {
                    if (_container.DataItem != null)
                        rdate.SelectedDate = DateTime.Parse(DataBinder.Eval(_container.DataItem, colname).ToString());
                }


                if (elemento.AutoPostBack == true)
                {
                    rdate.AutoPostBack = true;
                }

                if (elemento.obliga == true)
                {
                    RequiredFieldValidator requi = new RequiredFieldValidator();
                    requi.ID = "rq" + colname;
                    requi.Display = ValidatorDisplay.Dynamic;
                    requi.ControlToValidate = colname;
                    requi.ErrorMessage = "*";
                    requi.ForeColor = Color.Red;
                    container.Controls.Add(requi);
                }

                if (elemento.expre_val != null)
                {
                    rdate.ClientEvents.OnDateSelected = "OnDateSelected";
                }

            }




        }

        public class ChkeliminaBoxColumn : IBindableTemplate, INamingContainer, ITemplate
        {
            protected RadCheckBox rchk;
            private string colname;
            private GridDTO elemento;
            private String[] _llaves;
            private bool posk;


            public System.Collections.Specialized.IOrderedDictionary ExtractValues(Control container)
            {
                OrderedDictionary dictionary = new OrderedDictionary();
                dictionary.Add(colname, (container.Controls[1].FindControl(colname) as RadCheckBox).Checked);

                return dictionary;
            }


            public ChkeliminaBoxColumn(string cName, string tipo, GridDTO elementos, int tipocontrol, String[] llaves, bool ValInic)
            {
                colname = cName;
                elemento = elementos;
                _llaves = llaves;
                posk = ValInic;
            }

            public void InstantiateIn(Control container)
            {
                Telerik.Web.UI.GridDataItem _container;


                if (!container.NamingContainer.GetType().ToString().Equals("Telerik.Web.UI.GridEditFormInsertItem"))
                {
                    _container = (Telerik.Web.UI.GridDataItem)container.NamingContainer;
                }
                else
                {
                    _container = null;
                }

                rchk = new RadCheckBox();
                rchk.ID = colname;
                rchk.Width = 20;
                rchk.AutoPostBack = false;
                rchk.Font.Size = 8;
                rchk.Height = 23;


                if (elemento.Elim_grilla == false)
                {
                    rchk.Enabled = true;
                }
                else
                {
                    rchk.Enabled = false;
                }
                container.Controls.Add(rchk);
            }
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {

            if (ModeNew)
            {
                GuardarInfoform();
            }


            if (Session["CargarGrilla"] != null)
            {
                var PRUEBA = Session["CargarGrilla"];
                if (GuardarYNuevo != "")
                {
                    BtnGuardar.Visible = false;
                    Btnuevo.Visible = false;
                }
                else
                {
                    BtnGuardar.Visible = true;
                    Btnuevo.Visible = true;
                }

                //AddControls();  SE COMENTAREA MOMENTANEAMENTE MIESTYRAS SE VERIFICA SI ES NECESEARIO DE ACUERO A LOS ULTIMOS CAMBIOS REALIZADOS #10052017
                Session["CargarGrilla"] = null;

            }

            if (!IsPostBack)
            {
                Session["idCabeza"] = null;
                Session["CargarGrilla"] = null;
            }


            if (Session["buscar"] != null)
            {
                AddControls();

                GeneralDAO gnda = new GeneralDAO();
                DataSet ds = new DataSet();
                var PaginaPhat = HttpContext.Current.Request.Url.AbsolutePath;
                string query = "SELECT convert(char(1),crear)+convert(char(1),leer)+convert(char(1),actualizar) as permiso FROM RolOpcion rop inner join Opcion op on op.IdOpcion = rop.idOpcion inner join Empresa emp on emp.idEmpresa=rop.idEmpresa where  URL = '~" + PaginaPhat + "' and emp.nombre='" + empresa + "' and idRol<>1 and idRol<>9";
                ds = gnda.Consulval(query, "ULS");
                string permisos = ds.Tables[0].Rows[0]["permiso"].ToString();
                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                if (!string.IsNullOrEmpty(permisos))
                {
                    string digpermiso = permisos;// persona.roles[0].permisos.ToString();
                    if (digpermiso.Substring(2, 1).ToString() != "1")
                    {
                        BtnGuardar.Enabled = false;
                    }
                    else
                    {
                        BtnGuardar.Enabled = true;
                    }
                }
                //Session["buscar"] = null;
            }

            //Session["gridcar"] = null;
            //Session["TabGrill"] = null;

            if (BtnEmail.Visible == true)
            {
                //carga poput de la pagina para enviar Email             
                string QueryStringparam = "";
                string empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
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

            if (BtnAdjuntar.Visible == true)
            {
                //carga poput de la pagina para enviar Email             
                string QueryStringparam = "";
                string numero = Convert.ToString(Request.QueryString["NUMERO"]);
                string empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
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
                string ruta = $"{protocol}://{urlserver}/Adjuntos/AdjuntarArchivos.aspx{QueryStringparam}&nombreruta={NombreRuta}";
                string myScript = @"<script type='text/javascript'>
                     function ShowExisting2()
                     {
                       window.radopen(""" + ruta + @""", 'RadWindow2', 1000, 300); 
                     }
                  </script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting2", myScript);
            }

            if (BtnReporte.Visible == true)
            {
                //carga poput de la pagina para cargar reporte            
                string QueryStringparam = "";
                string separam = "";
                string empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                string qsempresa = "EMPRESA=" + empresa;
                if (Session["DatakeyCabeza"] != null)
                {
                    QueryStringparam = Session["DatakeyCabeza"].ToString().Trim();
                    QueryStringparam = QueryStringparam + "&" + qsempresa;
                }

                if (QueryStringparam == "")
                {

                    QueryStringparam = "?" + qsempresa;
                    separam = "&";
                }
                else
                {
                    separam = "&";
                }

                string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
                string ruta = urlserver + "/Reportes/ReportGen.aspx" + QueryStringparam + separam + "NReport=" + NombreReport;
                string myScript = @"<script type='text/javascript'>
                     function ShowExisting2()
                     {
                       window.radopen(""" + ruta + @""", 'RadWindow1').maximize(); 
                     }
                  </script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting2", myScript);
            }
            Session["DatakeyCabeza"] = null;


            //RadGrid rg = (RadGrid)FindControl("rgvCAUGTDET");

            //if (CampNovisible != null)
            //{
            //    var campnovis = CampNovisible.Split(',');
            //    foreach (string namecmpnovi in campnovis)
            //    {
            //       // rg.MasterTableView.GetColumn(namecmpnovi) =false;
            //    }
            //}

        }


        public void createvalor(string prueba)
        {
            filtroI = prueba;
        }


        protected void cbocopiargrid_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            RadGrid temp = new RadGrid();
            RadGrid rg = (RadGrid)FindControl("rgv" + copygrilla);

            if (rg.Items.Count > 0)
            {
                GridEditableItem editer = rg.Items[0] as GridEditableItem;

                Hashtable newValues = new Hashtable();
                Hashtable oldValues = new Hashtable();
                editer.OwnerTableView.ExtractValuesFromItem(newValues, editer);


                //editer.FireCommandEvent("EditAll", String.Empty);
                DataSet ds = new DataSet();
                ds.Tables.Add("rgv" + copygrilla);

                var tipodata = rg.MasterTableView.DataSource;


                DataSet dts = (DataSet)rg.MasterTableView.DataSource;


                ds = dts;

                DataRowView drv = (DataRowView)editer.DataItem;

                DataRow Drc = null;
                ds.Tables[0].Rows.Clear();
                int cant = int.Parse(cbocopiargrid.SelectedValue.ToString());
                for (int i = 1; i <= cant; i++)
                {
                    Drc = ds.Tables[0].NewRow();
                    foreach (DictionaryEntry cmpo in newValues)
                    {
                        if (cmpo.Key.ToString() != "ChkDel")
                        {
                            string value = "";
                            if (cmpo.Value != null)
                            {
                                value = cmpo.Value.ToString();
                            }


                            Drc[cmpo.Key.ToString()] = value;

                        }
                    }
                    ds.Tables[0].Rows.Add(Drc);
                }


                if (cant != 0)
                {
                    rg.MasterTableView.DataSource = ds.Tables[0];
                    rg.DataBind();
                    Session["TabGrillCopy"] = ds.Tables[0]; ;
                }

            }
        }


        protected virtual void RadgvGeneralGrid_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            RadGrid rgv = new RadGrid();
            rgv = ((Telerik.Web.UI.RadGrid)(sender));
            string nongrid = rgv.ID.ToString();


            string tabla = rgv.ID.Substring(3).ToString().Trim();
            string idca = rgv.MasterTableView.Columns[0].HeaderText.ToString();

            string valgrid = "";
            string valgridNoSQL = "";
            if (Session["TabGrill"] != null)
            {
                valgrid = Session["TabGrill"].ToString();
            }

            if (Session["TabGrillNoSQL"] != null)
            {
                valgridNoSQL = "1";
            }
            //else
            //{

            if (e.RebindReason != GridRebindReason.NotSpecified)
            {

                //GridDataItem fila = rgv.Items[0];
                if (rgv.Items.Count == 0)
                {
                    var prueba = Session["idCabeza"];
                    if (limpiar == true || Session["ConsulWher"] == null || Session["ConsulWher"].ToString() == "" && dtItemplate.Rows.Count == 0 && valgridNoSQL == "")
                    {
                        rgv.DataSource = new string[] { };
                        rgv.DataSource = genraldat.ConsultaSelected("select top(0)* from " + tabla, empresa);
                    }
                    else if (dtItemplate.Rows.Count > 0)
                    {
                        rgv.DataSource = dtItemplate;
                    }

                    else
                    {
                        //if (Session["gridcar"] != null || NotRequested == true)
                        //{
                        rgv.MasterTableView.ClearEditItems();
                        rgv.MasterTableView.EnableColumnsViewState = false;
                        rgv.MasterTableView.ClearSelectedItems();
                        rgv.MasterTableView.ClearChildEditItems();
                        rgv.MasterTableView.ClearChildSelectedCells();
                        rgv.MasterTableView.ClearSelectedItems();


                        var listallaves = obtenerDtollave(contr);


                        relagrid = Session["ConsulWher"].ToString().Trim();

                        if (listallaves.Count > 0)
                        {
                            string lisllaves = listallaves[0].Where.ToString();
                            if (lisllaves != relagrid)
                            {
                                relagrid = lisllaves;
                            }
                        }



                        if (valgrid == "" && valgridNoSQL == "")//|| !valgrid.Contains(tabla))
                        {
                            var ConsulKey = Session["ConsulWher"].ToString().Replace(" AND ", ",").Split(',');
                            string filt = "";
                            if (ConsulKey.Length > 1)
                            {
                                filt = ConsulKey[0].ToString() + " AND " + ConsulKey[1].ToString();
                                if (tabla == "FILEFECH")
                                {
                                    tablaFech = "FILEFECH";
                                    if (filtcod == "FILTFILE")
                                        filt = ConsulKey[0].ToString() + " AND " + ConsulKey[1].ToString() + "ORDER BY DESCRIP ASC";
                                    else if (filtcod == "FILTKEY")
                                        filt = ConsulKey[0].ToString() + " AND " + ConsulKey[1].ToString() + " ORDER BY DESCRIP ASC";
                                }
                            }
                            else
                            {
                                filt = ConsulKey[0].ToString();
                            }
                            Convert.ToString(ConsulKey);
                            rgv.DataSource = genraldat.ConsultaInfo(tabla, filt, empresa);
                            //string filt = ConsulKey[0].ToString()+" AND " + ConsulKey[1].ToString();
                            //rgv.DataSource = genraldat.ConsultaInfo(tabla, filt, empresa);
                            //rgv.DataSource = genraldat.ConsultaInfo(tabla, relagrid, empresa); 
                        }
                        else
                        {
                            if (valgrid != "")
                            {
                                var Arrtba = valgrid.Split(';');


                                foreach (string tab in Arrtba)
                                {
                                    var tbl = tab.Split('/');
                                    if (tabla == tbl[1].ToString())
                                    {
                                        rgv.DataSource = genraldat.ConsultaSelected(tbl[0].ToString(), empresa);
                                    }
                                    //else
                                    //{
                                    //    rgv.DataSource = genraldat.ConsultaInfo(tabla, relagrid, empresa);
                                    //}
                                }
                            }
                            else if (valgridNoSQL != "")
                            {
                                DataTable dt = new DataTable();
                                dt = (DataTable)Session["TabGrillNoSQL"];
                                if (dt.TableName.ToString() == rgv.ID.Substring(3))
                                {
                                    rgv.DataSource = dt;// (DataTable)Session["TabGrillNoSQL"];
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                //rgv.DataSource = dtItemplate;
            }



            if (!string.IsNullOrEmpty(copygrilla) && cbocopiargrid.SelectedValue.ToString() != "0" && rgv.ID.ToString() == "rgv" + copygrilla && Session["TabGrillCopy"] != null)
            {
                var evencbo = Request.Form["__EVENTTARGET"];
                if (evencbo != "ctl00$MainContent$UcGeneralGrid$cbocopiargrid")
                {
                    rgv.DataSource = (DataTable)Session["TabGrillCopy"];
                }
            }

            if (dtTvalgrid.Rows.Count > 0)
            {
                rgv.DataSource = dtTvalgrid;
            }


            //}
            RadgvGeneralGrid = rgv;
            separ = ",";
        }


        public void RadgvCargarGrillaVali(string tablas, string campofilt, string valor)
        {

            var tbl = tablas.Split(',');

            foreach (string tabla in tbl)
            {
                RadGrid rgv = (RadGrid)FindControl("rgv" + tabla);
                rgv.MasterTableView.DataSource = genraldat.ConsultaInfo(tabla, campofilt + "=" + valor, empresa);
                Session["ConsulWher"] = campofilt + "=" + valor;
                rgv.Rebind();
            }
        }


        public void RadgvCargarGrillaVali(string query, string grilla)
        {
            //var grid = grillas.Split(',');
            RadGrid rgv = (RadGrid)FindControl("rgv" + grilla);
            rgv.MasterTableView.DataSource = genraldat.ConsultaSelected(query, empresa);
            rgv.DataBind();
            //Session["TabGrill"] = query + "/" + grilla;
            //rgv.Enabled = gridenabled;
            Ngrillas = Ngrillas.Replace("," + grilla, "").Replace(grilla, "").Replace(grilla + ",", "").Trim();
            // Session["buscar"] = null;
            Session["TabGrill"] = query + "/" + grilla;
        }


        public void RadgvCargarGrillaVali(string tablas, string grillas, string campofilt, string valor, int tipo)
        {
            Session["buscar"] = null;
            var tbl = tablas.Split(':');
            var grid = grillas.Split(',');
            int cont = 0;
            string TabGrill = "";
            string sep = "";
            string query = "";
            string filtra = " where " + campofilt + " = " + valor;
            if (valor != "")
            {
                foreach (string tabla in tbl)
                {
                    RadGrid rgv = (RadGrid)FindControl("rgv" + grid[cont].ToString());

                    if (tabla.Contains("WHERE"))
                    {
                        filtra = " and " + campofilt + " = " + valor;
                    }

                    if (tipo == 0)
                    {
                        query = "SELECT * FROM " + tabla + filtra;
                        if (valor != "")
                        {
                            rgv.MasterTableView.DataSource = genraldat.ConsultaSelected(query, empresa);
                        }
                    }
                    else if (tipo == 1)
                    {
                        var cmps = campofilt.Split(',');
                        var valors = valor.Split(',');
                        string filt = "";
                        string and = "";

                        for (int i = 0; i <= cmps.Count() - 1; i++)
                        {
                            filt += and + cmps[i] + "='" + valors[i] + "'";
                            and = " and ";
                        }

                        filtra = " WHERE " + filt;
                        if (tabla.Contains("WHERE"))
                        {
                            filtra = " and " + filt;
                        }
                        query = "SELECT " + tabla + filtra;
                        if (valor != "")
                        {
                            rgv.MasterTableView.DataSource = genraldat.ConsultaSelected(query, empresa);
                        }
                    }


                    rgv.DataBind();
                    Session["ConsulWher"] = campofilt + "=" + valor;
                    TabGrill += sep + query + "/" + grid[cont].ToString();
                    cont += 1;
                    sep = ";";
                }
            }
            Session["TabGrill"] = TabGrill;
        }

        public void RadgvCargarGrillaVali(string tablas, string grillas, string campofilt, string valor, int tipo, int SqlCompleto)
        {


            var tbl = tablas.Split(':');
            var grid = grillas.Split(',');
            int cont = 0;
            string TabGrill = "";
            string sep = "";
            string query = "";
            foreach (string tabla in tbl)
            {
                RadGrid rgv = (RadGrid)FindControl("rgv" + grid[cont].ToString());

                if (SqlCompleto == 1)
                {
                    query = tabla;
                    rgv.MasterTableView.DataSource = genraldat.ConsultaSelected(query, empresa);
                }
                else
                {
                    if (tipo == 0)
                    {
                        query = "SELECT * FROM " + tabla + " where " + campofilt + "=" + valor;
                        rgv.MasterTableView.DataSource = genraldat.ConsultaSelected(query, empresa);
                    }
                    else if (tipo == 1)
                    {
                        query = "SELECT " + tabla + " where " + campofilt + "=" + valor;
                        rgv.MasterTableView.DataSource = genraldat.ConsultaSelected(query, empresa);
                    }
                }
                rgv.DataBind();
                if (campofilt.Trim() != "")
                {
                    Session["ConsulWher"] = campofilt + "=" + valor;
                }
                else
                {
                    Session["ConsulWher"] = "";
                }
                TabGrill += sep + query + "/" + grid[cont].ToString();
                cont += 1;
                sep = ";";
            }

            Session["TabGrill"] = TabGrill;
        }

        public void RadgvCargarGrillaVali(string tablas, string grillas, string campofilt, string valor, int tipo, int SqlCompleto, string RegBanco)
        {

            var tbl = tablas.Split(':');
            var grid = grillas.Split(',');
            var ValBco = RegBanco.Split(',');
            int cont = 0;

            RadGrid rgv = (RadGrid)FindControl("rgv" + grid[cont].ToString());
            DataSet DtCheque = new DataSet();
            DtCheque.Tables.Add("MOVDET");

            DtCheque = genraldat.ConsultaSelected(tablas, empresa);
            DtCheque.Tables[0].TableName = "MOVDET";
            if (DtCheque.Tables["MOVDET"].Rows.Count > 0)
            {
                var TotOblig = DtCheque.Tables["MOVDET"].Compute("SUM(MDE_VALOR)", "MDE_TMVTO = 'D'");
                Decimal ValOblig = Convert.ToDecimal(TotOblig);

                DataRow Dr = DtCheque.Tables["MOVDET"].NewRow();
                Dr["COD_CUENTA"] = ValBco[0];
                Dr["MDE_CONCEP"] = ValBco[1];
                Dr["TERCERO"] = ValBco[2];
                Dr["FILE_NUM"] = "";
                Dr["MDE_DOCRE1"] = "";
                Dr["MDE_DOCRE2"] = "";
                Dr["MDE_TMVTO"] = "C";
                Dr["MDE_VALOR"] = ValOblig;
                Dr["LNA"] = "ULS";
                Dr["CEN_COSTO"] = "01";
                Dr["SUB_COSTO"] = "";
                Dr["CIUDAD"] = "BOG";
                Dr["CIT"] = "";
                Dr["COD_PRE"] = "";
                Dr["DOCUMENTO"] = "";
                Dr["NUMERO_CPB"] = "";
                Dr["NUM_ITEM"] = 0;

                DtCheque.Tables["MOVDET"].Rows.Add(Dr);
                rgv.MasterTableView.DataSource = DtCheque.Tables["MOVDET"];

            }

            rgv.DataBind();
            Session["TabGrillNoSQL"] = DtCheque.Tables["MOVDET"];
        }



        public int buscardocumento(string where)
        {
            int valor = 0;
            foreach (string ncampoauto in CampoAutoincrental)
            {


                DataSet DSA = new DataSet();


                if (contcrement == 1)
                {
                    DSA = genraldat.ConsultGen(ntabla, "top(1)" + ncampoauto, where + " order by " + ncampoauto + " desc", empresa);
                }


                if (DSA.Tables.Count > 0)
                {
                    if (DSA.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in DSA.Tables[0].Rows)
                        {
                            if (row[0] != null)
                                valor = int.Parse(row[0].ToString());

                        }

                    }
                }
            }
            return valor;
        }


        protected void RadgvGeneralGrid_ItemCommand(object sender, GridCommandEventArgs e)
        {

            contcrement = 1;
            int conti = 1;
            valorllavesreglog = "";
            valorllavesreglogtipodoc = "";
            string campotipodoc = "";
            string valortiodoc = "";
            string campollav = "";
            string valortiodocreglogtipodoc = "";
            campoeqs = "";
            valoreqs = "";
            int tienecboKey = 0;
            if (!string.IsNullOrEmpty(TipoDocument) && Session["buscar"] == null)
            {
                var tipodocu = TipoDocument.Split(':');
                string nomCampDcto = "cbo" + tipodocu[0].ToString();
                Control c = contr.FindControl(nomCampDcto);
                if (c != null)
                {
                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                    {
                        RadComboBox ctrlcbo = (RadComboBox)c;
                        string WValue = ctrlcbo.SelectedValue.ToString().Trim();
                        campotipodoc = tipodocu[0].ToString() + "," + tipodocu[1].ToString();
                        valortiodoc = "'" + WValue + "',(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                        valortiodocreglogtipodoc = "'" + WValue + " '+(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                        tienecboKey = 1;
                        valorllavesreglogtipodoc = " + " + valortiodocreglogtipodoc + " ";
                    }
                }
                else
                {
                    campotipodoc = tipodocu[1].ToString();
                    valortiodoc = "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                    valorllavesreglogtipodoc = " + " + valortiodoc + " ";
                }
            }


            if (!ModeNew)
            {
                RadGrid rgv = new RadGrid();
                rgv = ((Telerik.Web.UI.RadGrid)(sender));
                string strvalues = "";
                string separVal = "";

                string filtro = "";
                //int validaIncremen = 0;
                string idkey = "";
                string idkeyincrem = "";
                separ = "";
                string Condi = "";
                string condigen = "";

                ntabla = rgv.ID.Substring(3).ToString();

                if (e.CommandName == "EditAll")
                {
                    IList<ComboDTO> listallaves = new List<ComboDTO>();

                    if (Session["idCabeza"] == null || Session["idCabeza"].ToString() == "")
                    {
                        Session["idCabeza"] = obtenerDtollave(contr);
                    }


                    if (Session["idCabeza"].ToString() != "")
                    {
                        if (e.Item is GridDataItem)
                        {

                            foreach (GridDataItem ditem in rgv.Items)
                            {
                                valorllavesreglog = "";
                                RadCheckBox chkDel = (ditem["ChkDel"].Controls[0]) as RadCheckBox;
                                //  ******   Revisar el item si esta marcado para eliminacion  **********************
                                //campos = "";
                                campollav = "";
                                if (filtro == "")
                                {
                                    foreach (string keysname in rgv.MasterTableView.DataKeyNames)
                                    {

                                        idkey = ditem.GetDataKeyValue(keysname).ToString().Trim();
                                        string cs = "'";

                                        if (!CampoAutoincrental.Contains(keysname))
                                        {
                                            valorllavesreglog += idkey + " ";
                                        }

                                        if (tienecboKey == 1)
                                        {
                                            var WNomcamp = campotipodoc.Split(',');
                                            var WValcamp = valortiodoc.Split(',');

                                            if (WNomcamp[0] == keysname)
                                            {
                                                idkey = WValcamp[0];
                                                cs = "";
                                                //valorllavesreglog+= idkey + " ";
                                            }

                                            if (WNomcamp[1] == keysname)
                                            {
                                                idkey = WValcamp[1];
                                                cs = "";
                                                //valorllavesreglog+= idkey + " ";
                                            }
                                        }
                                        else
                                        {
                                            if (campotipodoc == keysname)
                                            {
                                                idkey = valortiodoc;
                                                cs = "";

                                            }
                                        }

                                        foreach (string ncampoauto in CampoAutoincrental)
                                        {
                                            if (ncampoauto == keysname)
                                            {
                                                if (chkDel.Checked != true)
                                                {
                                                    int val = contcrement;
                                                    idkeyincrem = val.ToString();
                                                    cs = "";
                                                    contcrement += 1;
                                                    conti += 1;
                                                }

                                                //idkey = idkeyincrem;
                                            }
                                        }
                                        if (idkey == "")
                                        {
                                            idkey = idkeyincrem;
                                        }

                                        filtro += Condi + keysname + "=" + cs + idkey + cs;
                                        Condi = " AND ";
                                        //if (rgv.MasterTableView.Columns[0].HeaderText.ToString() != keysname)
                                        //{
                                        DataColumn col = new DataColumn(keysname);


                                        string CAMPOINCRE = CampoAutoincrental[0].ToString();
                                        if (CAMPOINCRE == keysname)
                                        {
                                            strvalues += separ + cs + idkeyincrem.ToString().Replace(",00", "").Trim() + cs;
                                        }
                                        else
                                        {
                                            strvalues += separ + cs + idkey.ToString().Replace(",00", "").Trim() + cs;
                                        }

                                        campollav += separ + keysname.ToString().Trim();
                                        separ = ",";
                                        //}
                                    }
                                }


                                //RadNumericTextBox txtn = ditem[columna.UniqueName].Controls[0] as RadNumericTextBox;
                                if (chkDel.Checked == true)
                                {
                                    RBorra = 1;
                                    if (filtro != "")
                                    {
                                        filtroI += condigen + "(" + filtro + ")";
                                        filtro = "";
                                        Condi = "";
                                        strvalues = "";
                                        separ = "";
                                        conti = conti - 1;
                                    }
                                    condigen = " OR ";
                                }
                                else
                                {
                                    campos = "";
                                    campos = campollav;
                                    RBorra = 0;

                                    foreach (GridTemplateColumn columna in rgv.Columns)
                                    {
                                        if (columna.DataField != "")
                                        {
                                            DataColumn col = new DataColumn(columna.UniqueName);
                                            if (rgv.MasterTableView.DataKeyNames.Contains(col.ColumnName))
                                            {
                                                col.ReadOnly = true;
                                            }
                                            else
                                            {
                                                var prueba = ditem[columna.UniqueName];
                                                //dt1.Columns.Add(col);
                                                //string prueba = ditem[columna.UniqueName].Controls[0].GetType().ToString();
                                                if (ditem[columna.UniqueName].Controls[0].GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                                                {
                                                    RadNumericTextBox txtn = ditem[columna.UniqueName].Controls[0] as RadNumericTextBox;
                                                    //if (!rgv.MasterTableView.DataKeyNames.Contains(columna.UniqueName.ToString().Trim())) 
                                                    //{

                                                    if (txtn.Text.Trim() == "")
                                                    {
                                                        txtn.Text = "0";
                                                    }

                                                    strvalues += separ + "'" + txtn.Text.ToString().Replace(",00", "").Trim().Replace(",", ".") + "'";
                                                    campos += separ + columna.UniqueName.ToString().Trim();
                                                    separ = ",";
                                                    //}
                                                }
                                                else if (ditem[columna.UniqueName].Controls[0].GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                                                {
                                                    RadTextBox txt = ditem[columna.UniqueName].Controls[0] as RadTextBox;
                                                    //if (!rgv.MasterTableView.DataKeyNames.Contains(columna.UniqueName.ToString().Trim()))
                                                    //{
                                                    strvalues += separ + "'" + txt.Text.ToString().Replace(",00", "").Trim() + "'";
                                                    campos += separ + columna.UniqueName.ToString().Trim();
                                                    separ = ",";
                                                    //}
                                                }
                                                else if (ditem[columna.UniqueName].Controls[0].GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                                                {

                                                    RadComboBox cmb = ditem[columna.UniqueName].Controls[0] as RadComboBox;
                                                    //if (!rgv.MasterTableView.DataKeyNames.Contains(columna.UniqueName.ToString().Trim()))
                                                    //{

                                                    if (cmb.SelectedValue == "")
                                                    {
                                                        if (Camposdtremplazo != null && Camposdtremplazo != "")
                                                        {
                                                            var SepTabla = Camposdtremplazo.Split(';');
                                                            string divid = ":";
                                                            foreach (string i in SepTabla)
                                                            {
                                                                if (SepTabla.Count() > 0)
                                                                {
                                                                    int iniindex = i.IndexOf(divid);
                                                                    int finindex = i.LastIndexOf(divid);
                                                                    int iniciar = finindex - iniindex;
                                                                    int length = i.Length - finindex;
                                                                    string tbl = i.Substring(iniciar, iniindex);
                                                                    //filtro = " where " + i.Substring(finindex + 1, length - 1) + "='" + 1 + "'";
                                                                }
                                                            }
                                                        }
                                                    }

                                                    if (cmb.ShowToggleImage == false)
                                                    {
                                                        RadComboBox cmb2 = ditem[columna.UniqueName].Controls[0] as RadComboBox;
                                                        strvalues += separ + "'" + cmb.Text.ToString().Replace(",00", "").Trim() + "'";
                                                        campos += separ + columna.UniqueName.ToString().Trim();
                                                        separ = ",";
                                                    }
                                                    else
                                                    {
                                                        strvalues += separ + "'" + cmb.SelectedValue.ToString().Replace(",00", "").Trim() + "'";
                                                        campos += separ + columna.UniqueName.ToString().Trim();
                                                        separ = ",";
                                                    }
                                                    //}
                                                }
                                                else if (ditem[columna.UniqueName].Controls[0].GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                                                {

                                                    RadDatePicker rdate = ditem[columna.UniqueName].Controls[0] as RadDatePicker;
                                                    //if (!rgv.MasterTableView.DataKeyNames.Contains(columna.UniqueName.ToString().Trim()))
                                                    //{
                                                    strvalues += separ + "'" + rdate.SelectedDate.Value.ToString("MM-dd-yyyy") + "'";
                                                    campos += separ + columna.UniqueName.ToString().Trim();
                                                    separ = ",";
                                                    //}
                                                }
                                                else if (ditem[columna.UniqueName].Controls[0].GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                                                {

                                                    RadDateTimePicker rdatet = ditem[columna.UniqueName].Controls[0] as RadDateTimePicker;
                                                    //if (!rgv.MasterTableView.DataKeyNames.Contains(columna.UniqueName.ToString().Trim()))
                                                    //{
                                                    strvalues += separ + "'" + rdatet.SelectedDate.Value.ToString("MM-dd-yyyy HH:mm:ss") + "'";
                                                    campos += separ + columna.UniqueName.ToString().Trim();
                                                    separ = ",";
                                                    //}
                                                }
                                                else if (ditem[columna.UniqueName].Controls[0].GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                                                {
                                                    RadTimePicker rtime = ditem[columna.UniqueName].Controls[0] as RadTimePicker;
                                                    //if (!rgv.MasterTableView.DataKeyNames.Contains(columna.UniqueName.ToString().Trim()))
                                                    //{
                                                    strvalues += separ + "'" + rtime.SelectedDate.Value.ToString() + "'";
                                                    campos += separ + columna.UniqueName.ToString().Trim();
                                                    separ = ",";
                                                    //}
                                                }
                                            }
                                        }
                                    }
                                    if (filtro != "")
                                    {
                                        filtroI += condigen + "(" + filtro + ")";
                                    }
                                    //filtroI = filtro ;
                                    condigen = " OR ";
                                    filtro = "";
                                    Condi = "";
                                    campoeqs = "";
                                    valoreqs = "";

                                    if (!string.IsNullOrEmpty(Equivalenciacab))
                                    {
                                        var camposeq = Equivalenciacab.Split(';');
                                        foreach (string cpmeqgr in camposeq)
                                        {

                                            var grillcampeq = cpmeqgr.Split(':');
                                            //string cpmeq = grillcampeq[1].ToString();
                                            var cmoqp = grillcampeq[1].Split(',');
                                            foreach (string cpmeq in cmoqp)
                                            {
                                                if ("rgv" + grillcampeq[0] == rgv.ID)
                                                {
                                                    Control c = contr.FindControl(cpmeq);
                                                    Control user = contr.FindControl("ASP.usercontrol_general_ascx");

                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                                                    {
                                                        RadComboBox ctrlcbo = (RadComboBox)c;
                                                        campoeqs += "," + cpmeq.Substring(3);
                                                        valoreqs += "," + "'" + ctrlcbo.SelectedValue + "'";
                                                    }

                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                                                    {
                                                        RadNumericTextBox ntxt = (RadNumericTextBox)c;
                                                        campoeqs += "," + cpmeq.Substring(4);
                                                        valoreqs += "," + "'" + ntxt.Text + "'";
                                                    }
                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                                                    {
                                                        RadTextBox txt = (RadTextBox)c;
                                                        campoeqs += "," + cpmeq.Substring(4);
                                                        valoreqs += "," + "'" + txt.Text + "'";
                                                    }
                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                                                    {
                                                        RadDatePicker datepik = (RadDatePicker)c;
                                                        campoeqs += "," + cpmeq.Substring(4);
                                                        valoreqs += "," + "'" + datepik.SelectedDate.ToString() + "'";
                                                    }

                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                                                    {
                                                        RadDateTimePicker datetime = (RadDateTimePicker)c;
                                                        campoeqs += "," + cpmeq.Substring(4);
                                                        valoreqs += "," + "'" + datetime.SelectedDate.ToString() + "'";
                                                    }
                                                }
                                            }
                                        }
                                    }


                                    strvaluesI += separVal + "(" + strvalues + valxdefe + valoreqs + ")";
                                    separVal = ",";
                                    strvalues = "";
                                    separ = "";


                                }       //  Sino esta marcado para eliminacion
                            }       //  fin foreach (GridDataItem ditem in rgv.Items)
                        }       //  fin if (e.Item is GridDataItem)
                                //  Fin Session(IdCabeza)
                    }
                }
            }
            campos = campos + campodefe + campoeqs;
        }




        protected void RadgvGeneralGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            //GridDataItem item = (GridDataItem)sender.SelectedItems[0];//get selected row
        }



        protected void RadgvGeneralGrid_ItemDeleted(object source, GridDeletedEventArgs e)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            String id = dataItem.GetDataKeyValue("ProductID").ToString();
            if (e.Exception != null)
            {
                e.ExceptionHandled = true;
                //NotifyUser("Product with ID " + id + " cannot be deleted. Reason: " + e.Exception.Message);
            }
            else
            {
                //NotifyUser("Product with ID " + id + " is deleted!");
            }
        }


        protected void RadgvGeneral_Load(object sender, EventArgs e)
        {

        }

        protected virtual void RadgvGeneralGrid_PreRender(object sender, EventArgs e)
        {
            contpagevie += 1;
            RadGrid rgrid = (RadGrid)sender;
            RadAjaxManager manager = new RadAjaxManager();
            manager = RadAjaxManager.GetCurrent(Page);
            manager.AjaxSettings.Clear();  //lo comentareo ya que al registrar un control con scripmanager en otro pagina este borra los controles registrados y sales error hay que verificar si coloca inconveniente con la grilla de detalle LCC

            RadGrid rg = (RadGrid)FindControl(rgrid.ID);
            Session[rgrid.ID] = rg;
            Session["grid"] = rg;
            RadGrid RGEN = new RadGrid();
            RGEN = rgrid;


            if (rgrid.GetType().ToString().Equals("Telerik.Web.UI.RadGrid"))
            {
                foreach (var lstcamposbk in Globales.listaCboposbakAjaxSetting)
                {
                    if (lstcamposbk.Tipo == "D")
                    {
                        //TODOS LOS CONTROLES PARA QUE ENTREN DENTRO DE UNA VALIDACION SE DEBEN AGREGAR A  manager.AjaxSettings.AddAjaxSetting SI SE DESEA COLOCAR EL  RadAjaxLoadingPanel1 PARA QUE LOS CAMPOS NO HAGAN POSBACK Y SE BORREN
                        if (rgrid.Items.Count == 0)
                        {
                            var a = (rgrid.MasterTableView.GetBatchColumnEditor(lstcamposbk.NombreCampo) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
                            RadComboBox rcv = (RadComboBox)a;
                            if (rcv != null)
                            {
                                if (lstcamposbk.ResqSelechag == ("(D)") || lstcamposbk.ResqSelechag == ("(X)"))
                                {
                                    manager.AjaxSettings.AddAjaxSetting(rgrid.MasterTableView, rcv);
                                }
                                else
                                {
                                    string PRUEBA = rcv.ID;
                                    manager.AjaxSettings.AddAjaxSetting(RadMultiPage1, rcv);
                                }
                            }
                        }
                        else if (rgrid.Items.Count > 0)
                        {
                            for (int i = 0; i <= rgrid.Items.Count - 1; i++)
                            {
                                var l = (rgrid.MasterTableView);// GetBatchEditorContainer(dc.ColumnName)).Controls[0];//as GridTemplateColumn).ColumnEditor.ContainerControl.Controls[0];
                                GridTableView tvw = (GridTableView)l;
                                GridDataItem ditem = (GridDataItem)tvw.Items[i];
                                var c = ditem[lstcamposbk.NombreCampo].Controls[0];
                                RadComboBox ctrlcbo = (RadComboBox)c;
                                manager.AjaxSettings.AddAjaxSetting(RGEN.MasterTableView, ctrlcbo);
                            }
                            //manager.AjaxSettings.AddAjaxSetting(ctrlcbo,rgrid.MasterTableView);
                        }
                    }
                    if (lstcamposbk.Tipo == "C")
                    {

                        if (rgrid.Items.Count == 0)
                        {
                            var a = (rgrid.MasterTableView.GetBatchColumnEditor(lstcamposbk.NombreCampo) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
                                                                                                                                                                                                                                                                                                          //RadComboBox rcv = (RadComboBox)a;
                            RadTextBox ctrltxt = (RadTextBox)a;
                            if (ctrltxt != null)
                            {
                                if (lstcamposbk.ResqSelechag == ("(D)") || lstcamposbk.ResqSelechag == ("(X)"))
                                {
                                    manager.AjaxSettings.AddAjaxSetting(rgrid.MasterTableView, ctrltxt);
                                }
                                else
                                {
                                    string PRUEBA = ctrltxt.ID.ToString();
                                    manager.AjaxSettings.AddAjaxSetting(RadMultiPage1, ctrltxt);
                                }

                            }
                        }
                        else if (rgrid.Items.Count > 0)
                        {
                            for (int i = 0; i <= rgrid.Items.Count - 1; i++)
                            {
                                var l = (rgrid.MasterTableView);// GetBatchEditorContainer(dc.ColumnName)).Controls[0];//as GridTemplateColumn).ColumnEditor.ContainerControl.Controls[0];
                                GridTableView tvw = (GridTableView)l;
                                GridDataItem ditem = (GridDataItem)tvw.Items[i];
                                var c = ditem[lstcamposbk.NombreCampo].Controls[0];
                                RadTextBox ctrltxt = (RadTextBox)c;
                                manager.AjaxSettings.AddAjaxSetting(RGEN.MasterTableView, ctrltxt);
                            }
                        }
                    }
                    if (lstcamposbk.Tipo == "N")
                    {
                        if (rgrid.Items.Count == 0)
                        {
                            var a = (rgrid.MasterTableView.GetBatchColumnEditor(lstcamposbk.NombreCampo) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
                                                                                                                                                                                                                                                                                                          //RadComboBox rcv = (RadComboBox)a;
                            RadNumericTextBox ctrlNtxt = (RadNumericTextBox)a;
                            if (ctrlNtxt != null)
                            {
                                if (lstcamposbk.ResqSelechag == ("(D)") || lstcamposbk.ResqSelechag == ("(X)"))
                                {
                                    manager.AjaxSettings.AddAjaxSetting(rgrid.MasterTableView, ctrlNtxt);
                                }
                                else
                                {
                                    string PRUEBA = ctrlNtxt.ID.ToString();
                                    manager.AjaxSettings.AddAjaxSetting(RadMultiPage1, ctrlNtxt);
                                }

                            }
                        }
                        else if (rgrid.Items.Count > 0)
                        {
                            for (int i = 0; i <= rgrid.Items.Count - 1; i++)
                            {
                                var l = (rgrid.MasterTableView);// GetBatchEditorContainer(dc.ColumnName)).Controls[0];//as GridTemplateColumn).ColumnEditor.ContainerControl.Controls[0];
                                GridTableView tvw = (GridTableView)l;
                                GridDataItem ditem = (GridDataItem)tvw.Items[i];
                                var c = ditem[lstcamposbk.NombreCampo].Controls[0];
                                RadNumericTextBox ctrlNtxt = (RadNumericTextBox)c;
                                manager.AjaxSettings.AddAjaxSetting(RGEN.MasterTableView, ctrlNtxt);
                            }
                        }
                    }
                }

                DataSet ds = new DataSet();
                ds = Globales.DScaposvalidados;
                int controw = 0;

                if (ds != null)
                {
                    foreach (DataTable dt in ds.Tables)
                    {
                        foreach (DataColumn dc in dt.Columns)
                        {
                            foreach (DataRow dr in dc.Table.Rows)
                            {

                                if (rgrid.Items.Count == 0)
                                {
                                    var V = (rgrid.MasterTableView.GetBatchColumnEditor(dc.ColumnName).ContainerControl.Controls[0]);

                                    if (V.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                                    {
                                        RadTextBox rtb = (RadTextBox)V;
                                        if (rtb.Text.Trim() == "")
                                        {
                                            rtb.Text = dr[dc.ColumnName].ToString();
                                            rtb.DataBind();
                                        }
                                    }
                                    if (V.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                                    {

                                        RadNumericTextBox rtbn = (RadNumericTextBox)V;
                                        if (rtbn.Text.Trim() == "")
                                        {
                                            rtbn.Text = dr[dc.ColumnName].ToString();
                                            rtbn.Value = double.Parse(dr[dc.ColumnName].ToString());
                                            rtbn.DataBind();
                                        }
                                    }

                                    else if (V.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                                    {
                                        RadComboBox rcb = (RadComboBox)V;


                                        if (rcb.Text.Trim() == "")
                                        {
                                            var sepvalor = dr[dc.ColumnName].ToString().Split('-');
                                            RadComboBoxItem item = new RadComboBoxItem();
                                            if (sepvalor[0].ToString().Trim() != sepvalor[1].ToString().Trim())
                                            {
                                                item.Text = dr[dc.ColumnName].ToString();
                                            }
                                            else
                                            {
                                                item.Text = sepvalor[1].ToString();
                                            }

                                            item.Value = sepvalor[0].ToString();
                                            rcb.Items.Add(item);
                                            rcb.SelectedValue = sepvalor[0].ToString();
                                            // item.DataBind();
                                            //var PRUEBA = dr[dc.ColumnName];


                                            if (sepvalor[0].ToString().Trim() != sepvalor[1].ToString().Trim())
                                            {
                                                rcb.Text = dr[dc.ColumnName].ToString();
                                            }
                                            else
                                            {
                                                rcb.Text = sepvalor[1].ToString();
                                            }

                                            rcb.DataBind();
                                        }
                                    }
                                }
                                else if (rgrid.Items.Count > 0)
                                {
                                    var l = (RGEN);// GetBatchEditorContainer(dc.ColumnName)).Controls[0];//as GridTemplateColumn).ColumnEditor.ContainerControl.Controls[0];
                                    //var V = (l.MasterTableView.GetBatchColumnEditor(dc.ColumnName).ContainerControl.Controls[0]);
                                    //GridTableView tvw = (GridTableView)l;                      
                                    GridDataItem ditem = (GridDataItem)l.Items[controw];
                                    var c = ditem[dc.ColumnName].Controls[0];
                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                                    {
                                        RadTextBox ctrlcbo = (RadTextBox)c;
                                        ctrlcbo.Text = dr[dc.ColumnName].ToString().Trim();
                                    }
                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                                    {
                                        RadComboBox ctrlcbo = (RadComboBox)c;
                                        ctrlcbo.Text = dr[dc.ColumnName].ToString().Trim();
                                    }
                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                                    {
                                        RadNumericTextBox ctrlctxtn = (RadNumericTextBox)c;
                                        ctrlctxtn.Text = dr[dc.ColumnName].ToString().Trim();
                                        ctrlctxtn.Value = double.Parse(dr[dc.ColumnName].ToString().Trim());
                                    }

                                    //ctrlcbo.DataBind();
                                    //rgrid.DataBind();

                                }
                            }
                        }
                        controw += 1;
                    }
                    rgrid.DataSource = RGEN.DataSource;
                }

            }


            GridActual = rgrid.ID.ToString();

            if (GridActual != null)
            {
                RadGrid rge = (RadGrid)FindControl(GridActual);
                Session["GridActual"] = rge;
            }


            if (!string.IsNullOrEmpty(formula))
            {
                int index = 4;
                string myScript4 = "";
                string controvar = "";
                string controdemo = "";
                string controdefini = "";
                string resultfinal = "";
                string nuevoitem = "";

                rgrid.AllowCustomPaging = true;
                rgrid.VirtualItemCount = 1000;
                rgrid.DataSource = new List<object>();
                var arrcampos = campoformula.Split(',');


                foreach (GridItem item in rgrid.Items)
                {
                    foreach (FormulaDTO list in listformul)
                    {
                        string imputcmb = "";
                        if (list.tipo == "D")
                        {
                            imputcmb = "_Input";
                        }

                        var arrcam = list.Campos.Split(',');
                        //se  añade controles a variables
                        foreach (string variable in arrcam)
                        {
                            //string variablid = "";
                            string varial = "";

                            if (variable.Substring(0, 1) == "?")
                            {
                                //aqui se valida para que cargue el id de los controles de la cabeza
                                controvar += "var " + variable.Replace("?", "") + index + " =$get('ctl00_MainContent_" + variable.Replace("?", "") + "');";
                                varial = variable.Replace("?", "");
                            }
                            else
                            {
                                controvar += "var " + variable + index + " =$get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_ctl" + index.ToString().PadLeft(2, '0') + "_" + variable + "');";
                                varial = variable;
                            }

                            //se definen los controles con nuevas variables
                            controdefini += "Rtx" + varial + index + " = " + varial + index + ";";
                            string result1 = "";
                            //var form = list.Formula.Split(';');

                            var form = list.Formula.Split('§');
                            foreach (string frml in form)
                            {
                                string nfrml = frml;
                                string elseQ = "";
                                if (frml.Substring(0, 2) == "if")
                                {
                                    var elseindex = frml.Split('¬');
                                    if (elseindex.Count() > 1)
                                    {
                                        string mensaje = @"else {
                                var div = document.getElementById('Divmensaje');
                                div.textContent = '" + elseindex[1] + @"';
                                var text = div.textContent;
                                div.style.visibility = 'visible';}";
                                        elseQ = mensaje;
                                        nfrml = elseindex[0].ToString();
                                    }
                                    int Iniindex = nfrml.IndexOf("i") + 1;
                                    int abrecor = nfrml.LastIndexOf("{");
                                    int cierrcor = nfrml.LastIndexOf("}");


                                    var frmlstr = nfrml.Split('{');
                                    string condic = frmlstr[0].ToString().Replace(".", index + ".");
                                    string value = frmlstr[1].Replace("}", "");

                                    string[] operadores = { "+", "*", "-", "/" };
                                    string[] Cmpvalores = value.Split(operadores, StringSplitOptions.RemoveEmptyEntries);



                                    foreach (string ValCamp in Cmpvalores)
                                    {

                                        if (ValCamp.Contains("_Input"))
                                        {
                                            int poisciprefi = 3;
                                            if (ValCamp.Substring(0, 1) == "N")
                                            {
                                                poisciprefi = 4;
                                            }

                                            if (ValCamp.Substring(poisciprefi, 1) == "?")
                                            {

                                                value = ValCamp.Substring(poisciprefi + 1).Replace("_Input.value", "");
                                                RadComboBox ctrld = (RadComboBox)contr.FindControl(value);
                                                value = "'" + ctrld.SelectedValue.ToString() + "'";
                                            }
                                            else
                                            {
                                                value = ValCamp.Substring(poisciprefi).Replace("_Input.value", "");
                                                var a = (rgrid.MasterTableView.GetBatchColumnEditor(value) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
                                                RadComboBox rcv = (RadComboBox)a;
                                                value = "'" + rcv.SelectedValue.ToString() + "'";
                                            }

                                            if (value.Trim() == "''")
                                            {
                                                value = "'0'";
                                            }
                                            value = frmlstr[1].Replace("}", "").Replace(ValCamp, value);
                                        }
                                    }
                                    //if (value.Substring(3, 1) == "?")
                                    if (value.Contains("?"))
                                    {
                                        value = value.Substring(4).Replace("_Input.value", "");
                                        RadComboBox ctrld = (RadComboBox)contr.FindControl(value);

                                        value = "'" + ctrld.SelectedValue.ToString() + "'";
                                    }

                                    result1 += condic + "{" + "document.getElementById('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_ctl" + index.ToString().PadLeft(2, '0') + "_" + list.Resultado + imputcmb + "').value = " + value.Replace(".value", index + ".value").Replace("?", "") + ";}" + elseQ + ";";
                                }
                                else
                                {
                                    result1 += "document.getElementById('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_ctl" + index.ToString().PadLeft(2, '0') + "_" + list.Resultado + imputcmb + "').value = " + frml.Replace(".value", index + ".value").Replace("?", "") + "; ";
                                }
                            }
                            controdemo += @"if (document.getElementById('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_ctl" + index.ToString().PadLeft(2, '0') + "_" + list.Resultado + imputcmb + @"') != null)
                            {" + result1 + "};";

                        }
                    }
                    index += 1;
                }

                string resultcondi = "";
                string result = "";
                string varibresult = "";

                //************----INICIO ---- EN ESTE ESPACIO SE VALIDAN SOLO LAS FORMULAS QUE VIENEN DESDE TAB VALIDA///***********
                foreach (FormulaDTO list in listformul)
                {
                    string variabledef = "";
                    string varasig = "";


                    string condipanel = "ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + "panel";
                    nuevoitem = "var cell; var id=sender._clientID;  var conpanel =sender.get_element().parentNode.parentNode;  if('ctl00_MainContent_UcGeneralGrid_'+id+'Panel'== conpanel.id){cell = sender.get_element().parentNode.parentNode.parentNode.parentNode.parentNode;}else{cell = sender.get_element().parentNode.parentNode.parentNode.parentNode;}  " + @"
                    var index = '-1'; 

                    if (index = '-1')
                    {
                        cont = ''
                    };";
                    var arrcam = list.Campos.Split(',');
                    string imputcmb = "";
                    if (list.tipo == "D")
                    {
                        imputcmb = "_Input";
                    }
                    foreach (string variable in arrcam)
                    {
                        //string variablid = "";
                        string varial = "";

                        if (variable.Substring(0, 1) == "?")
                        {
                            varial = "'ctl00_MainContent_" + variable.Replace("?", "") + "'";
                        }
                        else
                        {
                            varial = "'ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + variable.Replace("?", "") + "_" + variable.Replace(" ? ", "") + "'";
                        }


                        variabledef += " if ($get(" + varial + "+ cont) != null)" + @"{
                     $get(" + varial + ").id = " + varial + @" + index;
                        };";
                    }


                    varibresult += " if ($get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado.Replace("_Input", "") + "_" + list.Resultado + imputcmb + "' + cont) != null)" + @"{
                     $get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado.Replace("_Input", "") + "_" + list.Resultado + imputcmb + "').id = 'ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + @"' + index;
                        };";


                    foreach (string variable in arrcam)
                    {
                        string varial = "";

                        if (variable.Substring(0, 1) == "?")
                        {
                            varial = "'ctl00_MainContent_" + variable.Replace("?", "") + "'";
                        }
                        else
                        {
                            varial = "'ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + variable.Replace("?", "").Replace("_Input", "") + "_" + variable.Replace(" ? ", "") + "'";
                        }


                        varasig += " var " + variable.Replace("?", "") + " = $get(" + varial + " + index);" + @"
                        if (" + variable.Replace("?", "") + " == null)" + @"
                        {
                            var " + variable.Replace("?", "") + @" = $get(" + varial + ");" + @"
                        };
                        Rtx" + variable.Replace("?", "") + @" = " + variable.Replace("?", "") + ";";
                    }


                    var form = list.Formula.Split('§');
                    foreach (string frml in form)
                    {
                        string nfrml = frml;
                        string elseQ = "";
                        if (frml.Substring(0, 2) == "if")
                        {
                            var elseindex = frml.Split('¬');
                            if (elseindex.Count() > 1)
                            {
                                string mensaje = @"else {
                                            var div = document.getElementById('Divmensaje');
                                            div.textContent = '" + elseindex[1] + @"';
                                            var text = div.textContent;
                                            div.style.visibility = 'visible';}";
                                elseQ = mensaje;
                                nfrml = elseindex[0].ToString();
                            }

                            int Iniindex = nfrml.IndexOf("i") + 1;
                            int abrecor = nfrml.LastIndexOf("{");
                            int cierrcor = nfrml.LastIndexOf("}");
                            var frmlstr = nfrml.Split('{');

                            string condic = frmlstr[0].ToString() + "{";


                            string value = "";
                            if (frmlstr.Count() > 1)
                            {
                                if (frmlstr[1].Contains("}"))
                                {
                                    value = frmlstr[1].Replace("}", "");
                                }
                                else
                                {
                                    value = frmlstr[1].ToString();
                                }
                            }


                            string[] operadores = { "+", "*", "-", "/" };
                            string[] Cmpvalores = value.Split(operadores, StringSplitOptions.RemoveEmptyEntries);

                            if (value.Contains("_Input"))//Substring(3, 1) == "?" ||value.Substring(3, 1) == "¿")
                            {

                                //foreach (string ValCamp in Cmpvalores)
                                //{

                                //    if (ValCamp.Contains("_Input"))
                                //    {
                                //        value = ValCamp.Substring(2 + 1).Replace("_Input.value", "");
                                //        var a = (rgrid.MasterTableView.GetBatchColumnEditor(value) as GridTemplateColumnEditor).ContainerControl.Controls[0];
                                //        RadComboBox rcv = (RadComboBox)a;
                                //        value = "'" + rcv.SelectedValue.ToString() + "'";

                                //        if (value.Trim() == "''")
                                //        {
                                //            value = "0";
                                //        }
                                //        value = frmlstr[1].Replace("}", "").Replace(ValCamp, value);
                                //    }
                                //}

                                foreach (string ValCamp in Cmpvalores)
                                {

                                    if (ValCamp.Contains("_Input"))
                                    {
                                        int poisciprefi = 3;
                                        if (ValCamp.Substring(0, 1) == "N")
                                        {
                                            poisciprefi = 4;
                                        }

                                        if (ValCamp.Substring(poisciprefi, 1) == "?")
                                        {

                                            value = ValCamp.Substring(poisciprefi + 1).Replace("_Input.value", "");
                                            RadComboBox ctrld = (RadComboBox)contr.FindControl(value);
                                            value = "'" + ctrld.SelectedValue.ToString() + "'";
                                        }
                                        else
                                        {
                                            value = ValCamp.Substring(poisciprefi).Replace("_Input.value", "");
                                            var a = (rgrid.MasterTableView.GetBatchColumnEditor(value) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
                                            RadComboBox rcv = (RadComboBox)a;
                                            value = "'" + rcv.SelectedValue.ToString() + "'";
                                        }

                                        if (value.Trim() == "''")
                                        {
                                            value = "'0'";
                                        }
                                        value = frmlstr[1].Replace("}", "").Replace(ValCamp, value);
                                    }
                                }



                                if (list.validacampo != null)
                                {
                                    var SepTabla = list.validacampo.Split(';');
                                    foreach (string i in SepTabla)
                                    {
                                        string divid = ":";
                                        string cmp = "";
                                        string sep = ",";
                                        string listacampo = "";
                                        string alias = "";
                                        int iniindex = i.IndexOf(divid);
                                        int finindex = i.LastIndexOf(divid);
                                        int iniciar = finindex - iniindex;
                                        int length = i.Length - finindex;
                                        string tbl = i.Substring(iniciar, iniindex);
                                        cmp = i.Substring(iniindex + 1, length - 1);
                                        listacampo += sep + tbl;
                                        var campovis = cmp.Split(',');
                                        var campoalias = campovis[1].ToString();

                                        alias = campoalias;

                                        if (value.ToString().Trim() != "")
                                        {
                                            string consulta = "select " + campoalias.ToString() + " from " + tbl.Substring(3) + " where " + campovis[0].ToString() + "=" + value;

                                            GeneralDAO genraldat = new GeneralDAO();
                                            DataSet ds = genraldat.ConsultaSelected(consulta, empresa);
                                            DataTable dtselec = ds.Tables[0];

                                            DataTable dt = dtselec;
                                            if (dt.Rows.Count == 1)
                                            {
                                                //for (int j = 0; j <= dt.Rows.Count - 1; j++)
                                                //{
                                                DataColumn colum = dt.Columns[0];
                                                DataRow row = dt.Rows[0];
                                                value = row[0].ToString();
                                                string ncolumna = colum.ColumnName.ToString();
                                                //}
                                            }
                                            else
                                            {
                                                value = "''";
                                            }
                                        }
                                    }
                                }
                            }

                            result += " var resul" + list.Resultado + " = document.getElementById('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + "'+index);" + @"
                            if (resul" + list.Resultado + @" == null)
                            {
                                var resul" + list.Resultado + " = document.getElementById('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + "'+index);" + @"
                            }";

                            if (value == "")
                            {
                                resultcondi += condic + ";}" + elseQ;
                            }
                            else
                            {


                                if (list.tipo_valid != null)
                                {
                                    value = list.tipo_valid + "(" + value + ")";
                                }

                                resultcondi += condic + "resul" + list.Resultado + ".value = " + value.Replace("?", "") + ";}" + elseQ + ";";
                            }

                        }
                        else
                        {

                            var frmlstr = nfrml;
                            string value = frmlstr;

                            result += " var resul" + list.Resultado + "  = document.getElementById('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + "'+index);" + @"
                            if (resul" + list.Resultado + @" == null)
                            {
                                var resul" + list.Resultado + " = document.getElementById('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + "'+index);" + @"
                            }";

                            string resulgen = "";


                            if (value.Contains("_Input") && !value.Contains(";"))
                            {
                                resulgen =
                               "resul" + list.Resultado + ".parentNode.parentNode.parentNode.parentNode.parentNode.control._value = " + value.Replace("?", "").Replace(".value", ".parentNode.parentNode.parentNode.parentNode.parentNode.control._value") + ";" + @"
                                resul" + list.Resultado + ".parentNode.parentNode.parentNode.parentNode.parentNode.control._text = " + value.Replace("?", "").Replace(".value", ".parentNode.parentNode.parentNode.parentNode.parentNode.control._text") + @";  
                                resul" + list.Resultado + ".parentNode.parentNode.parentNode.parentNode.parentNode.control._clientState = " + value.Replace("?", "").Replace(".value", @".parentNode.parentNode.parentNode.parentNode.parentNode.control._clientState") + @";
                                var combo =resul" + list.Resultado + @".parentNode.parentNode.parentNode.parentNode.parentNode.control; 
                                combo.requestItems(" + value.Replace("?", "").Replace(".value", ".parentNode.parentNode.parentNode.parentNode.parentNode.control._text") + @", true);";
                            }

                            resultcondi += resulgen + " resul" + list.Resultado + ".value = " + value.Replace("?", "") + ";";
                        }
                    }
                    resultfinal = nuevoitem + variabledef + varibresult + varasig + result + resultcondi;
                }
                ///************----FIN ----   AQUI FINALIZA VALIDACION DE FORMULAS QUE VIENEN DESDE TAB VALIDA///***********



                //-------------------------------------------------------------------------------------------------------------------


                ///*********INICIO ---EN ESTE ESPACIO INICIA EL PROCESO PARA TOTALIZAR LA GRILLA///************************

                // Aqui se valida si la grilla se totaliza///***********************************//////// 
                string mytotal = "";
                if (!string.IsNullOrEmpty(totalizar))
                {

                    var condiciones = totalizar.Trim().Split(':');



                    foreach (string cond in condiciones)
                    {
                        string[] separcond = new string[2];// = totliz[2].ToString().Split('=');
                        var totliz = cond.Trim().Split(';');
                        string condiontot = "";
                        string condiosele = "";
                        string condivarial = "";
                        string condivarialEDIT = "";
                        if (totliz.Count() > 2)
                        {
                            //string toli = totliz[2].ToString().Replace("=", ",");

                            string operador = " == ";
                            //SE DEBE IDENTIFICAR LAS OPERACIONES MATEMATICAS PARA SEPARAR LOS CAMPOS

                            //string[] separcondw= new string[2];


                            if (totliz[2].ToString().Contains("!="))
                            {
                                operador = " != ";
                                separcond = totliz[2].ToString().Split('=');
                            }
                            else if (totliz[2].ToString().Contains("="))
                            {
                                operador = " == ";
                                separcond = totliz[2].ToString().Split('=');
                            }
                            else if (totliz[2].ToString().Contains(">"))
                            {
                                operador = " > ";
                                separcond = totliz[2].ToString().Split('>');
                            }
                            else if (totliz[2].ToString().Contains("<"))
                            {
                                operador = " < ";
                                separcond = totliz[2].ToString().Split('<');
                            }


                            //SE AGREGA PROCEDIMIENTO PARA SUMAR CUANDO ES EDICION

                            //foreach (GridItem item in rgrid.Items)
                            //{
                            //    foreach (FormulaDTO list in listformul)
                            //    {

                            if (rgrid.Items.Count > 0)
                            {
                                condivarialEDIT = @" 
for (var ei = 0; ei < " + rgrid.Items.Count + @"; ei++)
{
var indexgri= ei+4;
var lon = indexgri.toString();
var ncara=lon.length;
var ini='0';
if (ncara>1)
{
var ini='';
}
                                    var " + separcond[0].Replace("!", "").ToString() + " = $get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_ctl'+ini + indexgri +'_" + separcond[0].Replace("!", "").ToString() + @"');
                         
                         var consul =" + separcond[0].Replace("!", "").ToString() + ".value" + @"

                        if (consul " + operador + " '" + separcond[1].ToString() + @"')
                        {
                            var value = $get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_ctl'+ini + indexgri +'_" + totliz[0].ToString() + @"').value;
                            value = value.replace("","", """");
                            if (isNaN(value))
                            {
                                value = 0;
                            }
                            var valorfin= value.toString().replace(',','');
                            suma = parseInt(suma) + parseInt(valorfin);
                        };
};";

                            }

                            //FIN PROCEDIMIENTO PARA SUMAR CUANDO ES EDICION



                            //var separcond = totliz[2].ToString().Split('=');

                            condivarial = "var " + separcond[0].Replace("!", "").ToString() + " = $get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_" + separcond[0].Replace("!", "").ToString() + "_" + separcond[0].Replace("!", "").ToString() + @"' + index);
                            txt" + separcond[0].Replace("!", "").ToString() + " = " + separcond[0].Replace("!", "").ToString() + @";";
                            condiontot = @"
                            var consul = dataItems[i].get_cell(""" + separcond[0].Replace("!", "").ToString() + @""").innerText.replace(""\n"", """");

                        if (consul " + operador + " '" + separcond[1].ToString() + @"')
                        {
                            var value = dataItems[i].get_cell(""" + totliz[0].ToString() + @""").innerText.replace(""\n"", """");
                            value = value.replace("","", """");
                            if (isNaN(value))
                            {
                                value = 0;
                            }
                            var valorfin= value.toString().replace(',','');
                            suma = parseInt(suma) + parseInt(valorfin);
                        };
                    ";

                            condiosele = @"if (txt" + totliz[0].ToString() + @".value != """")
                             {
                                if (" + separcond[0].Replace("!", "").ToString() + @".value " + operador + " '" + separcond[1].ToString() + @"')
                                {
                                     var valorfinsel= txt" + totliz[0].ToString() + @".value.replace(',','').toString().replace(',','');
                                    suma = parseInt(suma) + parseInt(valorfinsel)
                                 }
                              }";
                        }
                        else
                        {
                            condiontot = @"var value =dataItems[i].get_cell(""" + totliz[0].ToString() + @""").innerText.replace(""\n"", """");
                            value = value.replace("","", """");
                            if (isNaN(value))
                            {
                                value = 0;
                            }
                            var valorfin= value.toString().replace(',','');
                            suma = parseInt(suma) + parseInt(valorfin);";
                        }
                        mytotal += @" 
                var suma = 0;
                        if ($get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + totliz[0].ToString() + "_" + totliz[0].ToString() + @"' + cont) != null) {
                            $get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + totliz[0].ToString() + "_" + totliz[0].ToString() + "').id = 'ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + totliz[0].ToString() + "_" + totliz[0].ToString() + @"' + index;
                        };

                        if ($get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + separcond[0].Replace("!", "").ToString() + "_" + separcond[0].Replace("!", "").ToString() + @"' + cont) != null) {
                            $get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + separcond[0].Replace("!", "").ToString() + "_" + separcond[0].Replace("!", "").ToString() + "').id = 'ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + separcond[0].Replace("!", "").ToString() + "_" + separcond[0].Replace("!", "").ToString() + @"' + index;
                        }





                var dataItems = $find('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + @"').get_masterTableView().get_dataItems();
                var " + totliz[0].ToString() + " = $get('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_" + totliz[0].ToString() + "_" + totliz[0].ToString() + @"' + index);
                txt" + totliz[0].ToString() + " = " + totliz[0].ToString() + @";
                " + condivarial + condivarialEDIT + @"
                for (var i = 0; i < dataItems.length; i++)
                {" +
                   condiontot + @"
                }           
               " + condiosele + @"
                document.getElementById('ctl00_MainContent_" + totliz[1].ToString() + "').value = parseInt(suma); ";
                    }
                }

                ///*********FIN ---AQUI FINALIZAR LA VALIDACION PARA TOTALIZAR  LA GRILLA///*****************************************





                myScript4 = @"<script type='text/javascript'>

        function pageLoad() {

            " + controvar + controdefini + @"
        };

        (function () {
            var demo = window.demo = {};
            demo.valueChanged = function (sender, args) {" +
                                    @"var div = document.getElementById('Divmensaje');
                div.style.visibility = 'hidden';" +
                                    controdemo + nuevoitem + resultfinal + mytotal + @"

            };" + @" demo.selectedIndexChanged = function(sender, args) {
                    " +
                                    @"var div = document.getElementById('Divmensaje');
                div.style.visibility = 'hidden';" +
                                     controdemo + nuevoitem + resultfinal + mytotal + @"
        }

     })();
    </script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "pageLoad", myScript4.Replace("?", ""));
            }


            string scrptbatch = "";

            varjsbath += "G" + rgrid.ID.ToString() + "= $find('ctl00_MainContent_UcGeneralGrid_" + rgrid.ID.ToString() + @"');";
            grillajsbath += separgridjs + "G" + rgrid.ID.ToString() + ".get_masterTableView()";
            separgridjs = ",";
            int prueba = RadMultiPage1.Controls.Count;
            varvalnew += "val" + rgrid.ID.ToString() + " = G" + rgrid.ID.ToString() + ".MasterTableView._dataItemsCreated; ";
            vcondivalnew += signoII + "val" + rgrid.ID.ToString() + " == true";
            signoII = " || ";

            if (RadMultiPage1.Controls.Count == contpagevie)
            {

                scrptbatch = @"<script type='text/javascript'>
            function onSaveButtonClick() {" + varjsbath + @"               
                 " + varvalnew + @"
                        var valinew;
                        if (" + vcondivalnew + @") {
                            valinew = false;
                            G" + rgrid.ID.ToString() + ".get_batchEditingManager().saveTableChanges([" + grillajsbath + @"]);
                        }
                        else {
                            valinew = true;
                        }
                        return valinew;
            };
             </script>";
                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "onSaveButtonClick", scrptbatch);

            }
        }


        public void RadgvGeneralGrid_BatchEditCommand(object sender, Telerik.Web.UI.GridBatchEditingEventArgs e)
        {
            bool crearcadena = true;
            string valorllavesreglog = "";
            string valorllavesreglogtipodocb = "";
            IList<CboposbakAjaxSettingDTO> ListAjaxSetting = Globales.listaCboposbakAjaxSetting;

            //se pregunta si se debe validar la grilla antes de cargar la informacion
            if (validaformulagrid)
            {
                RadGrid rgval = (RadGrid)sender;
                DataTable dtt = new DataTable();
                dtt.TableName = rgval.ID.Substring(3);
                string mensaje = "";
                //Hashtable hashTablecolum14 = new Hashtable();
                //  hashTablecolum14 =e.Commands[0].NewValues;
                foreach (string namekey in rgval.MasterTableView.DataKeyNames)
                {
                    //hashTablecolum14.Add(namekey.ToString(), "1");
                    dtt.Columns.Add(namekey.ToString(), typeof(object));
                }

                foreach (DictionaryEntry var in e.Commands[0].NewValues)
                {
                    dtt.Columns.Add(var.Key.ToString(), typeof(object));
                }



                //creamos las columnas en la tabla
                DataRow myRow;
                //foreach (string name in rgval.MasterTableView.DataKeyNames)
                //{

                IList<ComboDTO> listallavesvalgrid = new List<ComboDTO>();
                listallavesvalgrid = obtenerDtollave(contr);
                var namescolum = listallavesvalgrid[0].Descrip.Split(',');
                var valuescolum = listallavesvalgrid[0].Valor.Split(',');
                int conval = 0;


                for (int i = 0; i < e.Commands.Count; i++)
                {
                    Hashtable hashTable = e.Commands[i].NewValues;
                    myRow = dtt.NewRow();

                    foreach (string namecol in namescolum)
                    {
                        myRow[namecol] = valuescolum[conval].ToString();
                        conval = +1;
                    }

                    foreach (DictionaryEntry var in hashTable)
                    {

                        if (var.Value.ToString() == "Selecione..." || var.Value == null)
                        {
                            myRow[var.Key.ToString()] = "";
                        }
                        else
                        {
                            if (var.Key.ToString() == "ChkDel")
                            {
                                myRow[var.Key.ToString()] = false;
                            }
                            else
                            {
                                myRow[var.Key.ToString()] = var.Value;
                            }

                        }
                    }
                    dtt.Rows.Add(myRow);
                }
                mensaje = validaformulariogrid(dtt);

                if (!string.IsNullOrEmpty(mensaje))
                {
                    crearcadena = false;
                    ModeNew = false;
                    RadNotificationMensajesgrd.Animation = NotificationAnimation.Slide;
                    RadNotificationMensajesgrd.Title = "Validar datos";
                    RadNotificationMensajesgrd.ContentIcon = "warning";
                    RadNotificationMensajesgrd.Text = mensaje;
                    RadNotificationMensajesgrd.Show(mensaje);
                    dtTvalgrid = dtt;
                    rgval.DataSource = dtt;

                    //rgval.MasterTableView.DataSource = dtt;

                    //rgval.DataBind();
                    //return;

                }
            }


            //aqui se empieza a crear la cadena siempre y cuando la infomacion no tenga problemas segun la validacion validaformulariogrid
            if (crearcadena == true)
            {

                campoeqs = "";
                valoreqs = "";
                if (e.Commands.Count == 0)
                {
                    //GuardarInfoform();
                }
                else
                {
                    string campotipodoc = "";
                    string valortiodoc = "";
                    string sepcampxdef = "";
                    string valortiodocreglogtipodoc = "";

                    if (!string.IsNullOrEmpty(TipoDocument) && Session["buscar"] == null)
                    {
                        var tipodocu = TipoDocument.Split(':');
                        string nomCampDcto = "cbo" + tipodocu[0].ToString();
                        Control c = contr.FindControl(nomCampDcto);
                        if (c != null)
                        {
                            if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                            {
                                RadComboBox ctrlcbo = (RadComboBox)c;
                                string WValue = ctrlcbo.SelectedValue.ToString().Trim();
                                campotipodoc = tipodocu[0].ToString() + "," + tipodocu[1].ToString();
                                valortiodoc = "'" + WValue + "',(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                                valortiodocreglogtipodoc = "'" + WValue + " '+(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";

                            }
                        }
                        else
                        {
                            campotipodoc = tipodocu[1].ToString();
                            valortiodoc = "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                            valortiodocreglogtipodoc = valortiodoc;
                        }
                    }


                    RadGrid rgv = new RadGrid();
                    rgv = ((Telerik.Web.UI.RadGrid)(sender));

                    if (rgv.Items.Count > 0)
                    {
                        GridEditableItem editer = rgv.Items[0] as GridEditableItem;
                        editer.FireCommandEvent("EditAll", String.Empty);
                        if (campos != "" || strvaluesI != "" || filtroI != "")
                        {
                            string result = genraldat.contrucInsertarDatos(campos, strvaluesI, ntabla, filtroI, "", valortiodoc, "");
                            campoeqs = "";
                            valoreqs = "";
                            resultdet += result + " ";
                        }

                        campos = "";
                        strvaluesI = "";
                        ntabla = "";
                        filtroI = "";
                        Ngrillas = Ngrillas.Replace("," + rgv.ID.ToString(), "").Replace(rgv.ID.ToString() + ",", "").Replace(rgv.ID.ToString(), "");
                    }

                    if (CampXDefect != null)
                    {
                        var camposXdefecto = CampXDefect.Split(';');
                        foreach (string qst in camposXdefecto)
                        {
                            string valordf = "";
                            sepcampxdef = ",";
                            var campos = qst.Split('=');
                            campodefe += sepcampxdef + campos[0].ToString();
                            //valxdefe += sepcampxdef + "'" + campos[1].ToString() + "'";

                            if (campos[1].ToString() == "?D")
                            {
                                var nfecha = FechaProceso.Split(';');
                                Control cgen = contr.FindControl("UcGeneralControl");

                                RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                                DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);
                                valordf = Feproceso.ToString("yyyyMMdd");

                            }
                            else if (campos[1].ToString() == "?M")
                            {
                                var nfecha = FechaProceso.Split(';');

                                Control c = contr.FindControl("Rdte" + nfecha[0]);
                                if (c == null)
                                {
                                    Control cgen = contr.FindControl("UcGeneralControl");

                                    RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                                    DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);
                                    valordf = Feproceso.Month.ToString().PadLeft(2, '0');
                                }
                            }
                            else if (campos[1].ToString() == "?Y")
                            {
                                var nfecha = FechaProceso.Split(';');

                                Control c = contr.FindControl("Rdte" + nfecha[0]);
                                if (c == null)
                                {
                                    Control cgen = contr.FindControl("UcGeneralControl");
                                    RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                                    DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);
                                    valordf = Feproceso.Year.ToString();
                                }
                            }
                            else
                            {
                                valordf = campos[1].ToString();
                            }
                            valxdefe += sepcampxdef + "'" + valordf + "'";
                        }
                    }

                    string strvalues = "";
                    string separVal = "";
                    string strvaluesIB = "";
                    string camposB = "";
                    string filtro = "";
                    string filtroIB = "";
                    string condigen = "";
                    string Condi = "";
                    //int ivau = 0;
                    //string valconsetipdoc = "";
                    string ntablaB = rgv.ID.Substring(3).ToString();

                    string idca = rgv.MasterTableView.Columns[0].HeaderText.ToString();
                    IList<ComboDTO> listallaves = new List<ComboDTO>();
                    //if (Session["idCabeza"] == null || Session["idCabeza"].ToString() == "")
                    //{
                    listallaves = obtenerDtollave(contr);
                    //}
                    //else
                    //{
                    //    listallaves=(List<ComboDTO>)Session["idCabeza"];
                    //}


                    if (listallaves.Count > 0)
                    {
                        DataSet DS = new DataSet();
                        string Tablcabeza = Session["Ntabla"].ToString();
                        for (int i = 0; i < e.Commands.Count; i++)
                        {

                            GridDataItem item = (GridDataItem)e.Commands[i].Item;
                            Hashtable arrayn = e.Commands[i].NewValues;
                            Hashtable arrayo = e.Commands[i].OldValues;

                            // SE VALIDA SI EL PRIMER CAMPO DE UN REGISTRO DE LA GRILLA ESTA VACIO  QUIERE DECOR QUE NO SE INGRESO INFORMACION EN LA FILA.. POR LO TANTO ESTO OMITIRA TODA LA FILA Y NO INSERTARA DICHA INFORMACION AUQNYUE EN EL RESTO DE LOS CAMPOS SE HALLA INGRESADO DATOS 
                            ArrayList list = new ArrayList();
                            ICollection list2 = arrayn.Values;
                            var RayList = new ArrayList(list2);
                            if (string.IsNullOrEmpty(RayList[0].ToString()))
                            {
                                continue;

                            }



                            string upvalues = "";
                            camposB = "";
                            string separ = "";
                            //string vacio = "";
                            //filtro = "";
                            strvalues = "";

                            //foreach (DictionaryEntry elemento0 in arrayn)
                            //{

                            camposB += listallaves[0].Descrip.ToString();//separ + rgv.MasterTableView.Columns[0].HeaderText.ToString();
                            if (camposB == campotipodoc)
                            {
                                strvalues += valortiodoc; //separ + "" + Session["idCabeza"].ToString().Trim() + "'";
                                valorllavesreglogtipodocb = " + " + valortiodocreglogtipodoc + " ";
                            }
                            else
                            {
                                valorllavesreglog = listallaves[0].Valor.ToString() + " ";
                                strvalues += listallaves[0].Valor.ToString(); //separ + "" + Session["idCabeza"].ToString().Trim() + "'";
                            }



                            separ = ",";
                            var dictionary = new Dictionary<string, int>();
                            //dictionary=arrayn;
                            var items = from pair in dictionary
                                        orderby pair.Value ascending
                                        select pair;
                            //item .AD


                            foreach (DictionaryEntry elementn in arrayn)
                            {

                                var value = elementn.Value;
                                var ncampo = elementn.Key;




                                //////se agregar proceso para validar los combox que se ingresaron en el manager ajaxsettin ya que estos toman como valor el texo y no el selecvalue para estos casos el value debe ir en el texto de radcombobox
                                IList<CboposbakAjaxSettingDTO> ListAdees = new List<CboposbakAjaxSettingDTO>();


                                if (ListAjaxSetting.Count > 0)
                                {
                                    for (int h = 0; h < ListAjaxSetting.Count(); h++)
                                    {
                                        if (ListAjaxSetting[h].NombreCampo.ToString() == elementn.Key.ToString() && ListAjaxSetting[h].Tipo == "D")
                                        {
                                            int iniindex = elementn.Value.ToString().IndexOf("-");
                                            int finindex = elementn.Value.ToString().LastIndexOf("-");
                                            int iniciar = finindex - iniindex;
                                            if (finindex != -1)
                                            {
                                                value = elementn.Value.ToString().Substring(iniciar, finindex);
                                            }
                                        }
                                    }
                                }
                                ///////fin validacion de que estan dentro de ajax para separar el value del texto



                                var valorO = arrayo[elementn.Key.ToString()];

                                string idkey = "";

                                foreach (string keysname in rgv.MasterTableView.DataKeyNames)
                                {
                                    if (valorO != null && elementn.Key.ToString() == keysname.ToString())
                                    {
                                        value = valorO;
                                        //valorllavesreglog = value + " ";
                                    }

                                    if (valorO != null && elementn.Key.ToString() == keysname.ToString())
                                    {
                                        value = valorO;
                                        idkey = item.GetDataKeyValue(keysname).ToString().Trim();
                                        filtro += Condi + keysname + "='" + idkey + "'";
                                        Condi = " AND ";
                                        //valorllavesreglog = value + " ";
                                    }
                                }


                                if (ncampo.ToString().Trim() != rgv.MasterTableView.Columns[0].HeaderText.ToString())
                                {
                                    if (ncampo.ToString().Trim() != "ChkDel")
                                    {

                                        camposB += separ + ncampo.ToString().Trim();

                                        if (elementn.Value == null)
                                        {
                                            strvalues += separ + "''";
                                            upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                        }
                                        else
                                        {
                                            if (value.GetType().ToString().Equals("System.DateTime"))
                                            {
                                                DateTime date = DateTime.Parse(value.ToString());
                                                strvalues += separ + "'" + date.ToString("MM-dd-yyyy HH:mm:ss") + "'";
                                                upvalues += separ + ncampo.ToString().Trim() + "=" + "'" + date.ToString("MM-dd-yyyy HH:mm:ss") + "'";
                                            }
                                            else
                                            {
                                                if (value.ToString() == "Selecione...")
                                                {
                                                    value = "";
                                                }

                                                //SE VALIDA PARA LOS CAMPOS BASE QUE SON CALCULADOS
                                                if (ncampo.ToString().Trim() == "MDE_BASE")
                                                {
                                                    string Wcuenta = arrayn["COD_CUENTA"].ToString();
                                                    string sqlSelectCommand = sqlSelectCommand = "SELECT * FROM CUENTAS WHERE COD_CUENTA = '" + Wcuenta + "'";

                                                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[Globales.empresaglobal + "Connection"].ConnectionString);
                                                    DataTable Dts = new DataTable();
                                                    adapter.Fill(Dts);
                                                    if (Dts.Rows.Count > 0)
                                                    {
                                                        string wcad = "";
                                                        wcad = Dts.Rows[0]["CUE_IVRETO"].ToString().Trim();

                                                        if (wcad == "R")
                                                        {
                                                            decimal Wvalor = Convert.ToDecimal(arrayn["MDE_VALOR"]);
                                                            decimal Wporc = Convert.ToDecimal(Dts.Rows[0]["CUE_TASI_R"]);
                                                            decimal wBase = Math.Round((Wvalor * 100) / Wporc, 0);
                                                            strvalues += separ + "'" + wBase.ToString().Replace(",00", "").Trim() + "'";
                                                            upvalues += separ + ncampo.ToString().Trim() + "=" + "'" + wBase.ToString().Replace(",00", "").Trim() + "'";
                                                        }
                                                        else
                                                        {
                                                            strvalues += separ + "'0'";
                                                            upvalues += separ + ncampo.ToString().Trim() + "=" + "'0'";
                                                        }

                                                    }
                                                }
                                                else
                                                {
                                                    strvalues += separ + "'" + value.ToString().Replace(",00", "").Trim() + "'";
                                                    upvalues += separ + ncampo.ToString().Trim() + "=" + "'" + value.ToString().Replace(",00", "").Trim() + "'";
                                                }

                                                //strvalues += separ + "'" + value.ToString().Replace(",00", "").Trim() + "'";
                                                //upvalues += separ + ncampo.ToString().Trim() + "=" + "'" + value.ToString().Replace(",00", "").Trim() + "'";
                                            }
                                        }
                                    }
                                }
                            }

                            if (filtro != "")
                            {
                                filtroIB += condigen + "(" + filtro + ")";
                            }

                            //****** añadir los cmabios que esta identificados como autoincrementales CampoAutoincrental******
                            if (CampoAutoincrental != null)
                            {
                                foreach (string ncampoauto in CampoAutoincrental)
                                {

                                    int valor = 0;
                                    DataSet DSA = new DataSet();


                                    if (contcrement == 1)
                                    {
                                        DSA = genraldat.ConsultGen(ntablaB, "top(1)" + ncampoauto, listallaves[0].Where + " order by " + ncampoauto + " desc", empresa);
                                    }


                                    if (DSA.Tables.Count > 0)
                                    {
                                        if (DSA.Tables[0].Rows.Count > 0)
                                        {
                                            foreach (DataRow row in DSA.Tables[0].Rows)
                                            {
                                                if (row[0] != null)
                                                    valor = int.Parse(row[0].ToString());
                                            }
                                        }
                                    }
                                    //se debe consultar cual es el ultimo valor del item

                                    //el nombre de la tabla es el nombre de grilla
                                    //el nombre del campo es el nombre que se encuenta almacenado en  ncampoauto
                                    // y el filtro de busqueda es filtro

                                    if (!string.IsNullOrEmpty(Equivalenciacab))
                                    {
                                        var camposeq = Equivalenciacab.Split(';');
                                        foreach (string cpmeqgr in camposeq)
                                        {

                                            var grillcampeq = cpmeqgr.Split(':');
                                            //string cpmeq = grillcampeq[1].ToString();
                                            var cmoqp = grillcampeq[1].Split(',');
                                            foreach (string cpmeq in cmoqp)
                                            {
                                                if ("rgv" + grillcampeq[0] == rgv.ID)
                                                {
                                                    Control c = contr.FindControl(cpmeq);
                                                    if (c == null)
                                                    {
                                                        Control user = contr.FindControl("UcGeneralControl");
                                                        c = user.FindControl(cpmeq);
                                                    }


                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                                                    {
                                                        RadComboBox ctrlcbo = (RadComboBox)c;
                                                        campoeqs += "," + cpmeq.Substring(3);
                                                        valoreqs += "," + "'" + ctrlcbo.SelectedValue + "'";
                                                    }

                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                                                    {
                                                        RadNumericTextBox ntxt = (RadNumericTextBox)c;
                                                        campoeqs += "," + cpmeq.Substring(4);
                                                        if (ntxt.Text == "")
                                                        {
                                                            valoreqs += ",'0'";
                                                        }
                                                        else
                                                        {
                                                            valoreqs += "," + "'" + ntxt.Text + "'";
                                                        }
                                                    }

                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                                                    {
                                                        RadTextBox txt = (RadTextBox)c;
                                                        campoeqs += "," + cpmeq.Substring(4);
                                                        valoreqs += "," + "'" + txt.Text + "'";
                                                    }

                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                                                    {
                                                        RadDatePicker datepik = (RadDatePicker)c;
                                                        campoeqs += "," + cpmeq.Substring(4);
                                                        valoreqs += "," + "'" + datepik.SelectedDate.ToString() + "'";
                                                    }

                                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                                                    {
                                                        RadDateTimePicker datetime = (RadDateTimePicker)c;
                                                        campoeqs += "," + cpmeq.Substring(4);
                                                        valoreqs += "," + "'" + datetime.SelectedDate.Value.ToString("MM-dd-yyyy HH:mm:ss") + "'";
                                                    }
                                                }
                                            }
                                        }
                                    }



                                    if (valor != 0)
                                    {
                                        contcrement += valor;
                                    }


                                    //if(rgv.MasterTableView.DataKeyNames.Contains(ncampoauto.ToString().Trim()))
                                    //{
                                    //valorllavesreglog = "'" + contcrement.ToString().Replace(",00", "").Trim().Replace(",", ".") + "' ";
                                    //}
                                    strvalues += separ + "'" + contcrement.ToString().Replace(",00", "").Trim().Replace(",", ".") + "'";
                                    camposB += separ + ncampoauto.ToString().Trim();
                                    separ = ",";
                                    contcrement += 1;
                                }
                            }

                            condigen = " OR ";
                            filtro = "";
                            Condi = "";
                            //strvaluesI += separVal + "(" + strvalues + ")";
                            strvaluesIB += separVal + "(" + strvalues + valxdefe + valoreqs + ")";
                            separVal = ",";

                        }


                        camposB = camposB + campodefe + campoeqs;

                        //string Tablcabeza = Session["Ntabla"].ToString();

                        if (camposB != "" || strvaluesIB != "")
                        {
                            string campoRQ = Session["CamposRQ"].ToString();
                            General gem2 = new General();



                            //validar para crear  filtro que eliminara
                            if (rgv.MasterTableView.Items.Count == 0)
                            {
                                if (filtroIB.Trim() == "")
                                {
                                    filtroIB = "";
                                    string spacondi = "";
                                    foreach (string cpmeqgr in rgv.MasterTableView.DataKeyNames)
                                    {

                                        if (listallaves[0].Where.Trim() != "")
                                        {
                                            string wheresep = listallaves[0].Where.Replace("AND", ";");
                                            var sepand = wheresep.Split(';');

                                            foreach (string campllave in sepand)
                                            {
                                                var camp = campllave.Split('=');
                                                if (camp[0].ToString().Trim() == cpmeqgr)
                                                {
                                                    filtroIB += spacondi + campllave;
                                                    spacondi = " AND ";
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            string result = genraldat.contrucInsertarDatos(camposB, strvaluesIB, ntablaB, filtroIB, "", "");
                            campodefe = "";
                            valxdefe = "";
                            resultdet += result + " ";
                            //if (result == null)
                            //{
                            //    Ttabb += septabb + ntabla;
                            septabb = ",";
                            //GuardarInfoform();


                            if (result != "")
                            {
                                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                                LogRegisTranDTO registran = new LogRegisTranDTO();
                                registran.ESTRUC = ntablaB;
                                if (FechaProceso != null)
                                {


                                    var nfecha = FechaProceso.Split(';');
                                    Control cgen = contr.FindControl("UcGeneralControl");

                                    RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                                    DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);

                                    if (ctrldtp != null)
                                    {
                                        registran.FPROC = ctrldtp.SelectedDate.ToString();
                                    }
                                    else
                                    {
                                        registran.FPROC = DateTime.Now.ToString("MM/dd/yyyy");
                                    }
                                }
                                else
                                {
                                    registran.FPROC = DateTime.Now.ToString("MM/dd/yyyy");
                                }

                                registran.USUARIO = persona.usuario;
                                if (Session["buscar"] == null)
                                {
                                    registran.PROCESO = "ADICION";
                                }
                                else
                                {
                                    registran.PROCESO = "MODIFICACION";
                                }


                                if (valorllavesreglogtipodoc == "" || valorllavesreglog.Trim() == "")
                                {
                                    valorllavesreglog = valorllavesreglog.Replace(",", " ").Replace("'", "").Trim();
                                }
                                registran.PRINCIPAL = "'" + valorllavesreglog + "'" + valorllavesreglogtipodocb;
                                Regis_Tran.Add(registran);
                                valorllavesreglog = "";
                            }
                        }
                    }

                    else
                    {
                        string mensaje = "Debe ingresar el " + llaveCabeza.ToString().Trim() + " para poder Continuar";
                        RadNotificationMensajesgrd.Show(mensaje);
                    }
                    ModeNew = true;
                }
            }

        }


        protected void RadgvGeneralGrid_ItemUpdated(object source, Telerik.Web.UI.GridUpdatedEventArgs e)
        {
            GridEditableItem item = (GridEditableItem)e.Item;
            String id = item.GetDataKeyValue("CODIGO").ToString();
            if (e.Exception != null)
            {
                e.KeepInEditMode = true;
                e.ExceptionHandled = true;
            }
            else
            {
            }
        }

        protected void RadgvGeneralGrid_ItemInserted(object sender, GridInsertedEventArgs e)
        {
            if (e.Exception != null)
            {
                e.ExceptionHandled = true;
            }
            else
            {

            }
        }

        private void SaveRequest(GridBatchEditingCommand grdItem)
        {
            Hashtable newValues = grdItem.NewValues;
            Hashtable oldValues = grdItem.OldValues;
            string id = grdItem.Item.GetDataKeyValue("OrderID").ToString();
            //getting the Updated values
            string ShipCity = newValues["ShipCity"].ToString();
            string ShipCountry = newValues["ShipCountry"].ToString();
        }

        protected void BtnEmail_Click(object sender, ImageClickEventArgs e)
        {
            string QueryStringparam = "";
            if (Session["DatakeyCabeza"] != null)
            {
                QueryStringparam = Session["DatakeyCabeza"].ToString().Trim();
            }
            // Response.Redirect("~/Email/EnviaEmail.aspx" + QueryStringparam);
        }

        protected void BtnAdjuntar_Click(object sender, ImageClickEventArgs e)
        {
            string QueryStringparam = "";
            if (Session["DatakeyCabeza"] != null)
            {
                QueryStringparam = Session["DatakeyCabeza"].ToString().Trim();
            }
            // Response.Redirect("~/Email/EnviaEmail.aspx" + QueryStringparam);
        }


        void llenarDatatable()
        {
            RadGrid rg = (RadGrid)FindControl("rgvFILECOM");

            GridTemplateColumn templateColumn = new GridTemplateColumn();
            GridDTO elemento = new GridDTO();
            templateColumn.ItemTemplate = new ComboBoxColumn("rgvFILECOM", "TERCERO", elemento, 1, llaves, IsPostBack, contr, RadMultiPage1, empresa);
            templateColumn.ItemStyle.Width = int.Parse(elemento.lon_width.ToString()) + 6;
            templateColumn.EditItemTemplate = templateColumn.ItemTemplate;
        }

        protected virtual void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (BtnGuardar.Enabled == true)
            {
                //llamado al proceedimiento que validara las grillas en caso de que se le indique que debe hacerlo en dicho formulario
                if (validaformulagrid)
                {
                    if (!string.IsNullOrWhiteSpace(Ngrillas))
                    {
                        var grillas = Ngrillas.Split(',');
                        foreach (string i in grillas)
                        {
                            RadGrid rgvali = (RadGrid)FindControl(i);
                            GridTableView tv = new GridTableView();
                            tv = rgvali.MasterTableView;


                            string mensaje = "";
                            if (tv.DataSource.GetType().ToString().Equals("System.Data.DataSet"))
                            {
                                DataSet table = (DataSet)tv.DataSource;
                                mensaje = validaformulariogrid(table.Tables[0]);
                            }
                            else
                            {
                                DataTable table = (DataTable)tv.DataSource;
                                mensaje = validaformulariogrid(table);
                            }


                            if (string.IsNullOrEmpty(mensaje))
                            {
                                GuardarInfoform();

                            }
                            else
                            {
                                RadNotificationMensajesgrd.Animation = NotificationAnimation.Slide;
                                RadNotificationMensajesgrd.Title = "Validar datos";
                                RadNotificationMensajesgrd.ContentIcon = "warning";
                                RadNotificationMensajesgrd.Text = mensaje;
                                RadNotificationMensajesgrd.Show(); ;
                            }
                        }
                    }
                }
                else
                {
                    GuardarInfoform();
                }

            }


        }

        protected void onSaveButtonClick()
        {
            // your logic for saving other form inputs
        }


        protected void GuardarInfoform()
        {

            //if (Session["guardar_caus"] != null)
            //{
            //    Session["guardar_caus"] = true;
            //    guardar_caus = (bool)Session["guardar_caus"];
            //}

            ModeNew = false;

            string sepcampxdef = "";
            string sepcampxdefcab = "";
            string valortiodoc = "";
            string actualizdoc = "";
            campoeqs = "";
            valoreqs = "";

            if (CampXDefect != null)
            {
                var camposXdefecto = CampXDefect.Split(';');
                foreach (string qst in camposXdefecto)
                {
                    string valordf = "";
                    sepcampxdef = ",";
                    var campos = qst.Split('=');
                    campodefe += sepcampxdef + campos[0].ToString();

                    if (campos[1].ToString() == "?D")
                    {
                        var nfecha = FechaProceso.Split(';');
                        Control cgen = contr.FindControl("UcGeneralControl");

                        RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                        DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);
                        valordf = Feproceso.ToString("yyyyMMdd");

                    }
                    else if (campos[1].ToString() == "?M")
                    {
                        var nfecha = FechaProceso.Split(';');

                        Control c = contr.FindControl("Rdte" + nfecha[0]);
                        if (c == null)
                        {
                            Control cgen = contr.FindControl("UcGeneralControl");

                            RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                            DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);
                            valordf = Feproceso.Month.ToString().PadLeft(2, '0');
                        }
                    }
                    else if (campos[1].ToString() == "?Y")
                    {
                        var nfecha = FechaProceso.Split(';');

                        Control c = contr.FindControl("Rdte" + nfecha[0]);
                        if (c == null)
                        {
                            Control cgen = contr.FindControl("UcGeneralControl");
                            RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                            DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);
                            valordf = Feproceso.Year.ToString();
                        }
                    }
                    else
                    {
                        valordf = campos[1].ToString();
                    }
                    valxdefe += sepcampxdef + "'" + valordf + "'";
                }
            }

            if (CampXDefectcab != null)
            {
                var camposXdefectocab = CampXDefectcab.Split(';');
                foreach (string qst in camposXdefectocab)
                {
                    string valdef = "";
                    sepcampxdefcab = ",";
                    var campos = qst.Split('=');
                    campodefecab += sepcampxdefcab + campos[0].ToString();


                    if (campos[1].ToString() == "?D")
                    {
                        valdef = DateTime.Now.ToString("yyyyMMdd");
                    }
                    else if (campos[1].ToString() == "?M")
                    {

                        if (string.IsNullOrEmpty(FechaProceso))
                        {
                            valdef = DateTime.Now.Month.ToString().PadLeft(2, '0');
                        }
                        else
                        {
                            var nfecha = FechaProceso.Split(';');

                            Control c = contr.FindControl("Rdte" + nfecha[0]);
                            if (c == null)
                            {
                                Control cgen = contr.FindControl("UcGeneralControl");

                                RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                                DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);
                                valdef = Feproceso.Month.ToString().PadLeft(2, '0');
                            }
                        }
                    }
                    else if (campos[1].ToString() == "?Y")
                    {
                        var nfecha = FechaProceso.Split(';');

                        Control c = contr.FindControl("Rdte" + nfecha[0]);
                        if (c == null)
                        {
                            Control cgen = contr.FindControl("UcGeneralControl");
                            RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                            DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);
                            valdef = Feproceso.Year.ToString();
                        }

                    }
                    else
                    {
                        valdef = campos[1].ToString();
                    }
                    valxdefecab += sepcampxdefcab + "'" + valdef + "'";
                }
            }


            if (!string.IsNullOrEmpty(TipoDocument) && Session["buscar"] == null)
            {
                var tipodocu = TipoDocument.Split(':');
                string nomCampDcto = "cbo" + tipodocu[0].ToString();
                Control c = contr.FindControl(nomCampDcto);
                if (c != null)
                {
                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                    {
                        RadComboBox ctrlcbo = (RadComboBox)c;
                        string WValue = ctrlcbo.SelectedValue.ToString().Trim();
                        valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                        actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')+1 WHERE  DOCUMENTO = '" + WValue + "'";
                    }
                }
                else
                {
                    valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                    actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')+1 WHERE  DOCUMENTO = '" + tipodocu[0].ToString() + "'";
                }
            }

            if (!string.IsNullOrWhiteSpace(Ngrillas))
            {
                var prueba87 = Ngrillas;
                var grillas = Ngrillas.Split(',');
                foreach (string i in grillas)
                {
                    RadGrid rg = (RadGrid)FindControl(i);
                    if (rg.Items.Count > 0)
                    {
                        GridDataItem fila = rg.Items[0];
                        GridEditableItem editedItem = fila as GridEditableItem;



                        Hashtable newValues = new Hashtable();
                        var prueba = fila.OwnerTableView;//.GetBatchColumnEditor("DIAS_ANTES");
                        GridEditableItem editer = rg.Items[0] as GridEditableItem;
                        //int iviu = 0;
                        editer.FireCommandEvent("EditAll", String.Empty);
                        if (campos != "" || strvaluesI != "" || filtroI != "")
                        {

                            //valida si campos de la cabeza son iguales a los campos de la grilla.

                            string result = genraldat.contrucInsertarDatos(campos, strvaluesI, ntabla, filtroI, "", "", "");
                            campoeqs = "";
                            valoreqs = "";
                            resultdet += result + " ";

                            if (result != "")
                            {
                                var adad = (UsuarioDTO)Session["Persona"];
                                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                                LogRegisTranDTO registran = new LogRegisTranDTO();
                                registran.ESTRUC = ntabla;
                                if (FechaProceso != null)
                                {
                                    var nfecha = FechaProceso.Split(';');
                                    Control cgen = contr.FindControl("UcGeneralControl");
                                    RadDatePicker ctrldtp = (RadDatePicker)cgen.FindControl("Rdte" + nfecha[0]);
                                    DateTime Feproceso = Convert.ToDateTime(ctrldtp.SelectedDate);
                                    registran.FPROC = ctrldtp.SelectedDate.ToString();
                                }
                                else
                                {
                                    registran.FPROC = DateTime.Now.ToString("MM/dd/yyyy");
                                }

                                registran.USUARIO = persona.usuario;
                                if (Session["buscar"] == null)
                                {
                                    registran.PROCESO = "ADICION";
                                }
                                else
                                {
                                    registran.PROCESO = "MODIFICACION";
                                }


                                if (valorllavesreglogtipodoc == "" || valorllavesreglog.Trim() == "")
                                {
                                    valorllavesreglog = valorllavesreglog.TrimEnd();
                                }

                                registran.PRINCIPAL = "'" + valorllavesreglog + "'" + valorllavesreglogtipodoc;
                                Regis_Tran.Add(registran);
                                valorllavesreglog = "";
                            }
                        }


                        campos = "";
                        strvaluesI = "";
                        ntabla = "";
                        filtroI = "";
                    }
                }
            }
            string nerror = "";
            //APARTIR DE AQUI SE VALIDA LA INFORMACION DEL CUERPO DEL FORMULARIO
            General gem = new General();



            string ConsulWher = "";
            if (Session["ConsulWher"] != null)
            {
                ConsulWher = Session["ConsulWher"].ToString();
            }

            string Tablcabeza = Session["Ntabla"].ToString();
            string campoRQ = Session["CamposRQ"].ToString();

            bool valbusc;


            var prueba123 = Session["buscar"];
            if (Session["buscar"] == null)
            {
                valbusc = false;
            }
            else
            {
                valbusc = true;
            }



            //validacion para fecha de Proceso

            if (string.IsNullOrEmpty(FechaProceso))
            {

                if (Session["DatakeyCabeza"] != null)
                {
                    string cpnum = Session["DatakeyCabeza"].ToString();
                    var campo = cpnum.Split(',');
                }
                else
                {
                    if (Session["llave"] != null)
                    {
                        string cpnum = Session["llave"].ToString();
                        var campo = cpnum.Split(',');
                    }
                }
            }

            var empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            string usuari = "";
            if (Session["Persona"] != null)
            {
                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                usuari = persona.usuario;
            }


            string codigo = "";
            if (CargaArchivo != "")
            {
                Control c = contr.FindControl("RtxtCODIGO");
                RadTextBox txtcod = new RadTextBox();
                codigo = txtcod.Text;
            }



            string resultCab = gem.obtenerDtoControles(contr, Tablcabeza, ConsulWher, campoRQ, TipoDocument, campodefecab, valxdefecab, valbusc, resultdet, empresa, Regis_Tran, usuari); //se comenta mientras se carga la informacion del cuerpo    
            int ivau = 0;
            string valconsetipdoc = "";


            //   ******************** ARREGLO HENRY 2022-12-21
            DataSet dttemp = new DataSet();
            IList<ComboDTO> obtenerDto = new List<ComboDTO>();
            obtenerDto = obtenerDtollaveCab(contr);
            if (obtenerDto.Count > 0)
            {
                string[] wdc = obtenerDto[0].Valor.Split(',');
                if (wdc.Length > 0)
                {
                    dttemp = genraldat.ConsultGen("DOCUMENT", "DOC_NUMDOC", "DOCUMENTO=" + wdc[0].Trim(), empresa);
                    if (dttemp.Tables[0].Rows.Count > 0)
                    {
                        string welnum = (Convert.ToInt32(dttemp.Tables[0].Rows[0]["DOC_NUMDOC"]) - 1).ToString().Trim();
                        resultCab = welnum;
                        valconsetipdoc = "Consecutivo No: " + resultCab.Trim();
                        Ttabb += septabb + Tablcabeza;
                    }
                }
                else
                {
                    nerror = resultCab.ToString().Trim();
                }
            }
            else
            {
                nerror = resultCab.ToString().Trim();
            }


            //   ************  FIN ARREGLO HENRY 2022-12-21
            if (resultCab == null)
            {
                Ttabb += septabb + Tablcabeza;
                septabb = ",";
            }
            else if (int.TryParse(resultCab, out ivau))
            {
                valconsetipdoc = "Consecutivo No: " + resultCab.Trim();
                Ttabb += septabb + Tablcabeza;
            }
            else
            {
                if (resultCab != null)
                {
                    //DataSet dttemp = new DataSet();
                    //IList<ComboDTO> obtenerDto = new List<ComboDTO>();
                    //obtenerDto = obtenerDtollaveCab(contr);
                    //if (obtenerDto.Count > 0)
                    //{
                    //    string wdc = obtenerDto[0].Where.ToString();
                    //    if (wdc.Contains("SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO"))
                    //    {
                    //        dttemp = genraldat.ConsultGen("DOCUMENT", "DOC_NUMDOC", "DOCUMENTO='" + resultCab + "'", empresa);
                    //        if (dttemp.Tables[0].Rows.Count > 0)
                    //        {
                    //            string welnum = (Convert.ToInt32(dttemp.Tables[0].Rows[0]["DOC_NUMDOC"]) - 1).ToString().Trim();
                    //            resultCab = welnum;
                    //            valconsetipdoc = "Consecutivo No: " + resultCab.Trim();
                    //            Ttabb += septabb + Tablcabeza;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        nerror = resultCab.ToString().Trim();
                    //    }
                    //}
                    //else
                    //{
                    //    nerror = resultCab.ToString().Trim();
                    //}
                    ////   ******************** ARREGLO HENRY 2022-12-21

                    //DataSet dttemp = new DataSet();
                    //IList<ComboDTO> obtenerDto = new List<ComboDTO>();
                    //obtenerDto = obtenerDtollaveCab(contr);
                    //if (obtenerDto.Count > 0)
                    //{
                    //    string[] wdc = obtenerDto[0].Valor.Split(',');
                    //    if (wdc.Length > 0)
                    //    {
                    //        dttemp = genraldat.ConsultGen("DOCUMENT", "DOC_NUMDOC", "DOCUMENTO=" + wdc[0].Trim(), empresa);
                    //        if (dttemp.Tables[0].Rows.Count > 0)
                    //        {
                    //            string welnum = (Convert.ToInt32(dttemp.Tables[0].Rows[0]["DOC_NUMDOC"]) - 1).ToString().Trim();
                    //            resultCab = welnum;
                    //            valconsetipdoc = "Consecutivo No: " + resultCab.Trim();
                    //            Ttabb += septabb + Tablcabeza;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        nerror = resultCab.ToString().Trim();
                    //    }
                    //}
                    //else
                    //{
                    //    nerror = resultCab.ToString().Trim();
                    //}

                    ////   ************  FIN ARREGLO HENRY 2022-12-21
                }
                else
                {
                    if (resultCab.Contains("D"))
                        //tabe = "";
                        //string error = "";

                        //if (resultCab.Length > 40)
                        //{
                        //    nerror = resultCab.Substring(0, 40);
                        //}
                        //else
                        //{
                        nerror = resultCab.ToString().Trim();
                    //}
                }
                if (nerror == "Violation of PRIMARY KEY constraint")
                {
                    nerror = "El registro ya Estaba Creado";
                }
            }

            //int SWvaldaerror = 0;7

            if (Ttabb != "")
            {
                if (!string.IsNullOrEmpty(Stiker))
                {


                    string QueryStringparam = "";

                    if (Session["DatakeyCabeza"] != null)
                    {
                        QueryStringparam = Session["DatakeyCabeza"].ToString().Trim();

                    }
                    else
                    {
                        if (Session["llave"] != null)
                        {
                            //string dad = Session["llave"].ToString();
                            //IList<ComboDTO> obtenerDto = new List<ComboDTO>();
                            obtenerDto = new List<ComboDTO>();
                            obtenerDto = obtenerDtollaveCab(contr);
                            QueryStringparam = obtenerDto[0].Where.ToString();
                        }
                    }

                    var deviceInfo = new Hashtable();

                    //print with dialog
                    deviceInfo["JavaScript"] = "this.print({bUI: true, bSilent: false, bShrinkToFit: true});";

                    UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

                    var reportProcessor = new Telerik.Reporting.Processing.ReportProcessor();
                    var reportSource = new Telerik.Reporting.InstanceReportSource();


                    string[] wreportes;
                    if (Stiker.Contains(";"))
                    {
                        wreportes = Stiker.Split(';');
                    }
                    else
                    {
                        wreportes = new string[1];
                        wreportes[0] = Stiker.ToString().Trim();
                    }

                    Telerik.Reporting.ReportBook reportBook = new Telerik.Reporting.ReportBook();

                    string separam = "";

                    //ReportProcessor reportProcessor = new ReportProcessor();
                    //reportProcessor.PrintReport(
                    //nuevos Reports.Report1(),
                    //printDlg.PrinterSettings);

                    int cuenta = 1;
                    foreach (string NameR in wreportes)
                    {
                        var report = new Telerik.Reporting.InstanceReportSource();
                        //string namereport = Stiker.Trim().Substring(4);
                        string namereport = NameR.Substring(4);

                        Telerik.Reporting.Report r = (Telerik.Reporting.Report)Activator.CreateInstance(System.Reflection.Assembly.Load("ReportesCargo").GetType("ReportesCargo." + namereport));

                        //TypeReportSource typeReportSource = new TypeReportSource();
                        //typeReportSource.TypeName = typeof(r).AssemblyQualifiedName;

                        Telerik.Reporting.IReportDocument repot = r;
                        var prueba15 = repot.GetType().ToString();
                        report.ReportDocument = repot;

                        string consul = QueryStringparam.Replace("?", "").Replace(" AND ", "&");
                        var RESQ = consul.Split('&');
                        string QueryStringparamPar = "";
                        string sepy = "";

                        foreach (string n in RESQ)
                        {
                            //resultCab.Trim()
                            string valparam = "";
                            string camparam = "";

                            if (n.Contains("SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO"))
                            {
                                var sepdoc = n.Split('=');
                                if (resultCab != null)
                                {
                                    valparam = resultCab.Trim();
                                }
                                else
                                {
                                    valparam = sepdoc[1] + "=" + sepdoc[2] + "-1";
                                }
                                camparam = sepdoc[0];
                            }
                            else
                            {
                                var val = n.Split('=');
                                valparam = Convert.ToString(val[1].Replace("'", ""));
                                camparam = val[0];
                            }

                            report.Parameters.Add(camparam, valparam.Trim());
                            QueryStringparamPar += sepy + camparam + "=" + valparam;
                            sepy = "&";
                        }

                        report.Parameters.Add("empresa", empresa);
                        report.Parameters.Add("Usuario", persona.usuario.Trim());

                        if (!string.IsNullOrEmpty(QueryStringparamPar))
                        {
                            QueryStringparam = "?" + QueryStringparamPar;
                        }
                        else
                        {
                            QueryStringparam = "";
                        }

                        separam = "";


                        if (QueryStringparam == "")
                        {
                            separam = "?";
                        }
                        else
                        {
                            separam = "&";
                        }

                        reportBook.ReportSources.Add(report);

                        cuenta++;
                    }

                    reportSource.ReportDocument = reportBook;

                    if (Stiker.Substring(0, 4) == "EMG_")
                    {

                        string ruta = "~/Reportes/ReportGen.aspx" + QueryStringparam + separam + "NReport=" + NombreReport;

                        RadWindow newWindow = new RadWindow();
                        newWindow.Width = 1300;
                        newWindow.Height = 930;
                        newWindow.NavigateUrl = ruta;
                        newWindow.VisibleOnPageLoad = true;
                        RadWindowManager1.Windows.Add(newWindow);
                    }
                    else
                            if (Stiker.Substring(0, 4) == "PDF_")
                    {

                        var renderingResult = reportProcessor.RenderReport("PDF", reportSource, deviceInfo);

                        Response.Clear();
                        Response.ContentType = renderingResult.MimeType;
                        Response.Cache.SetCacheability(HttpCacheability.Private);
                        Response.Expires = -1;
                        Response.Buffer = true;
                        Response.BinaryWrite(renderingResult.DocumentBytes);
                        Response.End();
                    }
                    else if (Stiker.Substring(0, 4) == "PRI_")
                    {

                        System.Drawing.Printing.PrinterSettings printerSettings = new System.Drawing.Printing.PrinterSettings();
                        System.Drawing.Printing.PrintController standardPrintController = new System.Drawing.Printing.StandardPrintController();

                        reportProcessor.PrintController = standardPrintController;

                        reportProcessor.PrintReport(reportSource, printerSettings);

                    }

                }
                var ddd = Session["llave"];


                if (CargaArchivo != "")
                {

                    string cod = "";

                    if (string.IsNullOrEmpty(resultCab))
                    {
                        //buscar por llaves

                        string valllave = "";
                        string sepcamllave = "";

                        if (!string.IsNullOrEmpty(ConsulWher))
                        {
                            var sep = ConsulWher.Replace("AND", ",").Split(',');

                            foreach (string dat in sep)
                            {
                                var llavfiltro = dat.Split('=');
                                valllave += sepcamllave + llavfiltro[1].ToString().Trim().Replace("'", "");
                                sepcamllave = ",";
                            }
                        }


                        var llaves = valllave.Split(',');
                        String rootPath1 = Server.MapPath("~");
                        string ruta1 = "";
                        string NombreRuta1 = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");

                        string prueba = empresa;

                        if (CargaArchivo == "RutaDocFile")
                        {
                            if (llaves != null)
                            {
                                if (llaves.Count() > 2)
                                {
                                    cod = llaves[2].ToString();
                                }
                            }
                        }
                        else
                        {
                            cod = llaves[1].ToString();
                        }


                        //foreach (string i in llaves)
                        //{
                        //    string llaveValor = i;
                        //    ruta1 = "DATOS" + empresa + @"\" + NombreRuta1 + @"\" + llaveValor.Trim();

                        //    if (System.IO.Directory.Exists(rootPath1 + ruta1))
                        //    {
                        //        cod = i;
                        //    }
                        //}
                    }
                    else
                    {
                        cod = resultCab.Trim().Trim();
                    }

                    string ruta = "";
                    string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
                    ruta = "DATOS" + empresa + @"\" + NombreRuta + @"\";
                    //cod = resultCab.Trim().Trim();// Request.QueryString["CODIGO"];

                    List<string> arry = new List<string>();
                    String rootPath = Server.MapPath("~");
                    var files = RadAsyncUpadjun.UploadedFiles;
                    if (!string.IsNullOrEmpty(cod))
                    {
                        foreach (UploadedFile file in files)
                        {
                            string sourcePath = @"C:\windows\temp";
                            string targetPath = ruta;// ConfigurationManager.AppSettings[CargaArchivo];
                            string ncarpeta = cod;//Convert.ToString(Request.QueryString["CODIGO"]).Replace("'", "");
                            targetPath = rootPath + targetPath;
                            string sourceFile = System.IO.Path.Combine(sourcePath, file.FileName);
                            string destFile = System.IO.Path.Combine(targetPath + ncarpeta, file.FileName);
                            var prueba = file.InputStream;
                            FileStream tmpFile = (FileStream)file.InputStream;
                            if (!System.IO.Directory.Exists(targetPath + ncarpeta))
                            {
                                System.IO.Directory.CreateDirectory(targetPath + ncarpeta);
                            }
                            System.IO.File.Copy(tmpFile.Name, destFile, true);
                            arry.Add(destFile);
                        }
                    }
                    else
                    {
                        //foreach (UploadedFile file in files)
                        //{
                        //    FileStream tmpFile = (FileStream)file.InputStream;
                        //    arry.Add(tmpFile.Name);
                        //}
                    }


                }

                //string mensaje = "Los Datos para: " + Ttabb.ToString().Trim() + " Fueron Cargados Correctamente: " + msgerror + valconsetipdoc;
                Session["TabGrill"] = null;
                Session["TabGrillNoSQL"] = null;
                Session["TabGrillCopy"] = null;
                if (Session["datos"] != null)
                    VolcarDatosEmails();
                limpiarfomulario();
                NotRequested = true;
                Session["buscar"] = null;
                string mensaje = "Los Datos Fueron Cargados Correctamente: " + valconsetipdoc;

                //if (!guardar_caus)
                //{
                RadNotificationMensajesgrd.Title = "Ok";
                RadNotificationMensajesgrd.ContentIcon = "ok";
                RadNotificationMensajesgrd.Text = mensaje;
                RadNotificationMensajesgrd.Show();
                //}
                //else
                //{
                //    Session["msj_caus"] = mensaje;
                //}
            }
            else
            {
                //SWvaldaerror = 1;
                string mensaje = nerror.Replace("\r\n", "");
                RadNotificationMensajesgrd.Animation = NotificationAnimation.Slide;
                RadNotificationMensajesgrd.Title = "Error Aplicacion";
                RadNotificationMensajesgrd.ContentIcon = "warning";
                RadNotificationMensajesgrd.Text = mensaje;
                RadNotificationMensajesgrd.Show();
            }

        }


        protected void VolcarDatosEmails()
        {
            GeneralDAO gnda = new GeneralDAO();
            Hashtable datos = new Hashtable();
            datos = (Hashtable)Session["datos"];
            IDictionaryEnumerator i = datos.GetEnumerator();
            string empresa = (string)datos["EMPRESA"];
            string sqlInsert = $"insert into TERCEROS_MAIL (TERCERO,LINEA,EMPRESA,";
            string sqlValues = $"values('{datos["TERCERO"]}',{"''"},'{empresa}',";
            string key, value;
            try
            {
                while (i.MoveNext())
                {
                    key = i.Key.ToString().Trim();
                    value = i.Value.ToString().Trim();
                    if (key.Contains("MAIL"))
                    {
                        sqlInsert = $"{sqlInsert}{key},";
                        sqlValues = $"{sqlValues}'{value}',";
                    }
                }
                sqlInsert = $"{sqlInsert.Remove(sqlInsert.Length - 1)})";
                sqlValues = $"{sqlValues.Remove(sqlValues.Length - 1)})";
                string sqlSave = $"delete from TERCEROS_MAIL where tercero='{datos["TERCERO"]}' {sqlInsert}{sqlValues}";
                gnda.Consulval(sqlSave, empresa);
                Session["datos"] = null;
            }
            catch (Exception e)
            {

            }


        }

        protected void Page_Init(object sender, EventArgs e)
        {
            //RadPersistenceManager1.StorageProvider = new SessionStorageProvider(RadPersistenceManager1.StorageProviderKey);
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            Globales.empresaglobal = empresa;
            valuecolor = ConfigurationManager.AppSettings[empresa];
            Btnuevo.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);
            BtnGuardar.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);
            divcopiargrid.Style.Add("BackColor", valuecolor);
            divcopiargrid.Style.Add("background-color", valuecolor);
            cbocopiargrid.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);
            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
            GeneralDAO gnda = new GeneralDAO();
            DataSet ds = new DataSet();
            var PaginaPhat = HttpContext.Current.Request.Url.AbsolutePath;
            string query = "SELECT convert(char(1),crear)+convert(char(1),leer)+convert(char(1),actualizar) as permiso FROM RolOpcion rop inner join Opcion op on op.IdOpcion = rop.idOpcion inner join Empresa emp on emp.idEmpresa=rop.idEmpresa where  URL = '~" + PaginaPhat + "' and emp.nombre='" + empresa + "'";
            ds = gnda.Consulval(query, "ULS");
            string permisos = ds.Tables[0].Rows[0]["permiso"].ToString();

            if (!string.IsNullOrEmpty(permisos))
            {
                string digpermiso = permisos;//persona.roles[0].permisos.ToString();
                if (digpermiso.Substring(0, 1).ToString() != "1")
                {
                    BtnGuardar.Enabled = false;
                    Btnuevo.Enabled = false;
                }
                else
                {
                    BtnGuardar.Enabled = true;
                    Btnuevo.Enabled = true;
                }

                //if (digpermiso.Substring(2, 1).ToString() != "1")
                //{
                //    BtnEmail.Enabled = false;
                //}

                //if (digpermiso.Substring(3, 1).ToString() != "1")
                //{
                //    BtnReporte.Enabled = false;
                //}
            }

            if (!IsPostBack)
            {
                AddControls();
                Session["TabGrill"] = null;
                Session["TabGrillNoSQL"] = null;
                Session["TabGrillCopy"] = null;
                Globales.DScaposvalidados = null;
                if (!string.IsNullOrEmpty(copygrilla))
                {
                    divcopiargrid.Visible = true;
                }
            }

        }

        public class SessionStorageProvider : IStateStorageProvider
        {
            private System.Web.SessionState.HttpSessionState session = HttpContext.Current.Session;
            string storageKey;

            public SessionStorageProvider(string key)
            {
                storageKey = key;
            }

            public void SaveStateToStorage(string key, string serializedState)
            {
                session[storageKey] = serializedState;
            }

            public string LoadStateFromStorage(string key)
            {
                if (session[key] == null)
                {
                    return String.Empty;
                }
                return session[key].ToString();
            }
        }


        void conexion()
        {
            string connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\miBaseDeDatos.mdb";
            SqlConnection conn = new SqlConnection(connString);

            //crear la consulta a la base de datos
            string query = "SELECT * FROM MiTabla";

            SqlDataAdapter dAdapter = new SqlDataAdapter(query, conn);

            //crear un constructor de sentencias
            SqlCommandBuilder cBuilder = new SqlCommandBuilder(dAdapter);

            //crear un DataTable que almacene el resultado de la consulta
            DataSet dSet = new DataSet();

            //rellenar el DataSet con la información que le pasa el adaptador
            dAdapter.Fill(dSet);

            dAdapter.Update(dSet);

        }

        public void CleanControl(ContentPlaceHolder contentPlaceHolder)
        {
            foreach (Control control in contentPlaceHolder.Controls)
            {
                if (control is Panel)
                    CleanControlPNL((Panel)control);
                else if (control is TextBox)
                    ((TextBox)control).Text = string.Empty;
                else if (control is DropDownList)
                    ((DropDownList)control).ClearSelection();
                else if (control is RadioButtonList)
                    ((RadioButtonList)control).ClearSelection();
                else if (control is RadTextBox)
                {
                    ((RadTextBox)control).Text = string.Empty;
                    ((RadTextBox)control).ReadOnly = false;
                    ((RadTextBox)control).BackColor = Color.White;
                }
                else if (control is RadComboBox)
                {
                    ((RadComboBox)control).ClearSelection();
                    ((RadComboBox)control).Enabled = true;
                    ((RadComboBox)control).BackColor = Color.White;
                    ((RadComboBox)control).Items.Clear();
                    ((RadComboBox)control).Text = string.Empty;
                }
                else if (control is CheckBoxList)
                    ((CheckBoxList)control).ClearSelection();
                else if (control is RadioButton)
                    ((RadioButton)control).Checked = false;
                else if (control is CheckBox)
                    ((CheckBox)control).Checked = false;
                else if (control is RadNumericTextBox)
                {
                    ((RadNumericTextBox)control).Text = string.Empty;
                    ((RadNumericTextBox)control).ReadOnly = false;
                    ((RadNumericTextBox)control).BackColor = Color.White;
                }
                else if (control is RadDateTimePicker)
                    ((RadDateTimePicker)control).Clear();//.SelectedDate = DateTime.Now;
                else if (control is RadDatePicker)
                    ((RadDatePicker)control).Clear();//.SelectedDate = DateTime.Now;
                else if (control is RadTimePicker)
                    ((RadTimePicker)control).SelectedTime = System.TimeSpan.FromHours(TimeSpan.MaxValue.TotalHours); // DateTime.Now.Minute;
                else if (control is ListBox)
                    ((ListBox)control).Items.Clear();
            }
        }

        public void CleanControlPNL(Panel contentPanel)
        {
            foreach (Control control in contentPanel.Controls)
            {
                if (control is TextBox)
                    ((TextBox)control).Text = string.Empty;
                else if (control is DropDownList)
                    ((DropDownList)control).ClearSelection();
                else if (control is RadioButtonList)
                    ((RadioButtonList)control).ClearSelection();
                //else if (control is RadGrid )
                //    ((RadGrid)control).DataSource =null;
                //else if (control is RadGrid)
                //    ((RadGrid)control).DataBind ();
                else if (control is RadTextBox)
                {
                    ((RadTextBox)control).Text = string.Empty;
                    ((RadTextBox)control).ReadOnly = false;
                    ((RadTextBox)control).BackColor = Color.White;
                }
                else if (control is RadComboBox)
                {
                    ((RadComboBox)control).ClearSelection();
                    ((RadComboBox)control).Enabled = true;
                    ((RadComboBox)control).BackColor = Color.White;
                }
                else if (control is CheckBoxList)
                    ((CheckBoxList)control).ClearSelection();
                else if (control is RadioButton)
                    ((RadioButton)control).Checked = false;
                else if (control is CheckBox)
                    ((CheckBox)control).Checked = false;
                else if (control is RadNumericTextBox)
                {
                    ((RadNumericTextBox)control).Text = string.Empty;
                    ((RadNumericTextBox)control).ReadOnly = false;
                    ((RadNumericTextBox)control).BackColor = Color.White;
                }
                else if (control is RadDateTimePicker)
                    ((RadDateTimePicker)control).SelectedDate = DateTime.Now;
                else if (control is RadDatePicker)
                    ((RadDatePicker)control).SelectedDate = DateTime.Now;
                else if (control is RadTimePicker)
                    ((RadTimePicker)control).SelectedTime = System.TimeSpan.FromHours(TimeSpan.MaxValue.TotalHours); // DateTime.Now.Minute;
                else if (control is ListBox)
                    ((ListBox)control).Items.Clear();
            }
        }



        protected void Btnuevo_Click(object sender, EventArgs e)
        {
            limpiarfomulario();
            BtnGuardar.Enabled = true;
            Session["nuevo"] = true;


            //Response.Redirect(Request.Url.Segments[Request.Url.Segments.Length - 1] + ".aspx");
            //Redbim();
        }

        public void limpiarfomulario()
        {
            limpiar = true;
            CleanControl(contr);
            CleanControl(this.Controls);
            AddControls();
            //General cgen = new General();
            //cgen.cargaDatos();
            Session["ConsulWher"] = null;
            Session["idCabeza"] = null;
            Session["CargarGrilla"] = null;
            Session["TabGrill"] = null;
            Session["TabGrillNoSQL"] = null;
            Session["TabGrillCopy"] = null;
            Session["buscar"] = null;
            NotRequested = false;


            if (!string.IsNullOrEmpty(copygrilla))
            {

                for (int i = 0; i <= 10; i++)
                {
                    cbocopiargrid.Items.Add(new RadComboBoxItem(i.ToString(), i.ToString()));

                    //RadComboBoxItem val = new RadComboBoxItem();
                    //val.Text = i.ToString();
                    //val.Value = i.ToString();
                    //cbocopiargrid.Items.Add(val);

                }
                cbocopiargrid.SelectedValue = "0";
                cbocopiargrid.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);
            }
        }

        public void CleanControl(ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                if (control is TextBox)
                    ((TextBox)control).Text = string.Empty;
                else if (control is DropDownList)
                    ((DropDownList)control).ClearSelection();
                else if (control is RadioButtonList)
                    ((RadioButtonList)control).ClearSelection();
                //else if (control is RadGrid)
                //    ((RadGrid)control).DataSource = null;
                //else if (control is RadGrid)
                //    ((RadGrid)control).DataBind();
                else if (control is RadTextBox)
                {
                    ((RadTextBox)control).Text = string.Empty;
                    ((RadTextBox)control).ReadOnly = false;
                    ((RadTextBox)control).BackColor = Color.White;
                }
                else if (control is RadComboBox)
                {
                    ((RadComboBox)control).ClearSelection();
                    ((RadComboBox)control).Enabled = true;
                    ((RadComboBox)control).BackColor = Color.White;
                    ((RadComboBox)control).Items.Clear();
                    ((RadComboBox)control).Text = string.Empty;

                }
                else if (control is CheckBoxList)
                    ((CheckBoxList)control).ClearSelection();
                else if (control is RadioButton)
                    ((RadioButton)control).Checked = false;
                else if (control is CheckBox)
                    ((CheckBox)control).Checked = false;
                else if (control.HasControls())
                    CleanControl(control.Controls);
                else if (control is RadNumericTextBox)
                {
                    ((RadNumericTextBox)control).Text = string.Empty;
                    ((RadNumericTextBox)control).ReadOnly = false;
                    ((RadNumericTextBox)control).BackColor = Color.White;
                }
                else if (control is RadDateTimePicker)
                    ((RadDateTimePicker)control).Clear();//.SelectedDate = DateTime.Now;
                else if (control is RadDatePicker)
                    ((RadDatePicker)control).Clear(); //SelectedDate = DateTime.Now;
                else if (control is RadTimePicker)
                    ((RadTimePicker)control).SelectedTime = TimeSpan.Parse(DateTime.Now.ToString("hh:mm")); // DateTime.Now.Minute;
            }
        }


        public IList<ComboDTO> obtenerDtollave(ContentPlaceHolder contentPlaceHolder)
        {
            ComboDTO datos = new ComboDTO();
            IList<ComboDTO> listallaves = new List<ComboDTO>();
            //string Value = "";
            //Busca los controles RadComboBox
            var ncamp = CMPrelagrid.Split(',');
            //string consult = "";
            string strvalores = "";
            string strcampos = "";
            string separ = "";
            int validavac = 0;
            string condi = "";
            string where = "";
            string campotipodoc = "";
            string valortiodoc = "";

            if (!string.IsNullOrEmpty(TipoDocument) && Session["buscar"] == null)
            {


                var tipodocu = TipoDocument.Split(':');
                string nomCampDcto = "cbo" + tipodocu[0].ToString();

                if (!string.IsNullOrEmpty(TipoDocument) && Session["buscar"] == null)
                {

                    Control c = contr.FindControl(nomCampDcto);
                    if (c != null)
                    {
                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;
                            string WValue = ctrlcbo.SelectedValue.ToString().Trim();
                            valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                            campotipodoc = tipodocu[1].ToString();
                        }
                    }
                    else
                    {
                        campotipodoc = tipodocu[1].ToString();
                        valortiodoc = "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                    }
                }
                else
                {
                    campotipodoc = tipodocu[1].ToString();
                    valortiodoc = "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                }

            }


            foreach (string ncampo in ncamp)
            {

                //csi = "'";
                if (campotipodoc == ncampo)
                {
                    //idkey = valortiodoc;
                    strvalores += separ + "" + valortiodoc + "";
                    strcampos += separ + ncampo;
                    separ = ",";
                    where += condi + ncampo + "=" + "" + valortiodoc + "";
                    condi = " AND ";
                    //csi = "";
                }
                else
                {

                    foreach (Control c in contentPlaceHolder.Controls)
                    {
                        if (c.GetType().ToString().Equals("System.Web.UI.UpdatePanel"))
                        {
                            UpdatePanel panel1 = new UpdatePanel();
                            panel1 = (UpdatePanel)c;
                            return obtenerDtollaveUpdt(panel1);
                            //break;
                        }


                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;


                            string cmp = "";
                            int iniindex = ctrlcbo.ID.IndexOf("__");
                            int finindex = ctrlcbo.ID.LastIndexOf("__");
                            int iniciar = finindex - iniindex;

                            if (finindex != -1)
                            {
                                cmp = ctrlcbo.ID.Substring(iniciar, finindex);
                            }
                            else
                            {
                                cmp = ctrlcbo.ID;
                            }

                            if (cmp == "cbo" + ncampo)
                            {

                                if (ctrlcbo.SelectedValue != "")
                                {
                                    strvalores += separ + "'" + ctrlcbo.SelectedValue.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";

                                    where += condi + ncampo + "=" + "'" + ctrlcbo.SelectedValue.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }

                            }
                        }
                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                        {
                            RadTextBox ctrltxt = (RadTextBox)c;
                            if (ctrltxt.ID.ToString() == "Rtxt" + ncampo)
                            {

                                if (ctrltxt.Text.Trim() != "")
                                {
                                    strvalores += separ + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";
                                    where += condi + ncampo + "=" + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }

                            }
                        }
                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                        {
                            RadNumericTextBox ctrltxt = (RadNumericTextBox)c;
                            if (ctrltxt.ID.ToString() == "RNtx" + ncampo)
                            {
                                if (ctrltxt.Text.Trim() != "")
                                {
                                    strvalores += separ + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";
                                    where += condi + ncampo + "=" + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                        {
                            RadDatePicker ctrdate = (RadDatePicker)c;
                            if (ctrdate.ID.ToString() == "Rdte" + ncampo)
                            {
                                if (ctrdate.SelectedDate.ToString() != "")
                                {
                                    strvalores += separ + "'" + ctrdate.SelectedDate.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";
                                    where += condi + ncampo + "=" + "'" + ctrdate.SelectedDate.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }
                            }
                        }

                    }
                }
            }
            if (strvalores != "" && strcampos != "")
            {
                datos.Valor = strvalores;
                datos.Descrip = strcampos;
                datos.Where = where;
                listallaves.Add(datos);
            }

            if (validavac == 1)
            {
                listallaves.Clear();
            }

            return listallaves;
        }



        public IList<ComboDTO> obtenerDtollaveCab(ContentPlaceHolder contentPlaceHolder)
        {
            ComboDTO datos = new ComboDTO();
            IList<ComboDTO> listallaves = new List<ComboDTO>();
            //string Value = "";
            //Busca los controles RadComboBox
            string llavescab = Session["llave"].ToString();
            var ncamp = llavescab.Split(',');
            //string consult = "";
            string strvalores = "";
            string strcampos = "";
            string separ = "";
            int validavac = 0;
            string condi = "";
            string where = "";
            string campotipodoc = "";
            string valortiodoc = "";

            if (!string.IsNullOrEmpty(TipoDocument) && Session["buscar"] == null)
            {
                var tipodocu = TipoDocument.Split(':');
                string nomCampDcto = "cbo" + tipodocu[0].ToString();

                if (!string.IsNullOrEmpty(TipoDocument) && Session["buscar"] == null)
                {

                    Control c = contr.FindControl(nomCampDcto);
                    if (c != null)
                    {
                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;
                            string WValue = ctrlcbo.SelectedValue.ToString().Trim();
                            valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                            campotipodoc = tipodocu[1].ToString();
                        }
                    }
                }
                else
                {
                    campotipodoc = tipodocu[1].ToString();
                    valortiodoc = "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                }

            }

            foreach (string ncampo in ncamp)
            {

                //csi = "'";
                if (campotipodoc == ncampo)
                {
                    //idkey = valortiodoc;
                    strvalores += separ + "" + valortiodoc + "";
                    strcampos += separ + ncampo;
                    separ = ",";
                    where += condi + ncampo + "=" + "" + valortiodoc + "";
                    condi = " AND ";
                    //csi = "";
                }
                else
                {

                    foreach (Control c in contentPlaceHolder.Controls)
                    {


                        if (c.GetType().ToString().Equals("System.Web.UI.UpdatePanel"))
                        {
                            UpdatePanel panel1 = new UpdatePanel();
                            panel1 = (UpdatePanel)c;
                            return obtenerDtollaveUpdt(panel1);
                            //break;
                        }


                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;


                            string cmp = "";
                            int iniindex = ctrlcbo.ID.IndexOf("__");
                            int finindex = ctrlcbo.ID.LastIndexOf("__");
                            int iniciar = finindex - iniindex;

                            if (finindex != -1)
                            {
                                cmp = ctrlcbo.ID.Substring(iniciar, finindex);
                            }
                            else
                            {
                                cmp = ctrlcbo.ID;
                            }

                            if (cmp == "cbo" + ncampo)
                            {

                                if (ctrlcbo.SelectedValue != "")
                                {
                                    strvalores += separ + "'" + ctrlcbo.SelectedValue.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";

                                    where += condi + ncampo + "=" + "'" + ctrlcbo.SelectedValue.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }

                            }
                        }
                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                        {
                            RadTextBox ctrltxt = (RadTextBox)c;
                            if (ctrltxt.ID.ToString() == "Rtxt" + ncampo)
                            {

                                if (ctrltxt.Text.Trim() != "")
                                {
                                    strvalores += separ + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";
                                    where += condi + ncampo + "=" + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }

                            }
                        }
                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                        {
                            RadNumericTextBox ctrltxt = (RadNumericTextBox)c;
                            if (ctrltxt.ID.ToString() == "RNtx" + ncampo)
                            {
                                if (ctrltxt.Text.Trim() != "")
                                {
                                    strvalores += separ + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";
                                    where += condi + ncampo + "=" + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                        {
                            RadDatePicker ctrdate = (RadDatePicker)c;
                            if (ctrdate.ID.ToString() == "Rdte" + ncampo)
                            {
                                if (ctrdate.SelectedDate.ToString() != "")
                                {
                                    strvalores += separ + "'" + ctrdate.SelectedDate.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";
                                    where += condi + ncampo + "=" + "'" + ctrdate.SelectedDate.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }
                            }
                        }
                    }
                }
            }
            if (strvalores != "" && strcampos != "")
            {
                datos.Valor = strvalores;
                datos.Descrip = strcampos;
                datos.Where = where;
                listallaves.Add(datos);
            }

            if (validavac == 1)
            {
                listallaves.Clear();
            }

            return listallaves;
        }

        public IList<ComboDTO> obtenerDtollaveUpdt(UpdatePanel contentPlaceHolder)
        {
            ComboDTO datos = new ComboDTO();
            IList<ComboDTO> listallaves = new List<ComboDTO>();
            //string Value = "";
            //Busca los controles RadComboBox
            var ncamp = CMPrelagrid.Split(',');
            //string consult = "";
            string strvalores = "";
            string strcampos = "";
            string separ = "";
            int validavac = 0;
            string condi = "";
            string where = "";
            string campotipodoc = "";
            string valortiodoc = "";

            if (!string.IsNullOrEmpty(TipoDocument) && Session["buscar"] == null)
            {
                var tipodocu = TipoDocument.Split(':');
                campotipodoc = tipodocu[1].ToString();
                valortiodoc = "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
            }

            foreach (string ncampo in ncamp)
            {
                if (campotipodoc == ncampo)
                {
                    strvalores += separ + "" + valortiodoc + "";
                    strcampos += separ + ncampo;
                    separ = ",";
                    where += condi + ncampo + "=" + "" + valortiodoc + "";
                    condi = " AND ";
                }
                else
                {

                    foreach (Control c in contentPlaceHolder.Controls[0].Controls)
                    {

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;


                            string cmp = "";
                            int iniindex = ctrlcbo.ID.IndexOf("__");
                            int finindex = ctrlcbo.ID.LastIndexOf("__");
                            int iniciar = finindex - iniindex;

                            if (finindex != -1)
                            {
                                cmp = ctrlcbo.ID.Substring(iniciar, finindex);
                            }
                            else
                            {
                                cmp = ctrlcbo.ID;
                            }

                            if (cmp == "cbo" + ncampo)
                            {

                                if (ctrlcbo.SelectedValue != "")
                                {
                                    strvalores += separ + "'" + ctrlcbo.SelectedValue.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";

                                    where += condi + ncampo + "=" + "'" + ctrlcbo.SelectedValue.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }
                            }
                        }
                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                        {
                            RadTextBox ctrltxt = (RadTextBox)c;
                            if (ctrltxt.ID.ToString() == "Rtxt" + ncampo)
                            {

                                if (ctrltxt.Text.Trim() != "")
                                {
                                    strvalores += separ + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";
                                    where += condi + ncampo + "=" + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }

                            }
                        }
                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                        {
                            RadNumericTextBox ctrltxt = (RadNumericTextBox)c;
                            if (ctrltxt.ID.ToString() == "RNtx" + ncampo)
                            {
                                if (ctrltxt.Text.Trim() != "")
                                {
                                    strvalores += separ + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";
                                    where += condi + ncampo + "=" + "'" + ctrltxt.Text.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }
                            }
                        }

                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                        {
                            RadDatePicker ctrdate = (RadDatePicker)c;
                            if (ctrdate.ID.ToString() == "Rdte" + ncampo)
                            {
                                if (ctrdate.SelectedDate.ToString() != "")
                                {
                                    strvalores += separ + "'" + ctrdate.SelectedDate.ToString().Trim() + "'";
                                    strcampos += separ + ncampo;
                                    separ = ",";
                                    where += condi + ncampo + "=" + "'" + ctrdate.SelectedDate.ToString().Trim() + "'";
                                    condi = " AND ";
                                }
                                else
                                {
                                    validavac = 1;
                                }
                            }
                        }

                    }
                }
            }
            if (strvalores != "" && strcampos != "")
            {
                datos.Valor = strvalores;
                datos.Descrip = strcampos;
                datos.Where = where;
                listallaves.Add(datos);
            }

            if (validavac == 1)
            {
                listallaves.Clear();
            }

            return listallaves;
        }


        public void Cargarlista(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo)
        {

            //where = "where " + where;
            string sqlSelectCommand = "SELECT   " + Campoid + ",rtrim(" + Camponombre + ")as " + Camponombre + "  from [" + ntabla + "] ";
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            //adapter.SelectCommand.Parameters.AddWithValue("@text", texto);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            foreach (DataRow dataRow in dataTable.Rows)
            {
                RadComboBoxItem item = new RadComboBoxItem();
                item.Text = (string)dataRow[Camponombre];
                item.Value = dataRow[Campoid].ToString();
                rcombo.Items.Add(item);
                item.DataBind();
            }
        }


        protected void RadgvGeneralGrid_InsertCommand(object source, Telerik.Web.UI.GridInsertedEventArgs e)
        {
            GridEditableItem editedItem = e.Item as GridEditableItem;
            RadNumericTextBox number = (RadNumericTextBox)editedItem.FindControl("RadNumericTextBoxNumber");
        }

        protected void RadgvGeneralGrid_UpdateCommand(object source, GridUpdatedEventArgs e)
        {
            GridEditableItem editedItem = e.Item as GridEditableItem;
            int idx = e.Item.ItemIndex;
            RadTextBox rtb;
            rtb = (RadTextBox)editedItem.FindControl("RadTextBoxTitle");
        }

        protected string validaformulariogrid(DataTable dt)
        {
            string resultado = "";

            if (dt.Rows.Count > 0)
            {
                string sqlSelectCommand = "SELECT * FROM CUENTAS WHERE CUE_TERMIN = 'S' ";

                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DTCuentas = new DataTable();
                adapter.Fill(DTCuentas);

                DataTable DTValida = new DataTable();
                DTValida = dt;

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
                        RadGrid rg = new RadGrid();
                        Session["TabGrillNoSQL"] = dt;
                        rg.DataSource = dt;
                    }
                }
            }

            return resultado;
        }

        /// <param name="ghostScriptPath">El path donde está el archivo de GhostScript. Ejemplo "C:\Program Files\gs\gs8.71\bin\gswin32c.exe"</param>
        /// <param name="numberOfCopies">Número de copias.</param>
        /// <param name="printerName">Nombre de la impresora. Ejemplo \\server_name\printer_name</param>
        /// <param name="pdfFileName">path del archivo pdf.</param>
        /// <returns></returns>
        public bool PrintPDF(string ghostScriptPath, int numberOfCopies, string printerName, string pdfFileName)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.Arguments = " -dPrinted -dBATCH -dNOPAUSE -dNOSAFER -q -dNumCopies=" + Convert.ToString(numberOfCopies) + " -sDEVICE=ljet4 -sOutputFile=\"\\\\spool\\" + printerName + "\" \"" + pdfFileName + "\" ";
            startInfo.FileName = ghostScriptPath;
            startInfo.UseShellExecute = false;

            startInfo.RedirectStandardError = true;
            startInfo.RedirectStandardOutput = true;

            Process process = Process.Start(startInfo);

            Console.WriteLine(process.StandardError.ReadToEnd() + process.StandardOutput.ReadToEnd());

            process.WaitForExit(30000);
            if (process.HasExited == false) process.Kill();

            return process.ExitCode == 0;
        }

    }
}




