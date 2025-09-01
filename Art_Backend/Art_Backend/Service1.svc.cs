using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading;
using System.Web;

namespace Art_Backend
{
	// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
	// NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
	public class Service1 : IService1
	{
		DatabaseDataContext db = new DatabaseDataContext();

		// Login

		public string Login(string email, string password)
		{
			var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
			if(user != null)
			{
				return user.Id + ":" + user.Type;
			}
			return null;
		}

		public string GetUserRole(int id)
		{
			var user = db.Users.FirstOrDefault(u => u.Id == id);
			if(user != null)
			{
				return user.Type;
			}
			return null;
		}

		public User GetUser(int id)
		{
			var user = db.Users.FirstOrDefault(u => u.Id == id);
			var retUser = new User
			{
				Name = user.Name,
				Email = user.Email,
				ContactNumber = user.ContactNumber,
				StreetAddress = user.StreetAddress,
				City = user.City,
				Province = user.Province,
				Image = user.Image
			};
			return retUser;
		}

		// Customer actions

		public string RegisterCustomer(User user)
		{
			try
			{
				var checkUser = db.Users.FirstOrDefault(u => u.Email == user.Email);
				if (checkUser == null)
				{
					// Save the new user
					user.Type = "Customer";
					user.CreatedAt = DateTime.Now;
					db.Users.InsertOnSubmit(user);
					db.SubmitChanges();

					// Add user to sellers
					var customer = new Customer { Id = user.Id };
					customer.NoPurchases = 0;
					
					db.Customers.InsertOnSubmit(customer);
					db.SubmitChanges();

					// Create a cart for the customer
					createCart(user.Id); 

					return "0:success";
				}
				else
				{
					return "-1:email exists";
				}
			}
			catch (Exception)
			{
				return "-2:error occured";
			}
		}

		private void createCart(int customerId)
		{
			try
			{
				var cart = new Cart
				{
					CustomerId = customerId,
					Total = 0,
					CreatedAt = DateTime.Now
				};
				db.Carts.InsertOnSubmit(cart);
				db.SubmitChanges();
			}
			catch (Exception)
			{
				throw new Exception("Creating cart that already exixts");
			}
		}



