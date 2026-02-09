using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000513 RID: 1299
	[ParseChildren(true)]
	[PersistChildren(false)]
	[Themeable(true)]
	public class WebControl : Control, IAttributeAccessor
	{
		// Token: 0x06004133 RID: 16691 RVA: 0x000D571E File Offset: 0x000D391E
		protected WebControl() : this(HtmlTextWriterTag.Span)
		{
		}

		// Token: 0x06004134 RID: 16692 RVA: 0x000D5728 File Offset: 0x000D3928
		public WebControl(HtmlTextWriterTag tag)
		{
			this.tagKey = tag;
		}

		// Token: 0x06004135 RID: 16693 RVA: 0x000D5737 File Offset: 0x000D3937
		protected WebControl(string tag)
		{
			this.tagKey = HtmlTextWriterTag.Unknown;
			this.tagName = tag;
		}

		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x06004136 RID: 16694 RVA: 0x000D5750 File Offset: 0x000D3950
		// (set) Token: 0x06004137 RID: 16695 RVA: 0x000D578B File Offset: 0x000D398B
		[DefaultValue("")]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_AccessKey")]
		public virtual string AccessKey
		{
			get
			{
				if (this._webControlFlags[4])
				{
					string text = (string)this.ViewState["AccessKey"];
					if (text != null)
					{
						return text;
					}
				}
				return string.Empty;
			}
			set
			{
				if (value != null && value.Length > 1)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("WebControl_InvalidAccessKey"));
				}
				this.ViewState["AccessKey"] = value;
				this._webControlFlags.Set(4);
			}
		}

		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06004138 RID: 16696 RVA: 0x000D57CC File Offset: 0x000D39CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("WebControl_Attributes")]
		public AttributeCollection Attributes
		{
			get
			{
				if (this.attrColl == null)
				{
					if (this.attrState == null)
					{
						this.attrState = new StateBag(true);
						if (base.IsTrackingViewState)
						{
							this.attrState.TrackViewState();
						}
					}
					this.attrColl = new AttributeCollection(this.attrState);
				}
				return this.attrColl;
			}
		}

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06004139 RID: 16697 RVA: 0x000D581F File Offset: 0x000D3A1F
		// (set) Token: 0x0600413A RID: 16698 RVA: 0x000D583A File Offset: 0x000D3A3A
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[WebSysDescription("WebControl_BackColor")]
		[TypeConverter(typeof(WebColorConverter))]
		public virtual Color BackColor
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Color.Empty;
				}
				return this.ControlStyle.BackColor;
			}
			set
			{
				this.ControlStyle.BackColor = value;
			}
		}

		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x0600413B RID: 16699 RVA: 0x000D5848 File Offset: 0x000D3A48
		// (set) Token: 0x0600413C RID: 16700 RVA: 0x000D5863 File Offset: 0x000D3A63
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[WebSysDescription("WebControl_BorderColor")]
		[TypeConverter(typeof(WebColorConverter))]
		public virtual Color BorderColor
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Color.Empty;
				}
				return this.ControlStyle.BorderColor;
			}
			set
			{
				this.ControlStyle.BorderColor = value;
			}
		}

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x0600413D RID: 16701 RVA: 0x000D5871 File Offset: 0x000D3A71
		// (set) Token: 0x0600413E RID: 16702 RVA: 0x000D588C File Offset: 0x000D3A8C
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("WebControl_BorderWidth")]
		public virtual Unit BorderWidth
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Unit.Empty;
				}
				return this.ControlStyle.BorderWidth;
			}
			set
			{
				this.ControlStyle.BorderWidth = value;
			}
		}

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x0600413F RID: 16703 RVA: 0x000D589A File Offset: 0x000D3A9A
		// (set) Token: 0x06004140 RID: 16704 RVA: 0x000D58B1 File Offset: 0x000D3AB1
		[WebCategory("Appearance")]
		[DefaultValue(BorderStyle.NotSet)]
		[WebSysDescription("WebControl_BorderStyle")]
		public virtual BorderStyle BorderStyle
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return BorderStyle.NotSet;
				}
				return this.ControlStyle.BorderStyle;
			}
			set
			{
				this.ControlStyle.BorderStyle = value;
			}
		}

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x06004141 RID: 16705 RVA: 0x000D58C0 File Offset: 0x000D3AC0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("WebControl_ControlStyle")]
		public Style ControlStyle
		{
			get
			{
				if (this.controlStyle == null)
				{
					this.controlStyle = this.CreateControlStyle();
					if (base.IsTrackingViewState)
					{
						this.controlStyle.TrackViewState();
					}
					if (this._webControlFlags[1])
					{
						this._webControlFlags.Clear(1);
						this.controlStyle.LoadViewState(null);
					}
				}
				return this.controlStyle;
			}
		}

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x06004142 RID: 16706 RVA: 0x000D5920 File Offset: 0x000D3B20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[WebSysDescription("WebControl_ControlStyleCreated")]
		public bool ControlStyleCreated
		{
			get
			{
				return this.controlStyle != null;
			}
		}

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x06004143 RID: 16707 RVA: 0x000D592B File Offset: 0x000D3B2B
		// (set) Token: 0x06004144 RID: 16708 RVA: 0x000D5946 File Offset: 0x000D3B46
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("WebControl_CSSClassName")]
		[CssClassProperty]
		public virtual string CssClass
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return string.Empty;
				}
				return this.ControlStyle.CssClass;
			}
			set
			{
				this.ControlStyle.CssClass = value;
			}
		}

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x06004145 RID: 16709 RVA: 0x000D5954 File Offset: 0x000D3B54
		// (set) Token: 0x06004146 RID: 16710 RVA: 0x000D5964 File Offset: 0x000D3B64
		public static string DisabledCssClass
		{
			get
			{
				return WebControl._disabledCssClass ?? string.Empty;
			}
			set
			{
				WebControl._disabledCssClass = value;
			}
		}

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06004147 RID: 16711 RVA: 0x000D596C File Offset: 0x000D3B6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("WebControl_Style")]
		public CssStyleCollection Style
		{
			get
			{
				return this.Attributes.CssStyle;
			}
		}

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06004148 RID: 16712 RVA: 0x000D5979 File Offset: 0x000D3B79
		// (set) Token: 0x06004149 RID: 16713 RVA: 0x000D5990 File Offset: 0x000D3B90
		[Bindable(true)]
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(true)]
		[WebSysDescription("WebControl_Enabled")]
		public virtual bool Enabled
		{
			get
			{
				return !this.flags[524288];
			}
			set
			{
				bool flag = !this.flags[524288];
				if (flag != value)
				{
					if (!value)
					{
						this.flags.Set(524288);
					}
					else
					{
						this.flags.Clear(524288);
					}
					if (base.IsTrackingViewState)
					{
						this._webControlFlags.Set(2);
					}
				}
			}
		}

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x0600414A RID: 16714 RVA: 0x00075C59 File Offset: 0x00073E59
		// (set) Token: 0x0600414B RID: 16715 RVA: 0x00075C61 File Offset: 0x00073E61
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x0600414C RID: 16716 RVA: 0x000D59EE File Offset: 0x000D3BEE
		[WebCategory("Appearance")]
		[WebSysDescription("WebControl_Font")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		public virtual FontInfo Font
		{
			get
			{
				return this.ControlStyle.Font;
			}
		}

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x0600414D RID: 16717 RVA: 0x000D59FB File Offset: 0x000D3BFB
		// (set) Token: 0x0600414E RID: 16718 RVA: 0x000D5A16 File Offset: 0x000D3C16
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[WebSysDescription("WebControl_ForeColor")]
		[TypeConverter(typeof(WebColorConverter))]
		public virtual Color ForeColor
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Color.Empty;
				}
				return this.ControlStyle.ForeColor;
			}
			set
			{
				this.ControlStyle.ForeColor = value;
			}
		}

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x0600414F RID: 16719 RVA: 0x000D5A24 File Offset: 0x000D3C24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasAttributes
		{
			get
			{
				return (this.attrColl != null && this.attrColl.Count > 0) || (this.attrState != null && this.attrState.Count > 0);
			}
		}

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x06004150 RID: 16720 RVA: 0x000D5A56 File Offset: 0x000D3C56
		// (set) Token: 0x06004151 RID: 16721 RVA: 0x000D5A71 File Offset: 0x000D3C71
		[WebCategory("Layout")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("WebControl_Height")]
		public virtual Unit Height
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Unit.Empty;
				}
				return this.ControlStyle.Height;
			}
			set
			{
				this.ControlStyle.Height = value;
			}
		}

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x06004152 RID: 16722 RVA: 0x000D5A80 File Offset: 0x000D3C80
		protected internal bool IsEnabled
		{
			get
			{
				for (Control control = this; control != null; control = control.Parent)
				{
					if (control.flags[524288])
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x06004153 RID: 16723 RVA: 0x000098C3 File Offset: 0x00007AC3
		[Browsable(false)]
		public virtual bool SupportsDisabledAttribute
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x06004154 RID: 16724 RVA: 0x0000782E File Offset: 0x00005A2E
		internal virtual bool RequiresLegacyRendering
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x06004155 RID: 16725 RVA: 0x000B0F68 File Offset: 0x000AF168
		// (set) Token: 0x06004156 RID: 16726 RVA: 0x000B0F70 File Offset: 0x000AF170
		[Browsable(true)]
		public override string SkinID
		{
			get
			{
				return base.SkinID;
			}
			set
			{
				base.SkinID = value;
			}
		}

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x06004157 RID: 16727 RVA: 0x000D5AB0 File Offset: 0x000D3CB0
		// (set) Token: 0x06004158 RID: 16728 RVA: 0x000D5AE8 File Offset: 0x000D3CE8
		[DefaultValue(0)]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_TabIndex")]
		public virtual short TabIndex
		{
			get
			{
				if (this._webControlFlags[16])
				{
					object obj = this.ViewState["TabIndex"];
					if (obj != null)
					{
						return (short)obj;
					}
				}
				return 0;
			}
			set
			{
				this.ViewState["TabIndex"] = value;
				this._webControlFlags.Set(16);
			}
		}

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x06004159 RID: 16729 RVA: 0x000D5B0D File Offset: 0x000D3D0D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected virtual HtmlTextWriterTag TagKey
		{
			get
			{
				return this.tagKey;
			}
		}

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x0600415A RID: 16730 RVA: 0x000D5B18 File Offset: 0x000D3D18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected virtual string TagName
		{
			get
			{
				if (this.tagName == null && this.TagKey != HtmlTextWriterTag.Unknown)
				{
					this.tagName = Enum.Format(typeof(HtmlTextWriterTag), this.TagKey, "G").ToLower(CultureInfo.InvariantCulture);
				}
				return this.tagName;
			}
		}

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x0600415B RID: 16731 RVA: 0x000D5B6C File Offset: 0x000D3D6C
		// (set) Token: 0x0600415C RID: 16732 RVA: 0x000D5BA7 File Offset: 0x000D3DA7
		[WebCategory("Behavior")]
		[Localizable(true)]
		[DefaultValue("")]
		[WebSysDescription("WebControl_Tooltip")]
		public virtual string ToolTip
		{
			get
			{
				if (this._webControlFlags[8])
				{
					string text = (string)this.ViewState["ToolTip"];
					if (text != null)
					{
						return text;
					}
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ToolTip"] = value;
				this._webControlFlags.Set(8);
			}
		}

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x0600415D RID: 16733 RVA: 0x000D5BC6 File Offset: 0x000D3DC6
		// (set) Token: 0x0600415E RID: 16734 RVA: 0x000D5BE1 File Offset: 0x000D3DE1
		[WebCategory("Layout")]
		[DefaultValue(typeof(Unit), "")]
		[WebSysDescription("WebControl_Width")]
		public virtual Unit Width
		{
			get
			{
				if (!this.ControlStyleCreated)
				{
					return Unit.Empty;
				}
				return this.ControlStyle.Width;
			}
			set
			{
				this.ControlStyle.Width = value;
			}
		}

		// Token: 0x0600415F RID: 16735 RVA: 0x000D5BF0 File Offset: 0x000D3DF0
		protected virtual void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.ID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			}
			if (this._webControlFlags[4])
			{
				string accessKey = this.AccessKey;
				if (accessKey.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, accessKey);
				}
			}
			if (!this.Enabled)
			{
				if (this.SupportsDisabledAttribute)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
				}
				if (this.RenderingCompatibility >= VersionUtil.Framework40 && !string.IsNullOrEmpty(WebControl.DisabledCssClass))
				{
					if (string.IsNullOrEmpty(this.CssClass))
					{
						this.ControlStyle.CssClass = WebControl.DisabledCssClass;
					}
					else
					{
						this.ControlStyle.CssClass = WebControl.DisabledCssClass + " " + this.CssClass;
					}
				}
			}
			if (this._webControlFlags[16])
			{
				int tabIndex = (int)this.TabIndex;
				if (tabIndex != 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, tabIndex.ToString(NumberFormatInfo.InvariantInfo));
				}
			}
			if (this._webControlFlags[8])
			{
				string toolTip = this.ToolTip;
				if (toolTip.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Title, toolTip);
				}
			}
			if (this.TagKey == HtmlTextWriterTag.Span || this.TagKey == HtmlTextWriterTag.A)
			{
				this.AddDisplayInlineBlockIfNeeded(writer);
			}
			if (this.ControlStyleCreated && !this.ControlStyle.IsEmpty)
			{
				this.ControlStyle.AddAttributesToRender(writer, this);
			}
			if (this.attrState != null)
			{
				AttributeCollection attributes = this.Attributes;
				foreach (object obj in attributes.Keys)
				{
					string text = (string)obj;
					writer.AddAttribute(text, attributes[text]);
				}
			}
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x000D5D88 File Offset: 0x000D3F88
		internal void AddDisplayInlineBlockIfNeeded(HtmlTextWriter writer)
		{
			if ((!this.RequiresLegacyRendering || !base.EnableLegacyRendering) && (this.BorderStyle != BorderStyle.NotSet || !this.BorderWidth.IsEmpty || !this.Height.IsEmpty || !this.Width.IsEmpty))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
			}
		}

		// Token: 0x06004161 RID: 16737 RVA: 0x000D5DEA File Offset: 0x000D3FEA
		public void ApplyStyle(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				this.ControlStyle.CopyFrom(s);
			}
		}

		// Token: 0x06004162 RID: 16738 RVA: 0x000D5E04 File Offset: 0x000D4004
		public void CopyBaseAttributes(WebControl controlSrc)
		{
			if (controlSrc == null)
			{
				throw new ArgumentNullException("controlSrc");
			}
			if (controlSrc._webControlFlags[4])
			{
				this.AccessKey = controlSrc.AccessKey;
			}
			if (!controlSrc.Enabled)
			{
				this.Enabled = false;
			}
			if (controlSrc._webControlFlags[8])
			{
				this.ToolTip = controlSrc.ToolTip;
			}
			if (controlSrc._webControlFlags[16])
			{
				this.TabIndex = controlSrc.TabIndex;
			}
			if (controlSrc.HasAttributes)
			{
				foreach (object obj in controlSrc.Attributes.Keys)
				{
					string key = (string)obj;
					this.Attributes[key] = controlSrc.Attributes[key];
				}
			}
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x000D5EE8 File Offset: 0x000D40E8
		protected virtual Style CreateControlStyle()
		{
			return new Style(this.ViewState);
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x000D5EF8 File Offset: 0x000D40F8
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Pair pair = (Pair)savedState;
				base.LoadViewState(pair.First);
				if (this.ControlStyleCreated || this.ViewState["_!SB"] != null)
				{
					this.ControlStyle.LoadViewState(null);
				}
				else
				{
					this._webControlFlags.Set(1);
				}
				if (pair.Second != null)
				{
					if (this.attrState == null)
					{
						this.attrState = new StateBag(true);
						this.attrState.TrackViewState();
					}
					this.attrState.LoadViewState(pair.Second);
				}
			}
			object obj = this.ViewState["Enabled"];
			if (obj != null)
			{
				if (!(bool)obj)
				{
					this.flags.Set(524288);
				}
				else
				{
					this.flags.Clear(524288);
				}
				this._webControlFlags.Set(2);
			}
			if (((IDictionary)this.ViewState).Contains("AccessKey"))
			{
				this._webControlFlags.Set(4);
			}
			if (((IDictionary)this.ViewState).Contains("TabIndex"))
			{
				this._webControlFlags.Set(16);
			}
			if (((IDictionary)this.ViewState).Contains("ToolTip"))
			{
				this._webControlFlags.Set(8);
			}
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x000D602C File Offset: 0x000D422C
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.ControlStyleCreated)
			{
				this.ControlStyle.TrackViewState();
			}
			if (this.attrState != null)
			{
				this.attrState.TrackViewState();
			}
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x000D605A File Offset: 0x000D425A
		public void MergeStyle(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				this.ControlStyle.MergeWith(s);
			}
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x000D6073 File Offset: 0x000D4273
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderBeginTag(writer);
			this.RenderContents(writer);
			this.RenderEndTag(writer);
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x000D608C File Offset: 0x000D428C
		public virtual void RenderBeginTag(HtmlTextWriter writer)
		{
			this.AddAttributesToRender(writer);
			HtmlTextWriterTag htmlTextWriterTag = this.TagKey;
			if (htmlTextWriterTag != HtmlTextWriterTag.Unknown)
			{
				writer.RenderBeginTag(htmlTextWriterTag);
				return;
			}
			writer.RenderBeginTag(this.TagName);
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x000D60BE File Offset: 0x000D42BE
		public virtual void RenderEndTag(HtmlTextWriter writer)
		{
			writer.RenderEndTag();
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x000D60C6 File Offset: 0x000D42C6
		protected internal virtual void RenderContents(HtmlTextWriter writer)
		{
			base.Render(writer);
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x000D60D0 File Offset: 0x000D42D0
		protected override object SaveViewState()
		{
			Pair result = null;
			if (this._webControlFlags[2])
			{
				this.ViewState["Enabled"] = !this.flags[524288];
			}
			if (this.ControlStyleCreated)
			{
				this.ControlStyle.SaveViewState();
			}
			object obj = base.SaveViewState();
			object obj2 = null;
			if (this.attrState != null)
			{
				obj2 = this.attrState.SaveViewState();
			}
			if (obj != null || obj2 != null)
			{
				result = new Pair(obj, obj2);
			}
			return result;
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x000D6155 File Offset: 0x000D4355
		string IAttributeAccessor.GetAttribute(string name)
		{
			if (this.attrState == null)
			{
				return null;
			}
			return (string)this.attrState[name];
		}

		// Token: 0x0600416D RID: 16749 RVA: 0x000D6172 File Offset: 0x000D4372
		void IAttributeAccessor.SetAttribute(string name, string value)
		{
			this.Attributes[name] = value;
		}

		// Token: 0x04002506 RID: 9478
		private static string _disabledCssClass = "aspNetDisabled";

		// Token: 0x04002507 RID: 9479
		private string tagName;

		// Token: 0x04002508 RID: 9480
		private HtmlTextWriterTag tagKey;

		// Token: 0x04002509 RID: 9481
		private AttributeCollection attrColl;

		// Token: 0x0400250A RID: 9482
		private StateBag attrState;

		// Token: 0x0400250B RID: 9483
		private Style controlStyle;

		// Token: 0x0400250C RID: 9484
		private SimpleBitVector32 _webControlFlags;

		// Token: 0x0400250D RID: 9485
		private const int deferStyleLoadViewState = 1;

		// Token: 0x0400250E RID: 9486
		private const int disabledDirty = 2;

		// Token: 0x0400250F RID: 9487
		private const int accessKeySet = 4;

		// Token: 0x04002510 RID: 9488
		private const int toolTipSet = 8;

		// Token: 0x04002511 RID: 9489
		private const int tabIndexSet = 16;
	}
}
