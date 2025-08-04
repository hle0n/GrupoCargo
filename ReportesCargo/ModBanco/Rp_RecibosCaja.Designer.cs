namespace ReportesCargo.ModBanco
{
    partial class Rp_RecibosCaja
    {
        #region Component Designer generated code
        /// <summary>
        /// Required method for telerik Reporting designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rp_RecibosCaja));
            Telerik.Reporting.Group group1 = new Telerik.Reporting.Group();
            Telerik.Reporting.ReportParameter reportParameter1 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.ReportParameter reportParameter2 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.ReportParameter reportParameter3 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.ReportParameter reportParameter4 = new Telerik.Reporting.ReportParameter();
            //Telerik.Reporting.ReportParameter reportParameter5 = new Telerik.Reporting.ReportParameter();
            //Telerik.Reporting.ReportParameter reportParameter6 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.Drawing.StyleRule styleRule1 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule2 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule3 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule4 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule5 = new Telerik.Reporting.Drawing.StyleRule();
            this.labelsGroupFooterSection = new Telerik.Reporting.GroupFooterSection();
            this.labelsGroupHeaderSection = new Telerik.Reporting.GroupHeaderSection();
            this.obligacionesCaptionTextBox = new Telerik.Reporting.TextBox();
            this.fOR_TRANCaptionTextBox = new Telerik.Reporting.TextBox();
            this.reportHeader = new Telerik.Reporting.ReportHeaderSection();
            this.fECDOCDataTextBox = new Telerik.Reporting.TextBox();
            this.tER_RAZONSDataTextBox = new Telerik.Reporting.TextBox();
            this.tERCERODataTextBox = new Telerik.Reporting.TextBox();
            this.nUMDOCDataTextBox = new Telerik.Reporting.TextBox();
            this.letrasDataTextBox = new Telerik.Reporting.TextBox();
            this.textBox1 = new Telerik.Reporting.TextBox();
            this.textBox2 = new Telerik.Reporting.TextBox();
            this.textBox3 = new Telerik.Reporting.TextBox();
            this.textBox4 = new Telerik.Reporting.TextBox();
            this.textBox5 = new Telerik.Reporting.TextBox();
            this.detail = new Telerik.Reporting.DetailSection();
            this.obligacionesDataTextBox = new Telerik.Reporting.TextBox();
            this.fOR_TRANDataTextBox = new Telerik.Reporting.TextBox();
            this.SqlRpRecibo = new Telerik.Reporting.SqlDataSource();
            this.pageFooterSection1 = new Telerik.Reporting.PageFooterSection();
            this.textBox6 = new Telerik.Reporting.TextBox();
            this.textBox7 = new Telerik.Reporting.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // labelsGroupFooterSection
            // 
            this.labelsGroupFooterSection.Height = Telerik.Reporting.Drawing.Unit.Cm(0.71437495946884155D);
            this.labelsGroupFooterSection.Name = "labelsGroupFooterSection";
            this.labelsGroupFooterSection.Style.Visible = false;
            // 
            // labelsGroupHeaderSection
            // 
            this.labelsGroupHeaderSection.Height = Telerik.Reporting.Drawing.Unit.Cm(0.71437495946884155D);
            this.labelsGroupHeaderSection.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.obligacionesCaptionTextBox,
            this.fOR_TRANCaptionTextBox});
            this.labelsGroupHeaderSection.Name = "labelsGroupHeaderSection";
            this.labelsGroupHeaderSection.PrintOnEveryPage = true;
            // 
            // obligacionesCaptionTextBox
            // 
            this.obligacionesCaptionTextBox.CanGrow = true;
            this.obligacionesCaptionTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.94395840167999268D), Telerik.Reporting.Drawing.Unit.Cm(0.052916664630174637D));
            this.obligacionesCaptionTextBox.Name = "obligacionesCaptionTextBox";
            this.obligacionesCaptionTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(13.047084808349609D), Telerik.Reporting.Drawing.Unit.Cm(0.60000002384185791D));
            this.obligacionesCaptionTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.obligacionesCaptionTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center;
            this.obligacionesCaptionTextBox.StyleName = "Caption";
            this.obligacionesCaptionTextBox.Value = "Detalle";
            // 
            // fOR_TRANCaptionTextBox
            // 
            this.fOR_TRANCaptionTextBox.CanGrow = true;
            this.fOR_TRANCaptionTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(17.272708892822266D), Telerik.Reporting.Drawing.Unit.Cm(0.052916664630174637D));
            this.fOR_TRANCaptionTextBox.Name = "fOR_TRANCaptionTextBox";
            this.fOR_TRANCaptionTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.6664581298828125D), Telerik.Reporting.Drawing.Unit.Cm(0.60000002384185791D));
            this.fOR_TRANCaptionTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.fOR_TRANCaptionTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center;
            this.fOR_TRANCaptionTextBox.StyleName = "Caption";
            this.fOR_TRANCaptionTextBox.Value = "Valor";
            // 
            // reportHeader
            // 
            this.reportHeader.Height = Telerik.Reporting.Drawing.Unit.Cm(6.0583491325378418D);
            this.reportHeader.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.fECDOCDataTextBox,
            this.tER_RAZONSDataTextBox,
            this.tERCERODataTextBox,
            this.nUMDOCDataTextBox,
            this.letrasDataTextBox,
            this.textBox1,
            this.textBox2,
            this.textBox3,
            this.textBox4,
            this.textBox5});
            this.reportHeader.Name = "reportHeader";
            // 
            // fECDOCDataTextBox
            // 
            this.fECDOCDataTextBox.CanGrow = true;
            this.fECDOCDataTextBox.Format = "{0:MMM-dd-yyyy}";
            this.fECDOCDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(17.926042556762695D), Telerik.Reporting.Drawing.Unit.Cm(1.6000000238418579D));
            this.fECDOCDataTextBox.Name = "fECDOCDataTextBox";
            this.fECDOCDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.0000011920928955D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.fECDOCDataTextBox.Style.Font.Name = "Verdana";
            this.fECDOCDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(10D);
            this.fECDOCDataTextBox.StyleName = "Data";
            this.fECDOCDataTextBox.Value = "= Fields.FECDOC";
            // 
            // tER_RAZONSDataTextBox
            // 
            this.tER_RAZONSDataTextBox.CanGrow = true;
            this.tER_RAZONSDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(2.6614580154418945D), Telerik.Reporting.Drawing.Unit.Cm(2.8000001907348633D));
            this.tER_RAZONSDataTextBox.Name = "tER_RAZONSDataTextBox";
            this.tER_RAZONSDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(11.800000190734863D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.tER_RAZONSDataTextBox.Style.Font.Name = "Verdana";
            this.tER_RAZONSDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            this.tER_RAZONSDataTextBox.StyleName = "Data";
            this.tER_RAZONSDataTextBox.Value = "= Fields.TER_RAZONS";
            // 
            // tERCERODataTextBox
            // 
            this.tERCERODataTextBox.CanGrow = true;
            this.tERCERODataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(15.852917671203613D), Telerik.Reporting.Drawing.Unit.Cm(3.7147912979125977D));
            this.tERCERODataTextBox.Name = "tERCERODataTextBox";
            this.tERCERODataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.7000007629394531D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.tERCERODataTextBox.Style.Font.Name = "Verdana";
            this.tERCERODataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            this.tERCERODataTextBox.StyleName = "Data";
            this.tERCERODataTextBox.Value = "= Trim(Fields.TERCERO)";
            // 
            // nUMDOCDataTextBox
            // 
            this.nUMDOCDataTextBox.CanGrow = true;
            this.nUMDOCDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(17.926042556762695D), Telerik.Reporting.Drawing.Unit.Cm(0.452717125415802D));
            this.nUMDOCDataTextBox.Name = "nUMDOCDataTextBox";
            this.nUMDOCDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.400001049041748D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.nUMDOCDataTextBox.Style.Font.Name = "Verdana";
            this.nUMDOCDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.nUMDOCDataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.nUMDOCDataTextBox.StyleName = "Data";
            this.nUMDOCDataTextBox.Value = "= Fields.NUMDOC";
            // 
            // letrasDataTextBox
            // 
            this.letrasDataTextBox.CanGrow = true;
            this.letrasDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(2.5614583492279053D), Telerik.Reporting.Drawing.Unit.Cm(4.9147915840148926D));
            this.letrasDataTextBox.Name = "letrasDataTextBox";
            this.letrasDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(14.250208854675293D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.letrasDataTextBox.Style.Font.Name = "Verdana";
            this.letrasDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            this.letrasDataTextBox.StyleName = "Data";
            this.letrasDataTextBox.Value = "= Fields.letras";
            // 
            // textBox1
            // 
            this.textBox1.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(17.926042556762695D), Telerik.Reporting.Drawing.Unit.Cm(1.1527171134948731D));
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.0000009536743164D), Telerik.Reporting.Drawing.Unit.Cm(0.44708317518234253D));
            this.textBox1.Style.Font.Name = "Verdana";
            this.textBox1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(10D);
            this.textBox1.Value = resources.GetString("textBox1.Value");
            // 
            // textBox2
            // 
            this.textBox2.CanGrow = true;
            this.textBox2.Format = "{0:N2}";
            this.textBox2.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(17.829166412353516D), Telerik.Reporting.Drawing.Unit.Cm(4.9000000953674316D));
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.3806252479553223D), Telerik.Reporting.Drawing.Unit.Cm(0.60000002384185791D));
            this.textBox2.Style.Font.Name = "Verdana";
            this.textBox2.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            this.textBox2.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.textBox2.StyleName = "Data";
            this.textBox2.Value = "= CDbl(Fields.FOR_TRAN)";
            // 
            // textBox3
            // 
            this.textBox3.CanGrow = true;
            this.textBox3.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(2.6614580154418945D), Telerik.Reporting.Drawing.Unit.Cm(3.3058333396911621D));
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(11.800000190734863D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.textBox3.Style.Font.Name = "Verdana";
            this.textBox3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            this.textBox3.StyleName = "Data";
            this.textBox3.Value = "= Trim(Fields.TER_DIRECC)";
            // 
            // textBox4
            // 
            this.textBox4.CanGrow = true;
            this.textBox4.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(2.6614580154418945D), Telerik.Reporting.Drawing.Unit.Cm(3.8206250667572021D));
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(11.800000190734863D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.textBox4.Style.Font.Name = "Verdana";
            this.textBox4.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            this.textBox4.StyleName = "Data";
            this.textBox4.Value = "= Trim(Fields.TER_TELEFO)";
            // 
            // textBox5
            // 
            this.textBox5.CanGrow = true;
            this.textBox5.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(15.852917671203613D), Telerik.Reporting.Drawing.Unit.Cm(2.9883332252502441D));
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.7000007629394531D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.textBox5.Style.Font.Name = "Verdana";
            this.textBox5.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            this.textBox5.StyleName = "Data";
            this.textBox5.Value = "= Trim(Fields.TER_CIUDAD)";
            // 
            // detail
            // 
            this.detail.Height = Telerik.Reporting.Drawing.Unit.Cm(0.71437495946884155D);
            this.detail.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.obligacionesDataTextBox,
            this.fOR_TRANDataTextBox});
            this.detail.Name = "detail";
            // 
            // obligacionesDataTextBox
            // 
            this.obligacionesDataTextBox.CanGrow = true;
            this.obligacionesDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.94395840167999268D), Telerik.Reporting.Drawing.Unit.Cm(0.052916664630174637D));
            this.obligacionesDataTextBox.Name = "obligacionesDataTextBox";
            this.obligacionesDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(12.59999942779541D), Telerik.Reporting.Drawing.Unit.Cm(0.60000002384185791D));
            this.obligacionesDataTextBox.Style.Font.Name = "Verdana";
            this.obligacionesDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            this.obligacionesDataTextBox.StyleName = "Data";
            this.obligacionesDataTextBox.Value = "= Fields.obligaciones";
            // 
            // fOR_TRANDataTextBox
            // 
            this.fOR_TRANDataTextBox.CanGrow = true;
            this.fOR_TRANDataTextBox.Format = "{0:N2}";
            this.fOR_TRANDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(17.272708892822266D), Telerik.Reporting.Drawing.Unit.Cm(0.052916664630174637D));
            this.fOR_TRANDataTextBox.Name = "fOR_TRANDataTextBox";
            this.fOR_TRANDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.7000000476837158D), Telerik.Reporting.Drawing.Unit.Cm(0.60000002384185791D));
            this.fOR_TRANDataTextBox.Style.Font.Name = "Verdana";
            this.fOR_TRANDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            this.fOR_TRANDataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.fOR_TRANDataTextBox.StyleName = "Data";
            this.fOR_TRANDataTextBox.Value = "= CDbl(Fields.FOR_TRAN)";
            // 
            // SqlRpRecibo
            // 
            this.SqlRpRecibo.ConnectionString = "ReportesCargo.Properties.Settings.FAMConnection";
            this.SqlRpRecibo.Name = "SqlRpRecibo";
            this.SqlRpRecibo.Parameters.AddRange(new Telerik.Reporting.SqlDataSourceParameter[] {
            new Telerik.Reporting.SqlDataSourceParameter("@tipdoc", System.Data.DbType.AnsiStringFixedLength, "= Parameters.tipdoc.Value"),
            new Telerik.Reporting.SqlDataSourceParameter("@numdoc", System.Data.DbType.AnsiString, "= Parameters.numdoc.Value"),
            new Telerik.Reporting.SqlDataSourceParameter("@empresa", System.Data.DbType.AnsiString, "= Parameters.empresa.Value"),
            new Telerik.Reporting.SqlDataSourceParameter("@Usuario", System.Data.DbType.AnsiString, "= Parameters.Usuario.Value")});
            this.SqlRpRecibo.SelectCommand = "dbo.Sp_Rep_ReciboCaja";
            this.SqlRpRecibo.SelectCommandType = Telerik.Reporting.SqlDataSourceCommandType.StoredProcedure;
            // 
            // pageFooterSection1
            // 
            this.pageFooterSection1.Height = Telerik.Reporting.Drawing.Unit.Cm(2.5D);
            this.pageFooterSection1.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.textBox6,
            this.textBox7});
            this.pageFooterSection1.Name = "pageFooterSection1";
            // 
            // textBox6
            // 
            this.textBox6.CanGrow = true;
            this.textBox6.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(10.212916374206543D), Telerik.Reporting.Drawing.Unit.Cm(0.793749988079071D));
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.400001049041748D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.textBox6.Style.Font.Name = "Verdana";
            this.textBox6.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.textBox6.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.textBox6.StyleName = "Data";
            this.textBox6.Value = "= Parameters.Usuario";
            // 
            // textBox7
            // 
            this.textBox7.CanGrow = true;
            this.textBox7.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(3.1749999523162842D), Telerik.Reporting.Drawing.Unit.Cm(0.76729166507720947D));
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.400001049041748D), Telerik.Reporting.Drawing.Unit.Cm(0.44708329439163208D));
            this.textBox7.Style.Font.Name = "Verdana";
            this.textBox7.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.textBox7.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.textBox7.StyleName = "Data";
            this.textBox7.Value = "= Fields.bco_codigo";
            // 
            // Rp_RecibosCaja
            // 
            this.DataSource = this.SqlRpRecibo;
            group1.GroupFooter = this.labelsGroupFooterSection;
            group1.GroupHeader = this.labelsGroupHeaderSection;
            group1.Name = "labelsGroup";
            this.Groups.AddRange(new Telerik.Reporting.Group[] {
            group1});
            this.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.labelsGroupHeaderSection,
            this.labelsGroupFooterSection,
            this.reportHeader,
            this.detail,
            this.pageFooterSection1});
            this.Name = "Rp_RecibosCaja";
            this.PageSettings.ContinuousPaper = false;
            this.PageSettings.Landscape = false;
            this.PageSettings.Margins = new Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Cm(0D), Telerik.Reporting.Drawing.Unit.Cm(0D), Telerik.Reporting.Drawing.Unit.Cm(0D), Telerik.Reporting.Drawing.Unit.Cm(0D));
            this.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom;
            this.PageSettings.PaperSize = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(21.399999618530273D), Telerik.Reporting.Drawing.Unit.Cm(14D));
            //reportParameter3.Name = "empresa";
            //reportParameter3.Text = "empresa";
            //reportParameter3.Value = "= Parameters.empresa";
            //reportParameter3.Visible = true;
            //reportParameter4.Name = "Usuario";
            //reportParameter4.Text = "Usuario";
            //reportParameter4.Value = "= Parameters.Usuario";
            //reportParameter4.Visible = true;
            //reportParameter5.Name = "tipdoc";
            //reportParameter5.Text = "tipdoc";
            //reportParameter5.Visible = true;
            //reportParameter6.Name = "numdoc";
            //reportParameter6.Text = "numdoc";
            //reportParameter6.Visible = true;
            //this.ReportParameters.Add(reportParameter3);
            //this.ReportParameters.Add(reportParameter4);
            //this.ReportParameters.Add(reportParameter5);
            //this.ReportParameters.Add(reportParameter6);
            reportParameter1.Name = "tipdoc";
            reportParameter1.Text = "tipdoc";
            reportParameter1.Value = "= Parameters.tipdoc";
            reportParameter1.Visible = true;
            reportParameter2.Name = "numdoc";
            reportParameter2.Text = "numdoc";
            reportParameter2.Value = "= Parameters.numdoc";
            reportParameter2.Visible = true;
            reportParameter3.Name = "empresa";
            reportParameter3.Text = "empresa";
            reportParameter3.Value = "= Parameters.empresa";
            reportParameter3.Visible = true;
            reportParameter4.Name = "Usuario";
            reportParameter4.Text = "Usuario";
            reportParameter4.Value = "= Parameters.Usuario";
            reportParameter4.Visible = true;
            this.ReportParameters.Add(reportParameter1);
            this.ReportParameters.Add(reportParameter2);
            this.ReportParameters.Add(reportParameter3);
            this.ReportParameters.Add(reportParameter4);
            this.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Pixel(9D);
            styleRule1.Selectors.AddRange(new Telerik.Reporting.Drawing.ISelector[] {
            new Telerik.Reporting.Drawing.TypeSelector(typeof(Telerik.Reporting.TextItemBase)),
            new Telerik.Reporting.Drawing.TypeSelector(typeof(Telerik.Reporting.HtmlTextBox))});
            styleRule1.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2D);
            styleRule1.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2D);
            styleRule2.Selectors.AddRange(new Telerik.Reporting.Drawing.ISelector[] {
            new Telerik.Reporting.Drawing.StyleSelector("Title")});
            styleRule2.Style.Color = System.Drawing.Color.Black;
            styleRule2.Style.Font.Bold = true;
            styleRule2.Style.Font.Name = "Tahoma";
            styleRule2.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(18D);
            styleRule3.Selectors.AddRange(new Telerik.Reporting.Drawing.ISelector[] {
            new Telerik.Reporting.Drawing.StyleSelector("Caption")});
            styleRule3.Style.Color = System.Drawing.Color.Black;
            styleRule3.Style.Font.Name = "Tahoma";
            styleRule3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            styleRule3.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle;
            styleRule4.Selectors.AddRange(new Telerik.Reporting.Drawing.ISelector[] {
            new Telerik.Reporting.Drawing.StyleSelector("Data")});
            styleRule4.Style.Font.Name = "Tahoma";
            styleRule4.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(9D);
            styleRule4.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle;
            styleRule5.Selectors.AddRange(new Telerik.Reporting.Drawing.ISelector[] {
            new Telerik.Reporting.Drawing.StyleSelector("PageInfo")});
            styleRule5.Style.Font.Name = "Tahoma";
            styleRule5.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            styleRule5.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle;
            this.StyleSheet.AddRange(new Telerik.Reporting.Drawing.StyleRule[] {
            styleRule1,
            styleRule2,
            styleRule3,
            styleRule4,
            styleRule5});
            this.UnitOfMeasure = Telerik.Reporting.Drawing.UnitType.Cm;
            this.Width = Telerik.Reporting.Drawing.Unit.Cm(21.5D);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }
        #endregion
        private Telerik.Reporting.GroupHeaderSection labelsGroupHeaderSection;
        private Telerik.Reporting.TextBox obligacionesCaptionTextBox;
        private Telerik.Reporting.TextBox fOR_TRANCaptionTextBox;
        private Telerik.Reporting.GroupFooterSection labelsGroupFooterSection;
        private Telerik.Reporting.ReportHeaderSection reportHeader;
        private Telerik.Reporting.TextBox fECDOCDataTextBox;
        private Telerik.Reporting.TextBox tER_RAZONSDataTextBox;
        private Telerik.Reporting.TextBox tERCERODataTextBox;
        private Telerik.Reporting.TextBox nUMDOCDataTextBox;
        private Telerik.Reporting.TextBox letrasDataTextBox;
        private Telerik.Reporting.DetailSection detail;
        private Telerik.Reporting.TextBox obligacionesDataTextBox;
        private Telerik.Reporting.TextBox fOR_TRANDataTextBox;
        private Telerik.Reporting.TextBox textBox1;
        private Telerik.Reporting.TextBox textBox2;
        private Telerik.Reporting.TextBox textBox3;
        private Telerik.Reporting.TextBox textBox4;
        private Telerik.Reporting.TextBox textBox5;
        private Telerik.Reporting.SqlDataSource SqlRpRecibo;
        private Telerik.Reporting.PageFooterSection pageFooterSection1;
        private Telerik.Reporting.TextBox textBox6;
        private Telerik.Reporting.TextBox textBox7;
    }
}