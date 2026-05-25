<%@ Page Title="Manage Orders" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ManageOrders.aspx.cs"
    Inherits="AgriMeds.ManageOrders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-4">Manage Orders 📦</h2>

    <asp:GridView ID="gvOrders" runat="server"
        AutoGenerateColumns="false"
        CssClass="table table-bordered"
        OnRowCommand="gvOrders_RowCommand">

        <Columns>

            <asp:BoundField DataField="OrderId" HeaderText="Order ID" />

            <asp:BoundField DataField="UserName" HeaderText="Customer" />

            <asp:BoundField DataField="OrderDate"
                HeaderText="Date"
                DataFormatString="{0:dd-MM-yyyy}" />

            <asp:BoundField DataField="TotalAmount"
                HeaderText="Amount"
                DataFormatString="{0:0.00}" />

            <asp:BoundField DataField="Status"
                HeaderText="Current Status" />

            <asp:TemplateField HeaderText="Update Status">
                <ItemTemplate>

                    <asp:DropDownList ID="ddlStatus"
                        runat="server"
                        CssClass="form-control"
                        SelectedValue='<%# Eval("Status") %>'>

                        <asp:ListItem>Pending</asp:ListItem>
                        <asp:ListItem>Paid</asp:ListItem>
                        <asp:ListItem>Shipped</asp:ListItem>
                        <asp:ListItem>Delivered</asp:ListItem>
                        <asp:ListItem>Cancelled</asp:ListItem>

                    </asp:DropDownList>

                    <asp:Button runat="server"
                        Text="Update"
                        CommandName="UpdateStatus"
                        CommandArgument='<%# Eval("OrderId") %>'
                        CssClass="btn btn-sm btn-success mt-2" />

                </ItemTemplate>
            </asp:TemplateField>

        </Columns>
    </asp:GridView>

</asp:Content>