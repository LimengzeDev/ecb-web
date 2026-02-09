using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003E3 RID: 995
	[ToolboxItem(false)]
	public class ToolStripPanelRow : Component, IArrangedElement, IComponent, IDisposable
	{
		// Token: 0x0600427E RID: 17022 RVA: 0x0011C902 File Offset: 0x0011AB02
		public ToolStripPanelRow(ToolStripPanel parent) : this(parent, true)
		{
		}

		// Token: 0x0600427F RID: 17023 RVA: 0x0011C90C File Offset: 0x0011AB0C
		internal ToolStripPanelRow(ToolStripPanel parent, bool visible)
		{
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.minAllowedWidth = DpiHelper.LogicalToDeviceUnitsX(50);
			}
			this.parent = parent;
			this.state[ToolStripPanelRow.stateVisible] = visible;
			this.state[ToolStripPanelRow.stateDisposing | ToolStripPanelRow.stateLocked | ToolStripPanelRow.stateInitialized] = false;
			using (new LayoutTransaction(parent, this, null))
			{
				this.Margin = this.DefaultMargin;
				CommonProperties.SetAutoSize(this, true);
			}
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06004280 RID: 17024 RVA: 0x0011C9C0 File Offset: 0x0011ABC0
		public Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06004281 RID: 17025 RVA: 0x0011C9C8 File Offset: 0x0011ABC8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ControlControlsDescr")]
		public Control[] Controls
		{
			get
			{
				Control[] array = new Control[this.ControlsInternal.Count];
				this.ControlsInternal.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06004282 RID: 17026 RVA: 0x0011C9F4 File Offset: 0x0011ABF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ControlControlsDescr")]
		internal ToolStripPanelRow.ToolStripPanelRowControlCollection ControlsInternal
		{
			get
			{
				ToolStripPanelRow.ToolStripPanelRowControlCollection toolStripPanelRowControlCollection = (ToolStripPanelRow.ToolStripPanelRowControlCollection)this.Properties.GetObject(ToolStripPanelRow.PropControlsCollection);
				if (toolStripPanelRowControlCollection == null)
				{
					toolStripPanelRowControlCollection = this.CreateControlsInstance();
					this.Properties.SetObject(ToolStripPanelRow.PropControlsCollection, toolStripPanelRowControlCollection);
				}
				return toolStripPanelRowControlCollection;
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06004283 RID: 17027 RVA: 0x0011CA33 File Offset: 0x0011AC33
		internal ArrangedElementCollection Cells
		{
			get
			{
				return this.ControlsInternal.Cells;
			}
		}

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06004284 RID: 17028 RVA: 0x0011CA40 File Offset: 0x0011AC40
		// (set) Token: 0x06004285 RID: 17029 RVA: 0x0011CA52 File Offset: 0x0011AC52
		internal bool CachedBoundsMode
		{
			get
			{
				return this.state[ToolStripPanelRow.stateCachedBoundsMode];
			}
			set
			{
				this.state[ToolStripPanelRow.stateCachedBoundsMode] = value;
			}
		}

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06004286 RID: 17030 RVA: 0x0011CA65 File Offset: 0x0011AC65
		private ToolStripPanelRow.ToolStripPanelRowManager RowManager
		{
			get
			{
				if (this.rowManager == null)
				{
					this.rowManager = ((this.Orientation == Orientation.Horizontal) ? new ToolStripPanelRow.HorizontalRowManager(this) : new ToolStripPanelRow.VerticalRowManager(this));
					this.Initialized = true;
				}
				return this.rowManager;
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06004287 RID: 17031 RVA: 0x0011CA98 File Offset: 0x0011AC98
		protected virtual Padding DefaultMargin
		{
			get
			{
				ToolStripPanelCell nextVisibleCell = this.RowManager.GetNextVisibleCell(0, true);
				if (nextVisibleCell != null && nextVisibleCell.DraggedControl != null && nextVisibleCell.DraggedControl.Stretch)
				{
					Padding rowMargin = this.ToolStripPanel.RowMargin;
					if (this.Orientation == Orientation.Horizontal)
					{
						rowMargin.Left = 0;
						rowMargin.Right = 0;
					}
					else
					{
						rowMargin.Top = 0;
						rowMargin.Bottom = 0;
					}
					return rowMargin;
				}
				return this.ToolStripPanel.RowMargin;
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06004288 RID: 17032 RVA: 0x00011AA9 File Offset: 0x0000FCA9
		protected virtual Padding DefaultPadding
		{
			get
			{
				return Padding.Empty;
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06004289 RID: 17033 RVA: 0x0011CB0E File Offset: 0x0011AD0E
		public Rectangle DisplayRectangle
		{
			get
			{
				return this.RowManager.DisplayRectangle;
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x0600428A RID: 17034 RVA: 0x000A7944 File Offset: 0x000A5B44
		public LayoutEngine LayoutEngine
		{
			get
			{
				return FlowLayout.Instance;
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x0600428B RID: 17035 RVA: 0x0011CB1B File Offset: 0x0011AD1B
		internal bool Locked
		{
			get
			{
				return this.state[ToolStripPanelRow.stateLocked];
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x0600428C RID: 17036 RVA: 0x0011CB2D File Offset: 0x0011AD2D
		// (set) Token: 0x0600428D RID: 17037 RVA: 0x0011CB3F File Offset: 0x0011AD3F
		private bool Initialized
		{
			get
			{
				return this.state[ToolStripPanelRow.stateInitialized];
			}
			set
			{
				this.state[ToolStripPanelRow.stateInitialized] = value;
			}
		}

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x0600428E RID: 17038 RVA: 0x00011AC5 File Offset: 0x0000FCC5
		// (set) Token: 0x0600428F RID: 17039 RVA: 0x0011CB52 File Offset: 0x0011AD52
		public Padding Margin
		{
			get
			{
				return CommonProperties.GetMargin(this);
			}
			set
			{
				if (this.Margin != value)
				{
					CommonProperties.SetMargin(this, value);
				}
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06004290 RID: 17040 RVA: 0x0011CB69 File Offset: 0x0011AD69
		// (set) Token: 0x06004291 RID: 17041 RVA: 0x0011CB77 File Offset: 0x0011AD77
		public virtual Padding Padding
		{
			get
			{
				return CommonProperties.GetPadding(this, this.DefaultPadding);
			}
			set
			{
				if (this.Padding != value)
				{
					CommonProperties.SetPadding(this, value);
				}
			}
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06004292 RID: 17042 RVA: 0x0011CB8E File Offset: 0x0011AD8E
		internal Control ParentInternal
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06004293 RID: 17043 RVA: 0x0011CB96 File Offset: 0x0011AD96
		internal PropertyStore Properties
		{
			get
			{
				return this.propertyStore;
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06004294 RID: 17044 RVA: 0x0011CB8E File Offset: 0x0011AD8E
		public ToolStripPanel ToolStripPanel
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06004295 RID: 17045 RVA: 0x0011CB9E File Offset: 0x0011AD9E
		internal bool Visible
		{
			get
			{
				return this.state[ToolStripPanelRow.stateVisible];
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06004296 RID: 17046 RVA: 0x0011CBB0 File Offset: 0x0011ADB0
		public Orientation Orientation
		{
			get
			{
				return this.ToolStripPanel.Orientation;
			}
		}

		// Token: 0x06004297 RID: 17047 RVA: 0x0011CBBD File Offset: 0x0011ADBD
		public bool CanMove(ToolStrip toolStripToDrag)
		{
			return !this.ToolStripPanel.Locked && !this.Locked && this.RowManager.CanMove(toolStripToDrag);
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x0011CBE2 File Offset: 0x0011ADE2
		private ToolStripPanelRow.ToolStripPanelRowControlCollection CreateControlsInstance()
		{
			return new ToolStripPanelRow.ToolStripPanelRowControlCollection(this);
		}

		// Token: 0x06004299 RID: 17049 RVA: 0x0011CBEC File Offset: 0x0011ADEC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.state[ToolStripPanelRow.stateDisposing] = true;
					this.ControlsInternal.Clear();
				}
			}
			finally
			{
				this.state[ToolStripPanelRow.stateDisposing] = false;
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600429A RID: 17050 RVA: 0x0011CC44 File Offset: 0x0011AE44
		protected internal virtual void OnControlAdded(Control control, int index)
		{
			ISupportToolStripPanel supportToolStripPanel = control as ISupportToolStripPanel;
			if (supportToolStripPanel != null)
			{
				supportToolStripPanel.ToolStripPanelRow = this;
			}
			this.RowManager.OnControlAdded(control, index);
		}

		// Token: 0x0600429B RID: 17051 RVA: 0x0011CC6F File Offset: 0x0011AE6F
		protected internal virtual void OnOrientationChanged()
		{
			this.rowManager = null;
		}

		// Token: 0x0600429C RID: 17052 RVA: 0x0011CC78 File Offset: 0x0011AE78
		protected void OnBoundsChanged(Rectangle oldBounds, Rectangle newBounds)
		{
			((IArrangedElement)this).PerformLayout(this, PropertyNames.Size);
			this.RowManager.OnBoundsChanged(oldBounds, newBounds);
		}

		// Token: 0x0600429D RID: 17053 RVA: 0x0011CC94 File Offset: 0x0011AE94
		protected internal virtual void OnControlRemoved(Control control, int index)
		{
			if (!this.state[ToolStripPanelRow.stateDisposing])
			{
				this.SuspendLayout();
				this.RowManager.OnControlRemoved(control, index);
				ISupportToolStripPanel supportToolStripPanel = control as ISupportToolStripPanel;
				if (supportToolStripPanel != null && supportToolStripPanel.ToolStripPanelRow == this)
				{
					supportToolStripPanel.ToolStripPanelRow = null;
				}
				this.ResumeLayout(true);
				if (this.ControlsInternal.Count <= 0)
				{
					this.ToolStripPanel.RowsInternal.Remove(this);
					base.Dispose();
				}
			}
		}

		// Token: 0x0600429E RID: 17054 RVA: 0x0011CD0C File Offset: 0x0011AF0C
		internal Size GetMinimumSize(ToolStrip toolStrip)
		{
			if (toolStrip.MinimumSize == Size.Empty)
			{
				return new Size(this.minAllowedWidth, this.minAllowedWidth);
			}
			return toolStrip.MinimumSize;
		}

		// Token: 0x0600429F RID: 17055 RVA: 0x0011CD38 File Offset: 0x0011AF38
		private void ApplyCachedBounds()
		{
			for (int i = 0; i < this.Cells.Count; i++)
			{
				IArrangedElement arrangedElement = this.Cells[i];
				if (arrangedElement.ParticipatesInLayout)
				{
					ToolStripPanelCell toolStripPanelCell = arrangedElement as ToolStripPanelCell;
					arrangedElement.SetBounds(toolStripPanelCell.CachedBounds, BoundsSpecified.None);
				}
			}
		}

		// Token: 0x060042A0 RID: 17056 RVA: 0x0011CD84 File Offset: 0x0011AF84
		protected virtual void OnLayout(LayoutEventArgs e)
		{
			if (this.Initialized && !this.state[ToolStripPanelRow.stateInLayout])
			{
				this.state[ToolStripPanelRow.stateInLayout] = true;
				try
				{
					this.Margin = this.DefaultMargin;
					this.CachedBoundsMode = true;
					try
					{
						bool flag = this.LayoutEngine.Layout(this, e);
					}
					finally
					{
						this.CachedBoundsMode = false;
					}
					if (this.RowManager.GetNextVisibleCell(this.Cells.Count - 1, false) == null)
					{
						this.ApplyCachedBounds();
					}
					else if (this.Orientation == Orientation.Horizontal)
					{
						this.OnLayoutHorizontalPostFix();
					}
					else
					{
						this.OnLayoutVerticalPostFix();
					}
				}
				finally
				{
					this.state[ToolStripPanelRow.stateInLayout] = false;
				}
			}
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x0011CE58 File Offset: 0x0011B058
		private void OnLayoutHorizontalPostFix()
		{
			ToolStripPanelCell nextVisibleCell = this.RowManager.GetNextVisibleCell(this.Cells.Count - 1, false);
			if (nextVisibleCell == null)
			{
				this.ApplyCachedBounds();
				return;
			}
			int num = nextVisibleCell.CachedBounds.Right - this.RowManager.DisplayRectangle.Right;
			if (num <= 0)
			{
				this.ApplyCachedBounds();
				return;
			}
			int[] array = new int[this.Cells.Count];
			for (int i = 0; i < this.Cells.Count; i++)
			{
				ToolStripPanelCell toolStripPanelCell = this.Cells[i] as ToolStripPanelCell;
				array[i] = toolStripPanelCell.Margin.Left;
			}
			num -= this.RowManager.FreeSpaceFromRow(num);
			for (int j = 0; j < this.Cells.Count; j++)
			{
				ToolStripPanelCell toolStripPanelCell2 = this.Cells[j] as ToolStripPanelCell;
				Rectangle cachedBounds = toolStripPanelCell2.CachedBounds;
				cachedBounds.X -= Math.Max(0, array[j] - toolStripPanelCell2.Margin.Left);
				toolStripPanelCell2.CachedBounds = cachedBounds;
			}
			if (num <= 0)
			{
				this.ApplyCachedBounds();
				return;
			}
			int[] array2 = null;
			for (int k = this.Cells.Count - 1; k >= 0; k--)
			{
				ToolStripPanelCell toolStripPanelCell3 = this.Cells[k] as ToolStripPanelCell;
				if (toolStripPanelCell3.Visible)
				{
					Size minimumSize = this.GetMinimumSize(toolStripPanelCell3.Control as ToolStrip);
					Rectangle cachedBounds2 = toolStripPanelCell3.CachedBounds;
					if (cachedBounds2.Width > minimumSize.Width)
					{
						num -= cachedBounds2.Width - minimumSize.Width;
						cachedBounds2.Width = ((num < 0) ? (minimumSize.Width + -num) : minimumSize.Width);
						for (int l = k + 1; l < this.Cells.Count; l++)
						{
							if (array2 == null)
							{
								array2 = new int[this.Cells.Count];
							}
							array2[l] += Math.Max(0, toolStripPanelCell3.CachedBounds.Width - cachedBounds2.Width);
						}
						toolStripPanelCell3.CachedBounds = cachedBounds2;
					}
				}
				if (num <= 0)
				{
					break;
				}
			}
			if (array2 != null)
			{
				for (int m = 0; m < this.Cells.Count; m++)
				{
					ToolStripPanelCell toolStripPanelCell4 = this.Cells[m] as ToolStripPanelCell;
					Rectangle cachedBounds3 = toolStripPanelCell4.CachedBounds;
					cachedBounds3.X -= array2[m];
					toolStripPanelCell4.CachedBounds = cachedBounds3;
				}
			}
			this.ApplyCachedBounds();
		}

		// Token: 0x060042A2 RID: 17058 RVA: 0x0011D0F8 File Offset: 0x0011B2F8
		private void OnLayoutVerticalPostFix()
		{
			ToolStripPanelCell nextVisibleCell = this.RowManager.GetNextVisibleCell(this.Cells.Count - 1, false);
			int num = nextVisibleCell.CachedBounds.Bottom - this.RowManager.DisplayRectangle.Bottom;
			if (num <= 0)
			{
				this.ApplyCachedBounds();
				return;
			}
			int[] array = new int[this.Cells.Count];
			for (int i = 0; i < this.Cells.Count; i++)
			{
				ToolStripPanelCell toolStripPanelCell = this.Cells[i] as ToolStripPanelCell;
				array[i] = toolStripPanelCell.Margin.Top;
			}
			num -= this.RowManager.FreeSpaceFromRow(num);
			for (int j = 0; j < this.Cells.Count; j++)
			{
				ToolStripPanelCell toolStripPanelCell2 = this.Cells[j] as ToolStripPanelCell;
				Rectangle cachedBounds = toolStripPanelCell2.CachedBounds;
				cachedBounds.X = Math.Max(0, cachedBounds.X - array[j] - toolStripPanelCell2.Margin.Top);
				toolStripPanelCell2.CachedBounds = cachedBounds;
			}
			if (num <= 0)
			{
				this.ApplyCachedBounds();
				return;
			}
			int[] array2 = null;
			for (int k = this.Cells.Count - 1; k >= 0; k--)
			{
				ToolStripPanelCell toolStripPanelCell3 = this.Cells[k] as ToolStripPanelCell;
				if (toolStripPanelCell3.Visible)
				{
					Size minimumSize = this.GetMinimumSize(toolStripPanelCell3.Control as ToolStrip);
					Rectangle cachedBounds2 = toolStripPanelCell3.CachedBounds;
					if (cachedBounds2.Height > minimumSize.Height)
					{
						num -= cachedBounds2.Height - minimumSize.Height;
						cachedBounds2.Height = ((num < 0) ? (minimumSize.Height + -num) : minimumSize.Height);
						for (int l = k + 1; l < this.Cells.Count; l++)
						{
							if (array2 == null)
							{
								array2 = new int[this.Cells.Count];
							}
							array2[l] += Math.Max(0, toolStripPanelCell3.CachedBounds.Height - cachedBounds2.Height);
						}
						toolStripPanelCell3.CachedBounds = cachedBounds2;
					}
				}
				if (num <= 0)
				{
					break;
				}
			}
			if (array2 != null)
			{
				for (int m = 0; m < this.Cells.Count; m++)
				{
					ToolStripPanelCell toolStripPanelCell4 = this.Cells[m] as ToolStripPanelCell;
					Rectangle cachedBounds3 = toolStripPanelCell4.CachedBounds;
					cachedBounds3.Y -= array2[m];
					toolStripPanelCell4.CachedBounds = cachedBounds3;
				}
			}
			this.ApplyCachedBounds();
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x0011D390 File Offset: 0x0011B590
		private void SetBounds(Rectangle bounds)
		{
			if (bounds != this.bounds)
			{
				Rectangle oldBounds = this.bounds;
				this.bounds = bounds;
				this.OnBoundsChanged(oldBounds, bounds);
			}
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x0011D3C1 File Offset: 0x0011B5C1
		private void SuspendLayout()
		{
			this.suspendCount++;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x0011D3D1 File Offset: 0x0011B5D1
		private void ResumeLayout(bool performLayout)
		{
			this.suspendCount--;
			if (performLayout)
			{
				((IArrangedElement)this).PerformLayout(this, null);
			}
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x060042A6 RID: 17062 RVA: 0x0011D3EC File Offset: 0x0011B5EC
		ArrangedElementCollection IArrangedElement.Children
		{
			get
			{
				return this.Cells;
			}
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x060042A7 RID: 17063 RVA: 0x0011D3F4 File Offset: 0x0011B5F4
		IArrangedElement IArrangedElement.Container
		{
			get
			{
				return this.ToolStripPanel;
			}
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x060042A8 RID: 17064 RVA: 0x0011D3FC File Offset: 0x0011B5FC
		Rectangle IArrangedElement.DisplayRectangle
		{
			get
			{
				return this.Bounds;
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x060042A9 RID: 17065 RVA: 0x0011D411 File Offset: 0x0011B611
		bool IArrangedElement.ParticipatesInLayout
		{
			get
			{
				return this.Visible;
			}
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x060042AA RID: 17066 RVA: 0x0011D419 File Offset: 0x0011B619
		PropertyStore IArrangedElement.Properties
		{
			get
			{
				return this.Properties;
			}
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x0011D424 File Offset: 0x0011B624
		Size IArrangedElement.GetPreferredSize(Size constrainingSize)
		{
			Size result = this.LayoutEngine.GetPreferredSize(this, constrainingSize - this.Padding.Size) + this.Padding.Size;
			if (this.Orientation == Orientation.Horizontal && this.ParentInternal != null)
			{
				result.Width = this.DisplayRectangle.Width;
			}
			else
			{
				result.Height = this.DisplayRectangle.Height;
			}
			return result;
		}

		// Token: 0x060042AC RID: 17068 RVA: 0x0011D4A2 File Offset: 0x0011B6A2
		void IArrangedElement.SetBounds(Rectangle bounds, BoundsSpecified specified)
		{
			this.SetBounds(bounds);
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x0011D4AB File Offset: 0x0011B6AB
		void IArrangedElement.PerformLayout(IArrangedElement container, string propertyName)
		{
			if (this.suspendCount <= 0)
			{
				this.OnLayout(new LayoutEventArgs(container, propertyName));
			}
		}

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x060042AE RID: 17070 RVA: 0x0011D4C3 File Offset: 0x0011B6C3
		internal Rectangle DragBounds
		{
			get
			{
				return this.RowManager.DragBounds;
			}
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x0011D4D0 File Offset: 0x0011B6D0
		internal void MoveControl(ToolStrip movingControl, Point startClientLocation, Point endClientLocation)
		{
			this.RowManager.MoveControl(movingControl, startClientLocation, endClientLocation);
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x0011D4E0 File Offset: 0x0011B6E0
		internal void JoinRow(ToolStrip toolStripToDrag, Point locationToDrag)
		{
			this.RowManager.JoinRow(toolStripToDrag, locationToDrag);
		}

		// Token: 0x060042B1 RID: 17073 RVA: 0x0011D4EF File Offset: 0x0011B6EF
		internal void LeaveRow(ToolStrip toolStripToDrag)
		{
			this.RowManager.LeaveRow(toolStripToDrag);
			if (this.ControlsInternal.Count == 0)
			{
				this.ToolStripPanel.RowsInternal.Remove(this);
				base.Dispose();
			}
		}

		// Token: 0x060042B2 RID: 17074 RVA: 0x0000704A File Offset: 0x0000524A
		[Conditional("DEBUG")]
		private void PrintPlacements(int index)
		{
		}

		// Token: 0x0400254D RID: 9549
		private Rectangle bounds = Rectangle.Empty;

		// Token: 0x0400254E RID: 9550
		private ToolStripPanel parent;

		// Token: 0x0400254F RID: 9551
		private BitVector32 state;

		// Token: 0x04002550 RID: 9552
		private PropertyStore propertyStore = new PropertyStore();

		// Token: 0x04002551 RID: 9553
		private int suspendCount;

		// Token: 0x04002552 RID: 9554
		private ToolStripPanelRow.ToolStripPanelRowManager rowManager;

		// Token: 0x04002553 RID: 9555
		private const int MINALLOWEDWIDTH = 50;

		// Token: 0x04002554 RID: 9556
		private int minAllowedWidth = 50;

		// Token: 0x04002555 RID: 9557
		private static readonly int stateVisible = BitVector32.CreateMask();

		// Token: 0x04002556 RID: 9558
		private static readonly int stateDisposing = BitVector32.CreateMask(ToolStripPanelRow.stateVisible);

		// Token: 0x04002557 RID: 9559
		private static readonly int stateLocked = BitVector32.CreateMask(ToolStripPanelRow.stateDisposing);

		// Token: 0x04002558 RID: 9560
		private static readonly int stateInitialized = BitVector32.CreateMask(ToolStripPanelRow.stateLocked);

		// Token: 0x04002559 RID: 9561
		private static readonly int stateCachedBoundsMode = BitVector32.CreateMask(ToolStripPanelRow.stateInitialized);

		// Token: 0x0400255A RID: 9562
		private static readonly int stateInLayout = BitVector32.CreateMask(ToolStripPanelRow.stateCachedBoundsMode);

		// Token: 0x0400255B RID: 9563
		private static readonly int PropControlsCollection = PropertyStore.CreateKey();

		// Token: 0x0400255C RID: 9564
		internal static TraceSwitch ToolStripPanelRowCreationDebug;

		// Token: 0x0400255D RID: 9565
		internal static readonly TraceSwitch ToolStripPanelMouseDebug;

		// Token: 0x02000745 RID: 1861
		private abstract class ToolStripPanelRowManager
		{
			// Token: 0x060061AA RID: 25002 RVA: 0x0018FA30 File Offset: 0x0018DC30
			public ToolStripPanelRowManager(ToolStripPanelRow owner)
			{
				this.owner = owner;
			}

			// Token: 0x060061AB RID: 25003 RVA: 0x0018FA40 File Offset: 0x0018DC40
			public virtual bool CanMove(ToolStrip toolStripToDrag)
			{
				if (toolStripToDrag != null && ((ISupportToolStripPanel)toolStripToDrag).Stretch)
				{
					return false;
				}
				foreach (object obj in this.Row.ControlsInternal)
				{
					Control control = (Control)obj;
					ISupportToolStripPanel supportToolStripPanel = control as ISupportToolStripPanel;
					if (supportToolStripPanel != null && supportToolStripPanel.Stretch)
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x17001753 RID: 5971
			// (get) Token: 0x060061AC RID: 25004 RVA: 0x0004C249 File Offset: 0x0004A449
			public virtual Rectangle DragBounds
			{
				get
				{
					return Rectangle.Empty;
				}
			}

			// Token: 0x17001754 RID: 5972
			// (get) Token: 0x060061AD RID: 25005 RVA: 0x0004C249 File Offset: 0x0004A449
			public virtual Rectangle DisplayRectangle
			{
				get
				{
					return Rectangle.Empty;
				}
			}

			// Token: 0x17001755 RID: 5973
			// (get) Token: 0x060061AE RID: 25006 RVA: 0x0018FAC4 File Offset: 0x0018DCC4
			public ToolStripPanel ToolStripPanel
			{
				get
				{
					return this.owner.ToolStripPanel;
				}
			}

			// Token: 0x17001756 RID: 5974
			// (get) Token: 0x060061AF RID: 25007 RVA: 0x0018FAD1 File Offset: 0x0018DCD1
			public ToolStripPanelRow Row
			{
				get
				{
					return this.owner;
				}
			}

			// Token: 0x17001757 RID: 5975
			// (get) Token: 0x060061B0 RID: 25008 RVA: 0x0018FAD9 File Offset: 0x0018DCD9
			public FlowLayoutSettings FlowLayoutSettings
			{
				get
				{
					if (this.flowLayoutSettings == null)
					{
						this.flowLayoutSettings = new FlowLayoutSettings(this.owner);
					}
					return this.flowLayoutSettings;
				}
			}

			// Token: 0x060061B1 RID: 25009 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			protected internal virtual int FreeSpaceFromRow(int spaceToFree)
			{
				return 0;
			}

			// Token: 0x060061B2 RID: 25010 RVA: 0x0018FAFC File Offset: 0x0018DCFC
			protected virtual int Grow(int index, int growBy)
			{
				int result = 0;
				if (index >= 0 && index < this.Row.ControlsInternal.Count - 1)
				{
					ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)this.Row.Cells[index];
					if (toolStripPanelCell.Visible)
					{
						result = toolStripPanelCell.Grow(growBy);
					}
				}
				return result;
			}

			// Token: 0x060061B3 RID: 25011 RVA: 0x0018FB4C File Offset: 0x0018DD4C
			public ToolStripPanelCell GetNextVisibleCell(int index, bool forward)
			{
				if (forward)
				{
					for (int i = index; i < this.Row.Cells.Count; i++)
					{
						ToolStripPanelCell toolStripPanelCell = this.Row.Cells[i] as ToolStripPanelCell;
						if ((toolStripPanelCell.Visible || (this.owner.parent.Visible && toolStripPanelCell.ControlInDesignMode)) && toolStripPanelCell.ToolStripPanelRow == this.owner)
						{
							return toolStripPanelCell;
						}
					}
				}
				else
				{
					for (int j = index; j >= 0; j--)
					{
						ToolStripPanelCell toolStripPanelCell2 = this.Row.Cells[j] as ToolStripPanelCell;
						if ((toolStripPanelCell2.Visible || (this.owner.parent.Visible && toolStripPanelCell2.ControlInDesignMode)) && toolStripPanelCell2.ToolStripPanelRow == this.owner)
						{
							return toolStripPanelCell2;
						}
					}
				}
				return null;
			}

			// Token: 0x060061B4 RID: 25012 RVA: 0x0018FC18 File Offset: 0x0018DE18
			protected virtual int GrowControlsAfter(int index, int growBy)
			{
				if (growBy < 0)
				{
					return 0;
				}
				int num = growBy;
				for (int i = index + 1; i < this.Row.ControlsInternal.Count; i++)
				{
					int num2 = this.Grow(i, num);
					if (num2 >= 0)
					{
						num -= num2;
						if (num <= 0)
						{
							return growBy;
						}
					}
				}
				return growBy - num;
			}

			// Token: 0x060061B5 RID: 25013 RVA: 0x0018FC64 File Offset: 0x0018DE64
			protected virtual int GrowControlsBefore(int index, int growBy)
			{
				if (growBy < 0)
				{
					return 0;
				}
				int num = growBy;
				for (int i = index - 1; i >= 0; i--)
				{
					num -= this.Grow(i, num);
					if (num <= 0)
					{
						return growBy;
					}
				}
				return growBy - num;
			}

			// Token: 0x060061B6 RID: 25014 RVA: 0x0000704A File Offset: 0x0000524A
			public virtual void MoveControl(ToolStrip movingControl, Point startClientLocation, Point endClientLocation)
			{
			}

			// Token: 0x060061B7 RID: 25015 RVA: 0x0000704A File Offset: 0x0000524A
			public virtual void LeaveRow(ToolStrip toolStripToDrag)
			{
			}

			// Token: 0x060061B8 RID: 25016 RVA: 0x0000704A File Offset: 0x0000524A
			public virtual void JoinRow(ToolStrip toolStripToDrag, Point locationToDrag)
			{
			}

			// Token: 0x060061B9 RID: 25017 RVA: 0x0000704A File Offset: 0x0000524A
			protected internal virtual void OnControlAdded(Control c, int index)
			{
			}

			// Token: 0x060061BA RID: 25018 RVA: 0x0000704A File Offset: 0x0000524A
			protected internal virtual void OnControlRemoved(Control c, int index)
			{
			}

			// Token: 0x060061BB RID: 25019 RVA: 0x0000704A File Offset: 0x0000524A
			protected internal virtual void OnBoundsChanged(Rectangle oldBounds, Rectangle newBounds)
			{
			}

			// Token: 0x0400419F RID: 16799
			private FlowLayoutSettings flowLayoutSettings;

			// Token: 0x040041A0 RID: 16800
			private ToolStripPanelRow owner;
		}

		// Token: 0x02000746 RID: 1862
		private class HorizontalRowManager : ToolStripPanelRow.ToolStripPanelRowManager
		{
			// Token: 0x060061BC RID: 25020 RVA: 0x0018FC9B File Offset: 0x0018DE9B
			public HorizontalRowManager(ToolStripPanelRow owner) : base(owner)
			{
				owner.SuspendLayout();
				base.FlowLayoutSettings.WrapContents = false;
				base.FlowLayoutSettings.FlowDirection = FlowDirection.LeftToRight;
				owner.ResumeLayout(false);
			}

			// Token: 0x17001758 RID: 5976
			// (get) Token: 0x060061BD RID: 25021 RVA: 0x0018FCCC File Offset: 0x0018DECC
			public override Rectangle DisplayRectangle
			{
				get
				{
					Rectangle displayRectangle = ((IArrangedElement)base.Row).DisplayRectangle;
					if (base.ToolStripPanel != null)
					{
						Rectangle displayRectangle2 = base.ToolStripPanel.DisplayRectangle;
						if ((!base.ToolStripPanel.Visible || LayoutUtils.IsZeroWidthOrHeight(displayRectangle2)) && base.ToolStripPanel.ParentInternal != null)
						{
							displayRectangle.Width = base.ToolStripPanel.ParentInternal.DisplayRectangle.Width - (base.ToolStripPanel.Margin.Horizontal + base.ToolStripPanel.Padding.Horizontal) - base.Row.Margin.Horizontal;
						}
						else
						{
							displayRectangle.Width = displayRectangle2.Width - base.Row.Margin.Horizontal;
						}
					}
					return displayRectangle;
				}
			}

			// Token: 0x17001759 RID: 5977
			// (get) Token: 0x060061BE RID: 25022 RVA: 0x0018FDA0 File Offset: 0x0018DFA0
			public override Rectangle DragBounds
			{
				get
				{
					Rectangle bounds = base.Row.Bounds;
					int num = base.ToolStripPanel.RowsInternal.IndexOf(base.Row);
					if (num > 0)
					{
						Rectangle bounds2 = base.ToolStripPanel.RowsInternal[num - 1].Bounds;
						int num2 = bounds2.Y + bounds2.Height - (bounds2.Height >> 2);
						bounds.Height += bounds.Y - num2;
						bounds.Y = num2;
					}
					if (num < base.ToolStripPanel.RowsInternal.Count - 1)
					{
						Rectangle bounds3 = base.ToolStripPanel.RowsInternal[num + 1].Bounds;
						bounds.Height += (bounds3.Height >> 2) + base.Row.Margin.Bottom + base.ToolStripPanel.RowsInternal[num + 1].Margin.Top;
					}
					bounds.Width += base.Row.Margin.Horizontal + base.ToolStripPanel.Padding.Horizontal + 5;
					bounds.X -= base.Row.Margin.Left + base.ToolStripPanel.Padding.Left + 4;
					return bounds;
				}
			}

			// Token: 0x060061BF RID: 25023 RVA: 0x0018FF18 File Offset: 0x0018E118
			public override bool CanMove(ToolStrip toolStripToDrag)
			{
				if (base.CanMove(toolStripToDrag))
				{
					Size sz = Size.Empty;
					for (int i = 0; i < base.Row.ControlsInternal.Count; i++)
					{
						sz += base.Row.GetMinimumSize(base.Row.ControlsInternal[i] as ToolStrip);
					}
					return (sz + base.Row.GetMinimumSize(toolStripToDrag)).Width < this.DisplayRectangle.Width;
				}
				return false;
			}

			// Token: 0x060061C0 RID: 25024 RVA: 0x0018FFA4 File Offset: 0x0018E1A4
			protected internal override int FreeSpaceFromRow(int spaceToFree)
			{
				int num = spaceToFree;
				if (spaceToFree > 0)
				{
					ToolStripPanelCell nextVisibleCell = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
					if (nextVisibleCell == null)
					{
						return 0;
					}
					Padding margin = nextVisibleCell.Margin;
					if (margin.Left >= spaceToFree)
					{
						margin.Left -= spaceToFree;
						margin.Right = 0;
						spaceToFree = 0;
					}
					else
					{
						spaceToFree -= nextVisibleCell.Margin.Left;
						margin.Left = 0;
						margin.Right = 0;
					}
					nextVisibleCell.Margin = margin;
					spaceToFree -= this.MoveLeft(base.Row.Cells.Count - 1, spaceToFree);
					if (spaceToFree > 0)
					{
						spaceToFree -= nextVisibleCell.Shrink(spaceToFree);
					}
				}
				return num - Math.Max(0, spaceToFree);
			}

			// Token: 0x060061C1 RID: 25025 RVA: 0x00190064 File Offset: 0x0018E264
			public override void MoveControl(ToolStrip movingControl, Point clientStartLocation, Point clientEndLocation)
			{
				if (base.Row.Locked)
				{
					return;
				}
				if (!this.DragBounds.Contains(clientEndLocation))
				{
					base.MoveControl(movingControl, clientStartLocation, clientEndLocation);
					return;
				}
				int index = base.Row.ControlsInternal.IndexOf(movingControl);
				int num = clientEndLocation.X - clientStartLocation.X;
				if (num < 0)
				{
					this.MoveLeft(index, num * -1);
					return;
				}
				this.MoveRight(index, num);
			}

			// Token: 0x060061C2 RID: 25026 RVA: 0x001900D8 File Offset: 0x0018E2D8
			private int MoveLeft(int index, int spaceToFree)
			{
				int num = 0;
				base.Row.SuspendLayout();
				try
				{
					if (spaceToFree == 0 || index < 0)
					{
						return 0;
					}
					for (int i = index; i >= 0; i--)
					{
						ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.Row.Cells[i];
						if (toolStripPanelCell.Visible || toolStripPanelCell.ControlInDesignMode)
						{
							int num2 = spaceToFree - num;
							Padding margin = toolStripPanelCell.Margin;
							if (margin.Horizontal >= num2)
							{
								num += num2;
								margin.Left -= num2;
								margin.Right = 0;
								toolStripPanelCell.Margin = margin;
							}
							else
							{
								num += toolStripPanelCell.Margin.Horizontal;
								margin.Left = 0;
								margin.Right = 0;
								toolStripPanelCell.Margin = margin;
							}
							if (num >= spaceToFree)
							{
								if (index + 1 < base.Row.Cells.Count)
								{
									toolStripPanelCell = base.GetNextVisibleCell(index + 1, true);
									if (toolStripPanelCell != null)
									{
										margin = toolStripPanelCell.Margin;
										margin.Left += spaceToFree;
										toolStripPanelCell.Margin = margin;
									}
								}
								return spaceToFree;
							}
						}
					}
				}
				finally
				{
					base.Row.ResumeLayout(true);
				}
				return num;
			}

			// Token: 0x060061C3 RID: 25027 RVA: 0x00190214 File Offset: 0x0018E414
			private int MoveRight(int index, int spaceToFree)
			{
				int num = 0;
				base.Row.SuspendLayout();
				try
				{
					if (spaceToFree == 0 || index < 0 || index >= base.Row.ControlsInternal.Count)
					{
						return 0;
					}
					int i = index + 1;
					while (i < base.Row.Cells.Count)
					{
						ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.Row.Cells[i];
						if (toolStripPanelCell.Visible || toolStripPanelCell.ControlInDesignMode)
						{
							int num2 = spaceToFree - num;
							Padding margin = toolStripPanelCell.Margin;
							if (margin.Horizontal >= num2)
							{
								num += num2;
								margin.Left -= num2;
								margin.Right = 0;
								toolStripPanelCell.Margin = margin;
								break;
							}
							num += toolStripPanelCell.Margin.Horizontal;
							margin.Left = 0;
							margin.Right = 0;
							toolStripPanelCell.Margin = margin;
							break;
						}
						else
						{
							i++;
						}
					}
					if (base.Row.Cells.Count > 0 && spaceToFree > num)
					{
						ToolStripPanelCell nextVisibleCell = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
						if (nextVisibleCell != null)
						{
							num += this.DisplayRectangle.Right - nextVisibleCell.Bounds.Right;
						}
						else
						{
							num += this.DisplayRectangle.Width;
						}
					}
					if (spaceToFree <= num)
					{
						ToolStripPanelCell toolStripPanelCell = base.GetNextVisibleCell(index, true);
						if (toolStripPanelCell == null)
						{
							toolStripPanelCell = (base.Row.Cells[index] as ToolStripPanelCell);
						}
						if (toolStripPanelCell != null)
						{
							Padding margin = toolStripPanelCell.Margin;
							margin.Left += spaceToFree;
							toolStripPanelCell.Margin = margin;
						}
						return spaceToFree;
					}
					for (int j = index + 1; j < base.Row.Cells.Count; j++)
					{
						ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.Row.Cells[j];
						if (toolStripPanelCell.Visible || toolStripPanelCell.ControlInDesignMode)
						{
							int shrinkBy = spaceToFree - num;
							num += toolStripPanelCell.Shrink(shrinkBy);
							if (spaceToFree >= num)
							{
								base.Row.ResumeLayout(true);
								return spaceToFree;
							}
						}
					}
					if (base.Row.Cells.Count == 1)
					{
						ToolStripPanelCell toolStripPanelCell = base.GetNextVisibleCell(index, true);
						if (toolStripPanelCell != null)
						{
							Padding margin = toolStripPanelCell.Margin;
							margin.Left += num;
							toolStripPanelCell.Margin = margin;
						}
					}
				}
				finally
				{
					base.Row.ResumeLayout(true);
				}
				return num;
			}

			// Token: 0x060061C4 RID: 25028 RVA: 0x00190498 File Offset: 0x0018E698
			public override void LeaveRow(ToolStrip toolStripToDrag)
			{
				base.Row.SuspendLayout();
				int num = base.Row.ControlsInternal.IndexOf(toolStripToDrag);
				if (num >= 0)
				{
					if (num < base.Row.ControlsInternal.Count - 1)
					{
						ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.Row.Cells[num];
						if (toolStripPanelCell.Visible)
						{
							int num2 = toolStripPanelCell.Margin.Horizontal + toolStripPanelCell.Bounds.Width;
							ToolStripPanelCell nextVisibleCell = base.GetNextVisibleCell(num + 1, true);
							if (nextVisibleCell != null)
							{
								Padding margin = nextVisibleCell.Margin;
								margin.Left += num2;
								nextVisibleCell.Margin = margin;
							}
						}
					}
					((IList)base.Row.Cells).RemoveAt(num);
				}
				base.Row.ResumeLayout(true);
			}

			// Token: 0x060061C5 RID: 25029 RVA: 0x0000704A File Offset: 0x0000524A
			protected internal override void OnControlAdded(Control control, int index)
			{
			}

			// Token: 0x060061C6 RID: 25030 RVA: 0x0000704A File Offset: 0x0000524A
			protected internal override void OnControlRemoved(Control control, int index)
			{
			}

			// Token: 0x060061C7 RID: 25031 RVA: 0x00190568 File Offset: 0x0018E768
			public override void JoinRow(ToolStrip toolStripToDrag, Point locationToDrag)
			{
				if (!base.Row.ControlsInternal.Contains(toolStripToDrag))
				{
					base.Row.SuspendLayout();
					try
					{
						if (base.Row.ControlsInternal.Count > 0)
						{
							int i;
							for (i = 0; i < base.Row.Cells.Count; i++)
							{
								ToolStripPanelCell toolStripPanelCell = base.Row.Cells[i] as ToolStripPanelCell;
								if ((toolStripPanelCell.Visible || toolStripPanelCell.ControlInDesignMode) && (base.Row.Cells[i].Bounds.Contains(locationToDrag) || base.Row.Cells[i].Bounds.X >= locationToDrag.X))
								{
									break;
								}
							}
							Control control = base.Row.ControlsInternal[i];
							if (i < base.Row.ControlsInternal.Count)
							{
								base.Row.ControlsInternal.Insert(i, toolStripToDrag);
							}
							else
							{
								base.Row.ControlsInternal.Add(toolStripToDrag);
							}
							int num = toolStripToDrag.AutoSize ? toolStripToDrag.PreferredSize.Width : toolStripToDrag.Width;
							int num2 = num;
							if (i == 0)
							{
								num2 += locationToDrag.X;
							}
							int num3 = 0;
							if (i < base.Row.ControlsInternal.Count - 1)
							{
								ToolStripPanelCell toolStripPanelCell2 = (ToolStripPanelCell)base.Row.Cells[i + 1];
								Padding margin = toolStripPanelCell2.Margin;
								if (margin.Left > num2)
								{
									margin.Left -= num2;
									toolStripPanelCell2.Margin = margin;
									num3 = num2;
								}
								else
								{
									num3 = this.MoveRight(i + 1, num2 - num3);
									if (num3 > 0)
									{
										margin = toolStripPanelCell2.Margin;
										margin.Left = Math.Max(0, margin.Left - num3);
										toolStripPanelCell2.Margin = margin;
									}
								}
							}
							else
							{
								ToolStripPanelCell nextVisibleCell = base.GetNextVisibleCell(base.Row.Cells.Count - 2, false);
								ToolStripPanelCell nextVisibleCell2 = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
								if (nextVisibleCell != null && nextVisibleCell2 != null)
								{
									Padding margin2 = nextVisibleCell2.Margin;
									margin2.Left = Math.Max(0, locationToDrag.X - nextVisibleCell.Bounds.Right);
									nextVisibleCell2.Margin = margin2;
									num3 = num2;
								}
							}
							if (num3 < num2 && i > 0)
							{
								num3 = this.MoveLeft(i - 1, num2 - num3);
							}
							if (i == 0 && num3 - num > 0)
							{
								ToolStripPanelCell toolStripPanelCell3 = base.Row.Cells[i] as ToolStripPanelCell;
								Padding margin3 = toolStripPanelCell3.Margin;
								margin3.Left = num3 - num;
								toolStripPanelCell3.Margin = margin3;
							}
						}
						else
						{
							base.Row.ControlsInternal.Add(toolStripToDrag);
							if (base.Row.Cells.Count > 0 || toolStripToDrag.IsInDesignMode)
							{
								ToolStripPanelCell toolStripPanelCell4 = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
								if (toolStripPanelCell4 == null && toolStripToDrag.IsInDesignMode)
								{
									toolStripPanelCell4 = (ToolStripPanelCell)base.Row.Cells[base.Row.Cells.Count - 1];
								}
								if (toolStripPanelCell4 != null)
								{
									Padding margin4 = toolStripPanelCell4.Margin;
									margin4.Left = Math.Max(0, locationToDrag.X - base.Row.Margin.Left);
									toolStripPanelCell4.Margin = margin4;
								}
							}
						}
					}
					finally
					{
						base.Row.ResumeLayout(true);
					}
				}
			}

			// Token: 0x060061C8 RID: 25032 RVA: 0x00190928 File Offset: 0x0018EB28
			protected internal override void OnBoundsChanged(Rectangle oldBounds, Rectangle newBounds)
			{
				base.OnBoundsChanged(oldBounds, newBounds);
			}

			// Token: 0x040041A1 RID: 16801
			private const int DRAG_BOUNDS_INFLATE = 4;
		}

		// Token: 0x02000747 RID: 1863
		private class VerticalRowManager : ToolStripPanelRow.ToolStripPanelRowManager
		{
			// Token: 0x060061C9 RID: 25033 RVA: 0x00190932 File Offset: 0x0018EB32
			public VerticalRowManager(ToolStripPanelRow owner) : base(owner)
			{
				owner.SuspendLayout();
				base.FlowLayoutSettings.WrapContents = false;
				base.FlowLayoutSettings.FlowDirection = FlowDirection.TopDown;
				owner.ResumeLayout(false);
			}

			// Token: 0x1700175A RID: 5978
			// (get) Token: 0x060061CA RID: 25034 RVA: 0x00190960 File Offset: 0x0018EB60
			public override Rectangle DisplayRectangle
			{
				get
				{
					Rectangle displayRectangle = ((IArrangedElement)base.Row).DisplayRectangle;
					if (base.ToolStripPanel != null)
					{
						Rectangle displayRectangle2 = base.ToolStripPanel.DisplayRectangle;
						if ((!base.ToolStripPanel.Visible || LayoutUtils.IsZeroWidthOrHeight(displayRectangle2)) && base.ToolStripPanel.ParentInternal != null)
						{
							displayRectangle.Height = base.ToolStripPanel.ParentInternal.DisplayRectangle.Height - (base.ToolStripPanel.Margin.Vertical + base.ToolStripPanel.Padding.Vertical) - base.Row.Margin.Vertical;
						}
						else
						{
							displayRectangle.Height = displayRectangle2.Height - base.Row.Margin.Vertical;
						}
					}
					return displayRectangle;
				}
			}

			// Token: 0x1700175B RID: 5979
			// (get) Token: 0x060061CB RID: 25035 RVA: 0x00190A34 File Offset: 0x0018EC34
			public override Rectangle DragBounds
			{
				get
				{
					Rectangle bounds = base.Row.Bounds;
					int num = base.ToolStripPanel.RowsInternal.IndexOf(base.Row);
					if (num > 0)
					{
						Rectangle bounds2 = base.ToolStripPanel.RowsInternal[num - 1].Bounds;
						int num2 = bounds2.X + bounds2.Width - (bounds2.Width >> 2);
						bounds.Width += bounds.X - num2;
						bounds.X = num2;
					}
					if (num < base.ToolStripPanel.RowsInternal.Count - 1)
					{
						Rectangle bounds3 = base.ToolStripPanel.RowsInternal[num + 1].Bounds;
						bounds.Width += (bounds3.Width >> 2) + base.Row.Margin.Right + base.ToolStripPanel.RowsInternal[num + 1].Margin.Left;
					}
					bounds.Height += base.Row.Margin.Vertical + base.ToolStripPanel.Padding.Vertical + 5;
					bounds.Y -= base.Row.Margin.Top + base.ToolStripPanel.Padding.Top + 4;
					return bounds;
				}
			}

			// Token: 0x060061CC RID: 25036 RVA: 0x00190BAC File Offset: 0x0018EDAC
			public override bool CanMove(ToolStrip toolStripToDrag)
			{
				if (base.CanMove(toolStripToDrag))
				{
					Size sz = Size.Empty;
					for (int i = 0; i < base.Row.ControlsInternal.Count; i++)
					{
						sz += base.Row.GetMinimumSize(base.Row.ControlsInternal[i] as ToolStrip);
					}
					return (sz + base.Row.GetMinimumSize(toolStripToDrag)).Height < this.DisplayRectangle.Height;
				}
				return false;
			}

			// Token: 0x060061CD RID: 25037 RVA: 0x00190C38 File Offset: 0x0018EE38
			protected internal override int FreeSpaceFromRow(int spaceToFree)
			{
				int num = spaceToFree;
				if (spaceToFree > 0)
				{
					ToolStripPanelCell nextVisibleCell = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
					if (nextVisibleCell == null)
					{
						return 0;
					}
					Padding margin = nextVisibleCell.Margin;
					if (margin.Top >= spaceToFree)
					{
						margin.Top -= spaceToFree;
						margin.Bottom = 0;
						spaceToFree = 0;
					}
					else
					{
						spaceToFree -= nextVisibleCell.Margin.Top;
						margin.Top = 0;
						margin.Bottom = 0;
					}
					nextVisibleCell.Margin = margin;
					spaceToFree -= this.MoveUp(base.Row.Cells.Count - 1, spaceToFree);
					if (spaceToFree > 0)
					{
						spaceToFree -= nextVisibleCell.Shrink(spaceToFree);
					}
				}
				return num - Math.Max(0, spaceToFree);
			}

			// Token: 0x060061CE RID: 25038 RVA: 0x00190CF8 File Offset: 0x0018EEF8
			public override void MoveControl(ToolStrip movingControl, Point clientStartLocation, Point clientEndLocation)
			{
				if (base.Row.Locked)
				{
					return;
				}
				if (!this.DragBounds.Contains(clientEndLocation))
				{
					base.MoveControl(movingControl, clientStartLocation, clientEndLocation);
					return;
				}
				int index = base.Row.ControlsInternal.IndexOf(movingControl);
				int num = clientEndLocation.Y - clientStartLocation.Y;
				if (num < 0)
				{
					this.MoveUp(index, num * -1);
					return;
				}
				this.MoveDown(index, num);
			}

			// Token: 0x060061CF RID: 25039 RVA: 0x00190D6C File Offset: 0x0018EF6C
			private int MoveUp(int index, int spaceToFree)
			{
				int num = 0;
				base.Row.SuspendLayout();
				try
				{
					if (spaceToFree == 0 || index < 0)
					{
						return 0;
					}
					for (int i = index; i >= 0; i--)
					{
						ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.Row.Cells[i];
						if (toolStripPanelCell.Visible || toolStripPanelCell.ControlInDesignMode)
						{
							int num2 = spaceToFree - num;
							Padding margin = toolStripPanelCell.Margin;
							if (margin.Vertical >= num2)
							{
								num += num2;
								margin.Top -= num2;
								margin.Bottom = 0;
								toolStripPanelCell.Margin = margin;
							}
							else
							{
								num += toolStripPanelCell.Margin.Vertical;
								margin.Top = 0;
								margin.Bottom = 0;
								toolStripPanelCell.Margin = margin;
							}
							if (num >= spaceToFree)
							{
								if (index + 1 < base.Row.Cells.Count)
								{
									toolStripPanelCell = base.GetNextVisibleCell(index + 1, true);
									if (toolStripPanelCell != null)
									{
										margin = toolStripPanelCell.Margin;
										margin.Top += spaceToFree;
										toolStripPanelCell.Margin = margin;
									}
								}
								return spaceToFree;
							}
						}
					}
				}
				finally
				{
					base.Row.ResumeLayout(true);
				}
				return num;
			}

			// Token: 0x060061D0 RID: 25040 RVA: 0x00190EA8 File Offset: 0x0018F0A8
			private int MoveDown(int index, int spaceToFree)
			{
				int num = 0;
				base.Row.SuspendLayout();
				try
				{
					if (spaceToFree == 0 || index < 0 || index >= base.Row.ControlsInternal.Count)
					{
						return 0;
					}
					int i = index + 1;
					while (i < base.Row.Cells.Count)
					{
						ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.Row.Cells[i];
						if (toolStripPanelCell.Visible || toolStripPanelCell.ControlInDesignMode)
						{
							int num2 = spaceToFree - num;
							Padding margin = toolStripPanelCell.Margin;
							if (margin.Vertical >= num2)
							{
								num += num2;
								margin.Top -= num2;
								margin.Bottom = 0;
								toolStripPanelCell.Margin = margin;
								break;
							}
							num += toolStripPanelCell.Margin.Vertical;
							margin.Top = 0;
							margin.Bottom = 0;
							toolStripPanelCell.Margin = margin;
							break;
						}
						else
						{
							i++;
						}
					}
					if (base.Row.Cells.Count > 0 && spaceToFree > num)
					{
						ToolStripPanelCell nextVisibleCell = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
						if (nextVisibleCell != null)
						{
							num += this.DisplayRectangle.Bottom - nextVisibleCell.Bounds.Bottom;
						}
						else
						{
							num += this.DisplayRectangle.Height;
						}
					}
					if (spaceToFree <= num)
					{
						ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.Row.Cells[index];
						Padding margin = toolStripPanelCell.Margin;
						margin.Top += spaceToFree;
						toolStripPanelCell.Margin = margin;
						return spaceToFree;
					}
					for (int j = index + 1; j < base.Row.Cells.Count; j++)
					{
						ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.Row.Cells[j];
						if (toolStripPanelCell.Visible || toolStripPanelCell.ControlInDesignMode)
						{
							int shrinkBy = spaceToFree - num;
							num += toolStripPanelCell.Shrink(shrinkBy);
							if (spaceToFree >= num)
							{
								base.Row.ResumeLayout(true);
								return spaceToFree;
							}
						}
					}
					if (base.Row.Cells.Count == 1)
					{
						ToolStripPanelCell toolStripPanelCell = base.GetNextVisibleCell(index, true);
						if (toolStripPanelCell != null)
						{
							Padding margin = toolStripPanelCell.Margin;
							margin.Top += num;
							toolStripPanelCell.Margin = margin;
						}
					}
				}
				finally
				{
					base.Row.ResumeLayout(true);
				}
				return spaceToFree - num;
			}

			// Token: 0x060061D1 RID: 25041 RVA: 0x00191128 File Offset: 0x0018F328
			protected internal override void OnBoundsChanged(Rectangle oldBounds, Rectangle newBounds)
			{
				base.OnBoundsChanged(oldBounds, newBounds);
				if (base.Row.Cells.Count > 0)
				{
					ToolStripPanelCell nextVisibleCell = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
					int num = (nextVisibleCell != null) ? (nextVisibleCell.Bounds.Bottom - newBounds.Height) : 0;
					if (num > 0)
					{
						ToolStripPanelCell nextVisibleCell2 = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
						Padding margin = nextVisibleCell2.Margin;
						if (margin.Top >= num)
						{
							margin.Top -= num;
							margin.Bottom = 0;
							nextVisibleCell2.Margin = margin;
							num = 0;
						}
						else
						{
							num -= nextVisibleCell2.Margin.Top;
							margin.Top = 0;
							margin.Bottom = 0;
							nextVisibleCell2.Margin = margin;
						}
						num -= nextVisibleCell2.Shrink(num);
						this.MoveUp(base.Row.Cells.Count - 1, num);
					}
				}
			}

			// Token: 0x060061D2 RID: 25042 RVA: 0x0000704A File Offset: 0x0000524A
			protected internal override void OnControlRemoved(Control c, int index)
			{
			}

			// Token: 0x060061D3 RID: 25043 RVA: 0x0000704A File Offset: 0x0000524A
			protected internal override void OnControlAdded(Control control, int index)
			{
			}

			// Token: 0x060061D4 RID: 25044 RVA: 0x00191230 File Offset: 0x0018F430
			public override void JoinRow(ToolStrip toolStripToDrag, Point locationToDrag)
			{
				if (!base.Row.ControlsInternal.Contains(toolStripToDrag))
				{
					base.Row.SuspendLayout();
					try
					{
						if (base.Row.ControlsInternal.Count > 0)
						{
							int i;
							for (i = 0; i < base.Row.Cells.Count; i++)
							{
								ToolStripPanelCell toolStripPanelCell = base.Row.Cells[i] as ToolStripPanelCell;
								if ((toolStripPanelCell.Visible || toolStripPanelCell.ControlInDesignMode) && (toolStripPanelCell.Bounds.Contains(locationToDrag) || toolStripPanelCell.Bounds.Y >= locationToDrag.Y))
								{
									break;
								}
							}
							Control control = base.Row.ControlsInternal[i];
							if (i < base.Row.ControlsInternal.Count)
							{
								base.Row.ControlsInternal.Insert(i, toolStripToDrag);
							}
							else
							{
								base.Row.ControlsInternal.Add(toolStripToDrag);
							}
							int num = toolStripToDrag.AutoSize ? toolStripToDrag.PreferredSize.Height : toolStripToDrag.Height;
							int num2 = num;
							if (i == 0)
							{
								num2 += locationToDrag.Y;
							}
							int num3 = 0;
							if (i < base.Row.ControlsInternal.Count - 1)
							{
								ToolStripPanelCell nextVisibleCell = base.GetNextVisibleCell(i + 1, true);
								if (nextVisibleCell != null)
								{
									Padding margin = nextVisibleCell.Margin;
									if (margin.Top > num2)
									{
										margin.Top -= num2;
										nextVisibleCell.Margin = margin;
										num3 = num2;
									}
									else
									{
										num3 = this.MoveDown(i + 1, num2 - num3);
										if (num3 > 0)
										{
											margin = nextVisibleCell.Margin;
											margin.Top -= num3;
											nextVisibleCell.Margin = margin;
										}
									}
								}
							}
							else
							{
								ToolStripPanelCell nextVisibleCell2 = base.GetNextVisibleCell(base.Row.Cells.Count - 2, false);
								ToolStripPanelCell nextVisibleCell3 = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
								if (nextVisibleCell2 != null && nextVisibleCell3 != null)
								{
									Padding margin2 = nextVisibleCell3.Margin;
									margin2.Top = Math.Max(0, locationToDrag.Y - nextVisibleCell2.Bounds.Bottom);
									nextVisibleCell3.Margin = margin2;
									num3 = num2;
								}
							}
							if (num3 < num2 && i > 0)
							{
								num3 = this.MoveUp(i - 1, num2 - num3);
							}
							if (i == 0 && num3 - num > 0)
							{
								ToolStripPanelCell toolStripPanelCell2 = base.Row.Cells[i] as ToolStripPanelCell;
								Padding margin3 = toolStripPanelCell2.Margin;
								margin3.Top = num3 - num;
								toolStripPanelCell2.Margin = margin3;
							}
						}
						else
						{
							base.Row.ControlsInternal.Add(toolStripToDrag);
							if (base.Row.Cells.Count > 0)
							{
								ToolStripPanelCell nextVisibleCell4 = base.GetNextVisibleCell(base.Row.Cells.Count - 1, false);
								if (nextVisibleCell4 != null)
								{
									Padding margin4 = nextVisibleCell4.Margin;
									margin4.Top = Math.Max(0, locationToDrag.Y - base.Row.Margin.Top);
									nextVisibleCell4.Margin = margin4;
								}
							}
						}
					}
					finally
					{
						base.Row.ResumeLayout(true);
					}
				}
			}

			// Token: 0x060061D5 RID: 25045 RVA: 0x00191580 File Offset: 0x0018F780
			public override void LeaveRow(ToolStrip toolStripToDrag)
			{
				base.Row.SuspendLayout();
				int num = base.Row.ControlsInternal.IndexOf(toolStripToDrag);
				if (num >= 0)
				{
					if (num < base.Row.ControlsInternal.Count - 1)
					{
						ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.Row.Cells[num];
						if (toolStripPanelCell.Visible)
						{
							int num2 = toolStripPanelCell.Margin.Vertical + toolStripPanelCell.Bounds.Height;
							ToolStripPanelCell nextVisibleCell = base.GetNextVisibleCell(num + 1, true);
							if (nextVisibleCell != null)
							{
								Padding margin = nextVisibleCell.Margin;
								margin.Top += num2;
								nextVisibleCell.Margin = margin;
							}
						}
					}
					((IList)base.Row.Cells).RemoveAt(num);
				}
				base.Row.ResumeLayout(true);
			}

			// Token: 0x040041A2 RID: 16802
			private const int DRAG_BOUNDS_INFLATE = 4;
		}

		// Token: 0x02000748 RID: 1864
		internal class ToolStripPanelRowControlCollection : ArrangedElementCollection, IList, ICollection, IEnumerable
		{
			// Token: 0x060061D6 RID: 25046 RVA: 0x0019164F File Offset: 0x0018F84F
			public ToolStripPanelRowControlCollection(ToolStripPanelRow owner)
			{
				this.owner = owner;
			}

			// Token: 0x060061D7 RID: 25047 RVA: 0x0019165E File Offset: 0x0018F85E
			public ToolStripPanelRowControlCollection(ToolStripPanelRow owner, Control[] value)
			{
				this.owner = owner;
				this.AddRange(value);
			}

			// Token: 0x1700175C RID: 5980
			public virtual Control this[int index]
			{
				get
				{
					return this.GetControl(index);
				}
			}

			// Token: 0x1700175D RID: 5981
			// (get) Token: 0x060061D9 RID: 25049 RVA: 0x0019167D File Offset: 0x0018F87D
			public ArrangedElementCollection Cells
			{
				get
				{
					if (this.cellCollection == null)
					{
						this.cellCollection = new ArrangedElementCollection(base.InnerList);
					}
					return this.cellCollection;
				}
			}

			// Token: 0x1700175E RID: 5982
			// (get) Token: 0x060061DA RID: 25050 RVA: 0x0019169E File Offset: 0x0018F89E
			public ToolStripPanel ToolStripPanel
			{
				get
				{
					return this.owner.ToolStripPanel;
				}
			}

			// Token: 0x060061DB RID: 25051 RVA: 0x001916AC File Offset: 0x0018F8AC
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int Add(Control value)
			{
				ISupportToolStripPanel supportToolStripPanel = value as ISupportToolStripPanel;
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (supportToolStripPanel == null)
				{
					throw new NotSupportedException(SR.GetString("TypedControlCollectionShouldBeOfType", new object[]
					{
						typeof(ToolStrip).Name
					}));
				}
				int num = base.InnerList.Add(supportToolStripPanel.ToolStripPanelCell);
				this.OnAdd(supportToolStripPanel, num);
				return num;
			}

			// Token: 0x060061DC RID: 25052 RVA: 0x00191714 File Offset: 0x0018F914
			[EditorBrowsable(EditorBrowsableState.Never)]
			public void AddRange(Control[] value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				ToolStripPanel toolStripPanel = this.ToolStripPanel;
				if (toolStripPanel != null)
				{
					toolStripPanel.SuspendLayout();
				}
				try
				{
					for (int i = 0; i < value.Length; i++)
					{
						this.Add(value[i]);
					}
				}
				finally
				{
					if (toolStripPanel != null)
					{
						toolStripPanel.ResumeLayout();
					}
				}
			}

			// Token: 0x060061DD RID: 25053 RVA: 0x00191774 File Offset: 0x0018F974
			public bool Contains(Control value)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (this.GetControl(i) == value)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x060061DE RID: 25054 RVA: 0x001917A0 File Offset: 0x0018F9A0
			public virtual void Clear()
			{
				if (this.owner != null)
				{
					this.ToolStripPanel.SuspendLayout();
				}
				try
				{
					while (this.Count != 0)
					{
						this.RemoveAt(this.Count - 1);
					}
				}
				finally
				{
					if (this.owner != null)
					{
						this.ToolStripPanel.ResumeLayout();
					}
				}
			}

			// Token: 0x060061DF RID: 25055 RVA: 0x00191800 File Offset: 0x0018FA00
			public override IEnumerator GetEnumerator()
			{
				return new ToolStripPanelRow.ToolStripPanelRowControlCollection.ToolStripPanelCellToControlEnumerator(base.InnerList);
			}

			// Token: 0x060061E0 RID: 25056 RVA: 0x00191810 File Offset: 0x0018FA10
			private Control GetControl(int index)
			{
				Control result = null;
				if (index < this.Count && index >= 0)
				{
					ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.InnerList[index];
					result = ((toolStripPanelCell != null) ? toolStripPanelCell.Control : null);
				}
				return result;
			}

			// Token: 0x060061E1 RID: 25057 RVA: 0x00191850 File Offset: 0x0018FA50
			private int IndexOfControl(Control c)
			{
				for (int i = 0; i < this.Count; i++)
				{
					ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)base.InnerList[i];
					if (toolStripPanelCell.Control == c)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x060061E2 RID: 25058 RVA: 0x0019188C File Offset: 0x0018FA8C
			void IList.Clear()
			{
				this.Clear();
			}

			// Token: 0x1700175F RID: 5983
			// (get) Token: 0x060061E3 RID: 25059 RVA: 0x001162BC File Offset: 0x001144BC
			bool IList.IsFixedSize
			{
				get
				{
					return base.InnerList.IsFixedSize;
				}
			}

			// Token: 0x060061E4 RID: 25060 RVA: 0x00116048 File Offset: 0x00114248
			bool IList.Contains(object value)
			{
				return base.InnerList.Contains(value);
			}

			// Token: 0x17001760 RID: 5984
			// (get) Token: 0x060061E5 RID: 25061 RVA: 0x001575CF File Offset: 0x001557CF
			bool IList.IsReadOnly
			{
				get
				{
					return base.InnerList.IsReadOnly;
				}
			}

			// Token: 0x060061E6 RID: 25062 RVA: 0x00191894 File Offset: 0x0018FA94
			void IList.RemoveAt(int index)
			{
				this.RemoveAt(index);
			}

			// Token: 0x060061E7 RID: 25063 RVA: 0x0019189D File Offset: 0x0018FA9D
			void IList.Remove(object value)
			{
				this.Remove(value as Control);
			}

			// Token: 0x060061E8 RID: 25064 RVA: 0x001918AB File Offset: 0x0018FAAB
			int IList.Add(object value)
			{
				return this.Add(value as Control);
			}

			// Token: 0x060061E9 RID: 25065 RVA: 0x001918B9 File Offset: 0x0018FAB9
			int IList.IndexOf(object value)
			{
				return this.IndexOf(value as Control);
			}

			// Token: 0x060061EA RID: 25066 RVA: 0x001918C7 File Offset: 0x0018FAC7
			void IList.Insert(int index, object value)
			{
				this.Insert(index, value as Control);
			}

			// Token: 0x060061EB RID: 25067 RVA: 0x001918D8 File Offset: 0x0018FAD8
			public int IndexOf(Control value)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (this.GetControl(i) == value)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x060061EC RID: 25068 RVA: 0x00191904 File Offset: 0x0018FB04
			[EditorBrowsable(EditorBrowsableState.Never)]
			public void Insert(int index, Control value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				ISupportToolStripPanel supportToolStripPanel = value as ISupportToolStripPanel;
				if (supportToolStripPanel == null)
				{
					throw new NotSupportedException(SR.GetString("TypedControlCollectionShouldBeOfType", new object[]
					{
						typeof(ToolStrip).Name
					}));
				}
				base.InnerList.Insert(index, supportToolStripPanel.ToolStripPanelCell);
				this.OnAdd(supportToolStripPanel, index);
			}

			// Token: 0x060061ED RID: 25069 RVA: 0x0019196C File Offset: 0x0018FB6C
			private void OnAfterRemove(Control control, int index)
			{
				if (this.owner != null)
				{
					using (new LayoutTransaction(this.ToolStripPanel, control, PropertyNames.Parent))
					{
						this.owner.ToolStripPanel.Controls.Remove(control);
						this.owner.OnControlRemoved(control, index);
					}
				}
			}

			// Token: 0x060061EE RID: 25070 RVA: 0x001919D4 File Offset: 0x0018FBD4
			private void OnAdd(ISupportToolStripPanel controlToBeDragged, int index)
			{
				if (this.owner != null)
				{
					LayoutTransaction layoutTransaction = null;
					if (this.ToolStripPanel != null && this.ToolStripPanel.ParentInternal != null)
					{
						layoutTransaction = new LayoutTransaction(this.ToolStripPanel, this.ToolStripPanel.ParentInternal, PropertyNames.Parent);
					}
					try
					{
						if (controlToBeDragged != null)
						{
							controlToBeDragged.ToolStripPanelRow = this.owner;
							Control control = controlToBeDragged as Control;
							if (control != null)
							{
								control.ParentInternal = this.owner.ToolStripPanel;
								this.owner.OnControlAdded(control, index);
							}
						}
					}
					finally
					{
						if (layoutTransaction != null)
						{
							layoutTransaction.Dispose();
						}
					}
				}
			}

			// Token: 0x060061EF RID: 25071 RVA: 0x00191A70 File Offset: 0x0018FC70
			[EditorBrowsable(EditorBrowsableState.Never)]
			public void Remove(Control value)
			{
				int index = this.IndexOfControl(value);
				this.RemoveAt(index);
			}

			// Token: 0x060061F0 RID: 25072 RVA: 0x00191A8C File Offset: 0x0018FC8C
			[EditorBrowsable(EditorBrowsableState.Never)]
			public void RemoveAt(int index)
			{
				if (index >= 0 && index < this.Count)
				{
					Control control = this.GetControl(index);
					ToolStripPanelCell toolStripPanelCell = base.InnerList[index] as ToolStripPanelCell;
					base.InnerList.RemoveAt(index);
					this.OnAfterRemove(control, index);
				}
			}

			// Token: 0x060061F1 RID: 25073 RVA: 0x00191AD4 File Offset: 0x0018FCD4
			[EditorBrowsable(EditorBrowsableState.Never)]
			public void CopyTo(Control[] array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (index >= array.Length || base.InnerList.Count > array.Length - index)
				{
					throw new ArgumentException(SR.GetString("ToolStripPanelRowControlCollectionIncorrectIndexLength"));
				}
				for (int i = 0; i < base.InnerList.Count; i++)
				{
					array[index++] = this.GetControl(i);
				}
			}

			// Token: 0x040041A3 RID: 16803
			private ToolStripPanelRow owner;

			// Token: 0x040041A4 RID: 16804
			private ArrangedElementCollection cellCollection;

			// Token: 0x020008A3 RID: 2211
			private class ToolStripPanelCellToControlEnumerator : IEnumerator, ICloneable
			{
				// Token: 0x06007107 RID: 28935 RVA: 0x0019D458 File Offset: 0x0019B658
				internal ToolStripPanelCellToControlEnumerator(ArrayList list)
				{
					this.arrayListEnumerator = ((IEnumerable)list).GetEnumerator();
				}

				// Token: 0x1700188B RID: 6283
				// (get) Token: 0x06007108 RID: 28936 RVA: 0x0019D46C File Offset: 0x0019B66C
				public virtual object Current
				{
					get
					{
						ToolStripPanelCell toolStripPanelCell = this.arrayListEnumerator.Current as ToolStripPanelCell;
						if (toolStripPanelCell != null)
						{
							return toolStripPanelCell.Control;
						}
						return null;
					}
				}

				// Token: 0x06007109 RID: 28937 RVA: 0x0019D495 File Offset: 0x0019B695
				public object Clone()
				{
					return base.MemberwiseClone();
				}

				// Token: 0x0600710A RID: 28938 RVA: 0x0019D49D File Offset: 0x0019B69D
				public virtual bool MoveNext()
				{
					return this.arrayListEnumerator.MoveNext();
				}

				// Token: 0x0600710B RID: 28939 RVA: 0x0019D4AA File Offset: 0x0019B6AA
				public virtual void Reset()
				{
					this.arrayListEnumerator.Reset();
				}

				// Token: 0x0400440C RID: 17420
				private IEnumerator arrayListEnumerator;
			}
		}
	}
}
