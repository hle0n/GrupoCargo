<%@ Page Title="" Language="C#" MasterPageFile="~/SiteMaxWidth.Master" AutoEventWireup="true" CodeBehind="frm_actuaizarTarifa.aspx.cs" Inherits="GrupoCargo.ModLogi.frm_actuaizarTarifa" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/5.3.3/css/bootstrap.min.css" rel="stylesheet">

    <asp:Panel ID="Panel3" runat="server" Height="35px" BackColor="#006699" HorizontalAlign="Center">
        <asp:Label ID="lblTitulo" runat="server" Text=" ACTUALIZAR TARIFA" ForeColor="White" Font-Bold="true" Font-Size="18px"></asp:Label>
    </asp:Panel>
    <div class="container">
    <div class="row">
        <div class="col-md-3" runat="server">
            <asp:Label ID="label3" runat="server" Text="Tipo de Tarifa"></asp:Label>
            <asp:DropDownList ID="drpModalidad" runat="server" CssClass="form-control">
                <asp:ListItem Value="">...</asp:ListItem>
                <asp:ListItem Value="AIR">AEREO</asp:ListItem>
                <asp:ListItem Value="FCL">FCL</asp:ListItem>
                <asp:ListItem Value="LCL">LCL</asp:ListItem>
                <asp:ListItem Value="ADI">CARGOS ADICIONALES</asp:ListItem>
                <asp:ListItem Value="TER">TERRESTRE</asp:ListItem>
                <asp:ListItem Value="ADU">ADUANA</asp:ListItem>
                <asp:ListItem Value="SEG">SEGURO</asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-3" runat="server">
            <asp:Label ID="label1" runat="server" Text="Codigo de Tarifa"></asp:Label>
            <asp:TextBox ID="txtNumero" runat="server" CssClass="form-control">
            </asp:TextBox>
        </div>
        <div class="col-md-3" runat="server">
            <asp:Label ID="label4" runat="server" Text="Grupo de Tarifas"></asp:Label>
            <asp:TextBox ID="txtGrupo" runat="server" CssClass="form-control">
            </asp:TextBox>
        </div>
        <div class="col-md-3">
            <asp:Panel ID="Panel1" runat="server" Height="26px"></asp:Panel>
            <asp:Button ID="BtnBuscar" runat="server" CssClass="btn btn-info" Text="Buscar Tarifas..." OnClick="BtnBuscar_Click" Width="260px"/>
        </div>
        <div class="col-md-3">
            <asp:Panel ID="Panel2" runat="server" Height="26px"></asp:Panel>
            <asp:Button ID="btnEliminar" runat="server" CssClass="btn btn-info" Text="Eliminar LOTE" OnClick="btnEliminar_Click" Width="260px"/>
        </div>
    </div>
    </div>
    <asp:Panel ID="Panel4" runat="server" Height="35px" >
    </asp:Panel>
    <div>
       <asp:GridView ID="GridFCL" runat="server" CssClass="table" CellPadding="4" DataKeyNames="CODIGO_CT" OnRowCommand="GridFCL_RowCommand"
            AutoGenerateColumns="False" GridLines="Horizontal" BackColor="White" BorderColor="#336666" BorderStyle="Double" Visible="false">
            <Columns>
                <asp:ButtonField CommandName="Eliminar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/ball_redS.gif"></asp:ButtonField>
                <asp:ButtonField CommandName="Actualizar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/DISK04.ICO"></asp:ButtonField>
                <asp:TemplateField HeaderText="Grupo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCodigo" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control"  Font-Size="8pt" ReadOnly="true" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCodigoCT" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control"  Font-Size="8pt" ReadOnly="true" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nombre" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtNombre" Text='<%# Eval("NOMBRE")%>' CssClass="form-control"  Font-Size="8pt"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtMoneda" Text='<%# Eval("MONEDA")%>' Width="70px" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR20" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCNTR20" Text='<%# Eval("CNTR20")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR40" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCNTR40" Text='<%# Eval("CNTR40")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR45" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCNTR45" Text='<%# Eval("CNTR45")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR40HC" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCNTR40H" Text='<%# Eval("CNTR40H")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>

               <asp:TemplateField HeaderText="Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtDIASTRA" Text='<%# Eval("DIASTRA")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Validez Hasta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtF_VALIDA" Text='<%# Eval("F_VALIDA")%>' Format="MMM-dd-yyyy" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalFecha" runat="server" TargetControlID="txtF_VALIDA" Format="MMM-dd-yyyy"></ajaxToolkit:CalendarExtender>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Notas Usuario" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtOBSERVA" Text='<%# Eval("OBSERVA")%>' CssClass="form-control"  Font-Size="8pt"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCOMENTARIO" Text='<%# Eval("COMENTARIO")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
    </asp:GridView>
    </div>

    <div>
       <asp:GridView ID="GridLCL" runat="server" CssClass="table" CellPadding="4" DataKeyNames="CODIGO_CT" OnRowCommand="GridLCL_RowCommand"
            AutoGenerateColumns="False" GridLines="Horizontal" BackColor="White" BorderColor="#336666" BorderStyle="Double" Visible="false">
            <Columns>
                <asp:ButtonField CommandName="Eliminar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/ball_redS.gif"></asp:ButtonField>
                <asp:ButtonField CommandName="Actualizar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/DISK04.ICO"></asp:ButtonField>
                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCodigo" Text='<%# Eval("CODIGO_CT")%>' Width="80px" CssClass="form-control"  Font-Size="8pt" ReadOnly="true" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nombre" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtNombre" Text='<%# Eval("NOMBRE")%>' CssClass="form-control"  Font-Size="8pt"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtMoneda" Text='<%# Eval("MONEDA")%>' Width="80px" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="CNTR20" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtW5_TON8" Text='<%# Eval("W5_TON8")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR40" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtW6_TON14" Text='<%# Eval("W6_TON14")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR45" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtWT_MAYOR_14" Text='<%# Eval("WT_MAYOR_14")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR40HC" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtMINIMA" Text='<%# Eval("MINIMA")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>

               <asp:TemplateField HeaderText="Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtDIASTRA" Text='<%# Eval("DIASTRA")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Validez Hasta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtF_VALIDA" Text='<%# Eval("F_VALIDA")%>' Format="MMM-dd-yyyy" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalFecha" runat="server" TargetControlID="txtF_VALIDA" Format="MMM-dd-yyyy"></ajaxToolkit:CalendarExtender>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Notas Usuario" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtOBSERVA" Text='<%# Eval("OBSERVA")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCOMENTARIOS" Text='<%# Eval("COMENTARIOS")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
    </asp:GridView>
    </div>

    <div>
       <asp:GridView ID="GridAIR" runat="server" CssClass="table" CellPadding="4" DataKeyNames="CODIGO_CT" OnRowCommand="GridAIR_RowCommand"
            AutoGenerateColumns="False" GridLines="Horizontal" BackColor="White" BorderColor="#336666" BorderStyle="Double" Visible="false">
            <Columns>
                <asp:ButtonField CommandName="Eliminar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/ball_redS.gif"  ></asp:ButtonField>
                <asp:ButtonField CommandName="Actualizar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/DISK04.ICO"></asp:ButtonField>
                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCodigo" Text='<%# Eval("CODIGO_CT")%>' Width="80px" CssClass="form-control"  Font-Size="8pt" ReadOnly="true" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nombre" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtNombre" Text='<%# Eval("NOMBRE")%>' CssClass="form-control"  Font-Size="8pt"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtMoneda" Text='<%# Eval("MONEDA")%>' Width="80px" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR45" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtKG45" Text='<%# Eval("KG45")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR20" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtKG100" Text='<%# Eval("KG100")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR45" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtKG300" Text='<%# Eval("KG300")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR45" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtKG500" Text='<%# Eval("KG500")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CNTR40" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtKG1000" Text='<%# Eval("KG1000")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="CNTR40HC" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtMINIMA" Text='<%# Eval("MINIMA")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>

               <asp:TemplateField HeaderText="Transito" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtDIASTRA" Text='<%# Eval("DIASTRA")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Validez Hasta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtF_VALIDA" Text='<%# Eval("F_VALIDA")%>' Format="MMM-dd-yyyy" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalFechaAE" runat="server" TargetControlID="txtF_VALIDA" Format="MMM-dd-yyyy"></ajaxToolkit:CalendarExtender>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Notas Usuario" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtOBSERVA" Text='<%# Eval("OBSERVA")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCOMENTARIO" Text='<%# Eval("COMENTARIO")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div>
       <asp:GridView ID="GridTT" runat="server" CssClass="table" CellPadding="4" DataKeyNames="CODIGO_CT" OnRowCommand="GridTT_RowCommand"
            AutoGenerateColumns="False" GridLines="Horizontal" BackColor="White" BorderColor="#336666" BorderStyle="Double" Visible="false">
            <Columns>
                <asp:ButtonField CommandName="Eliminar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/ball_redS.gif"  ></asp:ButtonField>
                <asp:ButtonField CommandName="Actualizar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/DISK04.ICO"></asp:ButtonField>
                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtNUMERO_CT" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control"  Font-Size="8pt" ReadOnly="true" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Carrier" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCARRIER" Text='<%# Eval("CARRIER")%>' CssClass="form-control"  Font-Size="8pt"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Origen" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtORIGEN" Text='<%# Eval("ORIGEN")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Destino" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtDESTINO" Text='<%# Eval("DESTINO")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tipo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtTIPO" Text='<%# Eval("TIPO")%>' Width="70px" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Peso Hasta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtPESO_HAST" Text='<%# Eval("PESO_HAST")%>' Width="80px" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tamaño" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtTAMANO" Text='<%# Eval("TAMANO")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Modalidad" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtMODO" Text='<%# Eval("MODO")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtMONEDA" Text='<%# Eval("MONEDA")%>' Width="70px" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tarifa" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtTARIFA" Text='<%# Eval("TARIFA")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalFecha" runat="server" TargetControlID="txtF_VALIDA" Format="MMM-dd-yyyy"></ajaxToolkit:CalendarExtender>
                    </ItemTemplate>
                </asp:TemplateField>
  
                <asp:TemplateField HeaderText="Validez Hasta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtF_VALIDA" Text='<%# Eval("F_VALIDA")%>' Format="MMM-dd-yyyy" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div>
       <asp:GridView ID="GridADI" runat="server" CssClass="table" CellPadding="4" DataKeyNames="CODIGO_CT" OnRowCommand="GridADI_RowCommand"
            AutoGenerateColumns="False" GridLines="Horizontal" BackColor="White" BorderColor="#336666" BorderStyle="Double" Visible="false">
            <Columns>
                <asp:ButtonField CommandName="Eliminar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/ball_redS.gif"></asp:ButtonField>
                <asp:ButtonField CommandName="Actualizar" ButtonType="Image" HeaderStyle-BackColor="#005177" ImageUrl="~/Images/DISK04.ICO"></asp:ButtonField>
                <asp:TemplateField HeaderText="Grupo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCodigo" Text='<%# Eval("NUMERO_CT")%>' CssClass="form-control"  Font-Size="8pt" ReadOnly="true" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Codigo" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCodigoCT" Text='<%# Eval("CODIGO_CT")%>' CssClass="form-control"  Font-Size="8pt" ReadOnly="true" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nombre" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtNombre" Text='<%# Eval("NOMBRE")%>' CssClass="form-control"  Font-Size="8pt"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Moneda" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtMoneda" Text='<%# Eval("MONEDA")%>' Width="70px" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Valor" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtVALOR" Text='<%# Eval("VALOR")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Validez Hasta" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtF_VALIDA" Text='<%# Eval("F_VALIDA")%>' Format="MMM-dd-yyyy" CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalFecha" runat="server" TargetControlID="txtF_VALIDA" Format="MMM-dd-yyyy"></ajaxToolkit:CalendarExtender>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Notas Usuario" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtOBSERVA" Text='<%# Eval("OBSERVA")%>' CssClass="form-control"  Font-Size="8pt"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Notas Cliente" ItemStyle-Font-Names="verdana" ItemStyle-Font-Size="8pt" > 
                    <HeaderStyle BackColor="#005177" ForeColor="White" Font-Size="10px" Font-Names="verdana" HorizontalAlign="Center" Font-Bold="True" />
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtCOMENTARIO" Text='<%# Eval("COMENTARIO")%>' CssClass="form-control"  Font-Size="8pt" ></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
    </asp:GridView>
    </div>

    <div class="modal" id="Notificacion" role="dialog">
      <div class="modal-dialog" role="document">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">NOTIFICACION</h5>
            <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
              <span aria-hidden="true">&times;</span>
            </button>
          </div>
          <div class="modal-body">
              <asp:Label ID="Label2" runat="server" Text=""></asp:Label>
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-secondary" data-dismiss="modal">Cerrar</button>
          </div>
        </div>
      
      </div>
    </div>

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/popper.js/1.16.0/umd/popper.min.js"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/5.3.3/js/bootstrap.min.js"></script>

</asp:Content>
