<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmPrintDIAN660.aspx.cs" Inherits="GrupoCargo.ModDocu.frmPrintDIAN660" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title></title>
    <style>
        *{
            margin: 0;
            padding: 0;
            text-decoration: none;
            list-style: none;
        }
        body{
            /*background:url('660.jpg');
            background-repeat:no-repeat;
            background-position:top center;*/
            font-family: arial, helvetica, sans-serif;
            font-size: smaller;
            font-weight:600;
        }
        .content{
            position:relative;
            margin:auto;
            /*width:612px;
            height:792px;*/
            width:835px;
            height:1075px;
            background-image:url('/Images/660_FullWidth.jpg');
            background-position:top center;
            /*background:rgba(0,255,0,.5);*/
        }
        .row1{
            display:inline-flex;
            /*background:rgba(0,0,255,.5);*/
            /*height:23px;*/
            font-size: small;
        }
        .row2{
            display:inline-flex;
            /*background:rgba(0,255,255,.5);*/
            /*height:23px;*/
            font-size: small;
            margin-top: 4px;
        }
        .row3{
            display:inline-flex;
            /*background:rgba(255,0,255,.5);*/
            /*height:23px;*/
            /*font-size: smaller;*/
            margin-top: 5px;
        }
        .row4{
            display:inline-block;
            /*background:rgba(255,255,255,.7);*/
            /*height:14px;*/
            font-size: smaller;
            margin-top: 4px;
        }
        .row5{
            display:inline-flex;
            /*background:rgba(120,0,0,.5);*/
            /*height:23px;*/
            /*font-size:small;*/
        }
        .row6 {
            display: inline-flex;
            /*background:rgba(0,122,0,.5);*/
            /*height:23px;*/
            margin-top: 13px;
        }
        .row7{
            display:inline-flex;
            /*background:rgba(0,0,122,.5);*/
            /*height:23px;*/
            padding-top:2px;
            margin-top: 25px;
        }
        .row8{
            display:inline-flex;
            /*background:rgba(0,122,122,.5);*/
            /*height:23px;*/
            /*padding-top:4px;*/
            margin-top: 35px;
        }
        .row9{
            display:inline-flex;
            /*background:rgba(122,122,122,.5);*/
            /*height:56px;*/
            margin-top:50px;
        }
        #declarante{
            position:absolute;
            margin-top:292px;
        }
        #transportador{
            position:absolute;
            margin-top:353px;
        }
        #garantia{
            position:absolute;
            margin-top:376px;
        }
        #operacion{
            position:absolute;
            margin-top:407px;
        }
        .margen{
            width:55px;
        }
        .row{
            height:23px;
            /*padding-top:1px;*/
        }
        .text-center{
            text-align:center;
        }
        .text-right{
            text-align:right;
        }
        .text-left{
            text-align:left;
        }
        .text-center span{
            margin:auto;
        }
        .text-left span{
            float:left;
        }
        .text-right span{
            float:right;
        }
    </style>
