using LabWork8_Kunev_Anton.FolderModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace LabWork8_Kunev_Anton
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        Model1 database = new Model1();

        List<Pavilion> pavilions = new List<Pavilion>();

        List<Pavilion> PavilionsChange = new List<Pavilion>();

        List<string> pavilionsProp = new List<string>();

        private void loadStartData()
        {
            pavilionBindingSource.DataSource = PavilionsChange;
        }

        private void LoadDataCombo()
        {
            pavilionsProp = typeof(Pavilion).GetProperties().Select(x => x.Name).ToList();
            pavilionsProp.RemoveRange(pavilionsProp.Count - 2, 2);
            comboBoxOrderBy.DataSource = pavilionsProp;
            comboBoxOrderBy.SelectedIndex = 0;
        }

        private void LoadOrder()
        {
            if (comboBoxOrderBy.SelectedItem == null) return;

            PavilionsChange = checkBoxDesc.Checked ?
                PavilionsChange.OrderByDescending(p => p.GetType().GetProperties().
                First(x => x.Name == comboBoxOrderBy.SelectedItem.ToString()).GetValue(p)).ToList()
                : PavilionsChange.OrderBy(p => p.GetType().GetProperties().
                First(x => x.Name == comboBoxOrderBy.SelectedItem.ToString()).GetValue(p)).ToList();
            loadStartData();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            PavilionsChange = pavilions = database.Pavilion.ToList();
            loadStartData();
            LoadDataCombo();
        }

        private void Data_changes(object sender, EventArgs e)
        {
            LoadOrder();
        }

        private void textBoxStatus_TextChanged(object sender, EventArgs e)
        {
            string filter = textBoxStatus.Text.ToLower();
            PavilionsChange = pavilions.Where(p => pavilionsProp.Any(prop =>
            {
                object value = p.GetType().GetProperties()
                    .First(x => x.Name == prop)
                    .GetValue(p);

                return value != null && value.ToString().ToLower().Contains(filter);
            })).ToList();
            LoadOrder();
        }
    }
}

