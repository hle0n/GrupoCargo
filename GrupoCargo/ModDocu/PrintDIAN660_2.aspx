<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintDIAN660_2.aspx.cs" Inherits="GrupoCargo.ModDocu.PrintDIAN660_2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title></title>
    <style>
        * {
            margin: 0;
            padding: 0;
            text-decoration: none;
            list-style: none;
        }

        body {
            /*background:url('660.jpg');
            background-repeat:no-repeat;
            background-position:top center;*/
            font-family: arial, helvetica, sans-serif;
            font-size: smaller;
            font-weight: 500;
        }
        .content{
            position:relative;
            margin:auto;
            /*width:612px;
            height:792px;*/
            width:835px;
            height:1075px;
            background-image:url('/Images/660_p2.jpg');
            background-position:top center;
            /*background:rgba(0,255,0,.5);*/
            
        }
        .row1 {
            display: inline-flex;
            /*background:rgba(0,0,255,.5);*/
            /*height:23px;*/
            font-size: medium;
        }
        #descripcion{
            position:absolute;
            margin-top:380px;
        }
        .margen{
            width:55px;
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
    <form id="form1" runat="server">
        <div class="content">
            <div id="descripcion">
                <div class="row">
                    <div id="row1" class="row1 margen"></div>
                    <div id="descripcion.56" class="row1" style="width: 500px;">
                        <asp:Label ID="lbl_descripcion_56" runat="server" Text=""></asp:Label>
                    </div>
                </div>

            </div>
        </div>
    </form>
</body>
</html>