</head>
<body>
    <form id="frmDian660" runat="server">
    <div class="content">
        <div id="declarante">
            <div class="row">
                <div id="row1" class="row1 margen"></div>
                <div id="nit.24" class="row1 text-center" style="width: 199px;"> <asp:Label ID="lbl_nit_24" runat="server" Text=""></asp:Label></div>
                <div id="dv.25" class="row1 text-center" style="width: 22px;"><asp:Label ID="lbl_dv_25" runat="server" Text=""></asp:Label></div>
                <div id="razon.26" class="row1 text-center" style="width: 392px;"><asp:Label ID="lbl_razon_26" runat="server" Text=""></asp:Label></div>
                <div id="no_registro.27" class="row1 text-center" style="width: 90px;"><asp:Label ID="lbl_registro_27" runat="server" Text=""></asp:Label></div>
                <div id="codigo.28" class="row1 text-center" style="width: 44px;"><asp:Label ID="lbl_codigo_28" runat="server" Text=""></asp:Label></div>
            </div>
            <div class="row">
                <div id="row2" class="row2 margen">
                </div>
                <div id="nit.29" class="row2 text-center" style="width: 199px;"><asp:Label ID="lbl_nit_29" runat="server" Text=""></asp:Label></div>
                <div id="dv.30" class="row2 text-center" style="width: 22px;"><asp:Label ID="lbl_dv_30" runat="server" Text=""></asp:Label></div>
                <div id="primerapellido.31" class="row2 text-center" style="width: 126px;"><asp:Label ID="lbl_apellido1_31" runat="server" Text=""></asp:Label></div>
                <div id="segundoapellido.32" class="row2 text-center" style="width: 127px;"><asp:Label ID="lbl_apellido2_32" runat="server" Text=""></asp:Label></div>
                <div id="primernombre.33" class="row2 text-center" style="width: 128px;"><asp:Label ID="lbl_nombre1_33" runat="server" Text=""></asp:Label></div>
                <div id="segundonombre.34" class="row2 text-center" style="width:129px;"><asp:Label ID="lbl_nombre2" runat="server" Text=""></asp:Label></div>
            </div>
        </div>
        <div id="transportador">
            <div class="row">
                <div id="row3" class="row3 margen"></div>
                <div id="nit.35" class="row3 text-center" style="width: 199px;"><asp:Label ID="lbl_nit_35" runat="server" Text=""></asp:Label></div>
                <div id="dv.36" class="row3 text-center" style="width: 22px;"><asp:Label ID="lbl_dv_36" runat="server" Text=""></asp:Label></div>
                <div id="razonsocial.37" class="row3 text-center" style="width: 485px;"><asp:Label ID="lbl_razonsocial_37" runat="server" Text=""></asp:Label></div>
                <div id="codigo.38" class="row3 text-center" style="width: 45px;"><asp:Label ID="lbl_codigo_38" runat="server" Text=""></asp:Label></div>
            </div>
        </div>
        <div id="garantia">
            <div class="row">
                <div id="row4" class="row4 margen"></div>
                <div id="codigo.39" class="row4 text-right" style="width: 100px;"><asp:Label ID="lbl_codigo_39" runat="server" Text="1"></asp:Label></div>
                <div id="codigo.40" class="row4 text-right" style="width: 100px;"><asp:Label ID="lbl_codigo_40" runat="server" Text="2"></asp:Label></div>
                <div id="no.41" class="row4 text-right" style="width: 170px;"><asp:Label ID="lbl_no_41" runat="server" Text="18-43-101007878"></asp:Label></div>
                <div id="valor.42" class="row4 text-right" style="width: 189px;"><asp:Label ID="lbl_valor_42" runat="server" Text="$1.656.232.000"></asp:Label></div>
                <div id="vigencia.43" class="row4 text-right" style="width: 170px;"><asp:Label ID="lbl_vigencia_43" runat="server" Text="2022-01-19"></asp:Label></div>
            </div>
        </div>
        <div id="operacion">
            <div class="row">
                <div id="row5" class="row5" style="width:104px"></div>
                <div id="maritimo.44" class="row5 text-left" style="width: 67px; left:15px;"><asp:Label ID="lbl_maritimo_44" runat="server" Text="X"></asp:Label></div>
                <div id="aereo.45" class="row5" style="width: 76px;"><asp:Label ID="lbl_aereo_45" runat="server" Text=""></asp:Label></div>
                <div id="terrestre.46" class="row5" style="width: 72px;"><asp:Label ID="lbl_terrestre_46" runat="server" Text="X"></asp:Label></div>
                <div id="ferreo.47" class="row5" style="width: 45px;"><asp:Label ID="lbl_ferreo_47" runat="server" Text=""></asp:Label></div>
                <div id="embarque.48" class="row5" style="width: 240px;"><asp:Label ID="lbl_embarque_48" runat="server" Text=""></asp:Label></div>
                <div id="remolque.49" class="row5" style="width: 200px;"><asp:Label ID="lbl_remolque_49" runat="server" Text=""></asp:Label></div>
            </div>
            <div class="row">
                <div id="row6" class="row6 margen" style="width:54px;"></div>
                <div id="codigo.50" class="row6 text-center" style="width: 84px;"><asp:Label ID="lbl_codigo_50" runat="server" Text=""></asp:Label></div>
                <div id="codigo.51" class="row6 text-center" style="width: 86px;"><asp:Label ID="lbl_codigo_51" runat="server" Text=""></asp:Label></div>
                <div id="manifiesto.52" class="row6 text-center" style="width: 192px;"><asp:Label ID="lbl_manifiesto_52" runat="server" Text=""></asp:Label></div>
                <div id="fecha.53" class="row6 text-center" style="width: 114px;"><asp:Label ID="lbl_fecha_53" runat="server" Text=""></asp:Label></div>
                <div id="documento.54" class="row6 text-center" style="width: 172px;"><asp:Label ID="lbl_documento_54" runat="server" Text=""></asp:Label></div>
                <div id="fecha.55" class="row6 text-center" style="width:87px;"><asp:Label ID="lbl_fecha_55" runat="server" Text=""></asp:Label></div>
            </div>
            <div class="row">
                <div id="row7" class="row7 margen"></div>
                <div id="razon.56" class="row7 text-center" style="width: 417px;"><asp:Label ID="lbl_razon_56" runat="server" Text=""></asp:Label></div>
                <div id="codigo.57" class="row7 text-center" style="width: 51px;"><asp:Label ID="lbl_codigo_57" runat="server" Text=""></asp:Label></div>
                <div id="fob.52" class="row7 text-center" style="width: 149px;"><asp:Label ID="lbl_fob_58" runat="server" Text=""></asp:Label></div>
                <div id="pais.59" class="row7 text-center" style="width: 70px;"><asp:Label ID="lbl_pais_59" runat="server" Text=""></asp:Label></div>
                <div id="bultos.60" class="row7 text-center" style="width: 60px;"><asp:Label ID="lbl_bultos_60" runat="server" Text=""></asp:Label></div>
            </div>
            <div class="row">
                <div id="row8" class="row8 margen" style="width:61px;"></div>
                <div id="numero.61" class="row8 text-center" style="width: 155px;"><asp:Label ID="lbl_numero_61" runat="server" Text=""></asp:Label></div>
                <div id="precintable.62" class="row8 text-center" style="width: 64px;"><asp:Label ID="lbl_precintable_62" runat="server" Text="S"></asp:Label></div>
                <div id="precinto.63" class="row8 text-center" style="width: 209px;"><asp:Label ID="lbl_precinto_63" runat="server" Text=""></asp:Label></div>
                <div id="peso.64" class="row8 text-center" style="width: 150px;"><asp:Label ID="lbl_peso_64" runat="server" Text=""></asp:Label></div>
                <div id="peso.65" class="row8 text-center" style="width: 150px;"><asp:Label ID="lbl_peso_65" runat="server" Text=""></asp:Label></div>
            </div>
            <div class="row">
                <div id="row9" class="row9 margen"></div>
                <div id="descripcion.66" class="row9" style="width: 551px;"><asp:Label ID="lbl_descripcion_66"  runat="server" Text=""></asp:Label></div>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
