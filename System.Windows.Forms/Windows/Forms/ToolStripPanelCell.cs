using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003DE RID: 990
	internal class ToolStripPanelCell : ArrangedElement
	{
		// Token: 0x06004251 RID: 16977 RVA: 0x0011C14D File Offset: 0x0011A34D
		public ToolStripPanelCell(Control control) : this(null, control)
		{
		}

		// Token: 0x06004252 RID: 16978 RVA: 0x0011C158 File Offset: 0x0011A358
		public ToolStripPanelCell(ToolStripPanelRow parent, Control control)
		{
			this.ToolStripPanelRow = parent;
			this._wrappedToolStrip = (control as ToolStrip);
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (this._wrappedToolStrip == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("TypedControlCollectionShouldBeOfType", new object[]
				{
					typeof(ToolStrip).Name
				}), new object[0]), control.GetType().Name);
			}
			CommonProperties.SetAutoSize(this, true);
			this._wrappedToolStrip.LocationChanging += this.OnToolStripLocationChanging;
			this._wrappedToolStrip.VisibleChanged += this.OnToolStripVisibleChanged;
		}

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x06004253 RID: 16979 RVA: 0x0011C222 File Offset: 0x0011A422
		// (set) Token: 0x06004254 RID: 16980 RVA: 0x0011C22A File Offset: 0x0011A42A
		public Rectangle CachedBounds
		{
			get
			{
				return this.cachedBounds;
			}
			set
			{
				this.cachedBounds = value;
			}
		}

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06004255 RID: 16981 RVA: 0x0011C233 File Offset: 0x0011A433
		public Control Control
		{
			get
			{
				return this._wrappedToolStrip;
			}
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06004256 RID: 16982 RVA: 0x0011C23B File Offset: 0x0011A43B
		public bool ControlInDesignMode
		{
			get
			{
				return this._wrappedToolStrip != null && this._wrappedToolStrip.IsInDesignMode;
			}
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06004257 RID: 16983 RVA: 0x0011C233 File Offset: 0x0011A433
		public IArrangedElement InnerElement
		{
			get
			{
				return this._wrappedToolStrip;
			}
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06004258 RID: 16984 RVA: 0x0011C233 File Offset: 0x0011A433
		public ISupportToolStripPanel DraggedControl
		{
			get
			{
				return this._wrappedToolStrip;
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06004259 RID: 16985 RVA: 0x0011C252 File Offset: 0x0011A452
		// (set) Token: 0x0600425A RID: 16986 RVA: 0x0011C25A File Offset: 0x0011A45A
		public ToolStripPanelRow ToolStripPanelRow
		{
			get
			{
				return this.parent;
			}
			set
			{
				if (this.parent != value)
				{
					if (this.parent != null)
					{
						((IList)this.parent.Cells).Remove(this);
					}
					this.parent = value;
					base.Margin = Padding.Empty;
				}
			}
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x0600425B RID: 16987 RVA: 0x0011C290 File Offset: 0x0011A490
		// (set) Token: 0x0600425C RID: 16988 RVA: 0x0011C2BF File Offset: 0x0011A4BF
		public override bool Visible
		{
			get
			{
				return this.Control != null && this.Control.ParentInternal == this.ToolStripPanelRow.ToolStripPanel && this.InnerElement.ParticipatesInLayout;
			}
			set
			{
				this.Control.Visible = value;
			}
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x0600425D RID: 16989 RVA: 0x0011C2CD File Offset: 0x0011A4CD
		public Size MaximumSize
		{
			get
			{
				return this.maxSize;
			}
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x0600425E RID: 16990 RVA: 0x00027845 File Offset: 0x00025A45
		public override LayoutEngine LayoutEngine
		{
			get
			{
				return DefaultLayout.Instance;
			}
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x0011C252 File Offset: 0x0011A452
		protected override IArrangedElement GetContainer()
		{
			return this.parent;
		}

		// Token: 0x06004260 RID: 16992 RVA: 0x0011C2D5 File Offset: 0x0011A4D5
		public int Grow(int growBy)
		{
			if (this.ToolStripPanelRow.Orientation == Orientation.Vertical)
			{
				return this.GrowVertical(growBy);
			}
			return this.GrowHorizontal(growBy);
		}

		// Token: 0x06004261 RID: 16993 RVA: 0x0011C2F4 File Offset: 0x0011A4F4
		private int GrowVertical(int growBy)
		{
			if (this.MaximumSize.Height >= this.Control.PreferredSize.Height)
			{
				return 0;
			}
			if (this.MaximumSize.Height + growBy >= this.Control.PreferredSize.Height)
			{
				int result = this.Control.PreferredSize.Height - this.MaximumSize.Height;
				this.maxSize = LayoutUtils.MaxSize;
				return result;
			}
			if (this.MaximumSize.Height + growBy < this.Control.PreferredSize.Height)
			{
				this.maxSize.Height = this.maxSize.Height + growBy;
				return growBy;
			}
			return 0;
		}

		// Token: 0x06004262 RID: 16994 RVA: 0x0011C3B8 File Offset: 0x0011A5B8
		private int GrowHorizontal(int growBy)
		{
			if (this.MaximumSize.Width >= this.Control.PreferredSize.Width)
			{
				return 0;
			}
			if (this.MaximumSize.Width + growBy >= this.Control.PreferredSize.Width)
			{
				int result = this.Control.PreferredSize.Width - this.MaximumSize.Width;
				this.maxSize = LayoutUtils.MaxSize;
				return result;
			}
			if (this.MaximumSize.Width + growBy < this.Control.PreferredSize.Width)
			{
				this.maxSize.Width = this.maxSize.Width + growBy;
				return growBy;
			}
			return 0;
		}

		// Token: 0x06004263 RID: 16995 RVA: 0x0011C47C File Offset: 0x0011A67C
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					if (this._wrappedToolStrip != null)
					{
						this._wrappedToolStrip.LocationChanging -= this.OnToolStripLocationChanging;
						this._wrappedToolStrip.VisibleChanged -= this.OnToolStripVisibleChanged;
					}
					this._wrappedToolStrip = null;
					if (this.parent != null)
					{
						((IList)this.parent.Cells).Remove(this);
					}
					this.parent = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06004264 RID: 16996 RVA: 0x0011C504 File Offset: 0x0011A704
		protected override ArrangedElementCollection GetChildren()
		{
			return ArrangedElementCollection.Empty;
		}

		// Token: 0x06004265 RID: 16997 RVA: 0x0011C50C File Offset: 0x0011A70C
		public override Size GetPreferredSize(Size constrainingSize)
		{
			ISupportToolStripPanel draggedControl = this.DraggedControl;
			Size result = Size.Empty;
			if (draggedControl.Stretch)
			{
				if (this.ToolStripPanelRow.Orientation == Orientation.Horizontal)
				{
					constrainingSize.Width = this.ToolStripPanelRow.Bounds.Width;
					result = this._wrappedToolStrip.GetPreferredSize(constrainingSize);
					result.Width = constrainingSize.Width;
				}
				else
				{
					constrainingSize.Height = this.ToolStripPanelRow.Bounds.Height;
					result = this._wrappedToolStrip.GetPreferredSize(constrainingSize);
					result.Height = constrainingSize.Height;
				}
			}
			else
			{
				result = ((!this._wrappedToolStrip.AutoSize) ? this._wrappedToolStrip.Size : this._wrappedToolStrip.GetPreferredSize(constrainingSize));
			}
			return result;
		}

		// Token: 0x06004266 RID: 16998 RVA: 0x0011C5D4 File Offset: 0x0011A7D4
		protected override void SetBoundsCore(Rectangle bounds, BoundsSpecified specified)
		{
			this.currentlySizing = true;
			this.CachedBounds = bounds;
			try
			{
				if (this.DraggedControl.IsCurrentlyDragging)
				{
					if (this.ToolStripPanelRow.Cells[this.ToolStripPanelRow.Cells.Count - 1] == this)
					{
						Rectangle displayRectangle = this.ToolStripPanelRow.DisplayRectangle;
						if (this.ToolStripPanelRow.Orientation == Orientation.Horizontal)
						{
							int num = bounds.Right - displayRectangle.Right;
							if (num > 0 && bounds.Width > num)
							{
								bounds.Width -= num;
							}
						}
						else
						{
							int num2 = bounds.Bottom - displayRectangle.Bottom;
							if (num2 > 0 && bounds.Height > num2)
							{
								bounds.Height -= num2;
							}
						}
					}
					base.SetBoundsCore(bounds, specified);
					this.InnerElement.SetBounds(bounds, specified);
				}
				else if (!this.ToolStripPanelRow.CachedBoundsMode)
				{
					base.SetBoundsCore(bounds, specified);
					this.InnerElement.SetBounds(bounds, specified);
				}
			}
			finally
			{
				this.currentlySizing = false;
			}
		}

		// Token: 0x06004267 RID: 16999 RVA: 0x0011C6EC File Offset: 0x0011A8EC
		public int Shrink(int shrinkBy)
		{
			if (this.ToolStripPanelRow.Orientation == Orientation.Vertical)
			{
				return this.ShrinkVertical(shrinkBy);
			}
			return this.ShrinkHorizontal(shrinkBy);
		}

		// Token: 0x06004268 RID: 17000 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		private int ShrinkHorizontal(int shrinkBy)
		{
			return 0;
		}

		// Token: 0x06004269 RID: 17001 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		private int ShrinkVertical(int shrinkBy)
		{
			return 0;
		}

		// Token: 0x0600426A RID: 17002 RVA: 0x0011C70C File Offset: 0x0011A90C
		private void OnToolStripLocationChanging(object sender, ToolStripLocationCancelEventArgs e)
		{
			if (this.ToolStripPanelRow == null)
			{
				return;
			}
			if (!this.currentlySizing && !this.currentlyDragging)
			{
				try
				{
					this.currentlyDragging = true;
					Point newLocation = e.NewLocation;
					if (this.ToolStripPanelRow != null && this.ToolStripPanelRow.Bounds == Rectangle.Empty)
					{
						this.ToolStripPanelRow.ToolStripPanel.PerformUpdate(true);
					}
					if (this._wrappedToolStrip != null)
					{
						this.ToolStripPanelRow.ToolStripPanel.Join(this._wrappedToolStrip, newLocation);
					}
				}
				finally
				{
					this.currentlyDragging = false;
					e.Cancel = true;
				}
			}
		}

		// Token: 0x0600426B RID: 17003 RVA: 0x0011C7B0 File Offset: 0x0011A9B0
		private void OnToolStripVisibleChanged(object sender, EventArgs e)
		{
			if (this._wrappedToolStrip != null && !this._wrappedToolStrip.IsInDesignMode && !this._wrappedToolStrip.IsCurrentlyDragging && !this._wrappedToolStrip.IsDisposed && !this._wrappedToolStrip.Disposing)
			{
				if (!this.Control.Visible)
				{
					this.restoreOnVisibleChanged = (this.ToolStripPanelRow != null && ((IList)this.ToolStripPanelRow.Cells).Contains(this));
					return;
				}
				if (this.restoreOnVisibleChanged)
				{
					try
					{
						if (this.ToolStripPanelRow != null && ((IList)this.ToolStripPanelRow.Cells).Contains(this))
						{
							this.ToolStripPanelRow.ToolStripPanel.Join(this._wrappedToolStrip, this._wrappedToolStrip.Location);
						}
					}
					finally
					{
						this.restoreOnVisibleChanged = false;
					}
				}
			}
		}

		// Token: 0x04002540 RID: 9536
		private ToolStrip _wrappedToolStrip;

		// Token: 0x04002541 RID: 9537
		private ToolStripPanelRow parent;

		// Token: 0x04002542 RID: 9538
		private Size maxSize = LayoutUtils.MaxSize;

		// Token: 0x04002543 RID: 9539
		private bool currentlySizing;

		// Token: 0x04002544 RID: 9540
		private bool currentlyDragging;

		// Token: 0x04002545 RID: 9541
		private bool restoreOnVisibleChanged;

		// Token: 0x04002546 RID: 9542
		private Rectangle cachedBounds = Rectangle.Empty;
	}
}
