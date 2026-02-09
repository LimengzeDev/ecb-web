using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace System.Windows.Forms
{
	// Token: 0x0200016C RID: 364
	public class DataGridBoolColumn : DataGridColumnStyle
	{
		// Token: 0x06001293 RID: 4755 RVA: 0x00047014 File Offset: 0x00045214
		public DataGridBoolColumn()
		{
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00047064 File Offset: 0x00045264
		public DataGridBoolColumn(PropertyDescriptor prop) : base(prop)
		{
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x000470B4 File Offset: 0x000452B4
		public DataGridBoolColumn(PropertyDescriptor prop, bool isDefault) : base(prop, isDefault)
		{
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x00047105 File Offset: 0x00045305
		// (set) Token: 0x06001297 RID: 4759 RVA: 0x0004710D File Offset: 0x0004530D
		[TypeConverter(typeof(StringConverter))]
		[DefaultValue(true)]
		public object TrueValue
		{
			get
			{
				return this.trueValue;
			}
			set
			{
				if (!this.trueValue.Equals(value))
				{
					this.trueValue = value;
					this.OnTrueValueChanged(EventArgs.Empty);
					this.Invalidate();
				}
			}
		}

		// Token: 0x140000C6 RID: 198
		// (add) Token: 0x06001298 RID: 4760 RVA: 0x00047135 File Offset: 0x00045335
		// (remove) Token: 0x06001299 RID: 4761 RVA: 0x00047148 File Offset: 0x00045348
		public event EventHandler TrueValueChanged
		{
			add
			{
				base.Events.AddHandler(DataGridBoolColumn.EventTrueValue, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridBoolColumn.EventTrueValue, value);
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x0004715B File Offset: 0x0004535B
		// (set) Token: 0x0600129B RID: 4763 RVA: 0x00047163 File Offset: 0x00045363
		[TypeConverter(typeof(StringConverter))]
		[DefaultValue(false)]
		public object FalseValue
		{
			get
			{
				return this.falseValue;
			}
			set
			{
				if (!this.falseValue.Equals(value))
				{
					this.falseValue = value;
					this.OnFalseValueChanged(EventArgs.Empty);
					this.Invalidate();
				}
			}
		}

		// Token: 0x140000C7 RID: 199
		// (add) Token: 0x0600129C RID: 4764 RVA: 0x0004718B File Offset: 0x0004538B
		// (remove) Token: 0x0600129D RID: 4765 RVA: 0x0004719E File Offset: 0x0004539E
		public event EventHandler FalseValueChanged
		{
			add
			{
				base.Events.AddHandler(DataGridBoolColumn.EventFalseValue, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridBoolColumn.EventFalseValue, value);
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x000471B1 File Offset: 0x000453B1
		// (set) Token: 0x0600129F RID: 4767 RVA: 0x000471B9 File Offset: 0x000453B9
		[TypeConverter(typeof(StringConverter))]
		public object NullValue
		{
			get
			{
				return this.nullValue;
			}
			set
			{
				if (!this.nullValue.Equals(value))
				{
					this.nullValue = value;
					this.OnFalseValueChanged(EventArgs.Empty);
					this.Invalidate();
				}
			}
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x000471E1 File Offset: 0x000453E1
		protected internal override void ConcedeFocus()
		{
			base.ConcedeFocus();
			this.isSelected = false;
			this.isEditing = false;
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x000471F8 File Offset: 0x000453F8
		private Rectangle GetCheckBoxBounds(Rectangle bounds, bool alignToRight)
		{
			if (alignToRight)
			{
				return new Rectangle(bounds.X + (bounds.Width - DataGridBoolColumn.idealCheckSize) / 2, bounds.Y + (bounds.Height - DataGridBoolColumn.idealCheckSize) / 2, (bounds.Width < DataGridBoolColumn.idealCheckSize) ? bounds.Width : DataGridBoolColumn.idealCheckSize, DataGridBoolColumn.idealCheckSize);
			}
			return new Rectangle(Math.Max(0, bounds.X + (bounds.Width - DataGridBoolColumn.idealCheckSize) / 2), Math.Max(0, bounds.Y + (bounds.Height - DataGridBoolColumn.idealCheckSize) / 2), (bounds.Width < DataGridBoolColumn.idealCheckSize) ? bounds.Width : DataGridBoolColumn.idealCheckSize, DataGridBoolColumn.idealCheckSize);
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x000472C0 File Offset: 0x000454C0
		protected internal override object GetColumnValueAtRow(CurrencyManager lm, int row)
		{
			object columnValueAtRow = base.GetColumnValueAtRow(lm, row);
			object result = Convert.DBNull;
			if (columnValueAtRow.Equals(this.trueValue))
			{
				result = true;
			}
			else if (columnValueAtRow.Equals(this.falseValue))
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x0004730C File Offset: 0x0004550C
		private bool IsReadOnly()
		{
			bool flag = this.ReadOnly;
			if (this.DataGridTableStyle != null)
			{
				flag = (flag || this.DataGridTableStyle.ReadOnly);
				if (this.DataGridTableStyle.DataGrid != null)
				{
					flag = (flag || this.DataGridTableStyle.DataGrid.ReadOnly);
				}
			}
			return flag;
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00047360 File Offset: 0x00045560
		protected internal override void SetColumnValueAtRow(CurrencyManager lm, int row, object value)
		{
			object value2 = null;
			if (true.Equals(value))
			{
				value2 = this.TrueValue;
			}
			else if (false.Equals(value))
			{
				value2 = this.FalseValue;
			}
			else if (Convert.IsDBNull(value))
			{
				value2 = this.NullValue;
			}
			this.currentValue = value2;
			base.SetColumnValueAtRow(lm, row, value2);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x000473B8 File Offset: 0x000455B8
		protected internal override Size GetPreferredSize(Graphics g, object value)
		{
			return new Size(DataGridBoolColumn.idealCheckSize + 2, DataGridBoolColumn.idealCheckSize + 2);
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000473CD File Offset: 0x000455CD
		protected internal override int GetMinimumHeight()
		{
			return DataGridBoolColumn.idealCheckSize + 2;
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x000473CD File Offset: 0x000455CD
		protected internal override int GetPreferredHeight(Graphics g, object value)
		{
			return DataGridBoolColumn.idealCheckSize + 2;
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x000473D6 File Offset: 0x000455D6
		protected internal override void Abort(int rowNum)
		{
			this.isSelected = false;
			this.isEditing = false;
			this.Invalidate();
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000473EC File Offset: 0x000455EC
		protected internal override bool Commit(CurrencyManager dataSource, int rowNum)
		{
			this.isSelected = false;
			this.Invalidate();
			if (!this.isEditing)
			{
				return true;
			}
			this.SetColumnValueAtRow(dataSource, rowNum, this.currentValue);
			this.isEditing = false;
			return true;
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x0004741C File Offset: 0x0004561C
		protected internal override void Edit(CurrencyManager source, int rowNum, Rectangle bounds, bool readOnly, string displayText, bool cellIsVisible)
		{
			this.isSelected = true;
			DataGrid dataGrid = this.DataGridTableStyle.DataGrid;
			if (!dataGrid.Focused)
			{
				dataGrid.FocusInternal();
			}
			if (!readOnly && !this.IsReadOnly())
			{
				this.editingRow = rowNum;
				this.currentValue = this.GetColumnValueAtRow(source, rowNum);
			}
			base.Invalidate();
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x00047472 File Offset: 0x00045672
		internal override bool KeyPress(int rowNum, Keys keyData)
		{
			if (this.isSelected && this.editingRow == rowNum && !this.IsReadOnly() && (keyData & Keys.KeyCode) == Keys.Space)
			{
				this.ToggleValue();
				this.Invalidate();
				return true;
			}
			return base.KeyPress(rowNum, keyData);
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x000474AE File Offset: 0x000456AE
		internal override bool MouseDown(int rowNum, int x, int y)
		{
			base.MouseDown(rowNum, x, y);
			if (this.isSelected && this.editingRow == rowNum && !this.IsReadOnly())
			{
				this.ToggleValue();
				this.Invalidate();
				return true;
			}
			return false;
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x000474E4 File Offset: 0x000456E4
		private void OnTrueValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridBoolColumn.EventTrueValue] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00047514 File Offset: 0x00045714
		private void OnFalseValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridBoolColumn.EventFalseValue] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00047544 File Offset: 0x00045744
		private void OnAllowNullChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataGridBoolColumn.EventAllowNull] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00047572 File Offset: 0x00045772
		protected internal override void Paint(Graphics g, Rectangle bounds, CurrencyManager source, int rowNum)
		{
			this.Paint(g, bounds, source, rowNum, false);
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00047580 File Offset: 0x00045780
		protected internal override void Paint(Graphics g, Rectangle bounds, CurrencyManager source, int rowNum, bool alignToRight)
		{
			this.Paint(g, bounds, source, rowNum, this.DataGridTableStyle.BackBrush, this.DataGridTableStyle.ForeBrush, alignToRight);
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x000475A8 File Offset: 0x000457A8
		protected internal override void Paint(Graphics g, Rectangle bounds, CurrencyManager source, int rowNum, Brush backBrush, Brush foreBrush, bool alignToRight)
		{
			object obj = (this.isEditing && this.editingRow == rowNum) ? this.currentValue : this.GetColumnValueAtRow(source, rowNum);
			ButtonState buttonState = ButtonState.Inactive;
			if (!Convert.IsDBNull(obj))
			{
				buttonState = (((bool)obj) ? ButtonState.Checked : ButtonState.Normal);
			}
			Rectangle checkBoxBounds = this.GetCheckBoxBounds(bounds, alignToRight);
			Region clip = g.Clip;
			g.ExcludeClip(checkBoxBounds);
			Brush brush = this.DataGridTableStyle.IsDefault ? this.DataGridTableStyle.DataGrid.SelectionBackBrush : this.DataGridTableStyle.SelectionBackBrush;
			if (this.isSelected && this.editingRow == rowNum && !this.IsReadOnly())
			{
				g.FillRectangle(brush, bounds);
			}
			else
			{
				g.FillRectangle(backBrush, bounds);
			}
			g.Clip = clip;
			if (buttonState == ButtonState.Inactive)
			{
				ControlPaint.DrawMixedCheckBox(g, checkBoxBounds, ButtonState.Checked);
			}
			else
			{
				ControlPaint.DrawCheckBox(g, checkBoxBounds, buttonState);
			}
			if (this.IsReadOnly() && this.isSelected && source.Position == rowNum)
			{
				bounds.Inflate(-1, -1);
				Pen pen = new Pen(brush);
				pen.DashStyle = DashStyle.Dash;
				g.DrawRectangle(pen, bounds);
				pen.Dispose();
				bounds.Inflate(1, 1);
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x000476DC File Offset: 0x000458DC
		// (set) Token: 0x060012B4 RID: 4788 RVA: 0x000476E4 File Offset: 0x000458E4
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("DataGridBoolColumnAllowNullValue")]
		public bool AllowNull
		{
			get
			{
				return this.allowNull;
			}
			set
			{
				if (this.allowNull != value)
				{
					this.allowNull = value;
					if (!value && Convert.IsDBNull(this.currentValue))
					{
						this.currentValue = false;
						this.Invalidate();
					}
					this.OnAllowNullChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140000C8 RID: 200
		// (add) Token: 0x060012B5 RID: 4789 RVA: 0x00047723 File Offset: 0x00045923
		// (remove) Token: 0x060012B6 RID: 4790 RVA: 0x00047736 File Offset: 0x00045936
		public event EventHandler AllowNullChanged
		{
			add
			{
				base.Events.AddHandler(DataGridBoolColumn.EventAllowNull, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGridBoolColumn.EventAllowNull, value);
			}
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00047749 File Offset: 0x00045949
		protected internal override void EnterNullValue()
		{
			if (!this.AllowNull || this.IsReadOnly())
			{
				return;
			}
			if (this.currentValue != Convert.DBNull)
			{
				this.currentValue = Convert.DBNull;
				this.Invalidate();
			}
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x0004777A File Offset: 0x0004597A
		private void ResetNullValue()
		{
			this.NullValue = Convert.DBNull;
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x00047787 File Offset: 0x00045987
		private bool ShouldSerializeNullValue()
		{
			return this.nullValue != Convert.DBNull;
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x0004779C File Offset: 0x0004599C
		private void ToggleValue()
		{
			if (this.currentValue is bool && !(bool)this.currentValue)
			{
				this.currentValue = true;
			}
			else if (this.AllowNull)
			{
				if (Convert.IsDBNull(this.currentValue))
				{
					this.currentValue = false;
				}
				else
				{
					this.currentValue = Convert.DBNull;
				}
			}
			else
			{
				this.currentValue = false;
			}
			this.isEditing = true;
			this.DataGridTableStyle.DataGrid.ColumnStartedEditing(Rectangle.Empty);
		}

		// Token: 0x04000959 RID: 2393
		private static readonly int idealCheckSize = 14;

		// Token: 0x0400095A RID: 2394
		private bool isEditing;

		// Token: 0x0400095B RID: 2395
		private bool isSelected;

		// Token: 0x0400095C RID: 2396
		private bool allowNull = true;

		// Token: 0x0400095D RID: 2397
		private int editingRow = -1;

		// Token: 0x0400095E RID: 2398
		private object currentValue = Convert.DBNull;

		// Token: 0x0400095F RID: 2399
		private object trueValue = true;

		// Token: 0x04000960 RID: 2400
		private object falseValue = false;

		// Token: 0x04000961 RID: 2401
		private object nullValue = Convert.DBNull;

		// Token: 0x04000962 RID: 2402
		private static readonly object EventTrueValue = new object();

		// Token: 0x04000963 RID: 2403
		private static readonly object EventFalseValue = new object();

		// Token: 0x04000964 RID: 2404
		private static readonly object EventAllowNull = new object();
	}
}
