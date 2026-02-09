using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020003DC RID: 988
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.Windows.Forms.Design.ToolStripContentPanelDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("Load")]
	[Docking(DockingBehavior.Never)]
	[InitializationEvent("Load")]
	[ToolboxItem(false)]
	public class ToolStripContentPanel : Panel
	{
		// Token: 0x060041BA RID: 16826 RVA: 0x0011AA8C File Offset: 0x00118C8C
		public ToolStripContentPanel()
		{
			base.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x060041BB RID: 16827 RVA: 0x0000E244 File Offset: 0x0000C444
		// (set) Token: 0x060041BC RID: 16828 RVA: 0x0000704A File Offset: 0x0000524A
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[Localizable(false)]
		public override AutoSizeMode AutoSizeMode
		{
			get
			{
				return AutoSizeMode.GrowOnly;
			}
			set
			{
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x060041BD RID: 16829 RVA: 0x000F77FC File Offset: 0x000F59FC
		// (set) Token: 0x060041BE RID: 16830 RVA: 0x000F7804 File Offset: 0x000F5A04
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override AnchorStyles Anchor
		{
			get
			{
				return base.Anchor;
			}
			set
			{
				base.Anchor = value;
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x060041BF RID: 16831 RVA: 0x000A8A0B File Offset: 0x000A6C0B
		// (set) Token: 0x060041C0 RID: 16832 RVA: 0x000E3CCA File Offset: 0x000E1ECA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x060041C1 RID: 16833 RVA: 0x000F3EF0 File Offset: 0x000F20F0
		// (set) Token: 0x060041C2 RID: 16834 RVA: 0x000F3EF8 File Offset: 0x000F20F8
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

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x060041C3 RID: 16835 RVA: 0x000F3EDF File Offset: 0x000F20DF
		// (set) Token: 0x060041C4 RID: 16836 RVA: 0x000F3EE7 File Offset: 0x000F20E7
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

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x060041C5 RID: 16837 RVA: 0x000F77D9 File Offset: 0x000F59D9
		// (set) Token: 0x060041C6 RID: 16838 RVA: 0x000F77E1 File Offset: 0x000F59E1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x060041C7 RID: 16839 RVA: 0x00012091 File Offset: 0x00010291
		// (set) Token: 0x060041C8 RID: 16840 RVA: 0x0011AAA0 File Offset: 0x00118CA0
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				if (this.ParentInternal is ToolStripContainer && value == Color.Transparent)
				{
					this.ParentInternal.BackColor = Color.Transparent;
				}
				base.BackColor = value;
			}
		}

		// Token: 0x1400034D RID: 845
		// (add) Token: 0x060041C9 RID: 16841 RVA: 0x000F77EA File Offset: 0x000F59EA
		// (remove) Token: 0x060041CA RID: 16842 RVA: 0x000F77F3 File Offset: 0x000F59F3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x060041CB RID: 16843 RVA: 0x000DA4AB File Offset: 0x000D86AB
		// (set) Token: 0x060041CC RID: 16844 RVA: 0x000DA4B3 File Offset: 0x000D86B3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool CausesValidation
		{
			get
			{
				return base.CausesValidation;
			}
			set
			{
				base.CausesValidation = value;
			}
		}

		// Token: 0x1400034E RID: 846
		// (add) Token: 0x060041CD RID: 16845 RVA: 0x000DA4BC File Offset: 0x000D86BC
		// (remove) Token: 0x060041CE RID: 16846 RVA: 0x000DA4C5 File Offset: 0x000D86C5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler CausesValidationChanged
		{
			add
			{
				base.CausesValidationChanged += value;
			}
			remove
			{
				base.CausesValidationChanged -= value;
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x060041CF RID: 16847 RVA: 0x000F3FEE File Offset: 0x000F21EE
		// (set) Token: 0x060041D0 RID: 16848 RVA: 0x000F781E File Offset: 0x000F5A1E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
			}
		}

		// Token: 0x1400034F RID: 847
		// (add) Token: 0x060041D1 RID: 16849 RVA: 0x000F7928 File Offset: 0x000F5B28
		// (remove) Token: 0x060041D2 RID: 16850 RVA: 0x000F7931 File Offset: 0x000F5B31
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler DockChanged
		{
			add
			{
				base.DockChanged += value;
			}
			remove
			{
				base.DockChanged -= value;
			}
		}

		// Token: 0x14000350 RID: 848
		// (add) Token: 0x060041D3 RID: 16851 RVA: 0x0011AAD3 File Offset: 0x00118CD3
		// (remove) Token: 0x060041D4 RID: 16852 RVA: 0x0011AAE6 File Offset: 0x00118CE6
		[SRCategory("CatBehavior")]
		[SRDescription("ToolStripContentPanelOnLoadDescr")]
		public event EventHandler Load
		{
			add
			{
				base.Events.AddHandler(ToolStripContentPanel.EventLoad, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripContentPanel.EventLoad, value);
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x060041D5 RID: 16853 RVA: 0x000A95A1 File Offset: 0x000A77A1
		// (set) Token: 0x060041D6 RID: 16854 RVA: 0x000A95A9 File Offset: 0x000A77A9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Point Location
		{
			get
			{
				return base.Location;
			}
			set
			{
				base.Location = value;
			}
		}

		// Token: 0x14000351 RID: 849
		// (add) Token: 0x060041D7 RID: 16855 RVA: 0x000F793A File Offset: 0x000F5B3A
		// (remove) Token: 0x060041D8 RID: 16856 RVA: 0x000F7943 File Offset: 0x000F5B43
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler LocationChanged
		{
			add
			{
				base.LocationChanged += value;
			}
			remove
			{
				base.LocationChanged -= value;
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x060041D9 RID: 16857 RVA: 0x000204D4 File Offset: 0x0001E6D4
		// (set) Token: 0x060041DA RID: 16858 RVA: 0x000F786E File Offset: 0x000F5A6E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Size MinimumSize
		{
			get
			{
				return base.MinimumSize;
			}
			set
			{
				base.MinimumSize = value;
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x060041DB RID: 16859 RVA: 0x000204B7 File Offset: 0x0001E6B7
		// (set) Token: 0x060041DC RID: 16860 RVA: 0x000F7877 File Offset: 0x000F5A77
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Size MaximumSize
		{
			get
			{
				return base.MaximumSize;
			}
			set
			{
				base.MaximumSize = value;
			}
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x060041DD RID: 16861 RVA: 0x000F7880 File Offset: 0x000F5A80
		// (set) Token: 0x060041DE RID: 16862 RVA: 0x000F7888 File Offset: 0x000F5A88
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return base.Name;
			}
			set
			{
				base.Name = value;
			}
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x060041DF RID: 16863 RVA: 0x000AA342 File Offset: 0x000A8542
		// (set) Token: 0x060041E0 RID: 16864 RVA: 0x000AA34A File Offset: 0x000A854A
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

		// Token: 0x14000352 RID: 850
		// (add) Token: 0x060041E1 RID: 16865 RVA: 0x000AA353 File Offset: 0x000A8553
		// (remove) Token: 0x060041E2 RID: 16866 RVA: 0x000AA35C File Offset: 0x000A855C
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

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x060041E3 RID: 16867 RVA: 0x000F78C0 File Offset: 0x000F5AC0
		// (set) Token: 0x060041E4 RID: 16868 RVA: 0x000F78C8 File Offset: 0x000F5AC8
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
				base.TabStop = value;
			}
		}

		// Token: 0x14000353 RID: 851
		// (add) Token: 0x060041E5 RID: 16869 RVA: 0x000AA376 File Offset: 0x000A8576
		// (remove) Token: 0x060041E6 RID: 16870 RVA: 0x000AA37F File Offset: 0x000A857F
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

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x060041E7 RID: 16871 RVA: 0x0011AAF9 File Offset: 0x00118CF9
		private ToolStripRendererSwitcher RendererSwitcher
		{
			get
			{
				if (this.rendererSwitcher == null)
				{
					this.rendererSwitcher = new ToolStripRendererSwitcher(this, ToolStripRenderMode.System);
					this.HandleRendererChanged(this, EventArgs.Empty);
					this.rendererSwitcher.RendererChanged += this.HandleRendererChanged;
				}
				return this.rendererSwitcher;
			}
		}

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x060041E8 RID: 16872 RVA: 0x0011AB39 File Offset: 0x00118D39
		// (set) Token: 0x060041E9 RID: 16873 RVA: 0x0011AB46 File Offset: 0x00118D46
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

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x060041EA RID: 16874 RVA: 0x0011AB54 File Offset: 0x00118D54
		// (set) Token: 0x060041EB RID: 16875 RVA: 0x0011AB61 File Offset: 0x00118D61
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

		// Token: 0x14000354 RID: 852
		// (add) Token: 0x060041EC RID: 16876 RVA: 0x0011AB6F File Offset: 0x00118D6F
		// (remove) Token: 0x060041ED RID: 16877 RVA: 0x0011AB82 File Offset: 0x00118D82
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripRendererChanged")]
		public event EventHandler RendererChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripContentPanel.EventRendererChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripContentPanel.EventRendererChanged, value);
			}
		}

		// Token: 0x060041EE RID: 16878 RVA: 0x0011AB95 File Offset: 0x00118D95
		private void HandleRendererChanged(object sender, EventArgs e)
		{
			this.OnRendererChanged(e);
		}

		// Token: 0x060041EF RID: 16879 RVA: 0x0011AB9E File Offset: 0x00118D9E
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (!base.RecreatingHandle)
			{
				this.OnLoad(EventArgs.Empty);
			}
		}

		// Token: 0x060041F0 RID: 16880 RVA: 0x0011ABBC File Offset: 0x00118DBC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnLoad(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripContentPanel.EventLoad];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060041F1 RID: 16881 RVA: 0x0011ABEC File Offset: 0x00118DEC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			ToolStripContentPanelRenderEventArgs toolStripContentPanelRenderEventArgs = new ToolStripContentPanelRenderEventArgs(e.Graphics, this);
			this.Renderer.DrawToolStripContentPanelBackground(toolStripContentPanelRenderEventArgs);
			if (!toolStripContentPanelRenderEventArgs.Handled)
			{
				base.OnPaintBackground(e);
			}
		}

		// Token: 0x060041F2 RID: 16882 RVA: 0x0011AC24 File Offset: 0x00118E24
		protected virtual void OnRendererChanged(EventArgs e)
		{
			if (this.Renderer is ToolStripProfessionalRenderer)
			{
				this.state[ToolStripContentPanel.stateLastDoubleBuffer] = this.DoubleBuffered;
				base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			}
			else
			{
				this.DoubleBuffered = this.state[ToolStripContentPanel.stateLastDoubleBuffer];
			}
			this.Renderer.InitializeContentPanel(this);
			base.Invalidate();
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripContentPanel.EventRendererChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060041F3 RID: 16883 RVA: 0x0011ACAB File Offset: 0x00118EAB
		private void ResetRenderMode()
		{
			this.RendererSwitcher.ResetRenderMode();
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x0011ACB8 File Offset: 0x00118EB8
		private bool ShouldSerializeRenderMode()
		{
			return this.RendererSwitcher.ShouldSerializeRenderMode();
		}

		// Token: 0x04002525 RID: 9509
		private ToolStripRendererSwitcher rendererSwitcher;

		// Token: 0x04002526 RID: 9510
		private BitVector32 state;

		// Token: 0x04002527 RID: 9511
		private static readonly int stateLastDoubleBuffer = BitVector32.CreateMask();

		// Token: 0x04002528 RID: 9512
		private static readonly object EventRendererChanged = new object();

		// Token: 0x04002529 RID: 9513
		private static readonly object EventLoad = new object();
	}
}
