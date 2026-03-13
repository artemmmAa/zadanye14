using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using zadanye14.DBCon;
using System.Text.Json;

namespace zadanye14
{
    public partial class FormAddActivity : Form
    {
        public FormAddActivity()
        {
            InitializeComponent();
        }

        private List<int> Id_Juri = new List<int>();

        private void FormAddActivity_Load(object sender, EventArgs e)
        {
            eventBindingSource.DataSource = DBConst.model.Event.ToList();

            usersBindingSource.DataSource = DBConst.model.User.Where(x => x.RoleID == 1).ToList();
            bindingSource2.DataSource = DBConst.model.User.Where(x => x.RoleID == 2).ToList();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonAdd_New_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBoxTitle.Text))
            {
                MessageBox.Show("Заполните поле 'Название'");
                return;
            }
            try
            {
                Convert.ToInt32(textBoxDay.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле день должно стоять целочисленное значение!");
                return;
            }
            if (Id_Juri.Count <= 0)
            {
                MessageBox.Show("Добавьте хотя бы одного члена жюри");
                return;
            }

            Activity activity = new Activity();
            activity.Title = textBoxTitle.Text;
            activity.EventPlanID = (int)comboBox_eventPlan.SelectedValue;
            activity.Day = Convert.ToInt32(textBoxDay.Text);
            activity.StartedAt = dateTimePicker.Value.TimeOfDay;
            activity.ModeratorID = (int)comboBoxModerator.SelectedValue;
            activity.GroupsJury = JsonSerializer.Serialize(Id_Juri);

            DBConst.model.Activity.Add(activity);
            try
            {
                DBConst.model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            Close();
        }

        private void buttonAdd_Juri_Click(object sender, EventArgs e)
        {
            int id = (int)comboBoxJuri.SelectedValue;
            if (!Id_Juri.Contains(id))
            {
                Id_Juri.Add(id);
                MessageBox.Show($"Пользователь с ID - {comboBoxJuri.SelectedValue} добавлен");
                return;
            }
            MessageBox.Show("Нельзя добавить одного и того же Жюри");
        }

        
    }
}
