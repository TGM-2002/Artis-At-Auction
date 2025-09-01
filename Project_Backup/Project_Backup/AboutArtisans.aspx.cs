using Project_Backup.ServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project_Backup
{
    public partial class AboutArtisans : System.Web.UI.Page
    {
        static Service1Client client;
        protected void Page_Load(object sender, EventArgs e)
        {
            // This will display the images of the works by artisans
            client = new Service1Client();
            var sellers = client.GetSellers();
            var products = client.GetProducts();

            // Retrieves the Sellers
            var sellersToDisplay = client.GetSellers();
            // Return the number of Sellers.
            int numSellers = sellers.Length;
            // List of the artist.
            List<String> artists = returnArtists(sellers, numSellers);

            for (int r = 0; r < numSellers; r++)
            {
                adsellers.InnerHtml = artists[r];
            }

        }


        private String AddSeller(SellerDT seller)
        {
            string display = "";

            display += $@"
                <div class='single-item text-center'>
                    <div class='item-image'>
                        <a href=SellerDetails.aspx?id={seller.Id}&name={seller.Name}><img src='{seller.Image}' alt=''></a>
                    </div>
                    <div class='item-content text-center'>
                        <h6>Joined {seller.CreatedAt}</h6>
                        <ahref=SellerDetails.aspx?id={seller.Id}&name={seller.Name}><h5>{seller.Name} {seller.Surname}</h5></a>
                    </div>
                    <div >
                        <a href=SellerDetails.aspx?id={seller.Id}&name={seller.Name}'{seller.Image}'><i class='fa fa-arrows-alt'></i></a>
                    </div>
                </div>
                ";
            return display;
        }

        private List<String> returnArtists(SellerDT[] sellers, int num)
        {
            List<String> Artis = new List<string>();
            string member = "";
            for (int r = 0; r < num; r++)
            {
                var item = sellers[r];
                member += AddSeller(item);
                Artis.Add(member);
            }
            return Artis;
        }
    }
}
