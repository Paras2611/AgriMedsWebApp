<%@ Page Title="Order Status" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderStatusReport.aspx.cs" Inherits="AgriMeds.OrderStatusReport" %>
<%@ Register Assembly="CrystalDecisions.Web" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .status-header { background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%); padding: 20px; border-radius: 10px; color: white; margin-bottom: 20px; }
        .filter-bar { background: #fff; padding: 15px; border-radius: 8px; border: 1px solid #ddd; margin-bottom: 20px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); }
        .viewer-box { background: white; padding: 10px; border-radius: 8px; box-shadow: 0 4px 15px rgba(0,0,0,0.1); }
    </style>

    <div class="container mt-4">
        <div class="status-header">
            <h2><i class="fa fa-clipboard-list"></i> Order Status Tracking</h2>
            <p>Monitor payment status and order fulfillment across AgriMeds.</p>
        </div>

        <div class="filter-bar d-flex align-items-center gap-3">
            <strong>Filter by Status:</strong>
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" Width="200px" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                <asp:ListItem Text="-- All Orders --" Value="All"></asp:ListItem>
                <asp:ListItem Text="Paid" Value="Paid"></asp:ListItem>
                <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                <asp:ListItem Text="Cancelled" Value="Cancelled"></asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="btnRefresh" runat="server" Text="Refresh Report" CssClass="btn btn-primary" OnClick="btnRefresh_Click" />
        </div>

        <div class="viewer-box">
            <CR:CrystalReportViewer ID="CRViewer" runat="server" AutoDataBind="true" Width="100%" ToolPanelView="None" />
        </div>
    </div>
</asp:Content>