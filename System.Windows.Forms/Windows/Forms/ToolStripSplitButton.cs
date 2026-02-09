using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Windows.Forms.Design;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003F3 RID: 1011
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
	[DefaultEvent("ButtonClick")]
	public class ToolStripSplitButton : ToolStripDropDownItem
	{
		// Token: 0x0600440A RID: 17418 RVA: 0x00122E10 File Offset: 0x00121010
		public ToolStripSplitButton()
		{
			this.Initialize();
		}

		// Token: 0x0600440B RID: 17419 RVA: 0x00122E3B File Offset: 0x0012103B
		public ToolStripSplitButton(string text) : base(text, null, null)
		{
			this.Initialize();
		}

		// Token: 0x0600440C RID: 17420 RVA: 0x00122E69 File Offset: 0x00121069
		public ToolStripSplitButton(Image image) : base(null, image, null)
		{
			this.Initialize();
		}

		// Token: 0x0600440D RID: 17421 RVA: 0x00122E97 File Offset: 0x00121097
		public ToolStripSplitButton(string text, Image image) : base(text, image, null)
		{
			this.Initialize();
		}

		// Token: 0x0600440E RID: 17422 RVA: 0x00122EC5 File Offset: 0x001210C5
		public ToolStripSplitButton(string text, Image image, EventHandler onClick) : base(text, image, onClick)
		{
			this.Initialize();
		}

		// Token: 0x0600440F RID: 17423 RVA: 0x00122EF3 File Offset: 0x001210F3
		public ToolStripSplitButton(string text, Image image, EventHandler onClick, string name) : base(text, image, onClick, name)
		{
			this.Initialize();
		}

		// Token: 0x06004410 RID: 17424 RVA: 0x00122F23 File Offset: 0x00121123
		public ToolStripSplitButton(string text, Image image, params ToolStripItem[] dropDownItems) : base(text, image, dropDownItems)
		{
			this.Initialize();
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06004411 RID: 17425 RVA: 0x0010A720 File Offset: 0x00108920
		// (set) Token: 0x06004412 RID: 17426 RVA: 0x0010A728 File Offset: 0x00108928
		[DefaultValue(true)]
		public new bool AutoToolTip
		{
			get
			{
				return base.AutoToolTip;
			}
			set
			{
				base.AutoToolTip = value;
			}
		}

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06004413 RID: 17427 RVA: 0x00122F51 File Offset: 0x00121151
		[Browsable(false)]
		public Rectangle ButtonBounds
		{
			get
			{
				return this.SplitButtonButton.Bounds;
			}
		}

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06004414 RID: 17428 RVA: 0x00122F5E File Offset: 0x0012115E
		[Browsable(false)]
		public bool ButtonPressed
		{
			get
			{
				return this.SplitButtonButton.Pressed;
			}
		}

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06004415 RID: 17429 RVA: 0x00122F6B File Offset: 0x0012116B
		[Browsable(false)]
		public bool ButtonSelected
		{
			get
			{
				return this.SplitButtonButton.Selected || this.DropDownButtonPressed;
			}
		}

		// Token: 0x1400037B RID: 891
		// (add) Token: 0x06004416 RID: 17430 RVA: 0x00122F82 File Offset: 0x00121182
		// (remove) Token: 0x06004417 RID: 17431 RVA: 0x00122F95 File Offset: 0x00121195
		[SRCategory("CatAction")]
		[SRDescription("ToolStripSplitButtonOnButtonClickDescr")]
		public event EventHandler ButtonClick
		{
			add
			{
				base.Events.AddHandler(ToolStripSplitButton.EventButtonClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripSplitButton.EventButtonClick, value);
			}
		}

		// Token: 0x1400037C RID: 892
		// (add) Token: 0x06004418 RID: 17432 RVA: 0x00122FA8 File Offset: 0x001211A8
		// (remove) Token: 0x06004419 RID: 17433 RVA: 0x00122FBB File Offset: 0x001211BB
		[SRCategory("CatAction")]
		[SRDescription("ToolStripSplitButtonOnButtonDoubleClickDescr")]
		public event EventHandler ButtonDoubleClick
		{
			add
			{
				base.Events.AddHandler(ToolStripSplitButton.EventButtonDoubleClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripSplitButton.EventButtonDoubleClick, value);
			}
		}

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x0600441A RID: 17434 RVA: 0x0000E244 File Offset: 0x0000C444
		protected override bool DefaultAutoToolTip
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x0600441B RID: 17435 RVA: 0x00122FCE File Offset: 0x001211CE
		// (set) Token: 0x0600441C RID: 17436 RVA: 0x00122FD6 File Offset: 0x001211D6
		[DefaultValue(null)]
		[Browsable(false)]
		public ToolStripItem DefaultItem
		{
			get
			{
				return this.defaultItem;
			}
			set
			{
				if (this.defaultItem != value)
				{
					this.OnDefaultItemChanged(new EventArgs());
					this.defaultItem = value;
				}
			}
		}

		// Token: 0x1400037D RID: 893
		// (add) Token: 0x0600441D RID: 17437 RVA: 0x00122FF3 File Offset: 0x001211F3
		// (remove) Token: 0x0600441E RID: 17438 RVA: 0x00123006 File Offset: 0x00121206
		[SRCategory("CatAction")]
		[SRDescription("ToolStripSplitButtonOnDefaultItemChangedDescr")]
		public event EventHandler DefaultItemChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripSplitButton.EventDefaultItemChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripSplitButton.EventDefaultItemChanged, value);
			}
		}

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x0600441F RID: 17439 RVA: 0x00123019 File Offset: 0x00121219
		protected internal override bool DismissWhenClicked
		{
			get
			{
				return !base.DropDown.Visible;
			}
		}

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06004420 RID: 17440 RVA: 0x00123029 File Offset: 0x00121229
		internal override Rectangle DropDownButtonArea
		{
			get
			{
				return this.DropDownButtonBounds;
			}
		}

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06004421 RID: 17441 RVA: 0x00123031 File Offset: 0x00121231
		[Browsable(false)]
		public Rectangle DropDownButtonBounds
		{
			get
			{
				return this.dropDownButtonBounds;
			}
		}

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06004422 RID: 17442 RVA: 0x00123039 File Offset: 0x00121239
		[Browsable(false)]
		public bool DropDownButtonPressed
		{
			get
			{
				return base.DropDown.Visible;
			}
		}

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06004423 RID: 17443 RVA: 0x00123046 File Offset: 0x00121246
		[Browsable(false)]
		public bool DropDownButtonSelected
		{
			get
			{
				return this.Selected;
			}
		}

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06004424 RID: 17444 RVA: 0x0012304E File Offset: 0x0012124E
		// (set) Token: 0x06004425 RID: 17445 RVA: 0x00123058 File Offset: 0x00121258
		[SRCategory("CatLayout")]
		[SRDescription("ToolStripSplitButtonDropDownButtonWidthDescr")]
		public int DropDownButtonWidth
		{
			get
			{
				return this.dropDownButtonWidth;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("DropDownButtonWidth", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"DropDownButtonWidth",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.dropDownButtonWidth != value)
				{
					this.dropDownButtonWidth = value;
					this.InvalidateSplitButtonLayout();
					base.InvalidateItemLayout(PropertyNames.DropDownButtonWidth, true);
				}
			}
		}

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06004426 RID: 17446 RVA: 0x001230CE File Offset: 0x001212CE
		private int DefaultDropDownButtonWidth
		{
			get
			{
				if (!ToolStripSplitButton.isScalingInitialized)
				{
					if (DpiHelper.IsScalingRequired)
					{
						ToolStripSplitButton.scaledDropDownButtonWidth = DpiHelper.LogicalToDeviceUnitsX(11);
					}
					ToolStripSplitButton.isScalingInitialized = true;
				}
				return ToolStripSplitButton.scaledDropDownButtonWidth;
			}
		}

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06004427 RID: 17447 RVA: 0x001230F8 File Offset: 0x001212F8
		private ToolStripSplitButton.ToolStripSplitButtonButton SplitButtonButton
		{
			get
			{
				if (this.splitButtonButton == null)
				{
					this.splitButtonButton = new ToolStripSplitButton.ToolStripSplitButtonButton(this);
				}
				this.splitButtonButton.Image = this.Image;
				this.splitButtonButton.Text = this.Text;
				this.splitButtonButton.BackColor = this.BackColor;
				this.splitButtonButton.ForeColor = this.ForeColor;
				this.splitButtonButton.Font = this.Font;
				this.splitButtonButton.ImageAlign = base.ImageAlign;
				this.splitButtonButton.TextAlign = this.TextAlign;
				this.splitButtonButton.TextImageRelation = base.TextImageRelation;
				return this.splitButtonButton;
			}
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06004428 RID: 17448 RVA: 0x001231A7 File Offset: 0x001213A7
		internal ToolStripItemInternalLayout SplitButtonButtonLayout
		{
			get
			{
				if (base.InternalLayout != null && this.splitButtonButtonLayout == null)
				{
					this.splitButtonButtonLayout = new ToolStripSplitButton.ToolStripSplitButtonButtonLayout(this);
				}
				return this.splitButtonButtonLayout;
			}
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06004429 RID: 17449 RVA: 0x001231CB File Offset: 0x001213CB
		// (set) Token: 0x0600442A RID: 17450 RVA: 0x001231D3 File Offset: 0x001213D3
		[SRDescription("ToolStripSplitButtonSplitterWidthDescr")]
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal int SplitterWidth
		{
			get
			{
				return this.splitterWidth;
			}
			set
			{
				if (value < 0)
				{
					this.splitterWidth = 0;
				}
				else
				{
					this.splitterWidth = value;
				}
				this.InvalidateSplitButtonLayout();
			}
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x0600442B RID: 17451 RVA: 0x001231EF File Offset: 0x001213EF
		[Browsable(false)]
		public Rectangle SplitterBounds
		{
			get
			{
				return this.splitterBounds;
			}
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x001231F8 File Offset: 0x001213F8
		private void CalculateLayout()
		{
			Rectangle rectangle = new Rectangle(Point.Empty, this.Size);
			Rectangle empty = Rectangle.Empty;
			rectangle = new Rectangle(Point.Empty, new Size(Math.Min(base.Width, this.DropDownButtonWidth), base.Height));
			int width = Math.Max(0, base.Width - rectangle.Width);
			int height = Math.Max(0, base.Height);
			empty = new Rectangle(Point.Empty, new Size(width, height));
			empty.Width -= this.splitterWidth;
			if (this.RightToLeft == RightToLeft.No)
			{
				rectangle.Offset(empty.Right + this.splitterWidth, 0);
				this.splitterBounds = new Rectangle(empty.Right, empty.Top, this.splitterWidth, empty.Height);
			}
			else
			{
				empty.Offset(this.DropDownButtonWidth + this.splitterWidth, 0);
				this.splitterBounds = new Rectangle(rectangle.Right, rectangle.Top, this.splitterWidth, rectangle.Height);
			}
			this.SplitButtonButton.SetBounds(empty);
			this.SetDropDownButtonBounds(rectangle);
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x00123322 File Offset: 0x00121522
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ToolStripSplitButton.ToolStripSplitButtonUiaProvider(this);
			}
			if (AccessibilityImprovements.Level1)
			{
				return new ToolStripSplitButton.ToolStripSplitButtonExAccessibleObject(this);
			}
			return new ToolStripSplitButton.ToolStripSplitButtonAccessibleObject(this);
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x0010E178 File Offset: 0x0010C378
		protected override ToolStripDropDown CreateDefaultDropDown()
		{
			return new ToolStripDropDownMenu(this, true);
		}

		// Token: 0x0600442F RID: 17455 RVA: 0x00123346 File Offset: 0x00121546
		internal override ToolStripItemInternalLayout CreateInternalLayout()
		{
			this.splitButtonButtonLayout = null;
			return new ToolStripItemInternalLayout(this);
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x00123358 File Offset: 0x00121558
		public override Size GetPreferredSize(Size constrainingSize)
		{
			Size preferredSize = this.SplitButtonButtonLayout.GetPreferredSize(constrainingSize);
			preferredSize.Width += this.DropDownButtonWidth + this.SplitterWidth + this.Padding.Horizontal;
			return preferredSize;
		}

		// Token: 0x06004431 RID: 17457 RVA: 0x0012339D File Offset: 0x0012159D
		private void InvalidateSplitButtonLayout()
		{
			this.splitButtonButtonLayout = null;
			this.CalculateLayout();
		}

		// Token: 0x06004432 RID: 17458 RVA: 0x001233AC File Offset: 0x001215AC
		private void Initialize()
		{
			this.dropDownButtonWidth = this.DefaultDropDownButtonWidth;
			base.SupportsSpaceKey = true;
		}

		// Token: 0x06004433 RID: 17459 RVA: 0x001233C1 File Offset: 0x001215C1
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessDialogKey(Keys keyData)
		{
			if (this.Enabled && (keyData == Keys.Return || (base.SupportsSpaceKey && keyData == Keys.Space)))
			{
				this.PerformButtonClick();
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06004434 RID: 17460 RVA: 0x001233EC File Offset: 0x001215EC
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			this.PerformButtonClick();
			return true;
		}

		// Token: 0x06004435 RID: 17461 RVA: 0x001233F8 File Offset: 0x001215F8
		protected virtual void OnButtonClick(EventArgs e)
		{
			if (this.DefaultItem != null)
			{
				this.DefaultItem.FireEvent(ToolStripItemEventType.Click);
			}
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripSplitButton.EventButtonClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06004436 RID: 17462 RVA: 0x0012343C File Offset: 0x0012163C
		public virtual void OnButtonDoubleClick(EventArgs e)
		{
			if (this.DefaultItem != null)
			{
				this.DefaultItem.FireEvent(ToolStripItemEventType.DoubleClick);
			}
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripSplitButton.EventButtonDoubleClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x00123480 File Offset: 0x00121680
		protected virtual void OnDefaultItemChanged(EventArgs e)
		{
			this.InvalidateSplitButtonLayout();
			if (this.CanRaiseEvents)
			{
				EventHandler eventHandler = base.Events[ToolStripSplitButton.EventDefaultItemChanged] as EventHandler;
				if (eventHandler != null)
				{
					eventHandler(this, e);
				}
			}
		}

		// Token: 0x06004438 RID: 17464 RVA: 0x001234BC File Offset: 0x001216BC
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (this.DropDownButtonBounds.Contains(e.Location))
			{
				if (e.Button == MouseButtons.Left && !base.DropDown.Visible)
				{
					this.openMouseId = ((base.ParentInternal == null) ? 0 : base.ParentInternal.GetMouseId());
					base.ShowDropDown(true);
					return;
				}
			}
			else
			{
				this.SplitButtonButton.Push(true);
			}
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x0012352C File Offset: 0x0012172C
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (!this.Enabled)
			{
				return;
			}
			this.SplitButtonButton.Push(false);
			if (this.DropDownButtonBounds.Contains(e.Location) && e.Button == MouseButtons.Left && base.DropDown.Visible)
			{
				byte b = (base.ParentInternal == null) ? 0 : base.ParentInternal.GetMouseId();
				if (b != this.openMouseId)
				{
					this.openMouseId = 0;
					ToolStripManager.ModalMenuFilter.CloseActiveDropDown(base.DropDown, ToolStripDropDownCloseReason.AppClicked);
					base.Select();
				}
			}
			Point pt = new Point(e.X, e.Y);
			if (e.Button == MouseButtons.Left && this.SplitButtonButton.Bounds.Contains(pt))
			{
				bool flag = false;
				if (base.DoubleClickEnabled)
				{
					long ticks = DateTime.Now.Ticks;
					long num = ticks - this.lastClickTime;
					this.lastClickTime = ticks;
					if (num >= 0L && num < ToolStripItem.DoubleClickTicks)
					{
						flag = true;
					}
				}
				if (flag)
				{
					this.OnButtonDoubleClick(new EventArgs());
					this.lastClickTime = 0L;
					return;
				}
				this.OnButtonClick(new EventArgs());
			}
		}

		// Token: 0x0600443A RID: 17466 RVA: 0x0012364D File Offset: 0x0012184D
		protected override void OnMouseLeave(EventArgs e)
		{
			this.openMouseId = 0;
			this.SplitButtonButton.Push(false);
			base.OnMouseLeave(e);
		}

		// Token: 0x0600443B RID: 17467 RVA: 0x00123669 File Offset: 0x00121869
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.InvalidateSplitButtonLayout();
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x00123678 File Offset: 0x00121878
		protected override void OnPaint(PaintEventArgs e)
		{
			ToolStripRenderer renderer = base.Renderer;
			if (renderer != null)
			{
				this.InvalidateSplitButtonLayout();
				Graphics graphics = e.Graphics;
				renderer.DrawSplitButton(new ToolStripItemRenderEventArgs(graphics, this));
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Image) != ToolStripItemDisplayStyle.None)
				{
					renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(graphics, this, this.SplitButtonButtonLayout.ImageRectangle));
				}
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Text) != ToolStripItemDisplayStyle.None)
				{
					renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(graphics, this, this.SplitButtonButton.Text, this.SplitButtonButtonLayout.TextRectangle, this.ForeColor, this.Font, this.SplitButtonButtonLayout.TextFormat));
				}
			}
		}

		// Token: 0x0600443D RID: 17469 RVA: 0x00123712 File Offset: 0x00121912
		public void PerformButtonClick()
		{
			if (this.Enabled && base.Available)
			{
				base.PerformClick();
				this.OnButtonClick(EventArgs.Empty);
			}
		}

		// Token: 0x0600443E RID: 17470 RVA: 0x00123735 File Offset: 0x00121935
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void ResetDropDownButtonWidth()
		{
			this.DropDownButtonWidth = this.DefaultDropDownButtonWidth;
		}

		// Token: 0x0600443F RID: 17471 RVA: 0x00123743 File Offset: 0x00121943
		private void SetDropDownButtonBounds(Rectangle rect)
		{
			this.dropDownButtonBounds = rect;
		}

		// Token: 0x06004440 RID: 17472 RVA: 0x0012374C File Offset: 0x0012194C
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal virtual bool ShouldSerializeDropDownButtonWidth()
		{
			return this.DropDownButtonWidth != this.DefaultDropDownButtonWidth;
		}

		// Token: 0x040025B7 RID: 9655
		private ToolStripItem defaultItem;

		// Token: 0x040025B8 RID: 9656
		private ToolStripSplitButton.ToolStripSplitButtonButton splitButtonButton;

		// Token: 0x040025B9 RID: 9657
		private Rectangle dropDownButtonBounds = Rectangle.Empty;

		// Token: 0x040025BA RID: 9658
		private ToolStripSplitButton.ToolStripSplitButtonButtonLayout splitButtonButtonLayout;

		// Token: 0x040025BB RID: 9659
		private int dropDownButtonWidth;

		// Token: 0x040025BC RID: 9660
		private int splitterWidth = 1;

		// Token: 0x040025BD RID: 9661
		private Rectangle splitterBounds = Rectangle.Empty;

		// Token: 0x040025BE RID: 9662
		private byte openMouseId;

		// Token: 0x040025BF RID: 9663
		private long lastClickTime;

		// Token: 0x040025C0 RID: 9664
		private const int DEFAULT_DROPDOWN_WIDTH = 11;

		// Token: 0x040025C1 RID: 9665
		private static readonly object EventDefaultItemChanged = new object();

		// Token: 0x040025C2 RID: 9666
		private static readonly object EventButtonClick = new object();

		// Token: 0x040025C3 RID: 9667
		private static readonly object EventButtonDoubleClick = new object();

		// Token: 0x040025C4 RID: 9668
		private static readonly object EventDropDownOpened = new object();

		// Token: 0x040025C5 RID: 9669
		private static readonly object EventDropDownClosed = new object();

		// Token: 0x040025C6 RID: 9670
		private static bool isScalingInitialized = false;

		// Token: 0x040025C7 RID: 9671
		private static int scaledDropDownButtonWidth = 11;

		// Token: 0x0200074F RID: 1871
		private class ToolStripSplitButtonButton : ToolStripButton
		{
			// Token: 0x06006207 RID: 25095 RVA: 0x00191E1D File Offset: 0x0019001D
			public ToolStripSplitButtonButton(ToolStripSplitButton owner)
			{
				this.owner = owner;
			}

			// Token: 0x17001767 RID: 5991
			// (get) Token: 0x06006208 RID: 25096 RVA: 0x00191E2C File Offset: 0x0019002C
			// (set) Token: 0x06006209 RID: 25097 RVA: 0x0000704A File Offset: 0x0000524A
			public override bool Enabled
			{
				get
				{
					return this.owner.Enabled;
				}
				set
				{
				}
			}

			// Token: 0x17001768 RID: 5992
			// (get) Token: 0x0600620A RID: 25098 RVA: 0x00191E39 File Offset: 0x00190039
			// (set) Token: 0x0600620B RID: 25099 RVA: 0x0000704A File Offset: 0x0000524A
			public override ToolStripItemDisplayStyle DisplayStyle
			{
				get
				{
					return this.owner.DisplayStyle;
				}
				set
				{
				}
			}

			// Token: 0x17001769 RID: 5993
			// (get) Token: 0x0600620C RID: 25100 RVA: 0x00191E46 File Offset: 0x00190046
			// (set) Token: 0x0600620D RID: 25101 RVA: 0x0000704A File Offset: 0x0000524A
			public override Padding Padding
			{
				get
				{
					return this.owner.Padding;
				}
				set
				{
				}
			}

			// Token: 0x1700176A RID: 5994
			// (get) Token: 0x0600620E RID: 25102 RVA: 0x00191E53 File Offset: 0x00190053
			public override ToolStripTextDirection TextDirection
			{
				get
				{
					return this.owner.TextDirection;
				}
			}

			// Token: 0x1700176B RID: 5995
			// (get) Token: 0x0600620F RID: 25103 RVA: 0x00191E60 File Offset: 0x00190060
			// (set) Token: 0x06006210 RID: 25104 RVA: 0x0000704A File Offset: 0x0000524A
			public override Image Image
			{
				get
				{
					if ((this.owner.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image)
					{
						return this.owner.Image;
					}
					return null;
				}
				set
				{
				}
			}

			// Token: 0x1700176C RID: 5996
			// (get) Token: 0x06006211 RID: 25105 RVA: 0x00191E7F File Offset: 0x0019007F
			public override bool Selected
			{
				get
				{
					if (this.owner != null)
					{
						return this.owner.Selected;
					}
					return base.Selected;
				}
			}

			// Token: 0x1700176D RID: 5997
			// (get) Token: 0x06006212 RID: 25106 RVA: 0x00191E9B File Offset: 0x0019009B
			// (set) Token: 0x06006213 RID: 25107 RVA: 0x0000704A File Offset: 0x0000524A
			public override string Text
			{
				get
				{
					if ((this.owner.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text)
					{
						return this.owner.Text;
					}
					return null;
				}
				set
				{
				}
			}

			// Token: 0x040041AF RID: 16815
			private ToolStripSplitButton owner;
		}

		// Token: 0x02000750 RID: 1872
		private class ToolStripSplitButtonButtonLayout : ToolStripItemInternalLayout
		{
			// Token: 0x06006214 RID: 25108 RVA: 0x00191EBA File Offset: 0x001900BA
			public ToolStripSplitButtonButtonLayout(ToolStripSplitButton owner) : base(owner.SplitButtonButton)
			{
				this.owner = owner;
			}

			// Token: 0x1700176E RID: 5998
			// (get) Token: 0x06006215 RID: 25109 RVA: 0x00191ECF File Offset: 0x001900CF
			protected override ToolStripItem Owner
			{
				get
				{
					return this.owner;
				}
			}

			// Token: 0x1700176F RID: 5999
			// (get) Token: 0x06006216 RID: 25110 RVA: 0x00191ED7 File Offset: 0x001900D7
			protected override ToolStrip ParentInternal
			{
				get
				{
					return this.owner.ParentInternal;
				}
			}

			// Token: 0x17001770 RID: 6000
			// (get) Token: 0x06006217 RID: 25111 RVA: 0x00191EE4 File Offset: 0x001900E4
			public override Rectangle ImageRectangle
			{
				get
				{
					Rectangle imageRectangle = base.ImageRectangle;
					imageRectangle.Offset(this.owner.SplitButtonButton.Bounds.Location);
					return imageRectangle;
				}
			}

			// Token: 0x17001771 RID: 6001
			// (get) Token: 0x06006218 RID: 25112 RVA: 0x00191F18 File Offset: 0x00190118
			public override Rectangle TextRectangle
			{
				get
				{
					Rectangle textRectangle = base.TextRectangle;
					textRectangle.Offset(this.owner.SplitButtonButton.Bounds.Location);
					return textRectangle;
				}
			}

			// Token: 0x040041B0 RID: 16816
			private ToolStripSplitButton owner;
		}

		// Token: 0x02000751 RID: 1873
		public class ToolStripSplitButtonAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			// Token: 0x06006219 RID: 25113 RVA: 0x00191F4C File Offset: 0x0019014C
			public ToolStripSplitButtonAccessibleObject(ToolStripSplitButton item) : base(item)
			{
				this.owner = item;
			}

			// Token: 0x0600621A RID: 25114 RVA: 0x00191F5C File Offset: 0x0019015C
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				this.owner.PerformButtonClick();
			}

			// Token: 0x040041B1 RID: 16817
			private ToolStripSplitButton owner;
		}

		// Token: 0x02000752 RID: 1874
		internal class ToolStripSplitButtonExAccessibleObject : ToolStripSplitButton.ToolStripSplitButtonAccessibleObject
		{
			// Token: 0x0600621B RID: 25115 RVA: 0x00191F69 File Offset: 0x00190169
			public ToolStripSplitButtonExAccessibleObject(ToolStripSplitButton item) : base(item)
			{
				this.ownerItem = item;
			}

			// Token: 0x0600621C RID: 25116 RVA: 0x00191F79 File Offset: 0x00190179
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50000;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x0600621D RID: 25117 RVA: 0x00191F95 File Offset: 0x00190195
			internal override bool IsIAccessibleExSupported()
			{
				return this.ownerItem != null || base.IsIAccessibleExSupported();
			}

			// Token: 0x0600621E RID: 25118 RVA: 0x00191FA7 File Offset: 0x001901A7
			internal override bool IsPatternSupported(int patternId)
			{
				return (patternId == 10005 && this.ownerItem.HasDropDownItems) || base.IsPatternSupported(patternId);
			}

			// Token: 0x0600621F RID: 25119 RVA: 0x0000E247 File Offset: 0x0000C447
			internal override void Expand()
			{
				this.DoDefaultAction();
			}

			// Token: 0x06006220 RID: 25120 RVA: 0x00191FC7 File Offset: 0x001901C7
			internal override void Collapse()
			{
				if (this.ownerItem != null && this.ownerItem.DropDown != null && this.ownerItem.DropDown.Visible)
				{
					this.ownerItem.DropDown.Close();
				}
			}

			// Token: 0x17001772 RID: 6002
			// (get) Token: 0x06006221 RID: 25121 RVA: 0x00192000 File Offset: 0x00190200
			internal override UnsafeNativeMethods.ExpandCollapseState ExpandCollapseState
			{
				get
				{
					if (!this.ownerItem.DropDown.Visible)
					{
						return UnsafeNativeMethods.ExpandCollapseState.Collapsed;
					}
					return UnsafeNativeMethods.ExpandCollapseState.Expanded;
				}
			}

			// Token: 0x06006222 RID: 25122 RVA: 0x00192018 File Offset: 0x00190218
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (direction != UnsafeNativeMethods.NavigateDirection.FirstChild)
				{
					if (direction != UnsafeNativeMethods.NavigateDirection.LastChild)
					{
						return base.FragmentNavigate(direction);
					}
					if (this.DropDownItemsCount <= 0)
					{
						return null;
					}
					return this.ownerItem.DropDown.Items[this.ownerItem.DropDown.Items.Count - 1].AccessibilityObject;
				}
				else
				{
					if (this.DropDownItemsCount <= 0)
					{
						return null;
					}
					return this.ownerItem.DropDown.Items[0].AccessibilityObject;
				}
			}

			// Token: 0x17001773 RID: 6003
			// (get) Token: 0x06006223 RID: 25123 RVA: 0x0019209A File Offset: 0x0019029A
			private int DropDownItemsCount
			{
				get
				{
					if (AccessibilityImprovements.Level3 && this.ExpandCollapseState == UnsafeNativeMethods.ExpandCollapseState.Collapsed)
					{
						return 0;
					}
					return this.ownerItem.DropDownItems.Count;
				}
			}

			// Token: 0x040041B2 RID: 16818
			private ToolStripSplitButton ownerItem;
		}

		// Token: 0x02000753 RID: 1875
		internal class ToolStripSplitButtonUiaProvider : ToolStripDropDownItemAccessibleObject
		{
			// Token: 0x06006224 RID: 25124 RVA: 0x001920BD File Offset: 0x001902BD
			public ToolStripSplitButtonUiaProvider(ToolStripSplitButton owner) : base(owner)
			{
				this._owner = owner;
				this._accessibleObject = new ToolStripSplitButton.ToolStripSplitButtonExAccessibleObject(owner);
			}

			// Token: 0x06006225 RID: 25125 RVA: 0x001920D9 File Offset: 0x001902D9
			public override void DoDefaultAction()
			{
				this._accessibleObject.DoDefaultAction();
			}

			// Token: 0x06006226 RID: 25126 RVA: 0x001920E6 File Offset: 0x001902E6
			internal override object GetPropertyValue(int propertyID)
			{
				return this._accessibleObject.GetPropertyValue(propertyID);
			}

			// Token: 0x06006227 RID: 25127 RVA: 0x0000E244 File Offset: 0x0000C444
			internal override bool IsIAccessibleExSupported()
			{
				return true;
			}

			// Token: 0x06006228 RID: 25128 RVA: 0x001920F4 File Offset: 0x001902F4
			internal override bool IsPatternSupported(int patternId)
			{
				return this._accessibleObject.IsPatternSupported(patternId);
			}

			// Token: 0x06006229 RID: 25129 RVA: 0x0000E247 File Offset: 0x0000C447
			internal override void Expand()
			{
				this.DoDefaultAction();
			}

			// Token: 0x0600622A RID: 25130 RVA: 0x00192102 File Offset: 0x00190302
			internal override void Collapse()
			{
				this._accessibleObject.Collapse();
			}

			// Token: 0x17001774 RID: 6004
			// (get) Token: 0x0600622B RID: 25131 RVA: 0x0019210F File Offset: 0x0019030F
			internal override UnsafeNativeMethods.ExpandCollapseState ExpandCollapseState
			{
				get
				{
					return this._accessibleObject.ExpandCollapseState;
				}
			}

			// Token: 0x0600622C RID: 25132 RVA: 0x0019211C File Offset: 0x0019031C
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				return this._accessibleObject.FragmentNavigate(direction);
			}

			// Token: 0x040041B3 RID: 16819
			private ToolStripSplitButton _owner;

			// Token: 0x040041B4 RID: 16820
			private ToolStripSplitButton.ToolStripSplitButtonExAccessibleObject _accessibleObject;
		}
	}
}
