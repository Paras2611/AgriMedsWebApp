<%@ Page Title="Cart" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Cart.aspx.cs"
    Inherits="AgriMeds.CartPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-4">Your Cart 🛒</h2>

    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />

    <asp:GridView ID="gvCart" runat="server"
        AutoGenerateColumns="false"
        CssClass="table table-bordered"
        OnRowCommand="gvCart_RowCommand">

        <Columns>
            <asp:BoundField DataField="ProductName" HeaderText="Product" />
            <asp:BoundField DataField="Price" HeaderText="Price" />
            <asp:TemplateField HeaderText="Quantity">
                <ItemTemplate>
                    <asp:TextBox ID="txtQty" runat="server"
                        Text='<%# Eval("Quantity") %>'
                        CssClass="form-control w-50" />
                </ItemTemplate>
            </asp:TemplateField>

            <asp:BoundField DataField="Total" HeaderText="Total" />

            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button runat="server"
                        Text="Update"
                        CommandName="UpdateItem"
                        CommandArgument='<%# Eval("CartItemId") %>'
                        CssClass="btn btn-sm btn-warning" />

                    <asp:Button runat="server"
                        Text="Remove"
                        CommandName="RemoveItem"
                        CommandArgument='<%# Eval("CartItemId") %>'
                        CssClass="btn btn-sm btn-danger ms-2" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <h4 class="mt-3">
        Grand Total: ₹ <asp:Label ID="lblGrandTotal" runat="server" />
    </h4>

    <asp:Button ID="btnCheckout" runat="server"
        Text="Proceed To Checkout"
        CssClass="btn btn-success mt-3"
        OnClick="btnCheckout_Click" />

</asp:Content>