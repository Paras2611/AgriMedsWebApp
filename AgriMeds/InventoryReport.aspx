<%@ Page Title="Inventory Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="InventoryReport.aspx.cs" Inherits="AgriMeds.InventoryReport" %>

<%@ Register Assembly="CrystalDecisions.Web" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .report-header { background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%); padding: 20px; border-radius: 10px; color: white; margin-bottom: 20px; }
        .viewer-container { background: white; padding: 15px; border-radius: 8px; box-shadow: 0 4px 15px rgba(0,0,0,0.2); min-height: 600px; }
        .filter-panel { background: #f8f9fa; padding: 15px; border-radius: 8px; border: 1px solid #ddd; margin-bottom: 20px; display: flex; align-items: center; gap: 15px; }
    </style>

    <div class="container mt-4">
        <div class="report-header">
            <h2><i class="fa fa-boxes"></i> Inventory & Stock Report</h2>
            <p>AgriMeds Inventory Management - Real-time Stock Levels</p>
        </div>

        <div class="filter-panel">
            <strong>Quick Filter:</strong>
            <asp:CheckBox ID="chkLowStock" runat="server" Text="&nbsp;Show Low Stock Only (< 10)" AutoPostBack="true" OnCheckedChanged="chkLowStock_CheckedChanged" />
            <asp:Button ID="btnRefresh" runat="server" Text="Refresh Data" CssClass="btn btn-sm btn-outline-success" OnClick="btnRefresh_Click" />
        </div>

        <div class="viewer-container">
            <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" Width="100%" ToolPanelView="None" />
        </div>
    </div>
</asp:Content>