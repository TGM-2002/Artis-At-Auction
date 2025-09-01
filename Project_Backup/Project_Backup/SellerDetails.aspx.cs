using Project_Backup.ServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project_Backup
{
	public partial class Seller : System.Web.UI.Page
	{
		static Service1Client client;
		protected void Page_Load(object sender, EventArgs e)
		{
			// This will display the images of the works by artisans
			client = new Service1Client();

			// Seller Functionality.

			// Get the Id for the Seller
			string id = Request.QueryString["id"];
			int idToCheck = int.Parse(id);

			// Displaying the Seller at the side bar.
			if (!(String.IsNullOrEmpty(id)))
			{
				var sellerA = client.GetSeller(int.Parse(id));
				string aSeller = AddSeller(sellerA);
				sellerSide.InnerHtml = aSeller;
				// Set the header Name for the catalogue
				string displayName = "";
				displayName += $@"
                    <div class='section-title text-center'>
                        <h2> about {sellerA.Name} </h2>
                    </div>
                    <div class='mb-5'>
                        <div class='categories'>
                            <table class='table' style='border: 2px solid black; border-collapse: collapse;'>
                                <tr>
                                    <td style='border: 2px solid black;width:150px'>Business Name</td>
                                    <td style='border: 2px solid black;'>{sellerA.BusinessName}</td>
                                </tr>
                                <tr>
                                    <td style='border: 2px solid black;'>Sales</td>
                                    <td style='border: 2px solid black;'>{sellerA.NoSale}</td>
                                </tr>
                                <tr>
                                    <td style='border: 2px solid black;'>City</td>
                                    <td style='border: 2px solid black;'>{sellerA.City}</td>
                                </tr>
                                <tr>
                                    <td style='border: 2px solid black;'>Email</td>
                                    <td style='border: 2px solid black;'>{sellerA.Email}</td>
                                </tr>
                                <tr>
                                    <td style='border: 2px solid black;'>Description</td>
                                    <td style='border: 2px solid black;'>{sellerA.Description}</td>
                                </tr>
                            </table>
                        </div>
                    </div>

                    <div class='section-title text-center mb-5'>
                        <h2> {sellerA.BusinessName} Catalogue </h2>
                    </div>
                    ";
				nameSeller.InnerHtml = displayName;
			}
			else
			{
				Response.Redirect("Home.aspx");
			}

			// The Products Functionality.

			var products = client.GetProducts();
			var customerId = 0;
			var role = "";

			if (Session["Id"] != null)
			{
				customerId = Convert.ToInt32(Session["Id"].ToString());
				role = Session["Role"].ToString();
			}
			//totalItems.InnerText = $"{products.Length} Items";

			string display = "";

			for (int i = 0; i < products.Length; i++)
			{
				// get images
				var product = products[i];
				string[] prodImgs = product.Images.Split(',');
				var img = prodImgs[0];

				// display appropriate buttons; if seller is logged in they can edit their products
				if (idToCheck == customerId)
				{
					display += $@"
                            <section class='col-lg-4 col-md-6'>
                              <div class='single-cart-item active'>
                                <div class='single-cart-image'>
                                    <img class='image-item-01 item-active' src='{img}' alt=''>
                                </div>
                                <div class='single-cart-content'>
                                    <div class='cart-content-left'>
                                        <h5>{product.Name}</h5>
                                    </div>
                                </div>
                                <div class='single-cart-button'>
                                    <a href='EditProduct.aspx?Id={product.Id}' class='cart-button'>Edit Item</a>
                                    <a href='DeleteProduct.aspx?Id={product.Id}' class='compare-button'>Delete Item</a>
                                </div>
                            </div>
                        </section>
                        ";
				}
				else
				{
                    addItem.Visible = false;
					// showing items without any bids
					display += $@"
                            <section class='col-lg-4 col-md-6'>
                              <div class='single-cart-item active'>
                                <div class='single-cart-image'>
                                    <a href='Product.aspx?Id={product.Id}'><img class='image-item-01 item-active' src='{img}' alt=''>
                                </div>
                                <div class='single-cart-content'>
                                    <div class='cart-content-left'>
                                        <h5>{product.Name}</h5>
                                    </div>
                                </div>
                                <div class='single-cart-button'>
                                    <a href='Product.aspx?Id={product.Id}' class='compare-button'>See More</a>
                                </div>
                            </div>
                        </section>
                        ";
				}

			}
			productItem.InnerHtml = display;
		}

		protected void Delete(object sender, EventArgs e)
		{

		}

		private String AddSeller(SellerDT seller)
		{
			string display = "";

			display += $@"
            <section>
                <div class='single-item text-center mt-5 pt-3'>
                    <div class='item-image'>
                        <img class='mt-5' height='320' src='{seller.Image}' alt=''>
                    </div>
               </div> 
             </section>";
			return display;
		}
	}
}

