namespace LISTBOX
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbcontinente.Items.Add("America");
            cmbcontinente.Items.Add("Europa");
            cmbcontinente.Items.Add("Asia");
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (cmbcontinente.SelectedIndex == -1)
            {
                MessageBox.Show("Debe selecciona un continente",
                    "uso de listbox");
                return;
            }


            istpais.Items.Clear();
            switch (cmbcontinente.SelectedItem.ToString())
            {
                case "America":
                    istpais.Items.Add("Honduras");
                    istpais.Items.Add("Brasil");
                    istpais.Items.Add("Canada");
                    break;

                case "Europa":
                    istpais.Items.Add("España");
                    istpais.Items.Add("Italia");
                    istpais.Items.Add("Suiza");
                    break;

                case "Asia":
                    istpais.Items.Add("Japan");
                    istpais.Items.Add("China");
                    istpais.Items.Add("India");
                    break;

            }

        }
        

        private void btnborrar_Click(object sender, EventArgs e)
        {
            istpais.Items.Clear();
            istlista.Items.Clear();
        }

        private void btncargar_Click(object sender, EventArgs e)
        {
            if (istpais.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un pais",
                    "Uso de listbox");
                return;
            }
            string pais = istpais.SelectedIndex.ToString();
            istlista.Items.Add(pais);
            istpais.Items.Remove(pais);
        }

        private void cmbcontinente_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
