#nullable disable

namespace Project.V12
{
    partial class FormMain_SNV
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            toolTipHints_SNV = new ToolTip(components);
            menuStripMain_SNV = new MenuStrip();
            toolStripMenuItemFile_SNV = new ToolStripMenuItem();
            toolStripMenuItemOpen_SNV = new ToolStripMenuItem();
            toolStripMenuItemSave_SNV = new ToolStripMenuItem();
            toolStripMenuItemSaveAs_SNV = new ToolStripMenuItem();
            toolStripSeparatorFile_SNV = new ToolStripSeparator();
            toolStripMenuItemExit_SNV = new ToolStripMenuItem();
            toolStripMenuItemData_SNV = new ToolStripMenuItem();
            toolStripMenuItemAdd_SNV = new ToolStripMenuItem();
            toolStripMenuItemEdit_SNV = new ToolStripMenuItem();
            toolStripMenuItemDelete_SNV = new ToolStripMenuItem();
            toolStripMenuItemHelp_SNV = new ToolStripMenuItem();
            toolStripMenuItemGuide_SNV = new ToolStripMenuItem();
            toolStripMenuItemAbout_SNV = new ToolStripMenuItem();
            toolStripMain_SNV = new ToolStrip();
            toolStripButtonOpen_SNV = new ToolStripButton();
            toolStripButtonSave_SNV = new ToolStripButton();
            toolStripSeparatorSave_SNV = new ToolStripSeparator();
            toolStripButtonAdd_SNV = new ToolStripButton();
            toolStripButtonEdit_SNV = new ToolStripButton();
            toolStripButtonDelete_SNV = new ToolStripButton();
            toolStripSeparatorEdit_SNV = new ToolStripSeparator();
            toolStripButtonFilter_SNV = new ToolStripButton();
            toolStripButtonResetFilter_SNV = new ToolStripButton();
            toolStripButtonStatistics_SNV = new ToolStripButton();
            statusStripMain_SNV = new StatusStrip();
            toolStripStatusLabelCount_SNV = new ToolStripStatusLabel();
            toolStripStatusLabelFile_SNV = new ToolStripStatusLabel();
            toolStripStatusLabelSort_SNV = new ToolStripStatusLabel();
            tableLayoutPanelMainRoot_SNV = new TableLayoutPanel();
            flowLayoutPanelSearch_SNV = new FlowLayoutPanel();
            labelSearch_SNV = new Label();
            textBoxSearch_SNV = new TextBox();
            buttonSearch_SNV = new Button();
            buttonClearSearch_SNV = new Button();
            dataGridViewComputers_SNV = new DataGridView();
            dataGridViewTextBoxColumnId_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnManufacturer_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnModel_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnCpuType_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnClockGHz_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnRamGB_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnStorageGB_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnReleaseDate_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnPriceRub_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnSellerName_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnSellerAddress_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnSellerPhone_SNV = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumnSellerNote_SNV = new DataGridViewTextBoxColumn();
            openFileDialogCsv_SNV = new OpenFileDialog();
            saveFileDialogCsv_SNV = new SaveFileDialog();
            menuStripMain_SNV.SuspendLayout();
            toolStripMain_SNV.SuspendLayout();
            statusStripMain_SNV.SuspendLayout();
            tableLayoutPanelMainRoot_SNV.SuspendLayout();
            flowLayoutPanelSearch_SNV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_SNV).BeginInit();
            SuspendLayout();
            // 
            // menuStripMain_SNV
            // 
            menuStripMain_SNV.Items.AddRange(new ToolStripItem[] { toolStripMenuItemFile_SNV, toolStripMenuItemData_SNV, toolStripMenuItemHelp_SNV });
            menuStripMain_SNV.Location = new Point(0, 0);
            menuStripMain_SNV.Name = "menuStripMain_SNV";
            menuStripMain_SNV.Size = new Size(1280, 24);
            menuStripMain_SNV.TabIndex = 2;
            menuStripMain_SNV.Text = "menuStripMain_SNV";
            // 
            // toolStripMenuItemFile_SNV
            // 
            toolStripMenuItemFile_SNV.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemOpen_SNV, toolStripMenuItemSave_SNV, toolStripMenuItemSaveAs_SNV, toolStripSeparatorFile_SNV, toolStripMenuItemExit_SNV });
            toolStripMenuItemFile_SNV.Name = "toolStripMenuItemFile_SNV";
            toolStripMenuItemFile_SNV.Size = new Size(48, 20);
            toolStripMenuItemFile_SNV.Text = "Файл";
            // 
            // toolStripMenuItemOpen_SNV
            // 
            toolStripMenuItemOpen_SNV.Name = "toolStripMenuItemOpen_SNV";
            toolStripMenuItemOpen_SNV.Size = new Size(180, 22);
            toolStripMenuItemOpen_SNV.Text = "Открыть CSV…";
            toolStripMenuItemOpen_SNV.Click += OpenFile_Click;
            // 
            // toolStripMenuItemSave_SNV
            // 
            toolStripMenuItemSave_SNV.Name = "toolStripMenuItemSave_SNV";
            toolStripMenuItemSave_SNV.Size = new Size(180, 22);
            toolStripMenuItemSave_SNV.Text = "Сохранить";
            toolStripMenuItemSave_SNV.Click += SaveFile_Click;
            // 
            // toolStripMenuItemSaveAs_SNV
            // 
            toolStripMenuItemSaveAs_SNV.Name = "toolStripMenuItemSaveAs_SNV";
            toolStripMenuItemSaveAs_SNV.Size = new Size(180, 22);
            toolStripMenuItemSaveAs_SNV.Text = "Сохранить как…";
            toolStripMenuItemSaveAs_SNV.Click += SaveFileAs_Click;
            // 
            // toolStripSeparatorFile_SNV
            // 
            toolStripSeparatorFile_SNV.Name = "toolStripSeparatorFile_SNV";
            toolStripSeparatorFile_SNV.Size = new Size(177, 6);
            // 
            // toolStripMenuItemExit_SNV
            // 
            toolStripMenuItemExit_SNV.Name = "toolStripMenuItemExit_SNV";
            toolStripMenuItemExit_SNV.Size = new Size(180, 22);
            toolStripMenuItemExit_SNV.Text = "Выход";
            toolStripMenuItemExit_SNV.Click += Exit_Click;
            // 
            // toolStripMenuItemData_SNV
            // 
            toolStripMenuItemData_SNV.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemAdd_SNV, toolStripMenuItemEdit_SNV, toolStripMenuItemDelete_SNV });
            toolStripMenuItemData_SNV.Name = "toolStripMenuItemData_SNV";
            toolStripMenuItemData_SNV.Size = new Size(62, 20);
            toolStripMenuItemData_SNV.Text = "Данные";
            // 
            // toolStripMenuItemAdd_SNV
            // 
            toolStripMenuItemAdd_SNV.Name = "toolStripMenuItemAdd_SNV";
            toolStripMenuItemAdd_SNV.Size = new Size(180, 22);
            toolStripMenuItemAdd_SNV.Text = "Добавить ПК…";
            toolStripMenuItemAdd_SNV.Click += AddComputer_Click;
            // 
            // toolStripMenuItemEdit_SNV
            // 
            toolStripMenuItemEdit_SNV.Name = "toolStripMenuItemEdit_SNV";
            toolStripMenuItemEdit_SNV.Size = new Size(180, 22);
            toolStripMenuItemEdit_SNV.Text = "Изменить";
            toolStripMenuItemEdit_SNV.Click += EditComputer_Click;
            // 
            // toolStripMenuItemDelete_SNV
            // 
            toolStripMenuItemDelete_SNV.Name = "toolStripMenuItemDelete_SNV";
            toolStripMenuItemDelete_SNV.Size = new Size(180, 22);
            toolStripMenuItemDelete_SNV.Text = "Удалить";
            toolStripMenuItemDelete_SNV.Click += DeleteComputer_Click;
            // 
            // toolStripMenuItemHelp_SNV
            // 
            toolStripMenuItemHelp_SNV.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemGuide_SNV, toolStripMenuItemAbout_SNV });
            toolStripMenuItemHelp_SNV.Name = "toolStripMenuItemHelp_SNV";
            toolStripMenuItemHelp_SNV.Size = new Size(65, 20);
            toolStripMenuItemHelp_SNV.Text = "Справка";
            // 
            // toolStripMenuItemGuide_SNV
            // 
            toolStripMenuItemGuide_SNV.Name = "toolStripMenuItemGuide_SNV";
            toolStripMenuItemGuide_SNV.Size = new Size(221, 22);
            toolStripMenuItemGuide_SNV.Text = "Руководство пользователя";
            toolStripMenuItemGuide_SNV.Click += ShowUserGuide_Click;
            // 
            // toolStripMenuItemAbout_SNV
            // 
            toolStripMenuItemAbout_SNV.Name = "toolStripMenuItemAbout_SNV";
            toolStripMenuItemAbout_SNV.Size = new Size(221, 22);
            toolStripMenuItemAbout_SNV.Text = "О разработчике";
            toolStripMenuItemAbout_SNV.Click += ShowAbout_Click;
            // 
            // toolStripMain_SNV
            // 
            toolStripMain_SNV.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain_SNV.Items.AddRange(new ToolStripItem[] { toolStripButtonOpen_SNV, toolStripButtonSave_SNV, toolStripSeparatorSave_SNV, toolStripButtonAdd_SNV, toolStripButtonEdit_SNV, toolStripButtonDelete_SNV, toolStripSeparatorEdit_SNV, toolStripButtonFilter_SNV, toolStripButtonResetFilter_SNV, toolStripButtonStatistics_SNV });
            toolStripMain_SNV.Location = new Point(0, 24);
            toolStripMain_SNV.Name = "toolStripMain_SNV";
            toolStripMain_SNV.Padding = new Padding(6, 2, 6, 2);
            toolStripMain_SNV.Size = new Size(1280, 27);
            toolStripMain_SNV.TabIndex = 3;
            toolStripMain_SNV.Text = "toolStripMain_SNV";
            // 
            // toolStripButtonOpen_SNV
            // 
            toolStripButtonOpen_SNV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpen_SNV.Name = "toolStripButtonOpen_SNV";
            toolStripButtonOpen_SNV.Size = new Size(58, 20);
            toolStripButtonOpen_SNV.Text = "Открыть";
            toolStripButtonOpen_SNV.ToolTipText = "Открыть CSV-файл реестра";
            toolStripButtonOpen_SNV.Click += OpenFile_Click;
            // 
            // toolStripButtonSave_SNV
            // 
            toolStripButtonSave_SNV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSave_SNV.Name = "toolStripButtonSave_SNV";
            toolStripButtonSave_SNV.Size = new Size(70, 20);
            toolStripButtonSave_SNV.Text = "Сохранить";
            toolStripButtonSave_SNV.ToolTipText = "Сохранить изменения в CSV-файл";
            toolStripButtonSave_SNV.Click += SaveFile_Click;
            // 
            // toolStripSeparatorSave_SNV
            // 
            toolStripSeparatorSave_SNV.Name = "toolStripSeparatorSave_SNV";
            toolStripSeparatorSave_SNV.Size = new Size(6, 23);
            // 
            // toolStripButtonAdd_SNV
            // 
            toolStripButtonAdd_SNV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAdd_SNV.Name = "toolStripButtonAdd_SNV";
            toolStripButtonAdd_SNV.Size = new Size(63, 20);
            toolStripButtonAdd_SNV.Text = "Добавить";
            toolStripButtonAdd_SNV.ToolTipText = "Добавить новую запись о персональной ЭВМ";
            toolStripButtonAdd_SNV.Click += AddComputer_Click;
            // 
            // toolStripButtonEdit_SNV
            // 
            toolStripButtonEdit_SNV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonEdit_SNV.Enabled = false;
            toolStripButtonEdit_SNV.Name = "toolStripButtonEdit_SNV";
            toolStripButtonEdit_SNV.Size = new Size(65, 20);
            toolStripButtonEdit_SNV.Text = "Изменить";
            toolStripButtonEdit_SNV.ToolTipText = "Редактировать выбранную запись (двойной щелчок по строке)";
            toolStripButtonEdit_SNV.Click += EditComputer_Click;
            // 
            // toolStripButtonDelete_SNV
            // 
            toolStripButtonDelete_SNV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonDelete_SNV.Enabled = false;
            toolStripButtonDelete_SNV.Name = "toolStripButtonDelete_SNV";
            toolStripButtonDelete_SNV.Size = new Size(55, 20);
            toolStripButtonDelete_SNV.Text = "Удалить";
            toolStripButtonDelete_SNV.ToolTipText = "Удалить выбранную запись";
            toolStripButtonDelete_SNV.Click += DeleteComputer_Click;
            // 
            // toolStripSeparatorEdit_SNV
            // 
            toolStripSeparatorEdit_SNV.Name = "toolStripSeparatorEdit_SNV";
            toolStripSeparatorEdit_SNV.Size = new Size(6, 23);
            // 
            // toolStripButtonFilter_SNV
            // 
            toolStripButtonFilter_SNV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonFilter_SNV.Name = "toolStripButtonFilter_SNV";
            toolStripButtonFilter_SNV.Size = new Size(61, 20);
            toolStripButtonFilter_SNV.Text = "Фильтр…";
            toolStripButtonFilter_SNV.ToolTipText = "Открыть окно расширенного фильтра (изготовитель, диапазоны, период)";
            toolStripButtonFilter_SNV.Click += Filter_Click;
            // 
            // toolStripButtonResetFilter_SNV
            // 
            toolStripButtonResetFilter_SNV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonResetFilter_SNV.Name = "toolStripButtonResetFilter_SNV";
            toolStripButtonResetFilter_SNV.Size = new Size(108, 20);
            toolStripButtonResetFilter_SNV.Text = "Сбросить фильтр";
            toolStripButtonResetFilter_SNV.ToolTipText = "Снять фильтр и поиск, вернуть сортировку по ID";
            toolStripButtonResetFilter_SNV.Click += ResetFilter_Click;
            // 
            // toolStripButtonStatistics_SNV
            // 
            toolStripButtonStatistics_SNV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonStatistics_SNV.Name = "toolStripButtonStatistics_SNV";
            toolStripButtonStatistics_SNV.Size = new Size(72, 20);
            toolStripButtonStatistics_SNV.Text = "Статистика";
            toolStripButtonStatistics_SNV.ToolTipText = "Статистика и диаграмма по текущей выборке";
            toolStripButtonStatistics_SNV.Click += ShowStatistics_Click;
            // 
            // statusStripMain_SNV
            // 
            statusStripMain_SNV.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelCount_SNV, toolStripStatusLabelFile_SNV, toolStripStatusLabelSort_SNV });
            statusStripMain_SNV.Location = new Point(0, 818);
            statusStripMain_SNV.Name = "statusStripMain_SNV";
            statusStripMain_SNV.Size = new Size(1280, 22);
            statusStripMain_SNV.SizingGrip = false;
            statusStripMain_SNV.TabIndex = 4;
            statusStripMain_SNV.Text = "statusStripMain_SNV";
            // 
            // toolStripStatusLabelCount_SNV
            // 
            toolStripStatusLabelCount_SNV.Name = "toolStripStatusLabelCount_SNV";
            toolStripStatusLabelCount_SNV.Size = new Size(96, 17);
            toolStripStatusLabelCount_SNV.Text = "Показано: 0 из 0";
            // 
            // toolStripStatusLabelFile_SNV
            // 
            toolStripStatusLabelFile_SNV.Name = "toolStripStatusLabelFile_SNV";
            toolStripStatusLabelFile_SNV.Size = new Size(1070, 17);
            toolStripStatusLabelFile_SNV.Spring = true;
            toolStripStatusLabelFile_SNV.Text = "Файл не выбран";
            toolStripStatusLabelFile_SNV.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabelSort_SNV
            // 
            toolStripStatusLabelSort_SNV.Name = "toolStripStatusLabelSort_SNV";
            toolStripStatusLabelSort_SNV.Size = new Size(99, 17);
            toolStripStatusLabelSort_SNV.Text = "Сортировка: ID ↑";
            // 
            // tableLayoutPanelMainRoot_SNV
            // 
            tableLayoutPanelMainRoot_SNV.ColumnCount = 1;
            tableLayoutPanelMainRoot_SNV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMainRoot_SNV.Controls.Add(flowLayoutPanelSearch_SNV, 0, 0);
            tableLayoutPanelMainRoot_SNV.Controls.Add(dataGridViewComputers_SNV, 0, 1);
            tableLayoutPanelMainRoot_SNV.Dock = DockStyle.Fill;
            tableLayoutPanelMainRoot_SNV.Location = new Point(0, 51);
            tableLayoutPanelMainRoot_SNV.Name = "tableLayoutPanelMainRoot_SNV";
            tableLayoutPanelMainRoot_SNV.RowCount = 2;
            tableLayoutPanelMainRoot_SNV.RowStyles.Add(new RowStyle());
            tableLayoutPanelMainRoot_SNV.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelMainRoot_SNV.Size = new Size(1280, 767);
            tableLayoutPanelMainRoot_SNV.TabIndex = 0;
            // 
            // flowLayoutPanelSearch_SNV
            // 
            flowLayoutPanelSearch_SNV.AutoSize = true;
            flowLayoutPanelSearch_SNV.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanelSearch_SNV.BackColor = Color.FromArgb(239, 244, 249);
            flowLayoutPanelSearch_SNV.Controls.Add(labelSearch_SNV);
            flowLayoutPanelSearch_SNV.Controls.Add(textBoxSearch_SNV);
            flowLayoutPanelSearch_SNV.Controls.Add(buttonSearch_SNV);
            flowLayoutPanelSearch_SNV.Controls.Add(buttonClearSearch_SNV);
            flowLayoutPanelSearch_SNV.Dock = DockStyle.Fill;
            flowLayoutPanelSearch_SNV.Location = new Point(0, 0);
            flowLayoutPanelSearch_SNV.Margin = new Padding(0);
            flowLayoutPanelSearch_SNV.Name = "flowLayoutPanelSearch_SNV";
            flowLayoutPanelSearch_SNV.Padding = new Padding(12, 9, 12, 9);
            flowLayoutPanelSearch_SNV.Size = new Size(1280, 53);
            flowLayoutPanelSearch_SNV.TabIndex = 0;
            flowLayoutPanelSearch_SNV.WrapContents = false;
            // 
            // labelSearch_SNV
            // 
            labelSearch_SNV.AutoSize = true;
            labelSearch_SNV.Location = new Point(15, 19);
            labelSearch_SNV.Margin = new Padding(3, 10, 6, 3);
            labelSearch_SNV.Name = "labelSearch_SNV";
            labelSearch_SNV.Size = new Size(45, 15);
            labelSearch_SNV.TabIndex = 0;
            labelSearch_SNV.Text = "Поиск:";
            // 
            // textBoxSearch_SNV
            // 
            textBoxSearch_SNV.Location = new Point(69, 12);
            textBoxSearch_SNV.Margin = new Padding(3, 3, 12, 3);
            textBoxSearch_SNV.Name = "textBoxSearch_SNV";
            textBoxSearch_SNV.PlaceholderText = "Изготовитель, модель, процессор, продавец…";
            textBoxSearch_SNV.Size = new Size(340, 23);
            textBoxSearch_SNV.TabIndex = 1;
            textBoxSearch_SNV.TextChanged += textBoxSearch_SNV_TextChanged;
            // 
            // buttonSearch_SNV
            // 
            buttonSearch_SNV.Location = new Point(424, 12);
            buttonSearch_SNV.Margin = new Padding(3, 3, 8, 3);
            buttonSearch_SNV.Name = "buttonSearch_SNV";
            buttonSearch_SNV.Size = new Size(88, 29);
            buttonSearch_SNV.TabIndex = 2;
            buttonSearch_SNV.Text = "Найти";
            buttonSearch_SNV.UseVisualStyleBackColor = true;
            buttonSearch_SNV.Click += Search_Click;
            // 
            // buttonClearSearch_SNV
            // 
            buttonClearSearch_SNV.Location = new Point(523, 12);
            buttonClearSearch_SNV.Margin = new Padding(3, 3, 8, 3);
            buttonClearSearch_SNV.Name = "buttonClearSearch_SNV";
            buttonClearSearch_SNV.Size = new Size(125, 29);
            buttonClearSearch_SNV.TabIndex = 3;
            buttonClearSearch_SNV.Text = "Очистить поиск";
            buttonClearSearch_SNV.UseVisualStyleBackColor = true;
            buttonClearSearch_SNV.Click += ClearSearch_Click;
            // 
            // dataGridViewComputers_SNV
            // 
            dataGridViewComputers_SNV.AllowUserToAddRows = false;
            dataGridViewComputers_SNV.AllowUserToDeleteRows = false;
            dataGridViewComputers_SNV.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(246, 249, 252);
            dataGridViewComputers_SNV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewComputers_SNV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewComputers_SNV.BackgroundColor = Color.White;
            dataGridViewComputers_SNV.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewComputers_SNV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(232, 239, 246);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(28, 43, 58);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(204, 226, 245);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(16, 35, 55);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewComputers_SNV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewComputers_SNV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewComputers_SNV.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumnId_SNV, dataGridViewTextBoxColumnManufacturer_SNV, dataGridViewTextBoxColumnModel_SNV, dataGridViewTextBoxColumnCpuType_SNV, dataGridViewTextBoxColumnClockGHz_SNV, dataGridViewTextBoxColumnRamGB_SNV, dataGridViewTextBoxColumnStorageGB_SNV, dataGridViewTextBoxColumnReleaseDate_SNV, dataGridViewTextBoxColumnPriceRub_SNV, dataGridViewTextBoxColumnSellerName_SNV, dataGridViewTextBoxColumnSellerAddress_SNV, dataGridViewTextBoxColumnSellerPhone_SNV, dataGridViewTextBoxColumnSellerNote_SNV });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 226, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(16, 35, 55);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewComputers_SNV.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewComputers_SNV.Dock = DockStyle.Fill;
            dataGridViewComputers_SNV.EnableHeadersVisualStyles = false;
            dataGridViewComputers_SNV.Location = new Point(3, 56);
            dataGridViewComputers_SNV.MultiSelect = false;
            dataGridViewComputers_SNV.Name = "dataGridViewComputers_SNV";
            dataGridViewComputers_SNV.ReadOnly = true;
            dataGridViewComputers_SNV.RowHeadersVisible = false;
            dataGridViewComputers_SNV.RowTemplate.Height = 30;
            dataGridViewComputers_SNV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewComputers_SNV.Size = new Size(1274, 708);
            dataGridViewComputers_SNV.TabIndex = 1;
            dataGridViewComputers_SNV.CellDoubleClick += dataGridViewComputers_SNV_CellDoubleClick;
            dataGridViewComputers_SNV.ColumnHeaderMouseClick += dataGridViewComputers_SNV_ColumnHeaderMouseClick;
            dataGridViewComputers_SNV.SelectionChanged += dataGridViewComputers_SNV_SelectionChanged;
            // 
            // dataGridViewTextBoxColumnId_SNV
            // 
            dataGridViewTextBoxColumnId_SNV.FillWeight = 35F;
            dataGridViewTextBoxColumnId_SNV.HeaderText = "ID";
            dataGridViewTextBoxColumnId_SNV.MinimumWidth = 38;
            dataGridViewTextBoxColumnId_SNV.Name = "dataGridViewTextBoxColumnId_SNV";
            dataGridViewTextBoxColumnId_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnId_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnManufacturer_SNV
            // 
            dataGridViewTextBoxColumnManufacturer_SNV.FillWeight = 95F;
            dataGridViewTextBoxColumnManufacturer_SNV.HeaderText = "Изготовитель";
            dataGridViewTextBoxColumnManufacturer_SNV.MinimumWidth = 88;
            dataGridViewTextBoxColumnManufacturer_SNV.Name = "dataGridViewTextBoxColumnManufacturer_SNV";
            dataGridViewTextBoxColumnManufacturer_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnManufacturer_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnModel_SNV
            // 
            dataGridViewTextBoxColumnModel_SNV.FillWeight = 80F;
            dataGridViewTextBoxColumnModel_SNV.HeaderText = "Модель";
            dataGridViewTextBoxColumnModel_SNV.MinimumWidth = 65;
            dataGridViewTextBoxColumnModel_SNV.Name = "dataGridViewTextBoxColumnModel_SNV";
            dataGridViewTextBoxColumnModel_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnModel_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnCpuType_SNV
            // 
            dataGridViewTextBoxColumnCpuType_SNV.FillWeight = 120F;
            dataGridViewTextBoxColumnCpuType_SNV.HeaderText = "Тип процессора";
            dataGridViewTextBoxColumnCpuType_SNV.MinimumWidth = 105;
            dataGridViewTextBoxColumnCpuType_SNV.Name = "dataGridViewTextBoxColumnCpuType_SNV";
            dataGridViewTextBoxColumnCpuType_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnCpuType_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnClockGHz_SNV
            // 
            dataGridViewTextBoxColumnClockGHz_SNV.FillWeight = 85F;
            dataGridViewTextBoxColumnClockGHz_SNV.HeaderText = "Частота, ГГц";
            dataGridViewTextBoxColumnClockGHz_SNV.MinimumWidth = 88;
            dataGridViewTextBoxColumnClockGHz_SNV.Name = "dataGridViewTextBoxColumnClockGHz_SNV";
            dataGridViewTextBoxColumnClockGHz_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnClockGHz_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnRamGB_SNV
            // 
            dataGridViewTextBoxColumnRamGB_SNV.FillWeight = 60F;
            dataGridViewTextBoxColumnRamGB_SNV.HeaderText = "ОЗУ, ГБ";
            dataGridViewTextBoxColumnRamGB_SNV.MinimumWidth = 60;
            dataGridViewTextBoxColumnRamGB_SNV.Name = "dataGridViewTextBoxColumnRamGB_SNV";
            dataGridViewTextBoxColumnRamGB_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnRamGB_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnStorageGB_SNV
            // 
            dataGridViewTextBoxColumnStorageGB_SNV.FillWeight = 95F;
            dataGridViewTextBoxColumnStorageGB_SNV.HeaderText = "Накопитель, ГБ";
            dataGridViewTextBoxColumnStorageGB_SNV.MinimumWidth = 95;
            dataGridViewTextBoxColumnStorageGB_SNV.Name = "dataGridViewTextBoxColumnStorageGB_SNV";
            dataGridViewTextBoxColumnStorageGB_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnStorageGB_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnReleaseDate_SNV
            // 
            dataGridViewTextBoxColumnReleaseDate_SNV.FillWeight = 90F;
            dataGridViewTextBoxColumnReleaseDate_SNV.HeaderText = "Дата выпуска";
            dataGridViewTextBoxColumnReleaseDate_SNV.MinimumWidth = 88;
            dataGridViewTextBoxColumnReleaseDate_SNV.Name = "dataGridViewTextBoxColumnReleaseDate_SNV";
            dataGridViewTextBoxColumnReleaseDate_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnReleaseDate_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnPriceRub_SNV
            // 
            dataGridViewTextBoxColumnPriceRub_SNV.FillWeight = 85F;
            dataGridViewTextBoxColumnPriceRub_SNV.HeaderText = "Цена, руб.";
            dataGridViewTextBoxColumnPriceRub_SNV.MinimumWidth = 80;
            dataGridViewTextBoxColumnPriceRub_SNV.Name = "dataGridViewTextBoxColumnPriceRub_SNV";
            dataGridViewTextBoxColumnPriceRub_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnPriceRub_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnSellerName_SNV
            // 
            dataGridViewTextBoxColumnSellerName_SNV.FillWeight = 118F;
            dataGridViewTextBoxColumnSellerName_SNV.HeaderText = "Фирма-реализатор";
            dataGridViewTextBoxColumnSellerName_SNV.MinimumWidth = 110;
            dataGridViewTextBoxColumnSellerName_SNV.Name = "dataGridViewTextBoxColumnSellerName_SNV";
            dataGridViewTextBoxColumnSellerName_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnSellerName_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnSellerAddress_SNV
            // 
            dataGridViewTextBoxColumnSellerAddress_SNV.FillWeight = 135F;
            dataGridViewTextBoxColumnSellerAddress_SNV.HeaderText = "Адрес";
            dataGridViewTextBoxColumnSellerAddress_SNV.MinimumWidth = 100;
            dataGridViewTextBoxColumnSellerAddress_SNV.Name = "dataGridViewTextBoxColumnSellerAddress_SNV";
            dataGridViewTextBoxColumnSellerAddress_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnSellerAddress_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnSellerPhone_SNV
            // 
            dataGridViewTextBoxColumnSellerPhone_SNV.FillWeight = 88F;
            dataGridViewTextBoxColumnSellerPhone_SNV.HeaderText = "Телефон";
            dataGridViewTextBoxColumnSellerPhone_SNV.MinimumWidth = 80;
            dataGridViewTextBoxColumnSellerPhone_SNV.Name = "dataGridViewTextBoxColumnSellerPhone_SNV";
            dataGridViewTextBoxColumnSellerPhone_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnSellerPhone_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // dataGridViewTextBoxColumnSellerNote_SNV
            // 
            dataGridViewTextBoxColumnSellerNote_SNV.FillWeight = 115F;
            dataGridViewTextBoxColumnSellerNote_SNV.HeaderText = "Примечание";
            dataGridViewTextBoxColumnSellerNote_SNV.MinimumWidth = 95;
            dataGridViewTextBoxColumnSellerNote_SNV.Name = "dataGridViewTextBoxColumnSellerNote_SNV";
            dataGridViewTextBoxColumnSellerNote_SNV.ReadOnly = true;
            dataGridViewTextBoxColumnSellerNote_SNV.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // openFileDialogCsv_SNV
            // 
            openFileDialogCsv_SNV.DefaultExt = "csv";
            openFileDialogCsv_SNV.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogCsv_SNV.RestoreDirectory = true;
            openFileDialogCsv_SNV.Title = "Открыть реестр персональных ЭВМ";
            // 
            // saveFileDialogCsv_SNV
            // 
            saveFileDialogCsv_SNV.DefaultExt = "csv";
            saveFileDialogCsv_SNV.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogCsv_SNV.RestoreDirectory = true;
            saveFileDialogCsv_SNV.Title = "Сохранить реестр персональных ЭВМ";
            // 
            // FormMain_SNV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 250);
            ClientSize = new Size(1280, 840);
            Controls.Add(tableLayoutPanelMainRoot_SNV);
            Controls.Add(statusStripMain_SNV);
            Controls.Add(toolStripMain_SNV);
            Controls.Add(menuStripMain_SNV);
            Font = new Font("Segoe UI", 9F);
            MainMenuStrip = menuStripMain_SNV;
            MinimumSize = new Size(1100, 700);
            Name = "FormMain_SNV";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Персональные ЭВМ — реестр ПК";
            menuStripMain_SNV.ResumeLayout(false);
            menuStripMain_SNV.PerformLayout();
            toolStripMain_SNV.ResumeLayout(false);
            toolStripMain_SNV.PerformLayout();
            statusStripMain_SNV.ResumeLayout(false);
            statusStripMain_SNV.PerformLayout();
            tableLayoutPanelMainRoot_SNV.ResumeLayout(false);
            tableLayoutPanelMainRoot_SNV.PerformLayout();
            flowLayoutPanelSearch_SNV.ResumeLayout(false);
            flowLayoutPanelSearch_SNV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_SNV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolTip toolTipHints_SNV;
        private MenuStrip menuStripMain_SNV;
        private ToolStripMenuItem toolStripMenuItemFile_SNV;
        private ToolStripMenuItem toolStripMenuItemOpen_SNV;
        private ToolStripMenuItem toolStripMenuItemSave_SNV;
        private ToolStripMenuItem toolStripMenuItemSaveAs_SNV;
        private ToolStripSeparator toolStripSeparatorFile_SNV;
        private ToolStripMenuItem toolStripMenuItemExit_SNV;
        private ToolStripMenuItem toolStripMenuItemData_SNV;
        private ToolStripMenuItem toolStripMenuItemAdd_SNV;
        private ToolStripMenuItem toolStripMenuItemEdit_SNV;
        private ToolStripMenuItem toolStripMenuItemDelete_SNV;
        private ToolStripMenuItem toolStripMenuItemHelp_SNV;
        private ToolStripMenuItem toolStripMenuItemGuide_SNV;
        private ToolStripMenuItem toolStripMenuItemAbout_SNV;
        private ToolStrip toolStripMain_SNV;
        private ToolStripButton toolStripButtonOpen_SNV;
        private ToolStripButton toolStripButtonSave_SNV;
        private ToolStripSeparator toolStripSeparatorSave_SNV;
        private ToolStripButton toolStripButtonAdd_SNV;
        private ToolStripButton toolStripButtonEdit_SNV;
        private ToolStripButton toolStripButtonDelete_SNV;
        private ToolStripSeparator toolStripSeparatorEdit_SNV;
        private ToolStripButton toolStripButtonFilter_SNV;
        private ToolStripButton toolStripButtonResetFilter_SNV;
        private ToolStripButton toolStripButtonStatistics_SNV;
        private StatusStrip statusStripMain_SNV;
        private ToolStripStatusLabel toolStripStatusLabelCount_SNV;
        private ToolStripStatusLabel toolStripStatusLabelFile_SNV;
        private ToolStripStatusLabel toolStripStatusLabelSort_SNV;
        private TableLayoutPanel tableLayoutPanelMainRoot_SNV;
        private FlowLayoutPanel flowLayoutPanelSearch_SNV;
        private Label labelSearch_SNV;
        private TextBox textBoxSearch_SNV;
        private Button buttonSearch_SNV;
        private Button buttonClearSearch_SNV;
        private DataGridView dataGridViewComputers_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnId_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnManufacturer_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnModel_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnCpuType_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnClockGHz_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnRamGB_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnStorageGB_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnReleaseDate_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnPriceRub_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnSellerName_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnSellerAddress_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnSellerPhone_SNV;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnSellerNote_SNV;
        private OpenFileDialog openFileDialogCsv_SNV;
        private SaveFileDialog saveFileDialogCsv_SNV;
    }
}
