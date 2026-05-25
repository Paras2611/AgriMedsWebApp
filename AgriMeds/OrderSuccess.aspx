<%@ Page Title="Order Success" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="OrderSuccess.aspx.cs"
    Inherits="AgriMeds.OrderSuccess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="text-center mt-5">

        <h2 class="text-success">🎉 Order Placed Successfully!</h2>
        <hr />

        <h5>
            Order ID: <asp:Label ID="lblOrderId" runat="server" CssClass="fw-bold" />
        </h5>

        <h5>
            Amount Paid: ₹ <asp:Label ID="lblAmount" runat="server" CssClass="fw-bold text-success" />
        </h5>

        <h5>
            Status: <asp:Label ID="lblStatus" runat="server" CssClass="fw-bold text-primary" />
        </h5>

        <br />

        <asp:Button ID="btnMyOrders" runat="server"
            Text="View My Orders"
            CssClass="btn btn-primary m-2"
            OnClick="btnMyOrders_Click" />

        <asp:Button ID="btnContinue" runat="server"
            Text="Continue Shopping"
            CssClass="btn btn-success m-2"
            OnClick="btnContinue_Click" />

    </div>

</asp:Content>