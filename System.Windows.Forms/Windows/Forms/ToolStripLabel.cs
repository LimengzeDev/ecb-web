using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Design;

namespace System.Windows.Forms
{
	// Token: 0x020003CF RID: 975
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip)]
	public class ToolStripLabel : ToolStripItem
	{
		// Token: 0x0600408F RID: 16527 RVA: 0x00116931 File Offset: 0x00114B31
		public ToolStripLabel()
		{
		}

		// Token: 0x06004090 RID: 16528 RVA: 0x0011695A File Offset: 0x00114B5A
		public ToolStripLabel(string text) : base(text, null, null)
		{
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x00116986 File Offset: 0x00114B86
		public ToolStripLabel(Image image) : base(null, image, null)
		{
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x001169B2 File Offset: 0x00114BB2
		public ToolStripLabel(string text, Image image) : base(text, image, null)
		{
		}

		// Token: 0x06004093 RID: 16531 RVA: 0x001169DE File Offset: 0x00114BDE
		public ToolStripLabel(string text, Image image, bool isLink) : this(text, image, isLink, null)
		{
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x001169EA File Offset: 0x00114BEA
		public ToolStripLabel(string text, Image image, bool isLink, EventHandler onClick) : this(text, image, isLink, onClick, null)
		{
		}

		// Token: 0x06004095 RID: 16533 RVA: 0x001169F8 File Offset: 0x00114BF8
		public ToolStripLabel(string text, Image image, bool isLink, EventHandler onClick, string name) : base(text, image, onClick, name)
		{
			this.IsLink = isLink;
		}

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x06004096 RID: 16534 RVA: 0x00116A2E File Offset: 0x00114C2E
		public override bool CanSelect
		{
			get
			{
				return this.IsLink || base.DesignMode;
			}
		}

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x06004097 RID: 16535 RVA: 0x00116A40 File Offset: 0x00114C40
		// (set) Token: 0x06004098 RID: 16536 RVA: 0x00116A48 File Offset: 0x00114C48
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("ToolStripLabelIsLinkDescr")]
		public bool IsLink
		{
			get
			{
				return this.isLink;
			}
			set
			{
				if (this.isLink != value)
				{
					this.isLink = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x06004099 RID: 16537 RVA: 0x00116A60 File Offset: 0x00114C60
		// (set) Token: 0x0600409A RID: 16538 RVA: 0x00116A7C File Offset: 0x00114C7C
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripLabelActiveLinkColorDescr")]
		public Color ActiveLinkColor
		{
			get
			{
				if (this.activeLinkColor.IsEmpty)
				{
					return this.IEActiveLinkColor;
				}
				return this.activeLinkColor;
			}
			set
			{
				if (this.activeLinkColor != value)
				{
					this.activeLinkColor = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x0600409B RID: 16539 RVA: 0x000BA601 File Offset: 0x000B8801
		private Color IELinkColor
		{
			get
			{
				return LinkUtilities.IELinkColor;
			}
		}

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x0600409C RID: 16540 RVA: 0x000BA608 File Offset: 0x000B8808
		private Color IEActiveLinkColor
		{
			get
			{
				return LinkUtilities.IEActiveLinkColor;
			}
		}

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x0600409D RID: 16541 RVA: 0x000BA60F File Offset: 0x000B880F
		private Color IEVisitedLinkColor
		{
			get
			{
				return LinkUtilities.IEVisitedLinkColor;
			}
		}

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x0600409E RID: 16542 RVA: 0x00116A99 File Offset: 0x00114C99
		// (set) Token: 0x0600409F RID: 16543 RVA: 0x00116AA4 File Offset: 0x00114CA4
		[DefaultValue(LinkBehavior.SystemDefault)]
		[SRCategory("CatBehavior")]
		[SRDescription("ToolStripLabelLinkBehaviorDescr")]
		public LinkBehavior LinkBehavior
		{
			get
			{
				return this.linkBehavior;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("LinkBehavior", (int)value, typeof(LinkBehavior));
				}
				if (this.linkBehavior != value)
				{
					this.linkBehavior = value;
					this.InvalidateLinkFonts();
					base.Invalidate();
				}
			}
		}

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x060040A0 RID: 16544 RVA: 0x00116AF3 File Offset: 0x00114CF3
		// (set) Token: 0x060040A1 RID: 16545 RVA: 0x00116B0F File Offset: 0x00114D0F
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripLabelLinkColorDescr")]
		public Color LinkColor
		{
			get
			{
				if (this.linkColor.IsEmpty)
				{
					return this.IELinkColor;
				}
				return this.linkColor;
			}
			set
			{
				if (this.linkColor != value)
				{
					this.linkColor = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x060040A2 RID: 16546 RVA: 0x00116B2C File Offset: 0x00114D2C
		// (set) Token: 0x060040A3 RID: 16547 RVA: 0x00116B34 File Offset: 0x00114D34
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripLabelLinkVisitedDescr")]
		public bool LinkVisited
		{
			get
			{
				return this.linkVisited;
			}
			set
			{
				if (this.linkVisited != value)
				{
					this.linkVisited = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x060040A4 RID: 16548 RVA: 0x00116B4C File Offset: 0x00114D4C
		// (set) Token: 0x060040A5 RID: 16549 RVA: 0x00116B68 File Offset: 0x00114D68
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripLabelVisitedLinkColorDescr")]
		public Color VisitedLinkColor
		{
			get
			{
				if (this.visitedLinkColor.IsEmpty)
				{
					return this.IEVisitedLinkColor;
				}
				return this.visitedLinkColor;
			}
			set
			{
				if (this.visitedLinkColor != value)
				{
					this.visitedLinkColor = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x00116B88 File Offset: 0x00114D88
		private void InvalidateLinkFonts()
		{
			if (this.linkFont != null)
			{
				this.linkFont.Dispose();
			}
			if (this.hoverLinkFont != null && this.hoverLinkFont != this.linkFont)
			{
				this.hoverLinkFont.Dispose();
			}
			this.linkFont = null;
			this.hoverLinkFont = null;
		}

		// Token: 0x060040A7 RID: 16551 RVA: 0x00116BD7 File Offset: 0x00114DD7
		protected override void OnFontChanged(EventArgs e)
		{
			this.InvalidateLinkFonts();
			base.OnFontChanged(e);
		}

		// Token: 0x060040A8 RID: 16552 RVA: 0x00116BE8 File Offset: 0x00114DE8
		protected override void OnMouseEnter(EventArgs e)
		{
			if (this.IsLink)
			{
				ToolStrip parent = base.Parent;
				if (parent != null)
				{
					this.lastCursor = parent.Cursor;
					parent.Cursor = Cursors.Hand;
				}
			}
			base.OnMouseEnter(e);
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x00116C28 File Offset: 0x00114E28
		protected override void OnMouseLeave(EventArgs e)
		{
			if (this.IsLink)
			{
				ToolStrip parent = base.Parent;
				if (parent != null)
				{
					parent.Cursor = this.lastCursor;
				}
			}
			base.OnMouseLeave(e);
		}

		// Token: 0x060040AA RID: 16554 RVA: 0x00116C5A File Offset: 0x00114E5A
		private void ResetActiveLinkColor()
		{
			this.ActiveLinkColor = this.IEActiveLinkColor;
		}

		// Token: 0x060040AB RID: 16555 RVA: 0x00116C68 File Offset: 0x00114E68
		private void ResetLinkColor()
		{
			this.LinkColor = this.IELinkColor;
		}

		// Token: 0x060040AC RID: 16556 RVA: 0x00116C76 File Offset: 0x00114E76
		private void ResetVisitedLinkColor()
		{
			this.VisitedLinkColor = this.IEVisitedLinkColor;
		}

		// Token: 0x060040AD RID: 16557 RVA: 0x00116C84 File Offset: 0x00114E84
		[EditorBrowsable(EditorBrowsableState.Never)]
		private bool ShouldSerializeActiveLinkColor()
		{
			return !this.activeLinkColor.IsEmpty;
		}

		// Token: 0x060040AE RID: 16558 RVA: 0x00116C94 File Offset: 0x00114E94
		[EditorBrowsable(EditorBrowsableState.Never)]
		private bool ShouldSerializeLinkColor()
		{
			return !this.linkColor.IsEmpty;
		}

		// Token: 0x060040AF RID: 16559 RVA: 0x00116CA4 File Offset: 0x00114EA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		private bool ShouldSerializeVisitedLinkColor()
		{
			return !this.visitedLinkColor.IsEmpty;
		}

		// Token: 0x060040B0 RID: 16560 RVA: 0x00116CB4 File Offset: 0x00114EB4
		internal override ToolStripItemInternalLayout CreateInternalLayout()
		{
			return new ToolStripLabel.ToolStripLabelLayout(this);
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x00116CBC File Offset: 0x00114EBC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ToolStripLabel.ToolStripLabelAccessibleObject(this);
		}

		// Token: 0x060040B2 RID: 16562 RVA: 0x00116CC4 File Offset: 0x00114EC4
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Owner != null)
			{
				ToolStripRenderer renderer = base.Renderer;
				renderer.DrawLabelBackground(new ToolStripItemRenderEventArgs(e.Graphics, this));
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image)
				{
					renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(e.Graphics, this, base.InternalLayout.ImageRectangle));
				}
				this.PaintText(e.Graphics);
			}
		}

		// Token: 0x060040B3 RID: 16563 RVA: 0x00116D28 File Offset: 0x00114F28
		internal void PaintText(Graphics g)
		{
			ToolStripRenderer renderer = base.Renderer;
			if ((this.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text)
			{
				Font font = this.Font;
				Color textColor = this.ForeColor;
				if (this.IsLink)
				{
					LinkUtilities.EnsureLinkFonts(font, this.LinkBehavior, ref this.linkFont, ref this.hoverLinkFont);
					if (this.Pressed)
					{
						font = this.hoverLinkFont;
						textColor = this.ActiveLinkColor;
					}
					else if (this.Selected)
					{
						font = this.hoverLinkFont;
						textColor = (this.LinkVisited ? this.VisitedLinkColor : this.LinkColor);
					}
					else
					{
						font = this.linkFont;
						textColor = (this.LinkVisited ? this.VisitedLinkColor : this.LinkColor);
					}
				}
				Rectangle textRectangle = base.InternalLayout.TextRectangle;
				renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(g, this, this.Text, textRectangle, textColor, font, base.InternalLayout.TextFormat));
			}
		}

		// Token: 0x060040B4 RID: 16564 RVA: 0x00116E03 File Offset: 0x00115003
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (base.ParentInternal != null)
			{
				if (!this.CanSelect)
				{
					base.ParentInternal.SetFocusUnsafe();
					base.ParentInternal.SelectNextToolStripItem(this, true);
				}
				else
				{
					base.FireEvent(ToolStripItemEventType.Click);
				}
				return true;
			}
			return false;
		}

		// Token: 0x040024CF RID: 9423
		private LinkBehavior linkBehavior;

		// Token: 0x040024D0 RID: 9424
		private bool isLink;

		// Token: 0x040024D1 RID: 9425
		private bool linkVisited;

		// Token: 0x040024D2 RID: 9426
		private Color linkColor = Color.Empty;

		// Token: 0x040024D3 RID: 9427
		private Color activeLinkColor = Color.Empty;

		// Token: 0x040024D4 RID: 9428
		private Color visitedLinkColor = Color.Empty;

		// Token: 0x040024D5 RID: 9429
		private Font hoverLinkFont;

		// Token: 0x040024D6 RID: 9430
		private Font linkFont;

		// Token: 0x040024D7 RID: 9431
		private Cursor lastCursor;

		// Token: 0x0200073B RID: 1851
		[ComVisible(true)]
		internal class ToolStripLabelAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			// Token: 0x0600614D RID: 24909 RVA: 0x0018E83C File Offset: 0x0018CA3C
			public ToolStripLabelAccessibleObject(ToolStripLabel ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x17001742 RID: 5954
			// (get) Token: 0x0600614E RID: 24910 RVA: 0x0018E84C File Offset: 0x0018CA4C
			public override string DefaultAction
			{
				get
				{
					if (this.ownerItem.IsLink)
					{
						return SR.GetString("AccessibleActionClick");
					}
					return string.Empty;
				}
			}

			// Token: 0x0600614F RID: 24911 RVA: 0x0018E86B File Offset: 0x0018CA6B
			public override void DoDefaultAction()
			{
				if (this.ownerItem.IsLink)
				{
					base.DoDefaultAction();
				}
			}

			// Token: 0x06006150 RID: 24912 RVA: 0x0018E880 File Offset: 0x0018CA80
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3)
				{
					if (propertyID == 30003)
					{
						return 50020;
					}
					if (propertyID == 30096)
					{
						return this.State;
					}
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x17001743 RID: 5955
			// (get) Token: 0x06006151 RID: 24913 RVA: 0x0018E8B8 File Offset: 0x0018CAB8
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					if (!this.ownerItem.IsLink)
					{
						return AccessibleRole.StaticText;
					}
					return AccessibleRole.Link;
				}
			}

			// Token: 0x17001744 RID: 5956
			// (get) Token: 0x06006152 RID: 24914 RVA: 0x0018E8E9 File Offset: 0x0018CAE9
			public override AccessibleStates State
			{
				get
				{
					return base.State | AccessibleStates.ReadOnly;
				}
			}

			// Token: 0x04004187 RID: 16775
			private ToolStripLabel ownerItem;
		}

		// Token: 0x0200073C RID: 1852
		private class ToolStripLabelLayout : ToolStripItemInternalLayout
		{
			// Token: 0x06006153 RID: 24915 RVA: 0x0018E8F4 File Offset: 0x0018CAF4
			public ToolStripLabelLayout(ToolStripLabel owner) : base(owner)
			{
				this.owner = owner;
			}

			// Token: 0x06006154 RID: 24916 RVA: 0x0018E904 File Offset: 0x0018CB04
			protected override ToolStripItemInternalLayout.ToolStripItemLayoutOptions CommonLayoutOptions()
			{
				ToolStripItemInternalLayout.ToolStripItemLayoutOptions toolStripItemLayoutOptions = base.CommonLayoutOptions();
				toolStripItemLayoutOptions.borderSize = 0;
				return toolStripItemLayoutOptions;
			}

			// Token: 0x04004188 RID: 16776
			private ToolStripLabel owner;
		}
	}
}
