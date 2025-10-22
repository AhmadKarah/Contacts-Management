using ContactsBuinessLayer;
using CountriesBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactsFormApp
{
    public partial class Form2 : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        int _ContactID;
        clsContact _Contact;
        public Form2(int ContactID)
        {
            InitializeComponent();
            _ContactID = ContactID;

            if ( _ContactID == -1 )
            {
                _Mode = enMode.AddNew;
            }
            else
            {
                _Mode = enMode.Update;
            }
        }

        private void _FillCountriesInComboBox()
        {
            DataTable dt = clsCountry.GetAllCountries();
            foreach (DataRow Row in dt.Rows)
            {
                cbCountries.Items.Add(Row["CountryName"]);
            }
        }

        private void _LoadData()
        {
            _FillCountriesInComboBox();
            cbCountries.SelectedIndex = 0;

            if (_Mode == enMode.AddNew)
            {
                lbMode.Text = "Add New Contact";
                _Contact = new clsContact();
                return;
            }

            _Contact = clsContact.Find(_ContactID);

            if (_Contact == null)
            {
                MessageBox.Show("This Form Will be closed because Contact not found");
                this.Close();
            }

            lbMode.Text = "Edit Contact: " + _ContactID;
            lbID.Text = _ContactID.ToString();
            tbFirstName.Text = _Contact.FirstName.ToString();
            tbLastName.Text = _Contact.LastName.ToString();
            tbEmail.Text = _Contact.Email.ToString();
            tbPhone.Text = _Contact.Phone.ToString();
            tbAddress.Text = _Contact.Address.ToString();
            DateOfBirth.Value = _Contact.DateOfBirth;

            if (_Contact.ImagePath != "")
            {
                pictureBox1.Load(_Contact.ImagePath);
            }
            linkRemove.Visible = (_Contact.ImagePath != "");
            cbCountries.SelectedIndex = cbCountries.FindString(clsCountry.Find(_ContactID).CountryName);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int CountryID = clsCountry.FindByName(cbCountries.Text).CountryID;
            _Contact.FirstName = tbFirstName.Text;
            _Contact.LastName = tbLastName.Text;
            _Contact.Email = tbEmail.Text;
            _Contact.Phone = tbPhone.Text;
            _Contact.Address = tbAddress.Text;
            _Contact.DateOfBirth = DateOfBirth.Value;
            _Contact.CountryID = CountryID;

            if (pictureBox1.ImageLocation != null)
            {
                _Contact.ImagePath = pictureBox1.ImageLocation;
            }
            else
            {
                _Contact.ImagePath = "";
            }

            if (_Contact.Save())
            {
                MessageBox.Show("Data Saved");
            }
            else
            {
                MessageBox.Show("Error");
            }

            _Mode = enMode.Update;
            lbMode.Text = "Edit Contact: " + _Contact.ID;
            lbID.Text = _Contact.ID.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void linkRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}
