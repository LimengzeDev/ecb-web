using System;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x02000210 RID: 528
	public class DataGridViewTopLeftHeaderCell : DataGridViewColumnHeaderCell
	{
		// Token: 0x0600201F RID: 8223 RVA: 0x000A07FD File Offset: 0x0009E9FD
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new DataGridViewTopLeftHeaderCell.DataGridViewTopLeftHeaderCellAccessibleObject(this);
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x000A0808 File Offset: 0x0009EA08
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
			if (base.DataGridView == null)
			{
				return Rectangle.Empty;
			}
			object value = this.GetValue(rowIndex);
			DataGridViewAdvancedBorderStyle advancedBorderStyle;
			DataGridViewElementStates cellState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out cellState, out rectangle);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, cellState, value, null, cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, true, false, false);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000A086C File Offset: 0x0009EA6C
		protected override Rectangle GetErrorIconBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
		{
			if (rowIndex != -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			if (base.DataGridView == null)
			{
				return Rectangle.Empty;
			}
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			DataGridViewAdvancedBorderStyle advancedBorderStyle;
			DataGridViewElementStates cellState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out cellState, out rectangle);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, cellState, null, this.GetErrorText(rowIndex), cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, false, true, false);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000A08CC File Offset: 0x0009EACC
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
			Rectangle rectangle = this.BorderWidths(base.DataGridView.AdjustedTopLeftHeaderBorderStyle);
			int borderAndPaddingWidths = rectangle.Left + rectangle.Width + cellStyle.Padding.Horizontal;
			int borderAndPaddingHeights = rectangle.Top + rectangle.Height + cellStyle.Padding.Vertical;
			TextFormatFlags flags = DataGridViewUtilities.ComputeTextFormatFlagsForCellStyleAlignment(base.DataGridView.RightToLeftInternal, cellStyle.Alignment, cellStyle.WrapMode);
			object obj = this.GetValue(rowIndex);
			if (!(obj is string))
			{
				obj = null;
			}
			return DataGridViewUtilities.GetPreferredRowHeaderSize(graphics, (string)obj, cellStyle, borderAndPaddingWidths, borderAndPaddingHeights, base.DataGridView.ShowCellErrors, false, constraintSize, flags);
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x000A09AC File Offset: 0x0009EBAC
		protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			this.PaintPrivate(graphics, clipBounds, cellBounds, rowIndex, cellState, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts, false, false, true);
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000A09E4 File Offset: 0x0009EBE4
		private Rectangle PaintPrivate(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts, bool computeContentBounds, bool computeErrorIconBounds, bool paint)
		{
			Rectangle result = Rectangle.Empty;
			Rectangle rectangle = cellBounds;
			Rectangle rectangle2 = this.BorderWidths(advancedBorderStyle);
			rectangle.Offset(rectangle2.X, rectangle2.Y);
			rectangle.Width -= rectangle2.Right;
			rectangle.Height -= rectangle2.Bottom;
			bool flag = (cellState & DataGridViewElementStates.Selected) > DataGridViewElementStates.None;
			if (paint && DataGridViewCell.PaintBackground(paintParts))
			{
				if (base.DataGridView.ApplyVisualStylesToHeaderCells)
				{
					int headerState = 1;
					if (base.ButtonState != ButtonState.Normal)
					{
						headerState = 3;
					}
					else if (base.DataGridView.MouseEnteredCellAddress.Y == rowIndex && base.DataGridView.MouseEnteredCellAddress.X == base.ColumnIndex)
					{
						headerState = 2;
					}
					rectangle.Inflate(16, 16);
					DataGridViewTopLeftHeaderCell.DataGridViewTopLeftHeaderCellRenderer.DrawHeader(graphics, rectangle, headerState);
					rectangle.Inflate(-16, -16);
				}
				else
				{
					SolidBrush cachedBrush = base.DataGridView.GetCachedBrush((DataGridViewCell.PaintSelectionBackground(paintParts) && flag) ? cellStyle.SelectionBackColor : cellStyle.BackColor);
					if (cachedBrush.Color.A == 255)
					{
						graphics.FillRectangle(cachedBrush, rectangle);
					}
				}
			}
			if (paint && DataGridViewCell.PaintBorder(paintParts))
			{
				this.PaintBorder(graphics, clipBounds, cellBounds, cellStyle, advancedBorderStyle);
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
			Rectangle cellValueBounds = rectangle;
			string text = formattedValue as string;
			rectangle.Offset(1, 1);
			rectangle.Width -= 3;
			rectangle.Height -= 2;
			if (rectangle.Width > 0 && rectangle.Height > 0 && !string.IsNullOrEmpty(text) && (paint || computeContentBounds))
			{
				Color foreColor;
				if (base.DataGridView.ApplyVisualStylesToHeaderCells)
				{
					foreColor = DataGridViewTopLeftHeaderCell.DataGridViewTopLeftHeaderCellRenderer.VisualStyleRenderer.GetColor(ColorProperty.TextColor);
				}
				else
				{
					foreColor = (flag ? cellStyle.SelectionForeColor : cellStyle.ForeColor);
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
						TextRenderer.DrawText(graphics, text, cellStyle.Font, rectangle, foreColor, textFormatFlags);
					}
				}
				else
				{
					result = DataGridViewUtilities.GetTextBounds(rectangle, text, textFormatFlags, cellStyle);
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

		// Token: 0x06002025 RID: 8229 RVA: 0x000A0D20 File Offset: 0x0009EF20
		protected override void PaintBorder(Graphics graphics, Rectangle clipBounds, Rectangle bounds, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			base.PaintBorder(graphics, clipBounds, bounds, cellStyle, advancedBorderStyle);
			if (!base.DataGridView.RightToLeftInternal && base.DataGridView.ApplyVisualStylesToHeaderCells)
			{
				if (base.DataGridView.AdvancedColumnHeadersBorderStyle.All == DataGridViewAdvancedCellBorderStyle.Inset)
				{
					Pen pen = null;
					Pen pen2 = null;
					base.GetContrastedPens(cellStyle.BackColor, ref pen, ref pen2);
					graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.X, bounds.Bottom - 1);
					graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.Right - 1, bounds.Y);
					return;
				}
				if (base.DataGridView.AdvancedColumnHeadersBorderStyle.All == DataGridViewAdvancedCellBorderStyle.Outset)
				{
					Pen pen3 = null;
					Pen pen4 = null;
					base.GetContrastedPens(cellStyle.BackColor, ref pen3, ref pen4);
					graphics.DrawLine(pen4, bounds.X, bounds.Y, bounds.X, bounds.Bottom - 1);
					graphics.DrawLine(pen4, bounds.X, bounds.Y, bounds.Right - 1, bounds.Y);
					return;
				}
				if (base.DataGridView.AdvancedColumnHeadersBorderStyle.All == DataGridViewAdvancedCellBorderStyle.InsetDouble)
				{
					Pen pen5 = null;
					Pen pen6 = null;
					base.GetContrastedPens(cellStyle.BackColor, ref pen5, ref pen6);
					graphics.DrawLine(pen5, bounds.X + 1, bounds.Y + 1, bounds.X + 1, bounds.Bottom - 1);
					graphics.DrawLine(pen5, bounds.X + 1, bounds.Y + 1, bounds.Right - 1, bounds.Y + 1);
				}
			}
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000A0ECB File Offset: 0x0009F0CB
		public override string ToString()
		{
			return "DataGridViewTopLeftHeaderCell";
		}

		// Token: 0x04000DDB RID: 3547
		private static readonly VisualStyleElement HeaderElement = VisualStyleElement.Header.Item.Normal;

		// Token: 0x04000DDC RID: 3548
		private const byte DATAGRIDVIEWTOPLEFTHEADERCELL_horizontalTextMarginLeft = 1;

		// Token: 0x04000DDD RID: 3549
		private const byte DATAGRIDVIEWTOPLEFTHEADERCELL_horizontalTextMarginRight = 2;

		// Token: 0x04000DDE RID: 3550
		private const byte DATAGRIDVIEWTOPLEFTHEADERCELL_verticalTextMargin = 1;

		// Token: 0x020005C0 RID: 1472
		private class DataGridViewTopLeftHeaderCellRenderer
		{
			// Token: 0x060059EA RID: 23018 RVA: 0x000027DB File Offset: 0x000009DB
			private DataGridViewTopLeftHeaderCellRenderer()
			{
			}

			// Token: 0x170015C8 RID: 5576
			// (get) Token: 0x060059EB RID: 23019 RVA: 0x0017AE5F File Offset: 0x0017905F
			public static VisualStyleRenderer VisualStyleRenderer
			{
				get
				{
					if (DataGridViewTopLeftHeaderCell.DataGridViewTopLeftHeaderCellRenderer.visualStyleRenderer == null)
					{
						DataGridViewTopLeftHeaderCell.DataGridViewTopLeftHeaderCellRenderer.visualStyleRenderer = new VisualStyleRenderer(DataGridViewTopLeftHeaderCell.HeaderElement);
					}
					return DataGridViewTopLeftHeaderCell.DataGridViewTopLeftHeaderCellRenderer.visualStyleRenderer;
				}
			}

			// Token: 0x060059EC RID: 23020 RVA: 0x0017AE7C File Offset: 0x0017907C
			public static void DrawHeader(Graphics g, Rectangle bounds, int headerState)
			{
				DataGridViewTopLeftHeaderCell.DataGridViewTopLeftHeaderCellRenderer.VisualStyleRenderer.SetParameters(DataGridViewTopLeftHeaderCell.HeaderElement.ClassName, DataGridViewTopLeftHeaderCell.HeaderElement.Part, headerState);
				DataGridViewTopLeftHeaderCell.DataGridViewTopLeftHeaderCellRenderer.VisualStyleRenderer.DrawBackground(g, bounds, Rectangle.Truncate(g.ClipBounds));
			}

			// Token: 0x0400394B RID: 14667
			private static VisualStyleRenderer visualStyleRenderer;
		}

		// Token: 0x020005C1 RID: 1473
		protected class DataGridViewTopLeftHeaderCellAccessibleObject : DataGridViewColumnHeaderCell.DataGridViewColumnHeaderCellAccessibleObject
		{
			// Token: 0x060059ED RID: 23021 RVA: 0x0017AEB4 File Offset: 0x001790B4
			public DataGridViewTopLeftHeaderCellAccessibleObject(DataGridViewTopLeftHeaderCell owner) : base(owner)
			{
			}

			// Token: 0x170015C9 RID: 5577
			// (get) Token: 0x060059EE RID: 23022 RVA: 0x0017AEC0 File Offset: 0x001790C0
			public override Rectangle Bounds
			{
				get
				{
					Rectangle cellDisplayRectangle = base.Owner.DataGridView.GetCellDisplayRectangle(-1, -1, false);
					return base.Owner.DataGridView.RectangleToScreen(cellDisplayRectangle);
				}
			}

			// Token: 0x170015CA RID: 5578
			// (get) Token: 0x060059EF RID: 23023 RVA: 0x0017AEF2 File Offset: 0x001790F2
			public override string DefaultAction
			{
				get
				{
					if (base.Owner.DataGridView.MultiSelect)
					{
						return SR.GetString("DataGridView_AccTopLeftColumnHeaderCellDefaultAction");
					}
					return string.Empty;
				}
			}

			// Token: 0x170015CB RID: 5579
			// (get) Token: 0x060059F0 RID: 23024 RVA: 0x0017AF18 File Offset: 0x00179118
			public override string Name
			{
				get
				{
					object value = base.Owner.Value;
					if (value != null && !(value is string))
					{
						return string.Empty;
					}
					string value2 = value as string;
					if (!string.IsNullOrEmpty(value2))
					{
						return string.Empty;
					}
					if (base.Owner.DataGridView == null)
					{
						return string.Empty;
					}
					if (base.Owner.DataGridView.RightToLeft == RightToLeft.No)
					{
						return SR.GetString("DataGridView_AccTopLeftColumnHeaderCellName");
					}
					return SR.GetString("DataGridView_AccTopLeftColumnHeaderCellNameRTL");
				}
			}

			// Token: 0x170015CC RID: 5580
			// (get) Token: 0x060059F1 RID: 23025 RVA: 0x0017AF94 File Offset: 0x00179194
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
					if (base.Owner.DataGridView.AreAllCellsSelected(false))
					{
						accessibleStates |= AccessibleStates.Selected;
					}
					return accessibleStates;
				}
			}

			// Token: 0x170015CD RID: 5581
			// (get) Token: 0x060059F2 RID: 23026 RVA: 0x00179701 File Offset: 0x00177901
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x060059F3 RID: 23027 RVA: 0x0017AFDC File Offset: 0x001791DC
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				base.Owner.DataGridView.SelectAll();
			}

			// Token: 0x060059F4 RID: 23028 RVA: 0x0017AFF0 File Offset: 0x001791F0
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override AccessibleObject Navigate(AccessibleNavigation navigationDirection)
			{
				switch (navigationDirection)
				{
				case AccessibleNavigation.Left:
					if (base.Owner.DataGridView.RightToLeft == RightToLeft.No)
					{
						return null;
					}
					return this.NavigateForward();
				case AccessibleNavigation.Right:
					if (base.Owner.DataGridView.RightToLeft == RightToLeft.No)
					{
						return this.NavigateForward();
					}
					return null;
				case AccessibleNavigation.Next:
					return this.NavigateForward();
				case AccessibleNavigation.Previous:
					return null;
				default:
					return null;
				}
			}

			// Token: 0x060059F5 RID: 23029 RVA: 0x0017B057 File Offset: 0x00179257
			private AccessibleObject NavigateForward()
			{
				if (base.Owner.DataGridView.Columns.GetColumnCount(DataGridViewElementStates.Visible) == 0)
				{
					return null;
				}
				return base.Owner.DataGridView.AccessibilityObject.GetChild(0).GetChild(1);
			}

			// Token: 0x060059F6 RID: 23030 RVA: 0x0017B090 File Offset: 0x00179290
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void Select(AccessibleSelection flags)
			{
				if (base.Owner == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewCellAccessibleObject_OwnerNotSet"));
				}
				if ((flags & AccessibleSelection.TakeFocus) == AccessibleSelection.TakeFocus)
				{
					base.Owner.DataGridView.FocusInternal();
					if (base.Owner.DataGridView.Columns.GetColumnCount(DataGridViewElementStates.Visible) > 0 && base.Owner.DataGridView.Rows.GetRowCount(DataGridViewElementStates.Visible) > 0)
					{
						DataGridViewRow dataGridViewRow = base.Owner.DataGridView.Rows[base.Owner.DataGridView.Rows.GetFirstRow(DataGridViewElementStates.Visible)];
						DataGridViewColumn firstColumn = base.Owner.DataGridView.Columns.GetFirstColumn(DataGridViewElementStates.Visible);
						base.Owner.DataGridView.SetCurrentCellAddressCoreInternal(firstColumn.Index, dataGridViewRow.Index, false, true, false);
					}
				}
				if ((flags & AccessibleSelection.AddSelection) == AccessibleSelection.AddSelection && base.Owner.DataGridView.MultiSelect)
				{
					base.Owner.DataGridView.SelectAll();
				}
				if ((flags & AccessibleSelection.RemoveSelection) == AccessibleSelection.RemoveSelection && (flags & AccessibleSelection.AddSelection) == AccessibleSelection.None)
				{
					base.Owner.DataGridView.ClearSelection();
				}
			}

			// Token: 0x060059F7 RID: 23031 RVA: 0x0017B1AC File Offset: 0x001793AC
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				DataGridView dataGridView = base.Owner.DataGridView;
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.Parent:
					return dataGridView.AccessibilityObject.GetChild(0);
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
					if (dataGridView.Columns.GetColumnCount(DataGridViewElementStates.Visible) == 0)
					{
						return null;
					}
					return this.NavigateForward();
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
					return null;
				default:
					return null;
				}
			}

			// Token: 0x060059F8 RID: 23032 RVA: 0x0017B204 File Offset: 0x00179404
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
					case 30008:
					case 30011:
					case 30012:
						goto IL_99;
					case 30005:
						return this.Name;
					case 30007:
						return string.Empty;
					case 30009:
						break;
					case 30010:
						return base.Owner.DataGridView.Enabled;
					case 30013:
						return this.Help ?? string.Empty;
					default:
						if (propertyId != 30019 && propertyId != 30022)
						{
							goto IL_99;
						}
						break;
					}
					return false;
				}
				IL_99:
				return base.GetPropertyValue(propertyId);
			}
		}
	}
}
