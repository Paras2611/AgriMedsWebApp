<%@ Page Title="Customer Insights" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerReport.aspx.cs" Inherits="AgriMeds.CustomerReport" %>
<%@ Register Assembly="CrystalDecisions.Web" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .cust-header { background: linear-gradient(135deg, #8E2DE2 0%, #4A00E0 100%); padding: 20px; border-radius: 10px; color: white; margin-bottom: 20px; }
        .filter-section { background: #fdfdfd; padding: 15px; border-radius: 8px; border: 1px solid #eee; margin-bottom: 20px; display: flex; align-items: center; gap: 15px; }
        .viewer-card { background: white; padding: 10px; border-radius: 8px; box-shadow: 0 10px 30px rgba(0,0,0,0.1); }
    </style>

    <div class="container mt-4">
        <div class="cust-header">
            <h2><i class="fa fa-users"></i> Customer Insights Report</h2>
            <p>Identify your most loyal customers and their spending habits.</p>
        </div>

        <div class="filter-section">
            <strong>Spending Filter:</strong>
            <asp:CheckBox ID="chkTopSpenders" runat="server" Text="&nbsp;Show Top Spenders ( > ₹1000)" AutoPostBack="true" OnCheckedChanged="chkTopSpenders_CheckedChanged" />
            <asp:Button ID="btnRefresh" runat="server" Text="Update Report" CssClass="btn btn-info btn-sm" OnClick="btnRefresh_Click" />
        </div>

        <div class="viewer-card">
            <CR:CrystalReportViewer ID="CRViewer" runat="server" AutoDataBind="true" Width="100%" ToolPanelView="None" />
        </div>
    </div>
</asp:Content>