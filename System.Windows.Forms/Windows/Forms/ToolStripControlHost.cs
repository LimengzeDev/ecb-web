using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003A7 RID: 935
	public class ToolStripControlHost : ToolStripItem
	{
		// Token: 0x06003C8B RID: 15499 RVA: 0x0010B110 File Offset: 0x00109310
		public ToolStripControlHost(Control c)
		{
			if (c == null)
			{
				throw new ArgumentNullException("c", "ControlCannotBeNull");
			}
			this.control = c;
			this.SyncControlParent();
			c.Visible = true;
			this.SetBounds(c.Bounds);
			Rectangle bounds = this.Bounds;
			CommonProperties.UpdateSpecifiedBounds(c, bounds.X, bounds.Y, bounds.Width, bounds.Height);
			if (AccessibilityImprovements.Level3)
			{
				c.ToolStripControlHost = this;
			}
			this.OnSubscribeControlEvents(c);
		}

		// Token: 0x06003C8C RID: 15500 RVA: 0x0010B19C File Offset: 0x0010939C
		public ToolStripControlHost(Control c, string name) : this(c)
		{
			base.Name = name;
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06003C8D RID: 15501 RVA: 0x0010B1AC File Offset: 0x001093AC
		// (set) Token: 0x06003C8E RID: 15502 RVA: 0x0010B1B9 File Offset: 0x001093B9
		public override Color BackColor
		{
			get
			{
				return this.Control.BackColor;
			}
			set
			{
				this.Control.BackColor = value;
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06003C8F RID: 15503 RVA: 0x0010B1C7 File Offset: 0x001093C7
		// (set) Token: 0x06003C90 RID: 15504 RVA: 0x0010B1D4 File Offset: 0x001093D4
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripItemImageDescr")]
		[DefaultValue(null)]
		public override Image BackgroundImage
		{
			get
			{
				return this.Control.BackgroundImage;
			}
			set
			{
				this.Control.BackgroundImage = value;
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06003C91 RID: 15505 RVA: 0x0010B1E2 File Offset: 0x001093E2
		// (set) Token: 0x06003C92 RID: 15506 RVA: 0x0010B1EF File Offset: 0x001093EF
		[SRCategory("CatAppearance")]
		[DefaultValue(ImageLayout.Tile)]
		[Localizable(true)]
		[SRDescription("ControlBackgroundImageLayoutDescr")]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return this.Control.BackgroundImageLayout;
			}
			set
			{
				this.Control.BackgroundImageLayout = value;
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06003C93 RID: 15507 RVA: 0x0010B1FD File Offset: 0x001093FD
		public override bool CanSelect
		{
			get
			{
				return this.control != null && (base.DesignMode || this.Control.CanSelect);
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06003C94 RID: 15508 RVA: 0x0010B21E File Offset: 0x0010941E
		// (set) Token: 0x06003C95 RID: 15509 RVA: 0x0010B22B File Offset: 0x0010942B
		[SRCategory("CatFocus")]
		[DefaultValue(true)]
		[SRDescription("ControlCausesValidationDescr")]
		public bool CausesValidation
		{
			get
			{
				return this.Control.CausesValidation;
			}
			set
			{
				this.Control.CausesValidation = value;
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06003C96 RID: 15510 RVA: 0x0010B239 File Offset: 0x00109439
		// (set) Token: 0x06003C97 RID: 15511 RVA: 0x0010B241 File Offset: 0x00109441
		[DefaultValue(ContentAlignment.MiddleCenter)]
		[Browsable(false)]
		public ContentAlignment ControlAlign
		{
			get
			{
				return this.controlAlign;
			}
			set
			{
				if (!WindowsFormsUtils.EnumValidator.IsValidContentAlignment(value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ContentAlignment));
				}
				if (this.controlAlign != value)
				{
					this.controlAlign = value;
					this.OnBoundsChanged();
				}
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06003C98 RID: 15512 RVA: 0x0010B277 File Offset: 0x00109477
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Control Control
		{
			get
			{
				return this.control;
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06003C99 RID: 15513 RVA: 0x0010B27F File Offset: 0x0010947F
		internal AccessibleObject ControlAccessibilityObject
		{
			get
			{
				Control control = this.Control;
				if (control == null)
				{
					return null;
				}
				return control.AccessibilityObject;
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06003C9A RID: 15514 RVA: 0x0010B292 File Offset: 0x00109492
		protected override Size DefaultSize
		{
			get
			{
				if (this.Control != null)
				{
					return this.Control.Size;
				}
				return base.DefaultSize;
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06003C9B RID: 15515 RVA: 0x0010B2AE File Offset: 0x001094AE
		// (set) Token: 0x06003C9C RID: 15516 RVA: 0x0010B2B6 File Offset: 0x001094B6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ToolStripItemDisplayStyle DisplayStyle
		{
			get
			{
				return base.DisplayStyle;
			}
			set
			{
				base.DisplayStyle = value;
			}
		}

		// Token: 0x140002FD RID: 765
		// (add) Token: 0x06003C9D RID: 15517 RVA: 0x0010B2BF File Offset: 0x001094BF
		// (remove) Token: 0x06003C9E RID: 15518 RVA: 0x0010B2D2 File Offset: 0x001094D2
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DisplayStyleChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripItem.EventDisplayStyleChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripItem.EventDisplayStyleChanged, value);
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06003C9F RID: 15519 RVA: 0x0010B2E5 File Offset: 0x001094E5
		// (set) Token: 0x06003CA0 RID: 15520 RVA: 0x0010B2ED File Offset: 0x001094ED
		[DefaultValue(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool DoubleClickEnabled
		{
			get
			{
				return base.DoubleClickEnabled;
			}
			set
			{
				base.DoubleClickEnabled = value;
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06003CA1 RID: 15521 RVA: 0x0010B2F6 File Offset: 0x001094F6
		// (set) Token: 0x06003CA2 RID: 15522 RVA: 0x0010B303 File Offset: 0x00109503
		public override Font Font
		{
			get
			{
				return this.Control.Font;
			}
			set
			{
				this.Control.Font = value;
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06003CA3 RID: 15523 RVA: 0x0010B311 File Offset: 0x00109511
		// (set) Token: 0x06003CA4 RID: 15524 RVA: 0x0010B31E File Offset: 0x0010951E
		public override bool Enabled
		{
			get
			{
				return this.Control.Enabled;
			}
			set
			{
				this.Control.Enabled = value;
			}
		}

		// Token: 0x140002FE RID: 766
		// (add) Token: 0x06003CA5 RID: 15525 RVA: 0x0010B32C File Offset: 0x0010952C
		// (remove) Token: 0x06003CA6 RID: 15526 RVA: 0x0010B33F File Offset: 0x0010953F
		[SRCategory("CatFocus")]
		[SRDescription("ControlOnEnterDescr")]
		public event EventHandler Enter
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventEnter, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventEnter, value);
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x0010B352 File Offset: 0x00109552
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public virtual bool Focused
		{
			get
			{
				return this.Control.Focused;
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06003CA8 RID: 15528 RVA: 0x0010B35F File Offset: 0x0010955F
		// (set) Token: 0x06003CA9 RID: 15529 RVA: 0x0010B36C File Offset: 0x0010956C
		public override Color ForeColor
		{
			get
			{
				return this.Control.ForeColor;
			}
			set
			{
				this.Control.ForeColor = value;
			}
		}

		// Token: 0x140002FF RID: 767
		// (add) Token: 0x06003CAA RID: 15530 RVA: 0x0010B37A File Offset: 0x0010957A
		// (remove) Token: 0x06003CAB RID: 15531 RVA: 0x0010B38D File Offset: 0x0010958D
		[SRCategory("CatFocus")]
		[SRDescription("ToolStripItemOnGotFocusDescr")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler GotFocus
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventGotFocus, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventGotFocus, value);
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06003CAC RID: 15532 RVA: 0x0010B3A0 File Offset: 0x001095A0
		// (set) Token: 0x06003CAD RID: 15533 RVA: 0x0010B3A8 File Offset: 0x001095A8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Image Image
		{
			get
			{
				return base.Image;
			}
			set
			{
				base.Image = value;
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06003CAE RID: 15534 RVA: 0x0010B3B1 File Offset: 0x001095B1
		// (set) Token: 0x06003CAF RID: 15535 RVA: 0x0010B3B9 File Offset: 0x001095B9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ToolStripItemImageScaling ImageScaling
		{
			get
			{
				return base.ImageScaling;
			}
			set
			{
				base.ImageScaling = value;
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06003CB0 RID: 15536 RVA: 0x0010B3C2 File Offset: 0x001095C2
		// (set) Token: 0x06003CB1 RID: 15537 RVA: 0x0010B3CA File Offset: 0x001095CA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Color ImageTransparentColor
		{
			get
			{
				return base.ImageTransparentColor;
			}
			set
			{
				base.ImageTransparentColor = value;
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06003CB2 RID: 15538 RVA: 0x0010B3D3 File Offset: 0x001095D3
		// (set) Token: 0x06003CB3 RID: 15539 RVA: 0x0010B3DB File Offset: 0x001095DB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContentAlignment ImageAlign
		{
			get
			{
				return base.ImageAlign;
			}
			set
			{
				base.ImageAlign = value;
			}
		}

		// Token: 0x14000300 RID: 768
		// (add) Token: 0x06003CB4 RID: 15540 RVA: 0x0010B3E4 File Offset: 0x001095E4
		// (remove) Token: 0x06003CB5 RID: 15541 RVA: 0x0010B3F7 File Offset: 0x001095F7
		[SRCategory("CatFocus")]
		[SRDescription("ControlOnLeaveDescr")]
		public event EventHandler Leave
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventLeave, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventLeave, value);
			}
		}

		// Token: 0x14000301 RID: 769
		// (add) Token: 0x06003CB6 RID: 15542 RVA: 0x0010B40A File Offset: 0x0010960A
		// (remove) Token: 0x06003CB7 RID: 15543 RVA: 0x0010B41D File Offset: 0x0010961D
		[SRCategory("CatFocus")]
		[SRDescription("ToolStripItemOnLostFocusDescr")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler LostFocus
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventLostFocus, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventLostFocus, value);
			}
		}

		// Token: 0x14000302 RID: 770
		// (add) Token: 0x06003CB8 RID: 15544 RVA: 0x0010B430 File Offset: 0x00109630
		// (remove) Token: 0x06003CB9 RID: 15545 RVA: 0x0010B443 File Offset: 0x00109643
		[SRCategory("CatKey")]
		[SRDescription("ControlOnKeyDownDescr")]
		public event KeyEventHandler KeyDown
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventKeyDown, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventKeyDown, value);
			}
		}

		// Token: 0x14000303 RID: 771
		// (add) Token: 0x06003CBA RID: 15546 RVA: 0x0010B456 File Offset: 0x00109656
		// (remove) Token: 0x06003CBB RID: 15547 RVA: 0x0010B469 File Offset: 0x00109669
		[SRCategory("CatKey")]
		[SRDescription("ControlOnKeyPressDescr")]
		public event KeyPressEventHandler KeyPress
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventKeyPress, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventKeyPress, value);
			}
		}

		// Token: 0x14000304 RID: 772
		// (add) Token: 0x06003CBC RID: 15548 RVA: 0x0010B47C File Offset: 0x0010967C
		// (remove) Token: 0x06003CBD RID: 15549 RVA: 0x0010B48F File Offset: 0x0010968F
		[SRCategory("CatKey")]
		[SRDescription("ControlOnKeyUpDescr")]
		public event KeyEventHandler KeyUp
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventKeyUp, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventKeyUp, value);
			}
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06003CBE RID: 15550 RVA: 0x0010B4A2 File Offset: 0x001096A2
		// (set) Token: 0x06003CBF RID: 15551 RVA: 0x0010B4BE File Offset: 0x001096BE
		public override RightToLeft RightToLeft
		{
			get
			{
				if (this.control != null)
				{
					return this.control.RightToLeft;
				}
				return base.RightToLeft;
			}
			set
			{
				if (this.control != null)
				{
					this.control.RightToLeft = value;
				}
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x0010B4D4 File Offset: 0x001096D4
		// (set) Token: 0x06003CC1 RID: 15553 RVA: 0x0010B4DC File Offset: 0x001096DC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool RightToLeftAutoMirrorImage
		{
			get
			{
				return base.RightToLeftAutoMirrorImage;
			}
			set
			{
				base.RightToLeftAutoMirrorImage = value;
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06003CC2 RID: 15554 RVA: 0x0010B4E5 File Offset: 0x001096E5
		public override bool Selected
		{
			get
			{
				return this.Control != null && this.Control.Focused;
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06003CC3 RID: 15555 RVA: 0x0010B4FC File Offset: 0x001096FC
		// (set) Token: 0x06003CC4 RID: 15556 RVA: 0x0010B504 File Offset: 0x00109704
		public override Size Size
		{
			get
			{
				return base.Size;
			}
			set
			{
				Rectangle right = Rectangle.Empty;
				if (this.control != null)
				{
					right = this.control.Bounds;
					right.Size = value;
					CommonProperties.UpdateSpecifiedBounds(this.control, right.X, right.Y, right.Width, right.Height);
				}
				base.Size = value;
				if (this.control != null)
				{
					Rectangle bounds = this.control.Bounds;
					if (bounds != right)
					{
						CommonProperties.UpdateSpecifiedBounds(this.control, bounds.X, bounds.Y, bounds.Width, bounds.Height);
					}
				}
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06003CC5 RID: 15557 RVA: 0x00029A5A File Offset: 0x00027C5A
		// (set) Token: 0x06003CC6 RID: 15558 RVA: 0x0010B5A5 File Offset: 0x001097A5
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				if (value != null)
				{
					this.Control.Site = new ToolStripControlHost.StubSite(this.Control, this);
					return;
				}
				this.Control.Site = null;
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06003CC7 RID: 15559 RVA: 0x0010B5D5 File Offset: 0x001097D5
		// (set) Token: 0x06003CC8 RID: 15560 RVA: 0x0010B5E2 File Offset: 0x001097E2
		[DefaultValue("")]
		public override string Text
		{
			get
			{
				return this.Control.Text;
			}
			set
			{
				this.Control.Text = value;
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06003CC9 RID: 15561 RVA: 0x0010B5F0 File Offset: 0x001097F0
		// (set) Token: 0x06003CCA RID: 15562 RVA: 0x0010B5F8 File Offset: 0x001097F8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ContentAlignment TextAlign
		{
			get
			{
				return base.TextAlign;
			}
			set
			{
				base.TextAlign = value;
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06003CCB RID: 15563 RVA: 0x0010B601 File Offset: 0x00109801
		// (set) Token: 0x06003CCC RID: 15564 RVA: 0x0010B609 File Offset: 0x00109809
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(ToolStripTextDirection.Horizontal)]
		public override ToolStripTextDirection TextDirection
		{
			get
			{
				return base.TextDirection;
			}
			set
			{
				base.TextDirection = value;
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06003CCD RID: 15565 RVA: 0x0010B612 File Offset: 0x00109812
		// (set) Token: 0x06003CCE RID: 15566 RVA: 0x0010B61A File Offset: 0x0010981A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new TextImageRelation TextImageRelation
		{
			get
			{
				return base.TextImageRelation;
			}
			set
			{
				base.TextImageRelation = value;
			}
		}

		// Token: 0x14000305 RID: 773
		// (add) Token: 0x06003CCF RID: 15567 RVA: 0x0010B623 File Offset: 0x00109823
		// (remove) Token: 0x06003CD0 RID: 15568 RVA: 0x0010B636 File Offset: 0x00109836
		[SRCategory("CatFocus")]
		[SRDescription("ControlOnValidatingDescr")]
		public event CancelEventHandler Validating
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventValidating, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventValidating, value);
			}
		}

		// Token: 0x14000306 RID: 774
		// (add) Token: 0x06003CD1 RID: 15569 RVA: 0x0010B649 File Offset: 0x00109849
		// (remove) Token: 0x06003CD2 RID: 15570 RVA: 0x0010B65C File Offset: 0x0010985C
		[SRCategory("CatFocus")]
		[SRDescription("ControlOnValidatedDescr")]
		public event EventHandler Validated
		{
			add
			{
				base.Events.AddHandler(ToolStripControlHost.EventValidated, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripControlHost.EventValidated, value);
			}
		}

		// Token: 0x06003CD3 RID: 15571 RVA: 0x0010B66F File Offset: 0x0010986F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return base.CreateAccessibilityInstance();
			}
			return this.Control.AccessibilityObject;
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x0010B68A File Offset: 0x0010988A
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing && this.Control != null)
			{
				this.OnUnsubscribeControlEvents(this.Control);
				this.Control.Dispose();
				this.control = null;
			}
		}

		// Token: 0x06003CD5 RID: 15573 RVA: 0x0010B6BC File Offset: 0x001098BC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void Focus()
		{
			this.Control.Focus();
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x0010B6CC File Offset: 0x001098CC
		public override Size GetPreferredSize(Size constrainingSize)
		{
			if (this.control != null)
			{
				return this.Control.GetPreferredSize(constrainingSize - this.Padding.Size) + this.Padding.Size;
			}
			return base.GetPreferredSize(constrainingSize);
		}

		// Token: 0x06003CD7 RID: 15575 RVA: 0x0010B71B File Offset: 0x0010991B
		private void HandleClick(object sender, EventArgs e)
		{
			this.OnClick(e);
		}

		// Token: 0x06003CD8 RID: 15576 RVA: 0x0010B724 File Offset: 0x00109924
		private void HandleBackColorChanged(object sender, EventArgs e)
		{
			this.OnBackColorChanged(e);
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x0010B72D File Offset: 0x0010992D
		private void HandleDoubleClick(object sender, EventArgs e)
		{
			this.OnDoubleClick(e);
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x0010B736 File Offset: 0x00109936
		private void HandleDragDrop(object sender, DragEventArgs e)
		{
			this.OnDragDrop(e);
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x0010B73F File Offset: 0x0010993F
		private void HandleDragEnter(object sender, DragEventArgs e)
		{
			this.OnDragEnter(e);
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x0010B748 File Offset: 0x00109948
		private void HandleDragLeave(object sender, EventArgs e)
		{
			this.OnDragLeave(e);
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x0010B751 File Offset: 0x00109951
		private void HandleDragOver(object sender, DragEventArgs e)
		{
			this.OnDragOver(e);
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x0010B75A File Offset: 0x0010995A
		private void HandleEnter(object sender, EventArgs e)
		{
			this.OnEnter(e);
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x0010B763 File Offset: 0x00109963
		private void HandleEnabledChanged(object sender, EventArgs e)
		{
			this.OnEnabledChanged(e);
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x0010B76C File Offset: 0x0010996C
		private void HandleForeColorChanged(object sender, EventArgs e)
		{
			this.OnForeColorChanged(e);
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x0010B775 File Offset: 0x00109975
		private void HandleGiveFeedback(object sender, GiveFeedbackEventArgs e)
		{
			this.OnGiveFeedback(e);
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x0010B77E File Offset: 0x0010997E
		private void HandleGotFocus(object sender, EventArgs e)
		{
			this.OnGotFocus(e);
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x0010B787 File Offset: 0x00109987
		private void HandleLocationChanged(object sender, EventArgs e)
		{
			this.OnLocationChanged(e);
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x0010B790 File Offset: 0x00109990
		private void HandleLostFocus(object sender, EventArgs e)
		{
			this.OnLostFocus(e);
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x0010B799 File Offset: 0x00109999
		private void HandleKeyDown(object sender, KeyEventArgs e)
		{
			this.OnKeyDown(e);
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x0010B7A2 File Offset: 0x001099A2
		private void HandleKeyPress(object sender, KeyPressEventArgs e)
		{
			this.OnKeyPress(e);
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x0010B7AB File Offset: 0x001099AB
		private void HandleKeyUp(object sender, KeyEventArgs e)
		{
			this.OnKeyUp(e);
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x0010B7B4 File Offset: 0x001099B4
		private void HandleLeave(object sender, EventArgs e)
		{
			this.OnLeave(e);
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x0010B7BD File Offset: 0x001099BD
		private void HandleMouseDown(object sender, MouseEventArgs e)
		{
			this.OnMouseDown(e);
			base.RaiseMouseEvent(ToolStripItem.EventMouseDown, e);
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x0010B7D2 File Offset: 0x001099D2
		private void HandleMouseEnter(object sender, EventArgs e)
		{
			this.OnMouseEnter(e);
			base.RaiseEvent(ToolStripItem.EventMouseEnter, e);
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x0010B7E7 File Offset: 0x001099E7
		private void HandleMouseLeave(object sender, EventArgs e)
		{
			this.OnMouseLeave(e);
			base.RaiseEvent(ToolStripItem.EventMouseLeave, e);
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x0010B7FC File Offset: 0x001099FC
		private void HandleMouseHover(object sender, EventArgs e)
		{
			this.OnMouseHover(e);
			base.RaiseEvent(ToolStripItem.EventMouseHover, e);
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x0010B811 File Offset: 0x00109A11
		private void HandleMouseMove(object sender, MouseEventArgs e)
		{
			this.OnMouseMove(e);
			base.RaiseMouseEvent(ToolStripItem.EventMouseMove, e);
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x0010B826 File Offset: 0x00109A26
		private void HandleMouseUp(object sender, MouseEventArgs e)
		{
			this.OnMouseUp(e);
			base.RaiseMouseEvent(ToolStripItem.EventMouseUp, e);
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x0010B83B File Offset: 0x00109A3B
		private void HandlePaint(object sender, PaintEventArgs e)
		{
			this.OnPaint(e);
			base.RaisePaintEvent(ToolStripItem.EventPaint, e);
		}

		// Token: 0x06003CF0 RID: 15600 RVA: 0x0010B850 File Offset: 0x00109A50
		private void HandleQueryAccessibilityHelp(object sender, QueryAccessibilityHelpEventArgs e)
		{
			QueryAccessibilityHelpEventHandler queryAccessibilityHelpEventHandler = (QueryAccessibilityHelpEventHandler)base.Events[ToolStripItem.EventQueryAccessibilityHelp];
			if (queryAccessibilityHelpEventHandler != null)
			{
				queryAccessibilityHelpEventHandler(this, e);
			}
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x0010B87E File Offset: 0x00109A7E
		private void HandleQueryContinueDrag(object sender, QueryContinueDragEventArgs e)
		{
			this.OnQueryContinueDrag(e);
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x0010B887 File Offset: 0x00109A87
		private void HandleRightToLeftChanged(object sender, EventArgs e)
		{
			this.OnRightToLeftChanged(e);
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x0010B890 File Offset: 0x00109A90
		private void HandleResize(object sender, EventArgs e)
		{
			if (this.suspendSyncSizeCount == 0)
			{
				this.OnHostedControlResize(e);
			}
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x0010B8A1 File Offset: 0x00109AA1
		private void HandleTextChanged(object sender, EventArgs e)
		{
			this.OnTextChanged(e);
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x0010B8AC File Offset: 0x00109AAC
		private void HandleControlVisibleChanged(object sender, EventArgs e)
		{
			bool participatesInLayout = ((IArrangedElement)this.Control).ParticipatesInLayout;
			bool participatesInLayout2 = ((IArrangedElement)this).ParticipatesInLayout;
			if (participatesInLayout2 != participatesInLayout)
			{
				base.Visible = this.Control.Visible;
			}
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x0010B8E1 File Offset: 0x00109AE1
		private void HandleValidating(object sender, CancelEventArgs e)
		{
			this.OnValidating(e);
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x0010B8EA File Offset: 0x00109AEA
		private void HandleValidated(object sender, EventArgs e)
		{
			this.OnValidated(e);
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x0010B8F3 File Offset: 0x00109AF3
		internal override void OnAccessibleDescriptionChanged(EventArgs e)
		{
			this.Control.AccessibleDescription = base.AccessibleDescription;
		}

		// Token: 0x06003CF9 RID: 15609 RVA: 0x0010B906 File Offset: 0x00109B06
		internal override void OnAccessibleNameChanged(EventArgs e)
		{
			this.Control.AccessibleName = base.AccessibleName;
		}

		// Token: 0x06003CFA RID: 15610 RVA: 0x0010B919 File Offset: 0x00109B19
		internal override void OnAccessibleDefaultActionDescriptionChanged(EventArgs e)
		{
			this.Control.AccessibleDefaultActionDescription = base.AccessibleDefaultActionDescription;
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x0010B92C File Offset: 0x00109B2C
		internal override void OnAccessibleRoleChanged(EventArgs e)
		{
			this.Control.AccessibleRole = base.AccessibleRole;
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x0010B93F File Offset: 0x00109B3F
		protected virtual void OnEnter(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventEnter, e);
		}

		// Token: 0x06003CFD RID: 15613 RVA: 0x0010B94D File Offset: 0x00109B4D
		protected virtual void OnGotFocus(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventGotFocus, e);
		}

		// Token: 0x06003CFE RID: 15614 RVA: 0x0010B95B File Offset: 0x00109B5B
		protected virtual void OnLeave(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventLeave, e);
		}

		// Token: 0x06003CFF RID: 15615 RVA: 0x0010B969 File Offset: 0x00109B69
		protected virtual void OnLostFocus(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventLostFocus, e);
		}

		// Token: 0x06003D00 RID: 15616 RVA: 0x0010B977 File Offset: 0x00109B77
		protected virtual void OnKeyDown(KeyEventArgs e)
		{
			base.RaiseKeyEvent(ToolStripControlHost.EventKeyDown, e);
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x0010B985 File Offset: 0x00109B85
		protected virtual void OnKeyPress(KeyPressEventArgs e)
		{
			base.RaiseKeyPressEvent(ToolStripControlHost.EventKeyPress, e);
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x0010B993 File Offset: 0x00109B93
		protected virtual void OnKeyUp(KeyEventArgs e)
		{
			base.RaiseKeyEvent(ToolStripControlHost.EventKeyUp, e);
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x0010B9A4 File Offset: 0x00109BA4
		protected override void OnBoundsChanged()
		{
			if (this.control != null)
			{
				this.SuspendSizeSync();
				IArrangedElement arrangedElement = this.control;
				if (arrangedElement == null)
				{
					return;
				}
				Size size = LayoutUtils.DeflateRect(this.Bounds, this.Padding).Size;
				Rectangle rectangle = LayoutUtils.Align(size, this.Bounds, this.ControlAlign);
				arrangedElement.SetBounds(rectangle, BoundsSpecified.None);
				if (rectangle != this.control.Bounds)
				{
					rectangle = LayoutUtils.Align(this.control.Size, this.Bounds, this.ControlAlign);
					arrangedElement.SetBounds(rectangle, BoundsSpecified.None);
				}
				this.ResumeSizeSync();
			}
		}

		// Token: 0x06003D04 RID: 15620 RVA: 0x0000704A File Offset: 0x0000524A
		protected override void OnPaint(PaintEventArgs e)
		{
		}

		// Token: 0x06003D05 RID: 15621 RVA: 0x0000704A File Offset: 0x0000524A
		protected internal override void OnLayout(LayoutEventArgs e)
		{
		}

		// Token: 0x06003D06 RID: 15622 RVA: 0x0010BA40 File Offset: 0x00109C40
		protected override void OnParentChanged(ToolStrip oldParent, ToolStrip newParent)
		{
			if (oldParent != null && base.Owner == null && newParent == null && this.Control != null)
			{
				WindowsFormsUtils.ReadOnlyControlCollection controlCollection = ToolStripControlHost.GetControlCollection(this.Control.ParentInternal as ToolStrip);
				if (controlCollection != null)
				{
					controlCollection.RemoveInternal(this.Control);
				}
			}
			else
			{
				this.SyncControlParent();
			}
			base.OnParentChanged(oldParent, newParent);
		}

		// Token: 0x06003D07 RID: 15623 RVA: 0x0010BA98 File Offset: 0x00109C98
		protected virtual void OnSubscribeControlEvents(Control control)
		{
			if (control != null)
			{
				control.Click += this.HandleClick;
				control.BackColorChanged += this.HandleBackColorChanged;
				control.DoubleClick += this.HandleDoubleClick;
				control.DragDrop += this.HandleDragDrop;
				control.DragEnter += this.HandleDragEnter;
				control.DragLeave += this.HandleDragLeave;
				control.DragOver += this.HandleDragOver;
				control.Enter += this.HandleEnter;
				control.EnabledChanged += this.HandleEnabledChanged;
				control.ForeColorChanged += this.HandleForeColorChanged;
				control.GiveFeedback += this.HandleGiveFeedback;
				control.GotFocus += this.HandleGotFocus;
				control.Leave += this.HandleLeave;
				control.LocationChanged += this.HandleLocationChanged;
				control.LostFocus += this.HandleLostFocus;
				control.KeyDown += this.HandleKeyDown;
				control.KeyPress += this.HandleKeyPress;
				control.KeyUp += this.HandleKeyUp;
				control.MouseDown += this.HandleMouseDown;
				control.MouseEnter += this.HandleMouseEnter;
				control.MouseHover += this.HandleMouseHover;
				control.MouseLeave += this.HandleMouseLeave;
				control.MouseMove += this.HandleMouseMove;
				control.MouseUp += this.HandleMouseUp;
				control.Paint += this.HandlePaint;
				control.QueryAccessibilityHelp += this.HandleQueryAccessibilityHelp;
				control.QueryContinueDrag += this.HandleQueryContinueDrag;
				control.Resize += this.HandleResize;
				control.RightToLeftChanged += this.HandleRightToLeftChanged;
				control.TextChanged += this.HandleTextChanged;
				control.VisibleChanged += this.HandleControlVisibleChanged;
				control.Validating += this.HandleValidating;
				control.Validated += this.HandleValidated;
			}
		}

		// Token: 0x06003D08 RID: 15624 RVA: 0x0010BD00 File Offset: 0x00109F00
		protected virtual void OnUnsubscribeControlEvents(Control control)
		{
			if (control != null)
			{
				control.Click -= this.HandleClick;
				control.BackColorChanged -= this.HandleBackColorChanged;
				control.DoubleClick -= this.HandleDoubleClick;
				control.DragDrop -= this.HandleDragDrop;
				control.DragEnter -= this.HandleDragEnter;
				control.DragLeave -= this.HandleDragLeave;
				control.DragOver -= this.HandleDragOver;
				control.Enter -= this.HandleEnter;
				control.EnabledChanged -= this.HandleEnabledChanged;
				control.ForeColorChanged -= this.HandleForeColorChanged;
				control.GiveFeedback -= this.HandleGiveFeedback;
				control.GotFocus -= this.HandleGotFocus;
				control.Leave -= this.HandleLeave;
				control.LocationChanged -= this.HandleLocationChanged;
				control.LostFocus -= this.HandleLostFocus;
				control.KeyDown -= this.HandleKeyDown;
				control.KeyPress -= this.HandleKeyPress;
				control.KeyUp -= this.HandleKeyUp;
				control.MouseDown -= this.HandleMouseDown;
				control.MouseEnter -= this.HandleMouseEnter;
				control.MouseHover -= this.HandleMouseHover;
				control.MouseLeave -= this.HandleMouseLeave;
				control.MouseMove -= this.HandleMouseMove;
				control.MouseUp -= this.HandleMouseUp;
				control.Paint -= this.HandlePaint;
				control.QueryAccessibilityHelp -= this.HandleQueryAccessibilityHelp;
				control.QueryContinueDrag -= this.HandleQueryContinueDrag;
				control.Resize -= this.HandleResize;
				control.RightToLeftChanged -= this.HandleRightToLeftChanged;
				control.TextChanged -= this.HandleTextChanged;
				control.VisibleChanged -= this.HandleControlVisibleChanged;
				control.Validating -= this.HandleValidating;
				control.Validated -= this.HandleValidated;
			}
		}

		// Token: 0x06003D09 RID: 15625 RVA: 0x0010BF65 File Offset: 0x0010A165
		protected virtual void OnValidating(CancelEventArgs e)
		{
			base.RaiseCancelEvent(ToolStripControlHost.EventValidating, e);
		}

		// Token: 0x06003D0A RID: 15626 RVA: 0x0010BF73 File Offset: 0x0010A173
		protected virtual void OnValidated(EventArgs e)
		{
			base.RaiseEvent(ToolStripControlHost.EventValidated, e);
		}

		// Token: 0x06003D0B RID: 15627 RVA: 0x0010BF84 File Offset: 0x0010A184
		private static WindowsFormsUtils.ReadOnlyControlCollection GetControlCollection(ToolStrip toolStrip)
		{
			return (toolStrip != null) ? ((WindowsFormsUtils.ReadOnlyControlCollection)toolStrip.Controls) : null;
		}

		// Token: 0x06003D0C RID: 15628 RVA: 0x0010BFA4 File Offset: 0x0010A1A4
		private void SyncControlParent()
		{
			WindowsFormsUtils.ReadOnlyControlCollection controlCollection = ToolStripControlHost.GetControlCollection(base.ParentInternal);
			if (controlCollection != null)
			{
				controlCollection.AddInternal(this.Control);
			}
		}

		// Token: 0x06003D0D RID: 15629 RVA: 0x0010BFCC File Offset: 0x0010A1CC
		protected virtual void OnHostedControlResize(EventArgs e)
		{
			this.Size = this.Control.Size;
		}

		// Token: 0x06003D0E RID: 15630 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected internal override bool ProcessCmdKey(ref Message m, Keys keyData)
		{
			return false;
		}

		// Token: 0x06003D0F RID: 15631 RVA: 0x0010BFDF File Offset: 0x0010A1DF
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		[UIPermission(SecurityAction.InheritanceDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (this.control != null)
			{
				return this.control.ProcessMnemonic(charCode);
			}
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x06003D10 RID: 15632 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessDialogKey(Keys keyData)
		{
			return false;
		}

		// Token: 0x06003D11 RID: 15633 RVA: 0x0010C000 File Offset: 0x0010A200
		protected override void SetVisibleCore(bool visible)
		{
			if (this.inSetVisibleCore)
			{
				return;
			}
			this.inSetVisibleCore = true;
			this.Control.SuspendLayout();
			try
			{
				this.Control.Visible = visible;
			}
			finally
			{
				this.Control.ResumeLayout(false);
				base.SetVisibleCore(visible);
				this.inSetVisibleCore = false;
			}
		}

		// Token: 0x06003D12 RID: 15634 RVA: 0x0010C064 File Offset: 0x0010A264
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void ResetBackColor()
		{
			this.Control.ResetBackColor();
		}

		// Token: 0x06003D13 RID: 15635 RVA: 0x0010C071 File Offset: 0x0010A271
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void ResetForeColor()
		{
			this.Control.ResetForeColor();
		}

		// Token: 0x06003D14 RID: 15636 RVA: 0x0010C07E File Offset: 0x0010A27E
		private void SuspendSizeSync()
		{
			this.suspendSyncSizeCount++;
		}

		// Token: 0x06003D15 RID: 15637 RVA: 0x0010C08E File Offset: 0x0010A28E
		private void ResumeSizeSync()
		{
			this.suspendSyncSizeCount--;
		}

		// Token: 0x06003D16 RID: 15638 RVA: 0x0010C09E File Offset: 0x0010A29E
		internal override bool ShouldSerializeBackColor()
		{
			if (this.control != null)
			{
				return this.control.ShouldSerializeBackColor();
			}
			return base.ShouldSerializeBackColor();
		}

		// Token: 0x06003D17 RID: 15639 RVA: 0x0010C0BA File Offset: 0x0010A2BA
		internal override bool ShouldSerializeForeColor()
		{
			if (this.control != null)
			{
				return this.control.ShouldSerializeForeColor();
			}
			return base.ShouldSerializeForeColor();
		}

		// Token: 0x06003D18 RID: 15640 RVA: 0x0010C0D6 File Offset: 0x0010A2D6
		internal override bool ShouldSerializeFont()
		{
			if (this.control != null)
			{
				return this.control.ShouldSerializeFont();
			}
			return base.ShouldSerializeFont();
		}

		// Token: 0x06003D19 RID: 15641 RVA: 0x0010C0F2 File Offset: 0x0010A2F2
		internal override bool ShouldSerializeRightToLeft()
		{
			if (this.control != null)
			{
				return this.control.ShouldSerializeRightToLeft();
			}
			return base.ShouldSerializeRightToLeft();
		}

		// Token: 0x06003D1A RID: 15642 RVA: 0x0010C10E File Offset: 0x0010A30E
		internal override void OnKeyboardToolTipHook(ToolTip toolTip)
		{
			base.OnKeyboardToolTipHook(toolTip);
			KeyboardToolTipStateMachine.Instance.Hook(this.Control, toolTip);
		}

		// Token: 0x06003D1B RID: 15643 RVA: 0x0010C128 File Offset: 0x0010A328
		internal override void OnKeyboardToolTipUnhook(ToolTip toolTip)
		{
			base.OnKeyboardToolTipUnhook(toolTip);
			KeyboardToolTipStateMachine.Instance.Unhook(this.Control, toolTip);
		}

		// Token: 0x040023A7 RID: 9127
		private Control control;

		// Token: 0x040023A8 RID: 9128
		private int suspendSyncSizeCount;

		// Token: 0x040023A9 RID: 9129
		private ContentAlignment controlAlign = ContentAlignment.MiddleCenter;

		// Token: 0x040023AA RID: 9130
		private bool inSetVisibleCore;

		// Token: 0x040023AB RID: 9131
		internal static readonly object EventGotFocus = new object();

		// Token: 0x040023AC RID: 9132
		internal static readonly object EventLostFocus = new object();

		// Token: 0x040023AD RID: 9133
		internal static readonly object EventKeyDown = new object();

		// Token: 0x040023AE RID: 9134
		internal static readonly object EventKeyPress = new object();

		// Token: 0x040023AF RID: 9135
		internal static readonly object EventKeyUp = new object();

		// Token: 0x040023B0 RID: 9136
		internal static readonly object EventEnter = new object();

		// Token: 0x040023B1 RID: 9137
		internal static readonly object EventLeave = new object();

		// Token: 0x040023B2 RID: 9138
		internal static readonly object EventValidated = new object();

		// Token: 0x040023B3 RID: 9139
		internal static readonly object EventValidating = new object();

		// Token: 0x02000732 RID: 1842
		private class StubSite : ISite, IServiceProvider, IDictionaryService
		{
			// Token: 0x06006111 RID: 24849 RVA: 0x0018D8F5 File Offset: 0x0018BAF5
			public StubSite(Component control, Component host)
			{
				this.comp = control;
				this.owner = host;
			}

			// Token: 0x1700172D RID: 5933
			// (get) Token: 0x06006112 RID: 24850 RVA: 0x0018D90B File Offset: 0x0018BB0B
			IComponent ISite.Component
			{
				get
				{
					return this.comp;
				}
			}

			// Token: 0x1700172E RID: 5934
			// (get) Token: 0x06006113 RID: 24851 RVA: 0x0018D913 File Offset: 0x0018BB13
			IContainer ISite.Container
			{
				get
				{
					return this.owner.Site.Container;
				}
			}

			// Token: 0x1700172F RID: 5935
			// (get) Token: 0x06006114 RID: 24852 RVA: 0x0018D925 File Offset: 0x0018BB25
			bool ISite.DesignMode
			{
				get
				{
					return this.owner.Site.DesignMode;
				}
			}

			// Token: 0x17001730 RID: 5936
			// (get) Token: 0x06006115 RID: 24853 RVA: 0x0018D937 File Offset: 0x0018BB37
			// (set) Token: 0x06006116 RID: 24854 RVA: 0x0018D949 File Offset: 0x0018BB49
			string ISite.Name
			{
				get
				{
					return this.owner.Site.Name;
				}
				set
				{
					this.owner.Site.Name = value;
				}
			}

			// Token: 0x06006117 RID: 24855 RVA: 0x0018D95C File Offset: 0x0018BB5C
			object IServiceProvider.GetService(Type service)
			{
				if (service == null)
				{
					throw new ArgumentNullException("service");
				}
				if (service == typeof(IDictionaryService))
				{
					return this;
				}
				if (this.owner.Site != null)
				{
					return this.owner.Site.GetService(service);
				}
				return null;
			}

			// Token: 0x06006118 RID: 24856 RVA: 0x0018D9B4 File Offset: 0x0018BBB4
			object IDictionaryService.GetKey(object value)
			{
				if (this._dictionary != null)
				{
					foreach (object obj in this._dictionary)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						object value2 = dictionaryEntry.Value;
						if (value != null && value.Equals(value2))
						{
							return dictionaryEntry.Key;
						}
					}
				}
				return null;
			}

			// Token: 0x06006119 RID: 24857 RVA: 0x0018DA34 File Offset: 0x0018BC34
			object IDictionaryService.GetValue(object key)
			{
				if (this._dictionary != null)
				{
					return this._dictionary[key];
				}
				return null;
			}

			// Token: 0x0600611A RID: 24858 RVA: 0x0018DA4C File Offset: 0x0018BC4C
			void IDictionaryService.SetValue(object key, object value)
			{
				if (this._dictionary == null)
				{
					this._dictionary = new Hashtable();
				}
				if (value == null)
				{
					this._dictionary.Remove(key);
					return;
				}
				this._dictionary[key] = value;
			}

			// Token: 0x04004171 RID: 16753
			private Hashtable _dictionary;

			// Token: 0x04004172 RID: 16754
			private IComponent comp;

			// Token: 0x04004173 RID: 16755
			private IComponent owner;
		}
	}
}
