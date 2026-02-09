using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020001BA RID: 442
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	public class DataGridViewComboBoxEditingControl : ComboBox, IDataGridViewEditingControl
	{
		// Token: 0x06001CF1 RID: 7409 RVA: 0x000934FF File Offset: 0x000916FF
		public DataGridViewComboBoxEditingControl()
		{
			base.TabStop = false;
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x0009350E File Offset: 0x0009170E
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new DataGridViewComboBoxEditingControlAccessibleObject(this);
			}
			if (AccessibilityImprovements.Level2)
			{
				return new DataGridViewEditingControlAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x00093532 File Offset: 0x00091732
		// (set) Token: 0x06001CF4 RID: 7412 RVA: 0x0009353A File Offset: 0x0009173A
		public virtual DataGridView EditingControlDataGridView
		{
			get
			{
				return this.dataGridView;
			}
			set
			{
				this.dataGridView = value;
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x00093543 File Offset: 0x00091743
		// (set) Token: 0x06001CF6 RID: 7414 RVA: 0x0009354C File Offset: 0x0009174C
		public virtual object EditingControlFormattedValue
		{
			get
			{
				return this.GetEditingControlFormattedValue(DataGridViewDataErrorContexts.Formatting);
			}
			set
			{
				string text = value as string;
				if (text != null)
				{
					this.Text = text;
					if (string.Compare(text, this.Text, true, CultureInfo.CurrentCulture) != 0)
					{
						this.SelectedIndex = -1;
					}
				}
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x00093585 File Offset: 0x00091785
		// (set) Token: 0x06001CF8 RID: 7416 RVA: 0x0009358D File Offset: 0x0009178D
		public virtual int EditingControlRowIndex
		{
			get
			{
				return this.rowIndex;
			}
			set
			{
				this.rowIndex = value;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x00093596 File Offset: 0x00091796
		// (set) Token: 0x06001CFA RID: 7418 RVA: 0x0009359E File Offset: 0x0009179E
		public virtual bool EditingControlValueChanged
		{
			get
			{
				return this.valueChanged;
			}
			set
			{
				this.valueChanged = value;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x000286AE File Offset: 0x000268AE
		public virtual Cursor EditingPanelCursor
		{
			get
			{
				return Cursors.Default;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001CFC RID: 7420 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public virtual bool RepositionEditingControlOnValueChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x000935A8 File Offset: 0x000917A8
		public virtual void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
		{
			this.Font = dataGridViewCellStyle.Font;
			if (dataGridViewCellStyle.BackColor.A < 255)
			{
				Color backColor = Color.FromArgb(255, dataGridViewCellStyle.BackColor);
				this.BackColor = backColor;
				this.dataGridView.EditingPanel.BackColor = backColor;
			}
			else
			{
				this.BackColor = dataGridViewCellStyle.BackColor;
			}
			this.ForeColor = dataGridViewCellStyle.ForeColor;
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x00093619 File Offset: 0x00091819
		public virtual bool EditingControlWantsInputKey(Keys keyData, bool dataGridViewWantsInputKey)
		{
			return (keyData & Keys.KeyCode) == Keys.Down || (keyData & Keys.KeyCode) == Keys.Up || (base.DroppedDown && (keyData & Keys.KeyCode) == Keys.Escape) || (keyData & Keys.KeyCode) == Keys.Return || !dataGridViewWantsInputKey;
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x00093655 File Offset: 0x00091855
		public virtual object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
		{
			return this.Text;
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x0009365D File Offset: 0x0009185D
		public virtual void PrepareEditingControlForEdit(bool selectAll)
		{
			if (selectAll)
			{
				base.SelectAll();
			}
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x00093668 File Offset: 0x00091868
		private void NotifyDataGridViewOfValueChange()
		{
			this.valueChanged = true;
			this.dataGridView.NotifyCurrentCellDirty(true);
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x0009367D File Offset: 0x0009187D
		protected override void OnSelectedIndexChanged(EventArgs e)
		{
			base.OnSelectedIndexChanged(e);
			if (this.SelectedIndex != -1)
			{
				this.NotifyDataGridViewOfValueChange();
			}
		}

		// Token: 0x04000CDC RID: 3292
		private DataGridView dataGridView;

		// Token: 0x04000CDD RID: 3293
		private bool valueChanged;

		// Token: 0x04000CDE RID: 3294
		private int rowIndex;
	}
}
