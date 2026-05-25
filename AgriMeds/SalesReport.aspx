<%@ Page Title="Sales Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SalesReport.aspx.cs" Inherits="AgriMeds.SalesReport" %>

<%-- This registration allows the Crystal Viewer to work --%>
<%@ Register Assembly="CrystalDecisions.Web" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .report-header { background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%); padding: 20px; border-radius: 10px; color: white; margin-bottom: 20px; }
        .viewer-container { background: white; padding: 15px; border-radius: 8px; box-shadow: 0 4px 15px rgba(0,0,0,0.2); min-height: 600px; }
        .filter-section { background: #f8f9fa; padding: 15px; border-radius: 8px; border: 1px solid #ddd; margin-bottom: 20px; display: flex; align-items: center; gap: 10px; }
        .search-box { padding: 8px; border-radius: 4px; border: 1px solid #ccc; width: 250px; }
    </style>

    <div class="container mt-4">
        <div class="report-header">
            <h2><i class="fa fa-chart-line"></i> Sales Revenue Report</h2>
            <p>AgriMeds Business Intelligence - Total Orders and Revenue</p>
        </div>

        <div class="filter-section">
            <label><strong>Search Customer:</strong></label>
            <asp:TextBox ID="txtCustomerSearch" runat="server" placeholder="Enter customer name..." CssClass="search-box"></asp:TextBox>
            <asp:Button ID="btnFilter" runat="server" Text="Apply Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
            <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-secondary" OnClick="btnReset_Click" />
        </div>

        <div class="viewer-container">
            <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" Width="100%" ToolPanelView="None" />
        </div>
    </div>
</asp:Content>