using System;
using System.Windows.Forms;
using PK14.DBCon;

namespace PK14
{
    public partial class FormShowJuri : Form
    {
        public FormShowJuri()
        {
            InitializeComponent();
        }

        private void FormShowJuri_Load(object sender, EventArgs e)
        {
            int number = 1;
            foreach (int i in MainForm.JuriList)
            {
                User user = DBConst.model.User.Find(i);
                UserControlJuri usercontr = new UserControlJuri();
                usercontr.Fill(user, number);
                flowLayoutPanel1.Controls.Add(usercontr);
                number++;
            }
        }
    }
}