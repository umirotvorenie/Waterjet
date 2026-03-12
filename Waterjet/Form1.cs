using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
namespace Waterjet
{
    public partial class Form1 : Form
    {
        private List<PartnerType> partnerTypesCache = new List<PartnerType>();
        private static readonly HttpClient httpClient = new HttpClient();

        private Dictionary<string, Image> imageCache = new Dictionary<string, Image>();
        public Form1()
        {
            InitializeComponent();
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadPartnerTypesAsync();
        }
        private async void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                LoadPartners();
            }
            if (tabControl1.SelectedIndex == 1)
            {
                
            }
        }

        /// КОНТРАГЕНТЫ
        // Подгружаем типы контрагентов
        private async Task LoadPartnerTypesAsync()
        {
            partnerTypesCache = await GetPartnerTypesAsync(); // твой метод GetPartnerTypesAsync
        }
        //Получаем типы контрагентов с хостинга
        private async Task<List<PartnerType>> GetPartnerTypesAsync()
        {
            string url = "http://waterjet727.ru/Partners/ReadPartnerTypes.php"; // скрипт, который возвращает JSON
            string json = await httpClient.GetStringAsync(url);
            return System.Text.Json.JsonSerializer.Deserialize<List<PartnerType>>(json);
        }
        //Получаем контрагентов с хостинга
        private async Task<List<Partner>> GetPartnersAsync()
        {
            string url = "http://waterjet727.ru/Partners/ReadPartners.php";
            string json = await httpClient.GetStringAsync(url);
            return JsonConvert.DeserializeObject<List<Partner>>(json);
        }
        //Вывод контрагентов в dataGridView
        private async void LoadPartners()
        {
            dataGridViewPartners.Rows.Clear();
            var partners = await GetPartnersAsync();
            foreach (var p in partners)
            {
                string display = $"{p.name}\n{p.phone}\n{p.email}\n{p.address}\n{p.inn}\n{p.partner_type}";
                dataGridViewPartners.Rows.Add(display, p.id);
            }
        }
        //Удалить контрангета
        private async Task<bool> DeletePartnerAsync(int id)
        {
            string url = $"http://waterjet727.ru/Partners/DeletePartners.php?id={id}";
            HttpResponseMessage response = await httpClient.GetAsync(url);
            string result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Партнер успешно удалён!");
                return true;
            }
            else
            {
                MessageBox.Show("Ошибка при удалении: " + result);
                return false;
            }
        }
        private async void buttonDeletePartner_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow == null)
            {
                MessageBox.Show("Сначала выберите строку!");
                return;
            }

            // Получаем ID из скрытой колонки
            int id = Convert.ToInt32(dataGridViewPartners.CurrentRow.Cells["id"].Value);

            var confirm = MessageBox.Show("Вы точно хотите удалить этого партнера?", "Подтверждение", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                bool deleted = await DeletePartnerAsync(id);
                if (deleted)
                {
                    // Удаляем строку из DataGridView
                    dataGridViewPartners.Rows.Remove(dataGridViewPartners.CurrentRow);
                }
            }
        }

        private void buttonAddPartner_Click(object sender, EventArgs e)
        {
            this.Hide(); // скрываем Form1
            var partnerForm = new PartnerForm(null, partnerTypesCache);
            if (partnerForm.ShowDialog() == DialogResult.OK)
            {
                LoadPartners(); // обновляем DataGridView после закрытия
            }
            this.Show();
        }
        private void dataGridViewPartners_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewPartners.CurrentRow == null) return;

            int id = Convert.ToInt32(dataGridViewPartners.CurrentRow.Cells["id"].Value);
            string[] lines = dataGridViewPartners.CurrentRow.Cells["info"].Value.ToString().Split('\n');

            var partner = new Partner
            {
                id = id,
                name = lines[0],
                phone = lines[1],
                email = lines[2],
                address = lines[3],
                inn = lines[4],
                partner_type = lines[5]
            };

            this.Hide();
            var partnerForm = new PartnerForm(partner, partnerTypesCache);
            if (partnerForm.ShowDialog() == DialogResult.OK)
            {
                LoadPartners(); // обновляем таблицу
            }
            this.Show();
        }
        //Просто обновляем таблицу
        private void buttonUpdatePartner_Click(object sender, EventArgs e)
        {
            LoadPartners();
        }

        ///СОТРУДНИКИ     
        private void dataGridViewEmployees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void buttonAddEmployee_Click(object sender, EventArgs e)
        {
        }
    }
    public class Partner
    {
        public int id { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string address { get; set; }
        public string inn { get; set; }
        public string partner_type { get; set; }
    }
    public class PartnerType
    {
        public string id { get; set; }
        public string name { get; set; }
        public int IdAsInt => int.TryParse(id, out var val) ? val : 0;
        public override string ToString() => name;
    }
 

}