		public bool RemoveCustomer(int customerId)
		{
			try
			{
				var customer = db.Customers.FirstOrDefault(s => s.Id == customerId);
				db.Customers.DeleteOnSubmit(customer);
				db.SubmitChanges();
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool EditCustomer(CustomerDT newCustomer)
		{
			throw new NotImplementedException();
		}

		public CustomerDT GetCustomer(int customerId)
		{
			// Retrieve the customer from the database
			var customer = db.Customers
				.Where(c => c.Id == customerId)
				.Select(c => new CustomerDT 
				{
					Name = c.User.Name,
					Surname = c.User.Surname,
					Email = c.User.Email,
					ContactNumber = c.User.ContactNumber,
					StreetAddress = c.User.StreetAddress,
					City = c.User.City,
					Province = c.User.Province,
					Image = c.User.Image,
					CreatedAt = c.User.CreatedAt,
					NoPurchases = c.NoPurchases
				})
				.FirstOrDefault();

			return customer;
		}

		public List<CustomerDT> GetCustomers()
		{
			var customers = db.Customers.Select(c => new CustomerDT
			{
				Name = c.User.Name,
				Surname = c.User.Surname,
				Email = c.User.Email,
				ContactNumber = c.User.ContactNumber,
				StreetAddress = c.User.StreetAddress,
				City = c.User.City,
				Province = c.User.Province,
				Image = c.User.Image,
				CreatedAt = c.User.CreatedAt,
				NoPurchases = c.NoPurchases
			})
			.ToList();
			return customers;
		}

		// Seller actions

		public bool RegisterSeller(int id, string description, string business, string image)
		{
			try
			{
				// Elevate type to seller
				var user = db.Users.FirstOrDefault(u => u.Id == id);
				user.Type = "Customer,Seller";
				user.Image = image;

				// Add user to sellers
				var seller = new Seller 
				{ 
					Id = user.Id,
					NoSale = 0,
					BusinessName = business,
					Description = description
				};
				db.Sellers.InsertOnSubmit(seller);
				db.SubmitChanges();

				return true;
			}
			catch (Exception ex)
			{
				return false;
			}
		}

		public bool RemoveSeller(int sellerId)
		{
			try
			{
				var seller = db.Sellers.FirstOrDefault(s => s.Id == sellerId);
				db.Sellers.DeleteOnSubmit(seller);
				db.SubmitChanges();
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool EditSeller(SellerDT newSeller)
		{
			throw new NotImplementedException();
		}

		public SellerDT GetSeller(int sellerId)
		{
			var seller = db.Sellers
				.Where(c => c.Id == sellerId)
				.Select(c => new SellerDT
				{
					Id = c.User.Id,
					
					Name = c.User.Name,
					Description = c.Description,
					Surname = c.User.Surname,
					Email = c.User.Email,
					ContactNumber = c.User.ContactNumber,
					StreetAddress = c.User.StreetAddress,
					City = c.User.City,
					Province = c.User.Province,
					Image = c.User.Image,
					CreatedAt = c.User.CreatedAt,
					BusinessName = c.BusinessName,
					NoSale = c.NoSale
				})
				.FirstOrDefault();

			return seller;
		}

		public List<SellerDT> GetSellers()
		{
			var sellers = db.Sellers.Select(c => new SellerDT
			{
				Id = c.User.Id,
				Description = c.Description,
				Name = c.User.Name,
				Surname = c.User.Surname,
				Email = c.User.Email,
				ContactNumber = c.User.ContactNumber,
				StreetAddress = c.User.StreetAddress,
				City = c.User.City,
				Province = c.User.Province,
				Image = c.User.Image,
				CreatedAt = c.User.CreatedAt,
				BusinessName = c.BusinessName,

				NoSale = c.NoSale
			})
			.ToList();
			return sellers;
		}

		// Product actions

		public int AddProduct(ProductReg product)
		{
			try
			{
				// get seller who is registering
				var seller = db.Sellers.FirstOrDefault(s => s.Id == product.SellerId);

				// Create a product with Product Registration info
				var newProduct = new Product
				{
					Name = product.Name,
					Description = product.Description,
					Price = product.Price,
					IsActive = "true",
					Quantity = product.Quantity,
					Added = DateTime.Now,
					Color = product.Color,
					Seller = seller
				};

				// change the array of images in ProductReg to CSVs & add to new product
				string images = "";
				foreach(var img in product.Images) // Images is an array of strings
				{
					images += img + ",";
				}
				newProduct.Images = images;

				// save to database
				db.Products.InsertOnSubmit(newProduct);
				db.SubmitChanges();

				/*
				 * This id is returned to help with creation of the specific 
				 * type of products such as Clothing, Art and Accessory
				 * Further information will be provided by the client
				 * This will help differentiate the products and access specific info
				 * regarding each product
				 */
				return newProduct.Id;
			}
			catch(Exception)
			{
				// could not product
				return -1;
			}
		}

		public ProductDT GetProduct(int productId)
		{
			try
			{
				var prod = db.Products.FirstOrDefault(p => p.Id == productId);

				// Create a productDT to be returned
				var product = db.Products
					.Where(p => p.Id == productId)
					.Select( p => new ProductDT
					{
						Id = p.Id,
						Name = p.Name,
						Description = p.Description,
						Price = p.Price,
						IsActive = p.IsActive,
						Quantity = p.Quantity,
						Added = p.Added,
						Color = p.Color,
						SoldAt = p.SoldAt,
						SellerId = p.SellerId,
						Images = p.Images
					}).FirstOrDefault();

				// include the item specifics like size / dimensions
				product.ExtraAttributes = new List<string>();
				if (prod.Art != null)
				{
					product.ExtraAttributes.Add(prod.Art.Type);
					product.ExtraAttributes.Add(prod.Art.Weight.ToString());
					product.ExtraAttributes.Add(prod.Art.Dimensions);
				}
				else if (prod.Clothing != null)
				{
					product.ExtraAttributes.Add(prod.Clothing.Type);
					product.ExtraAttributes.Add(prod.Clothing.Size);
					product.ExtraAttributes.Add(prod.Clothing.FabricType);
				}
				else if (prod.Accessory != null)
				{
					product.ExtraAttributes.Add(prod.Accessory.Type);
					product.ExtraAttributes.Add(prod.Accessory.Material);
				}

				return product;
			}
			catch (Exception)
			{
				// no product found
				return null;
			}
		}
		
		public List<ProductDT> GetClothing()
        {
			// retrieve all the products from the datatbase
			var products = db.Products.Where(p=> p.Clothing.Id == p.Id)
				.Select(p => new ProductDT
			{
				Id = p.Id,
				Name = p.Name,
				Description = p.Description,
				Price = p.Price,
				IsActive = p.IsActive,
				Quantity = p.Quantity,
				Added = p.Added,
				Color = p.Color,
				SoldAt = p.SoldAt,
				SellerId = p.SellerId,
				Images = p.Images
			})
			.ToList();

			// return the products
			return products;
		}

		public List<ProductDT> GetAccessories()
        {
			var products = db.Products.Where(p => p.Accessory.Id == p.Id)
				.Select(p => new ProductDT
				{
					Id = p.Id,
					Name = p.Name,
					Description = p.Description,
					Price = p.Price,
					IsActive = p.IsActive,
					Quantity = p.Quantity,
					Added = p.Added,
					Color = p.Color,
					SoldAt = p.SoldAt,
					SellerId = p.SellerId,
					Images = p.Images
				})
			.ToList();

			// return the products
			return products;
		}

		public List<ProductDT> GetArts()
        {
			var products = db.Products.Where(p => p.Art.Id == p.Id)
				.Select(p => new ProductDT
				{
					Id = p.Id,
					Name = p.Name,
					Description = p.Description,
					Price = p.Price,
					IsActive = p.IsActive,
					Quantity = p.Quantity,
					Added = p.Added,
					Color = p.Color,
					SoldAt = p.SoldAt,
					SellerId = p.SellerId,
					Images = p.Images
				})
			.ToList();

			// return the products
			return products;
		}

		public List<ProductDT> GetBasedPrice(string type, decimal min, decimal max)
        {
			var products = GetProducts();
			if (type == "All")
			{
				List<ProductDT> prods = new List<ProductDT>();
				products = GetClothing();
				int num = products.Count;
				for(int r = 0; r < num; r++)
                {
					if(products[r].Price >=  min && products[r].Price < max)
                    {
						prods.Add(products[r]);
                    }
                }
				products = prods;
			}
			else if (type == "clothing")
			{
				List<ProductDT> prods = new List<ProductDT>();
				products = GetClothing();
				int num = products.Count;
				for (int r = 0; r < num; r++)
				{
					if (products[r].Price >= min && products[r].Price < max)
					{
						prods.Add(products[r]);
					}
				}
				products = prods;
			}
			else if (type == "accessories")
			{
				List<ProductDT> prods = new List<ProductDT>();
				products = GetAccessories();
				int num = products.Count;
				for (int r = 0; r < num; r++)
				{
					if (products[r].Price >= min && products[r].Price < max)
					{
						prods.Add(products[r]);
					}
				}
				products = prods;
			}
			else if (type == "art")
			{
				List<ProductDT> prods = new List<ProductDT>();
				products = GetArts();
				int num = products.Count;
				for (int r = 0; r < num; r++)
				{
					if (products[r].Price >= min && products[r].Price < max)
					{
						prods.Add(products[r]);
					}
				}
				products = prods;
			}
			return products;
		}
		public List<ProductDT> GetProducts()
		{
			try
			{
				// retrieve all the products from the datatbase
				var products = db.Products.Select(p => new ProductDT
				{
					Id = p.Id,
					Name = p.Name,
					Description = p.Description,
					Price = p.Price,
					IsActive = p.IsActive,
					Quantity = p.Quantity,
					Added = p.Added,
					Color = p.Color,
					SoldAt = p.SoldAt,
					SellerId = p.SellerId,
					Images = p.Images
				})
				.ToList();

				// return the products
				return products;
			}
			catch (Exception)
			{
				// no products found
				return null;
			}
		}

		public bool RemoveProduct(int productId)
		{
			try
			{
				var product = db.Products.FirstOrDefault(p => p.Id == productId);
				db.Products.DeleteOnSubmit(product);
				db.SubmitChanges();

				return true;
			}
			catch(Exception)
			{
				return false;
			}
		}

		public bool MakeActive(int productId)
		{
			try
			{
				var product = db.Products.FirstOrDefault(p => p.Id == productId);
				product.IsActive = "true";
				db.SubmitChanges();

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public bool MakeInactive(int productId)
		{
			try
			{
				var product = db.Products.FirstOrDefault(p => p.Id == productId);
				product.IsActive = "false";
				db.SubmitChanges();

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public bool EditProduct(ProductEdit product)
		{
			try
			{
				// retrieve existing product
				var existing = db.Products.FirstOrDefault(p => p.Id == product.Id);

				// assign new values to existing product
				existing.Name = product.Name;
				existing.Description = product.Description;
				existing.Price = product.Price;

				// save changes
				db.SubmitChanges();

				return true;
			}
			catch(Exception)
			{
				// could not edit
				return false;
			}
		}

		

		public bool AddAccessory(int productId, Accessory accessory)
		{
			try
			{
				var product = db.Products.FirstOrDefault(p => p.Id == productId);
				accessory.Product = product;
				db.Accessories.InsertOnSubmit(accessory);
				db.SubmitChanges();

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public bool AddArt(int productId, Art art) 
		{
			try
			{
				var product = db.Products.FirstOrDefault(p => p.Id == productId);
				art.Product = product;
				db.Arts.InsertOnSubmit(art);
				db.SubmitChanges();

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public bool AddClothing(int productId, Clothing clothing)
		{
			try
			{
				var product = db.Products.FirstOrDefault(p => p.Id == productId);
				clothing.Product = product;
				db.Clothings.InsertOnSubmit(clothing);
				db.SubmitChanges();

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		// Cart actions

		public bool AddToCart(int id, int productId)
		{
			try
			{
				var cart = db.Carts.FirstOrDefault(c => c.CustomerId == id);
				var product = db.Products.FirstOrDefault(p => p.Id == productId);
				var bid = db.Bids.FirstOrDefault(b => b.ProductId == productId);
				db.SubmitChanges();
				var cartItem = new CartItem
				{
					CartId = cart.Id,
					ProductId = productId,
					CreatedAt = DateTime.Now,
					Price = bid.CurrentPrice
				};
				cart.ModifiedAt = DateTime.Now;
				cart.Total += bid.CurrentPrice;
				db.CartItems.InsertOnSubmit(cartItem);
				db.SubmitChanges();

				return true;
			}
			catch(Exception)
			{
				return false;
			}
		}

		public bool RemoveCartItem(int id, int itemId)
		{
			try
			{
				var cart = db.Carts.FirstOrDefault(c => c.CustomerId == id);
				var cartItem = db.CartItems.FirstOrDefault(i => i.Id == itemId);
				var product = cartItem.Product;

				cart.Total -= cartItem.Price;
				db.CartItems.DeleteOnSubmit(cartItem);
				db.SubmitChanges();

				return true;
			}
			catch(Exception)
			{
				return false;
			}
		}

		public CartDT GetCart(int customerId)
		{
			try
			{
				// retreive the cart and its items
				var cart = db.Carts.FirstOrDefault(c => c.CustomerId == customerId);

				// retrive the cart items in the customer's cart
				var cartItems = db.CartItems
					.Where(c => c.Cart == cart)
					.Select(c => new CartItemDT
					{
						Id = c.Id,
						ProductId = c.ProductId,
						Name = c.Product.Name,
						Price = (decimal)c.Price,
						Images = c.Product.Images
					}).ToList();

				// the cart to return with relevent info
				var retCart = new CartDT
				{
					Total = cart.Total,
					Items = cartItems,
					CreatedAt = cart.CreatedAt,
					ModifiedAt = cart.ModifiedAt
				};

				return retCart;
			}
			catch (Exception)
			{
				// cart not found
				return null;
			}
		}

		public bool ClearCart(int customerId)
		{
			try
			{
				var cart = db.Carts.FirstOrDefault(c => c.CustomerId == customerId);
				cart.Total = 0;
				cart.CreatedAt = null;
				dynamic cartItems = cart.CartItems.ToArray();
				db.CartItems.DeleteAllOnSubmit(cartItems);
				db.SubmitChanges();

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		// Bid actions

		public BidDT AddBid(BidNewDT bid)
		{
			/*
			 * BidNewDT just has CustomerId, ProductId and Amount Properties 
			 */
			try
			{
				// retrieve the product and customer to be involved in bid
				var product = db.Products.FirstOrDefault(p => p.Id == bid.ProductId);
				var customer = db.Customers.FirstOrDefault(c => c.Id == bid.CustomerId);

				// create new bid to store in datatbase
				Bid newBid = new Bid
				{
					CurrentPrice = bid.Amount,
					CreatedAt = DateTime.Now,
					ExpiresAt = DateTime.Now.AddMinutes(2),
					Customer = customer,
					Product = product
				};
				db.Bids.InsertOnSubmit(newBid);
				db.SubmitChanges();

				// simplified bid DT that has only amount and expiry
				// only things needed by front end regarding a bid
				BidDT bidToReturn = new BidDT
				{
					Amount = newBid.CurrentPrice,
					ExpiresAt = newBid.ExpiresAt
				};

				return bidToReturn;
			}
			catch (Exception)
			{
				// failed to create bid
				return null;
			}
		}

		public BidDT EditBid(BidEditDT bidEdit)
		{
			/*
			 * BidEditDT just has CustomerId, ProductId and Amount Properties (same as BidNewDT)
			 * this is to make it easy to follow when using the functions
			 */
			try
			{
				// retrieve the bid and new customer whos winning
				var customer = db.Customers.FirstOrDefault(c => c.Id == bidEdit.CustomerId);
				var bid = db.Bids.FirstOrDefault(b => b.ProductId == bidEdit.ProductId);

				// update the amount and the customer in the database
				bid.CurrentPrice = bidEdit.Amount;
				bid.Customer = customer;
				db.SubmitChanges();

				// return updated simplified bid
				BidDT toReturn = new BidDT
				{
					Amount = bid.CurrentPrice,
					ExpiresAt = bid.ExpiresAt
				};

				return toReturn;
			}
			catch (Exception)
			{
				// could not edit bid
				return null;
			}
		}

		public BidDT GetBid(int productId)
		{
			// get the bid by the product
			var bid = db.Bids.FirstOrDefault(b => b.ProductId == productId);

			// this is if the product is indeed in a bid
			if(bid != null)
			{
				// create BidDT to return simplied did dt
				BidDT toReturn = new BidDT
				{
					Id = bid.Id,
					CustomerId = bid.CustomerId,
					Amount = bid.CurrentPrice,
					ExpiresAt = bid.ExpiresAt
				};
				return toReturn;
			}
			return null;
		}
		public bool IsExpired(int productId)
		{
			// get the bid
			var bid = db.Bids.FirstOrDefault(b => b.ProductId == productId);
			if(bid.ExpiresAt < DateTime.Now)
			{
				bid.Expired = "true";
				db.SubmitChanges();
				return true;
			}
			else
			{
				return false;
			}
		}
		public bool isInBid(int productId)
		{
			var bid = db.Bids.FirstOrDefault(b => b.ProductId == productId);
			if(bid != null)
			{
				return true;
			}
			else
			{
				return false;
			}
		}

		public List<BidDT> GetBids()
		{
			return db.Bids.Where(b => b.Expired == null).OrderBy(b => b.ExpiresAt)
				.Select(bid => new BidDT 
				{ 
					Id = bid.Id,
					Amount = bid.CurrentPrice,
					ExpiresAt = bid.ExpiresAt,
					ProductId = bid.ProductId,
					CustomerId = bid.CustomerId
				}).ToList();
		}

		// Invoice actions

		public InvoiceDT MakeInvoice(int customerId)
		{
			try
			{
				// make invoice items and clear cart
				var cart = db.Carts.FirstOrDefault(c => c.CustomerId == customerId);

				// calc vat and total
				decimal vat = (decimal)cart.Total * (decimal)0.15;
				decimal grandTotal = (decimal)cart.Total + vat;

				// make an invoice for the customer
				Invoice invoice = new Invoice
				{
					CustomerId = customerId,
					Status = "Paid",
					CreatedAt = DateTime.Now,
					PaidAt = DateTime.Now,
					Shipping = 0,
					Total = cart.Total,
					VAT = vat,
					GrandTotal = grandTotal
				};
				db.Invoices.InsertOnSubmit(invoice);
				db.SubmitChanges();

				// simple invoice to return
				InvoiceDT retInvoice = new InvoiceDT
				{
					Id = invoice.Id,
					Total = (decimal)invoice.Total,
					GrandTotal = (decimal)invoice.GrandTotal,
					VAT = (decimal)invoice.VAT,
					Shipping = (decimal)invoice.Shipping,
					Items = new List<InvoiceItemDT>()
				};

				foreach (var item in cart.CartItems)
				{
					// create invoice item and assign to existing invoice and product
					InvoiceItem invoiceItem = new InvoiceItem
					{
						InvoiceId = invoice.Id,
						ProductId = item.ProductId,
						Price = item.Price
					};
					db.InvoiceItems.InsertOnSubmit(invoiceItem);
					db.SubmitChanges();

					// change product to sold
					var product = db.Products.FirstOrDefault(p => p.Id == item.ProductId);
					product.SoldAt = DateTime.Now;
					db.SubmitChanges();

					// Invoice item to return
					InvoiceItemDT retItem = new InvoiceItemDT
					{
						ProductName = product.Name,
						Price = item.Price
					};
					// add to invoice
					retInvoice.Items.Add(retItem);
				}
				ClearCart(customerId);
				return retInvoice;
			}
			catch (Exception ex)
			{
				return null;
			}
		}

		public List<InvoiceDT> GetInvoices(int customerId)
		{
			// get invoice items using invoice
			throw new NotImplementedException();
		}

		public InvoiceDT GetInvoice(int invoiceId)
		{
			Invoice invoice = db.Invoices.FirstOrDefault(i => i.Id == invoiceId);
			// simple invoice to return
			InvoiceDT retInvoice = new InvoiceDT
			{
				Id = invoice.Id,
				Total = (decimal)invoice.Total,
				GrandTotal = (decimal)invoice.GrandTotal,
				VAT = (decimal)invoice.VAT,
				Shipping = (decimal)invoice.Shipping,
				Items = new List<InvoiceItemDT>()
			};
			foreach (var item in invoice.InvoiceItems)
			{
				var product = db.Products.FirstOrDefault(p => p.Id == item.ProductId);
				// Invoice item to return
				InvoiceItemDT retItem = new InvoiceItemDT
				{
					ProductName = product.Name,
					Price = item.Price
				};
				// add to invoice
				retInvoice.Items.Add(retItem);
			}
			return retInvoice;
		}

		public void setAddress(int customerId, string streetAddress, string city, string province)
		{
			var user = db.Users.FirstOrDefault(u => u.Id == customerId);
			user.StreetAddress = streetAddress;
			user.City = city;
			user.Province = province;
			db.SubmitChanges();
		}

		
	}
}
