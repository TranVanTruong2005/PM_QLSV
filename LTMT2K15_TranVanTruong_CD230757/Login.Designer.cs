
namespace LTMT2K15_TranVanTruong_CD230757
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_TK = new System.Windows.Forms.Button();
            this.btn_MK = new System.Windows.Forms.Button();
            this.text_TK = new System.Windows.Forms.TextBox();
            this.text_MK = new System.Windows.Forms.TextBox();
            this.btn_DN = new System.Windows.Forms.Button();
            this.check = new System.Windows.Forms.CheckBox();
            this.btn_Thoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_TK
            // 
            this.btn_TK.Location = new System.Drawing.Point(40, 127);
            this.btn_TK.Name = "btn_TK";
            this.btn_TK.Size = new System.Drawing.Size(75, 23);
            this.btn_TK.TabIndex = 0;
            this.btn_TK.Text = "button1";
            this.btn_TK.UseVisualStyleBackColor = true;
            this.btn_TK.Click += new System.EventHandler(this.btn_TK_Click);
            // 
            // btn_MK
            // 
            this.btn_MK.Location = new System.Drawing.Point(40, 176);
            this.btn_MK.Name = "btn_MK";
            this.btn_MK.Size = new System.Drawing.Size(75, 22);
            this.btn_MK.TabIndex = 1;
            this.btn_MK.Text = "button2";
            this.btn_MK.UseVisualStyleBackColor = true;
            this.btn_MK.Click += new System.EventHandler(this.btn_MK_Click);
            // 
            // text_TK
            // 
            this.text_TK.Location = new System.Drawing.Point(179, 128);
            this.text_TK.Name = "text_TK";
            this.text_TK.Size = new System.Drawing.Size(100, 22);
            this.text_TK.TabIndex = 2;
            this.text_TK.TextChanged += new System.EventHandler(this.text_TK_TextChanged);
            // 
            // text_MK
            // 
            this.text_MK.Location = new System.Drawing.Point(179, 176);
            this.text_MK.Name = "text_MK";
            this.text_MK.Size = new System.Drawing.Size(100, 22);
            this.text_MK.TabIndex = 3;
            // 
            // btn_DN
            // 
            this.btn_DN.Location = new System.Drawing.Point(179, 244);
            this.btn_DN.Name = "btn_DN";
            this.btn_DN.Size = new System.Drawing.Size(75, 23);
            this.btn_DN.TabIndex = 4;
            this.btn_DN.Text = "button1";
            this.btn_DN.UseVisualStyleBackColor = true;
            this.btn_DN.Click += new System.EventHandler(this.btn_DN_Click);
            this.btn_DN.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_DN_KeyDown);
            // 
            // check
            // 
            this.check.AutoSize = true;
            this.check.Location = new System.Drawing.Point(253, 176);
            this.check.Name = "check";
            this.check.Size = new System.Drawing.Size(98, 21);
            this.check.TabIndex = 5;
            this.check.Text = "checkBox1";
            this.check.UseVisualStyleBackColor = true;
            this.check.CheckedChanged += new System.EventHandler(this.check_CheckedChanged);
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.Location = new System.Drawing.Point(317, 244);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(75, 23);
            this.btn_Thoat.TabIndex = 6;
            this.btn_Thoat.Text = "button1";
            this.btn_Thoat.UseVisualStyleBackColor = true;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(616, 435);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.check);
            this.Controls.Add(this.btn_DN);
            this.Controls.Add(this.text_MK);
            this.Controls.Add(this.text_TK);
            this.Controls.Add(this.btn_MK);
            this.Controls.Add(this.btn_TK);
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng Nhập";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_TK;
        private System.Windows.Forms.Button btn_MK;
        private System.Windows.Forms.TextBox text_TK;
        private System.Windows.Forms.TextBox text_MK;
        private System.Windows.Forms.Button btn_DN;
        private System.Windows.Forms.CheckBox check;
        private System.Windows.Forms.Button btn_Thoat;
    }
}

