<%@ Page Title="Product Details" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs"
    Inherits="AgriMeds.ProductDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlProduct" runat="server" Visible="false">

        <div class="row">
            <!-- Product Image -->
            <div class="col-md-5">
                <asp:Image ID="imgProduct" runat="server"
                    CssClass="img-fluid rounded shadow"
                    Style="height:350px; object-fit:cover;" />
            </div>

            <!-- Product Info -->
            <div class="col-md-7">
                <h2><asp:Label ID="lblName" runat="server" /></h2>
                <h4 class="text-success">
                    ₹ <asp:Label ID="lblPrice" runat="server" />
                </h4>

                <p>
                    <asp:Label ID="lblDescription" runat="server" />
                </p>

                <div class="mb-3">
                    <label>Quantity:</label>
                    <asp:TextBox ID="txtQuantity" runat="server"
                        Text="1" CssClass="form-control w-25" />
                </div>

                <asp:Button ID="btnAddToCart" runat="server"
                    Text="Add To Cart"
                    CssClass="btn btn-success"
                    OnClick="btnAddToCart_Click" />
            </div>
        </div>

    </asp:Panel>

    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />

</asp:Content>