using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;
using System.IO;


namespace GrupoCargo.UserControl
{
    public partial class General : System.Web.UI.UserControl
    {
        GeneralDAO genraldat = new GeneralDAO();

        IList<GeneralDTO> listaGB = new List<GeneralDTO>();
        IList<GeneralDTO> listaCO = new List<GeneralDTO>();
        IList<ComboDTO> listacombo = new List<ComboDTO>();
        IList<GridDTO> ListaEstrctv = new List<GridDTO>();
        DataTable datadt = new DataTable();
        DataTable data = new DataTable();
        string idcodigo, ntabl,filtrobusqueda;
        ContentPlaceHolder cont = new ContentPlaceHolder();
        string name, fv, nametitu, nameGb, namellave, naselectqy, llcabe, cons, idcampo, Vidcampo, namerequeri, conqstr, Campxd, cmdef, vdef, fproces, nameEmp;
        bool Valbus;
        int requeridoval;
        string empresa = "";
        string numero="";


        #region  Se Registrar las Propiedades del Control

        public string filtro
        {
            get { return fv; }
            set { fv = value; }
        }


        public DataTable dtConsulta
        {
            get
            {
                return data;
            }
        }

        public ContentPlaceHolder CarControl
        {
            get { return cont; }
            set { cont = value; }
        }


        public string Titulo
        {
            get { return nametitu; }
            set { nametitu = value; }
        }


        public string consulta
        {
            get { return cons; }
            set { cons = value; }
        }


        private string Ntabla
        {
            get { return ntabl; }
            set { ntabl = value; }
        }

        public string FechaProceso
        {
            get { return fproces; }
            set { fproces = value; }
        }


        public string selectquery
        {
            get { return naselectqy; }
            set { naselectqy = value; }
        }

        public string llave
        {
            get { return namellave; }
            set { namellave = value; }
        }

        public string CamposRequerid
        {
            get { return namerequeri; }
            set { namerequeri = value; }
        }

        public string relagrid
        {
            get { return llcabe; }
            set { llcabe = value; }
        }

        public string SPGrabar
        {
            get { return nameGb; }
            set { nameGb = value; }
        }

        public string NameSPConsulta
        {
            get { return name; }
            set { name = value; }
        }

        public string SPContEmpresa
        {
            get { return nameEmp; }
            set { nameEmp = value; }
        }
        public IList<GeneralDTO> GrabarItems
        {
            get
            {
                return listaGB;
            }
        }

        public IList<GeneralDTO> ConsultarItems
        {
            get
            {
                return listaCO;
            }
        }


        public IList<ComboDTO> listarcombo
        {
            get
            {
                return listacombo;
            }
        }

        public string CodigosGen
        {
            get { return idcodigo; }
            set { idcodigo = value; }
        }

        public string CamposIns
        {
            get { return idcampo; }
            set { idcampo = value; }
        }


        public string VCamposIns
        {
            get { return Vidcampo; }
            set { Vidcampo = value; }
        }

        internal void Cargarlistapor(string v1, string v2, string v3, object cboTER_FACT, string v4, string v5)
        {
            throw new NotImplementedException();
        }

        public bool ValidaBuscar
        {
            get { return Valbus; }
            set { Valbus = value; }
        }


        internal IList<GridDTO> listarEstruct
        {
            get { return ListaEstrctv; }
            set { ListaEstrctv = value; }
        }
        public string ConsulQstring
        {
            get { return conqstr; }
            set { conqstr = value; }
        }


        public string CampXDefectcab
        {
            get { return Campxd; }
            set { Campxd = value; }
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

        internal void LoadGeneralGrid(String CustomerID)
        {

        }

        #endregion

        public IList<GeneralDTO> AddParamGraba(string parametro, string valor, DbType tipo)
        {
            IList<CIUDAD> ciudadListDTO = new List<CIUDAD>();

            GeneralDTO GeneralDTO = new GeneralDTO();
            GeneralDTO.parametro = parametro;
            GeneralDTO.valor = valor;
            GeneralDTO.tipo = tipo;
            GrabarItems.Add(GeneralDTO);
            return GrabarItems;
        }


        public IList<GeneralDTO> AddParamConsulta(string parametro, string valor, DbType tipo)
        {
            IList<CIUDAD> ciudadListDTO = new List<CIUDAD>();
            GeneralDTO GeneralDTO = new GeneralDTO();
            GeneralDTO.parametro = parametro;
            GeneralDTO.valor = valor;
            GeneralDTO.tipo = tipo;
            ConsultarItems.Add(GeneralDTO);
            return ConsultarItems;
        }

        public string SPConsulta(string NameProcedure, string empresa)
        {
            NameSPConsulta = NameProcedure;
            SPContEmpresa = empresa;
            return NameSPConsulta;
        }
        public void recargar()
        {
            if (IsPostBack)
            {
                cargardatosprins2(RadgvGeneral);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Persona"] == null)
            {
                Response.Redirect("~/Iniciar.aspx");
                return;
                
            }
            

            lblTituloGen.Text = Titulo;
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            Page.Title = empresa;

            if (!IsPostBack)
            {
                filtro = "";
                if (Session["DatosEXTERNOS"] == null)
                {
                    Session["ConsulWher"] = "";
                    Session["buscar"] = null;
                }
                RdteProceso.SelectedDate = DateTime.Now;
            }
            else
            {

            }
            Session["idCabeza"] = llave;

            var prueba = Application["empresa"];

        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            GuardarInfoForm();
        }

        protected void BtnBuscar_Click(object sender, EventArgs e)
        {

        }


        public void GuardarInfoForm()
        {
            try
            {
                RadNotificationMensajes.Show("La Informacion se Ingreso con Exito");
            }
            catch
            {
                RadNotificationMensajes.Show("Error al Ingresar la Informacion");
            }
        }

        protected void RadgvGeneral_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            cargaDatos();
        }

        protected void RadgvGeneral_PreRender(object sender, EventArgs e)
        {

            if (IsPostBack)
            {
                if (RadgvGeneral.MasterTableView.Items.Count == 1 && Valbus == true)
                {
                    cargardatosprins(RadgvGeneral);
                }
            }
        }



        protected void RadgvGeneral_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            e.Column.AutoPostBackOnFilter = true;
            e.Column.FilterImageUrl = "~/Images/buscarfiltro.png";
            //e.Column.CurrentFilterValue = string.Empty;
            //e.Column.ListOfFilterValues = null;

        }



        protected void RadgvGeneral_Init(object sender, System.EventArgs e)
        {
            // Session["buscar"] = null;
            limpiar();
            GridFilterMenu menu = RadgvGeneral.FilterMenu;

            menu.Visible = false;

            //int i = 0;
            //while (i < menu.Items.Count)
            //{
            //    //    if (menu.Items[i].Text == "Contiene")
            //    //    {
            //    //        i++;
            //    //    }
            //    //    else
            //    //    {
            //    menu.Items.RemoveAt(i);
            //}
            //}
        }
        void cargardatosprins(RadGrid grv)
        {

            Session["buscar"] = true;
            GridEditableItem item = grv.MasterTableView.Items[0] as GridEditableItem;
            string llaveValor = "";
            string consulta = "";
            string consultaQ = "";
            string condicionQ = "";
            string condicion = "";
            var llaves = RadgvGeneral.MasterTableView.DataKeyNames;

            string separ = "";
            string consulidCabeza = "";
            foreach (string i in llaves)
            {
                llaveValor = item.GetDataKeyValue(i).ToString().Trim();
               
                consulta += condicion + i + "='" + llaveValor + "'";
                condicion = " AND ";
                consulidCabeza += separ + i + "='" + llaveValor + "'";
                separ = ",";
                Session["idCabeza"] = consulidCabeza;
                Session["CargarGrilla"] = true;
                consultaQ += condicionQ + i + "='" + llaveValor + "'";
                condicionQ = "&";
                string querystring = consultaQ;
                Session["DatakeyCabeza"] = "?" + consultaQ.ToString();
            }


            if (ConsulQstring != null)
            {
                string consulstr = "";
                string condistr = "&";
                var cqstr = ConsulQstring.Split(',');
                foreach (string ncamp in cqstr)
                {
                    consulstr += condistr + ncamp + "='" + item[ncamp].Text.Trim() + "'";
                    Session["DatakeyCabeza"] = "?" + consultaQ.ToString() + consulstr.ToString();
                }
            }


            Page page1 = new Page();

            UserControl.GeneralGrid controlToLoad = new UserControl.GeneralGrid();
            controlToLoad.CodigosGen = CodigosGen;
            DataTable dtcomman = new DataTable();
            dtcomman = Session["DatosDetalle"] as DataTable;
            dtConsulta.Merge(dtcomman.Select(consulta).CopyToDataTable());
            Session["ConsulWher"] = consulta;
            //Session["gridcar"] = "1";
            CargarControles(CarControl, dtConsulta, false);
            // listarcombo.Clear();
            RadgvGeneral.DataSource = dtConsulta;
            RadgvGeneral.DataBind();
        }

        void cargardatosprins2(RadGrid grv)
        {

            Session["buscar"] = true;
            GridEditableItem item = grv.MasterTableView.Items[0] as GridEditableItem;
            string llaveValor = "";
            string consulta = "";
            string consultaQ = "";
            string condicionQ = "";
            string condicion = "";
            string numero="";
            var llaves = RadgvGeneral.MasterTableView.DataKeyNames;            
            string separ = "";
            string consulidCabeza = "";
            foreach (string i in llaves)
            {
                llaveValor = item.GetDataKeyValue(i).ToString().Trim();
                if (i == "NUMERO")
                {
                    numero = llaveValor;
                }
                consulta += condicion + i + "='" + llaveValor + "'";
                condicion = " AND ";
                consulidCabeza += separ + i + "='" + llaveValor + "'";
                separ = ",";
                Session["idCabeza"] = consulidCabeza;
                Session["CargarGrilla"] = true;
                consultaQ += condicionQ + i + "='" + llaveValor + "'";
                condicionQ = "&";
                string querystring = consultaQ;
                Session["DatakeyCabeza"] = "?" + consultaQ.ToString();
            }


            if (ConsulQstring != null)
            {
                string consulstr = "";
                string condistr = "&";
                var cqstr = ConsulQstring.Split(',');
                foreach (string ncamp in cqstr)
                {
                    consulstr += condistr + ncamp + "='" + item[ncamp].Text.Trim() + "'";
                    Session["DatakeyCabeza"] = "?" + consultaQ.ToString() + consulstr.ToString();
                }
            }


            Page page1 = new Page();
            UserControl.GeneralGrid controlToLoad = new UserControl.GeneralGrid();
            controlToLoad.CodigosGen = CodigosGen;
            DataTable dtcomman = new DataTable();
            string sql;
            string based="";
            if (empresa == "ULS")
            {
                based = "ULS";
            }
            if (empresa == "OVERSEAS")
            {
                based = "OVERSE";
            }
            if (empresa == "BVL")
            {
                based = "BON_VOYA";
            }
            if (empresa == "KEY")
            {
                based = "Key_agencia";
            }
            sql = "SELECT * FROM "+ based + ".dbo.FILECAB WHERE NUMERO = '" + numero + "'";
            dtcomman = genraldat.ListarGeneral2(sql, empresa);
            //dtcomman = Session["DatosDetalle"] as DataTable;
            dtConsulta.Merge(dtcomman.Select(consulta).CopyToDataTable());
            Session["ConsulWher"] = consulta;
            //Session["gridcar"] = "1";
            CargarControles(CarControl, dtConsulta, false);
            // listarcombo.Clear();
            RadgvGeneral.DataSource = dtConsulta;
            RadgvGeneral.DataBind();
        }
        void CosulValidaDatos()
        {
            DataTable dtvalidacons = new DataTable();
            dtvalidacons = genraldat.ListarGeneral(ConsultarItems, NameSPConsulta, SPContEmpresa);
            if (dtvalidacons.Rows.Count > 0)
            {
                CargarControles(CarControl, dtvalidacons, false);
            }
        }

        public void cargaDatos()
        {
            if (CodigosGen.Length > 0)
            {
                DataTable dt1 = new DataTable();
                DataTable dt0 = new DataTable();
                UserControl.GeneralGrid controlToLoad = new UserControl.GeneralGrid();
                var Codigos = CodigosGen.Split(',');

                listarEstruct = genraldat.TraerStrucEncaGrid(Codigos[0].ToString().Trim());

                DataSet ds = new DataSet();
                Ntabla = listarEstruct[0].tab_encab.ToString().Trim();
                ds = genraldat.ConsultaInfoCab(Ntabla, filtro, empresa);
                llave = listarEstruct[0].segs_enca.ToString().Trim();


                if (!string.IsNullOrEmpty(CamposRequerid))

                {
                    Session["CamposRQ"] = llave + "," + CamposRequerid;
                }
                else
                {
                    Session["CamposRQ"] = llave;
                }

                dt1 = ds.Tables[0];
                Session["Ntabla"] = Ntabla;

                consulta = "";
                string condicion = "";
                var llaves = llave.Split(',');
                foreach (string i in llaves)
                {
                    consulta += condicion + i + "<>''";
                    condicion = " AND ";
                }
                Session["llave"] = llave;
                DataRow[] Rows;
                Rows = dt1.Select(consulta);
                dt0.Merge(dt1);
                Session["DatosDetalle"] = dt0;

                RadgvGeneral.DataSource = dt0;
                RadgvGeneral.MasterTableView.DataKeyNames = llaves;
            }
        }

