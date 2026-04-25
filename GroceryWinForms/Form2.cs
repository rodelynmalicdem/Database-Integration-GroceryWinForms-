using GroceryWinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GroceryWinForms
{
    public partial class Form2 : Form
    {
        GroceryDbEntities db = new GroceryDbEntities();

        DataGridView dgv;
        TextBox txtName;
        ComboBox cmbCategory;
        TextBox txtPrice;

        Button btnAdd;
        Button btnEdit;
        Button btnUpdate;
        Button btnDelete;
        Button btnReload;

        int selectedId = 0;

        public Form2()
        {
            // InitializeComponent(); ❌ REMOVE THIS
            BuildUI();
            LoadCategories();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Grocery Management";
            this.Size = new Size(800, 500);

            // ===== DATAGRID =====
            dgv = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(740, 200),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.CellClick += dgv_CellClick;
            this.Controls.Add(dgv);

            // ===== LABELS =====
            this.Controls.Add(new Label { Text = "Product Name", Location = new Point(20, 220) });
            this.Controls.Add(new Label { Text = "Category", Location = new Point(240, 220) });
            this.Controls.Add(new Label { Text = "Price", Location = new Point(460, 220) });

            // ===== INPUTS =====
            txtName = new TextBox { Location = new Point(20, 240), Width = 200 };
            this.Controls.Add(txtName);

            cmbCategory = new ComboBox
            {
                Location = new Point(240, 240),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(cmbCategory);

            txtPrice = new TextBox { Location = new Point(460, 240), Width = 200 };
            this.Controls.Add(txtPrice);

            // ===== BUTTONS =====
            btnAdd = new Button { Text = "Add", Location = new Point(20, 300) };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            btnEdit = new Button { Text = "Edit", Location = new Point(120, 300) };
            btnEdit.Click += BtnEdit_Click;
            this.Controls.Add(btnEdit);

            btnUpdate = new Button { Text = "Update", Location = new Point(220, 300) };
            btnUpdate.Click += BtnUpdate_Click;
            this.Controls.Add(btnUpdate);

            btnDelete = new Button { Text = "Delete", Location = new Point(340, 300) };
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            btnReload = new Button { Text = "Reload", Location = new Point(460, 300) };
            btnReload.Click += (s, e) => LoadData();
            this.Controls.Add(btnReload);
        }

        // ===== LOAD DATA =====
        private void LoadData()
        {
            var data = db.GroceryItemTs
                .Select(x => new
                {
                    x.ProductId,
                    x.ProdName,
                    CategoryName = x.CategoryT.CategoryName,
                    CategoryDescription = x.CategoryT.CategoryDescription,
                    x.Price
                })
                .ToList();

            dgv.DataSource = data;

            dgv.Columns["ProdName"].HeaderText = "Product Name";
            dgv.Columns["CategoryName"].HeaderText = "Category";
            dgv.Columns["CategoryDescription"].HeaderText = "Description";
        }

        // ===== LOAD CATEGORY =====
        private void LoadCategories()
        {
            var categories = db.CategoryTs.ToList();

            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "CategoryName"; // adjust if needed
            cmbCategory.ValueMember = "CategoryId";
        }

        //Add
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var grocery = new GroceryItemT
            {
                ProdName = txtName.Text,
                CategoryId = (int)cmbCategory.SelectedValue,
                Price = decimal.Parse(txtPrice.Text)
            };

            db.GroceryItemTs.Add(grocery);
            db.SaveChanges();
            LoadData();
            ClearFields();
        }

        //Edit
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow != null)
            {
                selectedId = Convert.ToInt32(dgv.CurrentRow.Cells[0].Value);

                txtName.Text = dgv.CurrentRow.Cells[1].Value.ToString();
                cmbCategory.SelectedValue = dgv.CurrentRow.Cells[2].Value;
                txtPrice.Text = dgv.CurrentRow.Cells[3].Value.ToString();
            }
        }

        //Update
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            var item = db.GroceryItemTs.Find(selectedId);
            if (item != null)
            {
                item.ProdName = txtName.Text;
                item.CategoryId = (int)cmbCategory.SelectedValue;
                item.Price = decimal.Parse(txtPrice.Text);

                db.SaveChanges();
                LoadData();
                ClearFields();
            }
        }

        //Delete
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            var item = db.GroceryItemTs.Find(selectedId);
            if (item != null)
            {
                db.GroceryItemTs.Remove(item);
                db.SaveChanges();
                LoadData();
                ClearFields();
            }
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells[0].Value);

                txtName.Text = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
                cmbCategory.SelectedValue = dgv.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtPrice.Text = dgv.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPrice.Clear();
            cmbCategory.SelectedIndex = 0;
            selectedId = 0;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}