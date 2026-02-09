using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.Internal;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020002B5 RID: 693
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultEvent("LinkClicked")]
	[ToolboxItem("System.Windows.Forms.Design.AutoSizeToolboxItem,System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionLinkLabel")]
	public class LinkLabel : Label, IButtonControl
	{
		// Token: 0x060027F5 RID: 10229 RVA: 0x000BA4D4 File Offset: 0x000B86D4
		public LinkLabel()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw | ControlStyles.StandardClick | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.ResetLinkArea();
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x060027F6 RID: 10230 RVA: 0x000BA531 File Offset: 0x000B8731
		// (set) Token: 0x060027F7 RID: 10231 RVA: 0x000BA54D File Offset: 0x000B874D
		[SRCategory("CatAppearance")]
		[SRDescription("LinkLabelActiveLinkColorDescr")]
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
					this.InvalidateLink(null);
				}
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x060027F8 RID: 10232 RVA: 0x000BA56B File Offset: 0x000B876B
		// (set) Token: 0x060027F9 RID: 10233 RVA: 0x000BA587 File Offset: 0x000B8787
		[SRCategory("CatAppearance")]
		[SRDescription("LinkLabelDisabledLinkColorDescr")]
		public Color DisabledLinkColor
		{
			get
			{
				if (this.disabledLinkColor.IsEmpty)
				{
					return this.IEDisabledLinkColor;
				}
				return this.disabledLinkColor;
			}
			set
			{
				if (this.disabledLinkColor != value)
				{
					this.disabledLinkColor = value;
					this.InvalidateLink(null);
				}
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x060027FA RID: 10234 RVA: 0x000BA5A5 File Offset: 0x000B87A5
		// (set) Token: 0x060027FB RID: 10235 RVA: 0x000BA5B0 File Offset: 0x000B87B0
		private LinkLabel.Link FocusLink
		{
			get
			{
				return this.focusLink;
			}
			set
			{
				if (this.focusLink != value)
				{
					if (this.focusLink != null)
					{
						this.InvalidateLink(this.focusLink);
					}
					this.focusLink = value;
					if (this.focusLink != null)
					{
						this.InvalidateLink(this.focusLink);
						this.UpdateAccessibilityLink(this.focusLink);
					}
				}
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x060027FC RID: 10236 RVA: 0x000BA601 File Offset: 0x000B8801
		private Color IELinkColor
		{
			get
			{
				return LinkUtilities.IELinkColor;
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x060027FD RID: 10237 RVA: 0x000BA608 File Offset: 0x000B8808
		private Color IEActiveLinkColor
		{
			get
			{
				return LinkUtilities.IEActiveLinkColor;
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x000BA60F File Offset: 0x000B880F
		private Color IEVisitedLinkColor
		{
			get
			{
				return LinkUtilities.IEVisitedLinkColor;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x060027FF RID: 10239 RVA: 0x000BA616 File Offset: 0x000B8816
		private Color IEDisabledLinkColor
		{
			get
			{
				if (LinkLabel.iedisabledLinkColor.IsEmpty)
				{
					LinkLabel.iedisabledLinkColor = ControlPaint.Dark(base.DisabledColor);
				}
				return LinkLabel.iedisabledLinkColor;
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x000BA639 File Offset: 0x000B8839
		private Rectangle ClientRectWithPadding
		{
			get
			{
				return LayoutUtils.DeflateRect(base.ClientRectangle, this.Padding);
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06002801 RID: 10241 RVA: 0x000BA64C File Offset: 0x000B884C
		// (set) Token: 0x06002802 RID: 10242 RVA: 0x000BA654 File Offset: 0x000B8854
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new FlatStyle FlatStyle
		{
			get
			{
				return base.FlatStyle;
			}
			set
			{
				base.FlatStyle = value;
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06002803 RID: 10243 RVA: 0x000BA660 File Offset: 0x000B8860
		// (set) Token: 0x06002804 RID: 10244 RVA: 0x000BA6B4 File Offset: 0x000B88B4
		[Editor("System.Windows.Forms.Design.LinkAreaEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Localizable(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("LinkLabelLinkAreaDescr")]
		public LinkArea LinkArea
		{
			get
			{
				if (this.links.Count == 0)
				{
					return new LinkArea(0, 0);
				}
				return new LinkArea(((LinkLabel.Link)this.links[0]).Start, ((LinkLabel.Link)this.links[0]).Length);
			}
			set
			{
				LinkArea linkArea = this.LinkArea;
				this.links.Clear();
				if (!value.IsEmpty)
				{
					if (value.Start < 0)
					{
						throw new ArgumentOutOfRangeException("LinkArea", value, SR.GetString("LinkLabelAreaStart"));
					}
					if (value.Length < -1)
					{
						throw new ArgumentOutOfRangeException("LinkArea", value, SR.GetString("LinkLabelAreaLength"));
					}
					if (value.Start != 0 || value.Length != 0)
					{
						this.Links.Add(new LinkLabel.Link(this));
						((LinkLabel.Link)this.links[0]).Start = value.Start;
						((LinkLabel.Link)this.links[0]).Length = value.Length;
					}
				}
				this.UpdateSelectability();
				if (!linkArea.Equals(this.LinkArea))
				{
					this.InvalidateTextLayout();
					LayoutTransaction.DoLayout(this.ParentInternal, this, PropertyNames.LinkArea);
					base.AdjustSize();
					base.Invalidate();
				}
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06002805 RID: 10245 RVA: 0x000BA7CA File Offset: 0x000B89CA
		// (set) Token: 0x06002806 RID: 10246 RVA: 0x000BA7D4 File Offset: 0x000B89D4
		[DefaultValue(LinkBehavior.SystemDefault)]
		[SRCategory("CatBehavior")]
		[SRDescription("LinkLabelLinkBehaviorDescr")]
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
				if (value != this.linkBehavior)
				{
					this.linkBehavior = value;
					this.InvalidateLinkFonts();
					this.InvalidateLink(null);
				}
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06002807 RID: 10247 RVA: 0x000BA824 File Offset: 0x000B8A24
		// (set) Token: 0x06002808 RID: 10248 RVA: 0x000BA84D File Offset: 0x000B8A4D
		[SRCategory("CatAppearance")]
		[SRDescription("LinkLabelLinkColorDescr")]
		public Color LinkColor
		{
			get
			{
				if (!this.linkColor.IsEmpty)
				{
					return this.linkColor;
				}
				if (SystemInformation.HighContrast)
				{
					return SystemColors.HotTrack;
				}
				return this.IELinkColor;
			}
			set
			{
				if (this.linkColor != value)
				{
					this.linkColor = value;
					this.InvalidateLink(null);
				}
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06002809 RID: 10249 RVA: 0x000BA86B File Offset: 0x000B8A6B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public LinkLabel.LinkCollection Links
		{
			get
			{
				if (this.linkCollection == null)
				{
					this.linkCollection = new LinkLabel.LinkCollection(this);
				}
				return this.linkCollection;
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x0600280A RID: 10250 RVA: 0x000BA887 File Offset: 0x000B8A87
		// (set) Token: 0x0600280B RID: 10251 RVA: 0x000BA8B0 File Offset: 0x000B8AB0
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("LinkLabelLinkVisitedDescr")]
		public bool LinkVisited
		{
			get
			{
				return this.links.Count != 0 && ((LinkLabel.Link)this.links[0]).Visited;
			}
			set
			{
				if (value != this.LinkVisited)
				{
					if (this.links.Count == 0)
					{
						this.Links.Add(new LinkLabel.Link(this));
					}
					((LinkLabel.Link)this.links[0]).Visited = value;
				}
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool OwnerDraw
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x000BA8FC File Offset: 0x000B8AFC
		// (set) Token: 0x0600280E RID: 10254 RVA: 0x000BA904 File Offset: 0x000B8B04
		protected Cursor OverrideCursor
		{
			get
			{
				return this.overrideCursor;
			}
			set
			{
				if (this.overrideCursor != value)
				{
					this.overrideCursor = value;
					if (base.IsHandleCreated)
					{
						NativeMethods.POINT point = new NativeMethods.POINT();
						NativeMethods.RECT rect = default(NativeMethods.RECT);
						UnsafeNativeMethods.GetCursorPos(point);
						UnsafeNativeMethods.GetWindowRect(new HandleRef(this, base.Handle), ref rect);
						if ((rect.left <= point.x && point.x < rect.right && rect.top <= point.y && point.y < rect.bottom) || UnsafeNativeMethods.GetCapture() == base.Handle)
						{
							base.SendMessage(32, base.Handle, 1);
						}
					}
				}
			}
		}

		// Token: 0x140001D9 RID: 473
		// (add) Token: 0x0600280F RID: 10255 RVA: 0x000BA9B7 File Offset: 0x000B8BB7
		// (remove) Token: 0x06002810 RID: 10256 RVA: 0x000BA9C0 File Offset: 0x000B8BC0
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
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

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x000BA9C9 File Offset: 0x000B8BC9
		// (set) Token: 0x06002812 RID: 10258 RVA: 0x000BA9D1 File Offset: 0x000B8BD1
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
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

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x000BA9DA File Offset: 0x000B8BDA
		// (set) Token: 0x06002814 RID: 10260 RVA: 0x000BA9E2 File Offset: 0x000B8BE2
		[RefreshProperties(RefreshProperties.Repaint)]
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

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x06002816 RID: 10262 RVA: 0x00020582 File Offset: 0x0001E782
		[RefreshProperties(RefreshProperties.Repaint)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06002817 RID: 10263 RVA: 0x000BA9EB File Offset: 0x000B8BEB
		// (set) Token: 0x06002818 RID: 10264 RVA: 0x000BAA14 File Offset: 0x000B8C14
		[SRCategory("CatAppearance")]
		[SRDescription("LinkLabelVisitedLinkColorDescr")]
		public Color VisitedLinkColor
		{
			get
			{
				if (!this.visitedLinkColor.IsEmpty)
				{
					return this.visitedLinkColor;
				}
				if (SystemInformation.HighContrast)
				{
					return LinkUtilities.GetVisitedLinkColor();
				}
				return this.IEVisitedLinkColor;
			}
			set
			{
				if (this.visitedLinkColor != value)
				{
					this.visitedLinkColor = value;
					this.InvalidateLink(null);
				}
			}
		}

		// Token: 0x140001DA RID: 474
		// (add) Token: 0x06002819 RID: 10265 RVA: 0x000BAA32 File Offset: 0x000B8C32
		// (remove) Token: 0x0600281A RID: 10266 RVA: 0x000BAA45 File Offset: 0x000B8C45
		[WinCategory("Action")]
		[SRDescription("LinkLabelLinkClickedDescr")]
		public event LinkLabelLinkClickedEventHandler LinkClicked
		{
			add
			{
				base.Events.AddHandler(LinkLabel.EventLinkClicked, value);
			}
			remove
			{
				base.Events.RemoveHandler(LinkLabel.EventLinkClicked, value);
			}
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x000BAA58 File Offset: 0x000B8C58
		internal static Rectangle CalcTextRenderBounds(Rectangle textRect, Rectangle clientRect, ContentAlignment align)
		{
			int x;
			if ((align & WindowsFormsUtils.AnyRightAlign) != (ContentAlignment)0)
			{
				x = clientRect.Right - textRect.Width;
			}
			else if ((align & WindowsFormsUtils.AnyCenterAlign) != (ContentAlignment)0)
			{
				x = (clientRect.Width - textRect.Width) / 2;
			}
			else
			{
				x = clientRect.X;
			}
			int y;
			if ((align & WindowsFormsUtils.AnyBottomAlign) != (ContentAlignment)0)
			{
				y = clientRect.Bottom - textRect.Height;
			}
			else if ((align & WindowsFormsUtils.AnyMiddleAlign) != (ContentAlignment)0)
			{
				y = (clientRect.Height - textRect.Height) / 2;
			}
			else
			{
				y = clientRect.Y;
			}
			int width;
			if (textRect.Width > clientRect.Width)
			{
				x = clientRect.X;
				width = clientRect.Width;
			}
			else
			{
				width = textRect.Width;
			}
			int height;
			if (textRect.Height > clientRect.Height)
			{
				y = clientRect.Y;
				height = clientRect.Height;
			}
			else
			{
				height = textRect.Height;
			}
			return new Rectangle(x, y, width, height);
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x000BAB42 File Offset: 0x000B8D42
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new LinkLabel.LinkLabelAccessibleObject(this);
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x000BAB4A File Offset: 0x000B8D4A
		protected override void CreateHandle()
		{
			base.CreateHandle();
			this.InvalidateTextLayout();
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x0600281E RID: 10270 RVA: 0x000BAB58 File Offset: 0x000B8D58
		internal override bool CanUseTextRenderer
		{
			get
			{
				StringInfo stringInfo = new StringInfo(this.Text);
				return this.LinkArea.Start == 0 && (this.LinkArea.Length == 0 || this.LinkArea.Length == stringInfo.LengthInTextElements);
			}
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x000BABAB File Offset: 0x000B8DAB
		internal override bool UseGDIMeasuring()
		{
			return !this.UseCompatibleTextRendering;
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x000BABB8 File Offset: 0x000B8DB8
		private static int ConvertToCharIndex(int index, string text)
		{
			if (index <= 0)
			{
				return 0;
			}
			if (string.IsNullOrEmpty(text))
			{
				return index;
			}
			StringInfo stringInfo = new StringInfo(text);
			int lengthInTextElements = stringInfo.LengthInTextElements;
			if (index > lengthInTextElements)
			{
				return index - lengthInTextElements + text.Length;
			}
			string text2 = stringInfo.SubstringByTextElements(0, index);
			return text2.Length;
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x000BAC04 File Offset: 0x000B8E04
		private void EnsureRun(Graphics g)
		{
			if (this.textLayoutValid)
			{
				return;
			}
			if (this.textRegion != null)
			{
				this.textRegion.Dispose();
				this.textRegion = null;
			}
			if (this.Text.Length == 0)
			{
				this.Links.Clear();
				this.Links.Add(new LinkLabel.Link(0, -1));
				this.textLayoutValid = true;
				return;
			}
			StringFormat stringFormat = this.CreateStringFormat();
			string text = this.Text;
			try
			{
				Font font = new Font(this.Font, this.Font.Style | FontStyle.Underline);
				Graphics graphics = null;
				try
				{
					if (g == null)
					{
						graphics = (g = base.CreateGraphicsInternal());
					}
					if (this.UseCompatibleTextRendering)
					{
						Region[] array = g.MeasureCharacterRanges(text, font, this.ClientRectWithPadding, stringFormat);
						int num = 0;
						for (int i = 0; i < this.Links.Count; i++)
						{
							LinkLabel.Link link = this.Links[i];
							int num2 = LinkLabel.ConvertToCharIndex(link.Start, text);
							int num3 = LinkLabel.ConvertToCharIndex(link.Start + link.Length, text);
							if (this.LinkInText(num2, num3 - num2))
							{
								this.Links[i].VisualRegion = array[num];
								num++;
							}
						}
						this.textRegion = array[array.Length - 1];
					}
					else
					{
						Rectangle clientRectWithPadding = this.ClientRectWithPadding;
						Size size = new Size(clientRectWithPadding.Width, clientRectWithPadding.Height);
						TextFormatFlags textFormatFlags = this.CreateTextFormatFlags(size);
						Size size2 = TextRenderer.MeasureText(text, font, size, textFormatFlags);
						int iLeftMargin;
						int iRightMargin;
						using (WindowsGraphics windowsGraphics = WindowsGraphics.FromGraphics(g))
						{
							if ((textFormatFlags & TextFormatFlags.NoPadding) == TextFormatFlags.NoPadding)
							{
								windowsGraphics.TextPadding = TextPaddingOptions.NoPadding;
							}
							else if ((textFormatFlags & TextFormatFlags.LeftAndRightPadding) == TextFormatFlags.LeftAndRightPadding)
							{
								windowsGraphics.TextPadding = TextPaddingOptions.LeftAndRightPadding;
							}
							using (WindowsFont windowsFont = WindowsGraphicsCacheManager.GetWindowsFont(this.Font))
							{
								IntNativeMethods.DRAWTEXTPARAMS textMargins = windowsGraphics.GetTextMargins(windowsFont);
								iLeftMargin = textMargins.iLeftMargin;
								iRightMargin = textMargins.iRightMargin;
							}
						}
						Rectangle rectangle = new Rectangle(clientRectWithPadding.X + iLeftMargin, clientRectWithPadding.Y, size2.Width - iRightMargin - iLeftMargin, size2.Height);
						rectangle = LinkLabel.CalcTextRenderBounds(rectangle, clientRectWithPadding, base.RtlTranslateContent(this.TextAlign));
						Region visualRegion = new Region(rectangle);
						if (this.links != null && this.links.Count == 1)
						{
							this.Links[0].VisualRegion = visualRegion;
						}
						this.textRegion = visualRegion;
					}
				}
				finally
				{
					font.Dispose();
					font = null;
					if (graphics != null)
					{
						graphics.Dispose();
						graphics = null;
					}
				}
				this.textLayoutValid = true;
			}
			finally
			{
				stringFormat.Dispose();
			}
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x000BAF08 File Offset: 0x000B9108
		internal override StringFormat CreateStringFormat()
		{
			StringFormat stringFormat = base.CreateStringFormat();
			if (string.IsNullOrEmpty(this.Text))
			{
				return stringFormat;
			}
			CharacterRange[] measurableCharacterRanges = this.AdjustCharacterRangesForSurrogateChars();
			stringFormat.SetMeasurableCharacterRanges(measurableCharacterRanges);
			return stringFormat;
		}

		// Token: 0x06002823 RID: 10275 RVA: 0x000BAF3C File Offset: 0x000B913C
		private CharacterRange[] AdjustCharacterRangesForSurrogateChars()
		{
			string text = this.Text;
			if (string.IsNullOrEmpty(text))
			{
				return new CharacterRange[0];
			}
			StringInfo stringInfo = new StringInfo(text);
			int lengthInTextElements = stringInfo.LengthInTextElements;
			ArrayList arrayList = new ArrayList(this.Links.Count);
			foreach (object obj in this.Links)
			{
				LinkLabel.Link link = (LinkLabel.Link)obj;
				int num = LinkLabel.ConvertToCharIndex(link.Start, text);
				int num2 = LinkLabel.ConvertToCharIndex(link.Start + link.Length, text);
				if (this.LinkInText(num, num2 - num))
				{
					int num3 = Math.Min(link.Length, lengthInTextElements - link.Start);
					arrayList.Add(new CharacterRange(num, LinkLabel.ConvertToCharIndex(link.Start + num3, text) - num));
				}
			}
			CharacterRange[] array = new CharacterRange[arrayList.Count + 1];
			arrayList.CopyTo(array, 0);
			array[array.Length - 1] = new CharacterRange(0, text.Length);
			return array;
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x000BB078 File Offset: 0x000B9278
		private bool IsOneLink()
		{
			if (this.links == null || this.links.Count != 1 || this.Text == null)
			{
				return false;
			}
			StringInfo stringInfo = new StringInfo(this.Text);
			return this.LinkArea.Start == 0 && this.LinkArea.Length == stringInfo.LengthInTextElements;
		}

		// Token: 0x06002825 RID: 10277 RVA: 0x000BB0DC File Offset: 0x000B92DC
		protected LinkLabel.Link PointInLink(int x, int y)
		{
			Graphics graphics = base.CreateGraphicsInternal();
			LinkLabel.Link result = null;
			try
			{
				this.EnsureRun(graphics);
				foreach (object obj in this.links)
				{
					LinkLabel.Link link = (LinkLabel.Link)obj;
					if (link.VisualRegion != null && link.VisualRegion.IsVisible(x, y, graphics))
					{
						result = link;
						break;
					}
				}
			}
			finally
			{
				graphics.Dispose();
				graphics = null;
			}
			return result;
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x000BB174 File Offset: 0x000B9374
		private void InvalidateLink(LinkLabel.Link link)
		{
			if (base.IsHandleCreated)
			{
				if (link == null || link.VisualRegion == null || this.IsOneLink())
				{
					base.Invalidate();
					return;
				}
				base.Invalidate(link.VisualRegion);
			}
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x000BB1A4 File Offset: 0x000B93A4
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

		// Token: 0x06002828 RID: 10280 RVA: 0x000BB1F3 File Offset: 0x000B93F3
		private void InvalidateTextLayout()
		{
			this.textLayoutValid = false;
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x000BB1FC File Offset: 0x000B93FC
		private bool LinkInText(int start, int length)
		{
			return 0 <= start && start < this.Text.Length && 0 < length;
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x0600282A RID: 10282 RVA: 0x000BB216 File Offset: 0x000B9416
		// (set) Token: 0x0600282B RID: 10283 RVA: 0x000BB21E File Offset: 0x000B941E
		DialogResult IButtonControl.DialogResult
		{
			get
			{
				return this.dialogResult;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 7))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DialogResult));
				}
				this.dialogResult = value;
			}
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x0000704A File Offset: 0x0000524A
		void IButtonControl.NotifyDefault(bool value)
		{
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x000BB250 File Offset: 0x000B9450
		protected override void OnGotFocus(EventArgs e)
		{
			if (!this.processingOnGotFocus)
			{
				base.OnGotFocus(e);
				this.processingOnGotFocus = true;
			}
			try
			{
				LinkLabel.Link link = this.FocusLink;
				if (link == null)
				{
					IntSecurity.ModifyFocus.Assert();
					this.Select(true, true);
				}
				else
				{
					this.InvalidateLink(link);
					this.UpdateAccessibilityLink(link);
				}
			}
			finally
			{
				if (this.processingOnGotFocus)
				{
					this.processingOnGotFocus = false;
				}
			}
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x000BB2C4 File Offset: 0x000B94C4
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			if (this.FocusLink != null)
			{
				this.InvalidateLink(this.FocusLink);
			}
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x000BB2E1 File Offset: 0x000B94E1
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.KeyCode == Keys.Return && this.FocusLink != null && this.FocusLink.Enabled)
			{
				this.OnLinkClicked(new LinkLabelLinkClickedEventArgs(this.FocusLink));
			}
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x000BB31C File Offset: 0x000B951C
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			if (!base.Enabled)
			{
				return;
			}
			foreach (object obj in this.links)
			{
				LinkLabel.Link link = (LinkLabel.Link)obj;
				if ((link.State & LinkState.Hover) == LinkState.Hover || (link.State & LinkState.Active) == LinkState.Active)
				{
					bool flag = (link.State & LinkState.Active) == LinkState.Active;
					link.State &= (LinkState)(-4);
					if (flag || this.hoverLinkFont != this.linkFont)
					{
						this.InvalidateLink(link);
					}
					this.OverrideCursor = null;
				}
			}
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x000BB3D0 File Offset: 0x000B95D0
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (!base.Enabled || e.Clicks > 1)
			{
				this.receivedDoubleClick = true;
				return;
			}
			for (int i = 0; i < this.links.Count; i++)
			{
				if ((((LinkLabel.Link)this.links[i]).State & LinkState.Hover) == LinkState.Hover)
				{
					((LinkLabel.Link)this.links[i]).State |= LinkState.Active;
					this.FocusInternal();
					if (((LinkLabel.Link)this.links[i]).Enabled)
					{
						this.FocusLink = (LinkLabel.Link)this.links[i];
						this.InvalidateLink(this.FocusLink);
					}
					base.CaptureInternal = true;
					return;
				}
			}
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000BB49C File Offset: 0x000B969C
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (base.Disposing || base.IsDisposed)
			{
				return;
			}
			if (!base.Enabled || e.Clicks > 1 || this.receivedDoubleClick)
			{
				this.receivedDoubleClick = false;
				return;
			}
			for (int i = 0; i < this.links.Count; i++)
			{
				if ((((LinkLabel.Link)this.links[i]).State & LinkState.Active) == LinkState.Active)
				{
					((LinkLabel.Link)this.links[i]).State &= (LinkState)(-3);
					this.InvalidateLink((LinkLabel.Link)this.links[i]);
					base.CaptureInternal = false;
					LinkLabel.Link link = this.PointInLink(e.X, e.Y);
					if (link != null && link == this.FocusLink && link.Enabled)
					{
						this.OnLinkClicked(new LinkLabelLinkClickedEventArgs(link, e.Button));
					}
				}
			}
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x000BB590 File Offset: 0x000B9790
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (!base.Enabled)
			{
				return;
			}
			LinkLabel.Link link = null;
			foreach (object obj in this.links)
			{
				LinkLabel.Link link2 = (LinkLabel.Link)obj;
				if ((link2.State & LinkState.Hover) == LinkState.Hover)
				{
					link = link2;
					break;
				}
			}
			LinkLabel.Link link3 = this.PointInLink(e.X, e.Y);
			if (link3 != link)
			{
				if (link != null)
				{
					link.State &= (LinkState)(-2);
				}
				if (link3 != null)
				{
					link3.State |= LinkState.Hover;
					if (link3.Enabled)
					{
						this.OverrideCursor = Cursors.Hand;
					}
				}
				else
				{
					this.OverrideCursor = null;
				}
				if (this.hoverLinkFont != this.linkFont)
				{
					if (link != null)
					{
						this.InvalidateLink(link);
					}
					if (link3 != null)
					{
						this.InvalidateLink(link3);
					}
				}
			}
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x000BB680 File Offset: 0x000B9880
		protected virtual void OnLinkClicked(LinkLabelLinkClickedEventArgs e)
		{
			LinkLabelLinkClickedEventHandler linkLabelLinkClickedEventHandler = (LinkLabelLinkClickedEventHandler)base.Events[LinkLabel.EventLinkClicked];
			if (linkLabelLinkClickedEventHandler != null)
			{
				linkLabelLinkClickedEventHandler(this, e);
			}
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x000BB6AE File Offset: 0x000B98AE
		protected override void OnPaddingChanged(EventArgs e)
		{
			base.OnPaddingChanged(e);
			this.InvalidateTextLayout();
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x000BB6C0 File Offset: 0x000B98C0
		protected override void OnPaint(PaintEventArgs e)
		{
			RectangleF rectangleF = RectangleF.Empty;
			base.Animate();
			ImageAnimator.UpdateFrames(base.Image);
			this.EnsureRun(e.Graphics);
			if (this.Text.Length == 0)
			{
				this.PaintLinkBackground(e.Graphics);
			}
			else
			{
				if (base.AutoEllipsis)
				{
					Rectangle clientRectWithPadding = this.ClientRectWithPadding;
					Size preferredSize = this.GetPreferredSize(new Size(clientRectWithPadding.Width, clientRectWithPadding.Height));
					this.showToolTip = (clientRectWithPadding.Width < preferredSize.Width || clientRectWithPadding.Height < preferredSize.Height);
				}
				else
				{
					this.showToolTip = false;
				}
				if (base.Enabled)
				{
					bool flag = !base.GetStyle(ControlStyles.OptimizedDoubleBuffer);
					SolidBrush solidBrush = new SolidBrush(this.ForeColor);
					SolidBrush solidBrush2 = new SolidBrush(this.LinkColor);
					try
					{
						if (!flag)
						{
							this.PaintLinkBackground(e.Graphics);
						}
						LinkUtilities.EnsureLinkFonts(this.Font, this.LinkBehavior, ref this.linkFont, ref this.hoverLinkFont);
						Region clip = e.Graphics.Clip;
						try
						{
							if (this.IsOneLink())
							{
								e.Graphics.Clip = clip;
								RectangleF[] regionScans = ((LinkLabel.Link)this.links[0]).VisualRegion.GetRegionScans(e.Graphics.Transform);
								if (regionScans == null || regionScans.Length == 0)
								{
									goto IL_2B6;
								}
								if (this.UseCompatibleTextRendering)
								{
									rectangleF = new RectangleF(regionScans[0].Location, SizeF.Empty);
									foreach (RectangleF b in regionScans)
									{
										rectangleF = RectangleF.Union(rectangleF, b);
									}
								}
								else
								{
									rectangleF = this.ClientRectWithPadding;
									Size size = rectangleF.Size.ToSize();
									Size textSize = base.MeasureTextCache.GetTextSize(this.Text, this.Font, size, this.CreateTextFormatFlags(size));
									rectangleF.Width = (float)textSize.Width;
									if ((float)textSize.Height < rectangleF.Height)
									{
										rectangleF.Height = (float)textSize.Height;
									}
									rectangleF = LinkLabel.CalcTextRenderBounds(Rectangle.Round(rectangleF), this.ClientRectWithPadding, base.RtlTranslateContent(this.TextAlign));
								}
								using (Region region = new Region(rectangleF))
								{
									e.Graphics.ExcludeClip(region);
									goto IL_2B6;
								}
							}
							foreach (object obj in this.links)
							{
								LinkLabel.Link link = (LinkLabel.Link)obj;
								if (link.VisualRegion != null)
								{
									e.Graphics.ExcludeClip(link.VisualRegion);
								}
							}
							IL_2B6:
							if (!this.IsOneLink())
							{
								this.PaintLink(e.Graphics, null, solidBrush, solidBrush2, flag, rectangleF);
							}
							foreach (object obj2 in this.links)
							{
								LinkLabel.Link link2 = (LinkLabel.Link)obj2;
								this.PaintLink(e.Graphics, link2, solidBrush, solidBrush2, flag, rectangleF);
							}
							if (flag)
							{
								e.Graphics.Clip = clip;
								e.Graphics.ExcludeClip(this.textRegion);
								this.PaintLinkBackground(e.Graphics);
							}
							goto IL_456;
						}
						finally
						{
							e.Graphics.Clip = clip;
						}
					}
					finally
					{
						solidBrush.Dispose();
						solidBrush2.Dispose();
					}
				}
				Region clip2 = e.Graphics.Clip;
				try
				{
					this.PaintLinkBackground(e.Graphics);
					e.Graphics.IntersectClip(this.textRegion);
					if (this.UseCompatibleTextRendering)
					{
						StringFormat format = this.CreateStringFormat();
						ControlPaint.DrawStringDisabled(e.Graphics, this.Text, this.Font, base.DisabledColor, this.ClientRectWithPadding, format);
					}
					else
					{
						IntPtr hdc = e.Graphics.GetHdc();
						Color nearestColor;
						try
						{
							using (WindowsGraphics windowsGraphics = WindowsGraphics.FromHdc(hdc))
							{
								nearestColor = windowsGraphics.GetNearestColor(base.DisabledColor);
							}
						}
						finally
						{
							e.Graphics.ReleaseHdc();
						}
						Rectangle clientRectWithPadding2 = this.ClientRectWithPadding;
						ControlPaint.DrawStringDisabled(e.Graphics, this.Text, this.Font, nearestColor, clientRectWithPadding2, this.CreateTextFormatFlags(clientRectWithPadding2.Size));
					}
				}
				finally
				{
					e.Graphics.Clip = clip2;
				}
			}
			IL_456:
			base.RaisePaintEvent(this, e);
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x000BBBF0 File Offset: 0x000B9DF0
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			Image image = base.Image;
			if (image != null)
			{
				Region clip = e.Graphics.Clip;
				Rectangle rect = base.CalcImageRenderBounds(image, base.ClientRectangle, base.RtlTranslateAlignment(base.ImageAlign));
				e.Graphics.ExcludeClip(rect);
				try
				{
					base.OnPaintBackground(e);
				}
				finally
				{
					e.Graphics.Clip = clip;
				}
				e.Graphics.IntersectClip(rect);
				try
				{
					base.OnPaintBackground(e);
					base.DrawImage(e.Graphics, image, base.ClientRectangle, base.RtlTranslateAlignment(base.ImageAlign));
					return;
				}
				finally
				{
					e.Graphics.Clip = clip;
				}
			}
			base.OnPaintBackground(e);
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x000BBCB8 File Offset: 0x000B9EB8
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.InvalidateTextLayout();
			this.InvalidateLinkFonts();
			base.Invalidate();
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x000BBCD3 File Offset: 0x000B9ED3
		protected override void OnAutoSizeChanged(EventArgs e)
		{
			base.OnAutoSizeChanged(e);
			this.InvalidateTextLayout();
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x000BBCE2 File Offset: 0x000B9EE2
		internal override void OnAutoEllipsisChanged()
		{
			base.OnAutoEllipsisChanged();
			this.InvalidateTextLayout();
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x000BBCF0 File Offset: 0x000B9EF0
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			if (!base.Enabled)
			{
				for (int i = 0; i < this.links.Count; i++)
				{
					((LinkLabel.Link)this.links[i]).State &= (LinkState)(-4);
				}
				this.OverrideCursor = null;
			}
			this.InvalidateTextLayout();
			base.Invalidate();
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x000BBD54 File Offset: 0x000B9F54
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			this.InvalidateTextLayout();
			this.UpdateSelectability();
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x000BBD69 File Offset: 0x000B9F69
		protected override void OnTextAlignChanged(EventArgs e)
		{
			base.OnTextAlignChanged(e);
			this.InvalidateTextLayout();
			this.UpdateSelectability();
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x000BBD80 File Offset: 0x000B9F80
		private void PaintLink(Graphics g, LinkLabel.Link link, SolidBrush foreBrush, SolidBrush linkBrush, bool optimizeBackgroundRendering, RectangleF finalrect)
		{
			Font font = this.Font;
			if (link != null)
			{
				if (link.VisualRegion != null)
				{
					Color color = Color.Empty;
					LinkState state = link.State;
					if ((state & LinkState.Hover) == LinkState.Hover)
					{
						font = this.hoverLinkFont;
					}
					else
					{
						font = this.linkFont;
					}
					if (link.Enabled)
					{
						if ((state & LinkState.Active) == LinkState.Active)
						{
							color = this.ActiveLinkColor;
						}
						else if ((state & LinkState.Visited) == LinkState.Visited)
						{
							color = this.VisitedLinkColor;
						}
					}
					else
					{
						color = this.DisabledLinkColor;
					}
					if (this.IsOneLink())
					{
						g.Clip = new Region(finalrect);
					}
					else
					{
						g.Clip = link.VisualRegion;
					}
					if (optimizeBackgroundRendering)
					{
						this.PaintLinkBackground(g);
					}
					if (this.UseCompatibleTextRendering)
					{
						SolidBrush solidBrush = (color == Color.Empty) ? linkBrush : new SolidBrush(color);
						StringFormat format = this.CreateStringFormat();
						g.DrawString(this.Text, font, solidBrush, this.ClientRectWithPadding, format);
						if (solidBrush != linkBrush)
						{
							solidBrush.Dispose();
						}
					}
					else
					{
						if (color == Color.Empty)
						{
							color = linkBrush.Color;
						}
						IntPtr hdc = g.GetHdc();
						try
						{
							using (WindowsGraphics windowsGraphics = WindowsGraphics.FromHdc(hdc))
							{
								color = windowsGraphics.GetNearestColor(color);
							}
						}
						finally
						{
							g.ReleaseHdc();
						}
						Rectangle clientRectWithPadding = this.ClientRectWithPadding;
						TextRenderer.DrawText(g, this.Text, font, clientRectWithPadding, color, this.CreateTextFormatFlags(clientRectWithPadding.Size));
					}
					if (this.Focused && this.ShowFocusCues && this.FocusLink == link)
					{
						RectangleF[] regionScans = link.VisualRegion.GetRegionScans(g.Transform);
						if (regionScans != null && regionScans.Length != 0)
						{
							if (this.IsOneLink())
							{
								Rectangle rectangle = Rectangle.Ceiling(finalrect);
								ControlPaint.DrawFocusRectangle(g, rectangle, this.ForeColor, this.BackColor);
								return;
							}
							foreach (RectangleF value in regionScans)
							{
								ControlPaint.DrawFocusRectangle(g, Rectangle.Ceiling(value), this.ForeColor, this.BackColor);
							}
							return;
						}
					}
				}
			}
			else
			{
				g.IntersectClip(this.textRegion);
				if (optimizeBackgroundRendering)
				{
					this.PaintLinkBackground(g);
				}
				if (this.UseCompatibleTextRendering)
				{
					StringFormat format2 = this.CreateStringFormat();
					g.DrawString(this.Text, font, foreBrush, this.ClientRectWithPadding, format2);
					return;
				}
				IntPtr hdc2 = g.GetHdc();
				Color nearestColor;
				try
				{
					using (WindowsGraphics windowsGraphics2 = WindowsGraphics.FromHdc(hdc2))
					{
						nearestColor = windowsGraphics2.GetNearestColor(foreBrush.Color);
					}
				}
				finally
				{
					g.ReleaseHdc();
				}
				Rectangle clientRectWithPadding2 = this.ClientRectWithPadding;
				TextRenderer.DrawText(g, this.Text, font, clientRectWithPadding2, nearestColor, this.CreateTextFormatFlags(clientRectWithPadding2.Size));
			}
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x000BC054 File Offset: 0x000BA254
		private void PaintLinkBackground(Graphics g)
		{
			using (PaintEventArgs paintEventArgs = new PaintEventArgs(g, base.ClientRectangle))
			{
				base.InvokePaintBackground(this, paintEventArgs);
			}
		}

		// Token: 0x06002840 RID: 10304 RVA: 0x000BC094 File Offset: 0x000BA294
		void IButtonControl.PerformClick()
		{
			if (this.FocusLink == null && this.Links.Count > 0)
			{
				string text = this.Text;
				foreach (object obj in this.Links)
				{
					LinkLabel.Link link = (LinkLabel.Link)obj;
					int num = LinkLabel.ConvertToCharIndex(link.Start, text);
					int num2 = LinkLabel.ConvertToCharIndex(link.Start + link.Length, text);
					if (link.Enabled && this.LinkInText(num, num2 - num))
					{
						this.FocusLink = link;
						break;
					}
				}
			}
			if (this.FocusLink != null)
			{
				this.OnLinkClicked(new LinkLabelLinkClickedEventArgs(this.FocusLink));
			}
		}

		// Token: 0x06002841 RID: 10305 RVA: 0x000BC164 File Offset: 0x000BA364
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if ((keyData & (Keys.Control | Keys.Alt)) != Keys.Alt)
			{
				Keys keys = keyData & Keys.KeyCode;
				if (keys != Keys.Tab)
				{
					if (keys - Keys.Left > 1)
					{
						if (keys - Keys.Right <= 1)
						{
							if (this.FocusNextLink(true))
							{
								return true;
							}
						}
					}
					else if (this.FocusNextLink(false))
					{
						return true;
					}
				}
				else if (this.TabStop)
				{
					bool forward = (keyData & Keys.Shift) != Keys.Shift;
					if (this.FocusNextLink(forward))
					{
						return true;
					}
				}
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x000BC1E0 File Offset: 0x000BA3E0
		private bool FocusNextLink(bool forward)
		{
			int num = -1;
			if (this.focusLink != null)
			{
				for (int i = 0; i < this.links.Count; i++)
				{
					if (this.links[i] == this.focusLink)
					{
						num = i;
						break;
					}
				}
			}
			num = this.GetNextLinkIndex(num, forward);
			if (num != -1)
			{
				this.FocusLink = this.Links[num];
				return true;
			}
			this.FocusLink = null;
			return false;
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x000BC250 File Offset: 0x000BA450
		private int GetNextLinkIndex(int focusIndex, bool forward)
		{
			string text = this.Text;
			int num = 0;
			int num2 = 0;
			if (forward)
			{
				do
				{
					focusIndex++;
					LinkLabel.Link link;
					if (focusIndex < this.Links.Count)
					{
						link = this.Links[focusIndex];
						num = LinkLabel.ConvertToCharIndex(link.Start, text);
						num2 = LinkLabel.ConvertToCharIndex(link.Start + link.Length, text);
					}
					else
					{
						link = null;
					}
					if (link == null || link.Enabled)
					{
						break;
					}
				}
				while (this.LinkInText(num, num2 - num));
			}
			else
			{
				LinkLabel.Link link;
				do
				{
					focusIndex--;
					if (focusIndex >= 0)
					{
						link = this.Links[focusIndex];
						num = LinkLabel.ConvertToCharIndex(link.Start, text);
						num2 = LinkLabel.ConvertToCharIndex(link.Start + link.Length, text);
					}
					else
					{
						link = null;
					}
				}
				while (link != null && !link.Enabled && this.LinkInText(num, num2 - num));
			}
			if (focusIndex < 0 || focusIndex >= this.links.Count)
			{
				return -1;
			}
			return focusIndex;
		}

		// Token: 0x06002844 RID: 10308 RVA: 0x000BC330 File Offset: 0x000BA530
		private void ResetLinkArea()
		{
			this.LinkArea = new LinkArea(0, -1);
		}

		// Token: 0x06002845 RID: 10309 RVA: 0x000BC33F File Offset: 0x000BA53F
		internal void ResetActiveLinkColor()
		{
			this.activeLinkColor = Color.Empty;
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x000BC34C File Offset: 0x000BA54C
		internal void ResetDisabledLinkColor()
		{
			this.disabledLinkColor = Color.Empty;
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x000BC359 File Offset: 0x000BA559
		internal void ResetLinkColor()
		{
			this.linkColor = Color.Empty;
			this.InvalidateLink(null);
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x000BC36D File Offset: 0x000BA56D
		private void ResetVisitedLinkColor()
		{
			this.visitedLinkColor = Color.Empty;
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x000BC37A File Offset: 0x000BA57A
		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			this.InvalidateTextLayout();
			base.Invalidate();
			base.SetBoundsCore(x, y, width, height, specified);
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x000BC398 File Offset: 0x000BA598
		protected override void Select(bool directed, bool forward)
		{
			if (directed && this.links.Count > 0)
			{
				int focusIndex = -1;
				if (this.FocusLink != null)
				{
					focusIndex = this.links.IndexOf(this.FocusLink);
				}
				this.FocusLink = null;
				int nextLinkIndex = this.GetNextLinkIndex(focusIndex, forward);
				if (nextLinkIndex == -1)
				{
					if (forward)
					{
						nextLinkIndex = this.GetNextLinkIndex(-1, forward);
					}
					else
					{
						nextLinkIndex = this.GetNextLinkIndex(this.links.Count, forward);
					}
				}
				if (nextLinkIndex != -1)
				{
					this.FocusLink = (LinkLabel.Link)this.links[nextLinkIndex];
				}
			}
			base.Select(directed, forward);
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x000BC42A File Offset: 0x000BA62A
		internal bool ShouldSerializeActiveLinkColor()
		{
			return !this.activeLinkColor.IsEmpty;
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x000BC43A File Offset: 0x000BA63A
		internal bool ShouldSerializeDisabledLinkColor()
		{
			return !this.disabledLinkColor.IsEmpty;
		}

		// Token: 0x0600284D RID: 10317 RVA: 0x000BC44A File Offset: 0x000BA64A
		private bool ShouldSerializeLinkArea()
		{
			return this.links.Count != 1 || this.Links[0].Start != 0 || this.Links[0].length != -1;
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x000BC488 File Offset: 0x000BA688
		internal bool ShouldSerializeLinkColor()
		{
			return !this.linkColor.IsEmpty;
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x000BC498 File Offset: 0x000BA698
		private bool ShouldSerializeUseCompatibleTextRendering()
		{
			return !this.CanUseTextRenderer || this.UseCompatibleTextRendering != Control.UseCompatibleTextRenderingDefault;
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x000BC4B4 File Offset: 0x000BA6B4
		private bool ShouldSerializeVisitedLinkColor()
		{
			return !this.visitedLinkColor.IsEmpty;
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x000BC4C4 File Offset: 0x000BA6C4
		private void UpdateAccessibilityLink(LinkLabel.Link focusLink)
		{
			if (!base.IsHandleCreated)
			{
				return;
			}
			int childID = -1;
			for (int i = 0; i < this.links.Count; i++)
			{
				if (this.links[i] == focusLink)
				{
					childID = i;
				}
			}
			base.AccessibilityNotifyClients(AccessibleEvents.Focus, childID);
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x000BC510 File Offset: 0x000BA710
		private void ValidateNoOverlappingLinks()
		{
			for (int i = 0; i < this.links.Count; i++)
			{
				LinkLabel.Link link = (LinkLabel.Link)this.links[i];
				if (link.Length < 0)
				{
					throw new InvalidOperationException(SR.GetString("LinkLabelOverlap"));
				}
				for (int j = i; j < this.links.Count; j++)
				{
					if (i != j)
					{
						LinkLabel.Link link2 = (LinkLabel.Link)this.links[j];
						int num = Math.Max(link.Start, link2.Start);
						int num2 = Math.Min(link.Start + link.Length, link2.Start + link2.Length);
						if (num < num2)
						{
							throw new InvalidOperationException(SR.GetString("LinkLabelOverlap"));
						}
					}
				}
			}
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x000BC5DC File Offset: 0x000BA7DC
		private void UpdateSelectability()
		{
			LinkArea linkArea = this.LinkArea;
			bool flag = false;
			string text = this.Text;
			int num = LinkLabel.ConvertToCharIndex(linkArea.Start, text);
			int num2 = LinkLabel.ConvertToCharIndex(linkArea.Start + linkArea.Length, text);
			if (this.LinkInText(num, num2 - num))
			{
				flag = true;
			}
			else if (this.FocusLink != null)
			{
				this.FocusLink = null;
			}
			this.OverrideCursor = null;
			this.TabStop = flag;
			base.SetStyle(ControlStyles.Selectable, flag);
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06002854 RID: 10324 RVA: 0x000BC658 File Offset: 0x000BA858
		// (set) Token: 0x06002855 RID: 10325 RVA: 0x000BC660 File Offset: 0x000BA860
		[RefreshProperties(RefreshProperties.Repaint)]
		[SRCategory("CatBehavior")]
		[SRDescription("UseCompatibleTextRenderingDescr")]
		public new bool UseCompatibleTextRendering
		{
			get
			{
				return base.UseCompatibleTextRendering;
			}
			set
			{
				if (base.UseCompatibleTextRendering != value)
				{
					base.UseCompatibleTextRendering = value;
					this.InvalidateTextLayout();
				}
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06002856 RID: 10326 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal override bool SupportsUiaProviders
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x000BC678 File Offset: 0x000BA878
		private void WmSetCursor(ref Message m)
		{
			if (!(m.WParam == base.InternalHandle) || NativeMethods.Util.LOWORD(m.LParam) != 1)
			{
				this.DefWndProc(ref m);
				return;
			}
			if (this.OverrideCursor != null)
			{
				Cursor.CurrentInternal = this.OverrideCursor;
				return;
			}
			Cursor.CurrentInternal = this.Cursor;
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x000BC6D4 File Offset: 0x000BA8D4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 == 32)
			{
				this.WmSetCursor(ref msg);
				return;
			}
			base.WndProc(ref msg);
		}

		// Token: 0x0400117D RID: 4477
		private static readonly object EventLinkClicked = new object();

		// Token: 0x0400117E RID: 4478
		private static Color iedisabledLinkColor = Color.Empty;

		// Token: 0x0400117F RID: 4479
		private static LinkLabel.LinkComparer linkComparer = new LinkLabel.LinkComparer();

		// Token: 0x04001180 RID: 4480
		private DialogResult dialogResult;

		// Token: 0x04001181 RID: 4481
		private Color linkColor = Color.Empty;

		// Token: 0x04001182 RID: 4482
		private Color activeLinkColor = Color.Empty;

		// Token: 0x04001183 RID: 4483
		private Color visitedLinkColor = Color.Empty;

		// Token: 0x04001184 RID: 4484
		private Color disabledLinkColor = Color.Empty;

		// Token: 0x04001185 RID: 4485
		private Font linkFont;

		// Token: 0x04001186 RID: 4486
		private Font hoverLinkFont;

		// Token: 0x04001187 RID: 4487
		private bool textLayoutValid;

		// Token: 0x04001188 RID: 4488
		private bool receivedDoubleClick;

		// Token: 0x04001189 RID: 4489
		private ArrayList links = new ArrayList(2);

		// Token: 0x0400118A RID: 4490
		private LinkLabel.Link focusLink;

		// Token: 0x0400118B RID: 4491
		private LinkLabel.LinkCollection linkCollection;

		// Token: 0x0400118C RID: 4492
		private Region textRegion;

		// Token: 0x0400118D RID: 4493
		private Cursor overrideCursor;

		// Token: 0x0400118E RID: 4494
		private bool processingOnGotFocus;

		// Token: 0x0400118F RID: 4495
		private LinkBehavior linkBehavior;

		// Token: 0x020005FE RID: 1534
		public class LinkCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06005BFD RID: 23549 RVA: 0x00180742 File Offset: 0x0017E942
			public LinkCollection(LinkLabel owner)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner");
				}
				this.owner = owner;
			}

			// Token: 0x17001606 RID: 5638
			public virtual LinkLabel.Link this[int index]
			{
				get
				{
					return (LinkLabel.Link)this.owner.links[index];
				}
				set
				{
					this.owner.links[index] = value;
					this.owner.links.Sort(LinkLabel.linkComparer);
					this.owner.InvalidateTextLayout();
					this.owner.Invalidate();
				}
			}

			// Token: 0x17001607 RID: 5639
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					if (value is LinkLabel.Link)
					{
						this[index] = (LinkLabel.Link)value;
						return;
					}
					throw new ArgumentException(SR.GetString("LinkLabelBadLink"), "value");
				}
			}

			// Token: 0x17001608 RID: 5640
			public virtual LinkLabel.Link this[string key]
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

			// Token: 0x17001609 RID: 5641
			// (get) Token: 0x06005C03 RID: 23555 RVA: 0x00180825 File Offset: 0x0017EA25
			[Browsable(false)]
			public int Count
			{
				get
				{
					return this.owner.links.Count;
				}
			}

			// Token: 0x1700160A RID: 5642
			// (get) Token: 0x06005C04 RID: 23556 RVA: 0x00180837 File Offset: 0x0017EA37
			public bool LinksAdded
			{
				get
				{
					return this.linksAdded;
				}
			}

			// Token: 0x1700160B RID: 5643
			// (get) Token: 0x06005C05 RID: 23557 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x1700160C RID: 5644
			// (get) Token: 0x06005C06 RID: 23558 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700160D RID: 5645
			// (get) Token: 0x06005C07 RID: 23559 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700160E RID: 5646
			// (get) Token: 0x06005C08 RID: 23560 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06005C09 RID: 23561 RVA: 0x0018083F File Offset: 0x0017EA3F
			public LinkLabel.Link Add(int start, int length)
			{
				if (length != 0)
				{
					this.linksAdded = true;
				}
				return this.Add(start, length, null);
			}

			// Token: 0x06005C0A RID: 23562 RVA: 0x00180854 File Offset: 0x0017EA54
			public LinkLabel.Link Add(int start, int length, object linkData)
			{
				if (length != 0)
				{
					this.linksAdded = true;
				}
				if (this.owner.links.Count == 1 && this[0].Start == 0 && this[0].length == -1)
				{
					this.owner.links.Clear();
					this.owner.FocusLink = null;
				}
				LinkLabel.Link link = new LinkLabel.Link(this.owner);
				link.Start = start;
				link.Length = length;
				link.LinkData = linkData;
				this.Add(link);
				return link;
			}

			// Token: 0x06005C0B RID: 23563 RVA: 0x001808E4 File Offset: 0x0017EAE4
			public int Add(LinkLabel.Link value)
			{
				if (value != null && value.Length != 0)
				{
					this.linksAdded = true;
				}
				if (this.owner.links.Count == 1 && this[0].Start == 0 && this[0].length == -1)
				{
					this.owner.links.Clear();
					this.owner.FocusLink = null;
				}
				value.Owner = this.owner;
				this.owner.links.Add(value);
				if (this.owner.AutoSize)
				{
					LayoutTransaction.DoLayout(this.owner.ParentInternal, this.owner, PropertyNames.Links);
					this.owner.AdjustSize();
					this.owner.Invalidate();
				}
				if (this.owner.Links.Count > 1)
				{
					this.owner.links.Sort(LinkLabel.linkComparer);
				}
				this.owner.ValidateNoOverlappingLinks();
				this.owner.UpdateSelectability();
				this.owner.InvalidateTextLayout();
				this.owner.Invalidate();
				if (this.owner.Links.Count > 1)
				{
					return this.IndexOf(value);
				}
				return 0;
			}

			// Token: 0x06005C0C RID: 23564 RVA: 0x00180A1B File Offset: 0x0017EC1B
			int IList.Add(object value)
			{
				if (value is LinkLabel.Link)
				{
					return this.Add((LinkLabel.Link)value);
				}
				throw new ArgumentException(SR.GetString("LinkLabelBadLink"), "value");
			}

			// Token: 0x06005C0D RID: 23565 RVA: 0x00180A46 File Offset: 0x0017EC46
			void IList.Insert(int index, object value)
			{
				if (value is LinkLabel.Link)
				{
					this.Add((LinkLabel.Link)value);
					return;
				}
				throw new ArgumentException(SR.GetString("LinkLabelBadLink"), "value");
			}

			// Token: 0x06005C0E RID: 23566 RVA: 0x00180A72 File Offset: 0x0017EC72
			public bool Contains(LinkLabel.Link link)
			{
				return this.owner.links.Contains(link);
			}

			// Token: 0x06005C0F RID: 23567 RVA: 0x00180A85 File Offset: 0x0017EC85
			public virtual bool ContainsKey(string key)
			{
				return this.IsValidIndex(this.IndexOfKey(key));
			}

			// Token: 0x06005C10 RID: 23568 RVA: 0x00180A94 File Offset: 0x0017EC94
			bool IList.Contains(object link)
			{
				return link is LinkLabel.Link && this.Contains((LinkLabel.Link)link);
			}

			// Token: 0x06005C11 RID: 23569 RVA: 0x00180AAC File Offset: 0x0017ECAC
			public int IndexOf(LinkLabel.Link link)
			{
				return this.owner.links.IndexOf(link);
			}

			// Token: 0x06005C12 RID: 23570 RVA: 0x00180ABF File Offset: 0x0017ECBF
			int IList.IndexOf(object link)
			{
				if (link is LinkLabel.Link)
				{
					return this.IndexOf((LinkLabel.Link)link);
				}
				return -1;
			}

			// Token: 0x06005C13 RID: 23571 RVA: 0x00180AD8 File Offset: 0x0017ECD8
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

			// Token: 0x06005C14 RID: 23572 RVA: 0x00180B55 File Offset: 0x0017ED55
			private bool IsValidIndex(int index)
			{
				return index >= 0 && index < this.Count;
			}

			// Token: 0x06005C15 RID: 23573 RVA: 0x00180B68 File Offset: 0x0017ED68
			public virtual void Clear()
			{
				bool flag = this.owner.links.Count > 0 && this.owner.AutoSize;
				this.owner.links.Clear();
				if (flag)
				{
					LayoutTransaction.DoLayout(this.owner.ParentInternal, this.owner, PropertyNames.Links);
					this.owner.AdjustSize();
					this.owner.Invalidate();
				}
				this.owner.UpdateSelectability();
				this.owner.InvalidateTextLayout();
				this.owner.Invalidate();
			}

			// Token: 0x06005C16 RID: 23574 RVA: 0x00180BFC File Offset: 0x0017EDFC
			void ICollection.CopyTo(Array dest, int index)
			{
				this.owner.links.CopyTo(dest, index);
			}

			// Token: 0x06005C17 RID: 23575 RVA: 0x00180C10 File Offset: 0x0017EE10
			public IEnumerator GetEnumerator()
			{
				if (this.owner.links != null)
				{
					return this.owner.links.GetEnumerator();
				}
				return new LinkLabel.Link[0].GetEnumerator();
			}

			// Token: 0x06005C18 RID: 23576 RVA: 0x00180C3C File Offset: 0x0017EE3C
			public void Remove(LinkLabel.Link value)
			{
				if (value.Owner != this.owner)
				{
					return;
				}
				this.owner.links.Remove(value);
				if (this.owner.AutoSize)
				{
					LayoutTransaction.DoLayout(this.owner.ParentInternal, this.owner, PropertyNames.Links);
					this.owner.AdjustSize();
					this.owner.Invalidate();
				}
				this.owner.links.Sort(LinkLabel.linkComparer);
				this.owner.ValidateNoOverlappingLinks();
				this.owner.UpdateSelectability();
				this.owner.InvalidateTextLayout();
				this.owner.Invalidate();
				if (this.owner.FocusLink == null && this.owner.links.Count > 0)
				{
					this.owner.FocusLink = (LinkLabel.Link)this.owner.links[0];
				}
			}

			// Token: 0x06005C19 RID: 23577 RVA: 0x00180D29 File Offset: 0x0017EF29
			public void RemoveAt(int index)
			{
				this.Remove(this[index]);
			}

			// Token: 0x06005C1A RID: 23578 RVA: 0x00180D38 File Offset: 0x0017EF38
			public virtual void RemoveByKey(string key)
			{
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					this.RemoveAt(index);
				}
			}

			// Token: 0x06005C1B RID: 23579 RVA: 0x00180D5D File Offset: 0x0017EF5D
			void IList.Remove(object value)
			{
				if (value is LinkLabel.Link)
				{
					this.Remove((LinkLabel.Link)value);
				}
			}

			// Token: 0x040039E2 RID: 14818
			private LinkLabel owner;

			// Token: 0x040039E3 RID: 14819
			private bool linksAdded;

			// Token: 0x040039E4 RID: 14820
			private int lastAccessedIndex = -1;
		}

		// Token: 0x020005FF RID: 1535
		[TypeConverter(typeof(LinkConverter))]
		public class Link
		{
			// Token: 0x06005C1C RID: 23580 RVA: 0x00180D73 File Offset: 0x0017EF73
			public Link()
			{
			}

			// Token: 0x06005C1D RID: 23581 RVA: 0x00180D82 File Offset: 0x0017EF82
			public Link(int start, int length)
			{
				this.start = start;
				this.length = length;
			}

			// Token: 0x06005C1E RID: 23582 RVA: 0x00180D9F File Offset: 0x0017EF9F
			public Link(int start, int length, object linkData)
			{
				this.start = start;
				this.length = length;
				this.linkData = linkData;
			}

			// Token: 0x06005C1F RID: 23583 RVA: 0x00180DC3 File Offset: 0x0017EFC3
			internal Link(LinkLabel owner)
			{
				this.owner = owner;
			}

			// Token: 0x1700160F RID: 5647
			// (get) Token: 0x06005C20 RID: 23584 RVA: 0x00180DD9 File Offset: 0x0017EFD9
			// (set) Token: 0x06005C21 RID: 23585 RVA: 0x00180DE1 File Offset: 0x0017EFE1
			public string Description
			{
				get
				{
					return this.description;
				}
				set
				{
					this.description = value;
				}
			}

			// Token: 0x17001610 RID: 5648
			// (get) Token: 0x06005C22 RID: 23586 RVA: 0x00180DEA File Offset: 0x0017EFEA
			// (set) Token: 0x06005C23 RID: 23587 RVA: 0x00180DF4 File Offset: 0x0017EFF4
			[DefaultValue(true)]
			public bool Enabled
			{
				get
				{
					return this.enabled;
				}
				set
				{
					if (this.enabled != value)
					{
						this.enabled = value;
						if ((this.state & (LinkState)3) != LinkState.Normal)
						{
							this.state &= (LinkState)(-4);
							if (this.owner != null)
							{
								this.owner.OverrideCursor = null;
							}
						}
						if (this.owner != null)
						{
							this.owner.InvalidateLink(this);
						}
					}
				}
			}

			// Token: 0x17001611 RID: 5649
			// (get) Token: 0x06005C24 RID: 23588 RVA: 0x00180E54 File Offset: 0x0017F054
			// (set) Token: 0x06005C25 RID: 23589 RVA: 0x00180EAB File Offset: 0x0017F0AB
			public int Length
			{
				get
				{
					if (this.length != -1)
					{
						return this.length;
					}
					if (this.owner != null && !string.IsNullOrEmpty(this.owner.Text))
					{
						StringInfo stringInfo = new StringInfo(this.owner.Text);
						return stringInfo.LengthInTextElements - this.Start;
					}
					return 0;
				}
				set
				{
					if (this.length != value)
					{
						this.length = value;
						if (this.owner != null)
						{
							this.owner.InvalidateTextLayout();
							this.owner.Invalidate();
						}
					}
				}
			}

			// Token: 0x17001612 RID: 5650
			// (get) Token: 0x06005C26 RID: 23590 RVA: 0x00180EDB File Offset: 0x0017F0DB
			// (set) Token: 0x06005C27 RID: 23591 RVA: 0x00180EE3 File Offset: 0x0017F0E3
			[DefaultValue(null)]
			public object LinkData
			{
				get
				{
					return this.linkData;
				}
				set
				{
					this.linkData = value;
				}
			}

			// Token: 0x17001613 RID: 5651
			// (get) Token: 0x06005C28 RID: 23592 RVA: 0x00180EEC File Offset: 0x0017F0EC
			// (set) Token: 0x06005C29 RID: 23593 RVA: 0x00180EF4 File Offset: 0x0017F0F4
			internal LinkLabel Owner
			{
				get
				{
					return this.owner;
				}
				set
				{
					this.owner = value;
				}
			}

			// Token: 0x17001614 RID: 5652
			// (get) Token: 0x06005C2A RID: 23594 RVA: 0x00180EFD File Offset: 0x0017F0FD
			// (set) Token: 0x06005C2B RID: 23595 RVA: 0x00180F05 File Offset: 0x0017F105
			internal LinkState State
			{
				get
				{
					return this.state;
				}
				set
				{
					this.state = value;
				}
			}

			// Token: 0x17001615 RID: 5653
			// (get) Token: 0x06005C2C RID: 23596 RVA: 0x00180F0E File Offset: 0x0017F10E
			// (set) Token: 0x06005C2D RID: 23597 RVA: 0x00180F24 File Offset: 0x0017F124
			[DefaultValue("")]
			[SRCategory("CatAppearance")]
			[SRDescription("TreeNodeNodeNameDescr")]
			public string Name
			{
				get
				{
					if (this.name != null)
					{
						return this.name;
					}
					return "";
				}
				set
				{
					this.name = value;
				}
			}

			// Token: 0x17001616 RID: 5654
			// (get) Token: 0x06005C2E RID: 23598 RVA: 0x00180F2D File Offset: 0x0017F12D
			// (set) Token: 0x06005C2F RID: 23599 RVA: 0x00180F38 File Offset: 0x0017F138
			public int Start
			{
				get
				{
					return this.start;
				}
				set
				{
					if (this.start != value)
					{
						this.start = value;
						if (this.owner != null)
						{
							this.owner.links.Sort(LinkLabel.linkComparer);
							this.owner.InvalidateTextLayout();
							this.owner.Invalidate();
						}
					}
				}
			}

			// Token: 0x17001617 RID: 5655
			// (get) Token: 0x06005C30 RID: 23600 RVA: 0x00180F88 File Offset: 0x0017F188
			// (set) Token: 0x06005C31 RID: 23601 RVA: 0x00180F90 File Offset: 0x0017F190
			[SRCategory("CatData")]
			[Localizable(false)]
			[Bindable(true)]
			[SRDescription("ControlTagDescr")]
			[DefaultValue(null)]
			[TypeConverter(typeof(StringConverter))]
			public object Tag
			{
				get
				{
					return this.userData;
				}
				set
				{
					this.userData = value;
				}
			}

			// Token: 0x17001618 RID: 5656
			// (get) Token: 0x06005C32 RID: 23602 RVA: 0x00180F99 File Offset: 0x0017F199
			// (set) Token: 0x06005C33 RID: 23603 RVA: 0x00180FA8 File Offset: 0x0017F1A8
			[DefaultValue(false)]
			public bool Visited
			{
				get
				{
					return (this.State & LinkState.Visited) == LinkState.Visited;
				}
				set
				{
					bool visited = this.Visited;
					if (value)
					{
						this.State |= LinkState.Visited;
					}
					else
					{
						this.State &= (LinkState)(-5);
					}
					if (visited != this.Visited && this.owner != null)
					{
						this.owner.InvalidateLink(this);
					}
				}
			}

			// Token: 0x17001619 RID: 5657
			// (get) Token: 0x06005C34 RID: 23604 RVA: 0x00180FFB File Offset: 0x0017F1FB
			// (set) Token: 0x06005C35 RID: 23605 RVA: 0x00181003 File Offset: 0x0017F203
			internal Region VisualRegion
			{
				get
				{
					return this.visualRegion;
				}
				set
				{
					this.visualRegion = value;
				}
			}

			// Token: 0x040039E5 RID: 14821
			private int start;

			// Token: 0x040039E6 RID: 14822
			private object linkData;

			// Token: 0x040039E7 RID: 14823
			private LinkState state;

			// Token: 0x040039E8 RID: 14824
			private bool enabled = true;

			// Token: 0x040039E9 RID: 14825
			private Region visualRegion;

			// Token: 0x040039EA RID: 14826
			internal int length;

			// Token: 0x040039EB RID: 14827
			private LinkLabel owner;

			// Token: 0x040039EC RID: 14828
			private string name;

			// Token: 0x040039ED RID: 14829
			private string description;

			// Token: 0x040039EE RID: 14830
			private object userData;
		}

		// Token: 0x02000600 RID: 1536
		private class LinkComparer : IComparer
		{
			// Token: 0x06005C36 RID: 23606 RVA: 0x0018100C File Offset: 0x0017F20C
			int IComparer.Compare(object link1, object link2)
			{
				int start = ((LinkLabel.Link)link1).Start;
				int start2 = ((LinkLabel.Link)link2).Start;
				return start - start2;
			}
		}

		// Token: 0x02000601 RID: 1537
		[ComVisible(true)]
		internal class LinkLabelAccessibleObject : Label.LabelAccessibleObject
		{
			// Token: 0x06005C38 RID: 23608 RVA: 0x00181034 File Offset: 0x0017F234
			public LinkLabelAccessibleObject(LinkLabel owner) : base(owner)
			{
			}

			// Token: 0x06005C39 RID: 23609 RVA: 0x0018103D File Offset: 0x0017F23D
			internal override bool IsIAccessibleExSupported()
			{
				return AccessibilityImprovements.Level3 || base.IsIAccessibleExSupported();
			}

			// Token: 0x06005C3A RID: 23610 RVA: 0x0018104E File Offset: 0x0017F24E
			public override AccessibleObject GetChild(int index)
			{
				if (index >= 0 && index < ((LinkLabel)base.Owner).Links.Count)
				{
					return new LinkLabel.LinkAccessibleObject(((LinkLabel)base.Owner).Links[index]);
				}
				return null;
			}

			// Token: 0x06005C3B RID: 23611 RVA: 0x00181089 File Offset: 0x0017F289
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30010 && !base.Owner.Enabled)
				{
					return false;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x06005C3C RID: 23612 RVA: 0x001810B0 File Offset: 0x0017F2B0
			public override AccessibleObject HitTest(int x, int y)
			{
				Point point = base.Owner.PointToClient(new Point(x, y));
				LinkLabel.Link link = ((LinkLabel)base.Owner).PointInLink(point.X, point.Y);
				if (link != null)
				{
					return new LinkLabel.LinkAccessibleObject(link);
				}
				if (this.Bounds.Contains(x, y))
				{
					return this;
				}
				return null;
			}

			// Token: 0x06005C3D RID: 23613 RVA: 0x0018110E File Offset: 0x0017F30E
			public override int GetChildCount()
			{
				return ((LinkLabel)base.Owner).Links.Count;
			}
		}

		// Token: 0x02000602 RID: 1538
		[ComVisible(true)]
		internal class LinkAccessibleObject : AccessibleObject
		{
			// Token: 0x06005C3E RID: 23614 RVA: 0x00181125 File Offset: 0x0017F325
			public LinkAccessibleObject(LinkLabel.Link link)
			{
				this.link = link;
			}

			// Token: 0x1700161A RID: 5658
			// (get) Token: 0x06005C3F RID: 23615 RVA: 0x00181134 File Offset: 0x0017F334
			public override Rectangle Bounds
			{
				get
				{
					Region visualRegion = this.link.VisualRegion;
					Graphics graphics = null;
					IntSecurity.ObjectFromWin32Handle.Assert();
					try
					{
						graphics = Graphics.FromHwnd(this.link.Owner.Handle);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					if (visualRegion == null)
					{
						this.link.Owner.EnsureRun(graphics);
						visualRegion = this.link.VisualRegion;
						if (visualRegion == null)
						{
							graphics.Dispose();
							return Rectangle.Empty;
						}
					}
					Rectangle r;
					try
					{
						r = Rectangle.Ceiling(visualRegion.GetBounds(graphics));
					}
					finally
					{
						graphics.Dispose();
					}
					return this.link.Owner.RectangleToScreen(r);
				}
			}

			// Token: 0x1700161B RID: 5659
			// (get) Token: 0x06005C40 RID: 23616 RVA: 0x001811EC File Offset: 0x0017F3EC
			public override string DefaultAction
			{
				get
				{
					return SR.GetString("AccessibleActionClick");
				}
			}

			// Token: 0x1700161C RID: 5660
			// (get) Token: 0x06005C41 RID: 23617 RVA: 0x001811F8 File Offset: 0x0017F3F8
			public override string Description
			{
				get
				{
					return this.link.Description;
				}
			}

			// Token: 0x1700161D RID: 5661
			// (get) Token: 0x06005C42 RID: 23618 RVA: 0x00181208 File Offset: 0x0017F408
			// (set) Token: 0x06005C43 RID: 23619 RVA: 0x0016B474 File Offset: 0x00169674
			public override string Name
			{
				get
				{
					string text = this.link.Owner.Text;
					string text2;
					if (AccessibilityImprovements.Level3)
					{
						text2 = text;
						if (this.link.Owner.UseMnemonic)
						{
							text2 = WindowsFormsUtils.TextWithoutMnemonics(text2);
						}
					}
					else
					{
						int num = LinkLabel.ConvertToCharIndex(this.link.Start, text);
						int num2 = LinkLabel.ConvertToCharIndex(this.link.Start + this.link.Length, text);
						text2 = text.Substring(num, num2 - num);
						if (AccessibilityImprovements.Level1 && this.link.Owner.UseMnemonic)
						{
							text2 = WindowsFormsUtils.TextWithoutMnemonics(text2);
						}
					}
					return text2;
				}
				set
				{
					base.Name = value;
				}
			}

			// Token: 0x1700161E RID: 5662
			// (get) Token: 0x06005C44 RID: 23620 RVA: 0x001812A6 File Offset: 0x0017F4A6
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.link.Owner.AccessibilityObject;
				}
			}

			// Token: 0x1700161F RID: 5663
			// (get) Token: 0x06005C45 RID: 23621 RVA: 0x00173233 File Offset: 0x00171433
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.Link;
				}
			}

			// Token: 0x17001620 RID: 5664
			// (get) Token: 0x06005C46 RID: 23622 RVA: 0x001812B8 File Offset: 0x0017F4B8
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = AccessibleStates.Focusable;
					if (this.link.Owner.FocusLink == this.link)
					{
						accessibleStates |= AccessibleStates.Focused;
					}
					return accessibleStates;
				}
			}

			// Token: 0x17001621 RID: 5665
			// (get) Token: 0x06005C47 RID: 23623 RVA: 0x001812E8 File Offset: 0x0017F4E8
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					if (AccessibilityImprovements.Level1)
					{
						return string.Empty;
					}
					return this.Name;
				}
			}

			// Token: 0x06005C48 RID: 23624 RVA: 0x001812FD File Offset: 0x0017F4FD
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				this.link.Owner.OnLinkClicked(new LinkLabelLinkClickedEventArgs(this.link));
			}

			// Token: 0x06005C49 RID: 23625 RVA: 0x0018131A File Offset: 0x0017F51A
			internal override bool IsIAccessibleExSupported()
			{
				return AccessibilityImprovements.Level3 || base.IsIAccessibleExSupported();
			}

			// Token: 0x06005C4A RID: 23626 RVA: 0x0018132B File Offset: 0x0017F52B
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30010 && !this.link.Owner.Enabled)
				{
					return false;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x040039EF RID: 14831
			private LinkLabel.Link link;
		}
	}
}
