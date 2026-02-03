<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default2.aspx.cs" Inherits="LT4_OLAYVARFINAL.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="p-2">
        <div class="container">
            <div class="row">
                <center>
                    <h2 id="gettingStartedTitle">INVENTORY</h2>
                </center>
            </div>

            <div class="row">



                <div class="column col-md-6 p-2">
                    <div class="row mb-2">
                        <label class="col-form-label">Product Name</label>
                        <asp:TextBox ID="txtprodname" CssClass="form-control" runat="server" placeholder="Name"></asp:TextBox>
                    </div>
                    <div class="row mb-2">
                        <label class="col-form-label">Product Description</label>
                        <asp:TextBox ID="txtproddesc" CssClass="form-control" runat="server" placeholder="Write something here"></asp:TextBox>
                    </div>
                    <div class="row mb-2">
                        <label class="col-form-label">Product Quantity</label>
                        <asp:TextBox ID="txtqtty" CssClass="form-control" runat="server" placeholder="Quantity"></asp:TextBox>
                    </div>
                    <asp:Button ID="Button2" CssClass="btn btn-primary px-4 py-1" runat="server" Text="ADD PRODUCT" OnClick="btn2Submit_Click" />
                </div>

                <div class="column col-md-6 p-2">
                    <asp:GridView ID="gvInventory" runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="ProductID"
                        CssClass="table table-hover text-white table-bordered"
                        OnRowEditing="gvInventory_RowEditing"
                        OnRowUpdating="gvInventory_RowUpdating"
                        OnRowCancelingEdit="gvInventory_RowCancelingEdit"
                        OnRowDeleting="gvInventory_RowDeleting">

                        <Columns>
                            <asp:BoundField DataField="ProductID" HeaderText="ID" ItemStyle-CssClass="p-2" HeaderStyle-CssClass="p-2" />
                            <asp:BoundField DataField="ProductName" HeaderText="Name" ItemStyle-CssClass="p-2" HeaderStyle-CssClass="p-2" />
                            <asp:BoundField DataField="ProductDescription" HeaderText="Description" ItemStyle-CssClass="p-2" HeaderStyle-CssClass="p-2" />
                            <asp:BoundField DataField="Quantity" HeaderText="Quantity" ItemStyle-CssClass="p-2" HeaderStyle-CssClass="p-2" />
                            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ButtonType="Button" HeaderText="Actions" ItemStyle-CssClass="p-2" HeaderStyle-CssClass="p-2" />
                        </Columns>

                        <HeaderStyle BackColor="#0d1f33" Font-Bold="True" ForeColor="#00BFFF" />
                        <RowStyle BackColor="#1a2a3a" ForeColor="#ffffff" />
                        <AlternatingRowStyle BackColor="#263447" ForeColor="#ffffff" />
                        <SelectedRowStyle BackColor="#00BFFF" ForeColor="#ffffff" Font-Bold="True" />
                        <PagerStyle BackColor="#0d1f33" ForeColor="#00BFFF" HorizontalAlign="Center" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </main>

</asp:Content>
