using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200037C RID: 892
	[ProvideProperty("ColumnSpan", typeof(Control))]
	[ProvideProperty("RowSpan", typeof(Control))]
	[ProvideProperty("Row", typeof(Control))]
	[ProvideProperty("Column", typeof(Control))]
	[ProvideProperty("CellPosition", typeof(Control))]
	[DefaultProperty("ColumnCount")]
	[DesignerSerializer("System.Windows.Forms.Design.TableLayoutPanelCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.CodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Docking(DockingBehavior.Never)]
	[Designer("System.Windows.Forms.Design.TableLayoutPanelDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[SRDescription("DescriptionTableLayoutPanel")]
	public class TableLayoutPanel : Panel, IExtenderProvider
	{
		// Token: 0x06003851 RID: 14417 RVA: 0x000FD0E5 File Offset: 0x000FB2E5
		public TableLayoutPanel()
		{
			this._tableLayoutSettings = TableLayout.CreateSettings(this);
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06003852 RID: 14418 RVA: 0x000FD0F9 File Offset: 0x000FB2F9
		public override LayoutEngine LayoutEngine
		{
			get
			{
				return TableLayout.Instance;
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06003853 RID: 14419 RVA: 0x000FD100 File Offset: 0x000FB300
		// (set) Token: 0x06003854 RID: 14420 RVA: 0x000FD108 File Offset: 0x000FB308
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TableLayoutSettings LayoutSettings
		{
			get
			{
				return this._tableLayoutSettings;
			}
			set
			{
				if (value != null && value.IsStub)
				{
					using (new LayoutTransaction(this, this, PropertyNames.LayoutSettings))
					{
						this._tableLayoutSettings.ApplySettings(value);
						return;
					}
				}
				throw new NotSupportedException(SR.GetString("TableLayoutSettingSettingsIsNotSupported"));
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06003855 RID: 14421 RVA: 0x000F780D File Offset: 0x000F5A0D
		// (set) Token: 0x06003856 RID: 14422 RVA: 0x000F7815 File Offset: 0x000F5A15
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Localizable(true)]
		public new BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06003857 RID: 14423 RVA: 0x000FD168 File Offset: 0x000FB368
		// (set) Token: 0x06003858 RID: 14424 RVA: 0x000FD175 File Offset: 0x000FB375
		[DefaultValue(TableLayoutPanelCellBorderStyle.None)]
		[SRCategory("CatAppearance")]
		[SRDescription("TableLayoutPanelCellBorderStyleDescr")]
		[Localizable(true)]
		public TableLayoutPanelCellBorderStyle CellBorderStyle
		{
			get
			{
				return this._tableLayoutSettings.CellBorderStyle;
			}
			set
			{
				this._tableLayoutSettings.CellBorderStyle = value;
				if (value != TableLayoutPanelCellBorderStyle.None)
				{
					base.SetStyle(ControlStyles.ResizeRedraw, true);
				}
				base.Invalidate();
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06003859 RID: 14425 RVA: 0x000FD195 File Offset: 0x000FB395
		private int CellBorderWidth
		{
			get
			{
				return this._tableLayoutSettings.CellBorderWidth;
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x0600385A RID: 14426 RVA: 0x000FD1A2 File Offset: 0x000FB3A2
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRDescription("ControlControlsDescr")]
		public new TableLayoutControlCollection Controls
		{
			get
			{
				return (TableLayoutControlCollection)base.Controls;
			}
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x0600385B RID: 14427 RVA: 0x000FD1AF File Offset: 0x000FB3AF
		// (set) Token: 0x0600385C RID: 14428 RVA: 0x000FD1BC File Offset: 0x000FB3BC
		[SRDescription("GridPanelColumnsDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(0)]
		[Localizable(true)]
		public int ColumnCount
		{
			get
			{
				return this._tableLayoutSettings.ColumnCount;
			}
			set
			{
				this._tableLayoutSettings.ColumnCount = value;
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x0600385D RID: 14429 RVA: 0x000FD1CA File Offset: 0x000FB3CA
		// (set) Token: 0x0600385E RID: 14430 RVA: 0x000FD1D7 File Offset: 0x000FB3D7
		[SRDescription("TableLayoutPanelGrowStyleDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(TableLayoutPanelGrowStyle.AddRows)]
		public TableLayoutPanelGrowStyle GrowStyle
		{
			get
			{
				return this._tableLayoutSettings.GrowStyle;
			}
			set
			{
				this._tableLayoutSettings.GrowStyle = value;
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x0600385F RID: 14431 RVA: 0x000FD1E5 File Offset: 0x000FB3E5
		// (set) Token: 0x06003860 RID: 14432 RVA: 0x000FD1F2 File Offset: 0x000FB3F2
		[SRDescription("GridPanelRowsDescr")]
		[SRCategory("CatLayout")]
		[DefaultValue(0)]
		[Localizable(true)]
		public int RowCount
		{
			get
			{
				return this._tableLayoutSettings.RowCount;
			}
			set
			{
				this._tableLayoutSettings.RowCount = value;
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06003861 RID: 14433 RVA: 0x000FD200 File Offset: 0x000FB400
		[SRDescription("GridPanelRowStylesDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRCategory("CatLayout")]
		[DisplayName("Rows")]
		[MergableProperty(false)]
		[Browsable(false)]
		public TableLayoutRowStyleCollection RowStyles
		{
			get
			{
				return this._tableLayoutSettings.RowStyles;
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06003862 RID: 14434 RVA: 0x000FD20D File Offset: 0x000FB40D
		[SRDescription("GridPanelColumnStylesDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRCategory("CatLayout")]
		[DisplayName("Columns")]
		[Browsable(false)]
		[MergableProperty(false)]
		public TableLayoutColumnStyleCollection ColumnStyles
		{
			get
			{
				return this._tableLayoutSettings.ColumnStyles;
			}
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x000FD21A File Offset: 0x000FB41A
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override Control.ControlCollection CreateControlsInstance()
		{
			return new TableLayoutControlCollection(this);
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x000FD224 File Offset: 0x000FB424
		private bool ShouldSerializeControls()
		{
			TableLayoutControlCollection controls = this.Controls;
			return controls != null && controls.Count > 0;
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000FD248 File Offset: 0x000FB448
		bool IExtenderProvider.CanExtend(object obj)
		{
			Control control = obj as Control;
			return control != null && control.Parent == this;
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x000FD26A File Offset: 0x000FB46A
		[SRDescription("GridPanelGetColumnSpanDescr")]
		[DefaultValue(1)]
		[SRCategory("CatLayout")]
		[DisplayName("ColumnSpan")]
		public int GetColumnSpan(Control control)
		{
			return this._tableLayoutSettings.GetColumnSpan(control);
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x000FD278 File Offset: 0x000FB478
		public void SetColumnSpan(Control control, int value)
		{
			this._tableLayoutSettings.SetColumnSpan(control, value);
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x000FD287 File Offset: 0x000FB487
		[SRDescription("GridPanelGetRowSpanDescr")]
		[DefaultValue(1)]
		[SRCategory("CatLayout")]
		[DisplayName("RowSpan")]
		public int GetRowSpan(Control control)
		{
			return this._tableLayoutSettings.GetRowSpan(control);
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x000FD295 File Offset: 0x000FB495
		public void SetRowSpan(Control control, int value)
		{
			this._tableLayoutSettings.SetRowSpan(control, value);
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x000FD2A4 File Offset: 0x000FB4A4
		[DefaultValue(-1)]
		[SRDescription("GridPanelRowDescr")]
		[SRCategory("CatLayout")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DisplayName("Row")]
		public int GetRow(Control control)
		{
			return this._tableLayoutSettings.GetRow(control);
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x000FD2B2 File Offset: 0x000FB4B2
		public void SetRow(Control control, int row)
		{
			this._tableLayoutSettings.SetRow(control, row);
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x000FD2C1 File Offset: 0x000FB4C1
		[DefaultValue(typeof(TableLayoutPanelCellPosition), "-1,-1")]
		[SRDescription("GridPanelCellPositionDescr")]
		[SRCategory("CatLayout")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DisplayName("Cell")]
		public TableLayoutPanelCellPosition GetCellPosition(Control control)
		{
			return this._tableLayoutSettings.GetCellPosition(control);
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x000FD2CF File Offset: 0x000FB4CF
		public void SetCellPosition(Control control, TableLayoutPanelCellPosition position)
		{
			this._tableLayoutSettings.SetCellPosition(control, position);
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x000FD2DE File Offset: 0x000FB4DE
		[DefaultValue(-1)]
		[SRDescription("GridPanelColumnDescr")]
		[SRCategory("CatLayout")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DisplayName("Column")]
		public int GetColumn(Control control)
		{
			return this._tableLayoutSettings.GetColumn(control);
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x000FD2EC File Offset: 0x000FB4EC
		public void SetColumn(Control control, int column)
		{
			this._tableLayoutSettings.SetColumn(control, column);
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x000FD2FB File Offset: 0x000FB4FB
		public Control GetControlFromPosition(int column, int row)
		{
			return (Control)this._tableLayoutSettings.GetControlFromPosition(column, row);
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x000FD30F File Offset: 0x000FB50F
		public TableLayoutPanelCellPosition GetPositionFromControl(Control control)
		{
			return this._tableLayoutSettings.GetPositionFromControl(control);
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000FD320 File Offset: 0x000FB520
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int[] GetColumnWidths()
		{
			TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(this);
			if (containerInfo.Columns == null)
			{
				return new int[0];
			}
			int[] array = new int[containerInfo.Columns.Length];
			for (int i = 0; i < containerInfo.Columns.Length; i++)
			{
				array[i] = containerInfo.Columns[i].MinSize;
			}
			return array;
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000FD37C File Offset: 0x000FB57C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int[] GetRowHeights()
		{
			TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(this);
			if (containerInfo.Rows == null)
			{
				return new int[0];
			}
			int[] array = new int[containerInfo.Rows.Length];
			for (int i = 0; i < containerInfo.Rows.Length; i++)
			{
				array[i] = containerInfo.Rows[i].MinSize;
			}
			return array;
		}

		// Token: 0x140002C1 RID: 705
		// (add) Token: 0x06003874 RID: 14452 RVA: 0x000FD3D5 File Offset: 0x000FB5D5
		// (remove) Token: 0x06003875 RID: 14453 RVA: 0x000FD3E8 File Offset: 0x000FB5E8
		[SRCategory("CatAppearance")]
		[SRDescription("TableLayoutPanelOnPaintCellDescr")]
		public event TableLayoutCellPaintEventHandler CellPaint
		{
			add
			{
				base.Events.AddHandler(TableLayoutPanel.EventCellPaint, value);
			}
			remove
			{
				base.Events.RemoveHandler(TableLayoutPanel.EventCellPaint, value);
			}
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x000FD3FB File Offset: 0x000FB5FB
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnLayout(LayoutEventArgs levent)
		{
			base.OnLayout(levent);
			base.Invalidate();
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x000FD40C File Offset: 0x000FB60C
		protected virtual void OnCellPaint(TableLayoutCellPaintEventArgs e)
		{
			TableLayoutCellPaintEventHandler tableLayoutCellPaintEventHandler = (TableLayoutCellPaintEventHandler)base.Events[TableLayoutPanel.EventCellPaint];
			if (tableLayoutCellPaintEventHandler != null)
			{
				tableLayoutCellPaintEventHandler(this, e);
			}
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x000FD43C File Offset: 0x000FB63C
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			int cellBorderWidth = this.CellBorderWidth;
			TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(this);
			TableLayout.Strip[] columns = containerInfo.Columns;
			TableLayout.Strip[] rows = containerInfo.Rows;
			TableLayoutPanelCellBorderStyle cellBorderStyle = this.CellBorderStyle;
			if (columns == null || rows == null)
			{
				return;
			}
			int num = columns.Length;
			int num2 = rows.Length;
			int num3 = 0;
			int num4 = 0;
			Graphics graphics = e.Graphics;
			Rectangle displayRectangle = this.DisplayRectangle;
			Rectangle clipRectangle = e.ClipRectangle;
			bool flag = this.RightToLeft == RightToLeft.Yes;
			int num5;
			if (flag)
			{
				num5 = displayRectangle.Right - cellBorderWidth / 2;
			}
			else
			{
				num5 = displayRectangle.X + cellBorderWidth / 2;
			}
			for (int i = 0; i < num; i++)
			{
				int num6 = displayRectangle.Y + cellBorderWidth / 2;
				if (flag)
				{
					num5 -= columns[i].MinSize;
				}
				for (int j = 0; j < num2; j++)
				{
					int x = num5;
					int y = num6;
					TableLayout.Strip strip = columns[i];
					int minSize = strip.MinSize;
					strip = rows[j];
					Rectangle bound = new Rectangle(x, y, minSize, strip.MinSize);
					Rectangle rectangle = new Rectangle(bound.X + (cellBorderWidth + 1) / 2, bound.Y + (cellBorderWidth + 1) / 2, bound.Width - (cellBorderWidth + 1) / 2, bound.Height - (cellBorderWidth + 1) / 2);
					if (clipRectangle.IntersectsWith(rectangle))
					{
						using (TableLayoutCellPaintEventArgs tableLayoutCellPaintEventArgs = new TableLayoutCellPaintEventArgs(graphics, clipRectangle, rectangle, i, j))
						{
							this.OnCellPaint(tableLayoutCellPaintEventArgs);
						}
						ControlPaint.PaintTableCellBorder(cellBorderStyle, graphics, bound);
					}
					num6 += rows[j].MinSize;
					if (i == 0)
					{
						num4 += rows[j].MinSize;
					}
				}
				if (!flag)
				{
					num5 += columns[i].MinSize;
				}
				num3 += columns[i].MinSize;
			}
			if (!base.HScroll && !base.VScroll && cellBorderStyle != TableLayoutPanelCellBorderStyle.None)
			{
				Rectangle bound2 = new Rectangle(cellBorderWidth / 2 + displayRectangle.X, cellBorderWidth / 2 + displayRectangle.Y, displayRectangle.Width - cellBorderWidth, displayRectangle.Height - cellBorderWidth);
				if (cellBorderStyle == TableLayoutPanelCellBorderStyle.Inset)
				{
					graphics.DrawLine(SystemPens.ControlDark, bound2.Right, bound2.Y, bound2.Right, bound2.Bottom);
					graphics.DrawLine(SystemPens.ControlDark, bound2.X, bound2.Y + bound2.Height - 1, bound2.X + bound2.Width - 1, bound2.Y + bound2.Height - 1);
				}
				else
				{
					if (cellBorderStyle == TableLayoutPanelCellBorderStyle.Outset)
					{
						using (Pen pen = new Pen(SystemColors.Window))
						{
							graphics.DrawLine(pen, bound2.X + bound2.Width - 1, bound2.Y, bound2.X + bound2.Width - 1, bound2.Y + bound2.Height - 1);
							graphics.DrawLine(pen, bound2.X, bound2.Y + bound2.Height - 1, bound2.X + bound2.Width - 1, bound2.Y + bound2.Height - 1);
							goto IL_342;
						}
					}
					ControlPaint.PaintTableCellBorder(cellBorderStyle, graphics, bound2);
				}
				IL_342:
				ControlPaint.PaintTableControlBorder(cellBorderStyle, graphics, displayRectangle);
				return;
			}
			ControlPaint.PaintTableControlBorder(cellBorderStyle, graphics, displayRectangle);
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x000FD7C0 File Offset: 0x000FB9C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void ScaleCore(float dx, float dy)
		{
			base.ScaleCore(dx, dy);
			this.ScaleAbsoluteStyles(new SizeF(dx, dy));
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x000FD7D7 File Offset: 0x000FB9D7
		protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
		{
			base.ScaleControl(factor, specified);
			this.ScaleAbsoluteStyles(factor);
		}

		// Token: 0x0600387B RID: 14459 RVA: 0x000FD7E8 File Offset: 0x000FB9E8
		private void ScaleAbsoluteStyles(SizeF factor)
		{
			TableLayout.ContainerInfo containerInfo = TableLayout.GetContainerInfo(this);
			int num = 0;
			int num2 = -1;
			int num3 = containerInfo.Rows.Length - 1;
			if (containerInfo.Rows.Length != 0)
			{
				num2 = containerInfo.Rows[num3].MinSize;
			}
			int num4 = -1;
			int num5 = containerInfo.Columns.Length - 1;
			if (containerInfo.Columns.Length != 0)
			{
				num4 = containerInfo.Columns[containerInfo.Columns.Length - 1].MinSize;
			}
			foreach (object obj in ((IEnumerable)this.ColumnStyles))
			{
				ColumnStyle columnStyle = (ColumnStyle)obj;
				if (columnStyle.SizeType == SizeType.Absolute)
				{
					if (num == num5 && num4 > 0)
					{
						columnStyle.Width = (float)Math.Round((double)((float)num4 * factor.Width));
					}
					else
					{
						columnStyle.Width = (float)Math.Round((double)(columnStyle.Width * factor.Width));
					}
				}
				num++;
			}
			num = 0;
			foreach (object obj2 in ((IEnumerable)this.RowStyles))
			{
				RowStyle rowStyle = (RowStyle)obj2;
				if (rowStyle.SizeType == SizeType.Absolute)
				{
					if (num == num3 && num2 > 0)
					{
						rowStyle.Height = (float)Math.Round((double)((float)num2 * factor.Height));
					}
					else
					{
						rowStyle.Height = (float)Math.Round((double)(rowStyle.Height * factor.Height));
					}
				}
			}
		}

		// Token: 0x04002260 RID: 8800
		private TableLayoutSettings _tableLayoutSettings;

		// Token: 0x04002261 RID: 8801
		private static readonly object EventCellPaint = new object();
	}
}
