using Project_Backup.ServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project_Backup
{
	public partial class Profile : System.Web.UI.Page
	{
		Service1Client client;
		int userId;
		User user;
		protected void Page_Load(object sender, EventArgs e)
		{
			client = new Service1Client();
			if (Session["Id"] == null)
			{
				Response.Redirect("Home.aspx");
			}
			else
			{
				userId = Convert.ToInt32(Session["Id"]);
				user = client.GetUser(userId);
				if (!IsPostBack)
				{
					showUserDetails();
				}
				if (Session["Role"].ToString().Contains("Seller"))
				{
					uImage.Style.Add("background", $"url('{user.Image}') no-repeat top / cover");
					manageProds.Visible = true;
					linkToAbout.HRef = $"SellerDetails.aspx?id={userId}";
				}
			}

		}
		protected void Logout_OnClick(object sender, EventArgs e)
		{
			Session.Clear();
			Response.Redirect("Home.aspx");
		}

		protected void SaveAddress_OnClick(object sender, EventArgs e)
		{
			client.setAddress(userId, uStreet.Value, uCity.Value, uProvince.Value);
			Response.Redirect("Profile.aspx");
		}

		private void showUserDetails()
		{
			uEmail.Value = user.Email;
			uName.InnerText = "Hello, " + user.Name;
			uContact.Value = user.ContactNumber;
			uStreet.Value = user.StreetAddress;
			uCity.Value = user.City;
			uProvince.Value = user.Province;
		}
	}
}