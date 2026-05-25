<%@ Page Title="Manage Products" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ManageProducts.aspx.cs"
    Inherits="AgriMeds.ManageProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-4">Manage Products 🛠</h2>

    <!-- Add / Edit Section -->
    <div class="card p-3 mb-4">
        <asp:HiddenField ID="hfProductId" runat="server" />

        <div class="row">
            <div class="col-md-4">
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Product Name" />
            </div>

            <div class="col-md-2">
                <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" placeholder="Price" />
            </div>

            <div class="col-md-2">
                <asp:TextBox ID="txtStock" runat="server" CssClass="form-control" placeholder="Stock" />
            </div>

            <div class="col-md-4">
                <asp:TextBox ID="txtImage" runat="server" CssClass="form-control" placeholder="Image URL" />
            </div>
        </div>

        <div class="mt-3">
            <asp:Button ID="btnSave" runat="server"
                Text="Save Product"
                CssClass="btn btn-success"
                OnClick="btnSave_Click" />
        </div>
    </div>

    <!-- Product List -->
    <asp:GridView ID="gvProducts" runat="server"
        AutoGenerateColumns="false"
        CssClass="table table-bordered"
        OnRowCommand="gvProducts_RowCommand">

        <Columns>
            <asp:BoundField DataField="ProductId" HeaderText="ID" />
            <asp:BoundField DataField="ProductName" HeaderText="Name" />
            <asp:BoundField DataField="Price" HeaderText="Price" />
            <asp:BoundField DataField="StockQuantity" HeaderText="Stock" />

            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button runat="server"
                        Text="Edit"
                        CommandName="EditItem"
                        CommandArgument='<%# Eval("ProductId") %>'
                        CssClass="btn btn-sm btn-warning" />

                    <asp:Button runat="server"
                        Text="Delete"
                        CommandName="DeleteItem"
                        CommandArgument='<%# Eval("ProductId") %>'
                        CssClass="btn btn-sm btn-danger ms-2" />
                </ItemTemplate>
            </asp:TemplateField>

        </Columns>
    </asp:GridView>

</asp:Content>