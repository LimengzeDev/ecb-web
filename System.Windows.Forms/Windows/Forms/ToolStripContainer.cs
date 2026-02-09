using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020003DB RID: 987
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.Windows.Forms.Design.ToolStripContainerDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("ToolStripContainerDesc")]
	public class ToolStripContainer : ContainerControl
	{
		// Token: 0x06004183 RID: 16771 RVA: 0x0011A778 File Offset: 0x00118978
		public ToolStripContainer()
		{
			base.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
			base.SuspendLayout();
			try
			{
				this.topPanel = new ToolStripPanel(this);
				this.bottomPanel = new ToolStripPanel(this);
				this.leftPanel = new ToolStripPanel(this);
				this.rightPanel = new ToolStripPanel(this);
				this.contentPanel = new ToolStripContentPanel();
				this.contentPanel.Dock = DockStyle.Fill;
				this.topPanel.Dock = DockStyle.Top;
				this.bottomPanel.Dock = DockStyle.Bottom;
				this.rightPanel.Dock = DockStyle.Right;
				this.leftPanel.Dock = DockStyle.Left;
				ToolStripContainer.ToolStripContainerTypedControlCollection toolStripContainerTypedControlCollection = this.Controls as ToolStripContainer.ToolStripContainerTypedControlCollection;
				if (toolStripContainerTypedControlCollection != null)
				{
					toolStripContainerTypedControlCollection.AddInternal(this.contentPanel);
					toolStripContainerTypedControlCollection.AddInternal(this.leftPanel);
					toolStripContainerTypedControlCollection.AddInternal(this.rightPanel);
					toolStripContainerTypedControlCollection.AddInternal(this.topPanel);
					toolStripContainerTypedControlCollection.AddInternal(this.bottomPanel);
				}
			}
			finally
			{
				base.ResumeLayout(true);
			}
		}

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06004184 RID: 16772 RVA: 0x000A8A0B File Offset: 0x000A6C0B
		// (set) Token: 0x06004185 RID: 16773 RVA: 0x000E3CCA File Offset: 0x000E1ECA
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

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06004186 RID: 16774 RVA: 0x000F3EF0 File Offset: 0x000F20F0
		// (set) Token: 0x06004187 RID: 16775 RVA: 0x000F3EF8 File Offset: 0x000F20F8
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

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06004188 RID: 16776 RVA: 0x000F3EDF File Offset: 0x000F20DF
		// (set) Token: 0x06004189 RID: 16777 RVA: 0x000F3EE7 File Offset: 0x000F20E7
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

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x0600418A RID: 16778 RVA: 0x00012091 File Offset: 0x00010291
		// (set) Token: 0x0600418B RID: 16779 RVA: 0x00012099 File Offset: 0x00010299
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x14000346 RID: 838
		// (add) Token: 0x0600418C RID: 16780 RVA: 0x00050CCA File Offset: 0x0004EECA
		// (remove) Token: 0x0600418D RID: 16781 RVA: 0x00050CD3 File Offset: 0x0004EED3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x0600418E RID: 16782 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x0600418F RID: 16783 RVA: 0x000120AA File Offset: 0x000102AA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Image BackgroundImage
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

		// Token: 0x14000347 RID: 839
		// (add) Token: 0x06004190 RID: 16784 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06004191 RID: 16785 RVA: 0x0001FE6A File Offset: 0x0001E06A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06004192 RID: 16786 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06004193 RID: 16787 RVA: 0x000120BB File Offset: 0x000102BB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x14000348 RID: 840
		// (add) Token: 0x06004194 RID: 16788 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06004195 RID: 16789 RVA: 0x0001FE73 File Offset: 0x0001E073
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler BackgroundImageLayoutChanged
		{
			add
			{
				base.BackgroundImageLayoutChanged += value;
			}
			remove
			{
				base.BackgroundImageLayoutChanged += value;
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06004196 RID: 16790 RVA: 0x0011A87C File Offset: 0x00118A7C
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripContainerBottomToolStripPanelDescr")]
		[Localizable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ToolStripPanel BottomToolStripPanel
		{
			get
			{
				return this.bottomPanel;
			}
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06004197 RID: 16791 RVA: 0x0011A884 File Offset: 0x00118A84
		// (set) Token: 0x06004198 RID: 16792 RVA: 0x0011A891 File Offset: 0x00118A91
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripContainerBottomToolStripPanelVisibleDescr")]
		[DefaultValue(true)]
		public bool BottomToolStripPanelVisible
		{
			get
			{
				return this.BottomToolStripPanel.Visible;
			}
			set
			{
				this.BottomToolStripPanel.Visible = value;
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06004199 RID: 16793 RVA: 0x0011A89F File Offset: 0x00118A9F
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripContainerContentPanelDescr")]
		[Localizable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ToolStripContentPanel ContentPanel
		{
			get
			{
				return this.contentPanel;
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x0600419A RID: 16794 RVA: 0x000DA4AB File Offset: 0x000D86AB
		// (set) Token: 0x0600419B RID: 16795 RVA: 0x000DA4B3 File Offset: 0x000D86B3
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

		// Token: 0x14000349 RID: 841
		// (add) Token: 0x0600419C RID: 16796 RVA: 0x000DA4BC File Offset: 0x000D86BC
		// (remove) Token: 0x0600419D RID: 16797 RVA: 0x000DA4C5 File Offset: 0x000D86C5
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

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x0600419E RID: 16798 RVA: 0x0010C3B2 File Offset: 0x0010A5B2
		// (set) Token: 0x0600419F RID: 16799 RVA: 0x0010C3BA File Offset: 0x0010A5BA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContextMenuStrip ContextMenuStrip
		{
			get
			{
				return base.ContextMenuStrip;
			}
			set
			{
				base.ContextMenuStrip = value;
			}
		}

		// Token: 0x1400034A RID: 842
		// (add) Token: 0x060041A0 RID: 16800 RVA: 0x0010C3C3 File Offset: 0x0010A5C3
		// (remove) Token: 0x060041A1 RID: 16801 RVA: 0x0010C3CC File Offset: 0x0010A5CC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ContextMenuStripChanged
		{
			add
			{
				base.ContextMenuStripChanged += value;
			}
			remove
			{
				base.ContextMenuStripChanged -= value;
			}
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x060041A2 RID: 16802 RVA: 0x00012113 File Offset: 0x00010313
		// (set) Token: 0x060041A3 RID: 16803 RVA: 0x0001211B File Offset: 0x0001031B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Cursor Cursor
		{
			get
			{
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x1400034B RID: 843
		// (add) Token: 0x060041A4 RID: 16804 RVA: 0x0003E303 File Offset: 0x0003C503
		// (remove) Token: 0x060041A5 RID: 16805 RVA: 0x0003E30C File Offset: 0x0003C50C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler CursorChanged
		{
			add
			{
				base.CursorChanged += value;
			}
			remove
			{
				base.CursorChanged -= value;
			}
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x060041A6 RID: 16806 RVA: 0x0011A8A7 File Offset: 0x00118AA7
		protected override Size DefaultSize
		{
			get
			{
				return new Size(150, 175);
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x060041A7 RID: 16807 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x060041A8 RID: 16808 RVA: 0x0001216A File Offset: 0x0001036A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Color ForeColor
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

		// Token: 0x1400034C RID: 844
		// (add) Token: 0x060041A9 RID: 16809 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x060041AA RID: 16810 RVA: 0x000529BF File Offset: 0x00050BBF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x060041AB RID: 16811 RVA: 0x0011A8B8 File Offset: 0x00118AB8
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripContainerLeftToolStripPanelDescr")]
		[Localizable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ToolStripPanel LeftToolStripPanel
		{
			get
			{
				return this.leftPanel;
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x060041AC RID: 16812 RVA: 0x0011A8C0 File Offset: 0x00118AC0
		// (set) Token: 0x060041AD RID: 16813 RVA: 0x0011A8CD File Offset: 0x00118ACD
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripContainerLeftToolStripPanelVisibleDescr")]
		[DefaultValue(true)]
		public bool LeftToolStripPanelVisible
		{
			get
			{
				return this.LeftToolStripPanel.Visible;
			}
			set
			{
				this.LeftToolStripPanel.Visible = value;
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x060041AE RID: 16814 RVA: 0x0011A8DB File Offset: 0x00118ADB
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripContainerRightToolStripPanelDescr")]
		[Localizable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ToolStripPanel RightToolStripPanel
		{
			get
			{
				return this.rightPanel;
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x060041AF RID: 16815 RVA: 0x0011A8E3 File Offset: 0x00118AE3
		// (set) Token: 0x060041B0 RID: 16816 RVA: 0x0011A8F0 File Offset: 0x00118AF0
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripContainerRightToolStripPanelVisibleDescr")]
		[DefaultValue(true)]
		public bool RightToolStripPanelVisible
		{
			get
			{
				return this.RightToolStripPanel.Visible;
			}
			set
			{
				this.RightToolStripPanel.Visible = value;
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x060041B1 RID: 16817 RVA: 0x0011A8FE File Offset: 0x00118AFE
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripContainerTopToolStripPanelDescr")]
		[Localizable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ToolStripPanel TopToolStripPanel
		{
			get
			{
				return this.topPanel;
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x060041B2 RID: 16818 RVA: 0x0011A906 File Offset: 0x00118B06
		// (set) Token: 0x060041B3 RID: 16819 RVA: 0x0011A913 File Offset: 0x00118B13
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripContainerTopToolStripPanelVisibleDescr")]
		[DefaultValue(true)]
		public bool TopToolStripPanelVisible
		{
			get
			{
				return this.TopToolStripPanel.Visible;
			}
			set
			{
				this.TopToolStripPanel.Visible = value;
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x060041B4 RID: 16820 RVA: 0x000E3F5E File Offset: 0x000E215E
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Control.ControlCollection Controls
		{
			get
			{
				return base.Controls;
			}
		}

		// Token: 0x060041B5 RID: 16821 RVA: 0x0011A921 File Offset: 0x00118B21
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override Control.ControlCollection CreateControlsInstance()
		{
			return new ToolStripContainer.ToolStripContainerTypedControlCollection(this, true);
		}

		// Token: 0x060041B6 RID: 16822 RVA: 0x0011A92C File Offset: 0x00118B2C
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			RightToLeft rightToLeft = this.RightToLeft;
			if (rightToLeft == RightToLeft.Yes)
			{
				this.RightToolStripPanel.Dock = DockStyle.Left;
				this.LeftToolStripPanel.Dock = DockStyle.Right;
				return;
			}
			this.RightToolStripPanel.Dock = DockStyle.Right;
			this.LeftToolStripPanel.Dock = DockStyle.Left;
		}

		// Token: 0x060041B7 RID: 16823 RVA: 0x0011A97C File Offset: 0x00118B7C
		protected override void OnSizeChanged(EventArgs e)
		{
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				control.SuspendLayout();
			}
			base.OnSizeChanged(e);
			foreach (object obj2 in this.Controls)
			{
				Control control2 = (Control)obj2;
				control2.ResumeLayout();
			}
		}

		// Token: 0x060041B8 RID: 16824 RVA: 0x0011AA24 File Offset: 0x00118C24
		internal override void RecreateHandleCore()
		{
			if (base.IsHandleCreated)
			{
				foreach (object obj in this.Controls)
				{
					Control control = (Control)obj;
					control.CreateControl(true);
				}
			}
			base.RecreateHandleCore();
		}

		// Token: 0x060041B9 RID: 16825 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal override bool AllowsKeyboardToolTip()
		{
			return false;
		}

		// Token: 0x04002520 RID: 9504
		private ToolStripPanel topPanel;

		// Token: 0x04002521 RID: 9505
		private ToolStripPanel bottomPanel;

		// Token: 0x04002522 RID: 9506
		private ToolStripPanel leftPanel;

		// Token: 0x04002523 RID: 9507
		private ToolStripPanel rightPanel;

		// Token: 0x04002524 RID: 9508
		private ToolStripContentPanel contentPanel;

		// Token: 0x02000741 RID: 1857
		internal class ToolStripContainerTypedControlCollection : WindowsFormsUtils.ReadOnlyControlCollection
		{
			// Token: 0x06006181 RID: 24961 RVA: 0x0018F4EC File Offset: 0x0018D6EC
			public ToolStripContainerTypedControlCollection(Control c, bool isReadOnly) : base(c, isReadOnly)
			{
				this.owner = (c as ToolStripContainer);
			}

			// Token: 0x06006182 RID: 24962 RVA: 0x0018F524 File Offset: 0x0018D724
			public override void Add(Control value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.IsReadOnly)
				{
					throw new NotSupportedException(SR.GetString("ToolStripContainerUseContentPanel"));
				}
				Type type = value.GetType();
				if (!this.contentPanelType.IsAssignableFrom(type) && !this.panelType.IsAssignableFrom(type))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("TypedControlCollectionShouldBeOfTypes", new object[]
					{
						this.contentPanelType.Name,
						this.panelType.Name
					}), new object[0]), value.GetType().Name);
				}
				base.Add(value);
			}

			// Token: 0x06006183 RID: 24963 RVA: 0x0018F5CE File Offset: 0x0018D7CE
			public override void Remove(Control value)
			{
				if ((value is ToolStripPanel || value is ToolStripContentPanel) && !this.owner.DesignMode && this.IsReadOnly)
				{
					throw new NotSupportedException(SR.GetString("ReadonlyControlsCollection"));
				}
				base.Remove(value);
			}

			// Token: 0x06006184 RID: 24964 RVA: 0x0018F60C File Offset: 0x0018D80C
			internal override void SetChildIndexInternal(Control child, int newIndex)
			{
				if (child is ToolStripPanel || child is ToolStripContentPanel)
				{
					if (this.owner.DesignMode)
					{
						return;
					}
					if (this.IsReadOnly)
					{
						throw new NotSupportedException(SR.GetString("ReadonlyControlsCollection"));
					}
				}
				base.SetChildIndexInternal(child, newIndex);
			}

			// Token: 0x04004199 RID: 16793
			private ToolStripContainer owner;

			// Token: 0x0400419A RID: 16794
			private Type contentPanelType = typeof(ToolStripContentPanel);

			// Token: 0x0400419B RID: 16795
			private Type panelType = typeof(ToolStripPanel);
		}
	}
}
