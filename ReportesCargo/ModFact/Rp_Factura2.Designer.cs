namespace ReportesCargo.ModFact
{
    partial class Rp_Factura2
    {
        #region Component Designer generated code
        /// <summary>
        /// Required method for telerik Reporting designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rp_Factura2));
            Telerik.Reporting.Barcodes.QRCodeEncoder qrCodeEncoder1 = new Telerik.Reporting.Barcodes.QRCodeEncoder();
            Telerik.Reporting.ReportParameter reportParameter1 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.ReportParameter reportParameter2 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.ReportParameter reportParameter3 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.ReportParameter reportParameter4 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.Drawing.StyleRule styleRule1 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule2 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule3 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule4 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule5 = new Telerik.Reporting.Drawing.StyleRule();
            this.SqlReportes = new Telerik.Reporting.SqlDataSource();
            this.reportFooter = new Telerik.Reporting.ReportFooterSection();
            this.reportHeader = new Telerik.Reporting.ReportHeaderSection();
            this.textBox8 = new Telerik.Reporting.TextBox();
            this.textBox9 = new Telerik.Reporting.TextBox();
            this.pictureBox1 = new Telerik.Reporting.PictureBox();
            this.panel1 = new Telerik.Reporting.Panel();
            this.tER_DIRECCDataTextBox = new Telerik.Reporting.TextBox();
            this.tER_RAZONSDataTextBox = new Telerik.Reporting.TextBox();
            this.sUCUR_CLIEDataTextBox = new Telerik.Reporting.TextBox();
            this.textBox21 = new Telerik.Reporting.TextBox();
            this.panel2 = new Telerik.Reporting.Panel();
            this.doc_PrefDataTextBox = new Telerik.Reporting.TextBox();
            this.textBox1 = new Telerik.Reporting.TextBox();
            this.panel4 = new Telerik.Reporting.Panel();
            this.fECH_FACDataTextBox = new Telerik.Reporting.TextBox();
            this.htmlTextBox2 = new Telerik.Reporting.HtmlTextBox();
            this.panel3 = new Telerik.Reporting.Panel();
            this.wciudadDataTextBox = new Telerik.Reporting.TextBox();
            this.htmlTextBox1 = new Telerik.Reporting.HtmlTextBox();
            this.iNGRESOCaptionTextBox = new Telerik.Reporting.TextBox();
            this.nOMRECARGCaptionTextBox = new Telerik.Reporting.TextBox();
            this.vENTAPESCaptionTextBox = new Telerik.Reporting.TextBox();
            this.detail = new Telerik.Reporting.DetailSection();
            this.nOMRECARGDataTextBox = new Telerik.Reporting.TextBox();
            this.vENTAPESDataTextBox = new Telerik.Reporting.TextBox();
            this.textBox2 = new Telerik.Reporting.TextBox();
            this.pageFooterSection1 = new Telerik.Reporting.PageFooterSection();
            this.textBox11 = new Telerik.Reporting.TextBox();
            this.textBox10 = new Telerik.Reporting.TextBox();
            this.textBox13 = new Telerik.Reporting.TextBox();
            this.textBox12 = new Telerik.Reporting.TextBox();
            this.textBox15 = new Telerik.Reporting.TextBox();
            this.textBox14 = new Telerik.Reporting.TextBox();
            this.textBox16 = new Telerik.Reporting.TextBox();
            this.textBox17 = new Telerik.Reporting.TextBox();
            this.barcode1 = new Telerik.Reporting.Barcode();
            this.textBox24 = new Telerik.Reporting.TextBox();
            this.textBox33 = new Telerik.Reporting.TextBox();
            this.textBox3 = new Telerik.Reporting.TextBox();
            this.textBox4 = new Telerik.Reporting.TextBox();
            this.textBox5 = new Telerik.Reporting.TextBox();
            this.textBox6 = new Telerik.Reporting.TextBox();
            this.textBox34 = new Telerik.Reporting.TextBox();
            this.htmlTextBox3 = new Telerik.Reporting.HtmlTextBox();
            this.textBox7 = new Telerik.Reporting.TextBox();
            this.textBox22 = new Telerik.Reporting.TextBox();
            this.textBox19 = new Telerik.Reporting.TextBox();
            this.textBox25 = new Telerik.Reporting.TextBox();
            this.textBox27 = new Telerik.Reporting.TextBox();
            this.textBox28 = new Telerik.Reporting.TextBox();
            this.textBox26 = new Telerik.Reporting.TextBox();
            this.htmlTextBox4 = new Telerik.Reporting.HtmlTextBox();
            this.textBox18 = new Telerik.Reporting.TextBox();
            this.tERCERODataTextBox = new Telerik.Reporting.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // SqlReportes
            // 
            this.SqlReportes.ConnectionString = "ReportesCargo.Properties.Settings.FAMConnection";
            this.SqlReportes.Name = "SqlReportes";
            this.SqlReportes.Parameters.Add(new Telerik.Reporting.SqlDataSourceParameter("@Documento", System.Data.DbType.AnsiStringFixedLength, "= Parameters.Documento.Value"));
            this.SqlReportes.Parameters.Add(new Telerik.Reporting.SqlDataSourceParameter("@num_fac", System.Data.DbType.AnsiStringFixedLength, "= Parameters.NUM_FAC.Value"));
            this.SqlReportes.Parameters.Add(new Telerik.Reporting.SqlDataSourceParameter("@empresa", System.Data.DbType.AnsiString, "= Parameters.empresa.Value"));
            this.SqlReportes.Parameters.Add(new Telerik.Reporting.SqlDataSourceParameter("@usuario", System.Data.DbType.AnsiString, "= Parameters.usuario.Value"));
            this.SqlReportes.SelectCommand = "dbo.Sp_RepFacturaQR";
            this.SqlReportes.SelectCommandType = Telerik.Reporting.SqlDataSourceCommandType.StoredProcedure;
            // 
            // reportFooter
            // 
            this.reportFooter.Height = Telerik.Reporting.Drawing.Unit.Cm(0.132D);
            this.reportFooter.Name = "reportFooter";
            this.reportFooter.Style.Visible = true;
            // 
            // reportHeader
            // 
            this.reportHeader.Height = Telerik.Reporting.Drawing.Unit.Cm(4.318D);
            this.reportHeader.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.textBox8,
            this.textBox9,
            this.pictureBox1,
            this.panel1,
            this.textBox21,
            this.panel2,
            this.panel4,
            this.panel3,
            this.iNGRESOCaptionTextBox,
            this.nOMRECARGCaptionTextBox,
            this.vENTAPESCaptionTextBox});
            this.reportHeader.Name = "reportHeader";
            this.reportHeader.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            // 
            // textBox8
            // 
            this.textBox8.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.042D), Telerik.Reporting.Drawing.Unit.Inch(0.773D));
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.179D), Telerik.Reporting.Drawing.Unit.Inch(0.2D));
            this.textBox8.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox8.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center;
            this.textBox8.Value = "= Fields.compania";
            // 
            // textBox9
            // 
            this.textBox9.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.042D), Telerik.Reporting.Drawing.Unit.Inch(1D));
            this.textBox9.Name = "textBox9";
            this.textBox9.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.179D), Telerik.Reporting.Drawing.Unit.Inch(0.197D));
            this.textBox9.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(6D);
            this.textBox9.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center;
            this.textBox9.Value = "=\'NIT.\'+Fields.NIT";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.8D), Telerik.Reporting.Drawing.Unit.Inch(0D));
            this.pictureBox1.MimeType = "";
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7D), Telerik.Reporting.Drawing.Unit.Inch(0.7D));
            this.pictureBox1.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Stretch;
            this.pictureBox1.Value = "=\'http://gol.cargoamc.com/Images/Logos/\'+ Fields.logo";
            // 
            // panel1
            // 
            this.panel1.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.tER_DIRECCDataTextBox,
            this.tER_RAZONSDataTextBox,
            this.tERCERODataTextBox,
            this.sUCUR_CLIEDataTextBox});
            this.panel1.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.221D), Telerik.Reporting.Drawing.Unit.Inch(0.2D));
            this.panel1.Name = "panel1";
            this.panel1.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.834D), Telerik.Reporting.Drawing.Unit.Inch(1.072D));
            this.panel1.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid;
            // 
            // tER_DIRECCDataTextBox
            // 
            this.tER_DIRECCDataTextBox.CanGrow = true;
            this.tER_DIRECCDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.132D), Telerik.Reporting.Drawing.Unit.Cm(0.847D));
            this.tER_DIRECCDataTextBox.Name = "tER_DIRECCDataTextBox";
            this.tER_DIRECCDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(9.607D), Telerik.Reporting.Drawing.Unit.Cm(0.5D));
            this.tER_DIRECCDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.tER_DIRECCDataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.tER_DIRECCDataTextBox.StyleName = "Data";
            this.tER_DIRECCDataTextBox.Value = "= Fields.TER_DIRECC";
            // 
            // tER_RAZONSDataTextBox
            // 
            this.tER_RAZONSDataTextBox.CanGrow = true;
            this.tER_RAZONSDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.132D), Telerik.Reporting.Drawing.Unit.Cm(0.344D));
            this.tER_RAZONSDataTextBox.Name = "tER_RAZONSDataTextBox";
            this.tER_RAZONSDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(9.607D), Telerik.Reporting.Drawing.Unit.Cm(0.5D));
            this.tER_RAZONSDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.tER_RAZONSDataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.tER_RAZONSDataTextBox.StyleName = "Data";
            this.tER_RAZONSDataTextBox.Value = "= Fields.TER_RAZONS";
            // 
            // sUCUR_CLIEDataTextBox
            // 
            this.sUCUR_CLIEDataTextBox.CanGrow = true;
            this.sUCUR_CLIEDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.132D), Telerik.Reporting.Drawing.Unit.Cm(1.349D));
            this.sUCUR_CLIEDataTextBox.Name = "sUCUR_CLIEDataTextBox";
            this.sUCUR_CLIEDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(4.8D), Telerik.Reporting.Drawing.Unit.Cm(0.5D));
            this.sUCUR_CLIEDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.sUCUR_CLIEDataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.sUCUR_CLIEDataTextBox.StyleName = "Data";
            this.sUCUR_CLIEDataTextBox.Value = "= Fields.SUCUR_CLIE";
            // 
            // textBox21
            // 
            this.textBox21.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5D), Telerik.Reporting.Drawing.Unit.Inch(0D));
            this.textBox21.Name = "textBox21";
            this.textBox21.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.49D), Telerik.Reporting.Drawing.Unit.Inch(0.2D));
            this.textBox21.Style.Font.Bold = true;
            this.textBox21.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(9.5D);
            this.textBox21.Value = "FACTURA ELECTRONICA DE VENTA";
            // 
            // panel2
            // 
            this.panel2.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.doc_PrefDataTextBox,
            this.textBox1});
            this.panel2.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.081D), Telerik.Reporting.Drawing.Unit.Inch(0.287D));
            this.panel2.Name = "panel2";
            this.panel2.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.4D), Telerik.Reporting.Drawing.Unit.Inch(0.26D));
            this.panel2.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid;
            // 
            // doc_PrefDataTextBox
            // 
            this.doc_PrefDataTextBox.CanGrow = true;
            this.doc_PrefDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0D), Telerik.Reporting.Drawing.Unit.Cm(0D));
            this.doc_PrefDataTextBox.Name = "doc_PrefDataTextBox";
            this.doc_PrefDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(0.5D), Telerik.Reporting.Drawing.Unit.Cm(0.6D));
            this.doc_PrefDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.doc_PrefDataTextBox.StyleName = "Data";
            this.doc_PrefDataTextBox.Value = "= Fields.PREFIJO";
            // 
            // textBox1
            // 
            this.textBox1.CanGrow = true;
            this.textBox1.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.5D), Telerik.Reporting.Drawing.Unit.Cm(0D));
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.055D), Telerik.Reporting.Drawing.Unit.Cm(0.6D));
            this.textBox1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox1.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox1.StyleName = "Data";
            this.textBox1.Value = "= Trim(Fields.NUM_FAC)";
            // 
            // panel4
            // 
            this.panel4.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.fECH_FACDataTextBox,
            this.htmlTextBox2});
            this.panel4.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.081D), Telerik.Reporting.Drawing.Unit.Inch(0.912D));
            this.panel4.Name = "panel4";
            this.panel4.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.4D), Telerik.Reporting.Drawing.Unit.Inch(0.36D));
            this.panel4.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid;
            // 
            // fECH_FACDataTextBox
            // 
            this.fECH_FACDataTextBox.CanGrow = true;
            this.fECH_FACDataTextBox.Format = "{0:G}";
            this.fECH_FACDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0D), Telerik.Reporting.Drawing.Unit.Cm(0.435D));
            this.fECH_FACDataTextBox.Name = "fECH_FACDataTextBox";
            this.fECH_FACDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.555D), Telerik.Reporting.Drawing.Unit.Cm(0.319D));
            this.fECH_FACDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.fECH_FACDataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.fECH_FACDataTextBox.StyleName = "Data";
            this.fECH_FACDataTextBox.Value = "= Fields.FECH_FAC";
            // 
            // htmlTextBox2
            // 
            this.htmlTextBox2.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0D), Telerik.Reporting.Drawing.Unit.Inch(0.027D));
            this.htmlTextBox2.Name = "htmlTextBox2";
            this.htmlTextBox2.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.4D), Telerik.Reporting.Drawing.Unit.Inch(0.137D));
            this.htmlTextBox2.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(6D);
            this.htmlTextBox2.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center;
            this.htmlTextBox2.Value = "FECHA";
            // 
            // panel3
            // 
            this.panel3.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.wciudadDataTextBox,
            this.htmlTextBox1});
            this.panel3.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.081D), Telerik.Reporting.Drawing.Unit.Inch(0.61D));
            this.panel3.Name = "panel3";
            this.panel3.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.4D), Telerik.Reporting.Drawing.Unit.Inch(0.3D));
            this.panel3.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid;
            // 
            // wciudadDataTextBox
            // 
            this.wciudadDataTextBox.CanGrow = true;
            this.wciudadDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0D), Telerik.Reporting.Drawing.Unit.Cm(0.442D));
            this.wciudadDataTextBox.Name = "wciudadDataTextBox";
            this.wciudadDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.555D), Telerik.Reporting.Drawing.Unit.Cm(0.32D));
            this.wciudadDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.wciudadDataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.wciudadDataTextBox.StyleName = "Data";
            this.wciudadDataTextBox.Value = "= Fields.wciudad";
            // 
            // htmlTextBox1
            // 
            this.htmlTextBox1.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.002D), Telerik.Reporting.Drawing.Unit.Inch(0.037D));
            this.htmlTextBox1.Name = "htmlTextBox1";
            this.htmlTextBox1.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.398D), Telerik.Reporting.Drawing.Unit.Inch(0.137D));
            this.htmlTextBox1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(6D);
            this.htmlTextBox1.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center;
            this.htmlTextBox1.Value = "CIUDAD";
            // 
            // iNGRESOCaptionTextBox
            // 
            this.iNGRESOCaptionTextBox.CanGrow = true;
            this.iNGRESOCaptionTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.556D), Telerik.Reporting.Drawing.Unit.Cm(3.81D));
            this.iNGRESOCaptionTextBox.Name = "iNGRESOCaptionTextBox";
            this.iNGRESOCaptionTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(1.607D), Telerik.Reporting.Drawing.Unit.Cm(0.447D));
            this.iNGRESOCaptionTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.iNGRESOCaptionTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.iNGRESOCaptionTextBox.StyleName = "Caption";
            this.iNGRESOCaptionTextBox.Value = "Codigo";
            // 
            // nOMRECARGCaptionTextBox
            // 
            this.nOMRECARGCaptionTextBox.CanGrow = true;
            this.nOMRECARGCaptionTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(4.498D), Telerik.Reporting.Drawing.Unit.Cm(3.81D));
            this.nOMRECARGCaptionTextBox.Name = "nOMRECARGCaptionTextBox";
            this.nOMRECARGCaptionTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.887D), Telerik.Reporting.Drawing.Unit.Cm(0.447D));
            this.nOMRECARGCaptionTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.nOMRECARGCaptionTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.nOMRECARGCaptionTextBox.StyleName = "Caption";
            this.nOMRECARGCaptionTextBox.Value = "Descipcion";
            // 
            // vENTAPESCaptionTextBox
            // 
            this.vENTAPESCaptionTextBox.CanGrow = true;
            this.vENTAPESCaptionTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(11.938D), Telerik.Reporting.Drawing.Unit.Cm(3.81D));
            this.vENTAPESCaptionTextBox.Name = "vENTAPESCaptionTextBox";
            this.vENTAPESCaptionTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(7.039D), Telerik.Reporting.Drawing.Unit.Cm(0.447D));
            this.vENTAPESCaptionTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.vENTAPESCaptionTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.vENTAPESCaptionTextBox.StyleName = "Caption";
            this.vENTAPESCaptionTextBox.Value = resources.GetString("vENTAPESCaptionTextBox.Value");
            // 
            // detail
            // 
            this.detail.Height = Telerik.Reporting.Drawing.Unit.Cm(0.772D);
            this.detail.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.nOMRECARGDataTextBox,
            this.vENTAPESDataTextBox,
            this.textBox2});
            this.detail.Name = "detail";
            this.detail.Style.Visible = true;
            // 
            // nOMRECARGDataTextBox
            // 
            this.nOMRECARGDataTextBox.CanGrow = true;
            this.nOMRECARGDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(4.064D), Telerik.Reporting.Drawing.Unit.Cm(0D));
            this.nOMRECARGDataTextBox.Name = "nOMRECARGDataTextBox";
            this.nOMRECARGDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(8.6D), Telerik.Reporting.Drawing.Unit.Cm(0.418D));
            this.nOMRECARGDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.nOMRECARGDataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.nOMRECARGDataTextBox.StyleName = "Data";
            this.nOMRECARGDataTextBox.Value = "= ToUpper(Fields.NOMRECARG)";
            // 
            // vENTAPESDataTextBox
            // 
            this.vENTAPESDataTextBox.CanGrow = true;
            this.vENTAPESDataTextBox.Format = "{0:N2}";
            this.vENTAPESDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(15.494D), Telerik.Reporting.Drawing.Unit.Cm(0D));
            this.vENTAPESDataTextBox.Name = "vENTAPESDataTextBox";
            this.vENTAPESDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.3D), Telerik.Reporting.Drawing.Unit.Cm(0.418D));
            this.vENTAPESDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.vENTAPESDataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.vENTAPESDataTextBox.StyleName = "Data";
            this.vENTAPESDataTextBox.Value = "= IIf(Substr(Fields.DOCUMENTO,0,1)=\"D\",Fields.VENTAPES,Fields.VENTAPES)";
            // 
            // textBox2
            // 
            this.textBox2.CanGrow = true;
            this.textBox2.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.254D), Telerik.Reporting.Drawing.Unit.Cm(0D));
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.4D), Telerik.Reporting.Drawing.Unit.Cm(0.5D));
            this.textBox2.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7D);
            this.textBox2.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox2.StyleName = "Data";
            this.textBox2.Value = "= Fields.Recargo";
            // 
            // pageFooterSection1
            // 
            this.pageFooterSection1.Height = Telerik.Reporting.Drawing.Unit.Cm(9.7D);
            this.pageFooterSection1.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.textBox11,
            this.textBox10,
            this.textBox13,
            this.textBox12,
            this.textBox15,
            this.textBox14,
            this.textBox16,
            this.textBox17,
            this.barcode1,
            this.textBox24,
            this.textBox33,
            this.textBox3,
            this.textBox4,
            this.textBox5,
            this.textBox6,
            this.textBox34,
            this.htmlTextBox3,
            this.textBox7,
            this.textBox22,
            this.textBox19,
            this.textBox25,
            this.textBox27,
            this.textBox28,
            this.textBox26,
            this.htmlTextBox4,
            this.textBox18});
            this.pageFooterSection1.Name = "pageFooterSection1";
            // 
            // textBox11
            // 
            this.textBox11.CanGrow = true;
            this.textBox11.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(12.7D), Telerik.Reporting.Drawing.Unit.Cm(0.3D));
            this.textBox11.Name = "textBox11";
            this.textBox11.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.067D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox11.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox11.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox11.StyleName = "Caption";
            this.textBox11.Value = "= \"Sub-total \" + IIf(Substr(Fields.DOCUMENTO,0,1)=\"D\",\"USD\",\"\") + IIf(Trim(Parame" +
    "ters.empresa.Value)=\"INV\" AND Substr(Fields.DOCUMENTO,0,1) <> \"D\",\"COP$\",\"\")\r\n\r\n" +
    "";
            // 
            // textBox10
            // 
            this.textBox10.CanGrow = true;
            this.textBox10.Format = "{0:N2}";
            this.textBox10.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(15.513D), Telerik.Reporting.Drawing.Unit.Cm(0.3D));
            this.textBox10.Name = "textBox10";
            this.textBox10.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.087D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox10.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox10.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.textBox10.StyleName = "Data";
            this.textBox10.Value = "= IIf(Substr(Fields.DOCUMENTO,0,1)=\"D\", Fields.TOT_DEMOR + Fields.TOT_lavado + Fi" +
    "elds.TOT_REPAR , Fields.TOT_DEMOR + Fields.TOT_lavado + Fields.TOT_REPAR)";
            // 
            // textBox13
            // 
            this.textBox13.CanGrow = true;
            this.textBox13.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(12.7D), Telerik.Reporting.Drawing.Unit.Cm(0.793D));
            this.textBox13.Name = "textBox13";
            this.textBox13.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.067D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox13.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox13.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox13.StyleName = "Caption";
            this.textBox13.Value = "= \"IVA \" + IIf(Substr(Fields.DOCUMENTO,0,1)=\"D\",\"USD\",\"\") +  IIf(Trim(Parameters." +
    "empresa.Value)=\"INV\" AND Substr(Fields.DOCUMENTO,0,1) <> \"D\",\"COP$\",\"\")";
            // 
            // textBox12
            // 
            this.textBox12.CanGrow = true;
            this.textBox12.Format = "{0:N2}";
            this.textBox12.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(15.513D), Telerik.Reporting.Drawing.Unit.Cm(0.793D));
            this.textBox12.Name = "textBox12";
            this.textBox12.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.087D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox12.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox12.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.textBox12.StyleName = "Data";
            this.textBox12.Value = "= Fields.VAL_IVA";
            // 
            // textBox15
            // 
            this.textBox15.CanGrow = true;
            this.textBox15.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(12.7D), Telerik.Reporting.Drawing.Unit.Cm(1.295D));
            this.textBox15.Name = "textBox15";
            this.textBox15.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.067D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox15.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox15.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox15.StyleName = "Caption";
            this.textBox15.Value = "= \"Anticipo\" + IIf(Substr(Fields.DOCUMENTO,0,1)=\"D\",\"USD\",\"\") + IIf(Trim(Paramete" +
    "rs.empresa.Value)=\"INV\" AND Substr(Fields.DOCUMENTO,0,1) <> \"D\",\"COP$\",\"\")";
            // 
            // textBox14
            // 
            this.textBox14.CanGrow = true;
            this.textBox14.Format = "{0:N2}";
            this.textBox14.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(15.513D), Telerik.Reporting.Drawing.Unit.Cm(1.295D));
            this.textBox14.Name = "textBox14";
            this.textBox14.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.087D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox14.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox14.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.textBox14.StyleName = "Data";
            this.textBox14.Value = "= IIf(Fields.TOT_DEPOS > 0 , Fields.TOT_DEMOR + Fields.TOT_lavado + Fields.TOT_RE" +
    "PAR + Fields.VAL_IVA, 0)";
            // 
            // textBox16
            // 
            this.textBox16.CanGrow = true;
            this.textBox16.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.106D), Telerik.Reporting.Drawing.Unit.Cm(0.3D));
            this.textBox16.Name = "textBox16";
            this.textBox16.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(11.5D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox16.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox16.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox16.StyleName = "Caption";
            this.textBox16.Value = "= Fields.OBSERVACIO";
            // 
            // textBox17
            // 
            this.textBox17.CanGrow = true;
            this.textBox17.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.106D), Telerik.Reporting.Drawing.Unit.Cm(1.128D));
            this.textBox17.Name = "textBox17";
            this.textBox17.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(10.2D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox17.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(6D);
            this.textBox17.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox17.Style.Visible = false;
            this.textBox17.StyleName = "Caption";
            this.textBox17.Value = "= \"PRACTICAR RETENCION EN LA FUENTE POR SERVICIOS DEL 4% SOBRE LOS INGRESOS PROPI" +
    "OS\"";
            // 
            // barcode1
            // 
            qrCodeEncoder1.ECI = Telerik.Reporting.Barcodes.QRCode.ECIMode.ISO8859_1;
            qrCodeEncoder1.FNC1 = Telerik.Reporting.Barcodes.QRCode.FNC1Mode.FirstPosition;
            this.barcode1.Encoder = qrCodeEncoder1;
            this.barcode1.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.079D), Telerik.Reporting.Drawing.Unit.Inch(1.344D));
            this.barcode1.Module = Telerik.Reporting.Drawing.Unit.Inch(0D);
            this.barcode1.Name = "barcode1";
            this.barcode1.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Pixel(155.62D), Telerik.Reporting.Drawing.Unit.Pixel(124.8D));
            this.barcode1.Stretch = true;
            this.barcode1.TocText = "";
            this.barcode1.Value = "=Fields.QR";
            // 
            // textBox24
            // 
            this.textBox24.CanGrow = true;
            this.textBox24.Format = "{0}";
            this.textBox24.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(4.572D), Telerik.Reporting.Drawing.Unit.Cm(5.7D));
            this.textBox24.Name = "textBox24";
            this.textBox24.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(7.62D), Telerik.Reporting.Drawing.Unit.Cm(1.547D));
            this.textBox24.Style.Font.Name = "Arial";
            this.textBox24.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.3D);
            this.textBox24.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Justify;
            this.textBox24.StyleName = "Caption";
            this.textBox24.Value = resources.GetString("textBox24.Value");
            // 
            // textBox33
            // 
            this.textBox33.CanGrow = true;
            this.textBox33.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.201D), Telerik.Reporting.Drawing.Unit.Cm(7.732D));
            this.textBox33.Name = "textBox33";
            this.textBox33.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(11.991D), Telerik.Reporting.Drawing.Unit.Cm(0.5D));
            this.textBox33.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(5D);
            this.textBox33.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox33.StyleName = "Data";
            this.textBox33.Value = "=\"CUFE:\" + Fields.CCUFE";
            // 
            // textBox3
            // 
            this.textBox3.CanGrow = true;
            this.textBox3.Format = "{0}";
            this.textBox3.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.106D), Telerik.Reporting.Drawing.Unit.Cm(2.032D));
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(10.8D), Telerik.Reporting.Drawing.Unit.Cm(1.2D));
            this.textBox3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(6D);
            this.textBox3.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox3.StyleName = "Caption";
            this.textBox3.Value = resources.GetString("textBox3.Value");
            // 
            // textBox4
            // 
            this.textBox4.CanGrow = true;
            this.textBox4.Format = "{0}";
            this.textBox4.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(4.572D), Telerik.Reporting.Drawing.Unit.Cm(3.94D));
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(14.37D), Telerik.Reporting.Drawing.Unit.Cm(1.547D));
            this.textBox4.Style.Font.Name = "Arial";
            this.textBox4.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.3D);
            this.textBox4.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Justify;
            this.textBox4.StyleName = "Caption";
            this.textBox4.Value = resources.GetString("textBox4.Value");
            // 
            // textBox5
            // 
            this.textBox5.CanGrow = true;
            this.textBox5.Format = "{0}";
            this.textBox5.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(12.373D), Telerik.Reporting.Drawing.Unit.Cm(5.7D));
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(6.604D), Telerik.Reporting.Drawing.Unit.Cm(1.547D));
            this.textBox5.Style.Font.Name = "Arial";
            this.textBox5.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(6.3D);
            this.textBox5.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox5.StyleName = "Caption";
            this.textBox5.Value = resources.GetString("textBox5.Value");
            // 
            // textBox6
            // 
            this.textBox6.CanGrow = true;
            this.textBox6.Format = "{0}";
            this.textBox6.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(4.572D), Telerik.Reporting.Drawing.Unit.Cm(3.414D));
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(8.092D), Telerik.Reporting.Drawing.Unit.Cm(0.522D));
            this.textBox6.Style.Font.Bold = true;
            this.textBox6.Style.Font.Name = "Arial";
            this.textBox6.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.3D);
            this.textBox6.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox6.StyleName = "Caption";
            this.textBox6.Value = "= IIf(Trim(Parameters.empresa.Value)=\"INV\",\"Information for payments from the out" +
    "side in american dollars\",\"\")";
            // 
            // textBox34
            // 
            this.textBox34.CanGrow = true;
            this.textBox34.Format = "{0:G}";
            this.textBox34.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.201D), Telerik.Reporting.Drawing.Unit.Cm(7.248D));
            this.textBox34.Name = "textBox34";
            this.textBox34.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.556D), Telerik.Reporting.Drawing.Unit.Cm(0.444D));
            this.textBox34.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox34.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox34.StyleName = "Data";
            this.textBox34.Value = "= Fields.DFECRECCTE";
            // 
            // htmlTextBox3
            // 
            this.htmlTextBox3.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.2D), Telerik.Reporting.Drawing.Unit.Inch(2.679D));
            this.htmlTextBox3.Name = "htmlTextBox3";
            this.htmlTextBox3.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1D), Telerik.Reporting.Drawing.Unit.Inch(0.175D));
            this.htmlTextBox3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(6D);
            this.htmlTextBox3.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center;
            this.htmlTextBox3.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle;
            this.htmlTextBox3.Value = "FECHA VALIDACION";
            // 
            // textBox7
            // 
            this.textBox7.CanGrow = true;
            this.textBox7.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(0.201D), Telerik.Reporting.Drawing.Unit.Cm(8.24D));
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(18.776D), Telerik.Reporting.Drawing.Unit.Cm(0.5D));
            this.textBox7.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(6D);
            this.textBox7.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox7.StyleName = "Data";
            this.textBox7.Value = "=\"Firma Digital:\" + Trim(Fields.FIRMA_FAC)";
            // 
            // textBox22
            // 
            this.textBox22.CanGrow = true;
            this.textBox22.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(12.7D), Telerik.Reporting.Drawing.Unit.Cm(1.723D));
            this.textBox22.Name = "textBox22";
            this.textBox22.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(2.067D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox22.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox22.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox22.StyleName = "Caption";
            this.textBox22.Value = "= \"Total \" + IIf(Substr(Fields.DOCUMENTO,0,1)=\"D\",\"USD\",\"\") + IIf(Trim(Parameters" +
    ".empresa.Value)=\"INV\" AND Substr(Fields.DOCUMENTO,0,1) <> \"D\",\"COP$\",\"\")";
            // 
            // textBox19
            // 
            this.textBox19.CanGrow = true;
            this.textBox19.Format = "{0:N2}";
            this.textBox19.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(15.513D), Telerik.Reporting.Drawing.Unit.Cm(1.723D));
            this.textBox19.Name = "textBox19";
            this.textBox19.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.087D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox19.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox19.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
            this.textBox19.StyleName = "Data";
            this.textBox19.Value = "= IIf(Fields.TOT_DEPOS > 0, 0, Fields.TOT_DEMOR + Fields.TOT_lavado + Fields.TOT_" +
    "REPAR + Fields.VAL_IVA)\r\n\r\n";
            // 
            // textBox25
            // 
            this.textBox25.CanGrow = true;
            this.textBox25.Format = "{0:G}";
            this.textBox25.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(4.572D), Telerik.Reporting.Drawing.Unit.Cm(7.258D));
            this.textBox25.Name = "textBox25";
            this.textBox25.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(7.62D), Telerik.Reporting.Drawing.Unit.Cm(0.444D));
            this.textBox25.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.3D);
            this.textBox25.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox25.StyleName = "Data";
            this.textBox25.Value = "= \"Fabricante:\" + Fields.compania + \" Nit:\" + Fields.NIT + \" Nombre software: GOL" +
    "-TEAM\" ";
            // 
            // textBox27
            // 
            this.textBox27.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.628D), Telerik.Reporting.Drawing.Unit.Inch(0.944D));
            this.textBox27.Name = "textBox27";
            this.textBox27.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.186D), Telerik.Reporting.Drawing.Unit.Inch(0.2D));
            this.textBox27.Style.Font.Bold = false;
            this.textBox27.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox27.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox27.Value = "Fecha Limite de Pago";
            // 
            // textBox28
            // 
            this.textBox28.Format = "{0:MMM-dd-yyyy}";
            this.textBox28.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(14.768D), Telerik.Reporting.Drawing.Unit.Cm(2.398D));
            this.textBox28.Name = "textBox28";
            this.textBox28.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.81D), Telerik.Reporting.Drawing.Unit.Cm(0.508D));
            this.textBox28.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox28.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox28.Value = "=IIf(Fields.RECARGO IN (\"LAV\",\"TRS\",\"REP\",\"TAL\"), AddDays(FECH_FAC,3),Fields.venc" +
    "imnto) ";
            // 
            // textBox26
            // 
            this.textBox26.CanGrow = true;
            this.textBox26.Format = "{0:G}";
            this.textBox26.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(14.768D), Telerik.Reporting.Drawing.Unit.Cm(2.935D));
            this.textBox26.Name = "textBox26";
            this.textBox26.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(3.81D), Telerik.Reporting.Drawing.Unit.Cm(0.319D));
            this.textBox26.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.textBox26.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox26.StyleName = "Data";
            this.textBox26.Value = "=IIF(Fields.tipo_pago=0,\"CONTADO\",\"CREDITO \" + IIf(Fields.RECARGO IN (\"LAV\",\"TRS\"" +
    ",\"REP\",\"TAL\"),\"3 dias\", Trim(CStr(Fields.tipo_pago)) ))";
            // 
            // htmlTextBox4
            // 
            this.htmlTextBox4.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.628D), Telerik.Reporting.Drawing.Unit.Inch(1.144D));
            this.htmlTextBox4.Name = "htmlTextBox4";
            this.htmlTextBox4.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.186D), Telerik.Reporting.Drawing.Unit.Inch(0.137D));
            this.htmlTextBox4.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.htmlTextBox4.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center;
            this.htmlTextBox4.Value = "FORMA DE PAGO";
            // 
            // textBox18
            // 
            this.textBox18.CanGrow = true;
            this.textBox18.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(12.373D), Telerik.Reporting.Drawing.Unit.Cm(7.478D));
            this.textBox18.Name = "textBox18";
            this.textBox18.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(6.551D), Telerik.Reporting.Drawing.Unit.Cm(0.428D));
            this.textBox18.Style.Font.Bold = true;
            this.textBox18.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(6D);
            this.textBox18.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox18.Style.Visible = true;
            this.textBox18.StyleName = "Caption";
            this.textBox18.Value = "= IIf(Fields.RECARGO IN (\"LAV\",\"TRS\",\"REP\",\"TAL\"), \"PAGUE AQUÍ SU FACTURA: http:/" +
    "/pagoscosco.cydecolombia.com/\",\"\")";
            // 
            // tERCERODataTextBox
            // 
            this.tERCERODataTextBox.CanGrow = true;
            this.tERCERODataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Cm(4.26D), Telerik.Reporting.Drawing.Unit.Cm(2.222D));
            this.tERCERODataTextBox.Name = "tERCERODataTextBox";
            this.tERCERODataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Cm(4.544D), Telerik.Reporting.Drawing.Unit.Cm(0.5D));
            this.tERCERODataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8D);
            this.tERCERODataTextBox.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.tERCERODataTextBox.StyleName = "Data";
            this.tERCERODataTextBox.Value = "= \"NIT. \" + Fields.TERCERO";
            // 
            // Rp_Factura2
            // 
            this.DataSource = this.SqlReportes;
            this.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.reportFooter,
            this.reportHeader,
            this.detail,
            this.pageFooterSection1});
            this.Name = "Rp_Factura";
            this.PageSettings.Margins = new Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Mm(10D), Telerik.Reporting.Drawing.Unit.Mm(10D), Telerik.Reporting.Drawing.Unit.Mm(10D), Telerik.Reporting.Drawing.Unit.Mm(10D));
            this.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Letter;
            reportParameter1.Name = "Documento";
            reportParameter1.Text = "Documento";
            reportParameter1.Visible = true;
            reportParameter2.Name = "empresa";
            reportParameter2.Text = "empresa";
            reportParameter2.Value = "";
            reportParameter2.Visible = true;
            reportParameter3.Name = "NUM_FAC";
            reportParameter3.Text = "NUM_FAC";
            reportParameter3.Visible = true;
            reportParameter4.Name = "usuario";
            reportParameter4.Text = "usuario";
            reportParameter4.Visible = true;
            this.ReportParameters.Add(reportParameter1);
            this.ReportParameters.Add(reportParameter2);
            this.ReportParameters.Add(reportParameter3);
            this.ReportParameters.Add(reportParameter4);
            this.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right;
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
            this.Width = Telerik.Reporting.Drawing.Unit.Cm(19.565D);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }
        #endregion
        private Telerik.Reporting.ReportFooterSection reportFooter;
        private Telerik.Reporting.ReportHeaderSection reportHeader;
        private Telerik.Reporting.DetailSection detail;
        private Telerik.Reporting.TextBox textBox8;
        private Telerik.Reporting.TextBox textBox9;
        private Telerik.Reporting.PictureBox pictureBox1;
        private Telerik.Reporting.Panel panel1;
        private Telerik.Reporting.TextBox tER_DIRECCDataTextBox;
        private Telerik.Reporting.TextBox tER_RAZONSDataTextBox;
        private Telerik.Reporting.TextBox sUCUR_CLIEDataTextBox;
        private Telerik.Reporting.TextBox textBox21;
        private Telerik.Reporting.Panel panel2;
        private Telerik.Reporting.TextBox doc_PrefDataTextBox;
        private Telerik.Reporting.TextBox textBox1;
        private Telerik.Reporting.Panel panel4;
        private Telerik.Reporting.TextBox fECH_FACDataTextBox;
        private Telerik.Reporting.HtmlTextBox htmlTextBox2;
        private Telerik.Reporting.Panel panel3;
        private Telerik.Reporting.TextBox wciudadDataTextBox;
        private Telerik.Reporting.HtmlTextBox htmlTextBox1;
        private Telerik.Reporting.TextBox iNGRESOCaptionTextBox;
        private Telerik.Reporting.TextBox nOMRECARGCaptionTextBox;
        private Telerik.Reporting.TextBox vENTAPESCaptionTextBox;
        private Telerik.Reporting.TextBox nOMRECARGDataTextBox;
        private Telerik.Reporting.TextBox vENTAPESDataTextBox;
        private Telerik.Reporting.TextBox textBox2;
        private Telerik.Reporting.PageFooterSection pageFooterSection1;
        private Telerik.Reporting.TextBox textBox11;
        private Telerik.Reporting.TextBox textBox10;
        private Telerik.Reporting.TextBox textBox13;
        private Telerik.Reporting.TextBox textBox12;
        private Telerik.Reporting.TextBox textBox15;
        private Telerik.Reporting.TextBox textBox14;
        private Telerik.Reporting.TextBox textBox16;
        private Telerik.Reporting.TextBox textBox17;
        private Telerik.Reporting.Barcode barcode1;
        private Telerik.Reporting.TextBox textBox24;
        private Telerik.Reporting.TextBox textBox33;
        private Telerik.Reporting.TextBox textBox3;
        private Telerik.Reporting.TextBox textBox4;
        private Telerik.Reporting.TextBox textBox5;
        private Telerik.Reporting.TextBox textBox6;
        private Telerik.Reporting.TextBox textBox34;
        private Telerik.Reporting.HtmlTextBox htmlTextBox3;
        private Telerik.Reporting.TextBox textBox7;
        private Telerik.Reporting.TextBox textBox22;
        private Telerik.Reporting.TextBox textBox19;
        private Telerik.Reporting.TextBox textBox25;
        private Telerik.Reporting.TextBox textBox27;
        private Telerik.Reporting.TextBox textBox28;
        private Telerik.Reporting.TextBox textBox26;
        private Telerik.Reporting.HtmlTextBox htmlTextBox4;
        private Telerik.Reporting.SqlDataSource SqlReportes;
        private Telerik.Reporting.TextBox textBox18;
        private Telerik.Reporting.TextBox tERCERODataTextBox;
    }
}