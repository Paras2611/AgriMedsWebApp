<%@ Page Title="Payment Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentReport.aspx.cs" Inherits="AgriMeds.PaymentReport" %>
<%@ Register Assembly="CrystalDecisions.Web" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .pay-header { background: linear-gradient(135deg, #00b09b 0%, #96c93d 100%); padding: 20px; border-radius: 10px; color: white; margin-bottom: 20px; }
        .filter-box { background: #fff; padding: 15px; border-radius: 8px; border: 1px solid #ddd; margin-bottom: 20px; display: flex; align-items: center; gap: 15px; }
        .viewer-container { background: white; padding: 10px; border-radius: 8px; box-shadow: 0 4px 15px rgba(0,0,0,0.1); }
    </style>

    <div class="container mt-4">
        <div class="pay-header">
            <h2><i class="fa fa-money-check-alt"></i> Payment Transaction Report</h2>
            <p>AgriMeds Financial Records - Track UPI, Card, and COD payments.</p>
        </div>

        <div class="filter-box">
            <strong>Method:</strong>
            <asp:DropDownList ID="ddlMethod" runat="server" CssClass="form-control" Width="180px" AutoPostBack="true" OnSelectedIndexChanged="ddlMethod_SelectedIndexChanged">
                <asp:ListItem Text="All Methods" Value="All"></asp:ListItem>
                <asp:ListItem Text="UPI" Value="UPI"></asp:ListItem>
                <asp:ListItem Text="Credit/Debit Card" Value="Card"></asp:ListItem>
                <asp:ListItem Text="Cash on Delivery" Value="COD"></asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-success" OnClick="btnRefresh_Click" />
        </div>

        <div class="viewer-container">
            <CR:CrystalReportViewer ID="CRViewer" runat="server" AutoDataBind="true" Width="100%" ToolPanelView="None" />
        </div>
    </div>
</asp:Content>