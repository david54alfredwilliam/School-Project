namespace HotelManagmentProject
{
    partial class DeleteTeacher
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
            this.btnOk = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.DVGTeacherInfo = new System.Windows.Forms.DataGridView();
            this.lbllastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.gbDeleteMethod = new System.Windows.Forms.GroupBox();
            this.rbDeleteByName = new System.Windows.Forms.RadioButton();
            this.rbDeleteByID = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DVGTeacherInfo)).BeginInit();
            this.gbDeleteMethod.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.PaleGreen;
            this.btnOk.FlatAppearance.BorderSize = 0;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOk.Location = new System.Drawing.Point(464, 257);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(289, 36);
            this.btnOk.TabIndex = 23;
            this.btnOk.Text = "Ok";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.OrangeRed;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(306, 379);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(240, 43);
            this.btnDelete.TabIndex = 22;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // DVGTeacherInfo
            // 
            this.DVGTeacherInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DVGTeacherInfo.Location = new System.Drawing.Point(59, 299);
            this.DVGTeacherInfo.Name = "DVGTeacherInfo";
            this.DVGTeacherInfo.Size = new System.Drawing.Size(694, 74);
            this.DVGTeacherInfo.TabIndex = 21;
            // 
            // lbllastName
            // 
            this.lbllastName.AutoSize = true;
            this.lbllastName.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllastName.Location = new System.Drawing.Point(459, 208);
            this.lbllastName.Name = "lbllastName";
            this.lbllastName.Size = new System.Drawing.Size(124, 25);
            this.lbllastName.TabIndex = 20;
            this.lbllastName.Text = "Last Name :";
            this.lbllastName.Visible = false;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(592, 213);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(161, 20);
            this.txtLastName.TabIndex = 19;
            this.txtLastName.Visible = false;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(592, 160);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(161, 20);
            this.txtFirstName.TabIndex = 18;
            this.txtFirstName.Visible = false;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(592, 112);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(161, 20);
            this.txtID.TabIndex = 17;
            this.txtID.Visible = false;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(459, 157);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(127, 25);
            this.lblFirstName.TabIndex = 16;
            this.lblFirstName.Text = "First Name :";
            this.lblFirstName.Visible = false;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(459, 107);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(48, 25);
            this.lblID.TabIndex = 15;
            this.lblID.Text = "ID :";
            this.lblID.Visible = false;
            // 
            // gbDeleteMethod
            // 
            this.gbDeleteMethod.Controls.Add(this.rbDeleteByName);
            this.gbDeleteMethod.Controls.Add(this.rbDeleteByID);
            this.gbDeleteMethod.Location = new System.Drawing.Point(53, 188);
            this.gbDeleteMethod.Name = "gbDeleteMethod";
            this.gbDeleteMethod.Size = new System.Drawing.Size(329, 45);
            this.gbDeleteMethod.TabIndex = 14;
            this.gbDeleteMethod.TabStop = false;
            // 
            // rbDeleteByName
            // 
            this.rbDeleteByName.AutoSize = true;
            this.rbDeleteByName.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbDeleteByName.Location = new System.Drawing.Point(214, 15);
            this.rbDeleteByName.Name = "rbDeleteByName";
            this.rbDeleteByName.Size = new System.Drawing.Size(99, 23);
            this.rbDeleteByName.TabIndex = 1;
            this.rbDeleteByName.TabStop = true;
            this.rbDeleteByName.Text = "By Name";
            this.rbDeleteByName.UseVisualStyleBackColor = true;
            this.rbDeleteByName.CheckedChanged += new System.EventHandler(this.rbDeleteByName_CheckedChanged_1);
            // 
            // rbDeleteByID
            // 
            this.rbDeleteByID.AutoSize = true;
            this.rbDeleteByID.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbDeleteByID.Location = new System.Drawing.Point(6, 12);
            this.rbDeleteByID.Name = "rbDeleteByID";
            this.rbDeleteByID.Size = new System.Drawing.Size(81, 27);
            this.rbDeleteByID.TabIndex = 0;
            this.rbDeleteByID.TabStop = true;
            this.rbDeleteByID.Text = "By ID";
            this.rbDeleteByID.UseVisualStyleBackColor = true;
            this.rbDeleteByID.CheckedChanged += new System.EventHandler(this.rbDeleteByID_CheckedChanged_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(48, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(320, 25);
            this.label2.TabIndex = 13;
            this.label2.Text = "Delete Teacher By ID Or Name ?";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(311, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 29);
            this.label1.TabIndex = 12;
            this.label1.Text = "Delete Teacher";
            // 
            // DeleteTeacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.DVGTeacherInfo);
            this.Controls.Add(this.lbllastName);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.gbDeleteMethod);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "DeleteTeacher";
            this.Text = "Delete Teacher";
            ((System.ComponentModel.ISupportInitialize)(this.DVGTeacherInfo)).EndInit();
            this.gbDeleteMethod.ResumeLayout(false);
            this.gbDeleteMethod.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView DVGTeacherInfo;
        private System.Windows.Forms.Label lbllastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.GroupBox gbDeleteMethod;
        private System.Windows.Forms.RadioButton rbDeleteByName;
        private System.Windows.Forms.RadioButton rbDeleteByID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}