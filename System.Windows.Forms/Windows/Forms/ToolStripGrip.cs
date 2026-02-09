using System;
using System.Drawing;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003B5 RID: 949
	internal class ToolStripGrip : ToolStripButton
	{
		// Token: 0x06003EA3 RID: 16035 RVA: 0x00111CC4 File Offset: 0x0010FEC4
		internal ToolStripGrip()
		{
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.scaledDefaultPadding = DpiHelper.LogicalToDeviceUnits(ToolStripGrip.defaultPadding, 0);
				this.scaledGripThickness = DpiHelper.LogicalToDeviceUnitsX(ToolStripGrip.gripThicknessDefault);
				this.scaledGripThicknessVisualStylesEnabled = DpiHelper.LogicalToDeviceUnitsX(ToolStripGrip.gripThicknessVisualStylesEnabled);
			}
			this.gripThickness = (ToolStripManager.VisualStylesEnabled ? this.scaledGripThicknessVisualStylesEnabled : this.scaledGripThickness);
			base.SupportsItemClick = false;
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06003EA4 RID: 16036 RVA: 0x00111D68 File Offset: 0x0010FF68
		protected internal override Padding DefaultMargin
		{
			get
			{
				return this.scaledDefaultPadding;
			}
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06003EA5 RID: 16037 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public override bool CanSelect
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06003EA6 RID: 16038 RVA: 0x00111D70 File Offset: 0x0010FF70
		internal int GripThickness
		{
			get
			{
				return this.gripThickness;
			}
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06003EA7 RID: 16039 RVA: 0x00111D78 File Offset: 0x0010FF78
		// (set) Token: 0x06003EA8 RID: 16040 RVA: 0x00111D8C File Offset: 0x0010FF8C
		internal bool MovingToolStrip
		{
			get
			{
				return this.ToolStripPanelRow != null && this.movingToolStrip;
			}
			set
			{
				if (this.movingToolStrip != value && base.ParentInternal != null)
				{
					if (value && base.ParentInternal.ToolStripPanelRow == null)
					{
						return;
					}
					this.movingToolStrip = value;
					this.lastEndLocation = ToolStrip.InvalidMouseEnter;
					if (this.movingToolStrip)
					{
						((ISupportToolStripPanel)base.ParentInternal).BeginDrag();
						return;
					}
					((ISupportToolStripPanel)base.ParentInternal).EndDrag();
				}
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06003EA9 RID: 16041 RVA: 0x00111DEC File Offset: 0x0010FFEC
		private ToolStripPanelRow ToolStripPanelRow
		{
			get
			{
				if (base.ParentInternal != null)
				{
					return ((ISupportToolStripPanel)base.ParentInternal).ToolStripPanelRow;
				}
				return null;
			}
		}

		// Token: 0x06003EAA RID: 16042 RVA: 0x00111E03 File Offset: 0x00110003
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ToolStripGrip.ToolStripGripAccessibleObject(this);
		}

		// Token: 0x06003EAB RID: 16043 RVA: 0x00111E0C File Offset: 0x0011000C
		public override Size GetPreferredSize(Size constrainingSize)
		{
			Size empty = Size.Empty;
			if (base.ParentInternal != null)
			{
				if (base.ParentInternal.LayoutStyle == ToolStripLayoutStyle.VerticalStackWithOverflow)
				{
					empty = new Size(base.ParentInternal.Width, this.gripThickness);
				}
				else
				{
					empty = new Size(this.gripThickness, base.ParentInternal.Height);
				}
			}
			if (empty.Width > constrainingSize.Width)
			{
				empty.Width = constrainingSize.Width;
			}
			if (empty.Height > constrainingSize.Height)
			{
				empty.Height = constrainingSize.Height;
			}
			return empty;
		}

		// Token: 0x06003EAC RID: 16044 RVA: 0x00111EA4 File Offset: 0x001100A4
		private bool LeftMouseButtonIsDown()
		{
			return Control.MouseButtons == MouseButtons.Left && Control.ModifierKeys == Keys.None;
		}

		// Token: 0x06003EAD RID: 16045 RVA: 0x00111EBC File Offset: 0x001100BC
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.ParentInternal != null)
			{
				base.ParentInternal.OnPaintGrip(e);
			}
		}

		// Token: 0x06003EAE RID: 16046 RVA: 0x00111ED2 File Offset: 0x001100D2
		protected override void OnMouseDown(MouseEventArgs mea)
		{
			this.startLocation = base.TranslatePoint(new Point(mea.X, mea.Y), ToolStripPointType.ToolStripItemCoords, ToolStripPointType.ScreenCoords);
			base.OnMouseDown(mea);
		}

		// Token: 0x06003EAF RID: 16047 RVA: 0x00111EFC File Offset: 0x001100FC
		protected override void OnMouseMove(MouseEventArgs mea)
		{
			bool flag = this.LeftMouseButtonIsDown();
			if (!this.MovingToolStrip && flag)
			{
				Point point = base.TranslatePoint(mea.Location, ToolStripPointType.ToolStripItemCoords, ToolStripPointType.ScreenCoords);
				int num = point.X - this.startLocation.X;
				num = ((num < 0) ? (num * -1) : num);
				if (ToolStripGrip.DragSize == LayoutUtils.MaxSize)
				{
					ToolStripGrip.DragSize = SystemInformation.DragSize;
				}
				if (num >= ToolStripGrip.DragSize.Width)
				{
					this.MovingToolStrip = true;
				}
				else
				{
					int num2 = point.Y - this.startLocation.Y;
					num2 = ((num2 < 0) ? (num2 * -1) : num2);
					if (num2 >= ToolStripGrip.DragSize.Height)
					{
						this.MovingToolStrip = true;
					}
				}
			}
			if (this.MovingToolStrip)
			{
				if (flag)
				{
					Point point2 = base.TranslatePoint(new Point(mea.X, mea.Y), ToolStripPointType.ToolStripItemCoords, ToolStripPointType.ScreenCoords);
					if (point2 != this.lastEndLocation)
					{
						this.ToolStripPanelRow.ToolStripPanel.MoveControl(base.ParentInternal, point2);
						this.lastEndLocation = point2;
					}
					this.startLocation = point2;
				}
				else
				{
					this.MovingToolStrip = false;
				}
			}
			base.OnMouseMove(mea);
		}

		// Token: 0x06003EB0 RID: 16048 RVA: 0x00112020 File Offset: 0x00110220
		protected override void OnMouseEnter(EventArgs e)
		{
			if (base.ParentInternal != null && this.ToolStripPanelRow != null && !base.ParentInternal.IsInDesignMode)
			{
				this.oldCursor = base.ParentInternal.Cursor;
				ToolStripGrip.SetCursor(base.ParentInternal, Cursors.SizeAll);
			}
			else
			{
				this.oldCursor = null;
			}
			base.OnMouseEnter(e);
		}

		// Token: 0x06003EB1 RID: 16049 RVA: 0x0011207C File Offset: 0x0011027C
		protected override void OnMouseLeave(EventArgs e)
		{
			if (this.oldCursor != null && !base.ParentInternal.IsInDesignMode)
			{
				ToolStripGrip.SetCursor(base.ParentInternal, this.oldCursor);
			}
			if (!this.MovingToolStrip && this.LeftMouseButtonIsDown())
			{
				this.MovingToolStrip = true;
			}
			base.OnMouseLeave(e);
		}

		// Token: 0x06003EB2 RID: 16050 RVA: 0x001120D4 File Offset: 0x001102D4
		protected override void OnMouseUp(MouseEventArgs mea)
		{
			if (this.MovingToolStrip)
			{
				Point screenLocation = base.TranslatePoint(new Point(mea.X, mea.Y), ToolStripPointType.ToolStripItemCoords, ToolStripPointType.ScreenCoords);
				this.ToolStripPanelRow.ToolStripPanel.MoveControl(base.ParentInternal, screenLocation);
			}
			if (!base.ParentInternal.IsInDesignMode)
			{
				ToolStripGrip.SetCursor(base.ParentInternal, this.oldCursor);
			}
			ToolStripPanel.ClearDragFeedback();
			this.MovingToolStrip = false;
			base.OnMouseUp(mea);
		}

		// Token: 0x06003EB3 RID: 16051 RVA: 0x0011214C File Offset: 0x0011034C
		internal override void ToolStrip_RescaleConstants(int oldDpi, int newDpi)
		{
			base.RescaleConstantsInternal(newDpi);
			this.scaledDefaultPadding = DpiHelper.LogicalToDeviceUnits(ToolStripGrip.defaultPadding, newDpi);
			this.scaledGripThickness = DpiHelper.LogicalToDeviceUnits(ToolStripGrip.gripThicknessDefault, newDpi);
			this.scaledGripThicknessVisualStylesEnabled = DpiHelper.LogicalToDeviceUnits(ToolStripGrip.gripThicknessVisualStylesEnabled, newDpi);
			base.Margin = this.DefaultMargin;
			this.gripThickness = (ToolStripManager.VisualStylesEnabled ? this.scaledGripThicknessVisualStylesEnabled : this.scaledGripThickness);
			this.OnFontChanged(EventArgs.Empty);
		}

		// Token: 0x06003EB4 RID: 16052 RVA: 0x001121C5 File Offset: 0x001103C5
		private static void SetCursor(Control control, Cursor cursor)
		{
			IntSecurity.ModifyCursor.Assert();
			control.Cursor = cursor;
		}

		// Token: 0x04002415 RID: 9237
		private Cursor oldCursor;

		// Token: 0x04002416 RID: 9238
		private int gripThickness;

		// Token: 0x04002417 RID: 9239
		private Point startLocation = Point.Empty;

		// Token: 0x04002418 RID: 9240
		private bool movingToolStrip;

		// Token: 0x04002419 RID: 9241
		private Point lastEndLocation = ToolStrip.InvalidMouseEnter;

		// Token: 0x0400241A RID: 9242
		private static Size DragSize = LayoutUtils.MaxSize;

		// Token: 0x0400241B RID: 9243
		private static readonly Padding defaultPadding = new Padding(2);

		// Token: 0x0400241C RID: 9244
		private static readonly int gripThicknessDefault = 3;

		// Token: 0x0400241D RID: 9245
		private static readonly int gripThicknessVisualStylesEnabled = 5;

		// Token: 0x0400241E RID: 9246
		private Padding scaledDefaultPadding = ToolStripGrip.defaultPadding;

		// Token: 0x0400241F RID: 9247
		private int scaledGripThickness = ToolStripGrip.gripThicknessDefault;

		// Token: 0x04002420 RID: 9248
		private int scaledGripThicknessVisualStylesEnabled = ToolStripGrip.gripThicknessVisualStylesEnabled;

		// Token: 0x02000737 RID: 1847
		internal class ToolStripGripAccessibleObject : ToolStripButton.ToolStripButtonAccessibleObject
		{
			// Token: 0x06006129 RID: 24873 RVA: 0x0018DE3D File Offset: 0x0018C03D
			public ToolStripGripAccessibleObject(ToolStripGrip owner) : base(owner)
			{
			}

			// Token: 0x17001734 RID: 5940
			// (get) Token: 0x0600612A RID: 24874 RVA: 0x0018DE48 File Offset: 0x0018C048
			// (set) Token: 0x0600612B RID: 24875 RVA: 0x0018DE89 File Offset: 0x0018C089
			public override string Name
			{
				get
				{
					string accessibleName = base.Owner.AccessibleName;
					if (accessibleName != null)
					{
						return accessibleName;
					}
					if (string.IsNullOrEmpty(this.stockName))
					{
						this.stockName = SR.GetString("ToolStripGripAccessibleName");
					}
					return this.stockName;
				}
				set
				{
					base.Name = value;
				}
			}

			// Token: 0x17001735 RID: 5941
			// (get) Token: 0x0600612C RID: 24876 RVA: 0x0018DE94 File Offset: 0x0018C094
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.Grip;
				}
			}

			// Token: 0x0600612D RID: 24877 RVA: 0x0018DEB4 File Offset: 0x0018C0B4
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3)
				{
					if (propertyID == 30003)
					{
						return 50027;
					}
					if (propertyID == 30022)
					{
						return false;
					}
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x0400417E RID: 16766
			private string stockName;
		}
	}
}
