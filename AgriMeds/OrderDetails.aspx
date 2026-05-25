<%@ Page Title="Order Details" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="OrderDetails.aspx.cs"
    Inherits="AgriMeds.OrderDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-4">Order Details 📦</h2>

    <asp:Label ID="lblOrderInfo" runat="server" CssClass="fw-bold" />
    <br /><br />

    <asp:GridView ID="gvOrderItems" runat="server"
        AutoGenerateColumns="false"
        CssClass="table table-bordered">

        <Columns>
            <asp:BoundField DataField="ProductName" HeaderText="Product" />
            <asp:BoundField DataField="Quantity" HeaderText="Qty" />
            <asp:BoundField DataField="Price" HeaderText="Price" />
            <asp:BoundField DataField="Total" HeaderText="Total" />
        </Columns>
    </asp:GridView>

    <h4>
        Grand Total: ₹ <asp:Label ID="lblGrandTotal" runat="server" />
    </h4>

</asp:Content>