        public void cargargrilla(DataTable dt)
        {
            RadgvGeneral.DataSource = dt;
            RadgvGeneral.DataBind();
        }
        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectquery))
            {
                var campos = selectquery.Split(',');
                for (int i = 1; i < RadgvGeneral.MasterTableView.ColumnSettings.Count; i++)
                {
                    RadgvGeneral.MasterTableView.GetColumn(RadgvGeneral.MasterTableView.ColumnSettings[i].UniqueName.ToString()).Display = false;
                }
                foreach (string i in campos)
                {
                    var conver = i.Replace("__", ",").ToString();
                    var alias = conver.Split(',');

                    if (alias.Count() > 1)
                    {
                        RadgvGeneral.MasterTableView.GetColumn(alias[0]).HeaderText = alias[1].ToString();
                        RadgvGeneral.MasterTableView.GetColumn(alias[0]).Display = true;
                    }
                    else
                    {
                        RadgvGeneral.MasterTableView.GetColumn(i).Display = true;
                    }

                    RadgvGeneral.MasterTableView.GetColumn("btnBuscar").Display = true;
                }

                RadgvGeneral.Rebind();
            }

            if (!string.IsNullOrEmpty(NameSPConsulta))
            {
                CosulValidaDatos();
            }

            if (!string.IsNullOrEmpty(FechaProceso))
            {
                var FechaProcesoV = FechaProceso.Split(';');
                string mensaje = "";
                string condi = "";
                RadDatePicker rdtpoker = (RadDatePicker)FindControl("Rdte" + FechaProcesoV[0].ToString());
                RadDatePicker ctrldtp = new RadDatePicker();
                if (FechaProcesoV.Count() > 2)
                {
                    ctrldtp = (RadDatePicker)CarControl.FindControl("Rdte" + FechaProcesoV[2].ToString());
                }

                RadNotificationMensajes.TitleIcon = "Revisar";
                DateTime Feproceso = DateTime.Parse(rdtpoker.SelectedDate.ToString());
                DateTime feproc = DateTime.Parse(Feproceso.ToString("MMMM dd, yyyy"));
                if (!string.IsNullOrEmpty(ctrldtp.SelectedDate.ToString()))
                {
                    ctrldtp.SelectedDate = rdtpoker.SelectedDate;

                    DateTime Fecha = DateTime.Parse(ctrldtp.SelectedDate.ToString());
                    DateTime fechadocu = DateTime.Parse(Fecha.ToString("MMMM dd, yyyy"));
                    if (fechadocu.Year != Feproceso.Year || fechadocu.Month != Feproceso.Month)
                    {
                        mensaje = "La " + FechaProcesoV[2].ToString() + " esta fuera del rango de la fecha de proceso";
                    }
                }

                DataSet dsest = new DataSet();
                string y = DateTime.Now.Year.ToString();
                string fepro = Feproceso.ToString("MM/dd/yyyy");
                string docu = FechaProcesoV[1];
                RadComboBox ctrdocu = (RadComboBox)CarControl.FindControl("cbo" + docu);


                if (!string.IsNullOrEmpty(ctrdocu.SelectedValue.ToString().Trim()) && (Ntabla != null))
                {

                    var ndocordenar = llave.Split(',');

                    dsest = genraldat.ConsultaAPL_EST(y, ctrdocu.SelectedValue.ToString(), fepro, FechaProcesoV[0].ToString(), Ntabla, docu, ndocordenar[1].ToString(), empresa);

                    int mes = DateTime.Now.Month;
                    string cadena = "";
                    if (dsest.Tables.Count > 0)
                    {
                        if (dsest.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in dsest.Tables[0].Rows)
                            {
                                if (row[0] != null)
                                {
                                    DateTime fechacrea = DateTime.Parse(row[0].ToString());
                                    DateTime fecr = DateTime.Parse(fechacrea.ToString("MMMM dd, yyyy"));
                                    if (feproc < fecr)
                                    {
                                        mensaje = "Existe fecha de proceso posterior a la fecha seleccionada";
                                    }
                                }
                            }
                        }

                        if (dsest.Tables[1].Rows.Count > 0)
                        {
                            foreach (DataRow row in dsest.Tables[1].Rows)
                            {
                                if (row[1] != null)
                                {
                                    cadena = row[1].ToString().Replace("N", "").Trim();
                                }
                            }
                        }

                    }

                    if (cadena.Length >= mes)
                    {
                        mensaje += condi + "el proceso ya se encuentra cerrado";
                    }
                }
                else
                {
                    if (IsPostBack)
                    {
                        mensaje = "Recuerde que el documento es obligatorio";
                    }
                }
                if (mensaje != "")
                {
                    Divmensaje.Visible = false;
                    Divmensaje.InnerText = mensaje;
                    return;
                }
                else
                {
                    Divmensaje.Visible = false;
                }
            }



            if (Session["DatosEXTERNOS"] != null)
            {
                cargainfoexterno();
            }
        }

        protected void RadgvGeneral_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridDataItem)
            {

            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {

            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            if (Session["Persona"] == null)
            {
                Response.Redirect("~/Iniciar.aspx");
                return;
            }


            if (!string.IsNullOrEmpty(FechaProceso))
            {
                var FechaProcesoV = FechaProceso.Split(';');
                RdteProceso.ID = "Rdte" + FechaProcesoV[0];
                RdteProceso.Visible = true;
                Lblproceso.Visible = true;
                RdteProceso.SelectedDate = DateTime.Now;
            }
            else
            {
                RdteProceso.Visible = false;
                Lblproceso.Visible = false;
            }
            GeneralDAO gnda = new GeneralDAO();
            DataSet ds = new DataSet();
            var PaginaPhat = HttpContext.Current.Request.Url.AbsolutePath;
            string query = "SELECT convert(char(1),crear)+convert(char(1),leer)+convert(char(1),actualizar) as permiso FROM RolOpcion rop inner join Opcion op on op.IdOpcion = rop.idOpcion inner join Empresa emp on emp.idEmpresa=rop.idEmpresa where  URL = '~" + PaginaPhat + "' and emp.nombre='" + empresa + "'";
            ds = gnda.Consulval(query, "ULS");
            //string permisos = ds.Tables[0].Rows[0]["permiso"].ToString();
            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
            //if (!string.IsNullOrEmpty(permisos))
            //{
            //    string digpermiso = permisos;// persona.roles[0].permisos.ToString();
            //    if (digpermiso.Substring(1, 1).ToString() != "1")
            //    {
            //        //RadgvGeneral.Columns[0].Visible = false;
            //        //RadgvGeneral.AllowFilteringByColumn = false;
            //        RadgvGeneral.Enabled = false;
            //    }
            //    else
            //    {
            //        RadgvGeneral.Enabled = true;
            //    }
            //}
        }
 
        public void RadgvGeneral_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            Session["validarLiberacion"] = true;
            Session["descarga"] = false;
            if (e.CommandName == RadGrid.FilterCommandName)
            {
                limpiar();
                Session["buscar"] = true;                
                filtro = "";
                string Condi = "";
                string columnafil = "";
                GridFilteringItem ditem = (GridFilteringItem)e.Item;               
                for (int i = 3; i <= ditem.OwnerTableView.ColumnSettings.Count - 1; i++)
                {
                    columnafil = ditem.OwnerTableView.ColumnSettings[i].UniqueName.ToString();

                    if (ditem[columnafil].Controls[0].GetType().ToString().Equals("System.Web.UI.WebControls.TextBox"))
                    {

                        TextBox box1 = ditem[columnafil].Controls[0] as TextBox;
                        
                        if (box1.Text.Trim() != "")
                        {
                            filtro += Condi + columnafil.ToString().Trim() + " like '" + box1.Text.Trim().ToString() + "%'";
                            Condi = " AND ";
                        }
                    }
                }
                filtro = " WHERE " + filtro;            
                Valbus = true;

            }
            
            if (e.CommandName.Equals("Buscar"))
            {
                limpiar();
                Session["observacion"] = null;          
                Session["buscar"] = true;
                Session["datos"] = null;
                GridEditableItem item = e.Item as GridEditableItem;
                string llaveValor = "";
                string consulta = "";
                string consultaQ = "";
                string condicionQ = "";
                string condicion = "";
                var llaves = RadgvGeneral.MasterTableView.DataKeyNames;

                string separ = "";
                string consulidCabeza = "";

                foreach (string i in llaves)
                {
                    llaveValor = item.GetDataKeyValue(i).ToString().Trim();
                    consulta += condicion + i + "='" + llaveValor + "'";
                    condicion = " AND ";
                    consulidCabeza += separ + i + "=" + llaveValor;

                    separ = ",";
                    Session["idCabeza"] = consulidCabeza;

                    Session["CargarGrilla"] = true;
                    consultaQ += condicionQ + i + "='" + llaveValor + "'";
                    condicionQ = "&";
                    string querystring = consultaQ;
                    Session["DatakeyCabeza"] = "?" + consultaQ.ToString();
                }

                if (ConsulQstring != null)
                {

                    string consulstr = "";
                    string condistr = "&";

                    var cqstr = ConsulQstring.Split(',');
                    foreach (string ncamp in cqstr)
                    {
                        consulstr += condistr + ncamp + "='" + item[ncamp].Text.Trim() + "'";

                        Session["DatakeyCabeza"] = "?" + consultaQ.ToString() + consulstr.ToString();
                    }
                }

                Page page1 = new Page();

                UserControl.GeneralGrid controlToLoad = new UserControl.GeneralGrid();
                controlToLoad.CodigosGen = CodigosGen;
                DataTable dtcomman = new DataTable();
                dtcomman = Session["DatosDetalle"] as DataTable; 
                dtConsulta.Merge(dtcomman.Select(consulta).CopyToDataTable());
                Session["ConsulWher"] = consulta;
                //Session["gridcar"] = "1";
                CargarControles(CarControl, dtConsulta, false);
                RadgvGeneral.DataSource = dtConsulta;
                RadgvGeneral.DataBind();
            }
        }
   
        public void Cargarlista(string texto, RadComboBox rcombo)
        {
            string sqlSelectCommand = "";

            foreach (var elemento in listarcombo)
            {
                if (elemento.comboID == rcombo.ID)
                {
                    if (elemento.Condiccion != true)
                    {

                        if (elemento.buscapor != null)
                            sqlSelectCommand = "SELECT  DISTINCT top(10) rtrim(" + elemento.Valor + ") as " + elemento.Valor + ", rtrim(" + elemento.Valor.Trim() + ") + '-' + rtrim(" + elemento.Descrip.Trim() + ") as " + elemento.Descrip + " from [" + elemento.ntabla + "] WHERE rtrim(" + elemento.Valor.Trim() + ") + '-' + rtrim(" + elemento.Descrip.Trim() + ") LIKE '%'+ @text + '%'" + elemento.Where;
                        else
                            sqlSelectCommand = "SELECT  DISTINCT top(10) rtrim(" + elemento.Valor + ") as " + elemento.Valor + ", rtrim(" + elemento.Descrip.Trim() + ") as " + elemento.Descrip + " from [" + elemento.ntabla + "] WHERE [" + elemento.Descrip + "] LIKE '%'+ @text + '%'" + elemento.Where;
                    }
                    else
                    {
                        string where = "";
                        int iniindexid1 = elemento.Descrip.IndexOf("as");
                        if (iniindexid1 != -1)
                        {
                            int fin = (elemento.Descrip.Length) - iniindexid1;
                            where = elemento.Descrip.Remove(iniindexid1, fin).Trim();
                        }
                        else
                        {
                            where = elemento.Descrip;
                        }
                        if (elemento.Where == "")
                        {
                            if (elemento.buscapor != null)
                            {
                                sqlSelectCommand = "SELECT  DISTINCT top(10) rtrim(" + elemento.Valor + ") as " + elemento.Valor + ", rtrim(" + elemento.Valor.Trim() + ") + '-' + rtrim(" + elemento.Descrip.Trim() + ") as " + elemento.Descrip + " from [" + elemento.ntabla + "] WHERE rtrim(" + elemento.Valor.Trim() + ") + '-' + rtrim(" + elemento.Descrip.Trim() + ") LIKE '%'+ @text + '%'";
                            }
                            else
                            {
                                sqlSelectCommand = "SELECT  DISTINCT top(10) " + elemento.Valor + "," + elemento.Descrip.Trim() + " from [" + elemento.ntabla + "] WHERE " + where + " LIKE '%'+ @text + '%'";
                            }
                        }
                        else
                        {
                            if (elemento.buscapor != null)
                            {
                                //sqlSelectCommand = "SELECT  DISTINCT top(10) rtrim(" + elemento.Valor + ") as " + elemento.Valor + ", rtrim(" + elemento.Valor.Trim() + ") + '-' + rtrim(" + elemento.Descrip.Trim() + ") as " + elemento.Descrip + " from [" + elemento.ntabla + "] WHERE rtrim(" + elemento.Valor.Trim() + ") + '-' + rtrim(" + elemento.Descrip.Trim() + ") LIKE '%'+ @text + '%' and " + elemento.Where;
                                sqlSelectCommand = "SELECT  top(10) rtrim(" + elemento.Valor + ") as " + elemento.Valor + ", rtrim(" + elemento.Valor.Trim() + ") + '-' + rtrim(" + elemento.Descrip.Trim() + ") as " + elemento.Descrip + " from [" + elemento.ntabla + "] WHERE rtrim(" + elemento.Valor.Trim() + ") + '-' + rtrim(" + elemento.Descrip.Trim() + ") LIKE '%'+ @text + '%' and " + elemento.Where;
                            }
                            else
                            {
                                //sqlSelectCommand = "SELECT  DISTINCT top(10) " + elemento.Valor + "," + elemento.Descrip.Trim() + " from [" + elemento.ntabla + "] WHERE " + where + " LIKE '%'+ @text + '%' and " + elemento.Where;
                                sqlSelectCommand = "SELECT  top(10) " + elemento.Valor + "," + elemento.Descrip.Trim() + " from [" + elemento.ntabla + "] WHERE " + where + " LIKE '%'+ @text + '%' and " + elemento.Where;
                            }
                        }

                        int iniindexid = elemento.Valor.IndexOf("as");
                        if (iniindexid != -1)
                            elemento.Valor = elemento.Valor.Remove(0, iniindexid + 3);

                        int iniindexno = elemento.Descrip.IndexOf("as");

                        if (iniindexno != -1)
                            elemento.Descrip = elemento.Descrip.Remove(0, iniindexno + 3);
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
                    ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.SelectCommand.Parameters.AddWithValue("@text", texto);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    rcombo.Items.Clear();
                    foreach (DataRow dataRow in dataTable.Rows)
                    {
                        RadComboBoxItem item = new RadComboBoxItem();
                        item.Text = dataRow[elemento.Descrip].ToString();
                        item.Value = dataRow[elemento.Valor].ToString();
                        rcombo.Items.Add(item);
                        item.DataBind();
                    }
                }
            }
        }


        public void Cargarlista(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo, string where)
        {

            ComboDTO comboDTO = new ComboDTO();
            comboDTO.Descrip = Camponombre;
            comboDTO.ntabla = ntabla;
            comboDTO.Valor = Campoid;
            comboDTO.comboID = rcombo.ID;
            comboDTO.Where = " and " + where;
            listarcombo.Add(comboDTO);
        }



        public void Cargarlista(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo)
        {
            ComboDTO comboDTO = new ComboDTO();
            comboDTO.Descrip = Camponombre;
            comboDTO.ntabla = ntabla;
            comboDTO.Valor = Campoid;
            comboDTO.comboID = rcombo.ID;
            comboDTO.Where = "";
            listarcombo.Add(comboDTO);
        }


        public void Cargarlista(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo, string where, bool condicionselect)
        {
            ComboDTO comboDTO = new ComboDTO();
            comboDTO.Descrip = Camponombre;
            comboDTO.ntabla = ntabla;
            comboDTO.Valor = Campoid;
            comboDTO.comboID = rcombo.ID;
            comboDTO.Where = where;
            comboDTO.Condiccion = condicionselect;
            listarcombo.Add(comboDTO);
        }


        public void Cargarlista(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo, bool condicionselect)
        {
            ComboDTO comboDTO = new ComboDTO();
            comboDTO.Descrip = Camponombre;
            comboDTO.ntabla = ntabla;
            comboDTO.Valor = Campoid;
            comboDTO.comboID = rcombo.ID;
            comboDTO.Where = "";
            comboDTO.Condiccion = condicionselect;
            listarcombo.Add(comboDTO);
        }


        public void Carglistamanual(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo, string where)
        {
            string sqlSelectCommand = "";

            sqlSelectCommand = "SELECT  " + Campoid + "," + Camponombre + "  from [" + ntabla + "] " + "where " + where;

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            rcombo.Items.Clear();
            foreach (DataRow dataRow in dataTable.Rows)
            {
                RadComboBoxItem item = new RadComboBoxItem();
                item.Text = (string)dataRow[Camponombre];
                item.Value = dataRow[Campoid].ToString().Trim();
                rcombo.Items.Add(item);
                item.DataBind();
            }
        }


        public void Cargarlista(string Campoid, string AliasID, string Camponombre, string ntabla, RadComboBox rcombo, bool condicionselect)
        {
            string idcmb = "";
            if (rcombo.ID.Substring(0, 1).ToString() == "_" || rcombo.ID.Substring(0, 1).ToString() == "N")
            {
                idcmb = rcombo.ID.Substring(4).ToString().Trim();
            }
            else
            {
                idcmb = rcombo.ID.Substring(3).ToString().Trim();
            }

            var conver = idcmb.Replace("__", ",").ToString();
            var SepID = conver.Split(',');

            foreach (string Aliasid in SepID)
            {
                ComboDTO comboDTO = new ComboDTO();
                comboDTO.Descrip = Camponombre;
                comboDTO.ntabla = ntabla;
                comboDTO.Valor = Campoid;
                comboDTO.comboID = rcombo.ID;
                comboDTO.AliasID = Aliasid;
                comboDTO.Where = "";
                comboDTO.Condiccion = condicionselect;
                if (!listarcombo.Contains(comboDTO))
                    listarcombo.Add(comboDTO);
            }
        }

        public void Cargarlista(string Campoid, string AliasID, string Camponombre, string ntabla, RadComboBox rcombo, string where, bool condicionselect)
        {
            string idcmb = "";
            if (rcombo.ID.Substring(0, 1).ToString() == "_" || rcombo.ID.Substring(0, 1).ToString() == "N")
            {
                idcmb = rcombo.ID.Substring(4).ToString().Trim();
            }
            else
            {
                idcmb = rcombo.ID.Substring(3).ToString().Trim();
            }
            var conver = idcmb.Replace("__", ",").ToString();
            var SepID = conver.Split(',');

            foreach (string Aliasid in SepID)
            {
                ComboDTO comboDTO = new ComboDTO();
                comboDTO.Descrip = Camponombre;
                comboDTO.ntabla = ntabla;
                comboDTO.Valor = Campoid;
                comboDTO.comboID = rcombo.ID;
                comboDTO.AliasID = Aliasid;
                comboDTO.Where = " and " + where;
                comboDTO.Condiccion = condicionselect;
                if (!listarcombo.Contains(comboDTO))
                    listarcombo.Add(comboDTO);
            }
        }


        public void Cargarlista(string Campoid, string AliasID, string Camponombre, string ntabla, RadComboBox rcombo)
        {
            string idcmb = "";
            if (rcombo.ID.Substring(0, 1).ToString() == "_" || rcombo.ID.Substring(0, 1).ToString() == "N")
            {
                idcmb = rcombo.ID.Substring(4).ToString().Trim();
            }
            else
            {
                idcmb = rcombo.ID.Substring(3).ToString().Trim();
            }
            var conver = idcmb.Replace("__", ",").ToString();
            var SepID = conver.Split(',');

            foreach (string Aliasid in SepID)
            {
                ComboDTO comboDTO = new ComboDTO();
                comboDTO.Descrip = Camponombre;
                comboDTO.ntabla = ntabla;
                comboDTO.Valor = Campoid;
                comboDTO.comboID = rcombo.ID;
                comboDTO.AliasID = Aliasid;
                comboDTO.Where = "";
                if (!listarcombo.Contains(comboDTO))
                    listarcombo.Add(comboDTO);
            }
        }

        protected void RdteProceso_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {

            RadDatePicker ctrldtproceso = (RadDatePicker)sender;
            RadDatePicker ctrldtp = (RadDatePicker)CarControl.FindControl("Rdte" + FechaProceso);
            if (ctrldtp != null)
            {
                ctrldtp.SelectedDate = ctrldtproceso.SelectedDate;
            }

        }



        public void Cargarlista(string Campoid, string AliasID, string Camponombre, string ntabla, RadComboBox rcombo, string where)
        {
            string idcmb = "";
            if (rcombo.ID.Substring(0, 1).ToString() == "_" || rcombo.ID.Substring(0, 1).ToString() == "N")
            {
                idcmb = rcombo.ID.Substring(4).ToString().Trim();
            }
            else
            {
                idcmb = rcombo.ID.Substring(3).ToString().Trim();
            }
            var conver = idcmb.Replace("__", ",").ToString();
            var SepID = conver.Split(',');

            foreach (string Aliasid in SepID)
            {
                ComboDTO comboDTO = new ComboDTO();
                comboDTO.Descrip = Camponombre;
                comboDTO.ntabla = ntabla;
                comboDTO.Valor = Campoid;
                comboDTO.comboID = rcombo.ID;
                comboDTO.AliasID = Aliasid;
                comboDTO.Where = " and " + where;
                if (!listarcombo.Contains(comboDTO))
                    listarcombo.Add(comboDTO);
            }
        }


        public void Cargarlista2(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo, string where, string valor)
        {

            string isnumero = Campoid + "='" + valor.ToString() + "'";
            string sqlSelectCommand;
            if (where != "")
            {
                where = "where " + where;
            }
            if (valor.Trim() == "")
            {
                isnumero = "isnumeric(" + Campoid + ")='" + valor.ToString() + "'";
            }

            sqlSelectCommand = "if (Select  DATA_TYPE from information_schema.columns WHERE TABLE_NAME = '" + ntabla + "' AND COLUMN_NAME = '" + Campoid + "')= 'numeric'" +
                   "  begin" +
                    " SELECT rtrim(" + Campoid + ") as " + Campoid + ", rtrim(" + Camponombre + ") as " + Camponombre + "  from[" + ntabla + "] where " + isnumero +
                    " end" +
                    " else" +
                    " begin" +
                    " SELECT   rtrim(" + Campoid + ")as " + Campoid + " ,rtrim(" + Camponombre + ")as " + Camponombre + "  from [" + ntabla + "] " + where +
                    " end";


            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            foreach (DataRow dataRow in dataTable.Rows)
            {
                //if (rcombo.CheckBoxes)
                //{

                //}
                //else
                //{
                    RadComboBoxItem item = new RadComboBoxItem();
                    item.Text = (string)dataRow[Camponombre];
                    item.Value = dataRow[Campoid].ToString();
                    rcombo.Items.Add(item);
                    item.DataBind();
                //}

            }

        }

        public void Cargarlistaxcondicion(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo, string where)
        {

            string sqlSelectCommand = "";

            if (where == "")
            {
                sqlSelectCommand = "SELECT  TOP(10)" + Campoid + "," + Camponombre + "  from [" + ntabla + "] ";
            }
            else
            {
                where = "where " + where;
                sqlSelectCommand = "SELECT TOP(10)" + Campoid + "," + Camponombre + "  from [" + ntabla + "] " + where;
            }


            int iniindexid = Campoid.IndexOf("as");
            if (iniindexid != -1)
                Campoid = Campoid.Remove(0, iniindexid + 3);

            int iniindexno = Camponombre.IndexOf("as");

            if (iniindexno != -1)
                Camponombre = Camponombre.Remove(0, iniindexno + 3);


            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            foreach (DataRow dataRow in dataTable.Rows)
            {
                RadComboBoxItem item = new RadComboBoxItem();
                item.Text = (string)dataRow[Camponombre];
                item.Value = dataRow[Campoid].ToString().Trim();
                rcombo.Items.Add(item);
                item.DataBind();
            }

        }

        public void Cargarlistapor(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo, string buscapor, string where)
        {
            string idcmb = "";
            if (rcombo.ID.Substring(0, 1).ToString() == "_" || rcombo.ID.Substring(0, 1).ToString() == "N")
            {
                idcmb = rcombo.ID.Substring(4).ToString().Trim();
            }
            else
            {
                idcmb = rcombo.ID.Substring(3).ToString().Trim();
            }
            var conver = idcmb.Replace("__", ",").ToString();
            var SepID = conver.Split(',');

            foreach (string Aliasid in SepID)
            {
                ComboDTO comboDTO = new ComboDTO();
                comboDTO.Descrip = Camponombre;
                comboDTO.ntabla = ntabla;
                comboDTO.Valor = Campoid;
                comboDTO.comboID = rcombo.ID;
                comboDTO.AliasID = Aliasid;
                comboDTO.Where = where;
                comboDTO.buscapor = buscapor;

                if (where != "")
                {
                    comboDTO.Condiccion = true;
                }


                if (!listarcombo.Contains(comboDTO))
                    listarcombo.Add(comboDTO);
            }
        }


        public void CargarControles(ContentPlaceHolder contentPlaceHolder, DataTable dtconsult, bool Tipodtfileld)
        {

            DataTable dt = dtconsult;
            RadComboBox ctrlcbo = new RadComboBox();
            var llve = llave.Split(',');

            if (dt.Rows.Count != 0)
            {

                DataRow row = dt.Rows[0];
                Control v = new Control();
                v = contentPlaceHolder;


                foreach (Control c in contentPlaceHolder.Controls)
                {
                    string pruebawq = c.GetType().ToString();

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.Panel"))
                    {
                        Panel panel1 = new Panel();
                        panel1 = (Panel)c;
                        CargarControlesPNL(panel1, dtconsult);
                    }


                    if (c.GetType().ToString().Equals("System.Web.UI.UpdatePanel"))
                    {
                        UpdatePanel panel1 = new UpdatePanel();
                        panel1 = (UpdatePanel)c;
                        CargarControlesUpdatePNL(panel1, dtconsult);
                        break;
                    }



                    //esta validacion se realiza cuando se va a ingrear la fecha de proceso

                    if (c.GetType().ToString().Equals("ASP.usercontrol_general_ascx"))
                    {
                        foreach (Control us in c.Controls)
                        {
                            if (us.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                            {
                                RadDateTimePicker ctrlpiker = (RadDateTimePicker)us;

                                if (ctrlpiker.ID != "RdteProceso")
                                {
                                    string id = ctrlpiker.ID.Substring(4).ToString();
                                    ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                                    ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                                    ctrlpiker.DateInput.ReadOnly = true;

                                    var conver = id.Replace("__", ",").ToString();
                                    var SepID = conver.Split(',');

                                    foreach (string ID in SepID)
                                    {

                                        if (dt.Columns.Contains(ID))
                                        {
                                            if (!string.IsNullOrEmpty(row[ID].ToString()))
                                            {
                                                ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.TextBox"))
                    {
                        TextBox ctrtxt = new TextBox();
                        ctrtxt = (TextBox)c;
                        string ID = ctrtxt.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrtxt.Text = row[ID].ToString();
                        }
                    }


                    //Busca los controles label

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.Label"))
                    {
                        Label ctrlbl = (Label)c;
                        string ID = ctrlbl.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrlbl.Text = ID + ": ";
                        }
                    }


                    //Busca los controles Drowdownlist

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.DropDownList"))
                    {
                        DropDownList ctrlddl = (DropDownList)c;
                        string ID = ctrlddl.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrlddl.SelectedValue = row[ID].ToString();
                        }
                    }



                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.RadioButtonList"))
                    {
                        RadioButtonList ctrlradiobtnlst = (RadioButtonList)c;
                        string ID = ctrlradiobtnlst.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrlradiobtnlst.SelectedValue = row[ID].ToString();
                        }
                    }


                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.HiddenField"))
                    {
                        HiddenField hftxt = new HiddenField();
                        hftxt = (HiddenField)c;
                        string ID = hftxt.ID.Substring(4).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            hftxt.Value = row[ID].ToString();
                        }
                    }



                    //Busca los controles RadComboBox

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                    {

                        ctrlcbo = (RadComboBox)c;

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            bool validaconsul = false;
                            if (Tipodtfileld == true)
                            {
                                //esto se valida para que los campos que se consulten desde la validacion del combo no se cambien cuando se selecciona un valor y luego se selecciona su campo de validacion
                                if (c.ID.Substring(0, 1).ToString() == "N" && ctrlcbo.SelectedValue != "")
                                {
                                    validaconsul = true;
                                }
                            }
                            if (!validaconsul)
                            {
                                string id = "";
                                if (c.ID.Substring(0, 1).ToString() == "_" || c.ID.Substring(0, 1).ToString() == "N")
                                {
                                    id = ctrlcbo.ID.Substring(4).ToString().Trim();
                                }
                                else
                                {
                                    id = ctrlcbo.ID.Substring(3).ToString().Trim();
                                }

                                //id = ctrlcbo.ID.Substring(3).ToString();

                                //el simbolo "_" se utiliza cuando se quire cargar informacion en el campo que tienen otro nombre en otra tabla

                                var conver = id.Replace("__", ",").ToString();
                                var SepID = conver.Split(',');

                                foreach (string ID in SepID)
                                {

                                    if (dt.Columns.Contains(ID))
                                    {

                                        //if (ctrlcbo.EnableLoadOnDemand)
                                        //{

                                        ComboDTO cmobo = new ComboDTO();
                                        cmobo.ntabla = ID.ToString();
                                        ctrlcbo.ClearSelection();
                                        ctrlcbo.Items.Clear();
                                        foreach (var elemento in listarcombo)
                                        {

                                            if (elemento.Valor == ID)
                                            {

                                                if (elemento.Condiccion != true)
                                                {
                                                    Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[ID].ToString().Trim().Replace(",", ".") + "'", row[ID].ToString().Trim().Replace(",", "."));

                                                }
                                                else
                                                {
                                                    Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[ID].ToString().Trim().Replace(",", ".") + "'");
                                                }
                                                ctrlcbo.Text = "";
                                                ctrlcbo.SelectedValue = row[ID].ToString().Trim().Replace(",", ".");
                                            }
                                            else if (elemento.AliasID == ID)
                                            {
                                                if (elemento.Condiccion != true)
                                                {
                                                    Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[ID].ToString().Trim().Replace(",", ".") + "'", row[ID].ToString().Trim().Replace(",", "."));
                                                }
                                                else
                                                {
                                                    int iniindex = elemento.Valor.IndexOf("as");
                                                    string val = elemento.Valor.Remove(0, iniindex + 3);

                                                    Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, val + "='" + row[ID].ToString().Replace(",", ".") + "'");
                                                }
                                                ctrlcbo.Text = "";
                                                if (ctrlcbo.Items.Count == 0)
                                                {
                                                    ctrlcbo.Text = row[ID].ToString().Trim().Replace(",", ".");
                                                }
                                                else
                                                {
                                                    ctrlcbo.SelectedValue = row[ID].ToString().Trim().Replace(",", ".");
                                                }

                                            }
                                        }

                                        if (ctrlcbo.SelectedValue == "")
                                        {
                                            if (ctrlcbo.CheckBoxes)
                                            {

                                                Cargarlista2("Nombre", "Nombre", "Tbl_Lista_" + id  , ctrlcbo, "", row[ID].ToString().Trim().Replace(",", "."));
                                                string[] arr = { };
                                                arr = row[ID].ToString().Trim().Split(',');
                                                for (int i = 0; i < ctrlcbo.Items.Count; i++)
                                                {
                                                    foreach (string val in arr)
                                                    {
                                                        if (ctrlcbo.Items[i].Value.ToString().ToUpper().Trim()==val.ToUpper().Trim())
                                                        {

                                                            ctrlcbo.Items[i].Value = val;
                                                            ctrlcbo.Items[i].Checked = true;
                                                        }

                                                    }
                                                }
                                            }
                                            else
                                            {
                                                ctrlcbo.Text = "";
                                                ctrlcbo.SelectedValue = row[ID].ToString().Trim().Replace(",", ".");
                                                ctrlcbo.Text = row[ID].ToString().Trim().Replace(",", ".");
                                            }
                                        }

                                        if (llve.Contains(ID))
                                        {
                                            ctrlcbo.Enabled = true;
                                            ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            string id = "";

                            id = ctrlcbo.ID.Substring(4).ToString().Trim();
                            var conver = id.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            if (dt.Columns.Contains(SepID[0]))
                            {

                                ctrlcbo.ClearSelection();
                                ctrlcbo.Items.Clear();
                                foreach (var elemento in listarcombo)
                                {

                                    if (elemento.Valor == SepID[0].ToString())
                                    {

                                        if (elemento.Condiccion != true)
                                        {
                                            Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[SepID[0].ToString()].ToString().Trim().Replace(",", ".") + "'", row[SepID[0].ToString()].ToString().Trim().Replace(",", "."));
                                        }
                                        else
                                        {
                                            Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[SepID[0].ToString()].ToString().Trim().Replace(",", ".") + "'");
                                        }
                                        ctrlcbo.Text = "";
                                        ctrlcbo.SelectedValue = row[SepID[0].ToString()].ToString().Trim().Replace(",", ".");
                                    }

                                    string alias = "";
                                    if (elemento.AliasID != null)
                                    {
                                        alias = elemento.AliasID.Substring(1).ToString();
                                    }

                                    if (alias == SepID[0].ToString())
                                    {
                                        if (elemento.Condiccion != true)
                                        {
                                            Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[SepID[0].ToString()].ToString().Trim().Replace(",", ".") + "'", row[SepID[0].ToString()].ToString().Trim().Replace(",", "."));
                                        }
                                        else
                                        {
                                            int iniindex = elemento.Valor.IndexOf("as");
                                            string val = elemento.Valor.Remove(0, iniindex + 3);

                                            Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, val + "='" + row[SepID[0].ToString()].ToString().Replace(",", ".") + "'");
                                        }
                                        ctrlcbo.Text = "";
                                        ctrlcbo.SelectedValue = row[SepID[0].ToString()].ToString().Trim().Replace(",", ".");
                                    }
                                }
                            }
                        }
                    }


                    //Busca los controles CheckBox

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.CheckBox"))
                    {
                        CheckBox ctrlchk = (CheckBox)c;
                        string ID = ctrlchk.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            bool validate = false;




                            if (row[ID].ToString().Trim() == "S" || row[ID].ToString().Trim() == "1" || row[ID].ToString() == "True")
                            {
                                string revisar = row[ID].ToString().Trim();
                                validate = true;
                            }

                            ctrlchk.Checked = validate;
                        }
                    }


                    //Busca los controles RadTextBox

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                    {
                        RadTextBox ctrlrtxt = (RadTextBox)c;
                        string id = ctrlrtxt.ID.Substring(4).ToString();
                        var conver = id.Replace("__", ",").ToString();
                        var SepID = conver.Split(',');

                        foreach (string ID in SepID)
                        {
                            if (dt.Columns.Contains(ID))
                            {
                                ctrlrtxt.Text = row[ID].ToString();

                                if (llve.Contains(ID))
                                {
                                    ctrlrtxt.ReadOnly = true;
                                    ctrlrtxt.BackColor = System.Drawing.Color.Pink;
                                }
                                //ctrlrtxt.Label = row[ID].ToString();
                            }
                        }
                    }


                    //Busca los controles RadTextBox

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                    {
                        RadNumericTextBox ctrlrtxt = (RadNumericTextBox)c;
                        string ID = ctrlrtxt.ID.Substring(4).ToString();

                        if (dt.Columns.Contains(ID))
                        {

                            ctrlrtxt.Text = row[ID].ToString().Replace(",00", "").Trim();
                            if (llve.Contains(ID))
                            {
                                ctrlrtxt.ReadOnly = true;
                                ctrlrtxt.BackColor = System.Drawing.Color.Pink;
                            }
                        }
                    }

                    //busca los controles RadCheckBox
                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                    {
                        RadCheckBox ctrlrchk = (RadCheckBox)c;

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            string ID = ctrlrchk.ID.Substring(4).ToString();

                            if (dt.Columns.Contains(ID))
                            {
                                if (!string.IsNullOrEmpty(row[ID].ToString().Trim()))
                                {
                                    var prueba = row[ID].ToString();
                                    ctrlrchk.Checked = bool.Parse(row[ID].ToString());
                                }
                                //ctrlrtxt.Label = row[ID].ToString();
                            }
                        }
                    }

                    //Busca los controles 

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                    {
                        RadDateTimePicker ctrlpiker = (RadDateTimePicker)c;

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            string id = ctrlpiker.ID.Substring(4).ToString();
                            ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                            ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                            ctrlpiker.DateInput.ReadOnly = true;

                            var conver = id.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            foreach (string ID in SepID)
                            {
                                if (dt.Columns.Contains(ID))
                                {
                                    if (!string.IsNullOrEmpty(row[ID].ToString()))
                                    {
                                        ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                    }
                                    //ctrlrtxt.Label = row[ID].ToString();
                                }
                            }
                        }
                        else
                        {
                            string id = ctrlpiker.ID.Substring(5).ToString();
                            ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                            ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                            ctrlpiker.DateInput.ReadOnly = true;

                            var conver = id.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            foreach (string ID in SepID)
                            {
                                if (dt.Columns.Contains(ID))
                                {
                                    if (!string.IsNullOrEmpty(row[ID].ToString()))
                                    {
                                        ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                    }
                                    //ctrlrtxt.Label = row[ID].ToString();
                                }
                            }
                        }
                    }

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                    {
                        RadDatePicker ctrlpiker = (RadDatePicker)c;

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            string id = ctrlpiker.ID.Substring(4).ToString();
                            ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                            ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                            ctrlpiker.DateInput.ReadOnly = true;

                            var conver = id.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            foreach (string ID in SepID)
                            {

                                if (dt.Columns.Contains(ID))
                                {
                                    if (!string.IsNullOrEmpty(row[ID].ToString()))
                                    {
                                        string PRUEBA = row[ID].ToString();
                                        ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                        //ctrlrtxt.Label = row[ID].ToString();
                                    }
                                }
                            }
                        }
                        else
                        {
                            string id = ctrlpiker.ID.Substring(5).ToString();
                            ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                            ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                            ctrlpiker.DateInput.ReadOnly = true;

                            var conver = id.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            foreach (string ID in SepID)
                            {

                                if (dt.Columns.Contains(ID))
                                {
                                    if (!string.IsNullOrEmpty(row[ID].ToString()))
                                    {
                                        string PRUEBA = row[ID].ToString();
                                        ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                        //ctrlrtxt.Label = row[ID].ToString();
                                    }
                                }
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                    {


                        RadTimePicker ctrlpiker = (RadTimePicker)c;
                        string ID = ctrlpiker.ID.Substring(4).ToString();
                        ctrlpiker.DateInput.ReadOnly = true;
                        if (dt.Columns.Contains(ID))
                        {
                            ctrlpiker.SelectedTime = TimeSpan.Parse(row[ID].ToString());// DateTime.Parse(row[ID].ToString());                                                                                       //ctrlrtxt.Label = row[ID].ToString();
                        }
                    }
                    //if (c.GetType().ToString().Equals("System.Web.UI.WebControls.ListBox"))
                    //{
                    //    var llaves = RadgvGeneral.MasterTableView.DataKeyNames;
                    //    String rootPath = Server.MapPath("~");
                    //    string ruta = "";
                    //    string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
                    //    foreach (string i in llaves)
                    //    {
                    //        string llaveValor = row[i].ToString();
                    //        ruta = "DATOS" + empresa + @"\" + NombreRuta + @"\" + llaveValor.Trim();
                    //        ListBox ctrlst = (ListBox)c;
                    //        if (System.IO.Directory.Exists(rootPath + ruta))
                    //        {
                    //            if (c.ID.Substring(0, 1).ToString() == "F")
                    //            {

                    //                ctrlst.Items.Clear();
                    //                string ID = ctrlst.ID.Substring(4).ToString();
                    //                //if (dt.Columns.Contains(ID))
                    //                //{
                    //                string[] lisrFiles = Directory.GetFiles(rootPath + ruta, "*.*");

                    //                foreach (string file in lisrFiles)
                    //                {
                    //                    string nomarchi = file.Replace(rootPath + ruta, "").Replace(@"\", "");
                    //                    ctrlst.Items.Add(Path.GetFileName(file));
                    //                }
                    //            }
                    //        }


                    //        if (System.IO.Directory.Exists(rootPath + ruta + "_AGP"))
                    //        {

                    //            if (c.ID.Substring(0, 1).ToString() == "F")
                    //            {

                    //                //ctrlst.Items.Clear();
                    //                string ID = ctrlst.ID.Substring(4).ToString();

                    //                string[] lisrFilesPrivado = Directory.GetFiles(rootPath + ruta + "_AGP", "*.*");


                    //                //Aqui se llenaran los archivos que sean AGP
                    //                foreach (string file in lisrFilesPrivado)
                    //                {
                    //                    string nomarchi = file.Replace(rootPath + ruta + "_AGP", "").Replace(@"\", "");
                    //                    ctrlst.Items.Add(Path.GetFileName(file));
                    //                }


                    //            }
                    //        }


                    //    }
                    //}
                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.ListBox"))
                    {
                        var llaves = RadgvGeneral.MasterTableView.DataKeyNames;
                        String rootPath = Server.MapPath("~");
                        string ruta = "";
                        //string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
                        string NombreRuta = "ArchivosFile";
                        int cont = 0;
                        foreach (string i in llaves)
                        {
                            if (cont == 0 || cont == 1)
                            {
                                string llaveValor = row[i].ToString().Trim();
                                if (llaveValor.All(char.IsNumber))
                                {
                                    DataSet llave = new DataSet();
                                    llave = genraldat.ConsultQuery("SELECT CODIGO FROM FILECAB WHERE NUMERO = '" + llaveValor + "'", empresa);
                                    string llave1 = llave.Tables[0].Rows[0]["CODIGO"].ToString().Trim();

                                    if(empresa=="JAS")
                                        ruta = "DATOSKEY" + @"\" + NombreRuta + @"\" + llave1.Trim();
                                    else
                                        ruta = "DATOS" + empresa + @"\" + NombreRuta + @"\" + llave1.Trim();


                                    if (empresa.Equals("LCH") || empresa.Equals("KNN"))
                                    {
                                        llave = genraldat.ConsultQuery("SELECT CODIGO,BL_HIJO FROM FILECAB WHERE NUMERO = '" + llaveValor + "'", empresa);
                                        string llave2= llave.Tables[0].Rows[0]["BL_HIJO"].ToString().Trim();
                                        ruta = "DATOS" + empresa + @"\" + NombreRuta + @"\" + llave1.Trim() + @"\" + llave2.Trim();
                                    }


                                }
                                else
                                {
                                    if (empresa == "JAS")
                                        ruta = "DATOSKEY" + @"\" + NombreRuta + @"\" + llaveValor.Trim();
                                    else
                                        ruta = "DATOS" + empresa + @"\" + NombreRuta + @"\" + llaveValor.Trim();
                                }

                                ListBox ctrlst = (ListBox)c;
                                if (System.IO.Directory.Exists(rootPath + ruta))
                                {
                                    if (c.ID.Substring(0, 1).ToString() == "F")
                                    {

                                        ctrlst.Items.Clear();
                                        string ID = ctrlst.ID.Substring(4).ToString();
                                        //if (dt.Columns.Contains(ID))
                                        //{
                                        string[] lisrFiles = Directory.GetFiles(rootPath + ruta, "*.*");

                                        foreach (string file in lisrFiles)
                                        {
                                            string nomarchi = file.Replace(rootPath + ruta, "").Replace(@"\", "");
                                            ctrlst.Items.Add(Path.GetFileName(file));
                                        }
                                    }
                                }
                                else
                                {
                                    ctrlst.Items.Clear();
                                }
                                

                            }
                            cont++;

                        }
                    }

                }

            }
        }


        public void CargarControlesPNL(Panel contentPanel, DataTable dtconsult)
        {
            DataTable dt = dtconsult;
            RadComboBox ctrlcbo = new RadComboBox();
            var llve = llave.Split(',');
            if (dt.Rows.Count != 0)
            {
                DataRow row = dt.Rows[0];
                //Busca los control de texto
                foreach (Control c in contentPanel.Controls)
                {
                    string pruebawq = c.GetType().ToString();
                    //esta validacion se realiza cuando se va a ingrear la fecha de proceso

                    if (c.GetType().ToString().Equals("ASP.usercontrol_general_ascx"))
                    {
                        foreach (Control us in c.Controls)
                        {
                            if (us.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                            {
                                RadDateTimePicker ctrlpiker = (RadDateTimePicker)us;

                                if (ctrlpiker.ID != "RdteProceso")
                                {
                                    string id = ctrlpiker.ID.Substring(4).ToString();
                                    ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                                    ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                                    ctrlpiker.DateInput.ReadOnly = true;

                                    var conver = id.Replace("__", ",").ToString();
                                    var SepID = conver.Split(',');

                                    foreach (string ID in SepID)
                                    {

                                        if (dt.Columns.Contains(ID))
                                        {
                                            if (!string.IsNullOrEmpty(row[ID].ToString()))
                                            {
                                                ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }



                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.TextBox"))
                    {
                        TextBox ctrtxt = new TextBox();
                        ctrtxt = (TextBox)c;
                        string ID = ctrtxt.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrtxt.Text = row[ID].ToString();
                        }
                    }


                    //Busca los controles label

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.Label"))
                    {
                        Label ctrlbl = (Label)c;
                        string ID = ctrlbl.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrlbl.Text = ID + ": ";
                        }
                    }


                    //Busca los controles Drowdownlist

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.DropDownList"))
                    {
                        DropDownList ctrlddl = (DropDownList)c;
                        string ID = ctrlddl.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrlddl.SelectedValue = row[ID].ToString();
                        }

                    }


                    //Busca los controles RadComboBox

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                    {

                        ctrlcbo = (RadComboBox)c;

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            string id = "";
                            if (c.ID.Substring(0, 1).ToString() == "_")
                            {
                                id = ctrlcbo.ID.Substring(4).ToString().Trim();
                            }
                            else
                            {
                                id = ctrlcbo.ID.Substring(3).ToString().Trim();
                            }

                            //id = ctrlcbo.ID.Substring(3).ToString();

                            //el simbolo "_" se utiliza cuando se quire cargar informacion en el campo que tienen otro nombre en otra tabla

                            var conver = id.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            foreach (string ID in SepID)
                            {

                                if (dt.Columns.Contains(ID))
                                {

                                    if (ctrlcbo.EnableLoadOnDemand)
                                    {

                                        ctrlcbo.ClearSelection();
                                        ctrlcbo.Items.Clear();
                                        foreach (var elemento in listarcombo)
                                        {

                                            if (elemento.Valor == ID)
                                            {

                                                if (elemento.Condiccion != true)
                                                {
                                                    Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[ID].ToString().Trim().Replace(",", ".") + "'", row[ID].ToString().Trim().Replace(",", "."));

                                                }
                                                else
                                                {
                                                    Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[ID].ToString().Trim().Replace(",", ".") + "'");
                                                }
                                                ctrlcbo.SelectedValue = row[ID].ToString().Trim().Replace(",", ".");
                                            }
                                            if (elemento.AliasID == ID)
                                            {
                                                if (elemento.Condiccion != true)
                                                {
                                                    Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[ID].ToString().Trim().Replace(",", ".") + "'", row[ID].ToString().Trim().Replace(",", "."));
                                                }
                                                else
                                                {
                                                    int iniindex = elemento.Valor.IndexOf("as");
                                                    string val = elemento.Valor.Remove(0, iniindex + 3);

                                                    Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, val + "='" + row[ID].ToString().Replace(",", ".") + "'");
                                                }
                                                ctrlcbo.SelectedValue = row[ID].ToString().Trim().Replace(",", ".");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        ctrlcbo.SelectedValue = row[ID].ToString().Trim().Replace(",", ".");
                                    }

                                    if (llve.Contains(ID))
                                    {
                                        ctrlcbo.Enabled = true;
                                        ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                    }
                                }
                            }
                        }
                        else
                        {
                            string id = "";

                            id = ctrlcbo.ID.Substring(4).ToString().Trim();
                            var conver = id.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            if (dt.Columns.Contains(SepID[0]))
                            {
                                //if (ctrlcbo.EnableLoadOnDemand)
                                //{
                                ctrlcbo.ClearSelection();
                                ctrlcbo.Items.Clear();
                                foreach (var elemento in listarcombo)
                                {

                                    if (elemento.Valor == SepID[0].ToString())
                                    {

                                        if (elemento.Condiccion != true)
                                        {
                                            Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[SepID[0].ToString()].ToString().Trim().Replace(",", ".") + "'", row[SepID[0].ToString()].ToString().Trim().Replace(",", "."));
                                        }
                                        else
                                        {
                                            Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[SepID[0].ToString()].ToString().Trim().Replace(",", ".") + "'");
                                        }
                                        ctrlcbo.SelectedValue = row[SepID[0].ToString()].ToString().Trim().Replace(",", ".");
                                    }

                                    string alias = "";
                                    if (elemento.AliasID != null)
                                    {
                                        alias = elemento.AliasID.Substring(1).ToString();
                                    }

                                    if (alias == SepID[0].ToString())
                                    {
                                        if (elemento.Condiccion != true)
                                        {
                                            Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[SepID[0].ToString()].ToString().Trim().Replace(",", ".") + "'", row[SepID[0].ToString()].ToString().Trim().Replace(",", "."));
                                        }
                                        else
                                        {
                                            int iniindex = elemento.Valor.IndexOf("as");
                                            string val = elemento.Valor.Remove(0, iniindex + 3);

                                            Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, val + "='" + row[SepID[0].ToString()].ToString().Replace(",", ".") + "'");
                                        }
                                        ctrlcbo.SelectedValue = row[SepID[0].ToString()].ToString().Trim().Replace(",", ".");
                                    }
                                }
                            }

                        }
                    }


                    //Busca los controles CheckBox

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.CheckBox"))
                    {
                        CheckBox ctrlchk = (CheckBox)c;
                        string ID = ctrlchk.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrlchk.Checked = bool.Parse(row[ID].ToString());
                        }

                    }


                    //Busca los controles RadTextBox

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                    {
                        RadTextBox ctrlrtxt = (RadTextBox)c;
                        string id = ctrlrtxt.ID.Substring(4).ToString();


                        var conver = id.Replace("__", ",").ToString();
                        var SepID = conver.Split(',');

                        foreach (string ID in SepID)
                        {
                            if (dt.Columns.Contains(ID))
                            {
                                ctrlrtxt.Text = row[ID].ToString();

                                if (llve.Contains(ID))
                                {
                                    ctrlrtxt.ReadOnly = true;
                                    ctrlrtxt.BackColor = System.Drawing.Color.Pink;
                                }
                                //ctrlrtxt.Label = row[ID].ToString();
                            }
                        }
                    }


                    //Busca los controles RadTextBox

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                    {
                        RadNumericTextBox ctrlrtxt = (RadNumericTextBox)c;
                        string ID = ctrlrtxt.ID.Substring(4).ToString();

                        if (dt.Columns.Contains(ID))
                        {

                            ctrlrtxt.Text = row[ID].ToString().Replace(",00", "").Trim();
                            if (llve.Contains(ID))
                            {
                                ctrlrtxt.ReadOnly = true;
                                ctrlrtxt.BackColor = System.Drawing.Color.Pink;
                            }
                            //ctrlrtxt.Label = row[ID].ToString();

                        }

                    }

                    //busca los controles RadCheckBox
                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                    {
                        RadCheckBox ctrlrchk = (RadCheckBox)c;
                        string ID = ctrlrchk.ID.Substring(4).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            if (!string.IsNullOrEmpty(row[ID].ToString().Trim()))
                            {
                                var prueba = row[ID].ToString();
                                ctrlrchk.Checked = bool.Parse(row[ID].ToString());
                            }
                            //ctrlrtxt.Label = row[ID].ToString();
                        }
                    }



                    //Busca los controles 

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                    {
                        RadDateTimePicker ctrlpiker = (RadDateTimePicker)c;
                        string id = ctrlpiker.ID.Substring(4).ToString();
                        ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                        ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                        ctrlpiker.DateInput.ReadOnly = true;

                        var conver = id.Replace("__", ",").ToString();
                        var SepID = conver.Split(',');

                        foreach (string ID in SepID)
                        {
                            if (dt.Columns.Contains(ID))
                            {
                                if (!string.IsNullOrEmpty(row[ID].ToString()))
                                {
                                    ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                }
                                //ctrlrtxt.Label = row[ID].ToString();
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                    {
                        RadDatePicker ctrlpiker = (RadDatePicker)c;
                        string id = ctrlpiker.ID.Substring(4).ToString();
                        ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                        ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                        ctrlpiker.DateInput.ReadOnly = true;

                        var conver = id.Replace("__", ",").ToString();
                        var SepID = conver.Split(',');

                        foreach (string ID in SepID)
                        {

                            if (dt.Columns.Contains(ID))
                            {
                                if (!string.IsNullOrEmpty(row[ID].ToString()))
                                {
                                    string PRUEBA = row[ID].ToString();
                                    ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                    //ctrlrtxt.Label = row[ID].ToString();
                                }
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                    {
                        RadTimePicker ctrlpiker = (RadTimePicker)c;
                        string ID = ctrlpiker.ID.Substring(4).ToString();
                        ctrlpiker.DateInput.ReadOnly = true;
                        if (dt.Columns.Contains(ID))
                        {
                            ctrlpiker.SelectedTime = TimeSpan.Parse(row[ID].ToString());// DateTime.Parse(row[ID].ToString());
                            //ctrlrtxt.Label = row[ID].ToString();
                        }
                    }
                }
            }
        }



        public void CargarControlesUpdatePNL(UpdatePanel contentPanel, DataTable dtconsult)
        {
            //ContentPlaceHolder contentPlaceHolder = (ContentPlaceHolder)Master.FindControl("MainContent");
            DataTable dt = dtconsult;
            RadComboBox ctrlcbo = new RadComboBox();
            var llve = llave.Split(',');
            if (dt.Rows.Count != 0)
            {
                DataRow row = dt.Rows[0];
                //Busca los control de texto
                foreach (Control c in contentPanel.Controls[0].Controls)
                {
                    string pruebawq = c.GetType().ToString();
                    //esta validacion se realiza cuando se va a ingrear la fecha de proceso

                    if (c.GetType().ToString().Equals("ASP.usercontrol_general_ascx"))
                    {
                        foreach (Control us in c.Controls)
                        {
                            if (us.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                            {
                                RadDateTimePicker ctrlpiker = (RadDateTimePicker)us;

                                if (ctrlpiker.ID != "RdteProceso")
                                {
                                    string id = ctrlpiker.ID.Substring(4).ToString();
                                    ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                                    ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                                    ctrlpiker.DateInput.ReadOnly = true;

                                    var conver = id.Replace("__", ",").ToString();
                                    var SepID = conver.Split(',');

                                    foreach (string ID in SepID)
                                    {

                                        if (dt.Columns.Contains(ID))
                                        {
                                            if (!string.IsNullOrEmpty(row[ID].ToString()))
                                            {
                                                ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                            }
                                        }
                                    }
                                }

                            }
                        }
                    }



                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.TextBox"))
                    {
                        TextBox ctrtxt = new TextBox();
                        ctrtxt = (TextBox)c;
                        string ID = ctrtxt.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrtxt.Text = row[ID].ToString();
                        }
                    }


                    //Busca los controles label

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.Label"))
                    {
                        Label ctrlbl = (Label)c;
                        string ID = ctrlbl.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrlbl.Text = ID + ": ";
                        }
                    }


                    //Busca los controles Drowdownlist

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.DropDownList"))
                    {
                        DropDownList ctrlddl = (DropDownList)c;
                        string ID = ctrlddl.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrlddl.SelectedValue = row[ID].ToString();
                        }

                    }


                    //Busca los controles RadComboBox

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                    {

                        ctrlcbo = (RadComboBox)c;

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            string id = "";
                            if (c.ID.Substring(0, 1).ToString() == "_")
                            {
                                id = ctrlcbo.ID.Substring(4).ToString().Trim();
                            }
                            else
                            {
                                id = ctrlcbo.ID.Substring(3).ToString().Trim();
                            }

                            //id = ctrlcbo.ID.Substring(3).ToString();

                            //el simbolo "_" se utiliza cuando se quire cargar informacion en el campo que tienen otro nombre en otra tabla

                            var conver = id.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            foreach (string ID in SepID)
                            {

                                if (dt.Columns.Contains(ID))
                                {

                                    if (ctrlcbo.EnableLoadOnDemand)
                                    {

                                        ctrlcbo.ClearSelection();
                                        ctrlcbo.Items.Clear();
                                        foreach (var elemento in listarcombo)
                                        {

                                            if (elemento.Valor == ID)
                                            {

                                                if (elemento.Condiccion != true)
                                                {
                                                    Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[ID].ToString().Trim().Replace(",", ".") + "'", row[ID].ToString().Trim().Replace(",", "."));

                                                }
                                                else
                                                {
                                                    Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[ID].ToString().Trim().Replace(",", ".") + "'");
                                                }
                                                ctrlcbo.SelectedValue = row[ID].ToString().Trim().Replace(",", ".");
                                            }
                                            if (elemento.AliasID == ID)
                                            {
                                                if (elemento.Condiccion != true)
                                                {
                                                    Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[ID].ToString().Trim().Replace(",", ".") + "'", row[ID].ToString().Trim().Replace(",", "."));
                                                }
                                                else
                                                {
                                                    int iniindex = elemento.Valor.IndexOf("as");
                                                    string val = elemento.Valor.Remove(0, iniindex + 3);

                                                    Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, val + "='" + row[ID].ToString().Replace(",", ".") + "'");
                                                }
                                                ctrlcbo.SelectedValue = row[ID].ToString().Trim().Replace(",", ".");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        ctrlcbo.SelectedValue = row[ID].ToString().Trim().Replace(",", ".");
                                    }

                                    if (llve.Contains(ID))
                                    {
                                        ctrlcbo.Enabled = true;
                                        ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                    }
                                }
                            }
                        }
                        else
                        {
                            string id = "";

                            id = ctrlcbo.ID.Substring(4).ToString().Trim();
                            var conver = id.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            if (dt.Columns.Contains(SepID[0]))
                            {
                                //if (ctrlcbo.EnableLoadOnDemand)
                                //{
                                ctrlcbo.ClearSelection();
                                ctrlcbo.Items.Clear();
                                foreach (var elemento in listarcombo)
                                {

                                    if (elemento.Valor == SepID[0].ToString())
                                    {

                                        if (elemento.Condiccion != true)
                                        {
                                            Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[SepID[0].ToString()].ToString().Trim().Replace(",", ".") + "'", row[SepID[0].ToString()].ToString().Trim().Replace(",", "."));
                                        }
                                        else
                                        {
                                            Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[SepID[0].ToString()].ToString().Trim().Replace(",", ".") + "'");
                                        }
                                        ctrlcbo.SelectedValue = row[SepID[0].ToString()].ToString().Trim().Replace(",", ".");
                                    }

                                    string alias = "";
                                    if (elemento.AliasID != null)
                                    {
                                        alias = elemento.AliasID.Substring(1).ToString();
                                    }

                                    if (alias == SepID[0].ToString())
                                    {
                                        if (elemento.Condiccion != true)
                                        {
                                            Cargarlista2(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, elemento.Valor + "='" + row[SepID[0].ToString()].ToString().Trim().Replace(",", ".") + "'", row[SepID[0].ToString()].ToString().Trim().Replace(",", "."));
                                        }
                                        else
                                        {
                                            int iniindex = elemento.Valor.IndexOf("as");
                                            string val = elemento.Valor.Remove(0, iniindex + 3);

                                            Cargarlistaxcondicion(elemento.Valor, elemento.Descrip, elemento.ntabla, ctrlcbo, val + "='" + row[SepID[0].ToString()].ToString().Replace(",", ".") + "'");
                                        }
                                        ctrlcbo.SelectedValue = row[SepID[0].ToString()].ToString().Trim().Replace(",", ".");
                                    }
                                }
                            }

                        }
                    }


                    //Busca los controles CheckBox

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.CheckBox"))
                    {
                        CheckBox ctrlchk = (CheckBox)c;
                        string ID = ctrlchk.ID.Substring(3).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            ctrlchk.Checked = bool.Parse(row[ID].ToString());
                        }

                    }


                    //Busca los controles RadTextBox

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                    {
                        RadTextBox ctrlrtxt = (RadTextBox)c;
                        string id = ctrlrtxt.ID.Substring(4).ToString();


                        var conver = id.Replace("__", ",").ToString();
                        var SepID = conver.Split(',');

                        foreach (string ID in SepID)
                        {
                            if (dt.Columns.Contains(ID))
                            {
                                ctrlrtxt.Text = row[ID].ToString();

                                if (llve.Contains(ID))
                                {
                                    ctrlrtxt.ReadOnly = true;
                                    ctrlrtxt.BackColor = System.Drawing.Color.Pink;
                                }
                                //ctrlrtxt.Label = row[ID].ToString();
                            }
                        }
                    }


                    //Busca los controles RadTextBox

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                    {
                        RadNumericTextBox ctrlrtxt = (RadNumericTextBox)c;
                        string ID = ctrlrtxt.ID.Substring(4).ToString();

                        if (dt.Columns.Contains(ID))
                        {

                            ctrlrtxt.Text = row[ID].ToString().Replace(",00", "").Trim();
                            if (llve.Contains(ID))
                            {
                                ctrlrtxt.ReadOnly = true;
                                ctrlrtxt.BackColor = System.Drawing.Color.Pink;
                            }
                            //ctrlrtxt.Label = row[ID].ToString();

                        }

                    }

                    //busca los controles RadCheckBox
                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                    {
                        RadCheckBox ctrlrchk = (RadCheckBox)c;
                        string ID = ctrlrchk.ID.Substring(4).ToString();

                        if (dt.Columns.Contains(ID))
                        {
                            if (!string.IsNullOrEmpty(row[ID].ToString().Trim()))
                            {
                                var prueba = row[ID].ToString();
                                ctrlrchk.Checked = bool.Parse(row[ID].ToString());
                            }
                            //ctrlrtxt.Label = row[ID].ToString();
                        }
                    }



                    //Busca los controles 

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                    {
                        RadDateTimePicker ctrlpiker = (RadDateTimePicker)c;
                        string id = ctrlpiker.ID.Substring(4).ToString();
                        ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                        ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                        ctrlpiker.DateInput.ReadOnly = true;

                        var conver = id.Replace("__", ",").ToString();
                        var SepID = conver.Split(',');

                        foreach (string ID in SepID)
                        {
                            if (dt.Columns.Contains(ID))
                            {
                                if (!string.IsNullOrEmpty(row[ID].ToString()))
                                {
                                    ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                }
                                //ctrlrtxt.Label = row[ID].ToString();
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                    {
                        RadDatePicker ctrlpiker = (RadDatePicker)c;
                        string id = ctrlpiker.ID.Substring(4).ToString();
                        ctrlpiker.MinDate = DateTime.Parse("1800-01-01");
                        ctrlpiker.MaxDate = DateTime.Parse("2599-12-31");
                        ctrlpiker.DateInput.ReadOnly = true;

                        var conver = id.Replace("__", ",").ToString();
                        var SepID = conver.Split(',');

                        foreach (string ID in SepID)
                        {

                            if (dt.Columns.Contains(ID))
                            {
                                if (!string.IsNullOrEmpty(row[ID].ToString()))
                                {
                                    string PRUEBA = row[ID].ToString();
                                    ctrlpiker.SelectedDate = DateTime.Parse(row[ID].ToString());
                                    //ctrlrtxt.Label = row[ID].ToString();
                                }
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                    {
                        RadTimePicker ctrlpiker = (RadTimePicker)c;
                        string ID = ctrlpiker.ID.Substring(4).ToString();
                        ctrlpiker.DateInput.ReadOnly = true;
                        if (dt.Columns.Contains(ID))
                        {
                            ctrlpiker.SelectedTime = TimeSpan.Parse(row[ID].ToString());// DateTime.Parse(row[ID].ToString());
                            //ctrlrtxt.Label = row[ID].ToString();
                        }
                    }
                }
            }
        }

        public string obtenerDtoControles(ContentPlaceHolder contentPlaceHolder, string tabla, string filtrocabez, string llavesseg, string TipoDocument, string campodefecab, string valdefect, bool valbusc, string resultdet, string empresa, IList<LogRegisTranDTO> Regis_Tran, string usuario)
        {
            var Campos = "";
            string Value = "";
            string separ = "";
            string strvalues = "";
            string upvalues = "";
            string ncampo = "";
            //string prueba =Session["llavesegca"].ToString();
            //var lv = Session["llavesegca"];
            var llve = llavesseg.Split(',');
            string valorllavesreglog = "";
            string valorllavesreglogtipodoc = "";
            string valortiodocreglogtipodoc = "";
            string separVal = "";
            string strvaluesI = "";
            requeridoval = 0;
            string campotipodoc = "";
            string RetornaNumDoc = "";
            string valortiodoc = "";
            string actualizdoc = "";
            string filtrar = filtrocabez;
            string andfiltrar = "";

            if (resultdet == null)
            {
                resultdet = "";
            }





            if (!string.IsNullOrEmpty(TipoDocument) && valbusc == false) //QUITAR MIENTRAS HACEMOS LA PRUEBA
            {
                //    var tipodocu = TipoDocument.Split(':');
                //    campotipodoc = "," + tipodocu[1].ToString();
                //    valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                //    actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')+1 WHERE  DOCUMENTO = '" + tipodocu[0].ToString() + "'";
                //    filtrar = tipodocu[1] + "=" + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";

                var tipodocu = TipoDocument.Split(':');
                string nomCampDcto = "cbo" + tipodocu[0].ToString();


                //Control c = contentPlaceHolder.FindControl(nomCampDcto);
                //if (c != null)
                //{
                //    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                //    {
                //        RadComboBox ctrlcbo = (RadComboBox)c;
                //        //string WValue = ctrlcbo.SelectedValue.ToString().Trim();
                //        string WValue = ctrlcbo.SelectedValue.Trim();
                //        valortiodoc = "'" + WValue + "',(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                //        valortiodocreglogtipodoc = "'" + WValue + " '+(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                //        campotipodoc = "," + tipodocu[0].ToString() + "," + tipodocu[1].ToString();
                //        //actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue.ToString() + "')+1 WHERE  DOCUMENTO = '" + WValue.ToString() + "'";
                //        actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= DOC_NUMDOC +1 WHERE DOCUMENTO='" + WValue.ToString() + "'";
                //        filtrar = tipodocu[0].ToString() + " = '" + WValue + "' AND " + tipodocu[1].ToString() + " = " + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue.ToString() + "')";
                //        valorllavesreglogtipodoc = " + " + valortiodocreglogtipodoc + " ";
                //    }
                //}
                //else
                //{

                //    campotipodoc = "," + tipodocu[1].ToString();
                //    valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                //    //actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')+1 WHERE  DOCUMENTO = '" + tipodocu[0].ToString() + "'";
                //    actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC=DOC_NUMDOC+1 WHERE DOCUMENTO='" + tipodocu[0].ToString() + "'";
                //    RetornaNumDoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";

                //    filtrar = tipodocu[1] + "=" + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "') ";                   
                //    valorllavesreglogtipodoc = " + " + valortiodoc + " ";

                //}

                Control c = contentPlaceHolder.FindControl(nomCampDcto);
                if (c != null)
                {
                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                    {
                        RadComboBox ctrlcbo = (RadComboBox)c;
                        //string WValue = ctrlcbo.SelectedValue.ToString().Trim();
                        string WValue = ctrlcbo.SelectedValue.Trim();
                        valortiodoc = "'" + WValue + "',(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                        valortiodocreglogtipodoc = "'" + WValue + " '+(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                        RetornaNumDoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue + "')";
                        campotipodoc = "," + tipodocu[0].ToString() + "," + tipodocu[1].ToString();
                        actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue.ToString() + "')+1 WHERE  DOCUMENTO = '" + WValue.ToString() + "'";
                        filtrar = tipodocu[0].ToString() + " = '" + WValue + "' AND " + tipodocu[1].ToString() + " = " + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + WValue.ToString() + "')";
                        valorllavesreglogtipodoc = " + " + valortiodocreglogtipodoc + " ";
                    }
                }
                else
                {
                    campotipodoc = "," + tipodocu[1].ToString();
                    valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                    actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')+1 WHERE  DOCUMENTO = '" + tipodocu[0].ToString() + "'";
                    filtrar = tipodocu[1] + "=" + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "') ";
                    valorllavesreglogtipodoc = " + " + valortiodoc + " ";
                }
            }


            //Busca los controles 
            foreach (Control c in contentPlaceHolder.Controls)
            {  
                //
                if (!c.GetType().ToString().Equals("System.Web.UI.LiteralControl"))
                {

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.Panel"))
                    {
                        Panel panel1 = new Panel();
                        panel1 = (Panel)c;
                        obtenerDtoControlesPNL(panel1, tabla, filtrocabez, llavesseg);
                        Campos = VCamposIns;
                        strvaluesI = CamposIns;
                    }


                    //esta validacion se realiza cuando se va a ingrear la fecha de proceso

                    if (c.GetType().ToString().Equals("ASP.usercontrol_general_ascx"))
                    {

                        //if (!string.IsNullOrEmpty(FechaProceso))
                        //{
                        foreach (Control us in c.Controls)
                        {

                            if (us.GetType().ToString().Equals("System.Web.UI.WebControls.Panel"))
                            {
                                foreach (Control usp in us.Controls)
                                {
                                    if (usp.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                                    {
                                        RadDateTimePicker ctrldate = (RadDateTimePicker)usp;

                                        if (ctrldate.ID != "RdteProceso")
                                        {
                                            Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy hh:mm:ss");
                                            //DateTime valuedate = Convert.ToDateTime(Value);
                                            Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();

                                            if (ctrldate.SelectedDate.Value == null)
                                            {
                                                strvalues += separ + "''";
                                                upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                            }
                                            else
                                            {
                                                strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                                upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                                            }
                                            separ = ",";
                                        }
                                    }
                                }
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("System.Web.UI.UpdatePanel"))
                    {
                        UpdatePanel panel1 = new UpdatePanel();
                        panel1 = (UpdatePanel)c;
                        return obtenerDtoControlesUpt(panel1, tabla, filtrocabez, llavesseg, TipoDocument, campodefecab, valdefect, valbusc, resultdet, empresa);
                        //break;
                    }

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                    {
                        //validacion para que no ingrese el campo de documento cuando se esta actualizando la infORMACION
                        bool valexiscamptpodoc = false;
                        int prefi;
                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            prefi = 3;
                        }
                        else
                        {
                            prefi = 4;
                        }


                        if (c.ID.Substring(0, 1).ToString() != "N")
                        {
                            prefi = 3;
                        }
                        else
                        {
                            prefi = 4;
                        }


                        if (!string.IsNullOrEmpty(campotipodoc))
                        {
                            if (TipoDocument.Contains(c.ID.Substring(prefi)))
                            {
                                valexiscamptpodoc = true;
                            }
                        }

                        string prueba = c.ID.Substring(0, 1).ToString();


                        if (!valexiscamptpodoc)
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;
                            if (ctrlcbo.SelectedValue == "")
                            {
                                string campo = ctrlcbo.ID.Substring(3).Trim();
                                if (llve.Contains(campo))
                                {
                                    ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                    requeridoval = 1;
                                }

                                string sep = "";
                                if (ctrlcbo.CheckBoxes)
                                {
                                    string Ncamp = "";
                                    string ValFile = "";
                                    for (int i = 0; i < ctrlcbo.Items.Count; i++)
                                    {


                                        if (ctrlcbo.Items[i].Checked == true)
                                        {
                                            ValFile += sep + ctrlcbo.Items[i].Value.Trim();
                                            sep = ",";
                                        }
                                    }

                                    Ncamp = ctrlcbo.ID.Substring(3).ToString().Trim();
                                    Value = ValFile.ToString().Trim();
                                    strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                    Campos += separ + Ncamp;

                                }



                            }
                            else

                           if (c.ID.Substring(0, 1).ToString() != "X")
                            {

                                string cmp;
                                string Ncamp = "";

                                if (c.ID.Substring(0, 1).ToString() == "_" || c.ID.Substring(0, 1).ToString() == "N")
                                {
                                    RadComboBox ctrlcbo_ = (RadComboBox)c;
                                    if (ctrlcbo_.SelectedValue == "")
                                    {
                                        continue;
                                    }
                                    Ncamp = ctrlcbo.ID.Substring(4).ToString().Trim();
                                }
                                else
                                {
                                    Ncamp = ctrlcbo.ID.Substring(3).ToString().Trim();
                                }


                                var conver = Ncamp.Replace("__", ",").ToString();
                                var SepID = conver.Split(',');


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

                                if (ctrlcbo.SelectedValue == "0")
                                {

                                    if (ctrlcbo.Text.Trim() == "")
                                    {
                                        string campo = ctrlcbo.ID.Substring(3).Trim();
                                        if (llve.Contains(campo))
                                        {
                                            ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                            requeridoval = 1;
                                        }
                                    }
                                    else
                                    {
                                        Value = ctrlcbo.Text.ToString().Trim();
                                    }
                                }
                                else
                                {
                                    Value = ctrlcbo.SelectedValue.ToString().Trim();
                                }


                                /// ********** prueba de grabacion 
                                /// 
                                if (!string.IsNullOrEmpty(TipoDocument) && valbusc == false)
                                {

                                    var tipodocu = TipoDocument.Split(':');
                                    //campotipodoc = tipodocu[0].ToString();
                                    if (cmp.Equals(tipodocu[0].ToString()))
                                    {
                                        tipodocu = TipoDocument.Split(':');
                                        campotipodoc = "," + tipodocu[1].ToString();
                                        valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + Value + "')";
                                        //actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + Value + "')+1 WHERE  DOCUMENTO = '" + Value + "'";
                                        actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= DOC_NUMDOC+1 WHERE DOCUMENTO='" + Value + "'";
                                        filtrar = tipodocu[1] + "=" + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + Value + "')";

                                    }

                                }





                                ///    fin prueba de grabacion
                                ///    

                                //Campos += separ + cmp;
                                Campos += separ + SepID[0];

                                if (ctrlcbo.SelectedValue == "")
                                {

                                    if (llve.Contains(cmp))
                                    {
                                        ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                        requeridoval = 1;

                                    }
                                    else
                                    {
                                        strvalues += separ + "''";
                                        upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                    }
                                }
                                else
                                {
                                    //validamos que el mcampo sera llava para ingersarlo a la tabla de reg_tran  y en casos de inserat que conicidan con llaves ya existentes
                                    if (llve.Contains(cmp))
                                    {
                                        valorllavesreglog += Value.ToString().Replace(",00", "").Trim().Replace(",", ".") + " ";

                                        if (filtrocabez.Trim() == "")
                                        {

                                            if (filtrar=="")
                                            {
                                                filtrar += andfiltrar + cmp + "='" + ctrlcbo.SelectedValue.ToString() + "'";
                                                andfiltrar = " and ";
                                            }
                                            else
                                            {
                                                andfiltrar = " and ";
                                                filtrar += andfiltrar + cmp + "='" + ctrlcbo.SelectedValue.ToString() + "'";
                                             
                                            }


                                        }

                                    }

                                    strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                    upvalues += separ + cmp.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                                separ = ",";


                            }

                            //********************* Esta session valida los campos que son excluyentes para insercion pero que se pude utlizar su valor para hacer referencia a otro campo**********//
                            else
                            {
                                //RadComboBox ctrlcbo = (RadComboBox)c;
                                string cmp;
                                string Ncamp = ctrlcbo.ID.Substring(4).ToString().Trim();

                                int iniindex = Ncamp.IndexOf("__");
                                int finindex = Ncamp.LastIndexOf("__");
                                int iniciar = finindex - iniindex;
                                if (finindex != -1)
                                {

                                    cmp = Ncamp.Substring(finindex + 2, (Ncamp.Length) - (finindex + 2));
                                    RadComboBox ctrlcboX = (RadComboBox)contentPlaceHolder.FindControl("_cbo" + cmp);

                                    if (ctrlcboX.SelectedValue == "")
                                    {
                                        Value = ctrlcbo.SelectedValue.ToString().Trim();
                                        Campos += separ + cmp;


                                        if (ctrlcbo.SelectedValue == "")
                                        {
                                            if (llve.Contains(Ncamp))
                                            {
                                                ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                                requeridoval = 1;
                                            }
                                            else
                                            {
                                                strvalues += separ + "''";
                                                upvalues += separ + cmp.ToString().Trim() + "= '" + "" + "'";
                                            }
                                        }
                                        else
                                        {
                                            //validamos que el mcampo sera llava para ingersarlo a la tabla de reg_tran 
                                            if (llve.Contains(Ncamp))
                                            {
                                                valorllavesreglog += Value.ToString().Replace(",00", "").Trim().Replace(",", ".") + " ";
                                            }
                                            strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                            upvalues += separ + cmp.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        }
                                        separ = ",";

                                    }
                                }
                            }
                        }
                    }
                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                    {

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadCheckBox ctrlchk = (RadCheckBox)c;
                            Value = ctrlchk.Checked.ToString();
                            Campos += separ + ctrlchk.ID.Substring(4).ToString().Trim();

                            if (ctrlchk.Checked.ToString() == "")
                            {
                                strvalues += separ + "''";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                            }
                            else
                            {
                                strvalues += separ + "'" + Value.ToString() + "'";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString() + "'";
                            }
                            separ = ",";
                        }
                    }

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.CheckBox"))
                    {

                        CheckBox ctrlchk = (CheckBox)c;
                        Value = ctrlchk.Checked.ToString();
                        Campos += separ + ctrlchk.ID.Substring(3).ToString().Trim();
                        string tipoval = ctrlchk.AccessKey.ToString();// = "S"



                        if (tipoval == "S")
                        {
                            if (ctrlchk.Checked == true)
                            {
                                Value = "S";
                            }
                            else if (ctrlchk.Checked == false)
                            {
                                Value = "N";
                            }
                        }
                        if (tipoval == "1")
                        {
                            if (ctrlchk.Checked == true)
                            {
                                Value = "1";
                            }
                            else if (ctrlchk.Checked == false)
                            {
                                Value = "0";
                            }
                        }



                        if (ctrlchk.Checked.ToString() == "")
                        {
                            strvalues += separ + "''";
                            upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                        }
                        else
                        {
                            strvalues += separ + "'" + Value.ToString() + "'";
                            upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString() + "'";
                        }
                        separ = ",";
                    }     


                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.RadioButtonList"))
                    {
                        RadioButtonList ctrlrdblist = (RadioButtonList)c;
                        Value = ctrlrdblist.SelectedValue.ToString();
                        Campos += separ + ctrlrdblist.ID.Substring(3).ToString().Trim();

                        if (ctrlrdblist.SelectedValue.ToString() == "")
                        {
                            strvalues += separ + "''";
                            upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                        }
                        else
                        {
                            strvalues += separ + "'" + Value.ToString() + "'";
                            upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString() + "'";
                        }
                        separ = ",";


                    }
                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                    {

                        bool valexiscamptpodoc = false;

                        string prueba = c.ID.Substring(0, 1).ToString();
                        string campoval = campotipodoc.Replace(",", "").ToString();
                        string idval = c.ID.Substring(4).ToString().Trim();

                        RadTextBox ctrltxt = (RadTextBox)c;
                        if (c.ID.Substring(0, 1).ToString() != "X" && idval != campoval)
                        {

                            var conver = idval.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            Value = ctrltxt.Text.ToString().Replace("'", " ").Trim();

                            string campo = ctrltxt.ID.Substring(4).Trim();

                            if (ctrltxt.Text == "")
                            {

                                if (string.IsNullOrEmpty(TipoDocument))
                                {
                                    TipoDocument = "";
                                }


                                if (llve.Contains(campo) && !TipoDocument.Contains(campo))          // AQUI VALIDAR QUE NO SEA DE TIPODOCUMENT  *********************************
                                {

                                    ctrltxt.BackColor = System.Drawing.Color.Pink;
                                    requeridoval = 1;

                                }
                                else
                                {

                                    if (TipoDocument.Contains(campo) && campotipodoc == "") //si por alguna razon documento esta en blanco solicitara que sea requerido
                                    {
                                        ctrltxt.BackColor = System.Drawing.Color.Pink;
                                        requeridoval = 1;
                                    }


                                    if (!string.IsNullOrEmpty(campotipodoc))
                                    {
                                        if (TipoDocument.Contains(campo))
                                            valexiscamptpodoc = true;
                                    }

                                    if (!valexiscamptpodoc)
                                    {
                                        Campos += separ + SepID[0].ToString().Trim();
                                        strvalues += separ + "''";
                                        upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                    }
                                }
                            }
                            else
                            {
                                //validamos que el mcampo sera llava para ingersarlo a la tabla de reg_tran y para eliminar que caso de insertar
                                if (llve.Contains(campo))
                                {
                                    valorllavesreglog += Value.ToString().Replace(",00", "").Trim().Replace(",", ".") + " ";
                                    if (filtrocabez.Trim() == "")
                                    {
                                        if (filtrar=="")
                                        {
                                            filtrar += andfiltrar + campo + "='" + Value + "'";
                                            andfiltrar = " and ";
                                        }
                                        else
                                        {
                                            andfiltrar = " and ";
                                            filtrar += andfiltrar + campo + "='" + Value + "'";

                                        }
                                    }
                                }
                                Campos += separ + SepID[0].ToString().Trim();
                                strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                upvalues += separ + SepID[0].ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                            }
                            if (Campos != "")
                            {
                                separ = ",";
                            }
                        }
                        else
                        {
                            //*****

                            //string id = ctrltxt.ID.Substring(4).ToString();
                            //var conver = id.Replace("__", ",").ToString();
                            //var SepID = conver.Split(',');

                            //strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                            //upvalues += separ + SepID[0].ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";

                            //separ = ",";
                        }
                    }

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                    {
                        string prueba = c.ID.Substring(0, 1).ToString();

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadNumericTextBox ctrlntxt = (RadNumericTextBox)c;
                            Value = ctrlntxt.Text.ToString().Trim();
                            Campos += separ + ctrlntxt.ID.Substring(4).ToString().Trim();
                            string campo = ctrlntxt.ID.Substring(4).ToString().Trim();
                            if (ctrlntxt.Text == "")
                            {


                                if (llve.Contains(campo))
                                {

                                    ctrlntxt.BackColor = System.Drawing.Color.Pink;
                                    requeridoval = 1;

                                }
                                else
                                {
                                    strvalues += separ + "'0'";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "0" + "'";
                                }
                            }
                            else
                            {
                                //validamos que el mcampo sera llava para ingersarlo a la tabla de reg_tran  y al filtro para eliminar
                                if (llve.Contains(campo))
                                {
                                    valorllavesreglog += Value.ToString().Replace(",00", "").Trim().Replace(",", ".") + " ";
                                    if (filtrocabez.Trim() == "")
                                    {

                                        if (filtrar=="")
                                        {
                                            filtrar += andfiltrar + campo + "='" + Value + "'";
                                            andfiltrar = " and ";
                                        }
                                        else
                                        {
                                            andfiltrar = " and ";
                                            filtrar += andfiltrar + campo + "='" + Value + "'";

                                        }

                                    }
                                }


                                strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim().Replace(",", ".") + "'";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                            }

                            if (Campos != "")
                            {
                                separ = ",";
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                    {
                        string prueba = c.ID.Substring(0, 1).ToString();
                        string idval = c.ID.Substring(4).ToString().Trim();

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadDateTimePicker ctrldate = (RadDateTimePicker)c;
                            if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                            {
                                if (ctrldate.SelectedDate != null)
                                {
                                    Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy hh:mm:ss");
                                }
                                else
                                {
                                    string fech = "01-01-1900";
                                    Value = DateTime.Parse(fech).ToString("MM-dd-yyyy");
                                }

                                var conver = idval.Replace("__", ",").ToString();
                                var SepID = conver.Split(',');

                                //DateTime valuedate = Convert.ToDateTime(Value);

                                //Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();
                                Campos += separ + SepID[0].ToString().Trim();

                                if (ctrldate.SelectedDate == null)
                                {
                                    strvalues += separ + "''";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                }
                                else
                                {
                                    strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                                }
                                if (Campos != "")
                                {
                                    separ = ",";
                                }
                            }
                        }
                    }

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                    {
                        string prueba = c.ID.Substring(0, 1).ToString();

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadDatePicker ctrldate = (RadDatePicker)c;
                            if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                            {
                                Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy");
                                //DateTime valuedate = Convert.ToDateTime(Value);
                                Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();

                                if (ctrldate.SelectedDate.Value == null)
                                {
                                    strvalues += separ + "''";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                }
                                else
                                {
                                    strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                                }
                                if (Campos != "")
                                {
                                    separ = ",";
                                }
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                    {
                        string prueba = c.ID.Substring(0, 1).ToString();

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadTimePicker ctrldate = (RadTimePicker)c;
                            if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                            {
                                Value = ctrldate.SelectedDate.Value.ToString("H:mm:ss");
                                //DateTime valuedate = Convert.ToDateTime(Value);
                                Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();

                                if (ctrldate.SelectedDate.Value == null)
                                {
                                    strvalues += separ + "''";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                }
                                else
                                {
                                    strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                                }
                                if (Campos != "")
                                {
                                    separ = ",";
                                }
                            }
                        }
                    }

                    //if (c.GetType().ToString().Equals("System.Web.UI.WebControls.ListBox"))
                    //{
                    //    ListBox lstbox = (ListBox)c;

                    //    if (lstbox.Items.Count > 0)
                    //    {
                    //        Campos += ",IFS";
                    //        strvalues += ",'1'";
                    //        upvalues += ",IFS= '1'";
                    //    }
                    //    else
                    //    {
                    //        Campos += ",IFS";
                    //        strvalues += ",'0'";
                    //        upvalues += ",IFS= '0'";
                    //    }





                    //}


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadAsyncUpload"))
                    {
                        RadAsyncUpload rdload = (RadAsyncUpload)c;

                        if (rdload.InitialFileInputsCount > 0)
                        {
                            Campos += ",IFS";
                            strvalues += ",'1'";
                            upvalues += ",IFS= '1'";
                        }
                        else
                        {
                            Campos += ",IFS";
                            strvalues += ",'0'";
                            upvalues += ",IFS= '0'";
                        }
                    }
                }
            }


            if (!string.IsNullOrEmpty(TipoDocument) && valbusc == false && string.IsNullOrEmpty(campotipodoc))          //   SI EL DOCUMENTO NO ESTA EN UN COMBO
            {
                var tipodocu = TipoDocument.Split(':');
                campotipodoc = "," + tipodocu[1].ToString();
                valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                //actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')+1 WHERE  DOCUMENTO = '" + tipodocu[0].ToString() + "'";
                actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= DOC_NUMDOC + 1 WHERE DOCUMENTO='" + tipodocu[0].ToString() + "'";
                filtrar = tipodocu[1] + "=" + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
            }

            //*********************Aqui se valida si la informacion lleva un campo de tipo documento para realizar una insercion del consecutivoi segun el documento insertado


            //End



            //verificamos que los datos de la llaves se encuentre parar enviar

            string campollave = "";
            string valllave = "";
            string sepcamllave = ",";
            if (!string.IsNullOrEmpty(filtrocabez))
            {
                var sep = filtrocabez.Replace("AND", ",").Split(',');

                var camposgen = (Campos + campotipodoc + campodefecab).Split(',');

                foreach (string dat in sep)
                {


                    var llavfiltro = dat.Split('=');

                    if (!camposgen.Contains(llavfiltro[0].ToString().Trim()))
                    {
                        campollave += sepcamllave + llavfiltro[0].ToString().Trim();
                        valllave += sepcamllave + llavfiltro[1].ToString().Trim();
                        //sepcamllave = ",";
                    }

                }
            }



            if (strvalues != "")
            {

                if (valortiodoc != "")
                {

                    if (valdefect != "")
                    {
                        strvaluesI += separVal + "(" + strvalues + "," + valortiodoc + valdefect + valllave + ")";
                    }
                    else
                    {
                        strvaluesI += separVal + "(" + strvalues + "," + valortiodoc + valllave + ")";
                    }
                }
                else
                {
                    if (valdefect != "")
                    {
                        strvaluesI += separVal + "(" + strvalues + valdefect + valllave + ")";
                    }
                    else
                    {
                        strvaluesI += separVal + "(" + strvalues + valllave + ")";
                    }
                }
            }

            separVal = ",";

            string valuesLog = "";
            //if (strvaluesI != "" && !string.IsNullOrEmpty(TipoDocument))
            //{

            //    LogRegisTranDTO registran = new LogRegisTranDTO();
            //    registran.ESTRUC = tabla;
            //    if (FechaProceso != null)
            //    {
            //        var nfecha = FechaProceso.Split(';');
            //        RadDatePicker ctrldtp = (RadDatePicker)FindControl("Rdte" + nfecha[0]);
            //        registran.FPROC = ctrldtp.SelectedDate.ToString();
            //    }
            //    else
            //    {
            //        registran.FPROC = DateTime.Now.ToString("yyyyMMdd hh:mm");
            //    }

            //    registran.USUARIO = usuario;
            //    if (!valbusc)
            //    {
            //        registran.PROCESO = "ADICION";
            //    }
            //    else
            //    {
            //        registran.PROCESO = "MODIFICACION";
            //    }

            //    registran.PRINCIPAL = "'" + valorllavesreglog.TrimEnd() + "'" + valorllavesreglogtipodoc;
            //    Regis_Tran.Add(registran);
            //}


            string sepreg = "";
            string datosreg = "";
            valuesLog = "";
            //string wRgOK = "";
            //foreach (LogRegisTranDTO list in Regis_Tran)
            //{
            //    string fechRg = list.FPROC;
            //    fechRg = fechRg.Replace('a', ' ');
            //    fechRg = fechRg.Replace('.', ' ');
            //    fechRg = fechRg.Replace('m', ' ');
            //    fechRg = fechRg.Replace('p', ' ');
            //    string[] wprppal = list.PRINCIPAL.Split(',');
            //    string[] xprppal = list.PRINCIPAL.Split(' ');
            //    if (wprppal.Length > 1)
            //    {
            //        string wcad = "'" + wprppal[0].ToString().Replace("'","") + " " + wprppal[1].ToString().Replace("'", "") + "'";
            //        datosreg += sepreg + "(" + wcad.Trim() + ", '" + list.ESTRUC + "', '" + list.USUARIO + "', CONVERT(nvarchar(10), GETDATE(), 108), '" + fechRg.Trim() + "', GETDATE(), '" + list.PROCESO + "')";
                    
            //    }
            //    else
            //    {
            //        if (xprppal.Length == 2)
            //        {
            //            wRgOK = list.PRINCIPAL;
            //            datosreg += sepreg + "(" + list.PRINCIPAL + ", '" + list.ESTRUC + "', '" + list.USUARIO + "', CONVERT(nvarchar(10), GETDATE(), 108), '" + fechRg.Trim() + "', GETDATE(), '" + list.PROCESO + "')";
            //        }
            //        else
            //        {
            //            datosreg += sepreg + "(" + wRgOK + ", '" + list.ESTRUC + "', '" + list.USUARIO + "', CONVERT(nvarchar(10), GETDATE(), 108), '" + fechRg.Trim() + "', GETDATE(), '" + list.PROCESO + "')";
            //        }
            //    }
                
            //    valuesLog = " values" + datosreg;
            //    sepreg = ",";
            //}

            // string filtrocabez, string llavesseg,

            string result = null;

            if (requeridoval == 0)
            {
                //result = genraldat.InsertarDatos(Campos + campotipodoc + campodefecab + campollave, strvaluesI.ToUpper(), tabla, filtrar, actualizdoc, valortiodoc, resultdet.ToUpper(), empresa, valuesLog);

                if (RetornaNumDoc == "")      // Agrego HL para retornar el consecutivo cuendo es combo en el documento  2018-01-06
                    result = genraldat.InsertarDatos(Campos + campotipodoc + campodefecab + campollave, strvaluesI.ToUpper(), tabla, filtrar, actualizdoc, valortiodoc, resultdet.ToUpper(), empresa, valuesLog);
                else
                    result = genraldat.InsertarDatos(Campos + campotipodoc + campodefecab + campollave, strvaluesI.ToUpper(), tabla, filtrar, actualizdoc, RetornaNumDoc, resultdet.ToUpper(), empresa, valuesLog);
            }
            else if (requeridoval == 1)
            {
                result = "Verificar Campos Obligatorios";
            }


            if (result == null)
            {
                //Control MiControl = LoadControl("General.ascx");
            }

            return result;
        }


        public string obtenerDtoControlesUpt(UpdatePanel contentPlaceHolder, string tabla, string filtrocabez, string llavesseg, string TipoDocument, string campodefecab, string valdefect, bool valbusc, string resultdet, string empresa)
        {

            string Campos = "";
            string Value = "";
            string separ = "";
            string strvalues = "";
            string upvalues = "";
            string ncampo = "";
            //string prueba =Session["llavesegca"].ToString();
            //var lv = Session["llavesegca"];
            var llve = llavesseg.Split(',');
            string separVal = "";
            string strvaluesI = "";
            requeridoval = 0;
            string campotipodoc = "";
            string valortiodoc = "";
            string actualizdoc = "";
            string filtrar = filtrocabez;
            //string andfiltrar = "";



            if (!string.IsNullOrEmpty(TipoDocument) && valbusc == false) //QUITAR MIENTRAS HACEMOS LA PRUEBA
            {
                var tipodocu = TipoDocument.Split(':');
                campotipodoc = "," + tipodocu[1].ToString();
                valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')+1 WHERE  DOCUMENTO = '" + tipodocu[0].ToString() + "'";
                filtrar = tipodocu[1] + "=" + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
            }


            //Busca los controles RadComboBox
            foreach (Control c in contentPlaceHolder.Controls[0].Controls)
            {
                //
                if (!c.GetType().ToString().Equals("System.Web.UI.LiteralControl"))
                {

                    if (c.GetType().ToString().Equals("System.Web.UI.WebControls.Panel"))
                    {
                        Panel panel1 = new Panel();
                        panel1 = (Panel)c;
                        obtenerDtoControlesPNL(panel1, tabla, filtrocabez, llavesseg);
                        Campos = VCamposIns;
                        strvaluesI = CamposIns;
                    }


                    //esta validacion se realiza cuando se va a ingrear la fecha de proceso

                    if (c.GetType().ToString().Equals("ASP.usercontrol_general_ascx"))
                    {

                        //if (!string.IsNullOrEmpty(FechaProceso))
                        //{
                        foreach (Control us in c.Controls)
                        {
                            if (us.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                            {
                                RadDateTimePicker ctrldate = (RadDateTimePicker)us;

                                if (ctrldate.ID != "RdteProceso")
                                {
                                    Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy hh:mm:ss");
                                    //DateTime valuedate = Convert.ToDateTime(Value);
                                    Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();

                                    if (ctrldate.SelectedDate.Value == null)
                                    {
                                        strvalues += separ + "''";
                                        upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                    }
                                    else
                                    {
                                        strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                        upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                                    }
                                    separ = ",";
                                }
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                    {
                        string prueba = c.ID.Substring(0, 1).ToString();

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;
                            string cmp;
                            string Ncamp = "";

                            if (c.ID.Substring(0, 1).ToString() == "_")
                            {
                                RadComboBox ctrlcbo_ = (RadComboBox)c;
                                if (ctrlcbo_.SelectedValue == "")
                                {
                                    continue;
                                }
                                Ncamp = ctrlcbo.ID.Substring(4).ToString().Trim();
                            }
                            else
                            {
                                Ncamp = ctrlcbo.ID.Substring(3).ToString().Trim();
                            }


                            var conver = Ncamp.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');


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


                            Value = ctrlcbo.SelectedValue.ToString().Trim();

                            /// ********** prueba de grabacion 
                            /// 
                            if (!string.IsNullOrEmpty(TipoDocument) && valbusc == false)
                            {
                                var tipodocu = TipoDocument.Split(':');
                                //campotipodoc = tipodocu[0].ToString();
                                if (cmp.Equals(tipodocu[0].ToString()))
                                {
                                    tipodocu = TipoDocument.Split(':');
                                    campotipodoc = "," + tipodocu[1].ToString();
                                    valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + Value + "')";
                                    actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + Value + "')+1 WHERE  DOCUMENTO = '" + Value + "'";
                                    filtrar = tipodocu[1] + "=" + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + Value + "')";
                                }
                            }
                            ///    fin prueba de grabacion
                            ///    

                            //Campos += separ + cmp;
                            Campos += separ + SepID[0];

                            if (ctrlcbo.SelectedValue == "")
                            {

                                if (llve.Contains(Ncamp))
                                {
                                    ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                    requeridoval = 1;
                                }
                                else
                                {
                                    strvalues += separ + "''";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                }
                            }
                            else
                            {
                                strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                upvalues += separ + cmp.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                            }
                            separ = ",";


                        }

                        //********************* Esta session valida los campos que son excluyentes para insercion pero que se pude utlizar su valor para hacer referencia a otro campo**********//
                        else
                        {
                            RadComboBox ctrlcbo = (RadComboBox)c;
                            string cmp;
                            string Ncamp = ctrlcbo.ID.Substring(4).ToString().Trim();

                            int iniindex = Ncamp.IndexOf("__");
                            int finindex = Ncamp.LastIndexOf("__");
                            int iniciar = finindex - iniindex;
                            if (finindex != -1)
                            {

                                cmp = Ncamp.Substring(finindex + 2, (Ncamp.Length) - (finindex + 2));
                                RadComboBox ctrlcboX = (RadComboBox)contentPlaceHolder.FindControl("_cbo" + cmp);

                                if (ctrlcboX.SelectedValue == "")
                                {
                                    Value = ctrlcbo.SelectedValue.ToString().Trim();
                                    Campos += separ + cmp;


                                    if (ctrlcbo.SelectedValue == "")
                                    {
                                        if (llve.Contains(Ncamp))
                                        {
                                            ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                            requeridoval = 1;
                                            //andfiltrar = "and";
                                        }
                                        else
                                        {
                                            strvalues += separ + "''";
                                            upvalues += separ + cmp.ToString().Trim() + "= '" + "" + "'";
                                        }
                                    }
                                    else
                                    {
                                        strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                        upvalues += separ + cmp.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                                    }
                                    separ = ",";
                                }
                            }
                        }
                    }

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                    {


                        RadCheckBox ctrlchk = (RadCheckBox)c;
                        Value = ctrlchk.Checked.ToString();
                        Campos += separ + ctrlchk.ID.Substring(4).ToString().Trim();

                        if (ctrlchk.Checked.ToString() == "")
                        {
                            strvalues += separ + "''";
                            upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                        }
                        else
                        {
                            strvalues += separ + "'" + Value.ToString() + "'";
                            upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString() + "'";
                        }
                        separ = ",";
                    }

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                    {

                        string prueba = c.ID.Substring(0, 1).ToString();
                        string campoval = campotipodoc.Replace(",", "").ToString();
                        string idval = c.ID.Substring(4).ToString().Trim();

                        RadTextBox ctrltxt = (RadTextBox)c;
                        if (c.ID.Substring(0, 1).ToString() != "X" && idval != campoval)
                        {

                            var conver = idval.Replace("__", ",").ToString();
                            var SepID = conver.Split(',');

                            Value = ctrltxt.Text.ToString().Trim();

                            Campos += separ + SepID[0].ToString().Trim();

                            if (ctrltxt.Text == "")
                            {
                                string campo = ctrltxt.ID.Substring(4).Trim();
                                if (llve.Contains(campo))
                                {
                                    ctrltxt.BackColor = System.Drawing.Color.Pink;
                                    requeridoval = 1;
                                    filtrar += campo + "='" + Value + "'";
                                }
                                else
                                {
                                    strvalues += separ + "''";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                }
                            }
                            else
                            {

                                strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                upvalues += separ + SepID[0].ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                            }
                            separ = ",";
                        }
                        else
                        {
                            //*****

                            //string id = ctrltxt.ID.Substring(4).ToString();
                            //var conver = id.Replace("__", ",").ToString();
                            //var SepID = conver.Split(',');

                            //strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                            //upvalues += separ + SepID[0].ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";

                            //separ = ",";
                        }
                    }

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                    {
                        string prueba = c.ID.Substring(0, 1).ToString();

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadNumericTextBox ctrlntxt = (RadNumericTextBox)c;
                            Value = ctrlntxt.Text.ToString().Trim();
                            Campos += separ + ctrlntxt.ID.Substring(4).ToString().Trim();

                            if (ctrlntxt.Text == "")
                            {

                                string campo = ctrlntxt.ID.Substring(4).ToString().Trim();
                                if (llve.Contains(campo))
                                {

                                    ctrlntxt.BackColor = System.Drawing.Color.Pink;
                                    requeridoval = 1;
                                    filtrar += campo + "='" + Value + "'";
                                }
                                else
                                {
                                    strvalues += separ + "'0'";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "0" + "'";
                                }
                            }
                            else
                            {
                                strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim().Replace(",", ".") + "'";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                            }
                            separ = ",";
                        }

                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                    {
                        string prueba = c.ID.Substring(0, 1).ToString();
                        string idval = c.ID.Substring(4).ToString().Trim();

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadDateTimePicker ctrldate = (RadDateTimePicker)c;
                            if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                            {
                                if (ctrldate.SelectedDate != null)
                                {
                                    Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy");
                                }
                                else
                                {
                                    string fech = "01-01-1900";
                                    Value = DateTime.Parse(fech).ToString("MM-dd-yyyy");
                                }

                                var conver = idval.Replace("__", ",").ToString();
                                var SepID = conver.Split(',');

                                //DateTime valuedate = Convert.ToDateTime(Value);

                                //Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();
                                Campos += separ + SepID[0].ToString().Trim();

                                if (ctrldate.SelectedDate == null)
                                {
                                    strvalues += separ + "''";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                }
                                else
                                {
                                    strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                                }
                                separ = ",";
                            }
                        }
                    }

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                    {
                        string prueba = c.ID.Substring(0, 1).ToString();

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadDatePicker ctrldate = (RadDatePicker)c;
                            if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                            {
                                Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy");
                                //DateTime valuedate = Convert.ToDateTime(Value);
                                Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();

                                if (ctrldate.SelectedDate.Value == null)
                                {
                                    strvalues += separ + "''";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                }
                                else
                                {
                                    strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                                }
                                separ = ",";
                            }
                        }
                    }


                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                    {
                        string prueba = c.ID.Substring(0, 1).ToString();

                        if (c.ID.Substring(0, 1).ToString() != "X")
                        {
                            RadTimePicker ctrldate = (RadTimePicker)c;
                            if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                            {
                                Value = ctrldate.SelectedDate.Value.ToString("H:mm:ss");
                                //DateTime valuedate = Convert.ToDateTime(Value);
                                Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();

                                if (ctrldate.SelectedDate.Value == null)
                                {
                                    strvalues += separ + "''";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                }
                                else
                                {
                                    strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                                }
                                separ = ",";
                            }
                        }
                    }
                }
            }


            if (!string.IsNullOrEmpty(TipoDocument) && valbusc == false && string.IsNullOrEmpty(campotipodoc))          //   SI EL DOCUMENTO NO ESTA EN UN COMBO
            {
                var tipodocu = TipoDocument.Split(':');
                campotipodoc = "," + tipodocu[1].ToString();
                valortiodoc = " (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
                actualizdoc = " UPDATE DOCUMENT SET DOC_NUMDOC= (SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')+1 WHERE  DOCUMENTO = '" + tipodocu[0].ToString() + "'";
                filtrar = tipodocu[1] + "=" + "(SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + tipodocu[0].ToString() + "')";
            }

            //*********************Aqui se valida si la informacion lleva un campo de tipo documento para realizar una insercion del consecutivoi segun el documento insertado


            //End


            if (strvalues != "")
            {

                if (valortiodoc != "")
                {

                    if (valdefect != "")
                    {
                        strvaluesI += separVal + "(" + strvalues + "," + valortiodoc + valdefect + ")";
                    }
                    else
                    {
                        strvaluesI += separVal + "(" + strvalues + "," + valortiodoc + ")";
                    }
                }
                else
                {
                    if (valdefect != "")
                    {
                        strvaluesI += separVal + "(" + strvalues + valdefect + ")";
                    }
                    else
                    {
                        strvaluesI += separVal + "(" + strvalues + ")";
                    }
                }
            }

            separVal = ",";





            string result = null;
            if (requeridoval == 0)
            {
                //result = genraldat.InsertarDatos(Campos + campotipodoc + campodefecab, strvaluesI, tabla, filtrar, actualizdoc, valortiodoc, resultdet, empresa);
            }
            else if (requeridoval == 1)
            {
                result = "Verificar Campos Obligatorios";
            }


            if (result == null)
            {
                //Control MiControl = LoadControl("General.ascx");
            }

            return result;
        }





        public void obtenerDtoControlesPNL(Panel contentPanel, string tabla, string filtrocabez, string llavesseg)
        {
            requeridoval = 0;
            string Campos = "";
            string Value = "";
            string separ = "";
            string strvalues = "";
            string upvalues = "";
            string ncampo = "";

            string separVal = "";
            string strvaluesI = "";
            var llve = llavesseg.Split(',');




            //Busca los controles RadComboBox
            foreach (Control c in contentPanel.Controls)
            {

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {

                    string prueba = c.ID.Substring(0, 1).ToString();

                    if (c.ID.Substring(0, 1).ToString() != "X")
                    {
                        RadComboBox ctrlcbo = (RadComboBox)c;
                        string cmp;
                        string Ncamp = "";
                        if (c.ID.Substring(0, 1).ToString() == "_")
                        {
                            RadComboBox ctrlcbo_ = (RadComboBox)c;
                            if (ctrlcbo_.SelectedValue == "")
                            {
                                continue;
                            }
                            Ncamp = ctrlcbo.ID.Substring(4).ToString().Trim();
                        }
                        else
                        {
                            Ncamp = ctrlcbo.ID.Substring(3).ToString().Trim();
                        }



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


                        Value = ctrlcbo.SelectedValue.ToString().Trim();
                        Campos += separ + cmp;


                        if (ctrlcbo.SelectedValue == "")
                        {

                            if (llve.Contains(Ncamp))
                            {
                                ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                requeridoval = 1;
                            }
                            else
                            {
                                strvalues += separ + "''";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                            }
                        }
                        else
                        {
                            strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                            upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                        }
                        separ = ",";
                    }

                    //********************* Esta session valida los campos que son excluyentes para insercion pero que se pude utlizar su valor para hacer referencia a otro campo**********//
                    else
                    {
                        RadComboBox ctrlcbo = (RadComboBox)c;
                        string cmp;
                        string Ncamp = ctrlcbo.ID.Substring(4).ToString().Trim();

                        int iniindex = Ncamp.IndexOf("__");
                        int finindex = Ncamp.LastIndexOf("__");
                        int iniciar = finindex - iniindex;
                        if (finindex != -1)
                        {

                            cmp = Ncamp.Substring(finindex + 2, (Ncamp.Length) - (finindex + 2));
                            RadComboBox ctrlcboX = (RadComboBox)contentPanel.FindControl("_cbo" + cmp);

                            if (ctrlcboX.SelectedValue == "")
                            {
                                Value = ctrlcbo.SelectedValue.ToString().Trim();
                                Campos += separ + cmp;


                                if (ctrlcbo.SelectedValue == "")
                                {
                                    if (llve.Contains(Ncamp))
                                    {
                                        ctrlcbo.BackColor = System.Drawing.Color.Pink;
                                        requeridoval = 1;
                                    }
                                    else
                                    {
                                        strvalues += separ + "''";
                                        upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                                    }
                                }
                                else
                                {
                                    strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                                    upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                                }
                                separ = ",";
                            }
                        }
                    }
                }

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadCheckBox"))
                {
                    RadCheckBox ctrlchk = (RadCheckBox)c;
                    Value = ctrlchk.Checked.ToString();
                    Campos += separ + ctrlchk.ID.Substring(4).ToString().Trim();

                    if (ctrlchk.Checked.ToString() == "")
                    {
                        strvalues += separ + "''";
                        upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                    }
                    else
                    {
                        strvalues += separ + "'" + Value.ToString() + "'";
                        upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString() + "'";
                    }
                    separ = ",";
                }

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                {
                    string prueba = c.ID.Substring(0, 1).ToString();

                    if (c.ID.Substring(0, 1).ToString() != "X")
                    {
                        RadTextBox ctrltxt = (RadTextBox)c;
                        Value = ctrltxt.Text.ToString().Trim();
                        Campos += separ + ctrltxt.ID.Substring(4).ToString().Trim();

                        if (ctrltxt.Text == "")
                        {
                            string campo = ctrltxt.ID.Substring(4).ToString().Trim();
                            if (llve.Contains(campo))
                            {
                                ctrltxt.BackColor = System.Drawing.Color.Pink;
                                requeridoval = 1;
                            }
                            else
                            {
                                strvalues += separ + "''";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                            }
                        }
                        else
                        {
                            strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                            upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                        }
                        separ = ",";
                    }
                }

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                {
                    string prueba = c.ID.Substring(0, 1).ToString();

                    if (c.ID.Substring(0, 1).ToString() != "X")
                    {
                        RadNumericTextBox ctrlntxt = (RadNumericTextBox)c;
                        Value = ctrlntxt.Text.ToString().Trim();
                        Campos += separ + ctrlntxt.ID.Substring(4).ToString().Trim();

                        if (ctrlntxt.Text == "")
                        {

                            string campo = ctrlntxt.ID.Substring(4).ToString().Trim();
                            if (llve.Contains(campo))
                            {

                                ctrlntxt.BackColor = System.Drawing.Color.Pink;
                                requeridoval = 1;
                            }
                            else
                            {
                                strvalues += separ + "'0'";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + "0" + "'";
                            }
                        }
                        else
                        {
                            strvalues += separ + "'" + Value.ToString().Replace(",00", "").Trim().Replace(",", ".") + "'";
                            upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Replace(",00", "").Trim() + "'";
                        }
                        separ = ",";
                    }
                }


                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDateTimePicker"))
                {
                    string prueba = c.ID.Substring(0, 1).ToString();

                    if (c.ID.Substring(0, 1).ToString() != "X")
                    {
                        RadDateTimePicker ctrldate = (RadDateTimePicker)c;
                        if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                        {
                            if (ctrldate.SelectedDate != null)
                            {
                                Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy");
                            }
                            else
                            {
                                string fech = "01-01-1900";
                                Value = DateTime.Parse(fech).ToString("MM-dd-yyyy");
                            }


                            //DateTime valuedate = Convert.ToDateTime(Value);
                            Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();

                            if (ctrldate.SelectedDate == null)
                            {
                                strvalues += separ + "''";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                            }
                            else
                            {
                                strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                            }
                            separ = ",";
                        }
                    }
                }


                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadDatePicker"))
                {
                    string prueba = c.ID.Substring(0, 1).ToString();

                    if (c.ID.Substring(0, 1).ToString() != "X")
                    {
                        RadDatePicker ctrldate = (RadDatePicker)c;
                        if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                        {
                            Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy");
                            //DateTime valuedate = Convert.ToDateTime(Value);
                            Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();

                            if (ctrldate.SelectedDate.Value == null)
                            {
                                strvalues += separ + "''";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                            }
                            else
                            {
                                strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                            }
                            separ = ",";
                        }
                    }
                }


                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTimePicker"))
                {
                    string prueba = c.ID.Substring(0, 1).ToString();

                    if (c.ID.Substring(0, 1).ToString() != "X")
                    {
                        RadTimePicker ctrldate = (RadTimePicker)c;
                        if (!string.IsNullOrEmpty(ctrldate.SelectedDate.ToString()))
                        {
                            Value = ctrldate.SelectedDate.Value.ToString("H:mm:ss");
                            //DateTime valuedate = Convert.ToDateTime(Value);
                            Campos += separ + ctrldate.ID.Substring(4).ToString().Trim();

                            if (ctrldate.SelectedDate.Value == null)
                            {
                                strvalues += separ + "''";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + "" + "'";
                            }
                            else
                            {
                                strvalues += separ + "'" + Value.ToString().Trim() + "'";
                                upvalues += separ + ncampo.ToString().Trim() + "= '" + Value.ToString().Trim() + "'";
                            }
                            separ = ",";
                        }
                    }
                }
            }

            strvaluesI += separVal + "(" + strvalues + ")";
            separVal = ",";
            VCamposIns = Campos;
            CamposIns = strvaluesI;

        }

        void limpiar()
        {
            CleanControl(CarControl);
            //listarcombo.Clear();
            //CleanControl(this.Controls);
            //Redbim();
        }

        public string obtenerDtocontrolvalida(ContentPlaceHolder contentPlaceHolder, string nomcampo, string tipovalida)
        {

            string VALOR = "";
            string Campos = "";
            string Value = "";
            string separ = "";
            string strvaluesI = "";

            //Busca los controles RadComboBox
            foreach (Control c in contentPlaceHolder.Controls)
            {

                if (c.GetType().ToString().Equals("System.Web.UI.WebControls.Panel"))
                {
                    Panel panel1 = new Panel();
                    panel1 = (Panel)c;
                    //obtenerDtoControlesPNL(panel1, tabla, filtrocabez);

                    Campos = VCamposIns;
                    strvaluesI = CamposIns;
                }


                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    RadComboBox ctrlcbo = (RadComboBox)c;
                    string Ncamp = "";
                    if (ctrlcbo.ID.Substring(0, 1).ToString() == "X" || ctrlcbo.ID.Substring(0, 1).ToString() == "N")
                    {
                        Ncamp = ctrlcbo.ID.Substring(4).ToString().Trim();
                    }
                    else
                    {
                        Ncamp = ctrlcbo.ID.Substring(3).ToString().Trim();
                    }

                    string cmp;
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
                            if (tipovalida == ("(C)"))
                            {
                                var campodes = ctrlcbo.Text.Trim().Split('-');

                                if (campodes.Count() > 1)
                                {
                                    //foreach (string cmo in campodes)
                                    //{

                                    //}

                                    VALOR = "'" + ctrlcbo.Text.Trim() + "'";
                                }
                                else
                                {
                                    VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "-" + ctrlcbo.Text.Trim() + "'";
                                }
                            }
                            else
                            {
                                VALOR = "'" + Value.ToString().Replace(",00", "").Trim() + "'";
                            }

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
                    Value = ctrldate.SelectedDate.Value.ToString("MM-dd-yyyy hh:mm:ss");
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
            return VALOR;
        }


        public void CleanControl(ContentPlaceHolder contentPlaceHolder)
        {
            foreach (Control control in contentPlaceHolder.Controls)
            {

                if (control is UpdatePanel)
                {
                    UpdatePanel panel1 = new UpdatePanel();
                    panel1 = (UpdatePanel)control;
                    foreach (Control contr in panel1.Controls[0].Controls)
                    {
                        if (contr is TextBox)
                            ((TextBox)contr).Text = string.Empty;
                        else if (contr is DropDownList)
                            ((DropDownList)contr).ClearSelection();
                        else if (contr is RadioButtonList)
                            ((RadioButtonList)contr).ClearSelection();
                        else if (control is RadGrid)
                            ((RadGrid)control).DataSource = null;
                        else if (control is RadGrid)
                            ((RadGrid)control).DataBind();
                        else if (contr is RadTextBox)
                            ((RadTextBox)contr).Text = string.Empty;
                        else if (contr is RadComboBox)
                        {
                            ((RadComboBox)contr).ClearSelection();
                            ((RadComboBox)contr).Items.Clear();
                            ((RadComboBox)contr).Text = string.Empty;
                        }
                        else if (contr is CheckBoxList)
                            ((CheckBoxList)contr).ClearSelection();
                        else if (contr is RadioButton)
                            ((RadioButton)contr).Checked = false;
                        else if (contr is CheckBox)
                            ((CheckBox)contr).Checked = false;
                    }
                    break;
                }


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
                    ((RadTextBox)control).Text = string.Empty;
                else if (control is RadComboBox)
                {
                    ((RadComboBox)control).ClearSelection();
                    ((RadComboBox)control).Items.Clear();
                }
                else if (control is CheckBoxList)
                    ((CheckBoxList)control).ClearSelection();
                else if (control is RadioButton)
                    ((RadioButton)control).Checked = false;
                else if (control is CheckBox)
                    ((CheckBox)control).Checked = false;
                //else if (control.HasControls())
                //    //Esta linea detécta un Control que contenga otros Controles
                //    //Así ningún control se quedará sin ser limpiado.
                //    CleanControl(contr);
            }
        }


        public void CleanControlUpdatePanel(UpdatePanel contentPlaceHolder)
        {
            foreach (Control control in contentPlaceHolder.Controls[0].Controls)
            {

                if (control is UpdatePanel)
                {
                    UpdatePanel panel1 = new UpdatePanel();
                    panel1 = (UpdatePanel)control;
                    foreach (Control contr in contentPlaceHolder.Controls[0].Controls)
                    {
                        if (contr is TextBox)
                            ((TextBox)contr).Text = string.Empty;
                        else if (contr is DropDownList)
                            ((DropDownList)contr).ClearSelection();
                        else if (contr is RadioButtonList)
                            ((RadioButtonList)contr).ClearSelection();
                        //else if (control is RadGrid )
                        //    ((RadGrid)control).DataSource =null;
                        //else if (control is RadGrid)
                        //    ((RadGrid)control).DataBind ();
                        else if (contr is RadTextBox)
                            ((RadTextBox)contr).Text = string.Empty;
                        else if (contr is RadComboBox)
                        {
                            ((RadComboBox)contr).ClearSelection();
                            ((RadComboBox)contr).Items.Clear();
                        }
                        else if (contr is CheckBoxList)
                            ((CheckBoxList)contr).ClearSelection();
                        else if (contr is RadioButton)
                            ((RadioButton)contr).Checked = false;
                        else if (contr is CheckBox)
                            ((CheckBox)contr).Checked = false;
                    }
                    break;
                }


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
                    ((RadTextBox)control).Text = string.Empty;
                else if (control is RadComboBox)
                {
                    ((RadComboBox)control).ClearSelection();
                    ((RadComboBox)control).Items.Clear();
                }
                else if (control is CheckBoxList)
                    ((CheckBoxList)control).ClearSelection();
                else if (control is RadioButton)
                    ((RadioButton)control).Checked = false;
                else if (control is CheckBox)
                    ((CheckBox)control).Checked = false;
                //else if (control.HasControls())
                //    //Esta linea detécta un Control que contenga otros Controles
                //    //Así ningún control se quedará sin ser limpiado.
                //    CleanControl(contr);
            }
        }

        void cargainfoexterno()
        {
            limpiar();
            DataSet dscomman = new DataSet();
            dscomman = Session["DatosEXTERNOS"] as DataSet;
            CargarControles(CarControl, dscomman.Tables[0], false);
            RadgvGeneral.DataSource = dscomman;
            RadgvGeneral.DataBind();
            Session["DatosEXTERNOS"] = null;
        }


        public void CargarDatosSelect(string value, RadComboBox rcombo)
        {
            DataSet ds = new DataSet();

            DataTable dtselec = new DataTable();
            string Ncampo = rcombo.ID.Substring(3).ToString().Trim();
            string Tabla = "";
            string Tab = rcombo.DataTextField.ToString();
            var SepTabla = Tab.Split(';');
            string divid = ":";
            string dividCO = ",";
            string tblgrids = "";
            string sepgrids = "";
            string filtro = "";

            string select = "";
            foreach (string i in SepTabla)
            {
                if (SepTabla.Count() > 0)
                {
                    int iniindex = i.IndexOf(divid);
                    int finindex = i.LastIndexOf(divid);
                    int iniciar = finindex - iniindex;
                    int length = i.Length - finindex;
                    string tbl = i.Substring(iniciar, iniindex);
                    //trela += uni + tbl;
                    //uni = " FULL OUTER JOIN ";
                    filtro = " where " + i.Substring(finindex + 1, length - 1) + "='" + value + "'";
                    select += " Select top(1)* from " + tbl + filtro;
                    tblgrids += sepgrids + tbl;
                    sepgrids = ",";
                    //cmp += simbol + tbl + "." + i.Substring(iniindex + 1, length - 1);
                    //simbol = "=";
                    //Tabla = trela + ON + cmp;
                    //ON = " ON ";
                    //if (cnt == 0)
                    //{
                    //    filtro = tbl + "." + Ncampo;
                    //}

                    //cnt = 1;
                }
                else
                {

                    int iniindex = i.IndexOf(dividCO);
                    int finindex = i.LastIndexOf(dividCO);
                    int iniciar = finindex - iniindex;
                    int length = i.Length - finindex;
                    if (iniindex > 0)
                    {
                        Tab = i.Substring(iniciar, iniindex);
                        Ncampo = i.Substring(iniindex + 1, length - 1);
                    }

                    Tabla = Tab;
                    filtro = Ncampo;
                }
            }

            ds = genraldat.ConsultaSelected(select, empresa);

            foreach (DataTable dt in ds.Tables)
            {

                CargarControles(CarControl, dt, true);
            }
        }
    }
}



