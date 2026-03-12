using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Waterjet
{
    public partial class PartnerForm : Form
    {
        private Partner editingPartner = null;
        private List<PartnerType> allTypes;// если null — добавление
        private static readonly HttpClient httpClient = new HttpClient();
        public PartnerForm(Partner partner, List<PartnerType> types)
        {
            InitializeComponent();
            editingPartner = partner;
            allTypes = types;

            FillFields();
        }
        private void FillFields()
        {
            comboBoxPartner_type.DataSource = allTypes;
            comboBoxPartner_type.DisplayMember = "name";
            comboBoxPartner_type.ValueMember = "IdAsInt";

            if (editingPartner != null)
            {
                namePartner.Text = editingPartner.name;
                phonePartner.Text = editingPartner.phone;
                emailPartner.Text = editingPartner.email;
                addressPartner.Text = editingPartner.address;
                innPartner.Text = editingPartner.inn;

                comboBoxPartner_type.SelectedValue = allTypes
                    .FirstOrDefault(t => t.name == editingPartner.partner_type)?.IdAsInt ?? 0;
            }
            else
            {
                comboBoxPartner_type.SelectedIndex = 0; // первый тип по умолчанию
            }
        }

        private async void buttonSavePartner_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(namePartner.Text))
            {
                MessageBox.Show("Имя обязательно");
                return;
            }

            var partnerData = new
            {
                id = editingPartner?.id ?? 0,
                name = namePartner.Text,
                phone = phonePartner.Text,
                email = emailPartner.Text,
                address = addressPartner.Text,
                inn = innPartner.Text,
                partner_type_id = (int)comboBoxPartner_type.SelectedValue
            };

            string url = editingPartner == null
                ? "http://waterjet727.ru/Partners/CreatePartners.php"
                : "http://waterjet727.ru/Partners/UpdatePartners.php";

            var json = new StringContent(JsonSerializer.Serialize(partnerData), System.Text.Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(url, json);
            var result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                if (editingPartner == null)
                    MessageBox.Show("Партнер успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Партнер успешно изменён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void buttonExitPartner_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
