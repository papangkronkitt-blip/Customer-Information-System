namespace Customer_Information_Syatem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            CustomerID = new TextBox();
            CustomerName = new TextBox();
            Email = new TextBox();
            Phone = new TextBox();
            Address = new TextBox();
            CustomerType = new TextBox();
            Status = new TextBox();
            Save = new Button();
            Update = new Button();
            Delete = new Button();
            List = new Button();
            dataGridViewCustomers = new DataGridView();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCustomers).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(111, 107);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 0;
            label1.Text = "รหัสลูกค้า";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(111, 136);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 1;
            label2.Text = "ชื้่อลูกค้า";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(111, 167);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 2;
            label3.Text = "อีเมลติดต่อ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(111, 196);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 3;
            label4.Text = "เบอร์โทรศัพท์";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(111, 225);
            label5.Name = "label5";
            label5.Size = new Size(26, 15);
            label5.TabIndex = 4;
            label5.Text = "ที่อยู่";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(111, 254);
            label6.Name = "label6";
            label6.Size = new Size(65, 15);
            label6.TabIndex = 5;
            label6.Text = "ประเภทลูกค้า";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(111, 278);
            label7.Name = "label7";
            label7.Size = new Size(80, 15);
            label7.TabIndex = 6;
            label7.Text = "สถานะการใช้งาน";
            // 
            // CustomerID
            // 
            CustomerID.Location = new Point(199, 99);
            CustomerID.Name = "CustomerID";
            CustomerID.Size = new Size(157, 23);
            CustomerID.TabIndex = 7;
            // 
            // CustomerName
            // 
            CustomerName.Location = new Point(199, 128);
            CustomerName.Name = "CustomerName";
            CustomerName.Size = new Size(157, 23);
            CustomerName.TabIndex = 8;
            // 
            // Email
            // 
            Email.Location = new Point(199, 159);
            Email.Name = "Email";
            Email.Size = new Size(157, 23);
            Email.TabIndex = 9;
            // 
            // Phone
            // 
            Phone.Location = new Point(199, 188);
            Phone.Name = "Phone";
            Phone.Size = new Size(157, 23);
            Phone.TabIndex = 10;
            // 
            // Address
            // 
            Address.Location = new Point(199, 217);
            Address.Name = "Address";
            Address.Size = new Size(157, 23);
            Address.TabIndex = 11;
            // 
            // CustomerType
            // 
            CustomerType.Location = new Point(199, 246);
            CustomerType.Name = "CustomerType";
            CustomerType.Size = new Size(157, 23);
            CustomerType.TabIndex = 12;
            // 
            // Status
            // 
            Status.Location = new Point(199, 275);
            Status.Name = "Status";
            Status.Size = new Size(157, 23);
            Status.TabIndex = 13;
            // 
            // Save
            // 
            Save.Location = new Point(436, 159);
            Save.Name = "Save";
            Save.Size = new Size(75, 30);
            Save.TabIndex = 14;
            Save.Text = "บันทึกข้อมูล";
            Save.UseVisualStyleBackColor = true;
            // 
            // Update
            // 
            Update.Location = new Point(541, 159);
            Update.Name = "Update";
            Update.Size = new Size(75, 30);
            Update.TabIndex = 15;
            Update.Text = "แก้ไขข้อมูล";
            Update.UseVisualStyleBackColor = true;
            // 
            // Delete
            // 
            Delete.Location = new Point(436, 215);
            Delete.Name = "Delete";
            Delete.Size = new Size(75, 30);
            Delete.TabIndex = 16;
            Delete.Text = "ลบข้อมูล";
            Delete.UseVisualStyleBackColor = true;
            // 
            // List
            // 
            List.Location = new Point(541, 215);
            List.Name = "List";
            List.Size = new Size(75, 30);
            List.TabIndex = 17;
            List.Text = "ดึงข้อมูล";
            List.UseVisualStyleBackColor = true;
            // 
            // dataGridViewCustomers
            // 
            dataGridViewCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCustomers.Location = new Point(12, 325);
            dataGridViewCustomers.Name = "dataGridViewCustomers";
            dataGridViewCustomers.Size = new Size(760, 202);
            dataGridViewCustomers.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 15F);
            label8.Location = new Point(287, 27);
            label8.Name = "label8";
            label8.Size = new Size(215, 28);
            label8.TabIndex = 19;
            label8.Text = "โปรแกรมบันทึกข้อมูลลูกค้า";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(label8);
            Controls.Add(dataGridViewCustomers);
            Controls.Add(List);
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(Save);
            Controls.Add(Status);
            Controls.Add(CustomerType);
            Controls.Add(Address);
            Controls.Add(Phone);
            Controls.Add(Email);
            Controls.Add(CustomerName);
            Controls.Add(CustomerID);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "โปรแกรมบันทึกข้อมูลลูกค้า";
            ((System.ComponentModel.ISupportInitialize)dataGridViewCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox CustomerID;
        private TextBox CustomerName;
        private TextBox Email;
        private TextBox Phone;
        private TextBox Address;
        private TextBox CustomerType;
        private TextBox Status;
        private Button Save;
        private Button Update;
        private Button Delete;
        private Button List;
        private DataGridView dataGridViewCustomers;
        private Label label8;
    }
}
