<%@ Page Title="Payment" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="MakePayment.aspx.cs"
    Inherits="AgriMeds.MakePaymentPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="mb-4">Payment 💳</h2>

    <asp:Label ID="lblOrderId" runat="server" CssClass="fw-bold" /><br />
    <asp:Label ID="lblAmount" runat="server" CssClass="text-success fw-bold fs-5" />

    <div class="mt-4">
        <label>Select Payment Method</label>
        <asp:DropDownList ID="ddlPaymentMethod" runat="server"
            CssClass="form-control w-50"
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlPaymentMethod_SelectedIndexChanged">
            <asp:ListItem Text="UPI" />
            <asp:ListItem Text="Card" />
            <asp:ListItem Text="NetBanking" />
            <asp:ListItem Text="COD" />
        </asp:DropDownList>
    </div>

    <!-- UPI SECTION -->
    <asp:Panel ID="pnlUPI" runat="server" Visible="false" CssClass="mt-4">

        <h5>Scan QR & Pay</h5>

        <img src="images/AgriMedsPayment.jpeg" width="250" />

        <p class="mt-2">
            UPI ID: <strong>agrimeds@upi</strong>
        </p>

        <div class="mt-3 w-50">
            <asp:TextBox ID="txtTransactionId" runat="server"
                CssClass="form-control"
                placeholder="Enter UPI Transaction ID" />
        </div>

    </asp:Panel>

    <asp:Button ID="btnPay" runat="server"
        Text="Confirm Payment"
        CssClass="btn btn-success mt-4"
        OnClick="btnPay_Click" />

</asp:Content>