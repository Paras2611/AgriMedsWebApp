<%@ Page Title="My Orders" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ViewMyOrders.aspx.cs"
    Inherits="AgriMeds.ViewMyOrders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-4">My Orders 📦</h2>

    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />

    <asp:GridView ID="gvOrders" runat="server"
        AutoGenerateColumns="false"
        CssClass="table table-bordered"
        OnRowCommand="gvOrders_RowCommand">

        <Columns>
            <asp:BoundField DataField="OrderId" HeaderText="Order ID" />
            <asp:BoundField DataField="OrderDate" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" />
            <asp:BoundField DataField="TotalAmount" HeaderText="Amount" />
            <asp:BoundField DataField="Status" HeaderText="Status" />

            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button runat="server"
                        Text="View Details"
                        CommandName="ViewOrder"
                        CommandArgument='<%# Eval("OrderId") %>'
                        CssClass="btn btn-sm btn-primary" />
                </ItemTemplate>
            </asp:TemplateField>

        </Columns>
    </asp:GridView>

</asp:Content>