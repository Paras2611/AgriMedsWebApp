<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="AgriMeds.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css">
    
    <style>
        .dashboard-header { margin-bottom: 30px; border-left: 5px solid #38ef7d; padding-left: 15px; }
        .stat-card { transition: transform 0.3s; border: none; border-radius: 12px; }
        .stat-card:hover { transform: translateY(-5px); box-shadow: 0 10px 20px rgba(0,0,0,0.1); }
        .report-card { background: #fff; border: 1px solid #eee; border-radius: 10px; padding: 20px; text-align: center; transition: all 0.3s; height: 100%; }
        .report-card:hover { border-color: #11998e; background: #f0fff4; }
        .report-icon { font-size: 2.5rem; margin-bottom: 15px; color: #11998e; }
        .action-section { margin-top: 40px; background: #f8f9fa; padding: 25px; border-radius: 15px; }
    </style>

    <div class="dashboard-header">
        <h2 class="fw-bold">AgriMeds Control Center 🌿</h2>
        <p class="text-muted">Real-time statistics and business intelligence reports.</p>
    </div>

    <div class="row mb-4">
        <div class="col-md-3">
            <div class="card text-white bg-primary stat-card mb-3">
                <div class="card-body text-center">
                    <h6><i class="fas fa-users"></i> Total Users</h6>
                    <h3><asp:Label ID="lblUsers" runat="server" Text="0" /></h3>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-success stat-card mb-3">
                <div class="card-body text-center">
                    <h6><i class="fas fa-pills"></i> Total Products</h6>
                    <h3><asp:Label ID="lblProducts" runat="server" Text="0" /></h3>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-warning stat-card mb-3">
                <div class="card-body text-center">
                    <h6><i class="fas fa-shopping-cart"></i> Total Orders</h6>
                    <h3><asp:Label ID="lblOrders" runat="server" Text="0" /></h3>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card text-white bg-danger stat-card mb-3">
                <div class="card-body text-center">
                    <h6><i class="fas fa-rupee-sign"></i> Total Revenue</h6>
                    <h3>₹ <asp:Label ID="lblRevenue" runat="server" Text="0.00" /></h3>
                </div>
            </div>
        </div>
    </div>

    <hr />

    <h4 class="mb-4 mt-4"><i class="fas fa-file-invoice"></i> Analytical Reports</h4>
    <div class="row g-4">
        <div class="col-md-4">
            <a href="SalesReport.aspx" style="text-decoration:none; color:inherit;">
                <div class="report-card">
                    <i class="fas fa-chart-line report-icon"></i>
                    <h5>Sales Report</h5>
                    <p class="text-muted small">Daily revenue and customer order trends.</p>
                </div>
            </a>
        </div>
        <div class="col-md-4">
            <a href="InventoryReport.aspx" style="text-decoration:none; color:inherit;">
                <div class="report-card">
                    <i class="fas fa-boxes report-icon" style="color:#f39c12;"></i>
                    <h5>Inventory Report</h5>
                    <p class="text-muted small">Current stock levels and categories.</p>
                </div>
            </a>
        </div>
        <div class="col-md-4">
            <a href="OrderStatusReport.aspx" style="text-decoration:none; color:inherit;">
                <div class="report-card">
                    <i class="fas fa-tasks report-icon" style="color:#3498db;"></i>
                    <h5>Order Status</h5>
                    <p class="text-muted small">Track Paid, Pending, and Cancelled orders.</p>
                </div>
            </a>
        </div>
        <div class="col-md-4">
            <a href="PaymentReport.aspx" style="text-decoration:none; color:inherit;">
                <div class="report-card">
                    <i class="fas fa-receipt report-icon" style="color:#27ae60;"></i>
                    <h5>Payment Report</h5>
                    <p class="text-muted small">UPI, Card, and COD transaction history.</p>
                </div>
            </a>
        </div>
        <div class="col-md-4">
            <a href="CustomerReport.aspx" style="text-decoration:none; color:inherit;">
                <div class="report-card">
                    <i class="fas fa-user-graduate report-icon" style="color:#8e44ad;"></i>
                    <h5>Customer Insights</h5>
                    <p class="text-muted small">Identify top buyers and loyal customers.</p>
                </div>
            </a>
        </div>
    </div>

    <div class="action-section">
        <h4 class="mb-3"><i class="fas fa-cogs"></i> Operational Management</h4>
        <div class="d-flex flex-wrap gap-2">
            <a href="ManageProducts.aspx" class="btn btn-primary px-4 shadow-sm"><i class="fas fa-plus-circle"></i> Manage Products</a>
            <a href="ManageOrders.aspx" class="btn btn-success px-4 shadow-sm"><i class="fas fa-truck"></i> Manage Orders</a>
            <a href="MyOrders.aspx" class="btn btn-dark px-4 shadow-sm"><i class="fas fa-history"></i> My Purchase History</a>
        </div>
    </div>

</asp:Content>