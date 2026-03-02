namespace DivaSongIndexer
{
    partial class IndexViewerForm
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
            pvDataPreviewDataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pvDataPreviewDataGridView).BeginInit();
            SuspendLayout();
            // 
            // pvDataPreviewDataGridView
            // 
            pvDataPreviewDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            pvDataPreviewDataGridView.Location = new Point(10, 10);
            pvDataPreviewDataGridView.Name = "pvDataPreviewDataGridView";
            pvDataPreviewDataGridView.ReadOnly = true;
            pvDataPreviewDataGridView.RowTemplate.Height = 25;
            pvDataPreviewDataGridView.Size = new Size(965, 600);
            pvDataPreviewDataGridView.TabIndex = 0;
            // 
            // IndexPreviewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 661);
            Controls.Add(pvDataPreviewDataGridView);
            Name = "IndexPreviewForm";
            Text = "IndexPreviewForm";
            ((System.ComponentModel.ISupportInitialize)pvDataPreviewDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView pvDataPreviewDataGridView;
    }
}