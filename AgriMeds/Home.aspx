<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="AgriMeds.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- HERO SECTION -->
    <section class="hero-section text-center p-5 bg-success text-white">
        <h1 class="display-4 fw-bold">Welcome to AgriMeds 🌾</h1>
        <p>Your Trusted Platform for Agricultural Medicines & Supplies</p>
        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control w-50 mx-auto mt-3" placeholder="Search products..."></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-light mt-2" OnClick="btnSearch_Click" />
    </section>
    <!-- CATEGORIES -->
    <section class="container mt-5">
        <h3 class="mb-4">Shop by Categories</h3>
        <div class="row">
            <asp:Repeater ID="rptCategories" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 mb-3">
                        <div class="card shadow-sm p-3 text-center">
                            <h5><%# Eval("CategoryName") %></h5>
                            <asp:HyperLink runat="server" 
                                NavigateUrl='<%# "Products.aspx?categoryId=" + Eval("CategoryId") %>' 
                                CssClass="btn btn-outline-success btn-sm mt-2">
                                View Products
                            </asp:HyperLink>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <!-- FEATURED PRODUCTS -->
    <section class="container mt-5">
        <h3 class="mb-4">Featured Products</h3>
        <div class="row">
            <asp:Repeater ID="rptProducts" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 mb-4">
                        <div class="card h-100 shadow-sm">
                            <img src='<%# Eval("ImageUrl") %>' class="card-img-top" style="height:200px; object-fit:cover;" />
                            <div class="card-body text-center">
                                <h6><%# Eval("ProductName") %></h6>
                                <p class="text-success fw-bold">₹ <%# Eval("Price") %></p>
                                <asp:HyperLink runat="server"
                                    NavigateUrl='<%# "ProductDetails.aspx?id=" + Eval("ProductId") %>'
                                    CssClass="btn btn-success btn-sm">
                                    View Details
                                </asp:HyperLink>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <!-- WHY CHOOSE US -->
    <section class="bg-light mt-5 p-5 text-center">
        <h3>Why Choose AgriMeds?</h3>
        <div class="row mt-4">
            <div class="col-md-4">
                <h5>🌱 Quality Products</h5>
                <p>Certified and reliable agricultural medicines.</p>
            </div>
            <div class="col-md-4">
                <h5>🚚 Fast Delivery</h5>
                <p>Quick and secure doorstep delivery.</p>
            </div>
            <div class="col-md-4">
                <h5>💳 Secure Payments</h5>
                <p>UPI, Card & NetBanking supported.</p>
            </div>
        </div>
    </section>

</asp:Content>