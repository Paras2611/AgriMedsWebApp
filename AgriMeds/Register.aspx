<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="AgriMeds.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row justify-content-center">
        <div class="col-md-6">

            <div class="card p-4 shadow">
                <h3 class="text-center mb-3">Register 📝</h3>

                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />

                <!-- USER INFO -->
                <div class="mb-3">
                    <asp:TextBox ID="txtName" runat="server"
                        CssClass="form-control"
                        placeholder="Full Name" />
                </div>

                <div class="mb-3">
                    <asp:TextBox ID="txtEmail" runat="server"
                        CssClass="form-control"
                        placeholder="Email" />
                </div>

                <div class="mb-3">
                    <asp:TextBox ID="txtPhone" runat="server"
                        CssClass="form-control"
                        placeholder="Phone" />
                </div>

                <div class="mb-3">
                    <asp:TextBox ID="txtPassword" runat="server"
                        CssClass="form-control"
                        TextMode="Password"
                        placeholder="Password" />
                </div>

                <hr />
                <h5 class="mt-3">Address Details 📍</h5>

                <div class="mb-3">
                    <asp:TextBox ID="txtAddressLine1" runat="server"
                        CssClass="form-control"
                        placeholder="Address Line" />
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <asp:TextBox ID="txtCity" runat="server"
                            CssClass="form-control"
                            placeholder="City" />
                    </div>

                    <div class="col-md-6 mb-3">
                        <asp:TextBox ID="txtState" runat="server"
                            CssClass="form-control"
                            placeholder="State" />
                    </div>
                </div>

                <div class="mb-3">
                    <asp:TextBox ID="txtPincode" runat="server"
                        CssClass="form-control"
                        placeholder="Pincode" />
                </div>

                <asp:Button ID="btnRegister" runat="server"
                    Text="Register"
                    CssClass="btn btn-success w-100"
                    OnClick="btnRegister_Click" />

            </div>

        </div>
    </div>

</asp:Content>