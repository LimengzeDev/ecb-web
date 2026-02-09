using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020001EE RID: 494
	public class DataGridViewImageCell : DataGridViewCell
	{
		// Token: 0x06001DED RID: 7661 RVA: 0x000945BE File Offset: 0x000927BE
		public DataGridViewImageCell() : this(false)
		{
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x000945C7 File Offset: 0x000927C7
		public DataGridViewImageCell(bool valueIsIcon)
		{
			if (valueIsIcon)
			{
				this.flags = 1;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x000945D9 File Offset: 0x000927D9
		public override object DefaultNewRowValue
		{
			get
			{
				if (DataGridViewImageCell.defaultTypeImage.IsAssignableFrom(this.ValueType))
				{
					return DataGridViewImageCell.ErrorBitmap;
				}
				if (DataGridViewImageCell.defaultTypeIcon.IsAssignableFrom(this.ValueType))
				{
					return DataGridViewImageCell.ErrorIcon;
				}
				return null;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x0009460C File Offset: 0x0009280C
		// (set) Token: 0x06001DF1 RID: 7665 RVA: 0x00094639 File Offset: 0x00092839
		[DefaultValue("")]
		public string Description
		{
			get
			{
				object @object = base.Properties.GetObject(DataGridViewImageCell.PropImageCellDescription);
				if (@object != null)
				{
					return (string)@object;
				}
				return string.Empty;
			}
			set
			{
				if (!string.IsNullOrEmpty(value) || base.Properties.ContainsObject(DataGridViewImageCell.PropImageCellDescription))
				{
					base.Properties.SetObject(DataGridViewImageCell.PropImageCellDescription, value);
				}
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x0000DE8C File Offset: 0x0000C08C
		public override Type EditType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x00094666 File Offset: 0x00092866
		internal static Bitmap ErrorBitmap
		{
			get
			{
				if (DataGridViewImageCell.errorBmp == null)
				{
					DataGridViewImageCell.errorBmp = new Bitmap(typeof(DataGridView), "ImageInError.bmp");
				}
				return DataGridViewImageCell.errorBmp;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x0009468D File Offset: 0x0009288D
		internal static Icon ErrorIcon
		{
			get
			{
				if (DataGridViewImageCell.errorIco == null)
				{
					DataGridViewImageCell.errorIco = new Icon(typeof(DataGridView), "IconInError.ico");
				}
				return DataGridViewImageCell.errorIco;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001DF5 RID: 7669 RVA: 0x000946B4 File Offset: 0x000928B4
		public override Type FormattedValueType
		{
			get
			{
				if (this.ValueIsIcon)
				{
					return DataGridViewImageCell.defaultTypeIcon;
				}
				return DataGridViewImageCell.defaultTypeImage;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x000946CC File Offset: 0x000928CC
		// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x000946F4 File Offset: 0x000928F4
		[DefaultValue(DataGridViewImageCellLayout.NotSet)]
		public DataGridViewImageCellLayout ImageLayout
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(DataGridViewImageCell.PropImageCellLayout, out flag);
				if (flag)
				{
					return (DataGridViewImageCellLayout)integer;
				}
				return DataGridViewImageCellLayout.Normal;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DataGridViewImageCellLayout));
				}
				if (this.ImageLayout != value)
				{
					base.Properties.SetInteger(DataGridViewImageCell.PropImageCellLayout, (int)value);
					base.OnCommonChange();
				}
			}
		}

		// Token: 0x17000703 RID: 1795
		// (set) Token: 0x06001DF8 RID: 7672 RVA: 0x00094747 File Offset: 0x00092947
		internal DataGridViewImageCellLayout ImageLayoutInternal
		{
			set
			{
				if (this.ImageLayout != value)
				{
					base.Properties.SetInteger(DataGridViewImageCell.PropImageCellLayout, (int)value);
				}
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x00094763 File Offset: 0x00092963
		// (set) Token: 0x06001DFA RID: 7674 RVA: 0x00094770 File Offset: 0x00092970
		[DefaultValue(false)]
		public bool ValueIsIcon
		{
			get
			{
				return (this.flags & 1) > 0;
			}
			set
			{
				if (this.ValueIsIcon != value)
				{
					this.ValueIsIconInternal = value;
					if (base.DataGridView != null)
					{
						if (base.RowIndex != -1)
						{
							base.DataGridView.InvalidateCell(this);
							return;
						}
						base.DataGridView.InvalidateColumnInternal(base.ColumnIndex);
					}
				}
			}
		}

		// Token: 0x17000705 RID: 1797
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x000947BC File Offset: 0x000929BC
		internal bool ValueIsIconInternal
		{
			set
			{
				if (this.ValueIsIcon != value)
				{
					if (value)
					{
						this.flags |= 1;
					}
					else
					{
						this.flags = (byte)((int)this.flags & -2);
					}
					if (base.DataGridView != null && base.RowIndex != -1 && base.DataGridView.NewRowIndex == base.RowIndex && !base.DataGridView.VirtualMode && ((value && base.Value == DataGridViewImageCell.ErrorBitmap) || (!value && base.Value == DataGridViewImageCell.ErrorIcon)))
					{
						base.Value = this.DefaultNewRowValue;
					}
				}
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x00094858 File Offset: 0x00092A58
		// (set) Token: 0x06001DFD RID: 7677 RVA: 0x0009488A File Offset: 0x00092A8A
		public override Type ValueType
		{
			get
			{
				Type valueType = base.ValueType;
				if (valueType != null)
				{
					return valueType;
				}
				if (this.ValueIsIcon)
				{
					return DataGridViewImageCell.defaultTypeIcon;
				}
				return DataGridViewImageCell.defaultTypeImage;
			}
			set
			{
				base.ValueType = value;
				this.ValueIsIcon = (value != null && DataGridViewImageCell.defaultTypeIcon.IsAssignableFrom(value));
			}
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x000948B0 File Offset: 0x00092AB0
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewImageCell dataGridViewImageCell;
			if (type == DataGridViewImageCell.cellType)
			{
				dataGridViewImageCell = new DataGridViewImageCell();
			}
			else
			{
				dataGridViewImageCell = (DataGridViewImageCell)Activator.CreateInstance(type);
			}
			base.CloneInternal(dataGridViewImageCell);
			dataGridViewImageCell.ValueIsIconInternal = this.ValueIsIcon;
			dataGridViewImageCell.Description = this.Description;
			dataGridViewImageCell.ImageLayoutInternal = this.ImageLayout;
			return dataGridViewImageCell;
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x00094911 File Offset: 0x00092B11
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new DataGridViewImageCell.DataGridViewImageCellAccessibleObject(this);
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x0009491C File Offset: 0x00092B1C
		protected override Rectangle GetContentBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			if (base.DataGridView == null || rowIndex < 0 || base.OwningColumn == null)
			{
				return Rectangle.Empty;
			}
			object value = this.GetValue(rowIndex);
			object formattedValue = this.GetFormattedValue(value, rowIndex, ref cellStyle, null, null, DataGridViewDataErrorContexts.Formatting);
			DataGridViewAdvancedBorderStyle advancedBorderStyle;
			DataGridViewElementStates elementState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out elementState, out rectangle);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, elementState, formattedValue, null, cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, true, false, false);
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x00094990 File Offset: 0x00092B90
		protected override Rectangle GetErrorIconBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			if (base.DataGridView == null || rowIndex < 0 || base.OwningColumn == null || !base.DataGridView.ShowCellErrors || string.IsNullOrEmpty(this.GetErrorText(rowIndex)))
			{
				return Rectangle.Empty;
			}
			object value = this.GetValue(rowIndex);
			object formattedValue = this.GetFormattedValue(value, rowIndex, ref cellStyle, null, null, DataGridViewDataErrorContexts.Formatting);
			DataGridViewAdvancedBorderStyle advancedBorderStyle;
			DataGridViewElementStates elementState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out elementState, out rectangle);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, elementState, formattedValue, this.GetErrorText(rowIndex), cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, false, true, false);
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x00094A24 File Offset: 0x00092C24
		protected override object GetFormattedValue(object value, int rowIndex, ref DataGridViewCellStyle cellStyle, TypeConverter valueTypeConverter, TypeConverter formattedValueTypeConverter, DataGridViewDataErrorContexts context)
		{
			if ((context & DataGridViewDataErrorContexts.ClipboardContent) != (DataGridViewDataErrorContexts)0)
			{
				return this.Description;
			}
			object formattedValue = base.GetFormattedValue(value, rowIndex, ref cellStyle, valueTypeConverter, formattedValueTypeConverter, context);
			if (formattedValue == null && cellStyle.NullValue == null)
			{
				return null;
			}
			if (this.ValueIsIcon)
			{
				Icon icon = formattedValue as Icon;
				if (icon == null)
				{
					icon = DataGridViewImageCell.ErrorIcon;
				}
				return icon;
			}
			Image image = formattedValue as Image;
			if (image == null)
			{
				image = DataGridViewImageCell.ErrorBitmap;
			}
			return image;
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x00094A8C File Offset: 0x00092C8C
		protected override Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize)
		{
			if (base.DataGridView == null)
			{
				return new Size(-1, -1);
			}
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			Rectangle stdBorderWidths = base.StdBorderWidths;
			int num = stdBorderWidths.Left + stdBorderWidths.Width + cellStyle.Padding.Horizontal;
			int num2 = stdBorderWidths.Top + stdBorderWidths.Height + cellStyle.Padding.Vertical;
			DataGridViewFreeDimension freeDimensionFromConstraint = DataGridViewCell.GetFreeDimensionFromConstraint(constraintSize);
			object formattedValue = base.GetFormattedValue(rowIndex, ref cellStyle, DataGridViewDataErrorContexts.Formatting | DataGridViewDataErrorContexts.PreferredSize);
			Image image = formattedValue as Image;
			Icon icon = null;
			if (image == null)
			{
				icon = (formattedValue as Icon);
			}
			Size empty;
			if (freeDimensionFromConstraint == DataGridViewFreeDimension.Height && this.ImageLayout == DataGridViewImageCellLayout.Zoom)
			{
				if (image != null || icon != null)
				{
					if (image != null)
					{
						int num3 = constraintSize.Width - num;
						if (num3 <= 0 || image.Width == 0)
						{
							empty = Size.Empty;
						}
						else
						{
							empty = new Size(0, Math.Min(image.Height, decimal.ToInt32(image.Height * num3 / image.Width)));
						}
					}
					else
					{
						int num4 = constraintSize.Width - num;
						if (num4 <= 0 || icon.Width == 0)
						{
							empty = Size.Empty;
						}
						else
						{
							empty = new Size(0, Math.Min(icon.Height, decimal.ToInt32(icon.Height * num4 / icon.Width)));
						}
					}
				}
				else
				{
					empty = new Size(0, 1);
				}
			}
			else if (freeDimensionFromConstraint == DataGridViewFreeDimension.Width && this.ImageLayout == DataGridViewImageCellLayout.Zoom)
			{
				if (image != null || icon != null)
				{
					if (image != null)
					{
						int num5 = constraintSize.Height - num2;
						if (num5 <= 0 || image.Height == 0)
						{
							empty = Size.Empty;
						}
						else
						{
							empty = new Size(Math.Min(image.Width, decimal.ToInt32(image.Width * num5 / image.Height)), 0);
						}
					}
					else
					{
						int num6 = constraintSize.Height - num2;
						if (num6 <= 0 || icon.Height == 0)
						{
							empty = Size.Empty;
						}
						else
						{
							empty = new Size(Math.Min(icon.Width, decimal.ToInt32(icon.Width * num6 / icon.Height)), 0);
						}
					}
				}
				else
				{
					empty = new Size(1, 0);
				}
			}
			else
			{
				if (image != null)
				{
					empty = new Size(image.Width, image.Height);
				}
				else if (icon != null)
				{
					empty = new Size(icon.Width, icon.Height);
				}
				else
				{
					empty = new Size(1, 1);
				}
				if (freeDimensionFromConstraint == DataGridViewFreeDimension.Height)
				{
					empty.Width = 0;
				}
				else if (freeDimensionFromConstraint == DataGridViewFreeDimension.Width)
				{
					empty.Height = 0;
				}
			}
			if (freeDimensionFromConstraint != DataGridViewFreeDimension.Height)
			{
				empty.Width += num;
				if (base.DataGridView.ShowCellErrors)
				{
					empty.Width = Math.Max(empty.Width, num + 8 + (int)DataGridViewCell.iconsWidth);
				}
			}
			if (freeDimensionFromConstraint != DataGridViewFreeDimension.Width)
			{
				empty.Height += num2;
				if (base.DataGridView.ShowCellErrors)
				{
					empty.Height = Math.Max(empty.Height, num2 + 8 + (int)DataGridViewCell.iconsHeight);
				}
			}
			return empty;
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x00094E0C File Offset: 0x0009300C
		protected override object GetValue(int rowIndex)
		{
			object value = base.GetValue(rowIndex);
			if (value == null)
			{
				DataGridViewImageColumn dataGridViewImageColumn = base.OwningColumn as DataGridViewImageColumn;
				if (dataGridViewImageColumn != null)
				{
					if (DataGridViewImageCell.defaultTypeImage.IsAssignableFrom(this.ValueType))
					{
						Image image = dataGridViewImageColumn.Image;
						if (image != null)
						{
							return image;
						}
					}
					else if (DataGridViewImageCell.defaultTypeIcon.IsAssignableFrom(this.ValueType))
					{
						Icon icon = dataGridViewImageColumn.Icon;
						if (icon != null)
						{
							return icon;
						}
					}
				}
			}
			return value;
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x00094E70 File Offset: 0x00093070
		private Rectangle ImgBounds(Rectangle bounds, int imgWidth, int imgHeight, DataGridViewImageCellLayout imageLayout, DataGridViewCellStyle cellStyle)
		{
			Rectangle empty = Rectangle.Empty;
			if (imageLayout > DataGridViewImageCellLayout.Normal)
			{
				if (imageLayout == DataGridViewImageCellLayout.Zoom)
				{
					if (imgWidth * bounds.Height < imgHeight * bounds.Width)
					{
						empty = new Rectangle(bounds.X, bounds.Y, decimal.ToInt32(imgWidth * bounds.Height / imgHeight), bounds.Height);
					}
					else
					{
						empty = new Rectangle(bounds.X, bounds.Y, bounds.Width, decimal.ToInt32(imgHeight * bounds.Width / imgWidth));
					}
				}
			}
			else
			{
				empty = new Rectangle(bounds.X, bounds.Y, imgWidth, imgHeight);
			}
			DataGridViewContentAlignment alignment;
			if (base.DataGridView.RightToLeftInternal)
			{
				alignment = cellStyle.Alignment;
				if (alignment <= DataGridViewContentAlignment.MiddleLeft)
				{
					if (alignment != DataGridViewContentAlignment.TopLeft)
					{
						if (alignment != DataGridViewContentAlignment.TopRight)
						{
							if (alignment == DataGridViewContentAlignment.MiddleLeft)
							{
								empty.X = bounds.Right - empty.Width;
							}
						}
						else
						{
							empty.X = bounds.X;
						}
					}
					else
					{
						empty.X = bounds.Right - empty.Width;
					}
				}
				else if (alignment != DataGridViewContentAlignment.MiddleRight)
				{
					if (alignment != DataGridViewContentAlignment.BottomLeft)
					{
						if (alignment == DataGridViewContentAlignment.BottomRight)
						{
							empty.X = bounds.X;
						}
					}
					else
					{
						empty.X = bounds.Right - empty.Width;
					}
				}
				else
				{
					empty.X = bounds.X;
				}
			}
			else
			{
				alignment = cellStyle.Alignment;
				if (alignment <= DataGridViewContentAlignment.MiddleLeft)
				{
					if (alignment != DataGridViewContentAlignment.TopLeft)
					{
						if (alignment != DataGridViewContentAlignment.TopRight)
						{
							if (alignment == DataGridViewContentAlignment.MiddleLeft)
							{
								empty.X = bounds.X;
							}
						}
						else
						{
							empty.X = bounds.Right - empty.Width;
						}
					}
					else
					{
						empty.X = bounds.X;
					}
				}
				else if (alignment != DataGridViewContentAlignment.MiddleRight)
				{
					if (alignment != DataGridViewContentAlignment.BottomLeft)
					{
						if (alignment == DataGridViewContentAlignment.BottomRight)
						{
							empty.X = bounds.Right - empty.Width;
						}
					}
					else
					{
						empty.X = bounds.X;
					}
				}
				else
				{
					empty.X = bounds.Right - empty.Width;
				}
			}
			alignment = cellStyle.Alignment;
			if (alignment == DataGridViewContentAlignment.TopCenter || alignment == DataGridViewContentAlignment.MiddleCenter || alignment == DataGridViewContentAlignment.BottomCenter)
			{
				empty.X = bounds.X + (bounds.Width - empty.Width) / 2;
			}
			alignment = cellStyle.Alignment;
			if (alignment > DataGridViewContentAlignment.MiddleCenter)
			{
				if (alignment <= DataGridViewContentAlignment.BottomLeft)
				{
					if (alignment == DataGridViewContentAlignment.MiddleRight)
					{
						goto IL_2E7;
					}
					if (alignment != DataGridViewContentAlignment.BottomLeft)
					{
						return empty;
					}
				}
				else if (alignment != DataGridViewContentAlignment.BottomCenter && alignment != DataGridViewContentAlignment.BottomRight)
				{
					return empty;
				}
				empty.Y = bounds.Bottom - empty.Height;
				return empty;
			}
			if (alignment <= DataGridViewContentAlignment.TopRight)
			{
				if (alignment - DataGridViewContentAlignment.TopLeft > 1 && alignment != DataGridViewContentAlignment.TopRight)
				{
					return empty;
				}
				empty.Y = bounds.Y;
				return empty;
			}
			else if (alignment != DataGridViewContentAlignment.MiddleLeft && alignment != DataGridViewContentAlignment.MiddleCenter)
			{
				return empty;
			}
			IL_2E7:
			empty.Y = bounds.Y + (bounds.Height - empty.Height) / 2;
			return empty;
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x000951A0 File Offset: 0x000933A0
		protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates elementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			this.PaintPrivate(graphics, clipBounds, cellBounds, rowIndex, elementState, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts, false, false, true);
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x000951D8 File Offset: 0x000933D8
		private Rectangle PaintPrivate(Graphics g, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates elementState, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts, bool computeContentBounds, bool computeErrorIconBounds, bool paint)
		{
			if (paint && DataGridViewCell.PaintBorder(paintParts))
			{
				this.PaintBorder(g, clipBounds, cellBounds, cellStyle, advancedBorderStyle);
			}
			Rectangle rectangle = cellBounds;
			Rectangle rectangle2 = this.BorderWidths(advancedBorderStyle);
			rectangle.Offset(rectangle2.X, rectangle2.Y);
			rectangle.Width -= rectangle2.Right;
			rectangle.Height -= rectangle2.Bottom;
			Rectangle result;
			if (rectangle.Width > 0 && rectangle.Height > 0 && (paint || computeContentBounds))
			{
				Rectangle rectangle3 = rectangle;
				if (cellStyle.Padding != Padding.Empty)
				{
					if (base.DataGridView.RightToLeftInternal)
					{
						rectangle3.Offset(cellStyle.Padding.Right, cellStyle.Padding.Top);
					}
					else
					{
						rectangle3.Offset(cellStyle.Padding.Left, cellStyle.Padding.Top);
					}
					rectangle3.Width -= cellStyle.Padding.Horizontal;
					rectangle3.Height -= cellStyle.Padding.Vertical;
				}
				bool flag = (elementState & DataGridViewElementStates.Selected) > DataGridViewElementStates.None;
				SolidBrush cachedBrush = base.DataGridView.GetCachedBrush((DataGridViewCell.PaintSelectionBackground(paintParts) && flag) ? cellStyle.SelectionBackColor : cellStyle.BackColor);
				if (rectangle3.Width > 0 && rectangle3.Height > 0)
				{
					Image image = formattedValue as Image;
					Icon icon = null;
					if (image == null)
					{
						icon = (formattedValue as Icon);
					}
					if (icon != null || image != null)
					{
						DataGridViewImageCellLayout dataGridViewImageCellLayout = this.ImageLayout;
						if (dataGridViewImageCellLayout == DataGridViewImageCellLayout.NotSet)
						{
							if (base.OwningColumn is DataGridViewImageColumn)
							{
								dataGridViewImageCellLayout = ((DataGridViewImageColumn)base.OwningColumn).ImageLayout;
							}
							else
							{
								dataGridViewImageCellLayout = DataGridViewImageCellLayout.Normal;
							}
						}
						if (dataGridViewImageCellLayout == DataGridViewImageCellLayout.Stretch)
						{
							if (paint)
							{
								if (DataGridViewCell.PaintBackground(paintParts))
								{
									DataGridViewCell.PaintPadding(g, rectangle, cellStyle, cachedBrush, base.DataGridView.RightToLeftInternal);
								}
								if (DataGridViewCell.PaintContentForeground(paintParts))
								{
									if (image != null)
									{
										ImageAttributes imageAttributes = new ImageAttributes();
										imageAttributes.SetWrapMode(WrapMode.TileFlipXY);
										g.DrawImage(image, rectangle3, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttributes);
										imageAttributes.Dispose();
									}
									else
									{
										g.DrawIcon(icon, rectangle3);
									}
								}
							}
							result = rectangle3;
						}
						else
						{
							Rectangle rectangle4 = this.ImgBounds(rectangle3, (image == null) ? icon.Width : image.Width, (image == null) ? icon.Height : image.Height, dataGridViewImageCellLayout, cellStyle);
							result = rectangle4;
							if (paint)
							{
								if (DataGridViewCell.PaintBackground(paintParts) && cachedBrush.Color.A == 255)
								{
									g.FillRectangle(cachedBrush, rectangle);
								}
								if (DataGridViewCell.PaintContentForeground(paintParts))
								{
									Region clip = g.Clip;
									g.SetClip(Rectangle.Intersect(Rectangle.Intersect(rectangle4, rectangle3), Rectangle.Truncate(g.VisibleClipBounds)));
									if (image != null)
									{
										g.DrawImage(image, rectangle4);
									}
									else
									{
										g.DrawIconUnstretched(icon, rectangle4);
									}
									g.Clip = clip;
								}
							}
						}
					}
					else
					{
						if (paint && DataGridViewCell.PaintBackground(paintParts) && cachedBrush.Color.A == 255)
						{
							g.FillRectangle(cachedBrush, rectangle);
						}
						result = Rectangle.Empty;
					}
				}
				else
				{
					if (paint && DataGridViewCell.PaintBackground(paintParts) && cachedBrush.Color.A == 255)
					{
						g.FillRectangle(cachedBrush, rectangle);
					}
					result = Rectangle.Empty;
				}
				Point currentCellAddress = base.DataGridView.CurrentCellAddress;
				if (paint && DataGridViewCell.PaintFocus(paintParts) && currentCellAddress.X == base.ColumnIndex && currentCellAddress.Y == rowIndex && base.DataGridView.ShowFocusCues && base.DataGridView.Focused)
				{
					ControlPaint.DrawFocusRectangle(g, rectangle, Color.Empty, cachedBrush.Color);
				}
				if (base.DataGridView.ShowCellErrors && paint && DataGridViewCell.PaintErrorIcon(paintParts))
				{
					base.PaintErrorIcon(g, cellStyle, rowIndex, cellBounds, rectangle, errorText);
				}
			}
			else if (computeErrorIconBounds)
			{
				if (!string.IsNullOrEmpty(errorText))
				{
					result = base.ComputeErrorIconBounds(rectangle);
				}
				else
				{
					result = Rectangle.Empty;
				}
			}
			else
			{
				result = Rectangle.Empty;
			}
			return result;
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x00095610 File Offset: 0x00093810
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"DataGridViewImageCell { ColumnIndex=",
				base.ColumnIndex.ToString(CultureInfo.CurrentCulture),
				", RowIndex=",
				base.RowIndex.ToString(CultureInfo.CurrentCulture),
				" }"
			});
		}

		// Token: 0x04000D2F RID: 3375
		private static ColorMap[] colorMap = new ColorMap[]
		{
			new ColorMap()
		};

		// Token: 0x04000D30 RID: 3376
		private static readonly int PropImageCellDescription = PropertyStore.CreateKey();

		// Token: 0x04000D31 RID: 3377
		private static readonly int PropImageCellLayout = PropertyStore.CreateKey();

		// Token: 0x04000D32 RID: 3378
		private static Type defaultTypeImage = typeof(Image);

		// Token: 0x04000D33 RID: 3379
		private static Type defaultTypeIcon = typeof(Icon);

		// Token: 0x04000D34 RID: 3380
		private static Type cellType = typeof(DataGridViewImageCell);

		// Token: 0x04000D35 RID: 3381
		private static Bitmap errorBmp = null;

		// Token: 0x04000D36 RID: 3382
		private static Icon errorIco = null;

		// Token: 0x04000D37 RID: 3383
		private const byte DATAGRIDVIEWIMAGECELL_valueIsIcon = 1;

		// Token: 0x04000D38 RID: 3384
		private byte flags;

		// Token: 0x020005B6 RID: 1462
		protected class DataGridViewImageCellAccessibleObject : DataGridViewCell.DataGridViewCellAccessibleObject
		{
			// Token: 0x06005998 RID: 22936 RVA: 0x00177402 File Offset: 0x00175602
			public DataGridViewImageCellAccessibleObject(DataGridViewCell owner) : base(owner)
			{
			}

			// Token: 0x170015AA RID: 5546
			// (get) Token: 0x06005999 RID: 22937 RVA: 0x00179701 File Offset: 0x00177901
			public override string DefaultAction
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x170015AB RID: 5547
			// (get) Token: 0x0600599A RID: 22938 RVA: 0x00179708 File Offset: 0x00177908
			public override string Description
			{
				get
				{
					DataGridViewImageCell dataGridViewImageCell = base.Owner as DataGridViewImageCell;
					if (dataGridViewImageCell != null)
					{
						return dataGridViewImageCell.Description;
					}
					return null;
				}
			}

			// Token: 0x170015AC RID: 5548
			// (get) Token: 0x0600599B RID: 22939 RVA: 0x0017972C File Offset: 0x0017792C
			// (set) Token: 0x0600599C RID: 22940 RVA: 0x0000704A File Offset: 0x0000524A
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return base.Value;
				}
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				set
				{
				}
			}

			// Token: 0x0600599D RID: 22941 RVA: 0x00179734 File Offset: 0x00177934
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				if (AccessibilityImprovements.Level3)
				{
					DataGridViewImageCell dataGridViewImageCell = (DataGridViewImageCell)base.Owner;
					DataGridView dataGridView = dataGridViewImageCell.DataGridView;
					if (dataGridView != null && dataGridViewImageCell.RowIndex != -1 && dataGridViewImageCell.OwningColumn != null && dataGridViewImageCell.OwningRow != null)
					{
						dataGridView.OnCellContentClickInternal(new DataGridViewCellEventArgs(dataGridViewImageCell.ColumnIndex, dataGridViewImageCell.RowIndex));
					}
				}
			}

			// Token: 0x0600599E RID: 22942 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public override int GetChildCount()
			{
				return 0;
			}

			// Token: 0x0600599F RID: 22943 RVA: 0x00177492 File Offset: 0x00175692
			internal override bool IsIAccessibleExSupported()
			{
				return AccessibilityImprovements.Level2 || base.IsIAccessibleExSupported();
			}

			// Token: 0x060059A0 RID: 22944 RVA: 0x0017978E File Offset: 0x0017798E
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50006;
				}
				if (AccessibilityImprovements.Level3 && propertyID == 30031)
				{
					return true;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x060059A1 RID: 22945 RVA: 0x001797C0 File Offset: 0x001779C0
			internal override bool IsPatternSupported(int patternId)
			{
				return (AccessibilityImprovements.Level3 && patternId == 10000) || base.IsPatternSupported(patternId);
			}
		}
	}
}
