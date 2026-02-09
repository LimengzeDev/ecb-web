using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x0200020C RID: 524
	public class DataGridViewTextBoxCell : DataGridViewCell
	{
		// Token: 0x06001FDB RID: 8155 RVA: 0x0009F268 File Offset: 0x0009D468
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level1)
			{
				return new DataGridViewTextBoxCell.DataGridViewTextBoxCellAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001FDC RID: 8156 RVA: 0x0009F27E File Offset: 0x0009D47E
		// (set) Token: 0x06001FDD RID: 8157 RVA: 0x0009F295 File Offset: 0x0009D495
		private DataGridViewTextBoxEditingControl EditingTextBox
		{
			get
			{
				return (DataGridViewTextBoxEditingControl)base.Properties.GetObject(DataGridViewTextBoxCell.PropTextBoxCellEditingTextBox);
			}
			set
			{
				if (value != null || base.Properties.ContainsObject(DataGridViewTextBoxCell.PropTextBoxCellEditingTextBox))
				{
					base.Properties.SetObject(DataGridViewTextBoxCell.PropTextBoxCellEditingTextBox, value);
				}
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001FDE RID: 8158 RVA: 0x0009F2BD File Offset: 0x0009D4BD
		public override Type FormattedValueType
		{
			get
			{
				return DataGridViewTextBoxCell.defaultFormattedValueType;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001FDF RID: 8159 RVA: 0x0009F2C4 File Offset: 0x0009D4C4
		// (set) Token: 0x06001FE0 RID: 8160 RVA: 0x0009F2F0 File Offset: 0x0009D4F0
		[DefaultValue(32767)]
		public virtual int MaxInputLength
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(DataGridViewTextBoxCell.PropTextBoxCellMaxInputLength, out flag);
				if (flag)
				{
					return integer;
				}
				return 32767;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("MaxInputLength", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"MaxInputLength",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				base.Properties.SetInteger(DataGridViewTextBoxCell.PropTextBoxCellMaxInputLength, value);
				if (this.OwnsEditingTextBox(base.RowIndex))
				{
					this.EditingTextBox.MaxLength = value;
				}
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x0009F370 File Offset: 0x0009D570
		public override Type ValueType
		{
			get
			{
				Type valueType = base.ValueType;
				if (valueType != null)
				{
					return valueType;
				}
				return DataGridViewTextBoxCell.defaultValueType;
			}
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x0009F394 File Offset: 0x0009D594
		internal override void CacheEditingControl()
		{
			this.EditingTextBox = (base.DataGridView.EditingControl as DataGridViewTextBoxEditingControl);
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x0009F3AC File Offset: 0x0009D5AC
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewTextBoxCell dataGridViewTextBoxCell;
			if (type == DataGridViewTextBoxCell.cellType)
			{
				dataGridViewTextBoxCell = new DataGridViewTextBoxCell();
			}
			else
			{
				dataGridViewTextBoxCell = (DataGridViewTextBoxCell)Activator.CreateInstance(type);
			}
			base.CloneInternal(dataGridViewTextBoxCell);
			dataGridViewTextBoxCell.MaxInputLength = this.MaxInputLength;
			return dataGridViewTextBoxCell;
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x0009F3F8 File Offset: 0x0009D5F8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public override void DetachEditingControl()
		{
			DataGridView dataGridView = base.DataGridView;
			if (dataGridView == null || dataGridView.EditingControl == null)
			{
				throw new InvalidOperationException();
			}
			TextBox textBox = dataGridView.EditingControl as TextBox;
			if (textBox != null)
			{
				textBox.ClearUndo();
			}
			this.EditingTextBox = null;
			base.DetachEditingControl();
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x0009F440 File Offset: 0x0009D640
		private Rectangle GetAdjustedEditingControlBounds(Rectangle editingControlBounds, DataGridViewCellStyle cellStyle)
		{
			TextBox textBox = base.DataGridView.EditingControl as TextBox;
			int width = editingControlBounds.Width;
			if (textBox != null)
			{
				DataGridViewContentAlignment alignment = cellStyle.Alignment;
				if (alignment <= DataGridViewContentAlignment.MiddleCenter)
				{
					switch (alignment)
					{
					case DataGridViewContentAlignment.TopLeft:
						break;
					case DataGridViewContentAlignment.TopCenter:
						goto IL_EF;
					case (DataGridViewContentAlignment)3:
						goto IL_171;
					case DataGridViewContentAlignment.TopRight:
						goto IL_116;
					default:
						if (alignment != DataGridViewContentAlignment.MiddleLeft)
						{
							if (alignment != DataGridViewContentAlignment.MiddleCenter)
							{
								goto IL_171;
							}
							goto IL_EF;
						}
						break;
					}
				}
				else if (alignment <= DataGridViewContentAlignment.BottomLeft)
				{
					if (alignment == DataGridViewContentAlignment.MiddleRight)
					{
						goto IL_116;
					}
					if (alignment != DataGridViewContentAlignment.BottomLeft)
					{
						goto IL_171;
					}
				}
				else
				{
					if (alignment == DataGridViewContentAlignment.BottomCenter)
					{
						goto IL_EF;
					}
					if (alignment != DataGridViewContentAlignment.BottomRight)
					{
						goto IL_171;
					}
					goto IL_116;
				}
				if (base.DataGridView.RightToLeftInternal)
				{
					editingControlBounds.X++;
					editingControlBounds.Width = Math.Max(0, editingControlBounds.Width - 3 - 2);
					goto IL_171;
				}
				editingControlBounds.X += 3;
				editingControlBounds.Width = Math.Max(0, editingControlBounds.Width - 3 - 1);
				goto IL_171;
				IL_EF:
				editingControlBounds.X++;
				editingControlBounds.Width = Math.Max(0, editingControlBounds.Width - 3);
				goto IL_171;
				IL_116:
				if (base.DataGridView.RightToLeftInternal)
				{
					editingControlBounds.X += 3;
					editingControlBounds.Width = Math.Max(0, editingControlBounds.Width - 4);
				}
				else
				{
					editingControlBounds.X++;
					editingControlBounds.Width = Math.Max(0, editingControlBounds.Width - 4 - 1);
				}
				IL_171:
				alignment = cellStyle.Alignment;
				if (alignment > DataGridViewContentAlignment.MiddleCenter)
				{
					if (alignment <= DataGridViewContentAlignment.BottomLeft)
					{
						if (alignment == DataGridViewContentAlignment.MiddleRight)
						{
							goto IL_1EC;
						}
						if (alignment != DataGridViewContentAlignment.BottomLeft)
						{
							goto IL_217;
						}
					}
					else if (alignment != DataGridViewContentAlignment.BottomCenter && alignment != DataGridViewContentAlignment.BottomRight)
					{
						goto IL_217;
					}
					editingControlBounds.Height = Math.Max(0, editingControlBounds.Height - 1);
					goto IL_217;
				}
				if (alignment <= DataGridViewContentAlignment.TopRight)
				{
					if (alignment - DataGridViewContentAlignment.TopLeft > 1 && alignment != DataGridViewContentAlignment.TopRight)
					{
						goto IL_217;
					}
					editingControlBounds.Y += 2;
					editingControlBounds.Height = Math.Max(0, editingControlBounds.Height - 2);
					goto IL_217;
				}
				else if (alignment != DataGridViewContentAlignment.MiddleLeft && alignment != DataGridViewContentAlignment.MiddleCenter)
				{
					goto IL_217;
				}
				IL_1EC:
				int height = editingControlBounds.Height;
				editingControlBounds.Height = height + 1;
				IL_217:
				int num;
				if (cellStyle.WrapMode == DataGridViewTriState.False)
				{
					num = textBox.PreferredSize.Height;
				}
				else
				{
					string text = (string)((IDataGridViewEditingControl)textBox).GetEditingControlFormattedValue(DataGridViewDataErrorContexts.Formatting);
					if (string.IsNullOrEmpty(text))
					{
						text = " ";
					}
					TextFormatFlags flags = DataGridViewUtilities.ComputeTextFormatFlagsForCellStyleAlignment(base.DataGridView.RightToLeftInternal, cellStyle.Alignment, cellStyle.WrapMode);
					using (Graphics graphics = WindowsFormsUtils.CreateMeasurementGraphics())
					{
						num = DataGridViewCell.MeasureTextHeight(graphics, text, cellStyle.Font, width, flags);
					}
				}
				if (num < editingControlBounds.Height)
				{
					alignment = cellStyle.Alignment;
					if (alignment > DataGridViewContentAlignment.MiddleCenter)
					{
						if (alignment <= DataGridViewContentAlignment.BottomLeft)
						{
							if (alignment == DataGridViewContentAlignment.MiddleRight)
							{
								goto IL_2F9;
							}
							if (alignment != DataGridViewContentAlignment.BottomLeft)
							{
								return editingControlBounds;
							}
						}
						else if (alignment != DataGridViewContentAlignment.BottomCenter && alignment != DataGridViewContentAlignment.BottomRight)
						{
							return editingControlBounds;
						}
						editingControlBounds.Y += editingControlBounds.Height - num;
						return editingControlBounds;
					}
					if (alignment <= DataGridViewContentAlignment.TopRight)
					{
						if (alignment - DataGridViewContentAlignment.TopLeft > 1 && alignment != DataGridViewContentAlignment.TopRight)
						{
							return editingControlBounds;
						}
						return editingControlBounds;
					}
					else if (alignment != DataGridViewContentAlignment.MiddleLeft && alignment != DataGridViewContentAlignment.MiddleCenter)
					{
						return editingControlBounds;
					}
					IL_2F9:
					editingControlBounds.Y += (editingControlBounds.Height - num) / 2;
				}
			}
			return editingControlBounds;
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x0009F78C File Offset: 0x0009D98C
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
			DataGridViewElementStates cellState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out cellState, out rectangle);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, cellState, formattedValue, null, cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, true, false, false);
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x0009F800 File Offset: 0x0009DA00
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
			DataGridViewAdvancedBorderStyle advancedBorderStyle;
			DataGridViewElementStates cellState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out cellState, out rectangle);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, cellState, null, this.GetErrorText(rowIndex), cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, false, true, false);
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x0009F878 File Offset: 0x0009DA78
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
			string text = formattedValue as string;
			if (string.IsNullOrEmpty(text))
			{
				text = " ";
			}
			TextFormatFlags flags = DataGridViewUtilities.ComputeTextFormatFlagsForCellStyleAlignment(base.DataGridView.RightToLeftInternal, cellStyle.Alignment, cellStyle.WrapMode);
			Size result;
			if (cellStyle.WrapMode == DataGridViewTriState.True && text.Length > 1)
			{
				if (freeDimensionFromConstraint != DataGridViewFreeDimension.Height)
				{
					if (freeDimensionFromConstraint == DataGridViewFreeDimension.Width)
					{
						result = new Size(DataGridViewCell.MeasureTextWidth(graphics, text, cellStyle.Font, Math.Max(1, constraintSize.Height - num2 - 1 - 1), flags), 0);
					}
					else
					{
						result = DataGridViewCell.MeasureTextPreferredSize(graphics, text, cellStyle.Font, 5f, flags);
					}
				}
				else
				{
					result = new Size(0, DataGridViewCell.MeasureTextHeight(graphics, text, cellStyle.Font, Math.Max(1, constraintSize.Width - num), flags));
				}
			}
			else if (freeDimensionFromConstraint != DataGridViewFreeDimension.Height)
			{
				if (freeDimensionFromConstraint == DataGridViewFreeDimension.Width)
				{
					result = new Size(DataGridViewCell.MeasureTextSize(graphics, text, cellStyle.Font, flags).Width, 0);
				}
				else
				{
					result = DataGridViewCell.MeasureTextSize(graphics, text, cellStyle.Font, flags);
				}
			}
			else
			{
				result = new Size(0, DataGridViewCell.MeasureTextSize(graphics, text, cellStyle.Font, flags).Height);
			}
			if (freeDimensionFromConstraint != DataGridViewFreeDimension.Height)
			{
				result.Width += num;
				if (base.DataGridView.ShowCellErrors)
				{
					result.Width = Math.Max(result.Width, num + 8 + (int)DataGridViewCell.iconsWidth);
				}
			}
			if (freeDimensionFromConstraint != DataGridViewFreeDimension.Width)
			{
				int num3 = (cellStyle.WrapMode == DataGridViewTriState.True) ? 1 : 2;
				result.Height += num3 + 1 + num2;
				if (base.DataGridView.ShowCellErrors)
				{
					result.Height = Math.Max(result.Height, num2 + 8 + (int)DataGridViewCell.iconsHeight);
				}
			}
			return result;
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x0009FAB8 File Offset: 0x0009DCB8
		public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
		{
			base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
			TextBox textBox = base.DataGridView.EditingControl as TextBox;
			if (textBox != null)
			{
				textBox.BorderStyle = BorderStyle.None;
				textBox.AcceptsReturn = (textBox.Multiline = (dataGridViewCellStyle.WrapMode == DataGridViewTriState.True));
				textBox.MaxLength = this.MaxInputLength;
				string text = initialFormattedValue as string;
				if (text == null)
				{
					textBox.Text = string.Empty;
				}
				else
				{
					textBox.Text = text;
				}
				this.EditingTextBox = (base.DataGridView.EditingControl as DataGridViewTextBoxEditingControl);
			}
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x0009FB44 File Offset: 0x0009DD44
		public override bool KeyEntersEditMode(KeyEventArgs e)
		{
			return (((char.IsLetterOrDigit((char)e.KeyCode) && (e.KeyCode < Keys.F1 || e.KeyCode > Keys.F24)) || (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.Divide) || (e.KeyCode >= Keys.OemSemicolon && e.KeyCode <= Keys.OemBackslash) || (e.KeyCode == Keys.Space && !e.Shift)) && !e.Alt && !e.Control) || base.KeyEntersEditMode(e);
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x0009FBCF File Offset: 0x0009DDCF
		protected override void OnEnter(int rowIndex, bool throughMouseClick)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (throughMouseClick)
			{
				this.flagsState |= 1;
			}
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x0009FBEC File Offset: 0x0009DDEC
		protected override void OnLeave(int rowIndex, bool throughMouseClick)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			this.flagsState = (byte)((int)this.flagsState & -2);
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x0009FC08 File Offset: 0x0009DE08
		protected override void OnMouseClick(DataGridViewCellMouseEventArgs e)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			Point currentCellAddress = base.DataGridView.CurrentCellAddress;
			if (currentCellAddress.X == e.ColumnIndex && currentCellAddress.Y == e.RowIndex && e.Button == MouseButtons.Left)
			{
				if ((this.flagsState & 1) != 0)
				{
					this.flagsState = (byte)((int)this.flagsState & -2);
					return;
				}
				if (base.DataGridView.EditMode != DataGridViewEditMode.EditProgrammatically)
				{
					base.DataGridView.BeginEdit(true);
				}
			}
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x0009FC8B File Offset: 0x0009DE8B
		private bool OwnsEditingTextBox(int rowIndex)
		{
			return rowIndex != -1 && this.EditingTextBox != null && rowIndex == ((IDataGridViewEditingControl)this.EditingTextBox).EditingControlRowIndex;
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x0009FCAC File Offset: 0x0009DEAC
		protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			this.PaintPrivate(graphics, clipBounds, cellBounds, rowIndex, cellState, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts, false, false, true);
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x0009FCE4 File Offset: 0x0009DEE4
		private Rectangle PaintPrivate(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts, bool computeContentBounds, bool computeErrorIconBounds, bool paint)
		{
			Rectangle result = Rectangle.Empty;
			if (paint && DataGridViewCell.PaintBorder(paintParts))
			{
				this.PaintBorder(graphics, clipBounds, cellBounds, cellStyle, advancedBorderStyle);
			}
			Rectangle rectangle = this.BorderWidths(advancedBorderStyle);
			Rectangle rectangle2 = cellBounds;
			rectangle2.Offset(rectangle.X, rectangle.Y);
			rectangle2.Width -= rectangle.Right;
			rectangle2.Height -= rectangle.Bottom;
			Point currentCellAddress = base.DataGridView.CurrentCellAddress;
			bool flag = currentCellAddress.X == base.ColumnIndex && currentCellAddress.Y == rowIndex;
			bool flag2 = flag && base.DataGridView.EditingControl != null;
			bool flag3 = (cellState & DataGridViewElementStates.Selected) > DataGridViewElementStates.None;
			SolidBrush cachedBrush;
			if (DataGridViewCell.PaintSelectionBackground(paintParts) && flag3 && !flag2)
			{
				cachedBrush = base.DataGridView.GetCachedBrush(cellStyle.SelectionBackColor);
			}
			else
			{
				cachedBrush = base.DataGridView.GetCachedBrush(cellStyle.BackColor);
			}
			if (paint && DataGridViewCell.PaintBackground(paintParts) && cachedBrush.Color.A == 255 && rectangle2.Width > 0 && rectangle2.Height > 0)
			{
				graphics.FillRectangle(cachedBrush, rectangle2);
			}
			if (cellStyle.Padding != Padding.Empty)
			{
				if (base.DataGridView.RightToLeftInternal)
				{
					rectangle2.Offset(cellStyle.Padding.Right, cellStyle.Padding.Top);
				}
				else
				{
					rectangle2.Offset(cellStyle.Padding.Left, cellStyle.Padding.Top);
				}
				rectangle2.Width -= cellStyle.Padding.Horizontal;
				rectangle2.Height -= cellStyle.Padding.Vertical;
			}
			if (paint && flag && !flag2 && DataGridViewCell.PaintFocus(paintParts) && base.DataGridView.ShowFocusCues && base.DataGridView.Focused && rectangle2.Width > 0 && rectangle2.Height > 0)
			{
				ControlPaint.DrawFocusRectangle(graphics, rectangle2, Color.Empty, cachedBrush.Color);
			}
			Rectangle cellValueBounds = rectangle2;
			string text = formattedValue as string;
			if (text != null && ((paint && !flag2) || computeContentBounds))
			{
				int num = (cellStyle.WrapMode == DataGridViewTriState.True) ? 1 : 2;
				rectangle2.Offset(0, num);
				rectangle2.Width = rectangle2.Width;
				rectangle2.Height -= num + 1;
				if (rectangle2.Width > 0 && rectangle2.Height > 0)
				{
					TextFormatFlags textFormatFlags = DataGridViewUtilities.ComputeTextFormatFlagsForCellStyleAlignment(base.DataGridView.RightToLeftInternal, cellStyle.Alignment, cellStyle.WrapMode);
					if (paint)
					{
						if (DataGridViewCell.PaintContentForeground(paintParts))
						{
							if ((textFormatFlags & TextFormatFlags.SingleLine) != TextFormatFlags.Default)
							{
								textFormatFlags |= TextFormatFlags.EndEllipsis;
							}
							TextRenderer.DrawText(graphics, text, cellStyle.Font, rectangle2, flag3 ? cellStyle.SelectionForeColor : cellStyle.ForeColor, textFormatFlags);
						}
					}
					else
					{
						result = DataGridViewUtilities.GetTextBounds(rectangle2, text, textFormatFlags, cellStyle);
					}
				}
			}
			else if (computeErrorIconBounds && !string.IsNullOrEmpty(errorText))
			{
				result = base.ComputeErrorIconBounds(cellValueBounds);
			}
			if (base.DataGridView.ShowCellErrors && paint && DataGridViewCell.PaintErrorIcon(paintParts))
			{
				base.PaintErrorIcon(graphics, cellStyle, rowIndex, cellBounds, cellValueBounds, errorText);
			}
			return result;
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x000A0054 File Offset: 0x0009E254
		public override void PositionEditingControl(bool setLocation, bool setSize, Rectangle cellBounds, Rectangle cellClip, DataGridViewCellStyle cellStyle, bool singleVerticalBorderAdded, bool singleHorizontalBorderAdded, bool isFirstDisplayedColumn, bool isFirstDisplayedRow)
		{
			Rectangle editingControlBounds = this.PositionEditingPanel(cellBounds, cellClip, cellStyle, singleVerticalBorderAdded, singleHorizontalBorderAdded, isFirstDisplayedColumn, isFirstDisplayedRow);
			editingControlBounds = this.GetAdjustedEditingControlBounds(editingControlBounds, cellStyle);
			base.DataGridView.EditingControl.Location = new Point(editingControlBounds.X, editingControlBounds.Y);
			base.DataGridView.EditingControl.Size = new Size(editingControlBounds.Width, editingControlBounds.Height);
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x000A00C8 File Offset: 0x0009E2C8
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"DataGridViewTextBoxCell { ColumnIndex=",
				base.ColumnIndex.ToString(CultureInfo.CurrentCulture),
				", RowIndex=",
				base.RowIndex.ToString(CultureInfo.CurrentCulture),
				" }"
			});
		}

		// Token: 0x04000DC0 RID: 3520
		private static readonly int PropTextBoxCellMaxInputLength = PropertyStore.CreateKey();

		// Token: 0x04000DC1 RID: 3521
		private static readonly int PropTextBoxCellEditingTextBox = PropertyStore.CreateKey();

		// Token: 0x04000DC2 RID: 3522
		private const byte DATAGRIDVIEWTEXTBOXCELL_ignoreNextMouseClick = 1;

		// Token: 0x04000DC3 RID: 3523
		private const byte DATAGRIDVIEWTEXTBOXCELL_horizontalTextOffsetLeft = 3;

		// Token: 0x04000DC4 RID: 3524
		private const byte DATAGRIDVIEWTEXTBOXCELL_horizontalTextOffsetRight = 4;

		// Token: 0x04000DC5 RID: 3525
		private const byte DATAGRIDVIEWTEXTBOXCELL_horizontalTextMarginLeft = 0;

		// Token: 0x04000DC6 RID: 3526
		private const byte DATAGRIDVIEWTEXTBOXCELL_horizontalTextMarginRight = 0;

		// Token: 0x04000DC7 RID: 3527
		private const byte DATAGRIDVIEWTEXTBOXCELL_verticalTextOffsetTop = 2;

		// Token: 0x04000DC8 RID: 3528
		private const byte DATAGRIDVIEWTEXTBOXCELL_verticalTextOffsetBottom = 1;

		// Token: 0x04000DC9 RID: 3529
		private const byte DATAGRIDVIEWTEXTBOXCELL_verticalTextMarginTopWithWrapping = 1;

		// Token: 0x04000DCA RID: 3530
		private const byte DATAGRIDVIEWTEXTBOXCELL_verticalTextMarginTopWithoutWrapping = 2;

		// Token: 0x04000DCB RID: 3531
		private const byte DATAGRIDVIEWTEXTBOXCELL_verticalTextMarginBottom = 1;

		// Token: 0x04000DCC RID: 3532
		private const int DATAGRIDVIEWTEXTBOXCELL_maxInputLength = 32767;

		// Token: 0x04000DCD RID: 3533
		private byte flagsState;

		// Token: 0x04000DCE RID: 3534
		private static Type defaultFormattedValueType = typeof(string);

		// Token: 0x04000DCF RID: 3535
		private static Type defaultValueType = typeof(object);

		// Token: 0x04000DD0 RID: 3536
		private static Type cellType = typeof(DataGridViewTextBoxCell);

		// Token: 0x020005BF RID: 1471
		protected class DataGridViewTextBoxCellAccessibleObject : DataGridViewCell.DataGridViewCellAccessibleObject
		{
			// Token: 0x060059E7 RID: 23015 RVA: 0x00177402 File Offset: 0x00175602
			public DataGridViewTextBoxCellAccessibleObject(DataGridViewCell owner) : base(owner)
			{
			}

			// Token: 0x060059E8 RID: 23016 RVA: 0x0000E244 File Offset: 0x0000C444
			internal override bool IsIAccessibleExSupported()
			{
				return true;
			}

			// Token: 0x060059E9 RID: 23017 RVA: 0x0017AE43 File Offset: 0x00179043
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50004;
				}
				return base.GetPropertyValue(propertyID);
			}
		}
	}
}
