using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002B9 RID: 697
	internal partial class DataGridViewCellStyleBuilder : Form
	{
		// Token: 0x06001BA1 RID: 7073 RVA: 0x000A5150 File Offset: 0x000A3350
		public DataGridViewCellStyleBuilder(IServiceProvider serviceProvider, IComponent comp)
		{
			this.InitializeComponent();
			this.InitializeGrids();
			this.listenerDataGridView = new DataGridView();
			this.serviceProvider = serviceProvider;
			this.comp = comp;
			if (this.serviceProvider != null)
			{
				this.helpService = (IHelpService)serviceProvider.GetService(typeof(IHelpService));
			}
			this.cellStyleProperties.Site = new DataGridViewComponentPropertyGridSite(serviceProvider, comp);
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x000A51C0 File Offset: 0x000A33C0
		private void InitializeGrids()
		{
			this.sampleDataGridViewSelected.Size = new Size(100, this.Font.Height + 9);
			this.sampleDataGridView.Size = new Size(100, this.Font.Height + 9);
			this.sampleDataGridView.AccessibilityObject.Name = SR.GetString("CellStyleBuilderNormalPreviewAccName");
			DataGridViewRow dataGridViewRow = new DataGridViewRow();
			dataGridViewRow.Cells.Add(new DataGridViewCellStyleBuilder.DialogDataGridViewCell());
			dataGridViewRow.Cells[0].Value = "####";
			dataGridViewRow.Cells[0].AccessibilityObject.Name = SR.GetString("CellStyleBuilderSelectedPreviewAccName");
			this.sampleDataGridViewSelected.Columns.Add(new DataGridViewTextBoxColumn());
			this.sampleDataGridViewSelected.Rows.Add(dataGridViewRow);
			this.sampleDataGridViewSelected.Rows[0].Selected = true;
			this.sampleDataGridViewSelected.AccessibilityObject.Name = SR.GetString("CellStyleBuilderSelectedPreviewAccName");
			dataGridViewRow = new DataGridViewRow();
			dataGridViewRow.Cells.Add(new DataGridViewCellStyleBuilder.DialogDataGridViewCell());
			dataGridViewRow.Cells[0].Value = "####";
			dataGridViewRow.Cells[0].AccessibilityObject.Name = SR.GetString("CellStyleBuilderNormalPreviewAccName");
			this.sampleDataGridView.Columns.Add(new DataGridViewTextBoxColumn());
			this.sampleDataGridView.Rows.Add(dataGridViewRow);
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x000A5342 File Offset: 0x000A3542
		// (set) Token: 0x06001BA4 RID: 7076 RVA: 0x000A534C File Offset: 0x000A354C
		public DataGridViewCellStyle CellStyle
		{
			get
			{
				return this.cellStyle;
			}
			set
			{
				this.cellStyle = new DataGridViewCellStyle(value);
				this.cellStyleProperties.SelectedObject = this.cellStyle;
				this.ListenerDataGridViewDefaultCellStyleChanged(null, EventArgs.Empty);
				this.listenerDataGridView.DefaultCellStyle = this.cellStyle;
				this.listenerDataGridView.DefaultCellStyleChanged += this.ListenerDataGridViewDefaultCellStyleChanged;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x000A53AA File Offset: 0x000A35AA
		public ITypeDescriptorContext Context
		{
			set
			{
				this.context = value;
			}
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x000A53B4 File Offset: 0x000A35B4
		private void ListenerDataGridViewDefaultCellStyleChanged(object sender, EventArgs e)
		{
			DataGridViewCellStyle defaultCellStyle = new DataGridViewCellStyle(this.cellStyle);
			this.sampleDataGridView.DefaultCellStyle = defaultCellStyle;
			this.sampleDataGridViewSelected.DefaultCellStyle = defaultCellStyle;
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x000A5C35 File Offset: 0x000A3E35
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if ((keyData & Keys.Modifiers) == Keys.None && (keyData & Keys.KeyCode) == Keys.Escape)
			{
				base.Close();
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x000A5C5A File Offset: 0x000A3E5A
		private void DataGridViewCellStyleBuilder_HelpButtonClicked(object sender, CancelEventArgs e)
		{
			e.Cancel = true;
			this.DataGridViewCellStyleBuilder_HelpRequestHandled();
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x000A5C69 File Offset: 0x000A3E69
		private void DataGridViewCellStyleBuilder_HelpRequested(object sender, HelpEventArgs e)
		{
			e.Handled = true;
			this.DataGridViewCellStyleBuilder_HelpRequestHandled();
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x000A5C78 File Offset: 0x000A3E78
		private void DataGridViewCellStyleBuilder_HelpRequestHandled()
		{
			IHelpService helpService = this.context.GetService(typeof(IHelpService)) as IHelpService;
			if (helpService != null)
			{
				helpService.ShowHelpFromKeyword("vs.CellStyleDialog");
			}
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x000A5CB0 File Offset: 0x000A3EB0
		private void DataGridViewCellStyleBuilder_Load(object sender, EventArgs e)
		{
			this.sampleDataGridView.ClearSelection();
			this.sampleDataGridView.Rows[0].Height = this.sampleDataGridView.Height;
			this.sampleDataGridView.Columns[0].Width = this.sampleDataGridView.Width;
			this.sampleDataGridViewSelected.Rows[0].Height = this.sampleDataGridViewSelected.Height;
			this.sampleDataGridViewSelected.Columns[0].Width = this.sampleDataGridViewSelected.Width;
			this.sampleDataGridView.Layout += this.sampleDataGridView_Layout;
			this.sampleDataGridViewSelected.Layout += this.sampleDataGridView_Layout;
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x000A5D7A File Offset: 0x000A3F7A
		private void sampleDataGridView_CellStateChanged(object sender, DataGridViewCellStateChangedEventArgs e)
		{
			if ((e.StateChanged & DataGridViewElementStates.Selected) != DataGridViewElementStates.None && (e.Cell.State & DataGridViewElementStates.Selected) != DataGridViewElementStates.None)
			{
				this.sampleDataGridView.ClearSelection();
			}
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x000A5DA4 File Offset: 0x000A3FA4
		private void sampleDataGridView_Layout(object sender, LayoutEventArgs e)
		{
			DataGridView dataGridView = (DataGridView)sender;
			dataGridView.Rows[0].Height = dataGridView.Height;
			dataGridView.Columns[0].Width = dataGridView.Width;
		}

		// Token: 0x04001679 RID: 5753
		private DataGridView listenerDataGridView;

		// Token: 0x04001683 RID: 5763
		private IHelpService helpService;

		// Token: 0x04001684 RID: 5764
		private IComponent comp;

		// Token: 0x04001685 RID: 5765
		private IServiceProvider serviceProvider;

		// Token: 0x04001686 RID: 5766
		private DataGridViewCellStyle cellStyle;

		// Token: 0x04001687 RID: 5767
		private ITypeDescriptorContext context;

		// Token: 0x02000550 RID: 1360
		private class DialogDataGridViewCell : DataGridViewTextBoxCell
		{
			// Token: 0x06003138 RID: 12600 RVA: 0x0010CB9E File Offset: 0x0010AD9E
			protected override AccessibleObject CreateAccessibilityInstance()
			{
				if (this.accObj == null)
				{
					this.accObj = new DataGridViewCellStyleBuilder.DialogDataGridViewCell.DialogDataGridViewCellAccessibleObject(this);
				}
				return this.accObj;
			}

			// Token: 0x04002125 RID: 8485
			private DataGridViewCellStyleBuilder.DialogDataGridViewCell.DialogDataGridViewCellAccessibleObject accObj;

			// Token: 0x020005EE RID: 1518
			private class DialogDataGridViewCellAccessibleObject : DataGridViewCell.DataGridViewCellAccessibleObject
			{
				// Token: 0x060034E2 RID: 13538 RVA: 0x0011EF7D File Offset: 0x0011D17D
				public DialogDataGridViewCellAccessibleObject(DataGridViewCell owner) : base(owner)
				{
				}

				// Token: 0x17000A34 RID: 2612
				// (get) Token: 0x060034E3 RID: 13539 RVA: 0x0011EF91 File Offset: 0x0011D191
				// (set) Token: 0x060034E4 RID: 13540 RVA: 0x0011EF99 File Offset: 0x0011D199
				public override string Name
				{
					get
					{
						return this.name;
					}
					set
					{
						this.name = value;
					}
				}

				// Token: 0x0400233E RID: 9022
				private string name = "";
			}
		}
	}
}
