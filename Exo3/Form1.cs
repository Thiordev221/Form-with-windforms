namespace Exo3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void chkNom_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNom.Checked && !string.IsNullOrWhiteSpace(txtNom.Text))
            {
                txtResultat.AppendText(txtNom.Text + Environment.NewLine);
            }

            if (!chkNom.Checked)
            {
                if (txtResultat.Text.Contains(txtNom.Text))
                {
                    txtResultat.Text = txtResultat.Text.Replace(txtNom.Text + Environment.NewLine, "");
                }
            }
        }

        private void chkPrenom_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPrenom.Checked && !string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                txtResultat.AppendText(txtPrenom.Text + Environment.NewLine);
            }

            if (!chkPrenom.Checked)
            {
                if (txtResultat.Text.Contains(txtPrenom.Text))
                {
                    txtResultat.Text = txtResultat.Text.Replace(txtPrenom.Text + Environment.NewLine, "");
                }
            }
        }

        private void chkLieuNaiss_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLieuNaiss.Checked && !string.IsNullOrWhiteSpace(txtLieuNaiss.Text))
            {
                txtResultat.AppendText(txtLieuNaiss.Text + Environment.NewLine);
            }

            if (!chkLieuNaiss.Checked)
            {
                if (txtResultat.Text.Contains(txtLieuNaiss.Text))
                {
                    txtResultat.Text = txtResultat.Text.Replace(txtLieuNaiss.Text + Environment.NewLine, "");
                }
            }
        }

        private void chkDateNaiss_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDateNaiss.Checked && !string.IsNullOrWhiteSpace(txtDateNaiss.Text))
            {
                txtResultat.AppendText(txtDateNaiss.Text + Environment.NewLine);
            }

            if (!chkDateNaiss.Checked)
            {
                if (txtResultat.Text.Contains(txtDateNaiss.Text))
                {
                    txtResultat.Text = txtResultat.Text.Replace(txtDateNaiss.Text + Environment.NewLine, "");
                }
            }
        }

        private void chkTel_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTel.Checked && !string.IsNullOrWhiteSpace(txtTel.Text))
            {
                txtResultat.AppendText(txtTel.Text + Environment.NewLine);
            }

            if (!chkTel.Checked)
            {
                if (txtResultat.Text.Contains(txtTel.Text))
                {
                    txtResultat.Text = txtResultat.Text.Replace(txtTel.Text + Environment.NewLine, "");
                }
            }
        }
    }
}
