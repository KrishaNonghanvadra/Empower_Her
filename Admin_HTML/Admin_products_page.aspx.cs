
using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Empower_Her_1.Admin_HTML
{
    public partial class Admin_products_page : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProducts();
            }
        }

        // DISPLAY AND SEARCH PRODUCTS
        private void BindProducts()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
                    SELECT ProductId, ProductName, Category, ImageUrl,
                           Price, SellerId, Status
                    FROM Products
                    WHERE
                        ProductName LIKE @Search
                        OR Category LIKE @Search
                        OR CAST(SellerId AS NVARCHAR(20)) LIKE @Search
                        OR Status LIKE @Search
                    ORDER BY ProductId DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@Search", "%" + txtSearch.Text.Trim() + "%");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        gvProducts.DataSource = dt;
                        gvProducts.DataBind();
                    }
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindProducts();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindProducts();
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindProducts();
        }

        // OPEN ADD PRODUCT FORM
        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            ClearForm();

            litModalTitle.Text = "Add Product";
            btnSaveProduct.Text = "Save Product";

            SetFormEnabled(true);
            pnlProductModal.Visible = true;
        }

        // SAVE NEW PRODUCT OR UPDATE EXISTING PRODUCT
        protected void btnSaveProduct_Click(object sender, EventArgs e)
        {
            pnlProductModal.Visible = true;

            Page.Validate("ProductForm");

            if (!Page.IsValid)
                return;

            string name = txtProductName.Text.Trim();
            string category = txtCategory.Text.Trim();
            string sellerText = txtSeller.Text.Trim();
            string status = ddlStatus.SelectedValue;

            decimal price;
            int sellerId;

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out price) || price < 0 || price > 99999999.99m)
            {
                lblProductMessage.Text = "Enter a valid price.";
                return;
            }

            if (!int.TryParse(sellerText, out sellerId) || sellerId <= 0)
            {
                lblProductMessage.Text = "Enter a valid Seller ID.";
                return;
            }

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(category))
            {
                lblProductMessage.Text = "Please fill in all required fields.";
                return;
            }

            string imageUrl = null;
            if (fuProductImage.HasFile)
            {
                if (fuProductImage.PostedFile.ContentLength > 10 * 1024 * 1024)
                {
                    lblProductMessage.Text = "Product images must be 10 MB or smaller.";
                    return;
                }

                string extension = Path.GetExtension(fuProductImage.FileName).ToLowerInvariant();
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (Array.IndexOf(allowedExtensions, extension) < 0)
                {
                    lblProductMessage.Text = "Choose a JPG, PNG, GIF or WEBP image.";
                    return;
                }

                string imageFolder = Server.MapPath("~/User_Images/Products/");
                try
                {
                    Directory.CreateDirectory(imageFolder);
                    string fileName = Guid.NewGuid().ToString("N") + extension;
                    fuProductImage.SaveAs(Path.Combine(imageFolder, fileName));
                    imageUrl = "~/User_Images/Products/" + fileName;
                }
                catch (IOException)
                {
                    lblProductMessage.Text = "The image could not be saved. Please try again.";
                    return;
                }
                catch (UnauthorizedAccessException)
                {
                    lblProductMessage.Text = "The server does not have permission to save product images.";
                    return;
                }
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    if (string.IsNullOrWhiteSpace(hfProductId.Value))
                    {
                        // INSERT NEW PRODUCT
                        string query = @"
                            INSERT INTO Products
                            (ProductName, Category, Price, ImageUrl, SellerId, Status)
                            VALUES
                            (@Name, @Category, @Price, @ImageUrl, @SellerId, @Status)";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            AddProductParameters(
                                cmd, name, category, price, sellerId, status, imageUrl);

                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // UPDATE EXISTING PRODUCT
                        int productId;

                        if (!int.TryParse(hfProductId.Value, out productId))
                        {
                            lblProductMessage.Text = "Invalid product ID.";
                            return;
                        }

                        string query = @"
                            UPDATE Products
                            SET ProductName = @Name,
                                Category = @Category,
                                Price = @Price,
                                ImageUrl = COALESCE(@ImageUrl, ImageUrl),
                                SellerId = @SellerId,
                                Status = @Status
                            WHERE ProductId = @ProductId";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            AddProductParameters(
                                cmd, name, category, price, sellerId, status, imageUrl);

                            cmd.Parameters.AddWithValue("@ProductId", productId);

                            int rows = cmd.ExecuteNonQuery();

                            if (rows == 0)
                            {
                                lblProductMessage.Text = "Product not found.";
                                return;
                            }
                        }
                    }
                }

                pnlProductModal.Visible = false;
                ClearForm();
                BindProducts();
            }
            catch (SqlException ex)
            {
                lblProductMessage.Text =
                    "Database error: " + ex.Message;
            }
        }

        // COMMON SQL PARAMETERS
        private void AddProductParameters(
            SqlCommand cmd,
            string name,
            string category,
            decimal price,
            int sellerId,
            string status,
            string imageUrl)
        {
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = name;

            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = category;

            cmd.Parameters.Add("@ImageUrl", SqlDbType.NVarChar, 500).Value =
                (object)imageUrl ?? DBNull.Value;

            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price;
            cmd.Parameters["@Price"].Precision = 10;
            cmd.Parameters["@Price"].Scale = 2;

            cmd.Parameters.Add("@SellerId", SqlDbType.Int).Value = sellerId;

            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = status;
        }

        // VIEW OR EDIT PRODUCT
        protected void gvProducts_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            int productId;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out productId))
                return;

            if (e.CommandName == "ViewProduct")
            {
                LoadProduct(productId);

                litModalTitle.Text = "Product Details";
                SetFormEnabled(false);

                pnlProductModal.Visible = true;
            }
            else if (e.CommandName == "EditProduct")
            {
                LoadProduct(productId);

                litModalTitle.Text = "Edit Product";
                btnSaveProduct.Text = "Update Product";

                SetFormEnabled(true);
                pnlProductModal.Visible = true;
            }
            else if (e.CommandName == "DeleteProduct")
            {
                DeleteProduct(productId);
            }
        }

        // LOAD PRODUCT FROM DATABASE
        private void LoadProduct(int productId)
        {
            ClearForm();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
                    SELECT ProductId, ProductName, Category, ImageUrl,
                           Price, SellerId, Status
                    FROM Products
                    WHERE ProductId = @ProductId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ProductId", productId);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfProductId.Value =
                                reader["ProductId"].ToString();

                            txtProductName.Text =
                                reader["ProductName"].ToString();

                            txtCategory.Text =
                                reader["Category"].ToString();

                            txtPrice.Text = Convert.ToDecimal(
                                reader["Price"]).ToString(
                                    "0.00", CultureInfo.InvariantCulture);

                            txtSeller.Text =
                                reader["SellerId"].ToString();

                            string imageUrl = reader["ImageUrl"] == DBNull.Value
                                ? null
                                : reader["ImageUrl"].ToString();
                            imgProduct.ImageUrl = ResolveUrl(
                                string.IsNullOrWhiteSpace(imageUrl)
                                    ? "~/User_Images/no_image.svg"
                                    : imageUrl);
                            imgProduct.Visible = true;

                            string status = reader["Status"].ToString();

                            if (ddlStatus.Items.FindByValue(status) != null)
                            {
                                ddlStatus.SelectedValue = status;
                            }
                        }
                        else
                        {
                            lblProductMessage.Text = "Product not found.";
                        }
                    }
                }
            }
        }

        // DELETE PRODUCT FROM DATABASE
        private void DeleteProduct(int productId)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"
                        DELETE FROM Products
                        WHERE ProductId = @ProductId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ProductId", productId);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                BindProducts();
            }
            catch (SqlException ex)
            {
                lblProductMessage.Text =
                    "Unable to delete product: " + ex.Message;
            }
        }

        // CANCEL FORM
        protected void btnCancelProduct_Click(object sender, EventArgs e)
        {
            pnlProductModal.Visible = false;
            ClearForm();
        }

        // CLEAR ALL FIELDS
        private void ClearForm()
        {
            hfProductId.Value = "";

            txtProductName.Text = "";
            txtCategory.Text = "";
            txtPrice.Text = "";
            txtSeller.Text = "";

            imgProduct.ImageUrl = ResolveUrl("~/User_Images/no_image.svg");
            imgProduct.Visible = false;

            lblProductMessage.Text = "";

            if (ddlStatus.Items.FindByValue("Pending") != null)
            {
                ddlStatus.SelectedValue = "Pending";
            }

            btnSaveProduct.Visible = true;
        }

        // ENABLE OR DISABLE FORM
        private void SetFormEnabled(bool enabled)
        {
            txtProductName.Enabled = enabled;
            txtCategory.Enabled = enabled;
            txtPrice.Enabled = enabled;
            txtSeller.Enabled = enabled;
            ddlStatus.Enabled = enabled;
            fuProductImage.Enabled = enabled;

            btnSaveProduct.Visible = enabled;
        }
    }
}
