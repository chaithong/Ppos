namespace Ppos
{
    partial class Form_Report_Profit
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            tableLayoutPanel_date = new TableLayoutPanel();
            label_date_from = new Label();
            button_back_date_from = new Button();
            button_next_date_from = new Button();
            button_next_date_to = new Button();
            button_back_date_to = new Button();
            label_date_to = new Label();
            label2 = new Label();
            button_sort = new Button();
            customGroupBox_right_bottom = new CustomGroupBox();
            dataGridView_trans = new DataGridView();
            fill1 = new DataGridViewTextBoxColumn();
            no = new DataGridViewTextBoxColumn();
            item_code = new DataGridViewTextBoxColumn();
            item_name = new DataGridViewTextBoxColumn();
            item_qty = new DataGridViewTextBoxColumn();
            item_unit = new DataGridViewTextBoxColumn();
            price_sum = new DataGridViewTextBoxColumn();
            discount = new DataGridViewTextBoxColumn();
            price_net = new DataGridViewTextBoxColumn();
            cost = new DataGridViewTextBoxColumn();
            profit = new DataGridViewTextBoxColumn();
            fill2 = new DataGridViewTextBoxColumn();
            backgroundWorker_excel = new System.ComponentModel.BackgroundWorker();
            pictureBox_item = new PictureBox();
            timer_search = new System.Windows.Forms.Timer(components);
            tableLayoutPanel_name = new TableLayoutPanel();
            label_item_name = new Label();
            timer_date = new System.Windows.Forms.Timer(components);
            tableLayoutPanel_back = new TableLayoutPanel();
            customGroupBox_left = new CustomGroupBox();
            tableLayoutPanel_left = new TableLayoutPanel();
            dataGridView_item = new DataGridView();
            small_barcode = new DataGridViewTextBoxColumn();
            code = new DataGridViewTextBoxColumn();
            group_main = new DataGridViewTextBoxColumn();
            group_sub = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            panel_search = new Panel();
            label_search = new Label();
            textBox_search = new TextBox();
            tableLayoutPanel_right = new TableLayoutPanel();
            customGroupBox_right_top = new CustomGroupBox();
            tableLayoutPanel_top = new TableLayoutPanel();
            button_excel = new Button();
            backgroundWorker_report = new System.ComponentModel.BackgroundWorker();
            tableLayoutPanel_date.SuspendLayout();
            customGroupBox_right_bottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_trans).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_item).BeginInit();
            tableLayoutPanel_name.SuspendLayout();
            tableLayoutPanel_back.SuspendLayout();
            customGroupBox_left.SuspendLayout();
            tableLayoutPanel_left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_item).BeginInit();
            panel_search.SuspendLayout();
            tableLayoutPanel_right.SuspendLayout();
            customGroupBox_right_top.SuspendLayout();
            tableLayoutPanel_top.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel_date
            // 
            tableLayoutPanel_date.ColumnCount = 9;
            tableLayoutPanel_date.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel_date.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            tableLayoutPanel_date.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tableLayoutPanel_date.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            tableLayoutPanel_date.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel_date.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            tableLayoutPanel_date.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tableLayoutPanel_date.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            tableLayoutPanel_date.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel_date.Controls.Add(label_date_from, 2, 0);
            tableLayoutPanel_date.Controls.Add(button_back_date_from, 1, 0);
            tableLayoutPanel_date.Controls.Add(button_next_date_from, 3, 0);
            tableLayoutPanel_date.Controls.Add(button_next_date_to, 7, 0);
            tableLayoutPanel_date.Controls.Add(button_back_date_to, 5, 0);
            tableLayoutPanel_date.Controls.Add(label_date_to, 6, 0);
            tableLayoutPanel_date.Controls.Add(label2, 4, 0);
            tableLayoutPanel_date.Dock = DockStyle.Fill;
            tableLayoutPanel_date.Location = new Point(0, 0);
            tableLayoutPanel_date.Margin = new Padding(0);
            tableLayoutPanel_date.Name = "tableLayoutPanel_date";
            tableLayoutPanel_date.RowCount = 1;
            tableLayoutPanel_date.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_date.Size = new Size(605, 48);
            tableLayoutPanel_date.TabIndex = 2;
            // 
            // label_date_from
            // 
            label_date_from.Dock = DockStyle.Fill;
            label_date_from.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_date_from.Location = new Point(21, 0);
            label_date_from.Name = "label_date_from";
            label_date_from.Size = new Size(194, 48);
            label_date_from.TabIndex = 0;
            label_date_from.Text = "dd/MM/yyyy";
            label_date_from.TextAlign = ContentAlignment.MiddleCenter;
            label_date_from.Click += label_date_Click;
            label_date_from.MouseEnter += label_date_MouseEnter;
            label_date_from.MouseLeave += label_date_MouseLeave;
            // 
            // button_back_date_from
            // 
            button_back_date_from.BackgroundImage = Properties.Resources.back;
            button_back_date_from.BackgroundImageLayout = ImageLayout.Zoom;
            button_back_date_from.Dock = DockStyle.Fill;
            button_back_date_from.FlatAppearance.BorderSize = 0;
            button_back_date_from.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button_back_date_from.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button_back_date_from.FlatStyle = FlatStyle.Flat;
            button_back_date_from.Location = new Point(-29, 3);
            button_back_date_from.Name = "button_back_date_from";
            button_back_date_from.Size = new Size(44, 42);
            button_back_date_from.TabIndex = 1;
            button_back_date_from.UseVisualStyleBackColor = true;
            button_back_date_from.Click += button_back_date_Click;
            // 
            // button_next_date_from
            // 
            button_next_date_from.BackgroundImage = Properties.Resources.next;
            button_next_date_from.BackgroundImageLayout = ImageLayout.Zoom;
            button_next_date_from.Dock = DockStyle.Fill;
            button_next_date_from.FlatAppearance.BorderSize = 0;
            button_next_date_from.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button_next_date_from.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button_next_date_from.FlatStyle = FlatStyle.Flat;
            button_next_date_from.Location = new Point(221, 3);
            button_next_date_from.Name = "button_next_date_from";
            button_next_date_from.Size = new Size(44, 42);
            button_next_date_from.TabIndex = 1;
            button_next_date_from.UseVisualStyleBackColor = true;
            button_next_date_from.Click += button_next_date_Click;
            // 
            // button_next_date_to
            // 
            button_next_date_to.BackgroundImage = Properties.Resources.next;
            button_next_date_to.BackgroundImageLayout = ImageLayout.Zoom;
            button_next_date_to.Dock = DockStyle.Fill;
            button_next_date_to.FlatAppearance.BorderSize = 0;
            button_next_date_to.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button_next_date_to.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button_next_date_to.FlatStyle = FlatStyle.Flat;
            button_next_date_to.Location = new Point(591, 3);
            button_next_date_to.Name = "button_next_date_to";
            button_next_date_to.Size = new Size(44, 42);
            button_next_date_to.TabIndex = 1;
            button_next_date_to.UseVisualStyleBackColor = true;
            button_next_date_to.Click += button_next_date_Click;
            // 
            // button_back_date_to
            // 
            button_back_date_to.BackgroundImage = Properties.Resources.back;
            button_back_date_to.BackgroundImageLayout = ImageLayout.Zoom;
            button_back_date_to.Dock = DockStyle.Fill;
            button_back_date_to.FlatAppearance.BorderSize = 0;
            button_back_date_to.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button_back_date_to.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button_back_date_to.FlatStyle = FlatStyle.Flat;
            button_back_date_to.Location = new Point(341, 3);
            button_back_date_to.Name = "button_back_date_to";
            button_back_date_to.Size = new Size(44, 42);
            button_back_date_to.TabIndex = 1;
            button_back_date_to.UseVisualStyleBackColor = true;
            button_back_date_to.Click += button_back_date_Click;
            // 
            // label_date_to
            // 
            label_date_to.Dock = DockStyle.Fill;
            label_date_to.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_date_to.Location = new Point(391, 0);
            label_date_to.Name = "label_date_to";
            label_date_to.Size = new Size(194, 48);
            label_date_to.TabIndex = 0;
            label_date_to.Text = "dd/MM/yyyy";
            label_date_to.TextAlign = ContentAlignment.MiddleCenter;
            label_date_to.Click += label_date_Click;
            label_date_to.MouseEnter += label_date_MouseEnter;
            label_date_to.MouseLeave += label_date_MouseLeave;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(271, 0);
            label2.Name = "label2";
            label2.Size = new Size(64, 48);
            label2.TabIndex = 0;
            label2.Text = "ถึง";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.MouseEnter += label_date_MouseEnter;
            label2.MouseLeave += label_date_MouseLeave;
            // 
            // button_sort
            // 
            button_sort.Dock = DockStyle.Fill;
            button_sort.FlatAppearance.BorderSize = 0;
            button_sort.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button_sort.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button_sort.FlatStyle = FlatStyle.Flat;
            button_sort.Location = new Point(3, 3);
            button_sort.Name = "button_sort";
            button_sort.Size = new Size(44, 91);
            button_sort.TabIndex = 2;
            button_sort.UseVisualStyleBackColor = true;
            button_sort.Click += button_sort_Click;
            button_sort.MouseEnter += button_sort_MouseEnter;
            button_sort.MouseLeave += button_sort_MouseLeave;
            // 
            // customGroupBox_right_bottom
            // 
            customGroupBox_right_bottom.BackColor = Color.Transparent;
            customGroupBox_right_bottom.BorderColor = Color.White;
            customGroupBox_right_bottom.BorderRadius = 30;
            customGroupBox_right_bottom.BorderThickness = 20;
            customGroupBox_right_bottom.Controls.Add(dataGridView_trans);
            customGroupBox_right_bottom.Dock = DockStyle.Fill;
            customGroupBox_right_bottom.Font = new Font("Segoe UI", 1F);
            customGroupBox_right_bottom.Location = new Point(10, 130);
            customGroupBox_right_bottom.Margin = new Padding(10, 10, 10, 3);
            customGroupBox_right_bottom.Name = "customGroupBox_right_bottom";
            customGroupBox_right_bottom.Padding = new Padding(10);
            customGroupBox_right_bottom.Size = new Size(925, 574);
            customGroupBox_right_bottom.TabIndex = 1;
            customGroupBox_right_bottom.TabStop = false;
            // 
            // dataGridView_trans
            // 
            dataGridView_trans.AllowUserToAddRows = false;
            dataGridView_trans.AllowUserToDeleteRows = false;
            dataGridView_trans.AllowUserToResizeColumns = false;
            dataGridView_trans.AllowUserToResizeRows = false;
            dataGridView_trans.BackgroundColor = Color.White;
            dataGridView_trans.BorderStyle = BorderStyle.None;
            dataGridView_trans.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView_trans.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridView_trans.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView_trans.ColumnHeadersHeight = 70;
            dataGridView_trans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView_trans.Columns.AddRange(new DataGridViewColumn[] { fill1, no, item_code, item_name, item_qty, item_unit, price_sum, discount, price_net, cost, profit, fill2 });
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = SystemColors.Window;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle12.ForeColor = Color.DimGray;
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(128, 255, 128);
            dataGridViewCellStyle12.SelectionForeColor = Color.Black;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            dataGridView_trans.DefaultCellStyle = dataGridViewCellStyle12;
            dataGridView_trans.Dock = DockStyle.Fill;
            dataGridView_trans.GridColor = Color.Lime;
            dataGridView_trans.Location = new Point(10, 13);
            dataGridView_trans.Margin = new Padding(0);
            dataGridView_trans.Name = "dataGridView_trans";
            dataGridView_trans.ReadOnly = true;
            dataGridView_trans.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = SystemColors.Control;
            dataGridViewCellStyle13.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle13.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
            dataGridView_trans.RowHeadersDefaultCellStyle = dataGridViewCellStyle13;
            dataGridView_trans.RowHeadersVisible = false;
            dataGridView_trans.RowHeadersWidth = 51;
            dataGridView_trans.RowTemplate.Height = 50;
            dataGridView_trans.RowTemplate.ReadOnly = true;
            dataGridView_trans.RowTemplate.Resizable = DataGridViewTriState.False;
            dataGridView_trans.ScrollBars = ScrollBars.None;
            dataGridView_trans.Size = new Size(905, 551);
            dataGridView_trans.TabIndex = 4;
            dataGridView_trans.CellMouseEnter += dataGridView_trans_CellMouseEnter;
            dataGridView_trans.CellMouseLeave += dataGridView_trans_CellMouseLeave;
            // 
            // fill1
            // 
            fill1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            fill1.HeaderText = "";
            fill1.MinimumWidth = 6;
            fill1.Name = "fill1";
            fill1.ReadOnly = true;
            // 
            // no
            // 
            no.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            no.DefaultCellStyle = dataGridViewCellStyle2;
            no.HeaderText = "";
            no.MinimumWidth = 6;
            no.Name = "no";
            no.ReadOnly = true;
            no.Width = 23;
            // 
            // item_code
            // 
            item_code.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            item_code.DefaultCellStyle = dataGridViewCellStyle3;
            item_code.HeaderText = "";
            item_code.MinimumWidth = 6;
            item_code.Name = "item_code";
            item_code.ReadOnly = true;
            item_code.Visible = false;
            item_code.Width = 125;
            // 
            // item_name
            // 
            item_name.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            item_name.DefaultCellStyle = dataGridViewCellStyle4;
            item_name.HeaderText = "";
            item_name.MinimumWidth = 6;
            item_name.Name = "item_name";
            item_name.ReadOnly = true;
            item_name.Width = 23;
            // 
            // item_qty
            // 
            item_qty.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            item_qty.DefaultCellStyle = dataGridViewCellStyle5;
            item_qty.HeaderText = "";
            item_qty.MinimumWidth = 6;
            item_qty.Name = "item_qty";
            item_qty.ReadOnly = true;
            item_qty.Width = 23;
            // 
            // item_unit
            // 
            item_unit.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            item_unit.DefaultCellStyle = dataGridViewCellStyle6;
            item_unit.HeaderText = "";
            item_unit.MinimumWidth = 6;
            item_unit.Name = "item_unit";
            item_unit.ReadOnly = true;
            item_unit.Width = 23;
            // 
            // price_sum
            // 
            price_sum.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            price_sum.DefaultCellStyle = dataGridViewCellStyle7;
            price_sum.HeaderText = "";
            price_sum.MinimumWidth = 6;
            price_sum.Name = "price_sum";
            price_sum.ReadOnly = true;
            price_sum.Width = 23;
            // 
            // discount
            // 
            discount.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            discount.DefaultCellStyle = dataGridViewCellStyle8;
            discount.HeaderText = "";
            discount.MinimumWidth = 6;
            discount.Name = "discount";
            discount.ReadOnly = true;
            discount.Width = 23;
            // 
            // price_net
            // 
            price_net.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleRight;
            price_net.DefaultCellStyle = dataGridViewCellStyle9;
            price_net.HeaderText = "";
            price_net.MinimumWidth = 6;
            price_net.Name = "price_net";
            price_net.ReadOnly = true;
            price_net.Width = 23;
            // 
            // cost
            // 
            cost.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleRight;
            cost.DefaultCellStyle = dataGridViewCellStyle10;
            cost.HeaderText = "";
            cost.MinimumWidth = 6;
            cost.Name = "cost";
            cost.ReadOnly = true;
            cost.Width = 23;
            // 
            // profit
            // 
            profit.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleRight;
            profit.DefaultCellStyle = dataGridViewCellStyle11;
            profit.HeaderText = "";
            profit.MinimumWidth = 6;
            profit.Name = "profit";
            profit.ReadOnly = true;
            profit.Width = 23;
            // 
            // fill2
            // 
            fill2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            fill2.HeaderText = "";
            fill2.MinimumWidth = 6;
            fill2.Name = "fill2";
            fill2.ReadOnly = true;
            // 
            // backgroundWorker_excel
            // 
            backgroundWorker_excel.WorkerSupportsCancellation = true;
            backgroundWorker_excel.DoWork += backgroundWorker_excel_DoWork;
            backgroundWorker_excel.RunWorkerCompleted += backgroundWorker_excel_RunWorkerCompleted;
            // 
            // pictureBox_item
            // 
            pictureBox_item.Dock = DockStyle.Fill;
            pictureBox_item.Location = new Point(50, 0);
            pictureBox_item.Margin = new Padding(0);
            pictureBox_item.Name = "pictureBox_item";
            pictureBox_item.Size = new Size(100, 97);
            pictureBox_item.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox_item.TabIndex = 0;
            pictureBox_item.TabStop = false;
            // 
            // tableLayoutPanel_name
            // 
            tableLayoutPanel_name.ColumnCount = 1;
            tableLayoutPanel_name.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_name.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel_name.Controls.Add(tableLayoutPanel_date, 0, 0);
            tableLayoutPanel_name.Controls.Add(label_item_name, 0, 1);
            tableLayoutPanel_name.Dock = DockStyle.Fill;
            tableLayoutPanel_name.Location = new Point(150, 0);
            tableLayoutPanel_name.Margin = new Padding(0);
            tableLayoutPanel_name.Name = "tableLayoutPanel_name";
            tableLayoutPanel_name.RowCount = 2;
            tableLayoutPanel_name.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel_name.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel_name.Size = new Size(605, 97);
            tableLayoutPanel_name.TabIndex = 3;
            // 
            // label_item_name
            // 
            label_item_name.Dock = DockStyle.Fill;
            label_item_name.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_item_name.Location = new Point(0, 48);
            label_item_name.Margin = new Padding(0);
            label_item_name.Name = "label_item_name";
            label_item_name.Size = new Size(605, 49);
            label_item_name.TabIndex = 3;
            label_item_name.TextAlign = ContentAlignment.MiddleCenter;
            label_item_name.MouseEnter += label_date_MouseEnter;
            label_item_name.MouseLeave += label_date_MouseLeave;
            // 
            // timer_date
            // 
            timer_date.Tick += timer_date_Tick;
            // 
            // tableLayoutPanel_back
            // 
            tableLayoutPanel_back.BackColor = Color.Transparent;
            tableLayoutPanel_back.ColumnCount = 2;
            tableLayoutPanel_back.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel_back.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tableLayoutPanel_back.Controls.Add(customGroupBox_left, 0, 0);
            tableLayoutPanel_back.Controls.Add(tableLayoutPanel_right, 1, 0);
            tableLayoutPanel_back.Dock = DockStyle.Fill;
            tableLayoutPanel_back.Location = new Point(0, 0);
            tableLayoutPanel_back.Margin = new Padding(0);
            tableLayoutPanel_back.Name = "tableLayoutPanel_back";
            tableLayoutPanel_back.RowCount = 1;
            tableLayoutPanel_back.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_back.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel_back.Size = new Size(1260, 707);
            tableLayoutPanel_back.TabIndex = 3;
            // 
            // customGroupBox_left
            // 
            customGroupBox_left.BackColor = Color.Transparent;
            customGroupBox_left.BorderColor = Color.White;
            customGroupBox_left.BorderRadius = 30;
            customGroupBox_left.BorderThickness = 20;
            customGroupBox_left.Controls.Add(tableLayoutPanel_left);
            customGroupBox_left.Dock = DockStyle.Fill;
            customGroupBox_left.Font = new Font("Segoe UI", 1F);
            customGroupBox_left.Location = new Point(0, 0);
            customGroupBox_left.Margin = new Padding(0, 0, 0, 3);
            customGroupBox_left.Name = "customGroupBox_left";
            customGroupBox_left.Padding = new Padding(10);
            customGroupBox_left.Size = new Size(315, 704);
            customGroupBox_left.TabIndex = 1;
            customGroupBox_left.TabStop = false;
            // 
            // tableLayoutPanel_left
            // 
            tableLayoutPanel_left.ColumnCount = 1;
            tableLayoutPanel_left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_left.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel_left.Controls.Add(dataGridView_item, 0, 1);
            tableLayoutPanel_left.Controls.Add(panel_search, 0, 0);
            tableLayoutPanel_left.Dock = DockStyle.Fill;
            tableLayoutPanel_left.Location = new Point(10, 13);
            tableLayoutPanel_left.Name = "tableLayoutPanel_left";
            tableLayoutPanel_left.RowCount = 2;
            tableLayoutPanel_left.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tableLayoutPanel_left.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_left.Size = new Size(295, 681);
            tableLayoutPanel_left.TabIndex = 0;
            // 
            // dataGridView_item
            // 
            dataGridView_item.AllowUserToAddRows = false;
            dataGridView_item.AllowUserToDeleteRows = false;
            dataGridView_item.AllowUserToResizeColumns = false;
            dataGridView_item.AllowUserToResizeRows = false;
            dataGridView_item.BackgroundColor = Color.White;
            dataGridView_item.BorderStyle = BorderStyle.None;
            dataGridView_item.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView_item.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle14.BackColor = Color.Gray;
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 1F);
            dataGridViewCellStyle14.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle14.SelectionBackColor = Color.Lime;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
            dataGridView_item.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            dataGridView_item.ColumnHeadersHeight = 10;
            dataGridView_item.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView_item.Columns.AddRange(new DataGridViewColumn[] { small_barcode, code, group_main, group_sub, name });
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = Color.White;
            dataGridViewCellStyle16.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle16.ForeColor = Color.Black;
            dataGridViewCellStyle16.SelectionBackColor = Color.FromArgb(192, 255, 192);
            dataGridViewCellStyle16.SelectionForeColor = Color.Black;
            dataGridViewCellStyle16.WrapMode = DataGridViewTriState.False;
            dataGridView_item.DefaultCellStyle = dataGridViewCellStyle16;
            dataGridView_item.Dock = DockStyle.Fill;
            dataGridView_item.GridColor = Color.Lime;
            dataGridView_item.Location = new Point(0, 120);
            dataGridView_item.Margin = new Padding(0);
            dataGridView_item.MultiSelect = false;
            dataGridView_item.Name = "dataGridView_item";
            dataGridView_item.ReadOnly = true;
            dataGridView_item.RowHeadersVisible = false;
            dataGridView_item.RowHeadersWidth = 51;
            dataGridView_item.RowTemplate.Height = 50;
            dataGridView_item.ScrollBars = ScrollBars.None;
            dataGridView_item.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView_item.ShowCellToolTips = false;
            dataGridView_item.Size = new Size(295, 561);
            dataGridView_item.TabIndex = 2;
            dataGridView_item.TabStop = false;
            dataGridView_item.CellClick += dataGridView_item_CellClick;
            dataGridView_item.CellMouseEnter += dataGridView_item_CellMouseEnter;
            dataGridView_item.CellMouseLeave += dataGridView_item_CellMouseLeave;
            // 
            // small_barcode
            // 
            small_barcode.HeaderText = "small_barcode";
            small_barcode.MinimumWidth = 6;
            small_barcode.Name = "small_barcode";
            small_barcode.ReadOnly = true;
            small_barcode.Visible = false;
            small_barcode.Width = 125;
            // 
            // code
            // 
            code.HeaderText = "code";
            code.MinimumWidth = 6;
            code.Name = "code";
            code.ReadOnly = true;
            code.Visible = false;
            code.Width = 50;
            // 
            // group_main
            // 
            group_main.HeaderText = "group_main";
            group_main.MinimumWidth = 6;
            group_main.Name = "group_main";
            group_main.ReadOnly = true;
            group_main.Visible = false;
            group_main.Width = 125;
            // 
            // group_sub
            // 
            group_sub.HeaderText = "group_sub";
            group_sub.MinimumWidth = 6;
            group_sub.Name = "group_sub";
            group_sub.ReadOnly = true;
            group_sub.Visible = false;
            group_sub.Width = 125;
            // 
            // name
            // 
            name.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.False;
            name.DefaultCellStyle = dataGridViewCellStyle15;
            name.HeaderText = "";
            name.MinimumWidth = 6;
            name.Name = "name";
            name.ReadOnly = true;
            // 
            // panel_search
            // 
            panel_search.Controls.Add(label_search);
            panel_search.Controls.Add(textBox_search);
            panel_search.Dock = DockStyle.Fill;
            panel_search.Location = new Point(0, 0);
            panel_search.Margin = new Padding(0);
            panel_search.Name = "panel_search";
            panel_search.Size = new Size(295, 120);
            panel_search.TabIndex = 3;
            // 
            // label_search
            // 
            label_search.BackColor = Color.White;
            label_search.Dock = DockStyle.Fill;
            label_search.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            label_search.ForeColor = Color.Gray;
            label_search.Location = new Point(0, 0);
            label_search.Name = "label_search";
            label_search.Size = new Size(295, 84);
            label_search.TabIndex = 1;
            label_search.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox_search
            // 
            textBox_search.BackColor = Color.FromArgb(192, 255, 192);
            textBox_search.BorderStyle = BorderStyle.None;
            textBox_search.Dock = DockStyle.Bottom;
            textBox_search.Font = new Font("Segoe UI", 16.2F);
            textBox_search.Location = new Point(0, 84);
            textBox_search.Margin = new Padding(0);
            textBox_search.Name = "textBox_search";
            textBox_search.Size = new Size(295, 36);
            textBox_search.TabIndex = 0;
            textBox_search.TextAlign = HorizontalAlignment.Center;
            textBox_search.KeyDown += textBox_search_KeyDown;
            // 
            // tableLayoutPanel_right
            // 
            tableLayoutPanel_right.ColumnCount = 1;
            tableLayoutPanel_right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_right.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel_right.Controls.Add(customGroupBox_right_top, 0, 0);
            tableLayoutPanel_right.Controls.Add(customGroupBox_right_bottom, 0, 1);
            tableLayoutPanel_right.Dock = DockStyle.Fill;
            tableLayoutPanel_right.Location = new Point(315, 0);
            tableLayoutPanel_right.Margin = new Padding(0);
            tableLayoutPanel_right.Name = "tableLayoutPanel_right";
            tableLayoutPanel_right.RowCount = 2;
            tableLayoutPanel_right.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tableLayoutPanel_right.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_right.Size = new Size(945, 707);
            tableLayoutPanel_right.TabIndex = 2;
            // 
            // customGroupBox_right_top
            // 
            customGroupBox_right_top.BackColor = Color.Transparent;
            customGroupBox_right_top.BorderColor = Color.White;
            customGroupBox_right_top.BorderRadius = 30;
            customGroupBox_right_top.BorderThickness = 20;
            customGroupBox_right_top.Controls.Add(tableLayoutPanel_top);
            customGroupBox_right_top.Dock = DockStyle.Fill;
            customGroupBox_right_top.Font = new Font("Segoe UI", 1F);
            customGroupBox_right_top.Location = new Point(10, 0);
            customGroupBox_right_top.Margin = new Padding(10, 0, 10, 0);
            customGroupBox_right_top.Name = "customGroupBox_right_top";
            customGroupBox_right_top.Padding = new Padding(10);
            customGroupBox_right_top.Size = new Size(925, 120);
            customGroupBox_right_top.TabIndex = 0;
            customGroupBox_right_top.TabStop = false;
            // 
            // tableLayoutPanel_top
            // 
            tableLayoutPanel_top.BackColor = Color.White;
            tableLayoutPanel_top.ColumnCount = 4;
            tableLayoutPanel_top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            tableLayoutPanel_top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tableLayoutPanel_top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel_top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tableLayoutPanel_top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel_top.Controls.Add(button_sort, 0, 0);
            tableLayoutPanel_top.Controls.Add(pictureBox_item, 1, 0);
            tableLayoutPanel_top.Controls.Add(tableLayoutPanel_name, 2, 0);
            tableLayoutPanel_top.Controls.Add(button_excel, 3, 0);
            tableLayoutPanel_top.Dock = DockStyle.Fill;
            tableLayoutPanel_top.Location = new Point(10, 13);
            tableLayoutPanel_top.Margin = new Padding(0);
            tableLayoutPanel_top.Name = "tableLayoutPanel_top";
            tableLayoutPanel_top.RowCount = 1;
            tableLayoutPanel_top.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel_top.Size = new Size(905, 97);
            tableLayoutPanel_top.TabIndex = 5;
            // 
            // button_excel
            // 
            button_excel.BackColor = Color.Transparent;
            button_excel.BackgroundImageLayout = ImageLayout.Zoom;
            button_excel.Dock = DockStyle.Fill;
            button_excel.FlatAppearance.BorderSize = 0;
            button_excel.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button_excel.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button_excel.FlatStyle = FlatStyle.Flat;
            button_excel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            button_excel.ForeColor = Color.Black;
            button_excel.Location = new Point(755, 0);
            button_excel.Margin = new Padding(0);
            button_excel.Name = "button_excel";
            button_excel.Size = new Size(150, 97);
            button_excel.TabIndex = 0;
            button_excel.Text = "โหลด";
            button_excel.TextAlign = ContentAlignment.BottomCenter;
            button_excel.TextImageRelation = TextImageRelation.ImageAboveText;
            button_excel.UseVisualStyleBackColor = false;
            button_excel.Visible = false;
            button_excel.Click += button_excel_Click;
            button_excel.MouseEnter += button_excel_MouseEnter;
            button_excel.MouseLeave += button_excel_MouseLeave;
            // 
            // backgroundWorker_report
            // 
            backgroundWorker_report.WorkerSupportsCancellation = true;
            backgroundWorker_report.DoWork += backgroundWorker_report_DoWork;
            backgroundWorker_report.RunWorkerCompleted += backgroundWorker_report_RunWorkerCompleted;
            // 
            // Form_Report_Profit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(1260, 707);
            Controls.Add(tableLayoutPanel_back);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form_Report_Profit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Form_Report_Profit";
            FormClosed += Form_Report_Sale_FormClosed;
            Load += Form_Report_Profit_Load;
            tableLayoutPanel_date.ResumeLayout(false);
            customGroupBox_right_bottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView_trans).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_item).EndInit();
            tableLayoutPanel_name.ResumeLayout(false);
            tableLayoutPanel_back.ResumeLayout(false);
            customGroupBox_left.ResumeLayout(false);
            tableLayoutPanel_left.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView_item).EndInit();
            panel_search.ResumeLayout(false);
            panel_search.PerformLayout();
            tableLayoutPanel_right.ResumeLayout(false);
            customGroupBox_right_top.ResumeLayout(false);
            tableLayoutPanel_top.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel_date;
        private Label label_date_from;
        private Button button_back_date_from;
        private Button button_next_date_from;
        private Button button_next_date_to;
        private Button button_back_date_to;
        private Label label_date_to;
        private Label label2;
        private Button button_sort;
        private CustomGroupBox customGroupBox_right_bottom;
        private DataGridView dataGridView_trans;
        private System.ComponentModel.BackgroundWorker backgroundWorker_excel;
        private PictureBox pictureBox_item;
        private System.Windows.Forms.Timer timer_search;
        private TableLayoutPanel tableLayoutPanel_name;
        private Label label_item_name;
        private System.Windows.Forms.Timer timer_date;
        private TableLayoutPanel tableLayoutPanel_back;
        private CustomGroupBox customGroupBox_left;
        private TableLayoutPanel tableLayoutPanel_left;
        private DataGridView dataGridView_item;
        private DataGridViewTextBoxColumn small_barcode;
        private DataGridViewTextBoxColumn code;
        private DataGridViewTextBoxColumn group_main;
        private DataGridViewTextBoxColumn group_sub;
        private DataGridViewTextBoxColumn name;
        private Panel panel_search;
        private Label label_search;
        private TextBox textBox_search;
        private TableLayoutPanel tableLayoutPanel_right;
        private CustomGroupBox customGroupBox_right_top;
        private TableLayoutPanel tableLayoutPanel_top;
        private Button button_excel;
        private System.ComponentModel.BackgroundWorker backgroundWorker_report;
        private DataGridViewTextBoxColumn fill1;
        private DataGridViewTextBoxColumn no;
        private DataGridViewTextBoxColumn item_code;
        private DataGridViewTextBoxColumn item_name;
        private DataGridViewTextBoxColumn item_qty;
        private DataGridViewTextBoxColumn item_unit;
        private DataGridViewTextBoxColumn price_sum;
        private DataGridViewTextBoxColumn discount;
        private DataGridViewTextBoxColumn price_net;
        private DataGridViewTextBoxColumn cost;
        private DataGridViewTextBoxColumn profit;
        private DataGridViewTextBoxColumn fill2;
    }
}