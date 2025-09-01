<%@ Page EnableEventValidation="false" Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SellerDetails.aspx.cs" Inherits="Project_Backup.Seller" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="shop-page common-typography">
        <!-- Shop Content Starts -->
        <section class="shop-content">
            <div class="container">
                <div class="row">
                    <!-- Side Bar Starts -->
                    <div class="col-lg-3">
                        <div runat="server" id="sellerSide" class="shop-sidebar">

                            <!-- The Seller goeas here -->

                        </div>
                    </div>
                    <!-- Side Bar Ends -->

                    <div class="col-lg-9">
                        <div runat="server" id="nameSeller" class="col-lg-12">
                            <!-- The name of the artist goes here -->
                        </div>
                        <button runat="server" id="addItem" class="btn template-btn2 pr-4"><i class="fa fa-plus-circle"></i> Add Item</button>
                        <%--<div class="shop-items-top d-flex justify-content-between">
                            <div class="left"><span runat="server" id="totalItems"></span></div>
                            <div class="dropdown">
                                <button runat="server" class="drop-btn dropdown-toggle" type="button" id="dropdownMenuButton" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                                    Sort by
                       
                                </button>
                                <div class="dropdown-menu" aria-labelledby="dropdownMenuButton">
                                    <a class="dropdown-item" href="#">Title</a>
                                    <a class="dropdown-item" href="#">Price</a>
                                    <a class="dropdown-item" href="#">Highest Selling</a>
                                </div>
                            </div>
                        </div>--%>

                        <div class="shop-items">
                            <div runat="server" id="productItem" class="row mt-5">
                                <!-- Item goes here -->
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
        <!-- Shop Content End -->
        <span id="HiddenFieldTargetTime" runat="server" hidden></span>
    </div>
    <script type="text/javascript">
        // Function to start the countdown
        function startCountdown(targetTime) {
            var countdownElement = document.getElementById("countdown");

            // Update the countdown every 1 second
            var countdownInterval = setInterval(function () {
                // Get the current time
                var now = new Date().getTime();

                // Calculate the distance between now and the target time
                var distance = targetTime - now;

                // Time calculations for days, hours, minutes, and seconds
                var days = Math.floor(distance / (1000 * 60 * 60 * 24));
                var hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
                var minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
                var seconds = Math.floor((distance % (1000 * 60)) / 1000);

                // Display the result in the countdown element
                countdownElement.innerHTML = minutes + "m " + seconds + "s " + " left";

                // If the countdown is finished, display "EXPIRED"
                if (distance < 0) {
                    clearInterval(countdownInterval);
                    countdownElement.innerHTML = "EXPIRED";
                    window.location.href = "EndBid.aspx?";
                }
            }, 1000);
        }

        // Get the target time from the hidden field and start the countdown
        window.onload = function () {
            var targetTime = document.getElementById('<%= HiddenFieldTargetTime.ClientID %>').innerText;
            startCountdown(parseInt(targetTime));
        };
    </script>
</asp:Content>
