using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Practika_13_.FolderModel;
using System.Text.RegularExpressions;

namespace Practika_13_
{
    public partial class FormAddUsers : Form
    {
        public FormAddUsers()
        {
            InitializeComponent();
        }
        ModelEF model = new ModelEF();
        private void FormAddUsers_Load(object sender, EventArgs e)
        {
            bindingSourceRole.DataSource = model.Roles.ToList();

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Regex reg = new Regex(@"^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,6}$", RegexOptions.IgnoreCase);

            if(!reg.IsMatch(textBoxEmail.Text)) 
            {
                MessageBox.Show("Почта не соответствует требованиям!");
                return;
            }
            if(!textBoxPassword.Text.Equals(textBoxPassword2.Text))
            {
                MessageBox.Show("Пароли не совпадают!");
            }
            if(String.IsNullOrWhiteSpace(textBoxLogin.Text) ||
                String.IsNullOrWhiteSpace(textBoxPassword.Text) ||
                String.IsNullOrWhiteSpace(textBoxFirstName.Text) ||
                String.IsNullOrWhiteSpace(textBoxSecondName.Text) ||
                !maskedTextBox1.MaskCompleted)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            Users users = new Users();
            users.ID = 0;
            users.Login = textBoxLogin.Text;
            users.Password = textBoxPassword.Text;
            users.Email = textBoxEmail.Text;
            users.Phone = maskedTextBox1.Text;
            users.First_Name = textBoxFirstName.Text;
            users.Second_Name = textBoxSecondName.Text;
            users.RoleID = (int)comboBoxRoleID.SelectedValue;
            users.Gender = radioButtonMen.Checked ? "Мужской" : "Женский";
            try
            {
                model.Users.Add(users);
                model.SaveChanges();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
            }
            MessageBox.Show("Данные добавленны!");
            Close();

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
