using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Forms
{
	// Token: 0x0200017D RID: 381
	public class DataGridTextBoxColumn : DataGridColumnStyle
	{
		// Token: 0x060014FD RID: 5373 RVA: 0x0004F351 File Offset: 0x0004D551
		public DataGridTextBoxColumn() : this(null, null)
		{
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x0004F35B File Offset: 0x0004D55B
		public DataGridTextBoxColumn(PropertyDescriptor prop) : this(prop, null, false)
		{
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x0004F366 File Offset: 0x0004D566
		public DataGridTextBoxColumn(PropertyDescriptor prop, string format) : this(prop, format, false)
		{
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x0004F374 File Offset: 0x0004D574
		public DataGridTextBoxColumn(PropertyDescriptor prop, string format, bool isDefault) : base(prop, isDefault)
		{
			this.edit = new DataGridTextBox();
			this.edit.BorderStyle = BorderStyle.None;
			this.edit.Multiline = true;
			this.edit.AcceptsReturn = true;
			this.edit.Visible = false;
			this.Format = format;
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x0004F3E0 File Offset: 0x0004D5E0
		public DataGridTextBoxColumn(PropertyDescriptor prop, bool isDefault) : this(prop, null, isDefault)
		{
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x0004F3EB File Offset: 0x0004D5EB
		[Browsable(false)]
		public virtual TextBox TextBox
		{
			get
			{
				return this.edit;
			}
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x0004F3F3 File Offset: 0x0004D5F3
		internal override bool KeyPress(int rowNum, Keys keyData)
		{
			return this.edit.IsInEditOrNavigateMode && base.KeyPress(rowNum, keyData);
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x0004F40C File Offset: 0x0004D60C
		protected override void SetDataGridInColumn(DataGrid value)
		{
			base.SetDataGridInColumn(value);
			if (this.edit.ParentInternal != null)
			{
				this.edit.ParentInternal.Controls.Remove(this.edit);
			}
			if (value != null)
			{
				value.Controls.Add(this.edit);
			}
			this.edit.SetDataGrid(value);
		}

		// Token: 0x17000506 RID: 1286
		// (set) Token: 0x06001505 RID: 5381 RVA: 0x0004F468 File Offset: 0x0004D668
		[SRDescription("FormatControlFormatDescr")]
		[DefaultValue(null)]
		public override PropertyDescriptor PropertyDescriptor
		{
			set
			{
				base.PropertyDescriptor = value;
				if (this.PropertyDescriptor != null && this.PropertyDescriptor.PropertyType != typeof(object))
				{
					this.typeConverter = TypeDescriptor.GetConverter(this.PropertyDescriptor.PropertyType);
					this.parseMethod = this.PropertyDescriptor.PropertyType.GetMethod("Parse", new Type[]
					{
						typeof(string),
						typeof(IFormatProvider)
					});
				}
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001506 RID: 5382 RVA: 0x0004F4F1 File Offset: 0x0004D6F1
		// (set) Token: 0x06001507 RID: 5383 RVA: 0x0004F4FC File Offset: 0x0004D6FC
		[DefaultValue(null)]
		[Editor("System.Windows.Forms.Design.DataGridColumnStyleFormatEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string Format
		{
			get
			{
				return this.format;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (this.format == null || !this.format.Equals(value))
				{
					this.format = value;
					if (this.format.Length == 0 && this.typeConverter != null && !this.typeConverter.CanConvertFrom(typeof(string)))
					{
						this.ReadOnly = true;
					}
					this.Invalidate();
				}
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001508 RID: 5384 RVA: 0x0004F569 File Offset: 0x0004D769
		// (set) Token: 0x06001509 RID: 5385 RVA: 0x0004F571 File Offset: 0x0004D771
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public IFormatProvider FormatInfo
		{
			get
			{
				return this.formatInfo;
			}
			set
			{
				if (this.formatInfo == null || !this.formatInfo.Equals(value))
				{
					this.formatInfo = value;
				}
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600150A RID: 5386 RVA: 0x0004F590 File Offset: 0x0004D790
		// (set) Token: 0x0600150B RID: 5387 RVA: 0x0004F598 File Offset: 0x0004D798
		public override bool ReadOnly
		{
			get
			{
				return base.ReadOnly;
			}
			set
			{
				if (!value && (this.format == null || this.format.Length == 0) && this.typeConverter != null && !this.typeConverter.CanConvertFrom(typeof(string)))
				{
					return;
				}
				base.ReadOnly = value;
			}
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0000704A File Offset: 0x0000524A
		private void DebugOut(string s)
		{
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0004F5E4 File Offset: 0x0004D7E4
		protected internal override void ConcedeFocus()
		{
			this.edit.Bounds = Rectangle.Empty;
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0004F5F8 File Offset: 0x0004D7F8
		protected void HideEditBox()
		{
			bool focused = this.edit.Focused;
			this.edit.Visible = false;
			if (focused && this.DataGridTableStyle != null && this.DataGridTableStyle.DataGrid != null && this.DataGridTableStyle.DataGrid.CanFocus)
			{
				this.DataGridTableStyle.DataGrid.FocusInternal();
			}
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0004F658 File Offset: 0x0004D858
		protected internal override void UpdateUI(CurrencyManager source, int rowNum, string displayText)
		{
			this.edit.Text = this.GetText(this.GetColumnValueAtRow(source, rowNum));
			if (!this.edit.ReadOnly && displayText != null)
			{
				this.edit.Text = displayText;
			}
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x0004F68F File Offset: 0x0004D88F
		protected void EndEdit()
		{
			this.edit.IsInEditOrNavigateMode = true;
			this.DebugOut("Ending Edit");
			this.Invalidate();
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x0004F6B0 File Offset: 0x0004D8B0
		protected internal override Size GetPreferredSize(Graphics g, object value)
		{
			Size result = Size.Ceiling(g.MeasureString(this.GetText(value), this.DataGridTableStyle.DataGrid.Font));
			result.Width += this.xMargin * 2 + this.DataGridTableStyle.GridLineWidth;
			result.Height += this.yMargin;
			return result;
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x0004F717 File Offset: 0x0004D917
		protected internal override int GetMinimumHeight()
		{
			return base.FontHeight + this.yMargin + 3;
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0004F728 File Offset: 0x0004D928
		protected internal override int GetPreferredHeight(Graphics g, object value)
		{
			int num = 0;
			int num2 = 0;
			string text = this.GetText(value);
			while (num != -1 && num < text.Length)
			{
				num = text.IndexOf("\r\n", num + 1);
				num2++;
			}
			return base.FontHeight * num2 + this.yMargin;
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0004F772 File Offset: 0x0004D972
		protected internal override void Abort(int rowNum)
		{
			this.RollBack();
			this.HideEditBox();
			this.EndEdit();
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x0004F788 File Offset: 0x0004D988
		protected internal override void EnterNullValue()
		{
			if (this.ReadOnly)
			{
				return;
			}
			if (!this.edit.Visible)
			{
				return;
			}
			if (!this.edit.IsInEditOrNavigateMode)
			{
				return;
			}
			this.edit.Text = this.NullText;
			this.edit.IsInEditOrNavigateMode = false;
			if (this.DataGridTableStyle != null && this.DataGridTableStyle.DataGrid != null)
			{
				this.DataGridTableStyle.DataGrid.ColumnStartedEditing(this.edit.Bounds);
			}
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x0004F808 File Offset: 0x0004DA08
		protected internal override bool Commit(CurrencyManager dataSource, int rowNum)
		{
			this.edit.Bounds = Rectangle.Empty;
			if (this.edit.IsInEditOrNavigateMode)
			{
				return true;
			}
			try
			{
				object obj = this.edit.Text;
				if (this.NullText.Equals(obj))
				{
					obj = Convert.DBNull;
					this.edit.Text = this.NullText;
				}
				else if (this.format != null && this.format.Length != 0 && this.parseMethod != null && this.FormatInfo != null)
				{
					obj = this.parseMethod.Invoke(null, new object[]
					{
						this.edit.Text,
						this.FormatInfo
					});
					if (obj is IFormattable)
					{
						this.edit.Text = ((IFormattable)obj).ToString(this.format, this.formatInfo);
					}
					else
					{
						this.edit.Text = obj.ToString();
					}
				}
				else if (this.typeConverter != null && this.typeConverter.CanConvertFrom(typeof(string)))
				{
					obj = this.typeConverter.ConvertFromString(this.edit.Text);
					this.edit.Text = this.typeConverter.ConvertToString(obj);
				}
				this.SetColumnValueAtRow(dataSource, rowNum, obj);
			}
			catch
			{
				this.RollBack();
				return false;
			}
			this.DebugOut("OnCommit completed without Exception.");
			this.EndEdit();
			return true;
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x0004F998 File Offset: 0x0004DB98
		protected internal override void Edit(CurrencyManager source, int rowNum, Rectangle bounds, bool readOnly, string displayText, bool cellIsVisible)
		{
			this.DebugOut("Begining Edit, rowNum :" + rowNum.ToString(CultureInfo.InvariantCulture));
			Rectangle rc = bounds;
			this.edit.ReadOnly = (readOnly || this.ReadOnly || this.DataGridTableStyle.ReadOnly);
			this.edit.Text = this.GetText(this.GetColumnValueAtRow(source, rowNum));
			if (!this.edit.ReadOnly && displayText != null)
			{
				this.DataGridTableStyle.DataGrid.ColumnStartedEditing(bounds);
				this.edit.IsInEditOrNavigateMode = false;
				this.edit.Text = displayText;
			}
			if (cellIsVisible)
			{
				bounds.Offset(this.xMargin, 2 * this.yMargin);
				bounds.Width -= this.xMargin;
				bounds.Height -= 2 * this.yMargin;
				this.DebugOut("edit bounds: " + bounds.ToString());
				this.edit.Bounds = bounds;
				this.edit.Visible = true;
				this.edit.TextAlign = this.Alignment;
			}
			else
			{
				this.edit.Bounds = Rectangle.Empty;
			}
			this.edit.RightToLeft = this.DataGridTableStyle.DataGrid.RightToLeft;
			this.edit.FocusInternal();
			this.editRow = rowNum;
			if (!this.edit.ReadOnly)
			{
				this.oldValue = this.edit.Text;
			}
			if (displayText == null)
			{
				this.edit.SelectAll();
			}
			else
			{
				int length = this.edit.Text.Length;
				this.edit.Select(length, 0);
			}
			if (this.edit.Visible)
			{
				this.DataGridTableStyle.DataGrid.Invalidate(rc);
			}
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x0004FB73 File Offset: 0x0004DD73
		internal override string GetDisplayText(object value)
		{
			return this.GetText(value);
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x0004FB7C File Offset: 0x0004DD7C
		private string GetText(object value)
		{
			if (value is DBNull)
			{
				return this.NullText;
			}
			if (this.format != null && this.format.Length != 0 && value is IFormattable)
			{
				try
				{
					return ((IFormattable)value).ToString(this.format, this.formatInfo);
				}
				catch
				{
					goto IL_84;
				}
			}
			if (this.typeConverter != null && this.typeConverter.CanConvertTo(typeof(string)))
			{
				return (string)this.typeConverter.ConvertTo(value, typeof(string));
			}
			IL_84:
			if (value == null)
			{
				return "";
			}
			return value.ToString();
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x00047572 File Offset: 0x00045772
		protected internal override void Paint(Graphics g, Rectangle bounds, CurrencyManager source, int rowNum)
		{
			this.Paint(g, bounds, source, rowNum, false);
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x0004FC30 File Offset: 0x0004DE30
		protected internal override void Paint(Graphics g, Rectangle bounds, CurrencyManager source, int rowNum, bool alignToRight)
		{
			string text = this.GetText(this.GetColumnValueAtRow(source, rowNum));
			this.PaintText(g, bounds, text, alignToRight);
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x0004FC58 File Offset: 0x0004DE58
		protected internal override void Paint(Graphics g, Rectangle bounds, CurrencyManager source, int rowNum, Brush backBrush, Brush foreBrush, bool alignToRight)
		{
			string text = this.GetText(this.GetColumnValueAtRow(source, rowNum));
			this.PaintText(g, bounds, text, backBrush, foreBrush, alignToRight);
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x0004FC84 File Offset: 0x0004DE84
		protected void PaintText(Graphics g, Rectangle bounds, string text, bool alignToRight)
		{
			this.PaintText(g, bounds, text, this.DataGridTableStyle.BackBrush, this.DataGridTableStyle.ForeBrush, alignToRight);
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x0004FCA8 File Offset: 0x0004DEA8
		protected void PaintText(Graphics g, Rectangle textBounds, string text, Brush backBrush, Brush foreBrush, bool alignToRight)
		{
			Rectangle rectangle = textBounds;
			StringFormat stringFormat = new StringFormat();
			if (alignToRight)
			{
				stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
			}
			stringFormat.Alignment = ((this.Alignment == HorizontalAlignment.Left) ? StringAlignment.Near : ((this.Alignment == HorizontalAlignment.Center) ? StringAlignment.Center : StringAlignment.Far));
			stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
			g.FillRectangle(backBrush, rectangle);
			rectangle.Offset(0, 2 * this.yMargin);
			rectangle.Height -= 2 * this.yMargin;
			g.DrawString(text, this.DataGridTableStyle.DataGrid.Font, foreBrush, rectangle, stringFormat);
			stringFormat.Dispose();
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x0004FD54 File Offset: 0x0004DF54
		private void RollBack()
		{
			this.edit.Text = this.oldValue;
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x0004FD67 File Offset: 0x0004DF67
		protected internal override void ReleaseHostedControl()
		{
			if (this.edit.ParentInternal != null)
			{
				this.edit.ParentInternal.Controls.Remove(this.edit);
			}
		}

		// Token: 0x04000A1A RID: 2586
		private int xMargin = 2;

		// Token: 0x04000A1B RID: 2587
		private int yMargin = 1;

		// Token: 0x04000A1C RID: 2588
		private string format;

		// Token: 0x04000A1D RID: 2589
		private TypeConverter typeConverter;

		// Token: 0x04000A1E RID: 2590
		private IFormatProvider formatInfo;

		// Token: 0x04000A1F RID: 2591
		private MethodInfo parseMethod;

		// Token: 0x04000A20 RID: 2592
		private DataGridTextBox edit;

		// Token: 0x04000A21 RID: 2593
		private string oldValue;

		// Token: 0x04000A22 RID: 2594
		private int editRow = -1;
	}
}
