namespace TasksApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtSum;
        private System.Windows.Forms.Button btnDiscount;
        private System.Windows.Forms.Label lblDiscountResult;

        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnCheckPassword;
        private System.Windows.Forms.Label lblPasswordResult;

        private System.Windows.Forms.TextBox txtTemp;
        private System.Windows.Forms.Button btnCtoF;
        private System.Windows.Forms.Button btnFtoC;
        private System.Windows.Forms.Label lblTempResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtSum = new System.Windows.Forms.TextBox();
            this.btnDiscount = new System.Windows.Forms.Button();
            this.lblDiscountResult = new System.Windows.Forms.Label();

            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnCheckPassword = new System.Windows.Forms.Button();
            this.lblPasswordResult = new System.Windows.Forms.Label();

            this.txtTemp = new System.Windows.Forms.TextBox();
            this.btnCtoF = new System.Windows.Forms.Button();
            this.btnFtoC = new System.Windows.Forms.Button();
            this.lblTempResult = new System.Windows.Forms.Label();

            this.SuspendLayout();

            txtSum.Location = new System.Drawing.Point(30, 30);
            txtSum.Size = new System.Drawing.Size(150, 23);

            btnDiscount.Location = new System.Drawing.Point(200, 30);
            btnDiscount.Text = "Рассчитать скидку";
            btnDiscount.Click += new System.EventHandler(this.btnDiscount_Click);

            lblDiscountResult.Location = new System.Drawing.Point(30, 60);
            lblDiscountResult.Size = new System.Drawing.Size(300, 23);

            txtPassword.Location = new System.Drawing.Point(30, 110);
            txtPassword.Size = new System.Drawing.Size(150, 23);
            txtPassword.UseSystemPasswordChar = true;

            btnCheckPassword.Location = new System.Drawing.Point(200, 110);
            btnCheckPassword.Text = "Проверить пароль";
            btnCheckPassword.Click += new System.EventHandler(this.btnCheckPassword_Click);

            lblPasswordResult.Location = new System.Drawing.Point(30, 140);
            lblPasswordResult.Size = new System.Drawing.Size(300, 23);

            txtTemp.Location = new System.Drawing.Point(30, 190);
            txtTemp.Size = new System.Drawing.Size(150, 23);

            btnCtoF.Location = new System.Drawing.Point(200, 190);
            btnCtoF.Text = "C → F";
            btnCtoF.Click += new System.EventHandler(this.btnCtoF_Click);

            btnFtoC.Location = new System.Drawing.Point(280, 190);
            btnFtoC.Text = "F → C";
            btnFtoC.Click += new System.EventHandler(this.btnFtoC_Click);

            lblTempResult.Location = new System.Drawing.Point(30, 220);
            lblTempResult.Size = new System.Drawing.Size(300, 23);

            this.ClientSize = new System.Drawing.Size(420, 280);
            this.Controls.Add(txtSum);
            this.Controls.Add(btnDiscount);
            this.Controls.Add(lblDiscountResult);

            this.Controls.Add(txtPassword);
            this.Controls.Add(btnCheckPassword);
            this.Controls.Add(lblPasswordResult);

            this.Controls.Add(txtTemp);
            this.Controls.Add(btnCtoF);
            this.Controls.Add(btnFtoC);
            this.Controls.Add(lblTempResult);

            this.Text = "Задачи 2";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}