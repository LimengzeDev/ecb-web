using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x02000363 RID: 867
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultEvent("PanelClick")]
	[DefaultProperty("Text")]
	[Designer("System.Windows.Forms.Design.StatusBarDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class StatusBar : Control
	{
		// Token: 0x06003676 RID: 13942 RVA: 0x000F794C File Offset: 0x000F5B4C
		public StatusBar()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.Selectable, false);
			this.Dock = DockStyle.Bottom;
			this.TabStop = false;
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06003677 RID: 13943 RVA: 0x000F7998 File Offset: 0x000F5B98
		private static VisualStyleRenderer VisualStyleRenderer
		{
			get
			{
				if (VisualStyleRenderer.IsSupported)
				{
					if (StatusBar.renderer == null)
					{
						StatusBar.renderer = new VisualStyleRenderer(VisualStyleElement.ToolBar.Button.Normal);
					}
				}
				else
				{
					StatusBar.renderer = null;
				}
				return StatusBar.renderer;
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06003678 RID: 13944 RVA: 0x000F79C4 File Offset: 0x000F5BC4
		private int SizeGripWidth
		{
			get
			{
				if (this.sizeGripWidth == 0)
				{
					if (Application.RenderWithVisualStyles && StatusBar.VisualStyleRenderer != null)
					{
						VisualStyleRenderer visualStyleRenderer = StatusBar.VisualStyleRenderer;
						VisualStyleElement normal = VisualStyleElement.Status.GripperPane.Normal;
						visualStyleRenderer.SetParameters(normal);
						this.sizeGripWidth = visualStyleRenderer.GetPartSize(Graphics.FromHwndInternal(base.Handle), ThemeSizeType.True).Width;
						normal = VisualStyleElement.Status.Gripper.Normal;
						visualStyleRenderer.SetParameters(normal);
						Size partSize = visualStyleRenderer.GetPartSize(Graphics.FromHwndInternal(base.Handle), ThemeSizeType.True);
						this.sizeGripWidth += partSize.Width;
						this.sizeGripWidth = Math.Max(this.sizeGripWidth, 16);
					}
					else
					{
						this.sizeGripWidth = 16;
					}
				}
				return this.sizeGripWidth;
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06003679 RID: 13945 RVA: 0x000286A7 File Offset: 0x000268A7
		// (set) Token: 0x0600367A RID: 13946 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color BackColor
		{
			get
			{
				return SystemColors.Control;
			}
			set
			{
			}
		}

		// Token: 0x140002AB RID: 683
		// (add) Token: 0x0600367B RID: 13947 RVA: 0x00050CCA File Offset: 0x0004EECA
		// (remove) Token: 0x0600367C RID: 13948 RVA: 0x00050CD3 File Offset: 0x0004EED3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackColorChanged
		{
			add
			{
				base.BackColorChanged += value;
			}
			remove
			{
				base.BackColorChanged -= value;
			}
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x0600367D RID: 13949 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x0600367E RID: 13950 RVA: 0x000120AA File Offset: 0x000102AA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x140002AC RID: 684
		// (add) Token: 0x0600367F RID: 13951 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06003680 RID: 13952 RVA: 0x0001FE6A File Offset: 0x0001E06A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageChanged
		{
			add
			{
				base.BackgroundImageChanged += value;
			}
			remove
			{
				base.BackgroundImageChanged -= value;
			}
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06003681 RID: 13953 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06003682 RID: 13954 RVA: 0x000120BB File Offset: 0x000102BB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BackgroundImageLayout;
			}
			set
			{
				base.BackgroundImageLayout = value;
			}
		}

		// Token: 0x140002AD RID: 685
		// (add) Token: 0x06003683 RID: 13955 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06003684 RID: 13956 RVA: 0x0001FE7C File Offset: 0x0001E07C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageLayoutChanged
		{
			add
			{
				base.BackgroundImageLayoutChanged += value;
			}
			remove
			{
				base.BackgroundImageLayoutChanged -= value;
			}
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06003685 RID: 13957 RVA: 0x000F7A78 File Offset: 0x000F5C78
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "msctls_statusbar32";
				if (this.sizeGrip)
				{
					createParams.Style |= 256;
				}
				else
				{
					createParams.Style &= -257;
				}
				createParams.Style |= 12;
				return createParams;
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06003686 RID: 13958 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06003687 RID: 13959 RVA: 0x000F7AD5 File Offset: 0x000F5CD5
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, 22);
			}
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06003688 RID: 13960 RVA: 0x000A2F02 File Offset: 0x000A1102
		// (set) Token: 0x06003689 RID: 13961 RVA: 0x000A2F0A File Offset: 0x000A110A
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override bool DoubleBuffered
		{
			get
			{
				return base.DoubleBuffered;
			}
			set
			{
				base.DoubleBuffered = value;
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x0600368A RID: 13962 RVA: 0x000F3FEE File Offset: 0x000F21EE
		// (set) Token: 0x0600368B RID: 13963 RVA: 0x000F781E File Offset: 0x000F5A1E
		[Localizable(true)]
		[DefaultValue(DockStyle.Bottom)]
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

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x0600368C RID: 13964 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x0600368D RID: 13965 RVA: 0x000F7AE0 File Offset: 0x000F5CE0
		[Localizable(true)]
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
				this.SetPanelContentsWidths(false);
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x0600368E RID: 13966 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x0600368F RID: 13967 RVA: 0x0001216A File Offset: 0x0001036A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x140002AE RID: 686
		// (add) Token: 0x06003690 RID: 13968 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x06003691 RID: 13969 RVA: 0x000529BF File Offset: 0x00050BBF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ForeColorChanged
		{
			add
			{
				base.ForeColorChanged += value;
			}
			remove
			{
				base.ForeColorChanged -= value;
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06003692 RID: 13970 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x06003693 RID: 13971 RVA: 0x000120CC File Offset: 0x000102CC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ImeMode ImeMode
		{
			get
			{
				return base.ImeMode;
			}
			set
			{
				base.ImeMode = value;
			}
		}

		// Token: 0x140002AF RID: 687
		// (add) Token: 0x06003694 RID: 13972 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x06003695 RID: 13973 RVA: 0x0001C015 File Offset: 0x0001A215
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ImeModeChanged
		{
			add
			{
				base.ImeModeChanged += value;
			}
			remove
			{
				base.ImeModeChanged -= value;
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06003696 RID: 13974 RVA: 0x000F7AF0 File Offset: 0x000F5CF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRDescription("StatusBarPanelsDescr")]
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[MergableProperty(false)]
		public StatusBar.StatusBarPanelCollection Panels
		{
			get
			{
				if (this.panelsCollection == null)
				{
					this.panelsCollection = new StatusBar.StatusBarPanelCollection(this);
				}
				return this.panelsCollection;
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x000F7B0C File Offset: 0x000F5D0C
		// (set) Token: 0x06003698 RID: 13976 RVA: 0x000F7B22 File Offset: 0x000F5D22
		[Localizable(true)]
		public override string Text
		{
			get
			{
				if (this.simpleText == null)
				{
					return "";
				}
				return this.simpleText;
			}
			set
			{
				this.SetSimpleText(value);
				if (this.simpleText != value)
				{
					this.simpleText = value;
					this.OnTextChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06003699 RID: 13977 RVA: 0x000F7B4B File Offset: 0x000F5D4B
		// (set) Token: 0x0600369A RID: 13978 RVA: 0x000F7B54 File Offset: 0x000F5D54
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("StatusBarShowPanelsDescr")]
		public bool ShowPanels
		{
			get
			{
				return this.showPanels;
			}
			set
			{
				if (this.showPanels != value)
				{
					this.showPanels = value;
					this.layoutDirty = true;
					if (base.IsHandleCreated)
					{
						int wparam = (!this.showPanels) ? 1 : 0;
						base.SendMessage(1033, wparam, 0);
						if (this.showPanels)
						{
							base.PerformLayout();
							this.RealizePanels();
						}
						else if (this.tooltips != null)
						{
							for (int i = 0; i < this.panels.Count; i++)
							{
								this.tooltips.SetTool(this.panels[i], null);
							}
						}
						this.SetSimpleText(this.simpleText);
					}
				}
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x0600369B RID: 13979 RVA: 0x000F7BF6 File Offset: 0x000F5DF6
		// (set) Token: 0x0600369C RID: 13980 RVA: 0x000F7BFE File Offset: 0x000F5DFE
		[SRCategory("CatAppearance")]
		[DefaultValue(true)]
		[SRDescription("StatusBarSizingGripDescr")]
		public bool SizingGrip
		{
			get
			{
				return this.sizeGrip;
			}
			set
			{
				if (value != this.sizeGrip)
				{
					this.sizeGrip = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x0600369D RID: 13981 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x0600369E RID: 13982 RVA: 0x000AA36D File Offset: 0x000A856D
		[DefaultValue(false)]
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

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x0600369F RID: 13983 RVA: 0x000F7C16 File Offset: 0x000F5E16
		internal bool ToolTipSet
		{
			get
			{
				return this.toolTipSet;
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x060036A0 RID: 13984 RVA: 0x000F7C1E File Offset: 0x000F5E1E
		internal ToolTip MainToolTip
		{
			get
			{
				return this.mainToolTip;
			}
		}

		// Token: 0x140002B0 RID: 688
		// (add) Token: 0x060036A1 RID: 13985 RVA: 0x000F7C26 File Offset: 0x000F5E26
		// (remove) Token: 0x060036A2 RID: 13986 RVA: 0x000F7C39 File Offset: 0x000F5E39
		[SRCategory("CatBehavior")]
		[SRDescription("StatusBarDrawItem")]
		public event StatusBarDrawItemEventHandler DrawItem
		{
			add
			{
				base.Events.AddHandler(StatusBar.EVENT_SBDRAWITEM, value);
			}
			remove
			{
				base.Events.RemoveHandler(StatusBar.EVENT_SBDRAWITEM, value);
			}
		}

		// Token: 0x140002B1 RID: 689
		// (add) Token: 0x060036A3 RID: 13987 RVA: 0x000F7C4C File Offset: 0x000F5E4C
		// (remove) Token: 0x060036A4 RID: 13988 RVA: 0x000F7C5F File Offset: 0x000F5E5F
		[SRCategory("CatMouse")]
		[SRDescription("StatusBarOnPanelClickDescr")]
		public event StatusBarPanelClickEventHandler PanelClick
		{
			add
			{
				base.Events.AddHandler(StatusBar.EVENT_PANELCLICK, value);
			}
			remove
			{
				base.Events.RemoveHandler(StatusBar.EVENT_PANELCLICK, value);
			}
		}

		// Token: 0x140002B2 RID: 690
		// (add) Token: 0x060036A5 RID: 13989 RVA: 0x00020E17 File Offset: 0x0001F017
		// (remove) Token: 0x060036A6 RID: 13990 RVA: 0x00020E20 File Offset: 0x0001F020
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event PaintEventHandler Paint
		{
			add
			{
				base.Paint += value;
			}
			remove
			{
				base.Paint -= value;
			}
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x000F7C72 File Offset: 0x000F5E72
		internal bool ArePanelsRealized()
		{
			return this.showPanels && base.IsHandleCreated;
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x000F7C84 File Offset: 0x000F5E84
		internal void DirtyLayout()
		{
			this.layoutDirty = true;
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x000F7C90 File Offset: 0x000F5E90
		private void ApplyPanelWidths()
		{
			if (!base.IsHandleCreated)
			{
				return;
			}
			int count = this.panels.Count;
			if (count == 0)
			{
				int[] array = new int[]
				{
					base.Size.Width
				};
				if (this.sizeGrip)
				{
					array[0] -= this.SizeGripWidth;
				}
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 1028, 1, array);
				base.SendMessage(1039, 0, IntPtr.Zero);
				return;
			}
			int[] array2 = new int[count];
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				StatusBarPanel statusBarPanel = (StatusBarPanel)this.panels[i];
				num += statusBarPanel.Width;
				array2[i] = num;
				statusBarPanel.Right = array2[i];
			}
			UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 1028, count, array2);
			for (int j = 0; j < count; j++)
			{
				StatusBarPanel statusBarPanel = (StatusBarPanel)this.panels[j];
				this.UpdateTooltip(statusBarPanel);
			}
			this.layoutDirty = false;
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x000F7DA8 File Offset: 0x000F5FA8
		protected override void CreateHandle()
		{
			if (!base.RecreatingHandle)
			{
				IntPtr userCookie = UnsafeNativeMethods.ThemingScope.Activate();
				try
				{
					SafeNativeMethods.InitCommonControlsEx(new NativeMethods.INITCOMMONCONTROLSEX
					{
						dwICC = 4
					});
				}
				finally
				{
					UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
				}
			}
			base.CreateHandle();
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x000F7DF8 File Offset: 0x000F5FF8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.panelsCollection != null)
			{
				StatusBarPanel[] array = new StatusBarPanel[this.panelsCollection.Count];
				((ICollection)this.panelsCollection).CopyTo(array, 0);
				this.panelsCollection.Clear();
				foreach (StatusBarPanel statusBarPanel in array)
				{
					statusBarPanel.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x000F7E5A File Offset: 0x000F605A
		private void ForcePanelUpdate()
		{
			if (this.ArePanelsRealized())
			{
				this.layoutDirty = true;
				this.SetPanelContentsWidths(true);
				base.PerformLayout();
				this.RealizePanels();
			}
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x000F7E80 File Offset: 0x000F6080
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (!base.DesignMode)
			{
				this.tooltips = new StatusBar.ControlToolTip(this);
			}
			if (!this.showPanels)
			{
				base.SendMessage(1033, 1, 0);
				this.SetSimpleText(this.simpleText);
				return;
			}
			this.ForcePanelUpdate();
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x000F7ED1 File Offset: 0x000F60D1
		protected override void OnHandleDestroyed(EventArgs e)
		{
			base.OnHandleDestroyed(e);
			if (this.tooltips != null)
			{
				this.tooltips.Dispose();
				this.tooltips = null;
			}
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x000F7EF4 File Offset: 0x000F60F4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.lastClick.X = e.X;
			this.lastClick.Y = e.Y;
			base.OnMouseDown(e);
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x000F7F20 File Offset: 0x000F6120
		protected virtual void OnPanelClick(StatusBarPanelClickEventArgs e)
		{
			StatusBarPanelClickEventHandler statusBarPanelClickEventHandler = (StatusBarPanelClickEventHandler)base.Events[StatusBar.EVENT_PANELCLICK];
			if (statusBarPanelClickEventHandler != null)
			{
				statusBarPanelClickEventHandler(this, e);
			}
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x000F7F4E File Offset: 0x000F614E
		protected override void OnLayout(LayoutEventArgs levent)
		{
			if (this.showPanels)
			{
				this.LayoutPanels();
				if (base.IsHandleCreated && this.panelsRealized != this.panels.Count)
				{
					this.RealizePanels();
				}
			}
			base.OnLayout(levent);
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x000F7F88 File Offset: 0x000F6188
		internal void RealizePanels()
		{
			int count = this.panels.Count;
			int num = this.panelsRealized;
			this.panelsRealized = 0;
			if (count == 0)
			{
				base.SendMessage(NativeMethods.SB_SETTEXT, 0, "");
			}
			int i;
			for (i = 0; i < count; i++)
			{
				StatusBarPanel statusBarPanel = (StatusBarPanel)this.panels[i];
				try
				{
					statusBarPanel.Realize();
					this.panelsRealized++;
				}
				catch
				{
				}
			}
			while (i < num)
			{
				base.SendMessage(NativeMethods.SB_SETTEXT, 0, null);
				i++;
			}
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x000F8028 File Offset: 0x000F6228
		internal void RemoveAllPanelsWithoutUpdate()
		{
			int count = this.panels.Count;
			for (int i = 0; i < count; i++)
			{
				StatusBarPanel statusBarPanel = (StatusBarPanel)this.panels[i];
				statusBarPanel.ParentInternal = null;
			}
			this.panels.Clear();
			if (this.showPanels)
			{
				this.ApplyPanelWidths();
				this.ForcePanelUpdate();
			}
		}

		// Token: 0x060036B4 RID: 14004 RVA: 0x000F8088 File Offset: 0x000F6288
		internal void SetPanelContentsWidths(bool newPanels)
		{
			int count = this.panels.Count;
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				StatusBarPanel statusBarPanel = (StatusBarPanel)this.panels[i];
				if (statusBarPanel.AutoSize == StatusBarPanelAutoSize.Contents)
				{
					int contentsWidth = statusBarPanel.GetContentsWidth(newPanels);
					if (statusBarPanel.Width != contentsWidth)
					{
						statusBarPanel.Width = contentsWidth;
						flag = true;
					}
				}
			}
			if (flag)
			{
				this.DirtyLayout();
				base.PerformLayout();
			}
		}

		// Token: 0x060036B5 RID: 14005 RVA: 0x000F80F8 File Offset: 0x000F62F8
		private void SetSimpleText(string simpleText)
		{
			if (!this.showPanels && base.IsHandleCreated)
			{
				int num = 511;
				if (this.RightToLeft == RightToLeft.Yes)
				{
					num |= 1024;
				}
				base.SendMessage(NativeMethods.SB_SETTEXT, num, simpleText);
			}
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x000F813C File Offset: 0x000F633C
		private void LayoutPanels()
		{
			int num = 0;
			int num2 = 0;
			StatusBarPanel[] array = new StatusBarPanel[this.panels.Count];
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				StatusBarPanel statusBarPanel = (StatusBarPanel)this.panels[i];
				if (statusBarPanel.AutoSize == StatusBarPanelAutoSize.Spring)
				{
					array[num2] = statusBarPanel;
					num2++;
				}
				else
				{
					num += statusBarPanel.Width;
				}
			}
			if (num2 > 0)
			{
				Rectangle bounds = base.Bounds;
				int j = num2;
				int num3 = bounds.Width - num;
				if (this.sizeGrip)
				{
					num3 -= this.SizeGripWidth;
				}
				int num4 = int.MinValue;
				while (j > 0)
				{
					int num5 = num3 / j;
					if (num3 == num4)
					{
						break;
					}
					num4 = num3;
					for (int k = 0; k < num2; k++)
					{
						StatusBarPanel statusBarPanel = array[k];
						if (statusBarPanel != null)
						{
							if (num5 < statusBarPanel.MinWidth)
							{
								if (statusBarPanel.Width != statusBarPanel.MinWidth)
								{
									flag = true;
								}
								statusBarPanel.Width = statusBarPanel.MinWidth;
								array[k] = null;
								j--;
								num3 -= statusBarPanel.MinWidth;
							}
							else
							{
								if (statusBarPanel.Width != num5)
								{
									flag = true;
								}
								statusBarPanel.Width = num5;
							}
						}
					}
				}
			}
			if (flag || this.layoutDirty)
			{
				this.ApplyPanelWidths();
			}
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x000F8274 File Offset: 0x000F6474
		protected virtual void OnDrawItem(StatusBarDrawItemEventArgs sbdievent)
		{
			StatusBarDrawItemEventHandler statusBarDrawItemEventHandler = (StatusBarDrawItemEventHandler)base.Events[StatusBar.EVENT_SBDRAWITEM];
			if (statusBarDrawItemEventHandler != null)
			{
				statusBarDrawItemEventHandler(this, sbdievent);
			}
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x000F82A2 File Offset: 0x000F64A2
		protected override void OnResize(EventArgs e)
		{
			base.Invalidate();
			base.OnResize(e);
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x000F82B4 File Offset: 0x000F64B4
		public override string ToString()
		{
			string text = base.ToString();
			if (this.Panels != null)
			{
				text = text + ", Panels.Count: " + this.Panels.Count.ToString(CultureInfo.CurrentCulture);
				if (this.Panels.Count > 0)
				{
					text = text + ", Panels[0]: " + this.Panels[0].ToString();
				}
			}
			return text;
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x000F8320 File Offset: 0x000F6520
		internal void SetToolTip(ToolTip t)
		{
			this.mainToolTip = t;
			this.toolTipSet = true;
		}

		// Token: 0x060036BB RID: 14011 RVA: 0x000F8330 File Offset: 0x000F6530
		internal void UpdateTooltip(StatusBarPanel panel)
		{
			if (this.tooltips == null)
			{
				if (!base.IsHandleCreated || base.DesignMode)
				{
					return;
				}
				this.tooltips = new StatusBar.ControlToolTip(this);
			}
			if (panel.Parent == this && panel.ToolTipText.Length > 0)
			{
				int width = SystemInformation.Border3DSize.Width;
				StatusBar.ControlToolTip.Tool tool = this.tooltips.GetTool(panel);
				if (tool == null)
				{
					tool = new StatusBar.ControlToolTip.Tool();
				}
				tool.text = panel.ToolTipText;
				tool.rect = new Rectangle(panel.Right - panel.Width + width, 0, panel.Width - width, base.Height);
				this.tooltips.SetTool(panel, tool);
				return;
			}
			this.tooltips.SetTool(panel, null);
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x000F83F0 File Offset: 0x000F65F0
		private void UpdatePanelIndex()
		{
			int count = this.panels.Count;
			for (int i = 0; i < count; i++)
			{
				((StatusBarPanel)this.panels[i]).Index = i;
			}
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x000F842C File Offset: 0x000F662C
		private void WmDrawItem(ref Message m)
		{
			NativeMethods.DRAWITEMSTRUCT drawitemstruct = (NativeMethods.DRAWITEMSTRUCT)m.GetLParam(typeof(NativeMethods.DRAWITEMSTRUCT));
			int count = this.panels.Count;
			if (drawitemstruct.itemID >= 0)
			{
				int itemID = drawitemstruct.itemID;
			}
			StatusBarPanel panel = (StatusBarPanel)this.panels[drawitemstruct.itemID];
			Graphics graphics = Graphics.FromHdcInternal(drawitemstruct.hDC);
			Rectangle r = Rectangle.FromLTRB(drawitemstruct.rcItem.left, drawitemstruct.rcItem.top, drawitemstruct.rcItem.right, drawitemstruct.rcItem.bottom);
			this.OnDrawItem(new StatusBarDrawItemEventArgs(graphics, this.Font, r, drawitemstruct.itemID, DrawItemState.None, panel, this.ForeColor, this.BackColor));
			graphics.Dispose();
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x000F84F4 File Offset: 0x000F66F4
		private void WmNotifyNMClick(NativeMethods.NMHDR note)
		{
			if (!this.showPanels)
			{
				return;
			}
			int count = this.panels.Count;
			int num = 0;
			int num2 = -1;
			for (int i = 0; i < count; i++)
			{
				StatusBarPanel statusBarPanel = (StatusBarPanel)this.panels[i];
				num += statusBarPanel.Width;
				if (this.lastClick.X < num)
				{
					num2 = i;
					break;
				}
			}
			if (num2 != -1)
			{
				MouseButtons button = MouseButtons.Left;
				int clicks = 0;
				switch (note.code)
				{
				case -6:
					button = MouseButtons.Right;
					clicks = 2;
					break;
				case -5:
					button = MouseButtons.Right;
					clicks = 1;
					break;
				case -3:
					button = MouseButtons.Left;
					clicks = 2;
					break;
				case -2:
					button = MouseButtons.Left;
					clicks = 1;
					break;
				}
				Point point = this.lastClick;
				StatusBarPanel statusBarPanel2 = (StatusBarPanel)this.panels[num2];
				StatusBarPanelClickEventArgs e = new StatusBarPanelClickEventArgs(statusBarPanel2, button, clicks, point.X, point.Y);
				this.OnPanelClick(e);
			}
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x000F85FC File Offset: 0x000F67FC
		private void WmNCHitTest(ref Message m)
		{
			int num = NativeMethods.Util.LOWORD(m.LParam);
			Rectangle bounds = base.Bounds;
			bool flag = true;
			if (num > bounds.X + bounds.Width - this.SizeGripWidth)
			{
				Control parentInternal = this.ParentInternal;
				if (parentInternal != null && parentInternal is Form)
				{
					FormBorderStyle formBorderStyle = ((Form)parentInternal).FormBorderStyle;
					if (formBorderStyle != FormBorderStyle.Sizable && formBorderStyle != FormBorderStyle.SizableToolWindow)
					{
						flag = false;
					}
					if (!((Form)parentInternal).TopLevel || this.Dock != DockStyle.Bottom)
					{
						flag = false;
					}
					if (flag)
					{
						Control.ControlCollection controls = parentInternal.Controls;
						int count = controls.Count;
						for (int i = 0; i < count; i++)
						{
							Control control = controls[i];
							if (control != this && control.Dock == DockStyle.Bottom && control.Top > base.Top)
							{
								flag = false;
								break;
							}
						}
					}
				}
				else
				{
					flag = false;
				}
			}
			if (flag)
			{
				base.WndProc(ref m);
				return;
			}
			m.Result = (IntPtr)1;
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x000F86F0 File Offset: 0x000F68F0
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int num = m.Msg;
			if (num <= 132)
			{
				if (num != 78)
				{
					if (num != 132)
					{
						goto IL_7B;
					}
					this.WmNCHitTest(ref m);
					return;
				}
			}
			else
			{
				if (num == 8235)
				{
					this.WmDrawItem(ref m);
					return;
				}
				if (num != 8270)
				{
					goto IL_7B;
				}
			}
			NativeMethods.NMHDR nmhdr = (NativeMethods.NMHDR)m.GetLParam(typeof(NativeMethods.NMHDR));
			num = nmhdr.code;
			if (num - -6 <= 1 || num - -3 <= 1)
			{
				this.WmNotifyNMClick(nmhdr);
				return;
			}
			base.WndProc(ref m);
			return;
			IL_7B:
			base.WndProc(ref m);
		}

		// Token: 0x040021B8 RID: 8632
		private int sizeGripWidth;

		// Token: 0x040021B9 RID: 8633
		private const int SIMPLE_INDEX = 255;

		// Token: 0x040021BA RID: 8634
		private static readonly object EVENT_PANELCLICK = new object();

		// Token: 0x040021BB RID: 8635
		private static readonly object EVENT_SBDRAWITEM = new object();

		// Token: 0x040021BC RID: 8636
		private bool showPanels;

		// Token: 0x040021BD RID: 8637
		private bool layoutDirty;

		// Token: 0x040021BE RID: 8638
		private int panelsRealized;

		// Token: 0x040021BF RID: 8639
		private bool sizeGrip = true;

		// Token: 0x040021C0 RID: 8640
		private string simpleText;

		// Token: 0x040021C1 RID: 8641
		private Point lastClick = new Point(0, 0);

		// Token: 0x040021C2 RID: 8642
		private IList panels = new ArrayList();

		// Token: 0x040021C3 RID: 8643
		private StatusBar.StatusBarPanelCollection panelsCollection;

		// Token: 0x040021C4 RID: 8644
		private StatusBar.ControlToolTip tooltips;

		// Token: 0x040021C5 RID: 8645
		private ToolTip mainToolTip;

		// Token: 0x040021C6 RID: 8646
		private bool toolTipSet;

		// Token: 0x040021C7 RID: 8647
		private static VisualStyleRenderer renderer = null;

		// Token: 0x0200071D RID: 1821
		[ListBindable(false)]
		public class StatusBarPanelCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x0600603A RID: 24634 RVA: 0x0018AB83 File Offset: 0x00188D83
			public StatusBarPanelCollection(StatusBar owner)
			{
				this.owner = owner;
			}

			// Token: 0x17001700 RID: 5888
			public virtual StatusBarPanel this[int index]
			{
				get
				{
					return (StatusBarPanel)this.owner.panels[index];
				}
				set
				{
					if (value == null)
					{
						throw new ArgumentNullException("StatusBarPanel");
					}
					this.owner.layoutDirty = true;
					if (value.Parent != null)
					{
						throw new ArgumentException(SR.GetString("ObjectHasParent"), "value");
					}
					int count = this.owner.panels.Count;
					if (index < 0 || index >= count)
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					StatusBarPanel statusBarPanel = (StatusBarPanel)this.owner.panels[index];
					statusBarPanel.ParentInternal = null;
					value.ParentInternal = this.owner;
					if (value.AutoSize == StatusBarPanelAutoSize.Contents)
					{
						value.Width = value.GetContentsWidth(true);
					}
					this.owner.panels[index] = value;
					value.Index = index;
					if (this.owner.ArePanelsRealized())
					{
						this.owner.PerformLayout();
						value.Realize();
					}
				}
			}

			// Token: 0x17001701 RID: 5889
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					if (value is StatusBarPanel)
					{
						this[index] = (StatusBarPanel)value;
						return;
					}
					throw new ArgumentException(SR.GetString("StatusBarBadStatusBarPanel"), "value");
				}
			}

			// Token: 0x17001702 RID: 5890
			public virtual StatusBarPanel this[string key]
			{
				get
				{
					if (string.IsNullOrEmpty(key))
					{
						return null;
					}
					int index = this.IndexOfKey(key);
					if (this.IsValidIndex(index))
					{
						return this[index];
					}
					return null;
				}
			}

			// Token: 0x17001703 RID: 5891
			// (get) Token: 0x06006040 RID: 24640 RVA: 0x0018AD21 File Offset: 0x00188F21
			[Browsable(false)]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int Count
			{
				get
				{
					return this.owner.panels.Count;
				}
			}

			// Token: 0x17001704 RID: 5892
			// (get) Token: 0x06006041 RID: 24641 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17001705 RID: 5893
			// (get) Token: 0x06006042 RID: 24642 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001706 RID: 5894
			// (get) Token: 0x06006043 RID: 24643 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001707 RID: 5895
			// (get) Token: 0x06006044 RID: 24644 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06006045 RID: 24645 RVA: 0x0018AD34 File Offset: 0x00188F34
			public virtual StatusBarPanel Add(string text)
			{
				StatusBarPanel statusBarPanel = new StatusBarPanel();
				statusBarPanel.Text = text;
				this.Add(statusBarPanel);
				return statusBarPanel;
			}

			// Token: 0x06006046 RID: 24646 RVA: 0x0018AD58 File Offset: 0x00188F58
			public virtual int Add(StatusBarPanel value)
			{
				int count = this.owner.panels.Count;
				this.Insert(count, value);
				return count;
			}

			// Token: 0x06006047 RID: 24647 RVA: 0x0018AD7F File Offset: 0x00188F7F
			int IList.Add(object value)
			{
				if (value is StatusBarPanel)
				{
					return this.Add((StatusBarPanel)value);
				}
				throw new ArgumentException(SR.GetString("StatusBarBadStatusBarPanel"), "value");
			}

			// Token: 0x06006048 RID: 24648 RVA: 0x0018ADAC File Offset: 0x00188FAC
			public virtual void AddRange(StatusBarPanel[] panels)
			{
				if (panels == null)
				{
					throw new ArgumentNullException("panels");
				}
				foreach (StatusBarPanel value in panels)
				{
					this.Add(value);
				}
			}

			// Token: 0x06006049 RID: 24649 RVA: 0x0018ADE3 File Offset: 0x00188FE3
			public bool Contains(StatusBarPanel panel)
			{
				return this.IndexOf(panel) != -1;
			}

			// Token: 0x0600604A RID: 24650 RVA: 0x0018ADF2 File Offset: 0x00188FF2
			bool IList.Contains(object panel)
			{
				return panel is StatusBarPanel && this.Contains((StatusBarPanel)panel);
			}

			// Token: 0x0600604B RID: 24651 RVA: 0x0018AE0A File Offset: 0x0018900A
			public virtual bool ContainsKey(string key)
			{
				return this.IsValidIndex(this.IndexOfKey(key));
			}

			// Token: 0x0600604C RID: 24652 RVA: 0x0018AE1C File Offset: 0x0018901C
			public int IndexOf(StatusBarPanel panel)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (this[i] == panel)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x0600604D RID: 24653 RVA: 0x0018AE47 File Offset: 0x00189047
			int IList.IndexOf(object panel)
			{
				if (panel is StatusBarPanel)
				{
					return this.IndexOf((StatusBarPanel)panel);
				}
				return -1;
			}

			// Token: 0x0600604E RID: 24654 RVA: 0x0018AE60 File Offset: 0x00189060
			public virtual int IndexOfKey(string key)
			{
				if (string.IsNullOrEmpty(key))
				{
					return -1;
				}
				if (this.IsValidIndex(this.lastAccessedIndex) && WindowsFormsUtils.SafeCompareStrings(this[this.lastAccessedIndex].Name, key, true))
				{
					return this.lastAccessedIndex;
				}
				for (int i = 0; i < this.Count; i++)
				{
					if (WindowsFormsUtils.SafeCompareStrings(this[i].Name, key, true))
					{
						this.lastAccessedIndex = i;
						return i;
					}
				}
				this.lastAccessedIndex = -1;
				return -1;
			}

			// Token: 0x0600604F RID: 24655 RVA: 0x0018AEE0 File Offset: 0x001890E0
			public virtual void Insert(int index, StatusBarPanel value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.owner.layoutDirty = true;
				if (value.Parent != this.owner && value.Parent != null)
				{
					throw new ArgumentException(SR.GetString("ObjectHasParent"), "value");
				}
				int count = this.owner.panels.Count;
				if (index < 0 || index > count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				value.ParentInternal = this.owner;
				StatusBarPanelAutoSize autoSize = value.AutoSize;
				if (autoSize - StatusBarPanelAutoSize.None > 1 && autoSize == StatusBarPanelAutoSize.Contents)
				{
					value.Width = value.GetContentsWidth(true);
				}
				this.owner.panels.Insert(index, value);
				this.owner.UpdatePanelIndex();
				this.owner.ForcePanelUpdate();
			}

			// Token: 0x06006050 RID: 24656 RVA: 0x0018AFCF File Offset: 0x001891CF
			void IList.Insert(int index, object value)
			{
				if (value is StatusBarPanel)
				{
					this.Insert(index, (StatusBarPanel)value);
					return;
				}
				throw new ArgumentException(SR.GetString("StatusBarBadStatusBarPanel"), "value");
			}

			// Token: 0x06006051 RID: 24657 RVA: 0x0018AFFB File Offset: 0x001891FB
			private bool IsValidIndex(int index)
			{
				return index >= 0 && index < this.Count;
			}

			// Token: 0x06006052 RID: 24658 RVA: 0x0018B00C File Offset: 0x0018920C
			public virtual void Clear()
			{
				this.owner.RemoveAllPanelsWithoutUpdate();
				this.owner.PerformLayout();
			}

			// Token: 0x06006053 RID: 24659 RVA: 0x0018B024 File Offset: 0x00189224
			public virtual void Remove(StatusBarPanel value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("StatusBarPanel");
				}
				if (value.Parent != this.owner)
				{
					return;
				}
				this.RemoveAt(value.Index);
			}

			// Token: 0x06006054 RID: 24660 RVA: 0x0018B04F File Offset: 0x0018924F
			void IList.Remove(object value)
			{
				if (value is StatusBarPanel)
				{
					this.Remove((StatusBarPanel)value);
				}
			}

			// Token: 0x06006055 RID: 24661 RVA: 0x0018B068 File Offset: 0x00189268
			public virtual void RemoveAt(int index)
			{
				int count = this.Count;
				if (index < 0 || index >= count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				StatusBarPanel statusBarPanel = (StatusBarPanel)this.owner.panels[index];
				this.owner.panels.RemoveAt(index);
				statusBarPanel.ParentInternal = null;
				this.owner.UpdateTooltip(statusBarPanel);
				this.owner.UpdatePanelIndex();
				this.owner.ForcePanelUpdate();
			}

			// Token: 0x06006056 RID: 24662 RVA: 0x0018B108 File Offset: 0x00189308
			public virtual void RemoveByKey(string key)
			{
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					this.RemoveAt(index);
				}
			}

			// Token: 0x06006057 RID: 24663 RVA: 0x0018B12D File Offset: 0x0018932D
			void ICollection.CopyTo(Array dest, int index)
			{
				this.owner.panels.CopyTo(dest, index);
			}

			// Token: 0x06006058 RID: 24664 RVA: 0x0018B141 File Offset: 0x00189341
			public IEnumerator GetEnumerator()
			{
				if (this.owner.panels != null)
				{
					return this.owner.panels.GetEnumerator();
				}
				return new StatusBarPanel[0].GetEnumerator();
			}

			// Token: 0x0400414C RID: 16716
			private StatusBar owner;

			// Token: 0x0400414D RID: 16717
			private int lastAccessedIndex = -1;
		}

		// Token: 0x0200071E RID: 1822
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		private class ControlToolTip
		{
			// Token: 0x06006059 RID: 24665 RVA: 0x0018B16C File Offset: 0x0018936C
			public ControlToolTip(Control parent)
			{
				this.window = new StatusBar.ControlToolTip.ToolTipNativeWindow(this);
				this.parent = parent;
			}

			// Token: 0x17001708 RID: 5896
			// (get) Token: 0x0600605A RID: 24666 RVA: 0x0018B194 File Offset: 0x00189394
			protected CreateParams CreateParams
			{
				get
				{
					SafeNativeMethods.InitCommonControlsEx(new NativeMethods.INITCOMMONCONTROLSEX
					{
						dwICC = 8
					});
					CreateParams createParams = new CreateParams();
					createParams.Parent = IntPtr.Zero;
					createParams.ClassName = "tooltips_class32";
					createParams.Style |= 1;
					createParams.ExStyle = 0;
					createParams.Caption = null;
					return createParams;
				}
			}

			// Token: 0x17001709 RID: 5897
			// (get) Token: 0x0600605B RID: 24667 RVA: 0x0018B1EE File Offset: 0x001893EE
			public IntPtr Handle
			{
				get
				{
					if (this.window.Handle == IntPtr.Zero)
					{
						this.CreateHandle();
					}
					return this.window.Handle;
				}
			}

			// Token: 0x1700170A RID: 5898
			// (get) Token: 0x0600605C RID: 24668 RVA: 0x0018B218 File Offset: 0x00189418
			private bool IsHandleCreated
			{
				get
				{
					return this.window.Handle != IntPtr.Zero;
				}
			}

			// Token: 0x0600605D RID: 24669 RVA: 0x0018B22F File Offset: 0x0018942F
			private void AssignId(StatusBar.ControlToolTip.Tool tool)
			{
				tool.id = (IntPtr)this.nextId;
				this.nextId++;
			}

			// Token: 0x0600605E RID: 24670 RVA: 0x0018B250 File Offset: 0x00189450
			public void SetTool(object key, StatusBar.ControlToolTip.Tool tool)
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				StatusBar.ControlToolTip.Tool tool2 = null;
				if (this.tools.ContainsKey(key))
				{
					tool2 = (StatusBar.ControlToolTip.Tool)this.tools[key];
				}
				if (tool2 != null)
				{
					flag = true;
				}
				if (tool != null)
				{
					flag2 = true;
				}
				if (tool != null && tool2 != null && tool.id == tool2.id)
				{
					flag3 = true;
				}
				if (flag3)
				{
					this.UpdateTool(tool);
				}
				else
				{
					if (flag)
					{
						this.RemoveTool(tool2);
					}
					if (flag2)
					{
						this.AddTool(tool);
					}
				}
				if (tool != null)
				{
					this.tools[key] = tool;
					return;
				}
				this.tools.Remove(key);
			}

			// Token: 0x0600605F RID: 24671 RVA: 0x0018B2E7 File Offset: 0x001894E7
			public StatusBar.ControlToolTip.Tool GetTool(object key)
			{
				return (StatusBar.ControlToolTip.Tool)this.tools[key];
			}

			// Token: 0x06006060 RID: 24672 RVA: 0x0018B2FC File Offset: 0x001894FC
			private void AddTool(StatusBar.ControlToolTip.Tool tool)
			{
				if (tool != null && tool.text != null && tool.text.Length > 0)
				{
					StatusBar statusBar = (StatusBar)this.parent;
					int num;
					if (statusBar.ToolTipSet)
					{
						num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(statusBar.MainToolTip, statusBar.MainToolTip.Handle), NativeMethods.TTM_ADDTOOL, 0, this.GetTOOLINFO(tool));
					}
					else
					{
						num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, this.Handle), NativeMethods.TTM_ADDTOOL, 0, this.GetTOOLINFO(tool));
					}
					if (num == 0)
					{
						throw new InvalidOperationException(SR.GetString("StatusBarAddFailed"));
					}
				}
			}

			// Token: 0x06006061 RID: 24673 RVA: 0x0018B3A4 File Offset: 0x001895A4
			private void RemoveTool(StatusBar.ControlToolTip.Tool tool)
			{
				if (tool != null && tool.text != null && tool.text.Length > 0 && (int)tool.id >= 0)
				{
					UnsafeNativeMethods.SendMessage(new HandleRef(this, this.Handle), NativeMethods.TTM_DELTOOL, 0, this.GetMinTOOLINFO(tool));
				}
			}

			// Token: 0x06006062 RID: 24674 RVA: 0x0018B3F8 File Offset: 0x001895F8
			private void UpdateTool(StatusBar.ControlToolTip.Tool tool)
			{
				if (tool != null && tool.text != null && tool.text.Length > 0 && (int)tool.id >= 0)
				{
					UnsafeNativeMethods.SendMessage(new HandleRef(this, this.Handle), NativeMethods.TTM_SETTOOLINFO, 0, this.GetTOOLINFO(tool));
				}
			}

			// Token: 0x06006063 RID: 24675 RVA: 0x0018B44C File Offset: 0x0018964C
			protected void CreateHandle()
			{
				if (this.IsHandleCreated)
				{
					return;
				}
				this.window.CreateHandle(this.CreateParams);
				SafeNativeMethods.SetWindowPos(new HandleRef(this, this.Handle), NativeMethods.HWND_TOPMOST, 0, 0, 0, 0, 19);
				UnsafeNativeMethods.SendMessage(new HandleRef(this, this.Handle), 1048, 0, SystemInformation.MaxWindowTrackSize.Width);
			}

			// Token: 0x06006064 RID: 24676 RVA: 0x0018B4B5 File Offset: 0x001896B5
			protected void DestroyHandle()
			{
				if (this.IsHandleCreated)
				{
					this.window.DestroyHandle();
					this.tools.Clear();
				}
			}

			// Token: 0x06006065 RID: 24677 RVA: 0x0018B4D5 File Offset: 0x001896D5
			public void Dispose()
			{
				this.DestroyHandle();
			}

			// Token: 0x06006066 RID: 24678 RVA: 0x0018B4E0 File Offset: 0x001896E0
			private NativeMethods.TOOLINFO_T GetMinTOOLINFO(StatusBar.ControlToolTip.Tool tool)
			{
				NativeMethods.TOOLINFO_T toolinfo_T = new NativeMethods.TOOLINFO_T();
				toolinfo_T.cbSize = Marshal.SizeOf(typeof(NativeMethods.TOOLINFO_T));
				toolinfo_T.hwnd = this.parent.Handle;
				if ((int)tool.id < 0)
				{
					this.AssignId(tool);
				}
				StatusBar statusBar = (StatusBar)this.parent;
				if (statusBar != null && statusBar.ToolTipSet)
				{
					toolinfo_T.uId = this.parent.Handle;
				}
				else
				{
					toolinfo_T.uId = tool.id;
				}
				return toolinfo_T;
			}

			// Token: 0x06006067 RID: 24679 RVA: 0x0018B568 File Offset: 0x00189768
			private NativeMethods.TOOLINFO_T GetTOOLINFO(StatusBar.ControlToolTip.Tool tool)
			{
				NativeMethods.TOOLINFO_T minTOOLINFO = this.GetMinTOOLINFO(tool);
				minTOOLINFO.cbSize = Marshal.SizeOf(typeof(NativeMethods.TOOLINFO_T));
				minTOOLINFO.uFlags |= 272;
				Control control = this.parent;
				if (control != null && control.RightToLeft == RightToLeft.Yes)
				{
					minTOOLINFO.uFlags |= 4;
				}
				minTOOLINFO.lpszText = tool.text;
				minTOOLINFO.rect = NativeMethods.RECT.FromXYWH(tool.rect.X, tool.rect.Y, tool.rect.Width, tool.rect.Height);
				return minTOOLINFO;
			}

			// Token: 0x06006068 RID: 24680 RVA: 0x0018B60C File Offset: 0x0018980C
			~ControlToolTip()
			{
				this.DestroyHandle();
			}

			// Token: 0x06006069 RID: 24681 RVA: 0x0018B638 File Offset: 0x00189838
			protected void WndProc(ref Message msg)
			{
				int msg2 = msg.Msg;
				if (msg2 == 7)
				{
					return;
				}
				this.window.DefWndProc(ref msg);
			}

			// Token: 0x0400414E RID: 16718
			private Hashtable tools = new Hashtable();

			// Token: 0x0400414F RID: 16719
			private StatusBar.ControlToolTip.ToolTipNativeWindow window;

			// Token: 0x04004150 RID: 16720
			private Control parent;

			// Token: 0x04004151 RID: 16721
			private int nextId;

			// Token: 0x0200089B RID: 2203
			public class Tool
			{
				// Token: 0x04004402 RID: 17410
				public Rectangle rect = Rectangle.Empty;

				// Token: 0x04004403 RID: 17411
				public string text;

				// Token: 0x04004404 RID: 17412
				internal IntPtr id = new IntPtr(-1);
			}

			// Token: 0x0200089C RID: 2204
			private class ToolTipNativeWindow : NativeWindow
			{
				// Token: 0x060070E9 RID: 28905 RVA: 0x0019CC3C File Offset: 0x0019AE3C
				internal ToolTipNativeWindow(StatusBar.ControlToolTip control)
				{
					this.control = control;
				}

				// Token: 0x060070EA RID: 28906 RVA: 0x0019CC4B File Offset: 0x0019AE4B
				protected override void WndProc(ref Message m)
				{
					if (this.control != null)
					{
						this.control.WndProc(ref m);
					}
				}

				// Token: 0x04004405 RID: 17413
				private StatusBar.ControlToolTip control;
			}
		}
	}
}
