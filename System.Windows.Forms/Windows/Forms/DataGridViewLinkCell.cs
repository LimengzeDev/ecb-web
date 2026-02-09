using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020001F4 RID: 500
	public class DataGridViewLinkCell : DataGridViewCell
	{
		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x00095F78 File Offset: 0x00094178
		// (set) Token: 0x06001E37 RID: 7735 RVA: 0x00095FC8 File Offset: 0x000941C8
		public Color ActiveLinkColor
		{
			get
			{
				if (base.Properties.ContainsObject(DataGridViewLinkCell.PropLinkCellActiveLinkColor))
				{
					return (Color)base.Properties.GetObject(DataGridViewLinkCell.PropLinkCellActiveLinkColor);
				}
				if (SystemInformation.HighContrast && AccessibilityImprovements.Level2)
				{
					return this.HighContrastLinkColor;
				}
				return LinkUtilities.IEActiveLinkColor;
			}
			set
			{
				if (!value.Equals(this.ActiveLinkColor))
				{
					base.Properties.SetObject(DataGridViewLinkCell.PropLinkCellActiveLinkColor, value);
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

		// Token: 0x17000716 RID: 1814
		// (set) Token: 0x06001E38 RID: 7736 RVA: 0x00096034 File Offset: 0x00094234
		internal Color ActiveLinkColorInternal
		{
			set
			{
				if (!value.Equals(this.ActiveLinkColor))
				{
					base.Properties.SetObject(DataGridViewLinkCell.PropLinkCellActiveLinkColor, value);
				}
			}
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x00096068 File Offset: 0x00094268
		private bool ShouldSerializeActiveLinkColor()
		{
			if (SystemInformation.HighContrast && AccessibilityImprovements.Level2)
			{
				return !this.ActiveLinkColor.Equals(SystemColors.HotTrack);
			}
			return !this.ActiveLinkColor.Equals(LinkUtilities.IEActiveLinkColor);
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x0000DE8C File Offset: 0x0000C08C
		public override Type EditType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x000960C6 File Offset: 0x000942C6
		public override Type FormattedValueType
		{
			get
			{
				return DataGridViewLinkCell.defaultFormattedValueType;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x000960D0 File Offset: 0x000942D0
		// (set) Token: 0x06001E3D RID: 7741 RVA: 0x000960F8 File Offset: 0x000942F8
		[DefaultValue(LinkBehavior.SystemDefault)]
		public LinkBehavior LinkBehavior
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(DataGridViewLinkCell.PropLinkCellLinkBehavior, out flag);
				if (flag)
				{
					return (LinkBehavior)integer;
				}
				return LinkBehavior.SystemDefault;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(LinkBehavior));
				}
				if (value != this.LinkBehavior)
				{
					base.Properties.SetInteger(DataGridViewLinkCell.PropLinkCellLinkBehavior, (int)value);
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

		// Token: 0x1700071A RID: 1818
		// (set) Token: 0x06001E3E RID: 7742 RVA: 0x00096174 File Offset: 0x00094374
		internal LinkBehavior LinkBehaviorInternal
		{
			set
			{
				if (value != this.LinkBehavior)
				{
					base.Properties.SetInteger(DataGridViewLinkCell.PropLinkCellLinkBehavior, (int)value);
				}
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x00096190 File Offset: 0x00094390
		// (set) Token: 0x06001E40 RID: 7744 RVA: 0x000961E0 File Offset: 0x000943E0
		public Color LinkColor
		{
			get
			{
				if (base.Properties.ContainsObject(DataGridViewLinkCell.PropLinkCellLinkColor))
				{
					return (Color)base.Properties.GetObject(DataGridViewLinkCell.PropLinkCellLinkColor);
				}
				if (SystemInformation.HighContrast && AccessibilityImprovements.Level2)
				{
					return this.HighContrastLinkColor;
				}
				return LinkUtilities.IELinkColor;
			}
			set
			{
				if (!value.Equals(this.LinkColor))
				{
					base.Properties.SetObject(DataGridViewLinkCell.PropLinkCellLinkColor, value);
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

		// Token: 0x1700071C RID: 1820
		// (set) Token: 0x06001E41 RID: 7745 RVA: 0x0009624C File Offset: 0x0009444C
		internal Color LinkColorInternal
		{
			set
			{
				if (!value.Equals(this.LinkColor))
				{
					base.Properties.SetObject(DataGridViewLinkCell.PropLinkCellLinkColor, value);
				}
			}
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x00096280 File Offset: 0x00094480
		private bool ShouldSerializeLinkColor()
		{
			if (SystemInformation.HighContrast && AccessibilityImprovements.Level2)
			{
				return !this.LinkColor.Equals(SystemColors.HotTrack);
			}
			return !this.LinkColor.Equals(LinkUtilities.IELinkColor);
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x000962E0 File Offset: 0x000944E0
		// (set) Token: 0x06001E44 RID: 7748 RVA: 0x00096306 File Offset: 0x00094506
		private LinkState LinkState
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(DataGridViewLinkCell.PropLinkCellLinkState, out flag);
				if (flag)
				{
					return (LinkState)integer;
				}
				return LinkState.Normal;
			}
			set
			{
				if (this.LinkState != value)
				{
					base.Properties.SetInteger(DataGridViewLinkCell.PropLinkCellLinkState, (int)value);
				}
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001E45 RID: 7749 RVA: 0x00096322 File Offset: 0x00094522
		// (set) Token: 0x06001E46 RID: 7750 RVA: 0x00096334 File Offset: 0x00094534
		public bool LinkVisited
		{
			get
			{
				return this.linkVisitedSet && this.linkVisited;
			}
			set
			{
				this.linkVisitedSet = true;
				if (value != this.LinkVisited)
				{
					this.linkVisited = value;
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

		// Token: 0x06001E47 RID: 7751 RVA: 0x00096388 File Offset: 0x00094588
		private bool ShouldSerializeLinkVisited()
		{
			return this.linkVisitedSet = true;
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x000963A0 File Offset: 0x000945A0
		// (set) Token: 0x06001E49 RID: 7753 RVA: 0x000963CC File Offset: 0x000945CC
		[DefaultValue(true)]
		public bool TrackVisitedState
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(DataGridViewLinkCell.PropLinkCellTrackVisitedState, out flag);
				return !flag || integer != 0;
			}
			set
			{
				if (value != this.TrackVisitedState)
				{
					base.Properties.SetInteger(DataGridViewLinkCell.PropLinkCellTrackVisitedState, value ? 1 : 0);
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

		// Token: 0x17000720 RID: 1824
		// (set) Token: 0x06001E4A RID: 7754 RVA: 0x00096428 File Offset: 0x00094628
		internal bool TrackVisitedStateInternal
		{
			set
			{
				if (value != this.TrackVisitedState)
				{
					base.Properties.SetInteger(DataGridViewLinkCell.PropLinkCellTrackVisitedState, value ? 1 : 0);
				}
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001E4B RID: 7755 RVA: 0x0009644C File Offset: 0x0009464C
		// (set) Token: 0x06001E4C RID: 7756 RVA: 0x00096477 File Offset: 0x00094677
		[DefaultValue(false)]
		public bool UseColumnTextForLinkValue
		{
			get
			{
				bool flag;
				int integer = base.Properties.GetInteger(DataGridViewLinkCell.PropLinkCellUseColumnTextForLinkValue, out flag);
				return flag && integer != 0;
			}
			set
			{
				if (value != this.UseColumnTextForLinkValue)
				{
					base.Properties.SetInteger(DataGridViewLinkCell.PropLinkCellUseColumnTextForLinkValue, value ? 1 : 0);
					base.OnCommonChange();
				}
			}
		}

		// Token: 0x17000722 RID: 1826
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x0009649F File Offset: 0x0009469F
		internal bool UseColumnTextForLinkValueInternal
		{
			set
			{
				if (value != this.UseColumnTextForLinkValue)
				{
					base.Properties.SetInteger(DataGridViewLinkCell.PropLinkCellUseColumnTextForLinkValue, value ? 1 : 0);
				}
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x000964C4 File Offset: 0x000946C4
		// (set) Token: 0x06001E4F RID: 7759 RVA: 0x00096520 File Offset: 0x00094720
		public Color VisitedLinkColor
		{
			get
			{
				if (base.Properties.ContainsObject(DataGridViewLinkCell.PropLinkCellVisitedLinkColor))
				{
					return (Color)base.Properties.GetObject(DataGridViewLinkCell.PropLinkCellVisitedLinkColor);
				}
				if (!SystemInformation.HighContrast || !AccessibilityImprovements.Level2)
				{
					return LinkUtilities.IEVisitedLinkColor;
				}
				if (!this.Selected)
				{
					return LinkUtilities.GetVisitedLinkColor();
				}
				return SystemColors.HighlightText;
			}
			set
			{
				if (!value.Equals(this.VisitedLinkColor))
				{
					base.Properties.SetObject(DataGridViewLinkCell.PropLinkCellVisitedLinkColor, value);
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

		// Token: 0x17000724 RID: 1828
		// (set) Token: 0x06001E50 RID: 7760 RVA: 0x0009658C File Offset: 0x0009478C
		internal Color VisitedLinkColorInternal
		{
			set
			{
				if (!value.Equals(this.VisitedLinkColor))
				{
					base.Properties.SetObject(DataGridViewLinkCell.PropLinkCellVisitedLinkColor, value);
				}
			}
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x000965C0 File Offset: 0x000947C0
		private bool ShouldSerializeVisitedLinkColor()
		{
			if (SystemInformation.HighContrast && AccessibilityImprovements.Level2)
			{
				return !this.VisitedLinkColor.Equals(SystemColors.HotTrack);
			}
			return !this.VisitedLinkColor.Equals(LinkUtilities.IEVisitedLinkColor);
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x0009661E File Offset: 0x0009481E
		private Color HighContrastLinkColor
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				if (!this.Selected)
				{
					return SystemColors.HotTrack;
				}
				return SystemColors.HighlightText;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001E53 RID: 7763 RVA: 0x00096634 File Offset: 0x00094834
		public override Type ValueType
		{
			get
			{
				Type valueType = base.ValueType;
				if (valueType != null)
				{
					return valueType;
				}
				return DataGridViewLinkCell.defaultValueType;
			}
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x00096658 File Offset: 0x00094858
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewLinkCell dataGridViewLinkCell;
			if (type == DataGridViewLinkCell.cellType)
			{
				dataGridViewLinkCell = new DataGridViewLinkCell();
			}
			else
			{
				dataGridViewLinkCell = (DataGridViewLinkCell)Activator.CreateInstance(type);
			}
			base.CloneInternal(dataGridViewLinkCell);
			if (base.Properties.ContainsObject(DataGridViewLinkCell.PropLinkCellActiveLinkColor))
			{
				dataGridViewLinkCell.ActiveLinkColorInternal = this.ActiveLinkColor;
			}
			if (base.Properties.ContainsInteger(DataGridViewLinkCell.PropLinkCellUseColumnTextForLinkValue))
			{
				dataGridViewLinkCell.UseColumnTextForLinkValueInternal = this.UseColumnTextForLinkValue;
			}
			if (base.Properties.ContainsInteger(DataGridViewLinkCell.PropLinkCellLinkBehavior))
			{
				dataGridViewLinkCell.LinkBehaviorInternal = this.LinkBehavior;
			}
			if (base.Properties.ContainsObject(DataGridViewLinkCell.PropLinkCellLinkColor))
			{
				dataGridViewLinkCell.LinkColorInternal = this.LinkColor;
			}
			if (base.Properties.ContainsInteger(DataGridViewLinkCell.PropLinkCellTrackVisitedState))
			{
				dataGridViewLinkCell.TrackVisitedStateInternal = this.TrackVisitedState;
			}
			if (base.Properties.ContainsObject(DataGridViewLinkCell.PropLinkCellVisitedLinkColor))
			{
				dataGridViewLinkCell.VisitedLinkColorInternal = this.VisitedLinkColor;
			}
			if (this.linkVisitedSet)
			{
				dataGridViewLinkCell.LinkVisited = this.LinkVisited;
			}
			return dataGridViewLinkCell;
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x00096760 File Offset: 0x00094960
		private bool LinkBoundsContainPoint(int x, int y, int rowIndex)
		{
			return base.GetContentBounds(rowIndex).Contains(x, y);
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x0009677E File Offset: 0x0009497E
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new DataGridViewLinkCell.DataGridViewLinkCellAccessibleObject(this);
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x00096788 File Offset: 0x00094988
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

		// Token: 0x06001E58 RID: 7768 RVA: 0x000967FC File Offset: 0x000949FC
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
			DataGridViewElementStates cellState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out cellState, out rectangle);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, cellState, formattedValue, this.GetErrorText(rowIndex), cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, false, true, false);
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x00096890 File Offset: 0x00094A90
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
						int num3 = constraintSize.Height - num2 - 1 - 1;
						if ((cellStyle.Alignment & DataGridViewLinkCell.anyBottom) != DataGridViewContentAlignment.NotSet)
						{
							num3--;
						}
						result = new Size(DataGridViewCell.MeasureTextWidth(graphics, text, cellStyle.Font, Math.Max(1, num3), flags), 0);
					}
					else
					{
						result = DataGridViewCell.MeasureTextPreferredSize(graphics, text, cellStyle.Font, 5f, flags);
					}
				}
				else
				{
					result = new Size(0, DataGridViewCell.MeasureTextHeight(graphics, text, cellStyle.Font, Math.Max(1, constraintSize.Width - num - 1 - 2), flags));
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
				result.Width += 3 + num;
				if (base.DataGridView.ShowCellErrors)
				{
					result.Width = Math.Max(result.Width, num + 8 + (int)DataGridViewCell.iconsWidth);
				}
			}
			if (freeDimensionFromConstraint != DataGridViewFreeDimension.Width)
			{
				result.Height += 2 + num2;
				if ((cellStyle.Alignment & DataGridViewLinkCell.anyBottom) != DataGridViewContentAlignment.NotSet)
				{
					result.Height++;
				}
				if (base.DataGridView.ShowCellErrors)
				{
					result.Height = Math.Max(result.Height, num2 + 8 + (int)DataGridViewCell.iconsHeight);
				}
			}
			return result;
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x00096AFC File Offset: 0x00094CFC
		protected override object GetValue(int rowIndex)
		{
			if (this.UseColumnTextForLinkValue && base.DataGridView != null && base.DataGridView.NewRowIndex != rowIndex && base.OwningColumn != null && base.OwningColumn is DataGridViewLinkColumn)
			{
				return ((DataGridViewLinkColumn)base.OwningColumn).Text;
			}
			return base.GetValue(rowIndex);
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x00096B54 File Offset: 0x00094D54
		protected override bool KeyUpUnsharesRow(KeyEventArgs e, int rowIndex)
		{
			return e.KeyCode != Keys.Space || e.Alt || e.Control || e.Shift || (this.TrackVisitedState && !this.LinkVisited);
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x00096B8D File Offset: 0x00094D8D
		protected override bool MouseDownUnsharesRow(DataGridViewCellMouseEventArgs e)
		{
			return this.LinkBoundsContainPoint(e.X, e.Y, e.RowIndex);
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x00096BA7 File Offset: 0x00094DA7
		protected override bool MouseLeaveUnsharesRow(int rowIndex)
		{
			return this.LinkState > LinkState.Normal;
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x00096BB2 File Offset: 0x00094DB2
		protected override bool MouseMoveUnsharesRow(DataGridViewCellMouseEventArgs e)
		{
			if (this.LinkBoundsContainPoint(e.X, e.Y, e.RowIndex))
			{
				if ((this.LinkState & LinkState.Hover) == LinkState.Normal)
				{
					return true;
				}
			}
			else if ((this.LinkState & LinkState.Hover) != LinkState.Normal)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x00096BE7 File Offset: 0x00094DE7
		protected override bool MouseUpUnsharesRow(DataGridViewCellMouseEventArgs e)
		{
			return this.TrackVisitedState && this.LinkBoundsContainPoint(e.X, e.Y, e.RowIndex);
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x00096C0C File Offset: 0x00094E0C
		protected override void OnKeyUp(KeyEventArgs e, int rowIndex)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (e.KeyCode == Keys.Space && !e.Alt && !e.Control && !e.Shift)
			{
				base.RaiseCellClick(new DataGridViewCellEventArgs(base.ColumnIndex, rowIndex));
				if (base.DataGridView != null && base.ColumnIndex < base.DataGridView.Columns.Count && rowIndex < base.DataGridView.Rows.Count)
				{
					base.RaiseCellContentClick(new DataGridViewCellEventArgs(base.ColumnIndex, rowIndex));
					if (this.TrackVisitedState)
					{
						this.LinkVisited = true;
					}
				}
				e.Handled = true;
			}
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x00096CB4 File Offset: 0x00094EB4
		protected override void OnMouseDown(DataGridViewCellMouseEventArgs e)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (this.LinkBoundsContainPoint(e.X, e.Y, e.RowIndex))
			{
				this.LinkState |= LinkState.Active;
				base.DataGridView.InvalidateCell(base.ColumnIndex, e.RowIndex);
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x00096D10 File Offset: 0x00094F10
		protected override void OnMouseLeave(int rowIndex)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (DataGridViewLinkCell.dataGridViewCursor != null)
			{
				base.DataGridView.Cursor = DataGridViewLinkCell.dataGridViewCursor;
				DataGridViewLinkCell.dataGridViewCursor = null;
			}
			if (this.LinkState != LinkState.Normal)
			{
				this.LinkState = LinkState.Normal;
				base.DataGridView.InvalidateCell(base.ColumnIndex, rowIndex);
			}
			base.OnMouseLeave(rowIndex);
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x00096D74 File Offset: 0x00094F74
		protected override void OnMouseMove(DataGridViewCellMouseEventArgs e)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (this.LinkBoundsContainPoint(e.X, e.Y, e.RowIndex))
			{
				if ((this.LinkState & LinkState.Hover) == LinkState.Normal)
				{
					this.LinkState |= LinkState.Hover;
					base.DataGridView.InvalidateCell(base.ColumnIndex, e.RowIndex);
				}
				if (DataGridViewLinkCell.dataGridViewCursor == null)
				{
					DataGridViewLinkCell.dataGridViewCursor = base.DataGridView.UserSetCursor;
				}
				if (base.DataGridView.Cursor != Cursors.Hand)
				{
					base.DataGridView.Cursor = Cursors.Hand;
				}
			}
			else if ((this.LinkState & LinkState.Hover) != LinkState.Normal)
			{
				this.LinkState &= (LinkState)(-2);
				base.DataGridView.Cursor = DataGridViewLinkCell.dataGridViewCursor;
				base.DataGridView.InvalidateCell(base.ColumnIndex, e.RowIndex);
			}
			base.OnMouseMove(e);
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x00096E60 File Offset: 0x00095060
		protected override void OnMouseUp(DataGridViewCellMouseEventArgs e)
		{
			if (base.DataGridView == null)
			{
				return;
			}
			if (this.LinkBoundsContainPoint(e.X, e.Y, e.RowIndex) && this.TrackVisitedState)
			{
				this.LinkVisited = true;
			}
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x00096E94 File Offset: 0x00095094
		protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			this.PaintPrivate(graphics, clipBounds, cellBounds, rowIndex, cellState, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts, false, false, true);
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x00096ECC File Offset: 0x000950CC
		private Rectangle PaintPrivate(Graphics g, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts, bool computeContentBounds, bool computeErrorIconBounds, bool paint)
		{
			if (paint && DataGridViewCell.PaintBorder(paintParts))
			{
				this.PaintBorder(g, clipBounds, cellBounds, cellStyle, advancedBorderStyle);
			}
			Rectangle result = Rectangle.Empty;
			Rectangle rectangle = this.BorderWidths(advancedBorderStyle);
			Rectangle rectangle2 = cellBounds;
			rectangle2.Offset(rectangle.X, rectangle.Y);
			rectangle2.Width -= rectangle.Right;
			rectangle2.Height -= rectangle.Bottom;
			Point currentCellAddress = base.DataGridView.CurrentCellAddress;
			bool flag = currentCellAddress.X == base.ColumnIndex && currentCellAddress.Y == rowIndex;
			bool flag2 = (cellState & DataGridViewElementStates.Selected) > DataGridViewElementStates.None;
			SolidBrush cachedBrush = base.DataGridView.GetCachedBrush((DataGridViewCell.PaintSelectionBackground(paintParts) && flag2) ? cellStyle.SelectionBackColor : cellStyle.BackColor);
			if (paint && DataGridViewCell.PaintBackground(paintParts) && cachedBrush.Color.A == 255)
			{
				g.FillRectangle(cachedBrush, rectangle2);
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
			Rectangle rectangle3 = rectangle2;
			string text = formattedValue as string;
			if (text != null && (paint || computeContentBounds))
			{
				rectangle2.Offset(1, 1);
				rectangle2.Width -= 3;
				rectangle2.Height -= 2;
				if ((cellStyle.Alignment & DataGridViewLinkCell.anyBottom) != DataGridViewContentAlignment.NotSet)
				{
					rectangle2.Height--;
				}
				Font font = null;
				Font font2 = null;
				LinkUtilities.EnsureLinkFonts(cellStyle.Font, this.LinkBehavior, ref font, ref font2);
				TextFormatFlags textFormatFlags = DataGridViewUtilities.ComputeTextFormatFlagsForCellStyleAlignment(base.DataGridView.RightToLeftInternal, cellStyle.Alignment, cellStyle.WrapMode);
				if (paint)
				{
					if (rectangle2.Width > 0 && rectangle2.Height > 0)
					{
						if (flag && base.DataGridView.ShowFocusCues && base.DataGridView.Focused && DataGridViewCell.PaintFocus(paintParts))
						{
							Rectangle textBounds = DataGridViewUtilities.GetTextBounds(rectangle2, text, textFormatFlags, cellStyle, (this.LinkState == LinkState.Hover) ? font2 : font);
							if ((cellStyle.Alignment & DataGridViewLinkCell.anyLeft) != DataGridViewContentAlignment.NotSet)
							{
								int num = textBounds.X;
								textBounds.X = num - 1;
								num = textBounds.Width;
								textBounds.Width = num + 1;
							}
							else if ((cellStyle.Alignment & DataGridViewLinkCell.anyRight) != DataGridViewContentAlignment.NotSet)
							{
								int num = textBounds.X;
								textBounds.X = num + 1;
								num = textBounds.Width;
								textBounds.Width = num + 1;
							}
							textBounds.Height += 2;
							ControlPaint.DrawFocusRectangle(g, textBounds, Color.Empty, cachedBrush.Color);
						}
						Color foreColor;
						if ((this.LinkState & LinkState.Active) == LinkState.Active)
						{
							foreColor = this.ActiveLinkColor;
						}
						else if (this.LinkVisited)
						{
							foreColor = this.VisitedLinkColor;
						}
						else
						{
							foreColor = this.LinkColor;
						}
						if (DataGridViewCell.PaintContentForeground(paintParts))
						{
							if ((textFormatFlags & TextFormatFlags.SingleLine) != TextFormatFlags.Default)
							{
								textFormatFlags |= TextFormatFlags.EndEllipsis;
							}
							TextRenderer.DrawText(g, text, (this.LinkState == LinkState.Hover) ? font2 : font, rectangle2, foreColor, textFormatFlags);
						}
					}
					else if (flag && base.DataGridView.ShowFocusCues && base.DataGridView.Focused && DataGridViewCell.PaintFocus(paintParts) && rectangle3.Width > 0 && rectangle3.Height > 0)
					{
						ControlPaint.DrawFocusRectangle(g, rectangle3, Color.Empty, cachedBrush.Color);
					}
				}
				else
				{
					result = DataGridViewUtilities.GetTextBounds(rectangle2, text, textFormatFlags, cellStyle, (this.LinkState == LinkState.Hover) ? font2 : font);
				}
				font.Dispose();
				font2.Dispose();
			}
			else if (paint || computeContentBounds)
			{
				if (flag && base.DataGridView.ShowFocusCues && base.DataGridView.Focused && DataGridViewCell.PaintFocus(paintParts) && paint && rectangle2.Width > 0 && rectangle2.Height > 0)
				{
					ControlPaint.DrawFocusRectangle(g, rectangle2, Color.Empty, cachedBrush.Color);
				}
			}
			else if (computeErrorIconBounds && !string.IsNullOrEmpty(errorText))
			{
				result = base.ComputeErrorIconBounds(rectangle3);
			}
			if (base.DataGridView.ShowCellErrors && paint && DataGridViewCell.PaintErrorIcon(paintParts))
			{
				base.PaintErrorIcon(g, cellStyle, rowIndex, cellBounds, rectangle3, errorText);
			}
			return result;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x000973A0 File Offset: 0x000955A0
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"DataGridViewLinkCell { ColumnIndex=",
				base.ColumnIndex.ToString(CultureInfo.CurrentCulture),
				", RowIndex=",
				base.RowIndex.ToString(CultureInfo.CurrentCulture),
				" }"
			});
		}

		// Token: 0x04000D4A RID: 3402
		private static readonly DataGridViewContentAlignment anyLeft = (DataGridViewContentAlignment)273;

		// Token: 0x04000D4B RID: 3403
		private static readonly DataGridViewContentAlignment anyRight = (DataGridViewContentAlignment)1092;

		// Token: 0x04000D4C RID: 3404
		private static readonly DataGridViewContentAlignment anyBottom = (DataGridViewContentAlignment)1792;

		// Token: 0x04000D4D RID: 3405
		private static Type defaultFormattedValueType = typeof(string);

		// Token: 0x04000D4E RID: 3406
		private static Type defaultValueType = typeof(object);

		// Token: 0x04000D4F RID: 3407
		private static Type cellType = typeof(DataGridViewLinkCell);

		// Token: 0x04000D50 RID: 3408
		private static readonly int PropLinkCellActiveLinkColor = PropertyStore.CreateKey();

		// Token: 0x04000D51 RID: 3409
		private static readonly int PropLinkCellLinkBehavior = PropertyStore.CreateKey();

		// Token: 0x04000D52 RID: 3410
		private static readonly int PropLinkCellLinkColor = PropertyStore.CreateKey();

		// Token: 0x04000D53 RID: 3411
		private static readonly int PropLinkCellLinkState = PropertyStore.CreateKey();

		// Token: 0x04000D54 RID: 3412
		private static readonly int PropLinkCellTrackVisitedState = PropertyStore.CreateKey();

		// Token: 0x04000D55 RID: 3413
		private static readonly int PropLinkCellUseColumnTextForLinkValue = PropertyStore.CreateKey();

		// Token: 0x04000D56 RID: 3414
		private static readonly int PropLinkCellVisitedLinkColor = PropertyStore.CreateKey();

		// Token: 0x04000D57 RID: 3415
		private const byte DATAGRIDVIEWLINKCELL_horizontalTextMarginLeft = 1;

		// Token: 0x04000D58 RID: 3416
		private const byte DATAGRIDVIEWLINKCELL_horizontalTextMarginRight = 2;

		// Token: 0x04000D59 RID: 3417
		private const byte DATAGRIDVIEWLINKCELL_verticalTextMarginTop = 1;

		// Token: 0x04000D5A RID: 3418
		private const byte DATAGRIDVIEWLINKCELL_verticalTextMarginBottom = 1;

		// Token: 0x04000D5B RID: 3419
		private bool linkVisited;

		// Token: 0x04000D5C RID: 3420
		private bool linkVisitedSet;

		// Token: 0x04000D5D RID: 3421
		private static Cursor dataGridViewCursor = null;

		// Token: 0x020005B7 RID: 1463
		protected class DataGridViewLinkCellAccessibleObject : DataGridViewCell.DataGridViewCellAccessibleObject
		{
			// Token: 0x060059A2 RID: 22946 RVA: 0x00177402 File Offset: 0x00175602
			public DataGridViewLinkCellAccessibleObject(DataGridViewCell owner) : base(owner)
			{
			}

			// Token: 0x170015AD RID: 5549
			// (get) Token: 0x060059A3 RID: 22947 RVA: 0x001797DA File Offset: 0x001779DA
			public override string DefaultAction
			{
				get
				{
					return SR.GetString("DataGridView_AccLinkCellDefaultAction");
				}
			}

			// Token: 0x060059A4 RID: 22948 RVA: 0x001797E8 File Offset: 0x001779E8
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				DataGridViewLinkCell dataGridViewLinkCell = (DataGridViewLinkCell)base.Owner;
				DataGridView dataGridView = dataGridViewLinkCell.DataGridView;
				if (dataGridView != null && dataGridViewLinkCell.RowIndex == -1)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_InvalidOperationOnSharedCell"));
				}
				if (dataGridViewLinkCell.OwningColumn != null && dataGridViewLinkCell.OwningRow != null)
				{
					dataGridView.OnCellContentClickInternal(new DataGridViewCellEventArgs(dataGridViewLinkCell.ColumnIndex, dataGridViewLinkCell.RowIndex));
				}
			}

			// Token: 0x060059A5 RID: 22949 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public override int GetChildCount()
			{
				return 0;
			}

			// Token: 0x060059A6 RID: 22950 RVA: 0x00177492 File Offset: 0x00175692
			internal override bool IsIAccessibleExSupported()
			{
				return AccessibilityImprovements.Level2 || base.IsIAccessibleExSupported();
			}

			// Token: 0x060059A7 RID: 22951 RVA: 0x0017984B File Offset: 0x00177A4B
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50005;
				}
				return base.GetPropertyValue(propertyID);
			}
		}
	}
}
