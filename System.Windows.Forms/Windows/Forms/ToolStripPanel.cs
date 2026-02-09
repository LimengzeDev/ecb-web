using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003DD RID: 989
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.Windows.Forms.Design.ToolStripPanelDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxBitmap(typeof(ToolStripPanel), "ToolStripPanel_standalone.bmp")]
	public class ToolStripPanel : ContainerControl, IArrangedElement, IComponent, IDisposable
	{
		// Token: 0x060041F6 RID: 16886 RVA: 0x0011ACE8 File Offset: 0x00118EE8
		public ToolStripPanel()
		{
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.scaledRowMargin = DpiHelper.LogicalToDeviceUnits(ToolStripPanel.rowMargin, 0);
			}
			base.SuspendLayout();
			base.AutoScaleMode = AutoScaleMode.None;
			this.InitFlowLayout();
			this.AutoSize = true;
			this.MinimumSize = Size.Empty;
			this.state[ToolStripPanel.stateLocked | ToolStripPanel.stateBeginInit | ToolStripPanel.stateChangingZOrder] = false;
			this.TabStop = false;
			ToolStripManager.ToolStripPanels.Add(this);
			base.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.Selectable, false);
			base.ResumeLayout(true);
		}

		// Token: 0x060041F7 RID: 16887 RVA: 0x0011ADA2 File Offset: 0x00118FA2
		internal ToolStripPanel(ToolStripContainer owner) : this()
		{
			this.owner = owner;
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x060041F8 RID: 16888 RVA: 0x000B0E0D File Offset: 0x000AF00D
		// (set) Token: 0x060041F9 RID: 16889 RVA: 0x000B0E15 File Offset: 0x000AF015
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AllowDrop
		{
			get
			{
				return base.AllowDrop;
			}
			set
			{
				base.AllowDrop = value;
			}
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x060041FA RID: 16890 RVA: 0x000A8A0B File Offset: 0x000A6C0B
		// (set) Token: 0x060041FB RID: 16891 RVA: 0x000E3CCA File Offset: 0x000E1ECA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AutoScroll
		{
			get
			{
				return base.AutoScroll;
			}
			set
			{
				base.AutoScroll = value;
			}
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x060041FC RID: 16892 RVA: 0x000F3EF0 File Offset: 0x000F20F0
		// (set) Token: 0x060041FD RID: 16893 RVA: 0x000F3EF8 File Offset: 0x000F20F8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Size AutoScrollMargin
		{
			get
			{
				return base.AutoScrollMargin;
			}
			set
			{
				base.AutoScrollMargin = value;
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x060041FE RID: 16894 RVA: 0x000F3EDF File Offset: 0x000F20DF
		// (set) Token: 0x060041FF RID: 16895 RVA: 0x000F3EE7 File Offset: 0x000F20E7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Size AutoScrollMinSize
		{
			get
			{
				return base.AutoScrollMinSize;
			}
			set
			{
				base.AutoScrollMinSize = value;
			}
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06004200 RID: 16896 RVA: 0x0001BAF3 File Offset: 0x00019CF3
		// (set) Token: 0x06004201 RID: 16897 RVA: 0x000B0E1E File Offset: 0x000AF01E
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public override bool AutoSize
		{
			get
			{
				return base.AutoSize;
			}
			set
			{
				base.AutoSize = value;
			}
		}

		// Token: 0x14000355 RID: 853
		// (add) Token: 0x06004202 RID: 16898 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x06004203 RID: 16899 RVA: 0x0001BB17 File Offset: 0x00019D17
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public new event EventHandler AutoSizeChanged
		{
			add
			{
				base.AutoSizeChanged += value;
			}
			remove
			{
				base.AutoSizeChanged -= value;
			}
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06004204 RID: 16900 RVA: 0x00011AA9 File Offset: 0x0000FCA9
		protected override Padding DefaultPadding
		{
			get
			{
				return Padding.Empty;
			}
		}

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x06004205 RID: 16901 RVA: 0x00011AA9 File Offset: 0x0000FCA9
		protected override Padding DefaultMargin
		{
			get
			{
				return Padding.Empty;
			}
		}

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x06004206 RID: 16902 RVA: 0x0011ADB1 File Offset: 0x00118FB1
		// (set) Token: 0x06004207 RID: 16903 RVA: 0x0011ADB9 File Offset: 0x00118FB9
		public Padding RowMargin
		{
			get
			{
				return this.scaledRowMargin;
			}
			set
			{
				this.scaledRowMargin = value;
				LayoutTransaction.DoLayout(this, this, "RowMargin");
			}
		}

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06004208 RID: 16904 RVA: 0x000F3FEE File Offset: 0x000F21EE
		// (set) Token: 0x06004209 RID: 16905 RVA: 0x0011ADCE File Offset: 0x00118FCE
		public override DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
				if (value == DockStyle.Left || value == DockStyle.Right)
				{
					this.Orientation = Orientation.Vertical;
					return;
				}
				this.Orientation = Orientation.Horizontal;
			}
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x0600420A RID: 16906 RVA: 0x0011ADEE File Offset: 0x00118FEE
		internal Rectangle DragBounds
		{
			get
			{
				return LayoutUtils.InflateRect(base.ClientRectangle, ToolStripPanel.DragMargin);
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x0600420B RID: 16907 RVA: 0x00105AD9 File Offset: 0x00103CD9
		internal bool IsInDesignMode
		{
			get
			{
				return base.DesignMode;
			}
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x0600420C RID: 16908 RVA: 0x000A7944 File Offset: 0x000A5B44
		public override LayoutEngine LayoutEngine
		{
			get
			{
				return FlowLayout.Instance;
			}
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x0600420D RID: 16909 RVA: 0x0011AE00 File Offset: 0x00119000
		// (set) Token: 0x0600420E RID: 16910 RVA: 0x0011AE12 File Offset: 0x00119012
		[DefaultValue(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public bool Locked
		{
			get
			{
				return this.state[ToolStripPanel.stateLocked];
			}
			set
			{
				this.state[ToolStripPanel.stateLocked] = value;
			}
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x0600420F RID: 16911 RVA: 0x0011AE25 File Offset: 0x00119025
		// (set) Token: 0x06004210 RID: 16912 RVA: 0x0011AE30 File Offset: 0x00119030
		public Orientation Orientation
		{
			get
			{
				return this.orientation;
			}
			set
			{
				if (this.orientation != value)
				{
					this.orientation = value;
					this.scaledRowMargin = LayoutUtils.FlipPadding(this.scaledRowMargin);
					this.InitFlowLayout();
					foreach (object obj in this.RowsInternal)
					{
						ToolStripPanelRow toolStripPanelRow = (ToolStripPanelRow)obj;
						toolStripPanelRow.OnOrientationChanged();
					}
				}
			}
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x06004211 RID: 16913 RVA: 0x0011AEB0 File Offset: 0x001190B0
		private ToolStripRendererSwitcher RendererSwitcher
		{
			get
			{
				if (this.rendererSwitcher == null)
				{
					this.rendererSwitcher = new ToolStripRendererSwitcher(this);
					this.HandleRendererChanged(this, EventArgs.Empty);
					this.rendererSwitcher.RendererChanged += this.HandleRendererChanged;
				}
				return this.rendererSwitcher;
			}
		}

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x06004212 RID: 16914 RVA: 0x0011AEEF File Offset: 0x001190EF
		// (set) Token: 0x06004213 RID: 16915 RVA: 0x0011AEFC File Offset: 0x001190FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ToolStripRenderer Renderer
		{
			get
			{
				return this.RendererSwitcher.Renderer;
			}
			set
			{
				this.RendererSwitcher.Renderer = value;
			}
		}

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x06004214 RID: 16916 RVA: 0x0011AF0A File Offset: 0x0011910A
		// (set) Token: 0x06004215 RID: 16917 RVA: 0x0011AF17 File Offset: 0x00119117
		[SRDescription("ToolStripRenderModeDescr")]
		[SRCategory("CatAppearance")]
		public ToolStripRenderMode RenderMode
		{
			get
			{
				return this.RendererSwitcher.RenderMode;
			}
			set
			{
				this.RendererSwitcher.RenderMode = value;
			}
		}

		// Token: 0x14000356 RID: 854
		// (add) Token: 0x06004216 RID: 16918 RVA: 0x0011AF25 File Offset: 0x00119125
		// (remove) Token: 0x06004217 RID: 16919 RVA: 0x0011AF38 File Offset: 0x00119138
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripRendererChanged")]
		public event EventHandler RendererChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripPanel.EventRendererChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripPanel.EventRendererChanged, value);
			}
		}

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x06004218 RID: 16920 RVA: 0x0011AF4C File Offset: 0x0011914C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRDescription("ToolStripPanelRowsDescr")]
		internal ToolStripPanel.ToolStripPanelRowCollection RowsInternal
		{
			get
			{
				ToolStripPanel.ToolStripPanelRowCollection toolStripPanelRowCollection = (ToolStripPanel.ToolStripPanelRowCollection)base.Properties.GetObject(ToolStripPanel.PropToolStripPanelRowCollection);
				if (toolStripPanelRowCollection == null)
				{
					toolStripPanelRowCollection = this.CreateToolStripPanelRowCollection();
					base.Properties.SetObject(ToolStripPanel.PropToolStripPanelRowCollection, toolStripPanelRowCollection);
				}
				return toolStripPanelRowCollection;
			}
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x06004219 RID: 16921 RVA: 0x0011AF8C File Offset: 0x0011918C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ToolStripPanelRowsDescr")]
		public ToolStripPanelRow[] Rows
		{
			get
			{
				ToolStripPanelRow[] array = new ToolStripPanelRow[this.RowsInternal.Count];
				this.RowsInternal.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x0600421A RID: 16922 RVA: 0x000AA342 File Offset: 0x000A8542
		// (set) Token: 0x0600421B RID: 16923 RVA: 0x000AA34A File Offset: 0x000A854A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new int TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		// Token: 0x14000357 RID: 855
		// (add) Token: 0x0600421C RID: 16924 RVA: 0x000AA353 File Offset: 0x000A8553
		// (remove) Token: 0x0600421D RID: 16925 RVA: 0x000AA35C File Offset: 0x000A855C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TabIndexChanged
		{
			add
			{
				base.TabIndexChanged += value;
			}
			remove
			{
				base.TabIndexChanged -= value;
			}
		}

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x0600421E RID: 16926 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x0600421F RID: 16927 RVA: 0x0011AFB8 File Offset: 0x001191B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool TabStop
		{
			get
			{
				return base.TabStop;
			}
			set
			{
				if (AccessibilityImprovements.Level2)
				{
					base.SetStyle(ControlStyles.Selectable, value);
				}
				base.TabStop = value;
			}
		}

		// Token: 0x14000358 RID: 856
		// (add) Token: 0x06004220 RID: 16928 RVA: 0x000AA376 File Offset: 0x000A8576
		// (remove) Token: 0x06004221 RID: 16929 RVA: 0x000AA37F File Offset: 0x000A857F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TabStopChanged
		{
			add
			{
				base.TabStopChanged += value;
			}
			remove
			{
				base.TabStopChanged -= value;
			}
		}

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06004222 RID: 16930 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06004223 RID: 16931 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x14000359 RID: 857
		// (add) Token: 0x06004224 RID: 16932 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x06004225 RID: 16933 RVA: 0x0003E68E File Offset: 0x0003C88E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TextChanged
		{
			add
			{
				base.TextChanged += value;
			}
			remove
			{
				base.TextChanged -= value;
			}
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x0011AFD4 File Offset: 0x001191D4
		public void BeginInit()
		{
			this.state[ToolStripPanel.stateBeginInit] = true;
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x0011AFE8 File Offset: 0x001191E8
		public void EndInit()
		{
			this.state[ToolStripPanel.stateBeginInit] = false;
			this.state[ToolStripPanel.stateEndInit] = true;
			try
			{
				if (!this.state[ToolStripPanel.stateInJoin])
				{
					this.JoinControls();
				}
			}
			finally
			{
				this.state[ToolStripPanel.stateEndInit] = false;
			}
		}

		// Token: 0x06004228 RID: 16936 RVA: 0x0011B054 File Offset: 0x00119254
		private ToolStripPanel.ToolStripPanelRowCollection CreateToolStripPanelRowCollection()
		{
			return new ToolStripPanel.ToolStripPanelRowCollection(this);
		}

		// Token: 0x06004229 RID: 16937 RVA: 0x0011B05C File Offset: 0x0011925C
		protected override Control.ControlCollection CreateControlsInstance()
		{
			return new ToolStripPanel.ToolStripPanelControlCollection(this);
		}

		// Token: 0x0600422A RID: 16938 RVA: 0x0011B064 File Offset: 0x00119264
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				ToolStripManager.ToolStripPanels.Remove(this);
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600422B RID: 16939 RVA: 0x0011B07B File Offset: 0x0011927B
		private void InitFlowLayout()
		{
			if (this.Orientation == Orientation.Horizontal)
			{
				FlowLayout.SetFlowDirection(this, FlowDirection.TopDown);
			}
			else
			{
				FlowLayout.SetFlowDirection(this, FlowDirection.LeftToRight);
			}
			FlowLayout.SetWrapContents(this, false);
		}

		// Token: 0x0600422C RID: 16940 RVA: 0x0011B09C File Offset: 0x0011929C
		private Point GetStartLocation(ToolStrip toolStripToDrag)
		{
			if (toolStripToDrag.IsCurrentlyDragging && this.Orientation == Orientation.Horizontal && toolStripToDrag.RightToLeft == RightToLeft.Yes)
			{
				return new Point(toolStripToDrag.Right, toolStripToDrag.Top);
			}
			return toolStripToDrag.Location;
		}

		// Token: 0x0600422D RID: 16941 RVA: 0x0011B0CF File Offset: 0x001192CF
		private void HandleRendererChanged(object sender, EventArgs e)
		{
			this.OnRendererChanged(e);
		}

		// Token: 0x0600422E RID: 16942 RVA: 0x0011B0D8 File Offset: 0x001192D8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			ToolStripPanelRenderEventArgs toolStripPanelRenderEventArgs = new ToolStripPanelRenderEventArgs(e.Graphics, this);
			this.Renderer.DrawToolStripPanelBackground(toolStripPanelRenderEventArgs);
			if (!toolStripPanelRenderEventArgs.Handled)
			{
				base.OnPaintBackground(e);
			}
		}

		// Token: 0x0600422F RID: 16943 RVA: 0x0011B110 File Offset: 0x00119310
		protected override void OnControlAdded(ControlEventArgs e)
		{
			base.OnControlAdded(e);
			if (!this.state[ToolStripPanel.stateBeginInit] && !this.state[ToolStripPanel.stateInJoin])
			{
				if (!this.state[ToolStripPanel.stateLayoutSuspended])
				{
					this.Join(e.Control as ToolStrip, e.Control.Location);
					return;
				}
				this.BeginInit();
			}
		}

		// Token: 0x06004230 RID: 16944 RVA: 0x0011B180 File Offset: 0x00119380
		protected override void OnControlRemoved(ControlEventArgs e)
		{
			ISupportToolStripPanel supportToolStripPanel = e.Control as ISupportToolStripPanel;
			if (supportToolStripPanel != null && supportToolStripPanel.ToolStripPanelRow != null)
			{
				supportToolStripPanel.ToolStripPanelRow.ControlsInternal.Remove(e.Control);
			}
			base.OnControlRemoved(e);
		}

		// Token: 0x06004231 RID: 16945 RVA: 0x0011B1C4 File Offset: 0x001193C4
		protected override void OnLayout(LayoutEventArgs e)
		{
			if (e.AffectedComponent != this.ParentInternal && e.AffectedComponent is Control)
			{
				ISupportToolStripPanel supportToolStripPanel = e.AffectedComponent as ISupportToolStripPanel;
				if (supportToolStripPanel != null && this.RowsInternal.Contains(supportToolStripPanel.ToolStripPanelRow))
				{
					LayoutTransaction.DoLayout(supportToolStripPanel.ToolStripPanelRow, e.AffectedComponent as IArrangedElement, e.AffectedProperty);
				}
			}
			base.OnLayout(e);
		}

		// Token: 0x06004232 RID: 16946 RVA: 0x0011B231 File Offset: 0x00119431
		internal override void OnLayoutSuspended()
		{
			base.OnLayoutSuspended();
			this.state[ToolStripPanel.stateLayoutSuspended] = true;
		}

		// Token: 0x06004233 RID: 16947 RVA: 0x0011B24A File Offset: 0x0011944A
		internal override void OnLayoutResuming(bool resumeLayout)
		{
			base.OnLayoutResuming(resumeLayout);
			this.state[ToolStripPanel.stateLayoutSuspended] = false;
			if (this.state[ToolStripPanel.stateBeginInit])
			{
				this.EndInit();
			}
		}

		// Token: 0x06004234 RID: 16948 RVA: 0x0011B27C File Offset: 0x0011947C
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			if (!this.state[ToolStripPanel.stateBeginInit])
			{
				if (base.Controls.Count > 0)
				{
					base.SuspendLayout();
					Control[] array = new Control[base.Controls.Count];
					Point[] array2 = new Point[base.Controls.Count];
					int num = 0;
					foreach (object obj in this.RowsInternal)
					{
						ToolStripPanelRow toolStripPanelRow = (ToolStripPanelRow)obj;
						foreach (object obj2 in toolStripPanelRow.ControlsInternal)
						{
							Control control = (Control)obj2;
							array[num] = control;
							array2[num] = new Point(toolStripPanelRow.Bounds.Width - control.Right, control.Top);
							num++;
						}
					}
					base.Controls.Clear();
					for (int i = 0; i < array.Length; i++)
					{
						this.Join(array[i] as ToolStrip, array2[i]);
					}
					base.ResumeLayout(true);
					return;
				}
			}
			else
			{
				this.state[ToolStripPanel.stateRightToLeftChanged] = true;
			}
		}

		// Token: 0x06004235 RID: 16949 RVA: 0x0011B3F8 File Offset: 0x001195F8
		protected virtual void OnRendererChanged(EventArgs e)
		{
			this.Renderer.InitializePanel(this);
			base.Invalidate();
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripPanel.EventRendererChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06004236 RID: 16950 RVA: 0x0011B438 File Offset: 0x00119638
		protected override void OnParentChanged(EventArgs e)
		{
			this.PerformUpdate();
			base.OnParentChanged(e);
		}

		// Token: 0x06004237 RID: 16951 RVA: 0x0011B447 File Offset: 0x00119647
		protected override void OnDockChanged(EventArgs e)
		{
			this.PerformUpdate();
			base.OnDockChanged(e);
		}

		// Token: 0x06004238 RID: 16952 RVA: 0x0011B456 File Offset: 0x00119656
		internal void PerformUpdate()
		{
			this.PerformUpdate(false);
		}

		// Token: 0x06004239 RID: 16953 RVA: 0x0011B45F File Offset: 0x0011965F
		internal void PerformUpdate(bool forceLayout)
		{
			if (!this.state[ToolStripPanel.stateBeginInit] && !this.state[ToolStripPanel.stateInJoin])
			{
				this.JoinControls(forceLayout);
			}
		}

		// Token: 0x0600423A RID: 16954 RVA: 0x0011B48C File Offset: 0x0011968C
		private void ResetRenderMode()
		{
			this.RendererSwitcher.ResetRenderMode();
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x0011B499 File Offset: 0x00119699
		private bool ShouldSerializeRenderMode()
		{
			return this.RendererSwitcher.ShouldSerializeRenderMode();
		}

		// Token: 0x0600423C RID: 16956 RVA: 0x0011B4A6 File Offset: 0x001196A6
		private bool ShouldSerializeDock()
		{
			return this.owner == null && this.Dock > DockStyle.None;
		}

		// Token: 0x0600423D RID: 16957 RVA: 0x0011B4BB File Offset: 0x001196BB
		private void JoinControls()
		{
			this.JoinControls(false);
		}

		// Token: 0x0600423E RID: 16958 RVA: 0x0011B4C4 File Offset: 0x001196C4
		private void JoinControls(bool forceLayout)
		{
			ToolStripPanel.ToolStripPanelControlCollection toolStripPanelControlCollection = base.Controls as ToolStripPanel.ToolStripPanelControlCollection;
			if (toolStripPanelControlCollection.Count > 0)
			{
				toolStripPanelControlCollection.Sort();
				Control[] array = new Control[toolStripPanelControlCollection.Count];
				toolStripPanelControlCollection.CopyTo(array, 0);
				int i = 0;
				while (i < array.Length)
				{
					int count = this.RowsInternal.Count;
					ISupportToolStripPanel supportToolStripPanel = array[i] as ISupportToolStripPanel;
					if (supportToolStripPanel == null || supportToolStripPanel.ToolStripPanelRow == null || supportToolStripPanel.IsCurrentlyDragging)
					{
						goto IL_8B;
					}
					ToolStripPanelRow toolStripPanelRow = supportToolStripPanel.ToolStripPanelRow;
					if (!toolStripPanelRow.Bounds.Contains(array[i].Location))
					{
						goto IL_8B;
					}
					IL_117:
					i++;
					continue;
					IL_8B:
					if (array[i].AutoSize)
					{
						array[i].Size = array[i].PreferredSize;
					}
					Point location = array[i].Location;
					if (this.state[ToolStripPanel.stateRightToLeftChanged])
					{
						location = new Point(base.Width - array[i].Right, location.Y);
					}
					this.Join(array[i] as ToolStrip, array[i].Location);
					if (count < this.RowsInternal.Count || forceLayout)
					{
						this.OnLayout(new LayoutEventArgs(this, PropertyNames.Rows));
						goto IL_117;
					}
					goto IL_117;
				}
			}
			this.state[ToolStripPanel.stateRightToLeftChanged] = false;
		}

		// Token: 0x0600423F RID: 16959 RVA: 0x0011B608 File Offset: 0x00119808
		private void GiveToolStripPanelFeedback(ToolStrip toolStripToDrag, Point screenLocation)
		{
			if (this.Orientation == Orientation.Horizontal && this.RightToLeft == RightToLeft.Yes)
			{
				screenLocation.Offset(-toolStripToDrag.Width, 0);
			}
			if (ToolStripPanel.CurrentFeedbackRect == null)
			{
				ToolStripPanel.CurrentFeedbackRect = new ToolStripPanel.FeedbackRectangle(toolStripToDrag.ClientRectangle);
			}
			if (!ToolStripPanel.CurrentFeedbackRect.Visible)
			{
				toolStripToDrag.SuspendCaputureMode();
				try
				{
					ToolStripPanel.CurrentFeedbackRect.Show(screenLocation);
					toolStripToDrag.CaptureInternal = true;
					return;
				}
				finally
				{
					toolStripToDrag.ResumeCaputureMode();
				}
			}
			ToolStripPanel.CurrentFeedbackRect.Move(screenLocation);
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x0011B694 File Offset: 0x00119894
		internal static void ClearDragFeedback()
		{
			ToolStripPanel.FeedbackRectangle feedbackRectangle = ToolStripPanel.feedbackRect;
			ToolStripPanel.feedbackRect = null;
			if (feedbackRectangle != null)
			{
				feedbackRectangle.Dispose();
			}
		}

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06004241 RID: 16961 RVA: 0x0011B6B6 File Offset: 0x001198B6
		// (set) Token: 0x06004242 RID: 16962 RVA: 0x0011B6BD File Offset: 0x001198BD
		private static ToolStripPanel.FeedbackRectangle CurrentFeedbackRect
		{
			get
			{
				return ToolStripPanel.feedbackRect;
			}
			set
			{
				ToolStripPanel.feedbackRect = value;
			}
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x0011B6C5 File Offset: 0x001198C5
		public void Join(ToolStrip toolStripToDrag)
		{
			this.Join(toolStripToDrag, Point.Empty);
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x0011B6D4 File Offset: 0x001198D4
		public void Join(ToolStrip toolStripToDrag, int row)
		{
			if (row < 0)
			{
				throw new ArgumentOutOfRangeException("row", SR.GetString("IndexOutOfRange", new object[]
				{
					row.ToString(CultureInfo.CurrentCulture)
				}));
			}
			Point empty = Point.Empty;
			Rectangle rectangle = Rectangle.Empty;
			if (row >= this.RowsInternal.Count)
			{
				rectangle = this.DragBounds;
			}
			else
			{
				rectangle = this.RowsInternal[row].DragBounds;
			}
			if (this.Orientation == Orientation.Horizontal)
			{
				empty = new Point(0, rectangle.Bottom - 1);
			}
			else
			{
				empty = new Point(rectangle.Right - 1, 0);
			}
			this.Join(toolStripToDrag, empty);
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x0011B778 File Offset: 0x00119978
		public void Join(ToolStrip toolStripToDrag, int x, int y)
		{
			this.Join(toolStripToDrag, new Point(x, y));
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x0011B788 File Offset: 0x00119988
		public void Join(ToolStrip toolStripToDrag, Point location)
		{
			if (toolStripToDrag == null)
			{
				throw new ArgumentNullException("toolStripToDrag");
			}
			if (!this.state[ToolStripPanel.stateBeginInit] && !this.state[ToolStripPanel.stateInJoin])
			{
				try
				{
					this.state[ToolStripPanel.stateInJoin] = true;
					toolStripToDrag.ParentInternal = this;
					this.MoveInsideContainer(toolStripToDrag, location);
					return;
				}
				finally
				{
					this.state[ToolStripPanel.stateInJoin] = false;
				}
			}
			base.Controls.Add(toolStripToDrag);
			toolStripToDrag.Location = location;
		}

		// Token: 0x06004247 RID: 16967 RVA: 0x0011B820 File Offset: 0x00119A20
		internal void MoveControl(ToolStrip toolStripToDrag, Point screenLocation)
		{
			if (toolStripToDrag == null)
			{
				return;
			}
			Point point = base.PointToClient(screenLocation);
			if (!this.DragBounds.Contains(point))
			{
				this.MoveOutsideContainer(toolStripToDrag, screenLocation);
				return;
			}
			this.Join(toolStripToDrag, point);
		}

		// Token: 0x06004248 RID: 16968 RVA: 0x0011B860 File Offset: 0x00119A60
		private void MoveInsideContainer(ToolStrip toolStripToDrag, Point clientLocation)
		{
			if (((ISupportToolStripPanel)toolStripToDrag).IsCurrentlyDragging && !this.DragBounds.Contains(clientLocation))
			{
				return;
			}
			ToolStripPanel.ClearDragFeedback();
			if (toolStripToDrag.Site != null && toolStripToDrag.Site.DesignMode && base.IsHandleCreated && (clientLocation.X < 0 || clientLocation.Y < 0))
			{
				Point point = base.PointToClient(WindowsFormsUtils.LastCursorPoint);
				if (base.ClientRectangle.Contains(point))
				{
					clientLocation = point;
				}
			}
			ToolStripPanelRow toolStripPanelRow = ((ISupportToolStripPanel)toolStripToDrag).ToolStripPanelRow;
			bool flag = false;
			if (toolStripPanelRow != null && toolStripPanelRow.Visible && toolStripPanelRow.ToolStripPanel == this)
			{
				if (toolStripToDrag.IsCurrentlyDragging)
				{
					flag = toolStripPanelRow.DragBounds.Contains(clientLocation);
				}
				else
				{
					flag = toolStripPanelRow.Bounds.Contains(clientLocation);
				}
			}
			if (flag)
			{
				((ISupportToolStripPanel)toolStripToDrag).ToolStripPanelRow.MoveControl(toolStripToDrag, this.GetStartLocation(toolStripToDrag), clientLocation);
				return;
			}
			ToolStripPanelRow toolStripPanelRow2 = this.PointToRow(clientLocation);
			if (toolStripPanelRow2 == null)
			{
				int num = this.RowsInternal.Count;
				if (this.Orientation == Orientation.Horizontal)
				{
					num = ((clientLocation.Y <= base.Padding.Left) ? 0 : num);
				}
				else
				{
					num = ((clientLocation.X <= base.Padding.Left) ? 0 : num);
				}
				ToolStripPanelRow toolStripPanelRow3 = null;
				if (this.RowsInternal.Count > 0)
				{
					if (num == 0)
					{
						toolStripPanelRow3 = this.RowsInternal[0];
					}
					else if (num > 0)
					{
						toolStripPanelRow3 = this.RowsInternal[num - 1];
					}
				}
				if (toolStripPanelRow3 != null && toolStripPanelRow3.ControlsInternal.Count == 1 && toolStripPanelRow3.ControlsInternal.Contains(toolStripToDrag))
				{
					toolStripPanelRow2 = toolStripPanelRow3;
					if (toolStripToDrag.IsInDesignMode)
					{
						Point endClientLocation = (this.Orientation == Orientation.Horizontal) ? new Point(clientLocation.X, toolStripPanelRow2.Bounds.Y) : new Point(toolStripPanelRow2.Bounds.X, clientLocation.Y);
						((ISupportToolStripPanel)toolStripToDrag).ToolStripPanelRow.MoveControl(toolStripToDrag, this.GetStartLocation(toolStripToDrag), endClientLocation);
					}
				}
				else
				{
					toolStripPanelRow2 = new ToolStripPanelRow(this);
					this.RowsInternal.Insert(num, toolStripPanelRow2);
				}
			}
			else if (!toolStripPanelRow2.CanMove(toolStripToDrag))
			{
				int num2 = this.RowsInternal.IndexOf(toolStripPanelRow2);
				if (toolStripPanelRow != null && toolStripPanelRow.ControlsInternal.Count == 1 && num2 > 0 && num2 - 1 == this.RowsInternal.IndexOf(toolStripPanelRow))
				{
					return;
				}
				toolStripPanelRow2 = new ToolStripPanelRow(this);
				this.RowsInternal.Insert(num2, toolStripPanelRow2);
				clientLocation.Y = toolStripPanelRow2.Bounds.Y;
			}
			bool flag2 = toolStripPanelRow != toolStripPanelRow2;
			if (!flag2 && toolStripPanelRow != null && toolStripPanelRow.ControlsInternal.Count > 1)
			{
				toolStripPanelRow.LeaveRow(toolStripToDrag);
				toolStripPanelRow = null;
				flag2 = true;
			}
			if (flag2)
			{
				if (toolStripPanelRow != null)
				{
					toolStripPanelRow.LeaveRow(toolStripToDrag);
				}
				toolStripPanelRow2.JoinRow(toolStripToDrag, clientLocation);
			}
			if (flag2 && ((ISupportToolStripPanel)toolStripToDrag).IsCurrentlyDragging)
			{
				for (int i = 0; i < this.RowsInternal.Count; i++)
				{
					LayoutTransaction.DoLayout(this.RowsInternal[i], this, PropertyNames.Rows);
				}
				if (this.RowsInternal.IndexOf(toolStripPanelRow2) > 0)
				{
					IntSecurity.AdjustCursorPosition.Assert();
					try
					{
						Point position = toolStripToDrag.PointToScreen(toolStripToDrag.GripRectangle.Location);
						if (this.Orientation == Orientation.Vertical)
						{
							position.X += toolStripToDrag.GripRectangle.Width / 2;
							position.Y = Cursor.Position.Y;
						}
						else
						{
							position.Y += toolStripToDrag.GripRectangle.Height / 2;
							position.X = Cursor.Position.X;
						}
						Cursor.Position = position;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
		}

		// Token: 0x06004249 RID: 16969 RVA: 0x0011BC4C File Offset: 0x00119E4C
		private void MoveOutsideContainer(ToolStrip toolStripToDrag, Point screenLocation)
		{
			ToolStripPanel toolStripPanel = ToolStripManager.ToolStripPanelFromPoint(toolStripToDrag, screenLocation);
			if (toolStripPanel != null)
			{
				using (new LayoutTransaction(toolStripPanel, toolStripPanel, null))
				{
					toolStripPanel.MoveControl(toolStripToDrag, screenLocation);
				}
				toolStripToDrag.PerformLayout();
				return;
			}
			this.GiveToolStripPanelFeedback(toolStripToDrag, screenLocation);
		}

		// Token: 0x0600424A RID: 16970 RVA: 0x0011BCA0 File Offset: 0x00119EA0
		public ToolStripPanelRow PointToRow(Point clientLocation)
		{
			foreach (object obj in this.RowsInternal)
			{
				ToolStripPanelRow toolStripPanelRow = (ToolStripPanelRow)obj;
				Rectangle rectangle = LayoutUtils.InflateRect(toolStripPanelRow.Bounds, toolStripPanelRow.Margin);
				if (this.ParentInternal != null)
				{
					if (this.Orientation == Orientation.Horizontal && rectangle.Width == 0)
					{
						rectangle.Width = this.ParentInternal.DisplayRectangle.Width;
					}
					else if (this.Orientation == Orientation.Vertical && rectangle.Height == 0)
					{
						rectangle.Height = this.ParentInternal.DisplayRectangle.Height;
					}
				}
				if (rectangle.Contains(clientLocation))
				{
					return toolStripPanelRow;
				}
			}
			return null;
		}

		// Token: 0x0600424B RID: 16971 RVA: 0x0011BD84 File Offset: 0x00119F84
		[Conditional("DEBUG")]
		private void Debug_VerifyOneToOneCellRowControlMatchup()
		{
			for (int i = 0; i < this.RowsInternal.Count; i++)
			{
				ToolStripPanelRow toolStripPanelRow = this.RowsInternal[i];
				foreach (object obj in toolStripPanelRow.Cells)
				{
					ToolStripPanelCell toolStripPanelCell = (ToolStripPanelCell)obj;
					if (toolStripPanelCell.Control != null)
					{
						ToolStripPanelRow toolStripPanelRow2 = ((ISupportToolStripPanel)toolStripPanelCell.Control).ToolStripPanelRow;
						if (toolStripPanelRow2 != toolStripPanelRow)
						{
							int num = (toolStripPanelRow2 != null) ? this.RowsInternal.IndexOf(toolStripPanelRow2) : -1;
						}
					}
				}
			}
		}

		// Token: 0x0600424C RID: 16972 RVA: 0x0011BE3C File Offset: 0x0011A03C
		[Conditional("DEBUG")]
		private void Debug_PrintRows()
		{
			for (int i = 0; i < this.RowsInternal.Count; i++)
			{
				for (int j = 0; j < this.RowsInternal[i].ControlsInternal.Count; j++)
				{
				}
			}
		}

		// Token: 0x0600424D RID: 16973 RVA: 0x0000704A File Offset: 0x0000524A
		[Conditional("DEBUG")]
		private void Debug_VerifyCountRows()
		{
		}

		// Token: 0x0600424E RID: 16974 RVA: 0x0011BE80 File Offset: 0x0011A080
		[Conditional("DEBUG")]
		private void Debug_VerifyNoOverlaps()
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				foreach (object obj2 in base.Controls)
				{
					Control control2 = (Control)obj2;
					if (control != control2)
					{
						Rectangle bounds = control.Bounds;
						bounds.Intersect(control2.Bounds);
						if (!LayoutUtils.IsZeroWidthOrHeight(bounds))
						{
							ISupportToolStripPanel supportToolStripPanel = control as ISupportToolStripPanel;
							ISupportToolStripPanel supportToolStripPanel2 = control2 as ISupportToolStripPanel;
							string str = string.Format(CultureInfo.CurrentCulture, "OVERLAP detection:\r\n{0}: {1} row {2} row bounds {3}", new object[]
							{
								(control.Name == null) ? "" : control.Name,
								control.Bounds,
								(!this.RowsInternal.Contains(supportToolStripPanel.ToolStripPanelRow)) ? "unknown" : this.RowsInternal.IndexOf(supportToolStripPanel.ToolStripPanelRow).ToString(CultureInfo.CurrentCulture),
								supportToolStripPanel.ToolStripPanelRow.Bounds
							});
							str += string.Format(CultureInfo.CurrentCulture, "\r\n{0}: {1} row {2} row bounds {3}", new object[]
							{
								(control2.Name == null) ? "" : control2.Name,
								control2.Bounds,
								(!this.RowsInternal.Contains(supportToolStripPanel2.ToolStripPanelRow)) ? "unknown" : this.RowsInternal.IndexOf(supportToolStripPanel2.ToolStripPanelRow).ToString(CultureInfo.CurrentCulture),
								supportToolStripPanel2.ToolStripPanelRow.Bounds
							});
						}
					}
				}
			}
		}

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x0600424F RID: 16975 RVA: 0x0011C09C File Offset: 0x0011A29C
		ArrangedElementCollection IArrangedElement.Children
		{
			get
			{
				return this.RowsInternal;
			}
		}

		// Token: 0x0400252A RID: 9514
		private Orientation orientation;

		// Token: 0x0400252B RID: 9515
		private static readonly Padding rowMargin = new Padding(3, 0, 0, 0);

		// Token: 0x0400252C RID: 9516
		private Padding scaledRowMargin = ToolStripPanel.rowMargin;

		// Token: 0x0400252D RID: 9517
		private ToolStripRendererSwitcher rendererSwitcher;

		// Token: 0x0400252E RID: 9518
		private Type currentRendererType = typeof(Type);

		// Token: 0x0400252F RID: 9519
		private BitVector32 state;

		// Token: 0x04002530 RID: 9520
		private ToolStripContainer owner;

		// Token: 0x04002531 RID: 9521
		internal static TraceSwitch ToolStripPanelDebug;

		// Token: 0x04002532 RID: 9522
		internal static TraceSwitch ToolStripPanelFeedbackDebug;

		// Token: 0x04002533 RID: 9523
		internal static TraceSwitch ToolStripPanelMissingRowDebug;

		// Token: 0x04002534 RID: 9524
		[ThreadStatic]
		private static Rectangle lastFeedbackRect = Rectangle.Empty;

		// Token: 0x04002535 RID: 9525
		private static readonly int PropToolStripPanelRowCollection = PropertyStore.CreateKey();

		// Token: 0x04002536 RID: 9526
		private static readonly int stateLocked = BitVector32.CreateMask();

		// Token: 0x04002537 RID: 9527
		private static readonly int stateBeginInit = BitVector32.CreateMask(ToolStripPanel.stateLocked);

		// Token: 0x04002538 RID: 9528
		private static readonly int stateChangingZOrder = BitVector32.CreateMask(ToolStripPanel.stateBeginInit);

		// Token: 0x04002539 RID: 9529
		private static readonly int stateInJoin = BitVector32.CreateMask(ToolStripPanel.stateChangingZOrder);

		// Token: 0x0400253A RID: 9530
		private static readonly int stateEndInit = BitVector32.CreateMask(ToolStripPanel.stateInJoin);

		// Token: 0x0400253B RID: 9531
		private static readonly int stateLayoutSuspended = BitVector32.CreateMask(ToolStripPanel.stateEndInit);

		// Token: 0x0400253C RID: 9532
		private static readonly int stateRightToLeftChanged = BitVector32.CreateMask(ToolStripPanel.stateLayoutSuspended);

		// Token: 0x0400253D RID: 9533
		internal static readonly Padding DragMargin = new Padding(10);

		// Token: 0x0400253E RID: 9534
		private static readonly object EventRendererChanged = new object();

		// Token: 0x0400253F RID: 9535
		[ThreadStatic]
		private static ToolStripPanel.FeedbackRectangle feedbackRect;

		// Token: 0x02000742 RID: 1858
		private class FeedbackRectangle : IDisposable
		{
			// Token: 0x06006185 RID: 24965 RVA: 0x0018F64C File Offset: 0x0018D84C
			public FeedbackRectangle(Rectangle bounds)
			{
				this.dropDown = new ToolStripPanel.FeedbackRectangle.FeedbackDropDown(bounds);
			}

			// Token: 0x1700174E RID: 5966
			// (get) Token: 0x06006186 RID: 24966 RVA: 0x0018F660 File Offset: 0x0018D860
			// (set) Token: 0x06006187 RID: 24967 RVA: 0x0018F684 File Offset: 0x0018D884
			public bool Visible
			{
				get
				{
					return this.dropDown != null && !this.dropDown.IsDisposed && this.dropDown.Visible;
				}
				set
				{
					if (this.dropDown != null && !this.dropDown.IsDisposed)
					{
						this.dropDown.Visible = value;
					}
				}
			}

			// Token: 0x06006188 RID: 24968 RVA: 0x0018F6A7 File Offset: 0x0018D8A7
			public void Show(Point newLocation)
			{
				this.dropDown.Show(newLocation);
			}

			// Token: 0x06006189 RID: 24969 RVA: 0x0018F6B5 File Offset: 0x0018D8B5
			public void Move(Point newLocation)
			{
				this.dropDown.MoveTo(newLocation);
			}

			// Token: 0x0600618A RID: 24970 RVA: 0x0018F6C3 File Offset: 0x0018D8C3
			protected void Dispose(bool disposing)
			{
				if (disposing && this.dropDown != null)
				{
					this.Visible = false;
					this.dropDown.Dispose();
					this.dropDown = null;
				}
			}

			// Token: 0x0600618B RID: 24971 RVA: 0x0018F6E9 File Offset: 0x0018D8E9
			public void Dispose()
			{
				this.Dispose(true);
			}

			// Token: 0x0600618C RID: 24972 RVA: 0x0018F6F4 File Offset: 0x0018D8F4
			~FeedbackRectangle()
			{
				this.Dispose(false);
			}

			// Token: 0x0400419C RID: 16796
			private ToolStripPanel.FeedbackRectangle.FeedbackDropDown dropDown;

			// Token: 0x020008A0 RID: 2208
			private class FeedbackDropDown : ToolStripDropDown
			{
				// Token: 0x060070FC RID: 28924 RVA: 0x0019D1E8 File Offset: 0x0019B3E8
				public FeedbackDropDown(Rectangle bounds)
				{
					base.SetStyle(ControlStyles.AllPaintingInWmPaint, false);
					base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
					base.SetStyle(ControlStyles.CacheText, true);
					base.AutoClose = false;
					this.AutoSize = false;
					base.DropShadowEnabled = false;
					base.Bounds = bounds;
					Rectangle rect = bounds;
					rect.Inflate(-1, -1);
					Region region = new Region(bounds);
					region.Exclude(rect);
					IntSecurity.ChangeWindowRegionForTopLevel.Assert();
					base.Region = region;
				}

				// Token: 0x060070FD RID: 28925 RVA: 0x0019D268 File Offset: 0x0019B468
				private void ForceSynchronousPaint()
				{
					if (!base.IsDisposed && this._numPaintsServiced == 0)
					{
						try
						{
							NativeMethods.MSG msg = default(NativeMethods.MSG);
							while (UnsafeNativeMethods.PeekMessage(ref msg, new HandleRef(this, IntPtr.Zero), 15, 15, 1))
							{
								SafeNativeMethods.UpdateWindow(new HandleRef(null, msg.hwnd));
								int numPaintsServiced = this._numPaintsServiced;
								this._numPaintsServiced = numPaintsServiced + 1;
								if (numPaintsServiced > 20)
								{
									break;
								}
							}
						}
						finally
						{
							this._numPaintsServiced = 0;
						}
					}
				}

				// Token: 0x060070FE RID: 28926 RVA: 0x0000704A File Offset: 0x0000524A
				protected override void OnPaint(PaintEventArgs e)
				{
				}

				// Token: 0x060070FF RID: 28927 RVA: 0x0019D2EC File Offset: 0x0019B4EC
				protected override void OnPaintBackground(PaintEventArgs e)
				{
					base.Renderer.DrawToolStripBackground(new ToolStripRenderEventArgs(e.Graphics, this));
					base.Renderer.DrawToolStripBorder(new ToolStripRenderEventArgs(e.Graphics, this));
				}

				// Token: 0x06007100 RID: 28928 RVA: 0x0019D31C File Offset: 0x0019B51C
				protected override void OnOpening(CancelEventArgs e)
				{
					base.OnOpening(e);
					e.Cancel = false;
				}

				// Token: 0x06007101 RID: 28929 RVA: 0x0019D32C File Offset: 0x0019B52C
				public void MoveTo(Point newLocation)
				{
					base.Location = newLocation;
					this.ForceSynchronousPaint();
				}

				// Token: 0x06007102 RID: 28930 RVA: 0x0019D33B File Offset: 0x0019B53B
				[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				protected override void WndProc(ref Message m)
				{
					if (m.Msg == 132)
					{
						m.Result = (IntPtr)(-1);
					}
					base.WndProc(ref m);
				}

				// Token: 0x0400440A RID: 17418
				private const int MAX_PAINTS_TO_SERVICE = 20;

				// Token: 0x0400440B RID: 17419
				private int _numPaintsServiced;
			}
		}

		// Token: 0x02000743 RID: 1859
		[ListBindable(false)]
		[ComVisible(false)]
		public class ToolStripPanelRowCollection : ArrangedElementCollection, IList, ICollection, IEnumerable
		{
			// Token: 0x0600618D RID: 24973 RVA: 0x0018F724 File Offset: 0x0018D924
			public ToolStripPanelRowCollection(ToolStripPanel owner)
			{
				this.owner = owner;
			}

			// Token: 0x0600618E RID: 24974 RVA: 0x0018F733 File Offset: 0x0018D933
			public ToolStripPanelRowCollection(ToolStripPanel owner, ToolStripPanelRow[] value)
			{
				this.owner = owner;
				this.AddRange(value);
			}

			// Token: 0x1700174F RID: 5967
			public virtual ToolStripPanelRow this[int index]
			{
				get
				{
					return (ToolStripPanelRow)base.InnerList[index];
				}
			}

			// Token: 0x06006190 RID: 24976 RVA: 0x0018F75C File Offset: 0x0018D95C
			public int Add(ToolStripPanelRow value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				int num = base.InnerList.Add(value);
				this.OnAdd(value, num);
				return num;
			}

			// Token: 0x06006191 RID: 24977 RVA: 0x0018F790 File Offset: 0x0018D990
			public void AddRange(ToolStripPanelRow[] value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				ToolStripPanel toolStripPanel = this.owner;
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

			// Token: 0x06006192 RID: 24978 RVA: 0x0018F7F0 File Offset: 0x0018D9F0
			public void AddRange(ToolStripPanel.ToolStripPanelRowCollection value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				ToolStripPanel toolStripPanel = this.owner;
				if (toolStripPanel != null)
				{
					toolStripPanel.SuspendLayout();
				}
				try
				{
					int count = value.Count;
					for (int i = 0; i < count; i++)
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

			// Token: 0x06006193 RID: 24979 RVA: 0x00116048 File Offset: 0x00114248
			public bool Contains(ToolStripPanelRow value)
			{
				return base.InnerList.Contains(value);
			}

			// Token: 0x06006194 RID: 24980 RVA: 0x0018F85C File Offset: 0x0018DA5C
			public virtual void Clear()
			{
				if (this.owner != null)
				{
					this.owner.SuspendLayout();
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
						this.owner.ResumeLayout();
					}
				}
			}

			// Token: 0x06006195 RID: 24981 RVA: 0x0018F8BC File Offset: 0x0018DABC
			void IList.Clear()
			{
				this.Clear();
			}

			// Token: 0x17001750 RID: 5968
			// (get) Token: 0x06006196 RID: 24982 RVA: 0x001162BC File Offset: 0x001144BC
			bool IList.IsFixedSize
			{
				get
				{
					return base.InnerList.IsFixedSize;
				}
			}

			// Token: 0x06006197 RID: 24983 RVA: 0x00116048 File Offset: 0x00114248
			bool IList.Contains(object value)
			{
				return base.InnerList.Contains(value);
			}

			// Token: 0x17001751 RID: 5969
			// (get) Token: 0x06006198 RID: 24984 RVA: 0x001575CF File Offset: 0x001557CF
			bool IList.IsReadOnly
			{
				get
				{
					return base.InnerList.IsReadOnly;
				}
			}

			// Token: 0x06006199 RID: 24985 RVA: 0x0018F8C4 File Offset: 0x0018DAC4
			void IList.RemoveAt(int index)
			{
				this.RemoveAt(index);
			}

			// Token: 0x0600619A RID: 24986 RVA: 0x0018F8CD File Offset: 0x0018DACD
			void IList.Remove(object value)
			{
				this.Remove(value as ToolStripPanelRow);
			}

			// Token: 0x0600619B RID: 24987 RVA: 0x0018F8DB File Offset: 0x0018DADB
			int IList.Add(object value)
			{
				return this.Add(value as ToolStripPanelRow);
			}

			// Token: 0x0600619C RID: 24988 RVA: 0x0018F8E9 File Offset: 0x0018DAE9
			int IList.IndexOf(object value)
			{
				return this.IndexOf(value as ToolStripPanelRow);
			}

			// Token: 0x0600619D RID: 24989 RVA: 0x0018F8F7 File Offset: 0x0018DAF7
			void IList.Insert(int index, object value)
			{
				this.Insert(index, value as ToolStripPanelRow);
			}

			// Token: 0x17001752 RID: 5970
			object IList.this[int index]
			{
				get
				{
					return base.InnerList[index];
				}
				set
				{
					throw new NotSupportedException(SR.GetString("ToolStripCollectionMustInsertAndRemove"));
				}
			}

			// Token: 0x060061A0 RID: 24992 RVA: 0x001163AC File Offset: 0x001145AC
			public int IndexOf(ToolStripPanelRow value)
			{
				return base.InnerList.IndexOf(value);
			}

			// Token: 0x060061A1 RID: 24993 RVA: 0x0018F906 File Offset: 0x0018DB06
			public void Insert(int index, ToolStripPanelRow value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.InnerList.Insert(index, value);
				this.OnAdd(value, index);
			}

			// Token: 0x060061A2 RID: 24994 RVA: 0x0018F92B File Offset: 0x0018DB2B
			private void OnAdd(ToolStripPanelRow value, int index)
			{
				if (this.owner != null)
				{
					LayoutTransaction.DoLayout(this.owner, value, PropertyNames.Parent);
				}
			}

			// Token: 0x060061A3 RID: 24995 RVA: 0x0000704A File Offset: 0x0000524A
			private void OnAfterRemove(ToolStripPanelRow row)
			{
			}

			// Token: 0x060061A4 RID: 24996 RVA: 0x0018F946 File Offset: 0x0018DB46
			public void Remove(ToolStripPanelRow value)
			{
				base.InnerList.Remove(value);
				this.OnAfterRemove(value);
			}

			// Token: 0x060061A5 RID: 24997 RVA: 0x0018F95C File Offset: 0x0018DB5C
			public void RemoveAt(int index)
			{
				ToolStripPanelRow row = null;
				if (index < this.Count && index >= 0)
				{
					row = (ToolStripPanelRow)base.InnerList[index];
				}
				base.InnerList.RemoveAt(index);
				this.OnAfterRemove(row);
			}

			// Token: 0x060061A6 RID: 24998 RVA: 0x00116589 File Offset: 0x00114789
			public void CopyTo(ToolStripPanelRow[] array, int index)
			{
				base.InnerList.CopyTo(array, index);
			}

			// Token: 0x0400419D RID: 16797
			private ToolStripPanel owner;
		}

		// Token: 0x02000744 RID: 1860
		internal class ToolStripPanelControlCollection : WindowsFormsUtils.TypedControlCollection
		{
			// Token: 0x060061A7 RID: 24999 RVA: 0x0018F99D File Offset: 0x0018DB9D
			public ToolStripPanelControlCollection(ToolStripPanel owner) : base(owner, typeof(ToolStrip))
			{
				this.owner = owner;
			}

			// Token: 0x060061A8 RID: 25000 RVA: 0x0018F9B8 File Offset: 0x0018DBB8
			internal override void AddInternal(Control value)
			{
				if (value != null)
				{
					using (new LayoutTransaction(value, value, PropertyNames.Parent))
					{
						base.AddInternal(value);
						return;
					}
				}
				base.AddInternal(value);
			}

			// Token: 0x060061A9 RID: 25001 RVA: 0x0018FA00 File Offset: 0x0018DC00
			internal void Sort()
			{
				if (this.owner.Orientation == Orientation.Horizontal)
				{
					base.InnerList.Sort(new ToolStripPanel.ToolStripPanelControlCollection.YXComparer());
					return;
				}
				base.InnerList.Sort(new ToolStripPanel.ToolStripPanelControlCollection.XYComparer());
			}

			// Token: 0x0400419E RID: 16798
			private ToolStripPanel owner;

			// Token: 0x020008A1 RID: 2209
			public class XYComparer : IComparer
			{
				// Token: 0x06007104 RID: 28932 RVA: 0x0019D360 File Offset: 0x0019B560
				public int Compare(object first, object second)
				{
					Control control = first as Control;
					Control control2 = second as Control;
					if (control.Bounds.X < control2.Bounds.X)
					{
						return -1;
					}
					if (control.Bounds.X != control2.Bounds.X)
					{
						return 1;
					}
					if (control.Bounds.Y < control2.Bounds.Y)
					{
						return -1;
					}
					return 1;
				}
			}

			// Token: 0x020008A2 RID: 2210
			public class YXComparer : IComparer
			{
				// Token: 0x06007106 RID: 28934 RVA: 0x0019D3DC File Offset: 0x0019B5DC
				public int Compare(object first, object second)
				{
					Control control = first as Control;
					Control control2 = second as Control;
					if (control.Bounds.Y < control2.Bounds.Y)
					{
						return -1;
					}
					if (control.Bounds.Y != control2.Bounds.Y)
					{
						return 1;
					}
					if (control.Bounds.X < control2.Bounds.X)
					{
						return -1;
					}
					return 1;
				}
			}
		}
	}
}
