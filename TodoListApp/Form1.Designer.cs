namespace TodoListApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTasks;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.GroupBox groupBoxPriority;
        private System.Windows.Forms.RadioButton rbHigh;
        private System.Windows.Forms.RadioButton rbMedium;
        private System.Windows.Forms.RadioButton rbLow;
        private System.Windows.Forms.GroupBox groupBoxStatus;
        private System.Windows.Forms.RadioButton rbCompleted;
        private System.Windows.Forms.RadioButton rbNotCompleted;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSaveChanges;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvTasks = new System.Windows.Forms.DataGridView();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.groupBoxPriority = new System.Windows.Forms.GroupBox();
            this.rbHigh = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbLow = new System.Windows.Forms.RadioButton();
            this.groupBoxStatus = new System.Windows.Forms.GroupBox();
            this.rbCompleted = new System.Windows.Forms.RadioButton();
            this.rbNotCompleted = new System.Windows.Forms.RadioButton();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvTasks)).BeginInit();
            this.groupBoxPriority.SuspendLayout();
            this.groupBoxStatus.SuspendLayout();
            this.SuspendLayout();

            // dgvTasks
            this.dgvTasks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTasks.Location = new System.Drawing.Point(12, 12);
            this.dgvTasks.Name = "dgvTasks";
            this.dgvTasks.Size = new System.Drawing.Size(500, 400);
            this.dgvTasks.TabIndex = 0;

            // txtTitle - убрано PlaceholderText
            this.txtTitle.Location = new System.Drawing.Point(530, 12);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(250, 20); // Height 20 для .NET Framework
            this.txtTitle.TabIndex = 1;

            // cmbCategory
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(530, 45);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(250, 21);
            this.cmbCategory.TabIndex = 2;

            // groupBoxPriority
            this.groupBoxPriority.Controls.Add(this.rbHigh);
            this.groupBoxPriority.Controls.Add(this.rbMedium);
            this.groupBoxPriority.Controls.Add(this.rbLow);
            this.groupBoxPriority.Location = new System.Drawing.Point(530, 80);
            this.groupBoxPriority.Name = "groupBoxPriority";
            this.groupBoxPriority.Size = new System.Drawing.Size(250, 100);
            this.groupBoxPriority.TabIndex = 3;
            this.groupBoxPriority.TabStop = false;
            this.groupBoxPriority.Text = "Приоритет";

            // rbHigh
            this.rbHigh.AutoSize = true;
            this.rbHigh.Location = new System.Drawing.Point(10, 22);
            this.rbHigh.Name = "rbHigh";
            this.rbHigh.Size = new System.Drawing.Size(66, 17);
            this.rbHigh.TabIndex = 0;
            this.rbHigh.Text = "Высокий";
            this.rbHigh.UseVisualStyleBackColor = true;

            // rbMedium
            this.rbMedium.AutoSize = true;
            this.rbMedium.Checked = true;
            this.rbMedium.Location = new System.Drawing.Point(10, 47);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(66, 17);
            this.rbMedium.TabIndex = 1;
            this.rbMedium.TabStop = true;
            this.rbMedium.Text = "Средний";
            this.rbMedium.UseVisualStyleBackColor = true;

            // rbLow
            this.rbLow.AutoSize = true;
            this.rbLow.Location = new System.Drawing.Point(10, 72);
            this.rbLow.Name = "rbLow";
            this.rbLow.Size = new System.Drawing.Size(58, 17);
            this.rbLow.TabIndex = 2;
            this.rbLow.Text = "Низкий";
            this.rbLow.UseVisualStyleBackColor = true;

            // groupBoxStatus
            this.groupBoxStatus.Controls.Add(this.rbCompleted);
            this.groupBoxStatus.Controls.Add(this.rbNotCompleted);
            this.groupBoxStatus.Location = new System.Drawing.Point(530, 190);
            this.groupBoxStatus.Name = "groupBoxStatus";
            this.groupBoxStatus.Size = new System.Drawing.Size(250, 80);
            this.groupBoxStatus.TabIndex = 4;
            this.groupBoxStatus.TabStop = false;
            this.groupBoxStatus.Text = "Статус";

            // rbCompleted
            this.rbCompleted.AutoSize = true;
            this.rbCompleted.Location = new System.Drawing.Point(10, 22);
            this.rbCompleted.Name = "rbCompleted";
            this.rbCompleted.Size = new System.Drawing.Size(82, 17);
            this.rbCompleted.TabIndex = 0;
            this.rbCompleted.Text = "Выполнена";
            this.rbCompleted.UseVisualStyleBackColor = true;

            // rbNotCompleted
            this.rbNotCompleted.AutoSize = true;
            this.rbNotCompleted.Checked = true;
            this.rbNotCompleted.Location = new System.Drawing.Point(10, 47);
            this.rbNotCompleted.Name = "rbNotCompleted";
            this.rbNotCompleted.Size = new System.Drawing.Size(99, 17);
            this.rbNotCompleted.TabIndex = 1;
            this.rbNotCompleted.TabStop = true;
            this.rbNotCompleted.Text = "Не выполнена";
            this.rbNotCompleted.UseVisualStyleBackColor = true;

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(530, 280);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 30);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Location = new System.Drawing.Point(530, 320);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(120, 30);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "Редактировать";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // btnSaveChanges
            this.btnSaveChanges.Location = new System.Drawing.Point(660, 320);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(120, 30);
            this.btnSaveChanges.TabIndex = 7;
            this.btnSaveChanges.Text = "Сохранить изменения";
            this.btnSaveChanges.UseVisualStyleBackColor = true;
            this.btnSaveChanges.Click += new System.EventHandler(this.btnSaveChanges_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(530, 360);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 30);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(660, 360);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 30);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Очистить поля";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSaveChanges);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.groupBoxStatus);
            this.Controls.Add(this.groupBoxPriority);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.dgvTasks);
            this.Name = "Form1";
            this.Text = "Список задач";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);

            ((System.ComponentModel.ISupportInitialize)(this.dgvTasks)).EndInit();
            this.groupBoxPriority.ResumeLayout(false);
            this.groupBoxPriority.PerformLayout();
            this.groupBoxStatus.ResumeLayout(false);
            this.groupBoxStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
