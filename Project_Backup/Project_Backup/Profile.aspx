<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Project_Backup.Profile" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="profile-page common-typography">
        <!-- Banner Starts -->
        <div class="profile-banner">
        </div>
        <!-- Banner End -->

        <!-- Profile Area Starts -->
        <section class="profile-area">
            <div class="container">
                <div class="row">
                    <div class="col-lg-12">
                        <div class="profile-image">
                            <div runat="server" id="uImage" class="image"></div>
                            <div class="name mt-2">
                                <h4><span runat="server" id="uName">User Name</span></h4>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-12">
                        <div class="profile-title">
                            <h2>My Account</h2>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-2 pr-0">
                        <div class="profile-tab">
                            <div class="tab-accordion">
                                <div class="tab">
                                    <ul>
                                        <li class="tab-one active">
                                            <h6><i class="fa fa-user-o"></i>profile</h6>
                                        </li>
                                        <li runat="server" id="manageProds" visible="false" class="tab-second">
                                            <h6><a runat="server" id="linkToAbout"><i class="fa fa-edit"></i>manage products</a></h6>
                                        </li>
                                        <li class="tab-three">
                                            <h6><i class="fa fa-bookmark-o"></i>View Invoices</h6>
                                        </li>
                                        <li class="tab-four">
                                            <h6><i class="fa fa-cog"></i>setting</h6>
                                        </li>
                                        <li class="tab-five">
                                            <h6><i class="fa fa-sign-out"></i><a href="Home.aspx" runat="server" onserverclick="Logout_OnClick">Log Out</a></h6>
                                        </li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-lg-10 pl-0">
                        <div class="tab-content">
                            <div class="tab-one-content lost active">
                                <div class="contact-bg">
                                    <div class="form-border">
                                        <div class="form-title">
                                            <h4>Contact Information</h4>
                                        </div>
                                        <div>
                                                <h6>Email Address</h6>
                                                <input runat="server" id="uEmail" type="email" class="mb-4" disabled>

                                                <h6>Contact Number</h6>
                                                <input runat="server" id="uContact" type="text" class="mb-5" disabled>

                                                <div class="form-title">
                                                    <h4>Edit Address Details</h4>
                                                </div>

                                                <h6>Street Address</h6>
                                                <input runat="server" id="uStreet" type="text" class="mb-4">

                                                <h6>City</h6>
                                                <input runat="server" id="uCity" type="text" class="mb-4">

                                                <h6>Province</h6>
                                                <input runat="server" id="uProvince" type="text">

                                                <div class="form-button">
                                                    <button runat="server" onserverclick="SaveAddress_OnClick" type="submit" class="template-btn2 on1">Save Changes<span class="custom-icon"></span></button>
                                                </div>
                                            </div>
            </div>
            </div>
                            </div>

                            <div class="tab-three-content lost">
                                <div class="contact-bg3">
                                    <div class="form-border">
                                        <div class="form-title">
                                            <h4>My Profile</h4>
                                        </div>
                                        <div class="content-bottom  content-padding">
                                            <p>Lorem ipsum dolor sit amet consectetur adipisicing elit. In amet, odit itaque sint soluta molestias ullam consequatur nihil unde impedit laborum corporis aut, ducimus commodi. Sunt sint quod, placeat quisquam aut repellendus nobis expedita.</p>
                                        </div>

                                        <div class="form-title">
                                            <h4>Latest Order</h4>
                                        </div>
                                        <div class="content-bottom content-padding">
                                            <ul>
                                                <li><i class="ti-file"></i></li>
                                                <li><i class="ti-package"></i></li>
                                                <li><i class="ti-truck"></i></li>
                                                <li><i class="ti-home"></i></li>
                                            </ul>
                                        </div>

                                        <div class="form-title title-diff">
                                            <h4>Recent Purchases</h4>
                                        </div>
                                        <div class="content-bottom bottom-diff">
                                            <div class="row">
                                                <div class="col-lg-4">
                                                    <div class="single-item">
                                                        <span class="cross-icon"><i class="fa fa-check-circle"></i></span>
                                                        <div class="item-bg item1"></div>
                                                        <div class="plus">
                                                            <h6>Brown Bag</h6>
                                                            <h6>$34</h6>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-lg-4">
                                                    <div class="single-item">
                                                        <span class="cross-icon"><i class="fa fa-check-circle"></i></span>
                                                        <div class="item-bg item2"></div>
                                                        <div class="plus">
                                                            <h6>Apple Watch</h6>
                                                            <h6>$34</h6>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-lg-4">
                                                    <div class="single-item">
                                                        <span class="cross-icon"><i class="fa fa-check-circle"></i></span>
                                                        <div class="item-bg item3"></div>
                                                        <div class="plus">
                                                            <h6>Red Heels</h6>
                                                            <h6>$34</h6>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="tab-four-content lost">
                                <div class="contact-bg4">
                                    <div class="form-border">
                                        <div class="form-title">
                                            <h4>Setting</h4>
                                        </div>
                                        <ul>
                                            <li><a href="profile-contact-details.html" target="_blank"><i class="fa fa-pencil-square-o"></i>Contact Details</a></li>
                                            <li><a href="profile-social-accounts.html" target="_blank"><i class="fa fa-user-o"></i>Social accounts</a></li>
                                            <li><a href="#"><i class="fa fa-lock"></i>Change Password</a></li>
                                            <li><a href="profile-notifications.html" target="_blank"><i class="fa fa-bell-o"></i>Notification</a></li>
                                            <li><a href="#"><i class="fa fa-exclamation-circle"></i>Need Help?</a></li>
                                        </ul>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <!-- Profile Area End -->
</asp:Content>
