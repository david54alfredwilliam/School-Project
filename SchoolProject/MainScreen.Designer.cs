namespace HotelManagmentProject
{
    partial class MainScreen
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.studentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateStudentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findStudentByIDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findStudentByNameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listOfStudentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.teacherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addTeacherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteTeacherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateTeacherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findTeacherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findTeacherByIDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findTeacherByNameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listOfToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.classToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.workerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addWorkerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteWorkerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateWorkerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findWorkerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findWorkerByIDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findWorkerByNameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listOfWorkersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gradesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewGradeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateGradeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findGradeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.studentToolStripMenuItem,
            this.teacherToolStripMenuItem,
            this.classToolStripMenuItem,
            this.workerToolStripMenuItem,
            this.gradesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1163, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // studentToolStripMenuItem
            // 
            this.studentToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addStudentToolStripMenuItem,
            this.deleteStudentToolStripMenuItem,
            this.updateStudentToolStripMenuItem,
            this.fToolStripMenuItem,
            this.listOfStudentsToolStripMenuItem});
            this.studentToolStripMenuItem.Name = "studentToolStripMenuItem";
            this.studentToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.studentToolStripMenuItem.Text = "Student";
            // 
            // addStudentToolStripMenuItem
            // 
            this.addStudentToolStripMenuItem.Name = "addStudentToolStripMenuItem";
            this.addStudentToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.addStudentToolStripMenuItem.Text = "Add Student";
            this.addStudentToolStripMenuItem.Click += new System.EventHandler(this.addStudentToolStripMenuItem_Click);
            // 
            // deleteStudentToolStripMenuItem
            // 
            this.deleteStudentToolStripMenuItem.Name = "deleteStudentToolStripMenuItem";
            this.deleteStudentToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.deleteStudentToolStripMenuItem.Text = "Delete Student";
            this.deleteStudentToolStripMenuItem.Click += new System.EventHandler(this.deleteStudentToolStripMenuItem_Click);
            // 
            // updateStudentToolStripMenuItem
            // 
            this.updateStudentToolStripMenuItem.Name = "updateStudentToolStripMenuItem";
            this.updateStudentToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.updateStudentToolStripMenuItem.Text = "Update Student";
            this.updateStudentToolStripMenuItem.Click += new System.EventHandler(this.updateStudentToolStripMenuItem_Click);
            // 
            // fToolStripMenuItem
            // 
            this.fToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.findStudentByIDToolStripMenuItem,
            this.findStudentByNameToolStripMenuItem});
            this.fToolStripMenuItem.Name = "fToolStripMenuItem";
            this.fToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.fToolStripMenuItem.Text = "Find Student";
            // 
            // findStudentByIDToolStripMenuItem
            // 
            this.findStudentByIDToolStripMenuItem.Name = "findStudentByIDToolStripMenuItem";
            this.findStudentByIDToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
            this.findStudentByIDToolStripMenuItem.Text = "Find Student By ID";
            this.findStudentByIDToolStripMenuItem.Click += new System.EventHandler(this.findStudentByIDToolStripMenuItem_Click);
            // 
            // findStudentByNameToolStripMenuItem
            // 
            this.findStudentByNameToolStripMenuItem.Name = "findStudentByNameToolStripMenuItem";
            this.findStudentByNameToolStripMenuItem.Size = new System.Drawing.Size(192, 22);
            this.findStudentByNameToolStripMenuItem.Text = "Find Student By Name";
            this.findStudentByNameToolStripMenuItem.Click += new System.EventHandler(this.findStudentByNameToolStripMenuItem_Click);
            // 
            // listOfStudentsToolStripMenuItem
            // 
            this.listOfStudentsToolStripMenuItem.Name = "listOfStudentsToolStripMenuItem";
            this.listOfStudentsToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.listOfStudentsToolStripMenuItem.Text = "List Of Students";
            this.listOfStudentsToolStripMenuItem.Click += new System.EventHandler(this.listOfStudentsToolStripMenuItem_Click);
            // 
            // teacherToolStripMenuItem
            // 
            this.teacherToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addTeacherToolStripMenuItem,
            this.deleteTeacherToolStripMenuItem,
            this.updateTeacherToolStripMenuItem,
            this.findTeacherToolStripMenuItem,
            this.listOfToolStripMenuItem});
            this.teacherToolStripMenuItem.Name = "teacherToolStripMenuItem";
            this.teacherToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.teacherToolStripMenuItem.Text = "Teacher";
            // 
            // addTeacherToolStripMenuItem
            // 
            this.addTeacherToolStripMenuItem.Name = "addTeacherToolStripMenuItem";
            this.addTeacherToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.addTeacherToolStripMenuItem.Text = "Add Teacher";
            this.addTeacherToolStripMenuItem.Click += new System.EventHandler(this.addTeacherToolStripMenuItem_Click);
            // 
            // deleteTeacherToolStripMenuItem
            // 
            this.deleteTeacherToolStripMenuItem.Name = "deleteTeacherToolStripMenuItem";
            this.deleteTeacherToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.deleteTeacherToolStripMenuItem.Text = "Delete Teacher";
            this.deleteTeacherToolStripMenuItem.Click += new System.EventHandler(this.deleteTeacherToolStripMenuItem_Click);
            // 
            // updateTeacherToolStripMenuItem
            // 
            this.updateTeacherToolStripMenuItem.Name = "updateTeacherToolStripMenuItem";
            this.updateTeacherToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.updateTeacherToolStripMenuItem.Text = "Update Teacher";
            // 
            // findTeacherToolStripMenuItem
            // 
            this.findTeacherToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.findTeacherByIDToolStripMenuItem,
            this.findTeacherByNameToolStripMenuItem});
            this.findTeacherToolStripMenuItem.Name = "findTeacherToolStripMenuItem";
            this.findTeacherToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.findTeacherToolStripMenuItem.Text = "Find Teacher";
            // 
            // findTeacherByIDToolStripMenuItem
            // 
            this.findTeacherByIDToolStripMenuItem.Name = "findTeacherByIDToolStripMenuItem";
            this.findTeacherByIDToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.findTeacherByIDToolStripMenuItem.Text = "Find Teacher By ID";
            this.findTeacherByIDToolStripMenuItem.Click += new System.EventHandler(this.findTeacherByIDToolStripMenuItem_Click);
            // 
            // findTeacherByNameToolStripMenuItem
            // 
            this.findTeacherByNameToolStripMenuItem.Name = "findTeacherByNameToolStripMenuItem";
            this.findTeacherByNameToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.findTeacherByNameToolStripMenuItem.Text = "Find Teacher By Name";
            this.findTeacherByNameToolStripMenuItem.Click += new System.EventHandler(this.findTeacherByNameToolStripMenuItem_Click);
            // 
            // listOfToolStripMenuItem
            // 
            this.listOfToolStripMenuItem.Name = "listOfToolStripMenuItem";
            this.listOfToolStripMenuItem.Size = new System.Drawing.Size(155, 22);
            this.listOfToolStripMenuItem.Text = " List Of Teacher";
            this.listOfToolStripMenuItem.Click += new System.EventHandler(this.listOfToolStripMenuItem_Click);
            // 
            // classToolStripMenuItem
            // 
            this.classToolStripMenuItem.Name = "classToolStripMenuItem";
            this.classToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.classToolStripMenuItem.Text = "Class";
            this.classToolStripMenuItem.Click += new System.EventHandler(this.classToolStripMenuItem_Click);
            // 
            // workerToolStripMenuItem
            // 
            this.workerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addWorkerToolStripMenuItem,
            this.deleteWorkerToolStripMenuItem,
            this.updateWorkerToolStripMenuItem,
            this.findWorkerToolStripMenuItem,
            this.listOfWorkersToolStripMenuItem});
            this.workerToolStripMenuItem.Name = "workerToolStripMenuItem";
            this.workerToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.workerToolStripMenuItem.Text = "Worker";
            // 
            // addWorkerToolStripMenuItem
            // 
            this.addWorkerToolStripMenuItem.Name = "addWorkerToolStripMenuItem";
            this.addWorkerToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.addWorkerToolStripMenuItem.Text = "Add Worker";
            // 
            // deleteWorkerToolStripMenuItem
            // 
            this.deleteWorkerToolStripMenuItem.Name = "deleteWorkerToolStripMenuItem";
            this.deleteWorkerToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.deleteWorkerToolStripMenuItem.Text = "Delete Worker";
            // 
            // updateWorkerToolStripMenuItem
            // 
            this.updateWorkerToolStripMenuItem.Name = "updateWorkerToolStripMenuItem";
            this.updateWorkerToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.updateWorkerToolStripMenuItem.Text = "Update Worker";
            // 
            // findWorkerToolStripMenuItem
            // 
            this.findWorkerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.findWorkerByIDToolStripMenuItem,
            this.findWorkerByNameToolStripMenuItem});
            this.findWorkerToolStripMenuItem.Name = "findWorkerToolStripMenuItem";
            this.findWorkerToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.findWorkerToolStripMenuItem.Text = "Find Worker";
            // 
            // findWorkerByIDToolStripMenuItem
            // 
            this.findWorkerByIDToolStripMenuItem.Name = "findWorkerByIDToolStripMenuItem";
            this.findWorkerByIDToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.findWorkerByIDToolStripMenuItem.Text = "Find Worker By ID";
            // 
            // findWorkerByNameToolStripMenuItem
            // 
            this.findWorkerByNameToolStripMenuItem.Name = "findWorkerByNameToolStripMenuItem";
            this.findWorkerByNameToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.findWorkerByNameToolStripMenuItem.Text = "Find Worker By Name";
            // 
            // listOfWorkersToolStripMenuItem
            // 
            this.listOfWorkersToolStripMenuItem.Name = "listOfWorkersToolStripMenuItem";
            this.listOfWorkersToolStripMenuItem.Size = new System.Drawing.Size(154, 22);
            this.listOfWorkersToolStripMenuItem.Text = "List Of Workers";
            // 
            // gradesToolStripMenuItem
            // 
            this.gradesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewGradeToolStripMenuItem,
            this.updateGradeToolStripMenuItem,
            this.findGradeToolStripMenuItem});
            this.gradesToolStripMenuItem.Name = "gradesToolStripMenuItem";
            this.gradesToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            this.gradesToolStripMenuItem.Text = "Grades";
            // 
            // addNewGradeToolStripMenuItem
            // 
            this.addNewGradeToolStripMenuItem.Name = "addNewGradeToolStripMenuItem";
            this.addNewGradeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.addNewGradeToolStripMenuItem.Text = "Add New Grade";
            this.addNewGradeToolStripMenuItem.Click += new System.EventHandler(this.addNewGradeToolStripMenuItem_Click);
            // 
            // updateGradeToolStripMenuItem
            // 
            this.updateGradeToolStripMenuItem.Name = "updateGradeToolStripMenuItem";
            this.updateGradeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.updateGradeToolStripMenuItem.Text = "Update Grade";
            this.updateGradeToolStripMenuItem.Click += new System.EventHandler(this.updateGradeToolStripMenuItem_Click);
            // 
            // findGradeToolStripMenuItem
            // 
            this.findGradeToolStripMenuItem.Name = "findGradeToolStripMenuItem";
            this.findGradeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.findGradeToolStripMenuItem.Text = "Find Grade";
            // 
            // MainScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1163, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainScreen";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem studentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addStudentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteStudentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateStudentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listOfStudentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findStudentByIDToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findStudentByNameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem teacherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addTeacherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteTeacherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateTeacherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findTeacherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listOfToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem classToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findTeacherByIDToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findTeacherByNameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem workerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addWorkerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteWorkerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateWorkerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findWorkerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findWorkerByIDToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findWorkerByNameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listOfWorkersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gradesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewGradeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateGradeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findGradeToolStripMenuItem;
    }
}

