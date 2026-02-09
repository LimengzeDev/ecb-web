using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000500 RID: 1280
	public sealed class TreeNodeStyle : Style
	{
		// Token: 0x0600401A RID: 16410 RVA: 0x000B7379 File Offset: 0x000B5579
		public TreeNodeStyle()
		{
		}

		// Token: 0x0600401B RID: 16411 RVA: 0x000B7381 File Offset: 0x000B5581
		public TreeNodeStyle(StateBag bag) : base(bag)
		{
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x0600401C RID: 16412 RVA: 0x000CEFF8 File Offset: 0x000CD1F8
		// (set) Token: 0x0600401D RID: 16413 RVA: 0x000CF024 File Offset: 0x000CD224
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("TreeNodeStyle_ChildNodesPadding")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		public Unit ChildNodesPadding
		{
			get
			{
				if (base.IsSet(524288))
				{
					return (Unit)base.ViewState["ChildNodesPadding"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["ChildNodesPadding"] = value;
				this.SetBit(524288);
			}
		}

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x0600401E RID: 16414 RVA: 0x000C8B41 File Offset: 0x000C6D41
		// (set) Token: 0x0600401F RID: 16415 RVA: 0x000CF07C File Offset: 0x000CD27C
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("TreeNodeStyle_HorizontalPadding")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		public Unit HorizontalPadding
		{
			get
			{
				if (base.IsSet(131072))
				{
					return (Unit)base.ViewState["HorizontalPadding"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["HorizontalPadding"] = value;
				this.SetBit(131072);
			}
		}

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x06004020 RID: 16416 RVA: 0x000CF0D1 File Offset: 0x000CD2D1
		internal HyperLinkStyle HyperLinkStyle
		{
			get
			{
				if (this._hyperLinkStyle == null)
				{
					this._hyperLinkStyle = new HyperLinkStyle(this);
				}
				return this._hyperLinkStyle;
			}
		}

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06004021 RID: 16417 RVA: 0x000CF0ED File Offset: 0x000CD2ED
		// (set) Token: 0x06004022 RID: 16418 RVA: 0x000CF117 File Offset: 0x000CD317
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[NotifyParentProperty(true)]
		[UrlProperty]
		[WebCategory("Appearance")]
		[WebSysDescription("TreeNodeStyle_ImageUrl")]
		public string ImageUrl
		{
			get
			{
				if (base.IsSet(1048576))
				{
					return (string)base.ViewState["ImageUrl"];
				}
				return string.Empty;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.ViewState["ImageUrl"] = value;
				this.SetBit(1048576);
			}
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06004023 RID: 16419 RVA: 0x000CF143 File Offset: 0x000CD343
		// (set) Token: 0x06004024 RID: 16420 RVA: 0x000CF170 File Offset: 0x000CD370
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("TreeNodeStyle_NodeSpacing")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		public Unit NodeSpacing
		{
			get
			{
				if (base.IsSet(262144))
				{
					return (Unit)base.ViewState["NodeSpacing"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["NodeSpacing"] = value;
				this.SetBit(262144);
			}
		}

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06004025 RID: 16421 RVA: 0x000B74A5 File Offset: 0x000B56A5
		// (set) Token: 0x06004026 RID: 16422 RVA: 0x000CF1C8 File Offset: 0x000CD3C8
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("TreeNodeStyle_VerticalPadding")]
		[WebCategory("Layout")]
		[NotifyParentProperty(true)]
		public Unit VerticalPadding
		{
			get
			{
				if (base.IsSet(65536))
				{
					return (Unit)base.ViewState["VerticalPadding"];
				}
				return Unit.Empty;
			}
			set
			{
				if (value.Type == UnitType.Percentage || value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["VerticalPadding"] = value;
				this.SetBit(65536);
			}
		}

		// Token: 0x06004027 RID: 16423 RVA: 0x000CF220 File Offset: 0x000CD420
		public override void CopyFrom(Style s)
		{
			if (s != null)
			{
				base.CopyFrom(s);
				TreeNodeStyle treeNodeStyle = s as TreeNodeStyle;
				if (treeNodeStyle != null && !treeNodeStyle.IsEmpty)
				{
					if (s.RegisteredCssClass.Length != 0)
					{
						if (treeNodeStyle.IsSet(65536))
						{
							base.ViewState.Remove("VerticalPadding");
							base.ClearBit(65536);
						}
						if (treeNodeStyle.IsSet(131072))
						{
							base.ViewState.Remove("HorizontalPadding");
							base.ClearBit(131072);
						}
					}
					else
					{
						if (treeNodeStyle.IsSet(65536))
						{
							this.VerticalPadding = treeNodeStyle.VerticalPadding;
						}
						if (treeNodeStyle.IsSet(131072))
						{
							this.HorizontalPadding = treeNodeStyle.HorizontalPadding;
						}
					}
					if (treeNodeStyle.IsSet(262144))
					{
						this.NodeSpacing = treeNodeStyle.NodeSpacing;
					}
					if (treeNodeStyle.IsSet(524288))
					{
						this.ChildNodesPadding = treeNodeStyle.ChildNodesPadding;
					}
					if (treeNodeStyle.IsSet(1048576))
					{
						this.ImageUrl = treeNodeStyle.ImageUrl;
					}
				}
			}
		}

		// Token: 0x06004028 RID: 16424 RVA: 0x000CF330 File Offset: 0x000CD530
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			StateBag viewState = base.ViewState;
			if (base.IsSet(8))
			{
				Color c = (Color)viewState["BackColor"];
				if (!c.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(c));
				}
			}
			if (base.IsSet(16))
			{
				Color c = (Color)viewState["BorderColor"];
				if (!c.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.BorderColor, ColorTranslator.ToHtml(c));
				}
			}
			BorderStyle borderStyle = base.BorderStyle;
			Unit borderWidth = base.BorderWidth;
			if (!borderWidth.IsEmpty)
			{
				attributes.Add(HtmlTextWriterStyle.BorderWidth, borderWidth.ToString(CultureInfo.InvariantCulture));
				if (borderStyle == BorderStyle.NotSet)
				{
					if (borderWidth.Value != 0.0)
					{
						attributes.Add(HtmlTextWriterStyle.BorderStyle, "solid");
					}
				}
				else
				{
					attributes.Add(HtmlTextWriterStyle.BorderStyle, Style.borderStyles[(int)borderStyle]);
				}
			}
			else if (borderStyle != BorderStyle.NotSet)
			{
				attributes.Add(HtmlTextWriterStyle.BorderStyle, Style.borderStyles[(int)borderStyle]);
			}
			if (base.IsSet(128))
			{
				Unit unit = (Unit)viewState["Height"];
				if (!unit.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Height, unit.ToString(CultureInfo.InvariantCulture));
				}
			}
			if (base.IsSet(256))
			{
				Unit unit = (Unit)viewState["Width"];
				if (!unit.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Width, unit.ToString(CultureInfo.InvariantCulture));
				}
			}
			if (!this.HorizontalPadding.IsEmpty || !this.VerticalPadding.IsEmpty)
			{
				attributes.Add(HtmlTextWriterStyle.Padding, string.Format(CultureInfo.InvariantCulture, "{0} {1} {0} {1}", new object[]
				{
					this.VerticalPadding.IsEmpty ? Unit.Pixel(0) : this.VerticalPadding,
					this.HorizontalPadding.IsEmpty ? Unit.Pixel(0) : this.HorizontalPadding
				}));
			}
		}

		// Token: 0x06004029 RID: 16425 RVA: 0x000CF518 File Offset: 0x000CD718
		public override void MergeWith(Style s)
		{
			if (s != null)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				TreeNodeStyle treeNodeStyle = s as TreeNodeStyle;
				if (treeNodeStyle != null && !treeNodeStyle.IsEmpty)
				{
					if (s.RegisteredCssClass.Length == 0)
					{
						if (treeNodeStyle.IsSet(65536) && !base.IsSet(65536))
						{
							this.VerticalPadding = treeNodeStyle.VerticalPadding;
						}
						if (treeNodeStyle.IsSet(131072) && !base.IsSet(131072))
						{
							this.HorizontalPadding = treeNodeStyle.HorizontalPadding;
						}
					}
					if (treeNodeStyle.IsSet(262144) && !base.IsSet(262144))
					{
						this.NodeSpacing = treeNodeStyle.NodeSpacing;
					}
					if (treeNodeStyle.IsSet(524288) && !base.IsSet(524288))
					{
						this.ChildNodesPadding = treeNodeStyle.ChildNodesPadding;
					}
					if (treeNodeStyle.IsSet(1048576) && !base.IsSet(1048576))
					{
						this.ImageUrl = treeNodeStyle.ImageUrl;
					}
				}
			}
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x000CF628 File Offset: 0x000CD828
		public override void Reset()
		{
			if (base.IsSet(65536))
			{
				base.ViewState.Remove("VerticalPadding");
			}
			if (base.IsSet(131072))
			{
				base.ViewState.Remove("HorizontalPadding");
			}
			if (base.IsSet(262144))
			{
				base.ViewState.Remove("NodeSpacing");
			}
			if (base.IsSet(524288))
			{
				base.ViewState.Remove("ChildNodesPadding");
			}
			this.ResetCachedStyles();
			base.Reset();
		}

		// Token: 0x0600402B RID: 16427 RVA: 0x000CF6B5 File Offset: 0x000CD8B5
		internal void ResetCachedStyles()
		{
			this._hyperLinkStyle = null;
		}

		// Token: 0x0400246E RID: 9326
		private const int PROP_VPADDING = 65536;

		// Token: 0x0400246F RID: 9327
		private const int PROP_HPADDING = 131072;

		// Token: 0x04002470 RID: 9328
		private const int PROP_NODESPACING = 262144;

		// Token: 0x04002471 RID: 9329
		private const int PROP_CHILDNODESPADDING = 524288;

		// Token: 0x04002472 RID: 9330
		private const int PROP_IMAGEURL = 1048576;

		// Token: 0x04002473 RID: 9331
		private HyperLinkStyle _hyperLinkStyle;
	}
}
