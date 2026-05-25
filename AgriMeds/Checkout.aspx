<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Checkout.aspx.cs"
    Inherits="AgriMeds.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-4">Checkout</h2>

    <h5>Select Delivery Address</h5>

    <asp:DropDownList ID="ddlAddress" runat="server"
        CssClass="form-control w-50 mb-3">
    </asp:DropDownList>

    <h5>Order Summary</h5>

    <asp:GridView ID="gvSummary" runat="server"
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

    <asp:Button ID="btnPlaceOrder" runat="server"
        Text="Place Order"
        CssClass="btn btn-success mt-3"
        OnClick="btnPlaceOrder_Click" />

</asp:Content>