using Project_Backup.ServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Project_Backup
{
	public partial class Shop : System.Web.UI.Page
	{
        static Service1Client client;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // This will display the images of the works by artisans
                client = new Service1Client();
                string typo = Request.QueryString["id"];
                Session["PreviousValue"] = "All";
                if (typo == "clothing" || typo == "accessories" || typo == "art")
                {
                    Session["PreviousValue"] = typo;
                }
                var products = client.GetProducts();
                if (typo == "clothing")
                {
                    products = client.GetClothing();
                }
                else if (typo == "accessories")
                {
                    products = client.GetAccessories();
                }
                else if (typo == "art")
                {
                    products = client.GetArts();
                }
                else if (typo == "3stack")
                {

                    products = client.GetBasedPrice(Session["PreviousValue"].ToString(), 0, 3000);
                }
                else if (typo == "6stack")
                {
                    products = client.GetBasedPrice(Session["PreviousValue"].ToString(), 3000, 6000);
                }
                else if (typo == "9stack")
                {
                    products = client.GetBasedPrice(Session["PreviousValue"].ToString(), 6000, 9000);
                }
                else if (typo == "18stack")
                {
                    products = client.GetBasedPrice(Session["PreviousValue"].ToString(), 9000, 18000);
                }
                else if (typo == "maxstack")
                {
                    products = client.GetBasedPrice(Session["PreviousValue"].ToString(), 18000, 1000000);
                }

                var customerId = 0;
                var role = "";
                if (Session["Id"] != null)
                {
                    customerId = Convert.ToInt32(Session["Id"].ToString());
                    role = Session["Role"].ToString();
                }
                totalItems.InnerText = $"{products.Length} Items";

                string display = "";

                for (int i = 0; i < products.Length; i++)
                {
                    // get images
                    var product = products[i];
                    string[] prodImgs = product.Images.Split(',');
                    var img = prodImgs[0];



                    // if product is not active and user not admin, don't show the item
                    if (product.IsActive == "false" && role != "Admin")
                    {
                        continue;
                    }

                    // normal user
                    if (!role.Contains("Admin"))
                    {
                        // check if the product is involved in any bid
                        if (!client.isInBid(product.Id))
                        {
                            // showing items without any bids
                            display += $@"
                        <div class='col-lg-4 col-md-6'>
                            <div class='single-cart-item active'>
                                <div class='single-cart-image'>
                                    <a href='Product.aspx?Id={product.Id}'><img class='image-item-01 item-active' src='{img}' alt=''></a>
                                </div>

                                <div class='single-cart-content'>
                                    <div class='cart-content-left'>
                                        <a href='Product.aspx?Id={product.Id}'><h5>{product.Name}</h5></a>
                                    </div>

                                    <div class='cart-content-right'>
                                        <span class='current-price'>R {product.Price}</span>
                                    </div>
                                </div>

                                <div class='single-cart-button'>
                                    <a href='PlaceBid.aspx?Id={product.Id}' class='cart-button'>place bid</a>
                                    <a href='Product.aspx?Id={product.Id}' class='compare-button'>see more</a>
                                </div>
                            </div>
                        </div>";
                        }
                        else
                        {
                            // get the bid and show the countdown
                            var bid = client.GetBid(product.Id);
                            var amount = bid.Amount;
                            var expiry = bid.ExpiresAt;

                            // if bid is expired; 
                            // deactivate the product and add it to cart of highest bidder
                            if(client.IsExpired(product.Id))
							{
                                client.MakeInactive(product.Id);
                                client.AddToCart((int)bid.CustomerId, product.Id);
                                continue;
							}

                            // if the customer is leading the bid
                            if (bid.CustomerId == customerId)
                            {
                                // showing items with bid and user has bid
                                display += $@"
                                <div class='col-lg-4 col-md-6'>
                                    <div class='single-cart-item active'>
                                        <div class='single-cart-image'>
                                            <a href='Product.aspx?Id={product.Id}'><img class='image-item-01 item-active' src='{img}' alt=''></a>
                                        </div>
                                        <div class='single-cart-content'>
                                            <div class='cart-content-left'>
                                                <a href='Product.aspx?Id={product.Id}'><h5>{product.Name}</h5></a>
                                            </div>
                                            <div class='cart-content-right'>
                                                <span class='current-price'>R {bid.Amount}</span>
                                                <div id='countdown-{product.Id}' class='font-weight-bold' style='color: red;'></div>
                                            </div>
                                        </div>
                                        <div class='single-cart-button'>
                                            <a href='AlmostThere.aspx?Id={product.Id}' class='cart-button'>view bid</a>
                                            <a href='Product.aspx?Id={product.Id}' class='compare-button'>see more</a>
                                            <input type='hidden' id='expiry-{product.Id}' value='{bid.ExpiresAt?.ToString("yyyy-MM-ddTHH:mm:ss")}' />
                                        </div>
                                    </div>
                                </div>";
                            }
                            else
                            {
                                // showing new items with bid to win
                                display += $@"
                            <div class='col-lg-4 col-md-6'>
                                <div class='single-cart-item active'>
                                    <div class='single-cart-image'>
                                        <a href='Product.aspx?Id={product.Id}'><img class='image-item-01 item-active' src='{img}' alt=''></a>
                                    </div>
                                    <div class='single-cart-content'>
                                        <div class='cart-content-left'>
                                            <a href='Product.aspx?Id={product.Id}'><h5>{product.Name}</h5></a>
                                        </div>
                                        <div class='cart-content-right'>
                                            <span class='current-price'>R {bid.Amount}</span>
                                            <div id='countdown-{product.Id}' class='font-weight-bold' style='color: red;'></div>
                                            <input type='hidden' id='expiry-{product.Id}' value='{bid.ExpiresAt?.ToString("yyyy-MM-ddTHH:mm:ss")}' />
                                        </div>
                                    </div>
                                    <div class='single-cart-button'>
                                        <a href='PlaceBid.aspx?Id={product.Id}' onserverclick='PlaceBid' class='cart-button'>place bid</a>
                                        <a href='Product.aspx?Id={product.Id}' class='compare-button'>see more</a>
                                    </div>
                                </div>
                            </div>";
                            }

                        }
                    }
                    else // user is admin
                    {
                        // check if item is active
                        if (product.IsActive == "true")
                        {
                            // make inactive
                            display += $@"
                            <div class='col-lg-4 col-md-6'>
                                <div class='single-cart-item active'>
                                    <div class='single-cart-image'>
                                        <a href='Product.aspx?Id={product.Id}'><img class='image-item-01 item-active' src='{img}' alt=''></a>
                                    </div>
                                    <div class='single-cart-content'>
                                        <div class='cart-content-left'>
                                            <a href='Product.aspx?Id={product.Id}'><h5>{product.Name}</h5></a>
                                        </div>
                                        <div class='cart-content-right'>
                                            <span class='current-price'>R {product.Price}</span>
                                        </div>
                                    </div>
                                    <div class='single-cart-button'>
                                        <a href='ChangeState.aspx?Id={product.Id}' class='cart-button'>Deactivate</a>
                                        <a href='Product.aspx?Id={product.Id}' class='compare-button'>see more</a>
                                    </div>
                                </div>
                            </div>";
                        }
                        else // item is not active
                        {
                            // make active
                            display += $@"
                            <div class='col-lg-4 col-md-6'>
                                <div class='single-cart-item active'>
                                    <div class='single-cart-image'>
                                        <a href='Product.aspx?Id={product.Id}'><img class='image-item-01 item-active' src='{img}' alt=''></a>
                                    </div>
                                    <div class='single-cart-content'>
                                        <div class='cart-content-left'>
                                            <a href='Product.aspx?Id={product.Id}'><h5>{product.Name}</h5></a>
                                        </div>
                                        <div class='cart-content-right'>
                                            <span class='current-price'>R {product.Price}</span>
                                        </div>
                                    </div>
                                    <div class='single-cart-button'>
                                        <a href='ChangeState.aspx?Id={product.Id}' class='cart-button'>Activate</a>
                                        <a href='Product.aspx?Id={product.Id}' class='compare-button'>see more</a>
                                    </div>
                                </div>
                            </div>";
                        }
                    }
                }
                productItem.InnerHtml = display;


                // if user attempted to place bid and not logged in
                if (Request.QueryString["from"] != null && !IsPostBack)
                {
                    HtmlGenericControl popUp = (HtmlGenericControl)this.Master.FindControl("loginPopup");
                    if (popUp != null)
                    {
                        popUp.Attributes["class"] = popUp.Attributes["class"] + " active";
                    }
                }
            }
        }
    }
}