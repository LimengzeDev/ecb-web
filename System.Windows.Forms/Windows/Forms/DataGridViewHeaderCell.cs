using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x020001EB RID: 491
	public class DataGridViewHeaderCell : DataGridViewCell
	{
		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x000939D8 File Offset: 0x00091BD8
		protected ButtonState ButtonState
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(DataGridViewHeaderCell.PropButtonState, out flag);
				if (flag)
				{
					return (ButtonState)integer;
				}
				return ButtonState.Normal;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (set) Token: 0x06001DCB RID: 7627 RVA: 0x000939FE File Offset: 0x00091BFE
		private ButtonState ButtonStatePrivate
		{
			set
			{
				if (this.ButtonState != value)
				{
					base.Properties.SetInteger(DataGridViewHeaderCell.PropButtonState, (int)value);
				}
			}
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x00093A1A File Offset: 0x00091C1A
		protected override void Dispose(bool disposing)
		{
			if (this.FlipXPThemesBitmap != null && disposing)
			{
				this.FlipXPThemesBitmap.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06001DCD RID: 7629 RVA: 0x00093A3C File Offset: 0x00091C3C
		[Browsable(false)]
		public override bool Displayed
		{
			get
			{
				if (base.DataGridView == null || !base.DataGridView.Visible)
				{
					return false;
				}
				if (base.OwningRow != null)
				{
					return base.DataGridView.RowHeadersVisible && base.OwningRow.Displayed;
				}
				if (base.OwningColumn != null)
				{
					return base.DataGridView.ColumnHeadersVisible && base.OwningColumn.Displayed;
				}
				return base.DataGridView.LayoutInfo.TopLeftHeader != Rectangle.Empty;
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001DCE RID: 7630 RVA: 0x00093AC0 File Offset: 0x00091CC0
		// (set) Token: 0x06001DCF RID: 7631 RVA: 0x00093AD7 File Offset: 0x00091CD7
		internal Bitmap FlipXPThemesBitmap
		{
			get
			{
				return (Bitmap)base.Properties.GetObject(DataGridViewHeaderCell.PropFlipXPThemesBitmap);
			}
			set
			{
				if (value != null || base.Properties.ContainsObject(DataGridViewHeaderCell.PropFlipXPThemesBitmap))
				{
					base.Properties.SetObject(DataGridViewHeaderCell.PropFlipXPThemesBitmap, value);
				}
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x00093AFF File Offset: 0x00091CFF
		public override Type FormattedValueType
		{
			get
			{
				return DataGridViewHeaderCell.defaultFormattedValueType;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x00093B06 File Offset: 0x00091D06
		[Browsable(false)]
		public override bool Frozen
		{
			get
			{
				if (base.OwningRow != null)
				{
					return base.OwningRow.Frozen;
				}
				if (base.OwningColumn != null)
				{
					return base.OwningColumn.Frozen;
				}
				return base.DataGridView != null;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x00093B3B File Offset: 0x00091D3B
		internal override bool HasValueType
		{
			get
			{
				return base.Properties.ContainsObject(DataGridViewHeaderCell.PropValueType) && base.Properties.GetObject(DataGridViewHeaderCell.PropValueType) != null;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001DD3 RID: 7635 RVA: 0x0000E244 File Offset: 0x0000C444
		// (set) Token: 0x06001DD4 RID: 7636 RVA: 0x00093B64 File Offset: 0x00091D64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool ReadOnly
		{
			get
			{
				return true;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_HeaderCellReadOnlyProperty", new object[]
				{
					"ReadOnly"
				}));
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x00093B84 File Offset: 0x00091D84
		[Browsable(false)]
		public override bool Resizable
		{
			get
			{
				if (base.OwningRow != null)
				{
					return base.OwningRow.Resizable == DataGridViewTriState.True || (base.DataGridView != null && base.DataGridView.RowHeadersWidthSizeMode == DataGridViewRowHeadersWidthSizeMode.EnableResizing);
				}
				if (base.OwningColumn != null)
				{
					return base.OwningColumn.Resizable == DataGridViewTriState.True || (base.DataGridView != null && base.DataGridView.ColumnHeadersHeightSizeMode == DataGridViewColumnHeadersHeightSizeMode.EnableResizing);
				}
				return base.DataGridView != null && (base.DataGridView.RowHeadersWidthSizeMode == DataGridViewRowHeadersWidthSizeMode.EnableResizing || base.DataGridView.ColumnHeadersHeightSizeMode == DataGridViewColumnHeadersHeightSizeMode.EnableResizing);
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x06001DD7 RID: 7639 RVA: 0x00093C1A File Offset: 0x00091E1A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool Selected
		{
			get
			{
				return false;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_HeaderCellReadOnlyProperty", new object[]
				{
					"Selected"
				}));
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001DD8 RID: 7640 RVA: 0x00093C3C File Offset: 0x00091E3C
		// (set) Token: 0x06001DD9 RID: 7641 RVA: 0x00093C6F File Offset: 0x00091E6F
		public override Type ValueType
		{
			get
			{
				Type type = (Type)base.Properties.GetObject(DataGridViewHeaderCell.PropValueType);
				if (type != null)
				{
					return type;
				}
				return DataGridViewHeaderCell.defaultValueType;
			}
			set
			{
				if (value != null || base.Properties.ContainsObject(DataGridViewHeaderCell.PropValueType))
				{
					base.Properties.SetObject(DataGridViewHeaderCell.PropValueType, value);
				}
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x00093CA0 File Offset: 0x00091EA0
		[Browsable(false)]
		public override bool Visible
		{
			get
			{
				if (base.OwningRow != null)
				{
					return base.OwningRow.Visible && (base.DataGridView == null || base.DataGridView.RowHeadersVisible);
				}
				if (base.OwningColumn != null)
				{
					return base.OwningColumn.Visible && (base.DataGridView == null || base.DataGridView.ColumnHeadersVisible);
				}
				return base.DataGridView != null && base.DataGridView.RowHeadersVisible && base.DataGridView.ColumnHeadersVisible;
			}
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x00093D2C File Offset: 0x00091F2C
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewHeaderCell dataGridViewHeaderCell;
			if (type == DataGridViewHeaderCell.cellType)
			{
				dataGridViewHeaderCell = new DataGridViewHeaderCell();
			}
			else
			{
				dataGridViewHeaderCell = (DataGridViewHeaderCell)Activator.CreateInstance(type);
			}
			base.CloneInternal(dataGridViewHeaderCell);
			dataGridViewHeaderCell.Value = base.Value;
			return dataGridViewHeaderCell;
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x00093D78 File Offset: 0x00091F78
		public override ContextMenuStrip GetInheritedContextMenuStrip(int rowIndex)
		{
			ContextMenuStrip contextMenuStrip = base.GetContextMenuStrip(rowIndex);
			if (contextMenuStrip != null)
			{
				return contextMenuStrip;
			}
			if (base.DataGridView != null)
			{
				return base.DataGridView.ContextMenuStrip;
			}
			return null;
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x00093DA8 File Offset: 0x00091FA8
		public override DataGridViewElementStates GetInheritedState(int rowIndex)
		{
			DataGridViewElementStates dataGridViewElementStates = DataGridViewElementStates.ReadOnly | DataGridViewElementStates.ResizableSet;
			if (base.OwningRow != null)
			{
				if ((base.DataGridView == null && rowIndex != -1) || (base.DataGridView != null && (rowIndex < 0 || rowIndex >= base.DataGridView.Rows.Count)))
				{
					throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
					{
						"rowIndex",
						rowIndex.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (base.DataGridView != null && base.DataGridView.Rows.SharedRow(rowIndex) != base.OwningRow)
				{
					throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
					{
						"rowIndex",
						rowIndex.ToString(CultureInfo.CurrentCulture)
					}));
				}
				dataGridViewElementStates |= (base.OwningRow.GetState(rowIndex) & DataGridViewElementStates.Frozen);
				if (base.OwningRow.GetResizable(rowIndex) == DataGridViewTriState.True || (base.DataGridView != null && base.DataGridView.RowHeadersWidthSizeMode == DataGridViewRowHeadersWidthSizeMode.EnableResizing))
				{
					dataGridViewElementStates |= DataGridViewElementStates.Resizable;
				}
				if (base.OwningRow.GetVisible(rowIndex) && (base.DataGridView == null || base.DataGridView.RowHeadersVisible))
				{
					dataGridViewElementStates |= DataGridViewElementStates.Visible;
					if (base.OwningRow.GetDisplayed(rowIndex))
					{
						dataGridViewElementStates |= DataGridViewElementStates.Displayed;
					}
				}
			}
			else if (base.OwningColumn != null)
			{
				if (rowIndex != -1)
				{
					throw new ArgumentOutOfRangeException("rowIndex");
				}
				dataGridViewElementStates |= (base.OwningColumn.State & DataGridViewElementStates.Frozen);
				if (base.OwningColumn.Resizable == DataGridViewTriState.True || (base.DataGridView != null && base.DataGridView.ColumnHeadersHeightSizeMode == DataGridViewColumnHeadersHeightSizeMode.EnableResizing))
				{
					dataGridViewElementStates |= DataGridViewElementStates.Resizable;
				}
				if (base.OwningColumn.Visible && (base.DataGridView == null || base.DataGridView.ColumnHeadersVisible))
				{
					dataGridViewElementStates |= DataGridViewElementStates.Visible;
					if (base.OwningColumn.Displayed)
					{
						dataGridViewElementStates |= DataGridViewElementStates.Displayed;
					}
				}
			}
			else if (base.DataGridView != null)
			{
				if (rowIndex != -1)
				{
					throw new ArgumentOutOfRangeException("rowIndex");
				}
				dataGridViewElementStates |= DataGridViewElementStates.Frozen;
				if (base.DataGridView.RowHeadersWidthSizeMode == DataGridViewRowHeadersWidthSizeMode.EnableResizing || base.DataGridView.ColumnHeadersHeightSizeMode == DataGridViewColumnHeadersHeightSizeMode.EnableResizing)
				{
					dataGridViewElementStates |= DataGridViewElementStates.Resizable;
				}
				if (base.DataGridView.RowHeadersVisible && base.DataGridView.ColumnHeadersVisible)
				{
					dataGridViewElementStates |= DataGridViewElementStates.Visible;
					if (base.DataGridView.LayoutInfo.TopLeftHeader != Rectangle.Empty)
					{
						dataGridViewElementStates |= DataGridViewElementStates.Displayed;
					}
				}
			}
			return dataGridViewElementStates;
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x00093FF4 File Offset: 0x000921F4
		protected override Size GetSize(int rowIndex)
		{
			if (base.DataGridView == null)
			{
				if (rowIndex != -1)
				{
					throw new ArgumentOutOfRangeException("rowIndex");
				}
				return new Size(-1, -1);
			}
			else if (base.OwningColumn != null)
			{
				if (rowIndex != -1)
				{
					throw new ArgumentOutOfRangeException("rowIndex");
				}
				return new Size(base.OwningColumn.Thickness, base.DataGridView.ColumnHeadersHeight);
			}
			else if (base.OwningRow != null)
			{
				if (rowIndex < 0 || rowIndex >= base.DataGridView.Rows.Count)
				{
					throw new ArgumentOutOfRangeException("rowIndex");
				}
				if (base.DataGridView.Rows.SharedRow(rowIndex) != base.OwningRow)
				{
					throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
					{
						"rowIndex",
						rowIndex.ToString(CultureInfo.CurrentCulture)
					}));
				}
				return new Size(base.DataGridView.RowHeadersWidth, base.OwningRow.GetHeight(rowIndex));
			}
			else
			{
				if (rowIndex != -1)
				{
					throw new ArgumentOutOfRangeException("rowIndex");
				}
				return new Size(base.DataGridView.RowHeadersWidth, base.DataGridView.ColumnHeadersHeight);
			}
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x00094110 File Offset: 0x00092310
		internal static Rectangle GetThemeMargins(Graphics g)
		{
			if (DataGridViewHeaderCell.rectThemeMargins.X == -1)
			{
				Rectangle bounds = new Rectangle(0, 0, 100, 100);
				Rectangle backgroundContentRectangle = DataGridViewHeaderCell.DataGridViewHeaderCellRenderer.VisualStyleRenderer.GetBackgroundContentRectangle(g, bounds);
				DataGridViewHeaderCell.rectThemeMargins.X = backgroundContentRectangle.X;
				DataGridViewHeaderCell.rectThemeMargins.Y = backgroundContentRectangle.Y;
				DataGridViewHeaderCell.rectThemeMargins.Width = 100 - backgroundContentRectangle.Right;
				DataGridViewHeaderCell.rectThemeMargins.Height = 100 - backgroundContentRectangle.Bottom;
				if (DataGridViewHeaderCell.rectThemeMargins.X == 3 && DataGridViewHeaderCell.rectThemeMargins.Y + DataGridViewHeaderCell.rectThemeMargins.Width + DataGridViewHeaderCell.rectThemeMargins.Height == 0)
				{
					DataGridViewHeaderCell.rectThemeMargins = new Rectangle(0, 0, 2, 3);
				}
				else
				{
					try
					{
						string fileName = Path.GetFileName(VisualStyleInformation.ThemeFilename);
						if (string.Equals(fileName, "Aero.msstyles", StringComparison.OrdinalIgnoreCase))
						{
							DataGridViewHeaderCell.rectThemeMargins = new Rectangle(2, 1, 0, 2);
						}
					}
					catch
					{
					}
				}
			}
			return DataGridViewHeaderCell.rectThemeMargins;
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x00094214 File Offset: 0x00092414
		protected override object GetValue(int rowIndex)
		{
			if (rowIndex != -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			return base.Properties.GetObject(DataGridViewCell.PropCellValue);
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x00094235 File Offset: 0x00092435
		protected override bool MouseDownUnsharesRow(DataGridViewCellMouseEventArgs e)
		{
			return e.Button == MouseButtons.Left && base.DataGridView.ApplyVisualStylesToHeaderCells;
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x00094254 File Offset: 0x00092454
		protected override bool MouseEnterUnsharesRow(int rowIndex)
		{
			return base.ColumnIndex == base.DataGridView.MouseDownCellAddress.X && rowIndex == base.DataGridView.MouseDownCellAddress.Y && base.DataGridView.ApplyVisualStylesToHeaderCells;
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x0009429F File Offset: 0x0009249F
		protected override bool MouseLeaveUnsharesRow(int rowIndex)
		{
			return this.ButtonState != ButtonState.Normal && base.DataGridView.ApplyVisualStylesToHeaderCells;
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x00094235 File Offset: 0x00092435
		protected override bool MouseUpUnsharesRow(DataGridViewCellMouseEventArgs e)
		{
			return e.Button == MouseButtons.Left && base.DataGridView.ApplyVisualStylesToHeaderCells;
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x000942B8 File Offset: 0x000924B8
		protected override void OnMouseDown(DataGridViewCellMouseEventArgs e)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (e.Button == MouseButtons.Left && base.DataGridView.ApplyVisualStylesToHeaderCells && !base.DataGridView.ResizingOperationAboutToStart)
			{
				this.UpdateButtonState(ButtonState.Pushed, e.RowIndex);
			}
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x00094308 File Offset: 0x00092508
		protected override void OnMouseEnter(int rowIndex)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (base.DataGridView.ApplyVisualStylesToHeaderCells)
			{
				if (base.ColumnIndex == base.DataGridView.MouseDownCellAddress.X && rowIndex == base.DataGridView.MouseDownCellAddress.Y && this.ButtonState == ButtonState.Normal && Control.MouseButtons == MouseButtons.Left && !base.DataGridView.ResizingOperationAboutToStart)
				{
					this.UpdateButtonState(ButtonState.Pushed, rowIndex);
				}
				base.DataGridView.InvalidateCell(base.ColumnIndex, rowIndex);
			}
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x0009439B File Offset: 0x0009259B
		protected override void OnMouseLeave(int rowIndex)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (base.DataGridView.ApplyVisualStylesToHeaderCells)
			{
				if (this.ButtonState != ButtonState.Normal)
				{
					this.UpdateButtonState(ButtonState.Normal, rowIndex);
				}
				base.DataGridView.InvalidateCell(base.ColumnIndex, rowIndex);
			}
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x000943D5 File Offset: 0x000925D5
		protected override void OnMouseUp(DataGridViewCellMouseEventArgs e)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (e.Button == MouseButtons.Left && base.DataGridView.ApplyVisualStylesToHeaderCells)
			{
				this.UpdateButtonState(ButtonState.Normal, e.RowIndex);
			}
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x00094408 File Offset: 0x00092608
		protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates dataGridViewElementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			if (DataGridViewCell.PaintBorder(paintParts))
			{
				this.PaintBorder(graphics, clipBounds, cellBounds, cellStyle, advancedBorderStyle);
			}
			if (DataGridViewCell.PaintBackground(paintParts))
			{
				Rectangle rect = cellBounds;
				Rectangle rectangle = this.BorderWidths(advancedBorderStyle);
				rect.Offset(rectangle.X, rectangle.Y);
				rect.Width -= rectangle.Right;
				rect.Height -= rectangle.Bottom;
				bool flag = (dataGridViewElementState & DataGridViewElementStates.Selected) > DataGridViewElementStates.None;
				SolidBrush cachedBrush = base.DataGridView.GetCachedBrush((DataGridViewCell.PaintSelectionBackground(paintParts) && flag) ? cellStyle.SelectionBackColor : cellStyle.BackColor);
				if (cachedBrush.Color.A == 255)
				{
					graphics.FillRectangle(cachedBrush, rect);
				}
			}
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x000944E0 File Offset: 0x000926E0
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"DataGridViewHeaderCell { ColumnIndex=",
				base.ColumnIndex.ToString(CultureInfo.CurrentCulture),
				", RowIndex=",
				base.RowIndex.ToString(CultureInfo.CurrentCulture),
				" }"
			});
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x0009453C File Offset: 0x0009273C
		private void UpdateButtonState(ButtonState newButtonState, int rowIndex)
		{
			this.ButtonStatePrivate = newButtonState;
			base.DataGridView.InvalidateCell(base.ColumnIndex, rowIndex);
		}

		// Token: 0x04000D18 RID: 3352
		private const byte DATAGRIDVIEWHEADERCELL_themeMargin = 100;

		// Token: 0x04000D19 RID: 3353
		private static Type defaultFormattedValueType = typeof(string);

		// Token: 0x04000D1A RID: 3354
		private static Type defaultValueType = typeof(object);

		// Token: 0x04000D1B RID: 3355
		private static Type cellType = typeof(DataGridViewHeaderCell);

		// Token: 0x04000D1C RID: 3356
		private static Rectangle rectThemeMargins = new Rectangle(-1, -1, 0, 0);

		// Token: 0x04000D1D RID: 3357
		private static readonly int PropValueType = PropertyStore.CreateKey();

		// Token: 0x04000D1E RID: 3358
		private static readonly int PropButtonState = PropertyStore.CreateKey();

		// Token: 0x04000D1F RID: 3359
		private static readonly int PropFlipXPThemesBitmap = PropertyStore.CreateKey();

		// Token: 0x04000D20 RID: 3360
		private const string AEROTHEMEFILENAME = "Aero.msstyles";

		// Token: 0x020005B5 RID: 1461
		private class DataGridViewHeaderCellRenderer
		{
			// Token: 0x06005996 RID: 22934 RVA: 0x000027DB File Offset: 0x000009DB
			private DataGridViewHeaderCellRenderer()
			{
			}

			// Token: 0x170015A9 RID: 5545
			// (get) Token: 0x06005997 RID: 22935 RVA: 0x001796E4 File Offset: 0x001778E4
			public static VisualStyleRenderer VisualStyleRenderer
			{
				get
				{
					if (DataGridViewHeaderCell.DataGridViewHeaderCellRenderer.visualStyleRenderer == null)
					{
						DataGridViewHeaderCell.DataGridViewHeaderCellRenderer.visualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.Header.Item.Normal);
					}
					return DataGridViewHeaderCell.DataGridViewHeaderCellRenderer.visualStyleRenderer;
				}
			}

			// Token: 0x0400393A RID: 14650
			private static VisualStyleRenderer visualStyleRenderer;
		}
	}
}
