<%@ Page EnableEventValidation="false" Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AboutArtisans.aspx.cs" Inherits="Project_Backup.AboutArtisans" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">



     <!-- Gallery Starts  -->
   <section class="gallery-area section-padding-bottom">
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                    <div class="section-title text-center">
                        <h2>our trusted artisans</h2>
                    </div>
                </div>
            </div>
            <div runat="server" id="adsellers" class="gallery-slider owl-carousel">
               <!--- Sellers goes here -->
            </div>
        </div>
    </section>
    <!-- Gallery End -->

</asp:Content>
