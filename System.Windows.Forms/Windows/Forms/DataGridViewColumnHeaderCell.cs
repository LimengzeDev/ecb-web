using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x020001B4 RID: 436
	public class DataGridViewColumnHeaderCell : DataGridViewHeaderCell
	{
		// Token: 0x06001C63 RID: 7267 RVA: 0x0008DA74 File Offset: 0x0008BC74
		public DataGridViewColumnHeaderCell()
		{
			if (!DataGridViewColumnHeaderCell.isScalingInitialized)
			{
				if (DpiHelper.IsScalingRequired)
				{
					DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth = (byte)DpiHelper.LogicalToDeviceUnitsX(2);
					DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin = (byte)DpiHelper.LogicalToDeviceUnitsX(4);
					DataGridViewColumnHeaderCell.sortGlyphWidth = (byte)DpiHelper.LogicalToDeviceUnitsX(9);
					if (DataGridViewColumnHeaderCell.sortGlyphWidth % 2 == 0)
					{
						DataGridViewColumnHeaderCell.sortGlyphWidth += 1;
					}
					DataGridViewColumnHeaderCell.sortGlyphHeight = (byte)DpiHelper.LogicalToDeviceUnitsY(7);
				}
				DataGridViewColumnHeaderCell.isScalingInitialized = true;
			}
			this.sortGlyphDirection = SortOrder.None;
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x0008DAE9 File Offset: 0x0008BCE9
		internal bool ContainsLocalValue
		{
			get
			{
				return base.Properties.ContainsObject(DataGridViewCell.PropCellValue);
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x0008DAFB File Offset: 0x0008BCFB
		// (set) Token: 0x06001C66 RID: 7270 RVA: 0x0008DB04 File Offset: 0x0008BD04
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public SortOrder SortGlyphDirection
		{
			get
			{
				return this.sortGlyphDirection;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(SortOrder));
				}
				if (base.OwningColumn == null || base.DataGridView == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_CellDoesNotYetBelongToDataGridView"));
				}
				if (value != this.sortGlyphDirection)
				{
					if (base.OwningColumn.SortMode == DataGridViewColumnSortMode.NotSortable && value != SortOrder.None)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewColumnHeaderCell_SortModeAndSortGlyphDirectionClash", new object[]
						{
							value.ToString()
						}));
					}
					this.sortGlyphDirection = value;
					base.DataGridView.OnSortGlyphDirectionChanged(this);
				}
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (set) Token: 0x06001C67 RID: 7271 RVA: 0x0008DBA9 File Offset: 0x0008BDA9
		internal SortOrder SortGlyphDirectionInternal
		{
			set
			{
				this.sortGlyphDirection = value;
			}
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x0008DBB4 File Offset: 0x0008BDB4
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewColumnHeaderCell dataGridViewColumnHeaderCell;
			if (type == DataGridViewColumnHeaderCell.cellType)
			{
				dataGridViewColumnHeaderCell = new DataGridViewColumnHeaderCell();
			}
			else
			{
				dataGridViewColumnHeaderCell = (DataGridViewColumnHeaderCell)Activator.CreateInstance(type);
			}
			base.CloneInternal(dataGridViewColumnHeaderCell);
			dataGridViewColumnHeaderCell.Value = base.Value;
			return dataGridViewColumnHeaderCell;
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x0008DBFD File Offset: 0x0008BDFD
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellAccessibleObject(this);
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x0008DC08 File Offset: 0x0008BE08
		protected override object GetClipboardContent(int rowIndex, bool firstCell, bool lastCell, bool inFirstRow, bool inLastRow, string format)
		{
			if (rowIndex != -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			if (base.DataGridView == null)
			{
				return null;
			}
			object value = this.GetValue(rowIndex);
			StringBuilder stringBuilder = new StringBuilder(64);
			if (string.Equals(format, DataFormats.Html, StringComparison.OrdinalIgnoreCase))
			{
				if (firstCell)
				{
					stringBuilder.Append("<TABLE>");
					stringBuilder.Append("<THEAD>");
				}
				stringBuilder.Append("<TH>");
				if (value != null)
				{
					DataGridViewCell.FormatPlainTextAsHtml(value.ToString(), new StringWriter(stringBuilder, CultureInfo.CurrentCulture));
				}
				else
				{
					stringBuilder.Append("&nbsp;");
				}
				stringBuilder.Append("</TH>");
				if (lastCell)
				{
					stringBuilder.Append("</THEAD>");
					if (inLastRow)
					{
						stringBuilder.Append("</TABLE>");
					}
				}
				return stringBuilder.ToString();
			}
			bool flag = string.Equals(format, DataFormats.CommaSeparatedValue, StringComparison.OrdinalIgnoreCase);
			if (flag || string.Equals(format, DataFormats.Text, StringComparison.OrdinalIgnoreCase) || string.Equals(format, DataFormats.UnicodeText, StringComparison.OrdinalIgnoreCase))
			{
				if (value != null)
				{
					bool flag2 = false;
					int length = stringBuilder.Length;
					DataGridViewCell.FormatPlainText(value.ToString(), flag, new StringWriter(stringBuilder, CultureInfo.CurrentCulture), ref flag2);
					if (flag2)
					{
						stringBuilder.Insert(length, '"');
					}
				}
				if (lastCell)
				{
					if (!inLastRow)
					{
						stringBuilder.Append('\r');
						stringBuilder.Append('\n');
					}
				}
				else
				{
					stringBuilder.Append(flag ? ',' : '\t');
				}
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x0008DD68 File Offset: 0x0008BF68
		protected override Rectangle GetContentBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			if (rowIndex != -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			if (base.DataGridView == null || base.OwningColumn == null)
			{
				return Rectangle.Empty;
			}
			object value = this.GetValue(rowIndex);
			DataGridViewAdvancedBorderStyle advancedBorderStyle;
			DataGridViewElementStates dataGridViewElementState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out dataGridViewElementState, out rectangle);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, dataGridViewElementState, value, cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, false);
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x0008DDD4 File Offset: 0x0008BFD4
		public override ContextMenuStrip GetInheritedContextMenuStrip(int rowIndex)
		{
			if (rowIndex != -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			ContextMenuStrip contextMenuStrip = base.GetContextMenuStrip(-1);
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

		// Token: 0x06001C6D RID: 7277 RVA: 0x0008DE14 File Offset: 0x0008C014
		public override DataGridViewCellStyle GetInheritedStyle(DataGridViewCellStyle inheritedCellStyle, int rowIndex, bool includeColors)
		{
			if (rowIndex != -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			DataGridViewCellStyle dataGridViewCellStyle = (inheritedCellStyle == null) ? new DataGridViewCellStyle() : inheritedCellStyle;
			DataGridViewCellStyle dataGridViewCellStyle2 = null;
			if (base.HasStyle)
			{
				dataGridViewCellStyle2 = base.Style;
			}
			DataGridViewCellStyle columnHeadersDefaultCellStyle = base.DataGridView.ColumnHeadersDefaultCellStyle;
			DataGridViewCellStyle defaultCellStyle = base.DataGridView.DefaultCellStyle;
			if (includeColors)
			{
				if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.BackColor.IsEmpty)
				{
					dataGridViewCellStyle.BackColor = dataGridViewCellStyle2.BackColor;
				}
				else if (!columnHeadersDefaultCellStyle.BackColor.IsEmpty)
				{
					dataGridViewCellStyle.BackColor = columnHeadersDefaultCellStyle.BackColor;
				}
				else
				{
					dataGridViewCellStyle.BackColor = defaultCellStyle.BackColor;
				}
				if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.ForeColor.IsEmpty)
				{
					dataGridViewCellStyle.ForeColor = dataGridViewCellStyle2.ForeColor;
				}
				else if (!columnHeadersDefaultCellStyle.ForeColor.IsEmpty)
				{
					dataGridViewCellStyle.ForeColor = columnHeadersDefaultCellStyle.ForeColor;
				}
				else
				{
					dataGridViewCellStyle.ForeColor = defaultCellStyle.ForeColor;
				}
				if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.SelectionBackColor.IsEmpty)
				{
					dataGridViewCellStyle.SelectionBackColor = dataGridViewCellStyle2.SelectionBackColor;
				}
				else if (!columnHeadersDefaultCellStyle.SelectionBackColor.IsEmpty)
				{
					dataGridViewCellStyle.SelectionBackColor = columnHeadersDefaultCellStyle.SelectionBackColor;
				}
				else
				{
					dataGridViewCellStyle.SelectionBackColor = defaultCellStyle.SelectionBackColor;
				}
				if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.SelectionForeColor.IsEmpty)
				{
					dataGridViewCellStyle.SelectionForeColor = dataGridViewCellStyle2.SelectionForeColor;
				}
				else if (!columnHeadersDefaultCellStyle.SelectionForeColor.IsEmpty)
				{
					dataGridViewCellStyle.SelectionForeColor = columnHeadersDefaultCellStyle.SelectionForeColor;
				}
				else
				{
					dataGridViewCellStyle.SelectionForeColor = defaultCellStyle.SelectionForeColor;
				}
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Font != null)
			{
				dataGridViewCellStyle.Font = dataGridViewCellStyle2.Font;
			}
			else if (columnHeadersDefaultCellStyle.Font != null)
			{
				dataGridViewCellStyle.Font = columnHeadersDefaultCellStyle.Font;
			}
			else
			{
				dataGridViewCellStyle.Font = defaultCellStyle.Font;
			}
			if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.IsNullValueDefault)
			{
				dataGridViewCellStyle.NullValue = dataGridViewCellStyle2.NullValue;
			}
			else if (!columnHeadersDefaultCellStyle.IsNullValueDefault)
			{
				dataGridViewCellStyle.NullValue = columnHeadersDefaultCellStyle.NullValue;
			}
			else
			{
				dataGridViewCellStyle.NullValue = defaultCellStyle.NullValue;
			}
			if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.IsDataSourceNullValueDefault)
			{
				dataGridViewCellStyle.DataSourceNullValue = dataGridViewCellStyle2.DataSourceNullValue;
			}
			else if (!columnHeadersDefaultCellStyle.IsDataSourceNullValueDefault)
			{
				dataGridViewCellStyle.DataSourceNullValue = columnHeadersDefaultCellStyle.DataSourceNullValue;
			}
			else
			{
				dataGridViewCellStyle.DataSourceNullValue = defaultCellStyle.DataSourceNullValue;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Format.Length != 0)
			{
				dataGridViewCellStyle.Format = dataGridViewCellStyle2.Format;
			}
			else if (columnHeadersDefaultCellStyle.Format.Length != 0)
			{
				dataGridViewCellStyle.Format = columnHeadersDefaultCellStyle.Format;
			}
			else
			{
				dataGridViewCellStyle.Format = defaultCellStyle.Format;
			}
			if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.IsFormatProviderDefault)
			{
				dataGridViewCellStyle.FormatProvider = dataGridViewCellStyle2.FormatProvider;
			}
			else if (!columnHeadersDefaultCellStyle.IsFormatProviderDefault)
			{
				dataGridViewCellStyle.FormatProvider = columnHeadersDefaultCellStyle.FormatProvider;
			}
			else
			{
				dataGridViewCellStyle.FormatProvider = defaultCellStyle.FormatProvider;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Alignment != DataGridViewContentAlignment.NotSet)
			{
				dataGridViewCellStyle.AlignmentInternal = dataGridViewCellStyle2.Alignment;
			}
			else if (columnHeadersDefaultCellStyle.Alignment != DataGridViewContentAlignment.NotSet)
			{
				dataGridViewCellStyle.AlignmentInternal = columnHeadersDefaultCellStyle.Alignment;
			}
			else
			{
				dataGridViewCellStyle.AlignmentInternal = defaultCellStyle.Alignment;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.WrapMode != DataGridViewTriState.NotSet)
			{
				dataGridViewCellStyle.WrapModeInternal = dataGridViewCellStyle2.WrapMode;
			}
			else if (columnHeadersDefaultCellStyle.WrapMode != DataGridViewTriState.NotSet)
			{
				dataGridViewCellStyle.WrapModeInternal = columnHeadersDefaultCellStyle.WrapMode;
			}
			else
			{
				dataGridViewCellStyle.WrapModeInternal = defaultCellStyle.WrapMode;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Tag != null)
			{
				dataGridViewCellStyle.Tag = dataGridViewCellStyle2.Tag;
			}
			else if (columnHeadersDefaultCellStyle.Tag != null)
			{
				dataGridViewCellStyle.Tag = columnHeadersDefaultCellStyle.Tag;
			}
			else
			{
				dataGridViewCellStyle.Tag = defaultCellStyle.Tag;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Padding != Padding.Empty)
			{
				dataGridViewCellStyle.PaddingInternal = dataGridViewCellStyle2.Padding;
			}
			else if (columnHeadersDefaultCellStyle.Padding != Padding.Empty)
			{
				dataGridViewCellStyle.PaddingInternal = columnHeadersDefaultCellStyle.Padding;
			}
			else
			{
				dataGridViewCellStyle.PaddingInternal = defaultCellStyle.Padding;
			}
			return dataGridViewCellStyle;
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0008E1D4 File Offset: 0x0008C3D4
		protected override Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize)
		{
			if (rowIndex != -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			if (base.DataGridView == null)
			{
				return new Size(-1, -1);
			}
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			DataGridViewFreeDimension freeDimensionFromConstraint = DataGridViewCell.GetFreeDimensionFromConstraint(constraintSize);
			DataGridViewAdvancedBorderStyle dataGridViewAdvancedBorderStylePlaceholder = new DataGridViewAdvancedBorderStyle();
			DataGridViewAdvancedBorderStyle advancedBorderStyle = base.DataGridView.AdjustColumnHeaderBorderStyle(base.DataGridView.AdvancedColumnHeadersBorderStyle, dataGridViewAdvancedBorderStylePlaceholder, false, false);
			Rectangle rectangle = this.BorderWidths(advancedBorderStyle);
			int num = rectangle.Left + rectangle.Width + cellStyle.Padding.Horizontal;
			int num2 = rectangle.Top + rectangle.Height + cellStyle.Padding.Vertical;
			TextFormatFlags flags = DataGridViewUtilities.ComputeTextFormatFlagsForCellStyleAlignment(base.DataGridView.RightToLeftInternal, cellStyle.Alignment, cellStyle.WrapMode);
			string text = this.GetValue(rowIndex) as string;
			Size result;
			if (freeDimensionFromConstraint != DataGridViewFreeDimension.Height)
			{
				if (freeDimensionFromConstraint == DataGridViewFreeDimension.Width)
				{
					result = new Size(0, 0);
					if (!string.IsNullOrEmpty(text))
					{
						if (cellStyle.WrapMode == DataGridViewTriState.True)
						{
							result = new Size(DataGridViewCell.MeasureTextWidth(graphics, text, cellStyle.Font, Math.Max(1, constraintSize.Height - num2 - 2), flags), 0);
						}
						else
						{
							result = new Size(DataGridViewCell.MeasureTextSize(graphics, text, cellStyle.Font, flags).Width, 0);
						}
					}
					if (constraintSize.Height - num2 - 2 > (int)DataGridViewColumnHeaderCell.sortGlyphHeight && base.OwningColumn != null && base.OwningColumn.SortMode != DataGridViewColumnSortMode.NotSortable)
					{
						result.Width += (int)(DataGridViewColumnHeaderCell.sortGlyphWidth + 2 * DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin);
						if (!string.IsNullOrEmpty(text))
						{
							result.Width += (int)DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth;
						}
					}
					result.Width = Math.Max(result.Width, 1);
				}
				else
				{
					if (!string.IsNullOrEmpty(text))
					{
						if (cellStyle.WrapMode == DataGridViewTriState.True)
						{
							result = DataGridViewCell.MeasureTextPreferredSize(graphics, text, cellStyle.Font, 5f, flags);
						}
						else
						{
							result = DataGridViewCell.MeasureTextSize(graphics, text, cellStyle.Font, flags);
						}
					}
					else
					{
						result = new Size(0, 0);
					}
					if (base.OwningColumn != null && base.OwningColumn.SortMode != DataGridViewColumnSortMode.NotSortable)
					{
						result.Width += (int)(DataGridViewColumnHeaderCell.sortGlyphWidth + 2 * DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin);
						if (!string.IsNullOrEmpty(text))
						{
							result.Width += (int)DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth;
						}
						result.Height = Math.Max(result.Height, (int)DataGridViewColumnHeaderCell.sortGlyphHeight);
					}
					result.Width = Math.Max(result.Width, 1);
					result.Height = Math.Max(result.Height, 1);
				}
			}
			else
			{
				int num3 = constraintSize.Width - num;
				result = new Size(0, 0);
				Size empty;
				if (num3 >= (int)(DataGridViewColumnHeaderCell.sortGlyphWidth + 2 * DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin) && base.OwningColumn != null && base.OwningColumn.SortMode != DataGridViewColumnSortMode.NotSortable)
				{
					empty = new Size((int)(DataGridViewColumnHeaderCell.sortGlyphWidth + 2 * DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin), (int)DataGridViewColumnHeaderCell.sortGlyphHeight);
				}
				else
				{
					empty = Size.Empty;
				}
				if (num3 - 2 - 2 > 0 && !string.IsNullOrEmpty(text))
				{
					if (cellStyle.WrapMode == DataGridViewTriState.True)
					{
						if (empty.Width > 0 && num3 - 2 - 2 - (int)DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth - empty.Width > 0)
						{
							result = new Size(0, DataGridViewCell.MeasureTextHeight(graphics, text, cellStyle.Font, num3 - 2 - 2 - (int)DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth - empty.Width, flags));
						}
						else
						{
							result = new Size(0, DataGridViewCell.MeasureTextHeight(graphics, text, cellStyle.Font, num3 - 2 - 2, flags));
						}
					}
					else
					{
						result = new Size(0, DataGridViewCell.MeasureTextSize(graphics, text, cellStyle.Font, flags).Height);
					}
				}
				result.Height = Math.Max(result.Height, empty.Height);
				result.Height = Math.Max(result.Height, 1);
			}
			if (freeDimensionFromConstraint != DataGridViewFreeDimension.Height)
			{
				if (!string.IsNullOrEmpty(text))
				{
					result.Width += 4;
				}
				result.Width += num;
			}
			if (freeDimensionFromConstraint != DataGridViewFreeDimension.Width)
			{
				result.Height += 2 + num2;
			}
			if (base.DataGridView.ApplyVisualStylesToHeaderCells)
			{
				Rectangle themeMargins = DataGridViewHeaderCell.GetThemeMargins(graphics);
				if (freeDimensionFromConstraint != DataGridViewFreeDimension.Height)
				{
					result.Width += themeMargins.X + themeMargins.Width;
				}
				if (freeDimensionFromConstraint != DataGridViewFreeDimension.Width)
				{
					result.Height += themeMargins.Y + themeMargins.Height;
				}
			}
			return result;
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x0008E64A File Offset: 0x0008C84A
		protected override object GetValue(int rowIndex)
		{
			if (rowIndex != -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			if (this.ContainsLocalValue)
			{
				return base.Properties.GetObject(DataGridViewCell.PropCellValue);
			}
			if (base.OwningColumn != null)
			{
				return base.OwningColumn.Name;
			}
			return null;
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x0008E68C File Offset: 0x0008C88C
		protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates dataGridViewElementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			this.PaintPrivate(graphics, clipBounds, cellBounds, rowIndex, dataGridViewElementState, formattedValue, cellStyle, advancedBorderStyle, paintParts, true);
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x0008E6C0 File Offset: 0x0008C8C0
		private Rectangle PaintPrivate(Graphics g, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates dataGridViewElementState, object formattedValue, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts, bool paint)
		{
			Rectangle result = Rectangle.Empty;
			if (paint && DataGridViewCell.PaintBorder(paintParts))
			{
				this.PaintBorder(g, clipBounds, cellBounds, cellStyle, advancedBorderStyle);
			}
			Rectangle rectangle = cellBounds;
			Rectangle rectangle2 = this.BorderWidths(advancedBorderStyle);
			rectangle.Offset(rectangle2.X, rectangle2.Y);
			rectangle.Width -= rectangle2.Right;
			rectangle.Height -= rectangle2.Bottom;
			Rectangle rectangle3 = rectangle;
			bool flag = (dataGridViewElementState & DataGridViewElementStates.Selected) > DataGridViewElementStates.None;
			if (base.DataGridView.ApplyVisualStylesToHeaderCells)
			{
				if (cellStyle.Padding != Padding.Empty && cellStyle.Padding != Padding.Empty)
				{
					if (base.DataGridView.RightToLeftInternal)
					{
						rectangle.Offset(cellStyle.Padding.Right, cellStyle.Padding.Top);
					}
					else
					{
						rectangle.Offset(cellStyle.Padding.Left, cellStyle.Padding.Top);
					}
					rectangle.Width -= cellStyle.Padding.Horizontal;
					rectangle.Height -= cellStyle.Padding.Vertical;
				}
				if (paint && DataGridViewCell.PaintBackground(paintParts) && rectangle3.Width > 0 && rectangle3.Height > 0)
				{
					int headerState = 1;
					if ((base.OwningColumn != null && base.OwningColumn.SortMode != DataGridViewColumnSortMode.NotSortable) || base.DataGridView.SelectionMode == DataGridViewSelectionMode.FullColumnSelect || base.DataGridView.SelectionMode == DataGridViewSelectionMode.ColumnHeaderSelect)
					{
						if (base.ButtonState != ButtonState.Normal)
						{
							headerState = 3;
						}
						else if (base.DataGridView.MouseEnteredCellAddress.Y == rowIndex && base.DataGridView.MouseEnteredCellAddress.X == base.ColumnIndex)
						{
							headerState = 2;
						}
						else if (flag)
						{
							headerState = 3;
						}
					}
					if (this.IsHighlighted())
					{
						headerState = 3;
					}
					if (base.DataGridView.RightToLeftInternal)
					{
						Bitmap bitmap = base.FlipXPThemesBitmap;
						if (bitmap == null || bitmap.Width < rectangle3.Width || bitmap.Width > 2 * rectangle3.Width || bitmap.Height < rectangle3.Height || bitmap.Height > 2 * rectangle3.Height)
						{
							bitmap = (base.FlipXPThemesBitmap = new Bitmap(rectangle3.Width, rectangle3.Height));
						}
						Graphics g2 = Graphics.FromImage(bitmap);
						DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.DrawHeader(g2, new Rectangle(0, 0, rectangle3.Width, rectangle3.Height), headerState);
						bitmap.RotateFlip(RotateFlipType.RotateNoneFlipX);
						g.DrawImage(bitmap, rectangle3, new Rectangle(bitmap.Width - rectangle3.Width, 0, rectangle3.Width, rectangle3.Height), GraphicsUnit.Pixel);
					}
					else
					{
						DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.DrawHeader(g, rectangle3, headerState);
					}
				}
				Rectangle themeMargins = DataGridViewHeaderCell.GetThemeMargins(g);
				rectangle.Y += themeMargins.Y;
				rectangle.Height -= themeMargins.Y + themeMargins.Height;
				if (base.DataGridView.RightToLeftInternal)
				{
					rectangle.X += themeMargins.Width;
					rectangle.Width -= themeMargins.X + themeMargins.Width;
				}
				else
				{
					rectangle.X += themeMargins.X;
					rectangle.Width -= themeMargins.X + themeMargins.Width;
				}
			}
			else
			{
				if (paint && DataGridViewCell.PaintBackground(paintParts) && rectangle3.Width > 0 && rectangle3.Height > 0)
				{
					SolidBrush cachedBrush = base.DataGridView.GetCachedBrush(((DataGridViewCell.PaintSelectionBackground(paintParts) && flag) || this.IsHighlighted()) ? cellStyle.SelectionBackColor : cellStyle.BackColor);
					if (cachedBrush.Color.A == 255)
					{
						g.FillRectangle(cachedBrush, rectangle3);
					}
				}
				if (cellStyle.Padding != Padding.Empty)
				{
					if (base.DataGridView.RightToLeftInternal)
					{
						rectangle.Offset(cellStyle.Padding.Right, cellStyle.Padding.Top);
					}
					else
					{
						rectangle.Offset(cellStyle.Padding.Left, cellStyle.Padding.Top);
					}
					rectangle.Width -= cellStyle.Padding.Horizontal;
					rectangle.Height -= cellStyle.Padding.Vertical;
				}
			}
			bool flag2 = false;
			Point point = new Point(0, 0);
			string text = formattedValue as string;
			rectangle.Y++;
			rectangle.Height -= 2;
			if (rectangle.Width - 2 - 2 > 0 && rectangle.Height > 0 && !string.IsNullOrEmpty(text))
			{
				rectangle.Offset(2, 0);
				rectangle.Width -= 4;
				Color foreColor;
				if (base.DataGridView.ApplyVisualStylesToHeaderCells)
				{
					foreColor = DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.VisualStyleRenderer.GetColor(ColorProperty.TextColor);
				}
				else
				{
					foreColor = (flag ? cellStyle.SelectionForeColor : cellStyle.ForeColor);
				}
				if (base.OwningColumn != null && base.OwningColumn.SortMode != DataGridViewColumnSortMode.NotSortable)
				{
					int num = rectangle.Width - (int)DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth - (int)DataGridViewColumnHeaderCell.sortGlyphWidth - (int)(2 * DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin);
					if (num > 0)
					{
						bool flag3;
						int preferredTextHeight = DataGridViewCell.GetPreferredTextHeight(g, base.DataGridView.RightToLeftInternal, text, cellStyle, num, out flag3);
						if (preferredTextHeight <= rectangle.Height && !flag3)
						{
							flag2 = (this.SortGlyphDirection > SortOrder.None);
							rectangle.Width -= (int)(DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth + DataGridViewColumnHeaderCell.sortGlyphWidth + 2 * DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin);
							if (base.DataGridView.RightToLeftInternal)
							{
								rectangle.X += (int)(DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth + DataGridViewColumnHeaderCell.sortGlyphWidth + 2 * DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin);
								point = new Point(rectangle.Left - 2 - (int)DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth - (int)DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin - (int)DataGridViewColumnHeaderCell.sortGlyphWidth, rectangle.Top + (rectangle.Height - (int)DataGridViewColumnHeaderCell.sortGlyphHeight) / 2);
							}
							else
							{
								point = new Point(rectangle.Right + 2 + (int)DataGridViewColumnHeaderCell.sortGlyphSeparatorWidth + (int)DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin, rectangle.Top + (rectangle.Height - (int)DataGridViewColumnHeaderCell.sortGlyphHeight) / 2);
							}
						}
					}
				}
				TextFormatFlags textFormatFlags = DataGridViewUtilities.ComputeTextFormatFlagsForCellStyleAlignment(base.DataGridView.RightToLeftInternal, cellStyle.Alignment, cellStyle.WrapMode);
				if (paint)
				{
					if (DataGridViewCell.PaintContentForeground(paintParts))
					{
						if ((textFormatFlags & TextFormatFlags.SingleLine) != TextFormatFlags.Default)
						{
							textFormatFlags |= TextFormatFlags.EndEllipsis;
						}
						TextRenderer.DrawText(g, text, cellStyle.Font, rectangle, foreColor, textFormatFlags);
					}
				}
				else
				{
					result = DataGridViewUtilities.GetTextBounds(rectangle, text, textFormatFlags, cellStyle);
				}
			}
			else if (paint && this.SortGlyphDirection != SortOrder.None && rectangle.Width >= (int)(DataGridViewColumnHeaderCell.sortGlyphWidth + 2 * DataGridViewColumnHeaderCell.sortGlyphHorizontalMargin) && rectangle.Height >= (int)DataGridViewColumnHeaderCell.sortGlyphHeight)
			{
				flag2 = true;
				point = new Point(rectangle.Left + (rectangle.Width - (int)DataGridViewColumnHeaderCell.sortGlyphWidth) / 2, rectangle.Top + (rectangle.Height - (int)DataGridViewColumnHeaderCell.sortGlyphHeight) / 2);
			}
			if (paint && flag2 && DataGridViewCell.PaintContentBackground(paintParts))
			{
				Pen pen = null;
				Pen pen2 = null;
				base.GetContrastedPens(cellStyle.BackColor, ref pen, ref pen2);
				if (this.SortGlyphDirection == SortOrder.Ascending)
				{
					DataGridViewAdvancedCellBorderStyle right = advancedBorderStyle.Right;
					if (right != DataGridViewAdvancedCellBorderStyle.Inset)
					{
						if (right - DataGridViewAdvancedCellBorderStyle.Outset <= 2)
						{
							g.DrawLine(pen, point.X, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 2, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) - 1, point.Y);
							g.DrawLine(pen, point.X + 1, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 2, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) - 1, point.Y);
							g.DrawLine(pen2, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 2, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 2);
							g.DrawLine(pen2, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 3, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 2);
							g.DrawLine(pen2, point.X, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 2, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1);
						}
						else
						{
							for (int i = 0; i < (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2); i++)
							{
								g.DrawLine(pen, point.X + i, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - i - 1, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - i - 1, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - i - 1);
							}
							g.DrawLine(pen, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) - 1, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2));
						}
					}
					else
					{
						g.DrawLine(pen2, point.X, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 2, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) - 1, point.Y);
						g.DrawLine(pen2, point.X + 1, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 2, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) - 1, point.Y);
						g.DrawLine(pen, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 2, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 2);
						g.DrawLine(pen, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 3, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 2);
						g.DrawLine(pen, point.X, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 2, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1);
					}
				}
				else
				{
					DataGridViewAdvancedCellBorderStyle right = advancedBorderStyle.Right;
					if (right != DataGridViewAdvancedCellBorderStyle.Inset)
					{
						if (right - DataGridViewAdvancedCellBorderStyle.Outset <= 2)
						{
							g.DrawLine(pen, point.X, point.Y + 1, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) - 1, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1);
							g.DrawLine(pen, point.X + 1, point.Y + 1, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) - 1, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1);
							g.DrawLine(pen2, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 2, point.Y + 1);
							g.DrawLine(pen2, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 3, point.Y + 1);
							g.DrawLine(pen2, point.X, point.Y, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 2, point.Y);
						}
						else
						{
							for (int j = 0; j < (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2); j++)
							{
								g.DrawLine(pen, point.X + j, point.Y + j + 2, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - j - 1, point.Y + j + 2);
							}
							g.DrawLine(pen, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) + 1, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) + 2);
						}
					}
					else
					{
						g.DrawLine(pen2, point.X, point.Y + 1, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) - 1, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1);
						g.DrawLine(pen2, point.X + 1, point.Y + 1, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2) - 1, point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1);
						g.DrawLine(pen, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 2, point.Y + 1);
						g.DrawLine(pen, point.X + (int)(DataGridViewColumnHeaderCell.sortGlyphWidth / 2), point.Y + (int)DataGridViewColumnHeaderCell.sortGlyphHeight - 1, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 3, point.Y + 1);
						g.DrawLine(pen, point.X, point.Y, point.X + (int)DataGridViewColumnHeaderCell.sortGlyphWidth - 2, point.Y);
					}
				}
			}
			return result;
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x0008F48C File Offset: 0x0008D68C
		private bool IsHighlighted()
		{
			return base.DataGridView.SelectionMode == DataGridViewSelectionMode.FullRowSelect && base.DataGridView.CurrentCell != null && base.DataGridView.CurrentCell.Selected && base.DataGridView.CurrentCell.OwningColumn == base.OwningColumn && AccessibilityImprovements.Level2;
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x0008F4E8 File Offset: 0x0008D6E8
		protected override bool SetValue(int rowIndex, object value)
		{
			if (rowIndex != -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			object value2 = this.GetValue(rowIndex);
			base.Properties.SetObject(DataGridViewCell.PropCellValue, value);
			if (base.DataGridView != null && value2 != value)
			{
				base.RaiseCellValueChanged(new DataGridViewCellEventArgs(base.ColumnIndex, -1));
			}
			return true;
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x0008F53C File Offset: 0x0008D73C
		public override string ToString()
		{
			return "DataGridViewColumnHeaderCell { ColumnIndex=" + base.ColumnIndex.ToString(CultureInfo.CurrentCulture) + " }";
		}

		// Token: 0x04000C9A RID: 3226
		private static readonly VisualStyleElement HeaderElement = VisualStyleElement.Header.Item.Normal;

		// Token: 0x04000C9B RID: 3227
		private const byte DATAGRIDVIEWCOLUMNHEADERCELL_sortGlyphSeparatorWidth = 2;

		// Token: 0x04000C9C RID: 3228
		private const byte DATAGRIDVIEWCOLUMNHEADERCELL_sortGlyphHorizontalMargin = 4;

		// Token: 0x04000C9D RID: 3229
		private const byte DATAGRIDVIEWCOLUMNHEADERCELL_sortGlyphWidth = 9;

		// Token: 0x04000C9E RID: 3230
		private const byte DATAGRIDVIEWCOLUMNHEADERCELL_sortGlyphHeight = 7;

		// Token: 0x04000C9F RID: 3231
		private const byte DATAGRIDVIEWCOLUMNHEADERCELL_horizontalTextMarginLeft = 2;

		// Token: 0x04000CA0 RID: 3232
		private const byte DATAGRIDVIEWCOLUMNHEADERCELL_horizontalTextMarginRight = 2;

		// Token: 0x04000CA1 RID: 3233
		private const byte DATAGRIDVIEWCOLUMNHEADERCELL_verticalMargin = 1;

		// Token: 0x04000CA2 RID: 3234
		private static bool isScalingInitialized = false;

		// Token: 0x04000CA3 RID: 3235
		private static byte sortGlyphSeparatorWidth = 2;

		// Token: 0x04000CA4 RID: 3236
		private static byte sortGlyphHorizontalMargin = 4;

		// Token: 0x04000CA5 RID: 3237
		private static byte sortGlyphWidth = 9;

		// Token: 0x04000CA6 RID: 3238
		private static byte sortGlyphHeight = 7;

		// Token: 0x04000CA7 RID: 3239
		private static Type cellType = typeof(DataGridViewColumnHeaderCell);

		// Token: 0x04000CA8 RID: 3240
		private SortOrder sortGlyphDirection;

		// Token: 0x020005AF RID: 1455
		private class DataGridViewColumnHeaderCellRenderer
		{
			// Token: 0x06005959 RID: 22873 RVA: 0x000027DB File Offset: 0x000009DB
			private DataGridViewColumnHeaderCellRenderer()
			{
			}

			// Token: 0x17001596 RID: 5526
			// (get) Token: 0x0600595A RID: 22874 RVA: 0x001788C4 File Offset: 0x00176AC4
			public static VisualStyleRenderer VisualStyleRenderer
			{
				get
				{
					if (DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.visualStyleRenderer == null)
					{
						DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.visualStyleRenderer = new VisualStyleRenderer(DataGridViewColumnHeaderCell.HeaderElement);
					}
					return DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.visualStyleRenderer;
				}
			}

			// Token: 0x0600595B RID: 22875 RVA: 0x001788E4 File Offset: 0x00176AE4
			public static void DrawHeader(Graphics g, Rectangle bounds, int headerState)
			{
				Rectangle rectangle = Rectangle.Truncate(g.ClipBounds);
				if (2 == headerState)
				{
					DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.VisualStyleRenderer.SetParameters(DataGridViewColumnHeaderCell.HeaderElement);
					Rectangle clipRectangle = new Rectangle(bounds.Left, bounds.Bottom - 2, 2, 2);
					clipRectangle.Intersect(rectangle);
					DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.VisualStyleRenderer.DrawBackground(g, bounds, clipRectangle);
					clipRectangle = new Rectangle(bounds.Right - 2, bounds.Bottom - 2, 2, 2);
					clipRectangle.Intersect(rectangle);
					DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.VisualStyleRenderer.DrawBackground(g, bounds, clipRectangle);
				}
				DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.VisualStyleRenderer.SetParameters(DataGridViewColumnHeaderCell.HeaderElement.ClassName, DataGridViewColumnHeaderCell.HeaderElement.Part, headerState);
				DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellRenderer.VisualStyleRenderer.DrawBackground(g, bounds, rectangle);
			}

			// Token: 0x04003930 RID: 14640
			private static VisualStyleRenderer visualStyleRenderer;
		}

		// Token: 0x020005B0 RID: 1456
		protected class DataGridViewColumnHeaderCellAccessibleObject : DataGridViewCell.DataGridViewCellAccessibleObject
		{
			// Token: 0x0600595C RID: 22876 RVA: 0x00177402 File Offset: 0x00175602
			public DataGridViewColumnHeaderCellAccessibleObject(DataGridViewColumnHeaderCell owner) : base(owner)
			{
			}

			// Token: 0x17001597 RID: 5527
			// (get) Token: 0x0600595D RID: 22877 RVA: 0x0017899A File Offset: 0x00176B9A
			public override Rectangle Bounds
			{
				get
				{
					return base.GetAccessibleObjectBounds(this.ParentPrivate);
				}
			}

			// Token: 0x17001598 RID: 5528
			// (get) Token: 0x0600595E RID: 22878 RVA: 0x001789A8 File Offset: 0x00176BA8
			public override string DefaultAction
			{
				get
				{
					if (base.Owner.OwningColumn == null)
					{
						return string.Empty;
					}
					if (base.Owner.OwningColumn.SortMode == DataGridViewColumnSortMode.Automatic)
					{
						return SR.GetString("DataGridView_AccColumnHeaderCellDefaultAction");
					}
					if (base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.FullColumnSelect || base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.ColumnHeaderSelect)
					{
						return SR.GetString("DataGridView_AccColumnHeaderCellSelectDefaultAction");
					}
					return string.Empty;
				}
			}

			// Token: 0x17001599 RID: 5529
			// (get) Token: 0x0600595F RID: 22879 RVA: 0x00178A1C File Offset: 0x00176C1C
			public override string Name
			{
				get
				{
					if (base.Owner.OwningColumn != null)
					{
						return base.Owner.OwningColumn.HeaderText;
					}
					return string.Empty;
				}
			}

			// Token: 0x1700159A RID: 5530
			// (get) Token: 0x06005960 RID: 22880 RVA: 0x00178A41 File Offset: 0x00176C41
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.ParentPrivate;
				}
			}

			// Token: 0x1700159B RID: 5531
			// (get) Token: 0x06005961 RID: 22881 RVA: 0x00178A49 File Offset: 0x00176C49
			private AccessibleObject ParentPrivate
			{
				get
				{
					return base.Owner.DataGridView.AccessibilityObject.GetChild(0);
				}
			}

			// Token: 0x1700159C RID: 5532
			// (get) Token: 0x06005962 RID: 22882 RVA: 0x00172C34 File Offset: 0x00170E34
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.ColumnHeader;
				}
			}

			// Token: 0x1700159D RID: 5533
			// (get) Token: 0x06005963 RID: 22883 RVA: 0x00178A64 File Offset: 0x00176C64
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = AccessibleStates.Selectable;
					AccessibleStates state = base.State;
					if ((state & AccessibleStates.Offscreen) == AccessibleStates.Offscreen)
					{
						accessibleStates |= AccessibleStates.Offscreen;
					}
					if ((base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.FullColumnSelect || base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.ColumnHeaderSelect) && base.Owner.OwningColumn != null && base.Owner.OwningColumn.Selected)
					{
						accessibleStates |= AccessibleStates.Selected;
					}
					return accessibleStates;
				}
			}

			// Token: 0x1700159E RID: 5534
			// (get) Token: 0x06005964 RID: 22884 RVA: 0x0000E364 File Offset: 0x0000C564
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.Name;
				}
			}

			// Token: 0x06005965 RID: 22885 RVA: 0x00178AE0 File Offset: 0x00176CE0
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				DataGridViewColumnHeaderCell dataGridViewColumnHeaderCell = (DataGridViewColumnHeaderCell)base.Owner;
				DataGridView dataGridView = dataGridViewColumnHeaderCell.DataGridView;
				if (dataGridViewColumnHeaderCell.OwningColumn != null)
				{
					if (dataGridViewColumnHeaderCell.OwningColumn.SortMode == DataGridViewColumnSortMode.Automatic)
					{
						ListSortDirection direction = ListSortDirection.Ascending;
						if (dataGridView.SortedColumn == dataGridViewColumnHeaderCell.OwningColumn && dataGridView.SortOrder == SortOrder.Ascending)
						{
							direction = ListSortDirection.Descending;
						}
						dataGridView.Sort(dataGridViewColumnHeaderCell.OwningColumn, direction);
						return;
					}
					if (dataGridView.SelectionMode == DataGridViewSelectionMode.FullColumnSelect || dataGridView.SelectionMode == DataGridViewSelectionMode.ColumnHeaderSelect)
					{
						dataGridViewColumnHeaderCell.OwningColumn.Selected = true;
					}
				}
			}

			// Token: 0x06005966 RID: 22886 RVA: 0x00178B60 File Offset: 0x00176D60
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override AccessibleObject Navigate(AccessibleNavigation navigationDirection)
			{
				if (base.Owner.OwningColumn == null)
				{
					return null;
				}
				switch (navigationDirection)
				{
				case AccessibleNavigation.Left:
					if (base.Owner.DataGridView.RightToLeft == RightToLeft.No)
					{
						return this.NavigateBackward();
					}
					return this.NavigateForward();
				case AccessibleNavigation.Right:
					if (base.Owner.DataGridView.RightToLeft == RightToLeft.No)
					{
						return this.NavigateForward();
					}
					return this.NavigateBackward();
				case AccessibleNavigation.Next:
					return this.NavigateForward();
				case AccessibleNavigation.Previous:
					return this.NavigateBackward();
				case AccessibleNavigation.FirstChild:
					return base.Owner.DataGridView.AccessibilityObject.GetChild(0).GetChild(0);
				case AccessibleNavigation.LastChild:
				{
					AccessibleObject child = base.Owner.DataGridView.AccessibilityObject.GetChild(0);
					return child.GetChild(child.GetChildCount() - 1);
				}
				default:
					return null;
				}
			}

			// Token: 0x06005967 RID: 22887 RVA: 0x00178C34 File Offset: 0x00176E34
			private AccessibleObject NavigateBackward()
			{
				if (base.Owner.OwningColumn == base.Owner.DataGridView.Columns.GetFirstColumn(DataGridViewElementStates.Visible))
				{
					if (base.Owner.DataGridView.RowHeadersVisible)
					{
						return this.Parent.GetChild(0);
					}
					return null;
				}
				else
				{
					int index = base.Owner.DataGridView.Columns.GetPreviousColumn(base.Owner.OwningColumn, DataGridViewElementStates.Visible, DataGridViewElementStates.None).Index;
					int num = base.Owner.DataGridView.Columns.ColumnIndexToActualDisplayIndex(index, DataGridViewElementStates.Visible);
					if (base.Owner.DataGridView.RowHeadersVisible)
					{
						return this.Parent.GetChild(num + 1);
					}
					return this.Parent.GetChild(num);
				}
			}

			// Token: 0x06005968 RID: 22888 RVA: 0x00178CF8 File Offset: 0x00176EF8
			private AccessibleObject NavigateForward()
			{
				if (base.Owner.OwningColumn == base.Owner.DataGridView.Columns.GetLastColumn(DataGridViewElementStates.Visible, DataGridViewElementStates.None))
				{
					return null;
				}
				int index = base.Owner.DataGridView.Columns.GetNextColumn(base.Owner.OwningColumn, DataGridViewElementStates.Visible, DataGridViewElementStates.None).Index;
				int num = base.Owner.DataGridView.Columns.ColumnIndexToActualDisplayIndex(index, DataGridViewElementStates.Visible);
				if (base.Owner.DataGridView.RowHeadersVisible)
				{
					return this.Parent.GetChild(num + 1);
				}
				return this.Parent.GetChild(num);
			}

			// Token: 0x06005969 RID: 22889 RVA: 0x00178D9C File Offset: 0x00176F9C
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void Select(AccessibleSelection flags)
			{
				if (base.Owner == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewCellAccessibleObject_OwnerNotSet"));
				}
				DataGridViewColumnHeaderCell dataGridViewColumnHeaderCell = (DataGridViewColumnHeaderCell)base.Owner;
				DataGridView dataGridView = dataGridViewColumnHeaderCell.DataGridView;
				if (dataGridView == null)
				{
					return;
				}
				if ((flags & AccessibleSelection.TakeFocus) == AccessibleSelection.TakeFocus)
				{
					dataGridView.FocusInternal();
				}
				if (dataGridViewColumnHeaderCell.OwningColumn != null && (dataGridView.SelectionMode == DataGridViewSelectionMode.FullColumnSelect || dataGridView.SelectionMode == DataGridViewSelectionMode.ColumnHeaderSelect))
				{
					if ((flags & (AccessibleSelection.TakeSelection | AccessibleSelection.AddSelection)) != AccessibleSelection.None)
					{
						dataGridViewColumnHeaderCell.OwningColumn.Selected = true;
						return;
					}
					if ((flags & AccessibleSelection.RemoveSelection) == AccessibleSelection.RemoveSelection)
					{
						dataGridViewColumnHeaderCell.OwningColumn.Selected = false;
					}
				}
			}

			// Token: 0x0600596A RID: 22890 RVA: 0x00178E26 File Offset: 0x00177026
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (base.Owner.OwningColumn == null)
				{
					return null;
				}
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.Parent:
					return this.Parent;
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
					return this.NavigateForward();
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
					return this.NavigateBackward();
				default:
					return null;
				}
			}

			// Token: 0x0600596B RID: 22891 RVA: 0x00178E61 File Offset: 0x00177061
			internal override bool IsPatternSupported(int patternId)
			{
				return patternId.Equals(10018) || patternId.Equals(10000);
			}

			// Token: 0x0600596C RID: 22892 RVA: 0x00178E80 File Offset: 0x00177080
			internal override object GetPropertyValue(int propertyId)
			{
				if (AccessibilityImprovements.Level3)
				{
					switch (propertyId)
					{
					case 30003:
						return 50034;
					case 30004:
					case 30006:
					case 30011:
					case 30012:
						goto IL_CB;
					case 30005:
						return this.Name;
					case 30007:
						return string.Empty;
					case 30008:
						break;
					case 30009:
						return (this.State & AccessibleStates.Focusable) == AccessibleStates.Focusable;
					case 30010:
						return base.Owner.DataGridView.Enabled;
					case 30013:
						return this.Help ?? string.Empty;
					default:
						if (propertyId != 30019)
						{
							if (propertyId != 30022)
							{
								goto IL_CB;
							}
							return (this.State & AccessibleStates.Offscreen) == AccessibleStates.Offscreen;
						}
						break;
					}
					return false;
				}
				IL_CB:
				return base.GetPropertyValue(propertyId);
			}
		}
	}
}
