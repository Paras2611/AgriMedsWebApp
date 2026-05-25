<%@ Page Title="Products" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Products.aspx.cs"
    Inherits="AgriMeds.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-4">All Products</h2>

    <div class="row">
        <asp:Repeater ID="rptProducts" runat="server">
            <ItemTemplate>
                <div class="col-md-3 mb-4">
                    <div class="card h-100 shadow-sm">
                        <img src='<%# Eval("ImageUrl") %>' 
                             class="card-img-top"
                             style="height:200px; object-fit:cover;" />

                        <div class="card-body text-center">
                            <h6><%# Eval("ProductName") %></h6>
                            <p class="text-success fw-bold">
                                ₹ <%# Eval("Price") %>
                            </p>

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

</asp:Content>