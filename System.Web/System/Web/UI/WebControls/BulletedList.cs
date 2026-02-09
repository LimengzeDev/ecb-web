using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000381 RID: 897
	[DefaultProperty("BulletStyle")]
	[DefaultEvent("Click")]
	[Designer("System.Web.UI.Design.WebControls.BulletedListDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class BulletedList : ListControl, IPostBackEventHandler
	{
		// Token: 0x060029C6 RID: 10694 RVA: 0x000873ED File Offset: 0x000855ED
		public BulletedList()
		{
			this._firstItem = 0;
			this._itemCount = -1;
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x060029C7 RID: 10695 RVA: 0x00087403 File Offset: 0x00085603
		// (set) Token: 0x060029C8 RID: 10696 RVA: 0x0008740B File Offset: 0x0008560B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool AutoPostBack
		{
			get
			{
				return base.AutoPostBack;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("Property_Set_Not_Supported", new object[]
				{
					"AutoPostBack",
					base.GetType().ToString()
				}));
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x060029C9 RID: 10697 RVA: 0x00087438 File Offset: 0x00085638
		// (set) Token: 0x060029CA RID: 10698 RVA: 0x00087461 File Offset: 0x00085661
		[WebCategory("Appearance")]
		[DefaultValue(BulletStyle.NotSet)]
		[WebSysDescription("BulletedList_BulletStyle")]
		public virtual BulletStyle BulletStyle
		{
			get
			{
				object obj = this.ViewState["BulletStyle"];
				if (obj != null)
				{
					return (BulletStyle)obj;
				}
				return BulletStyle.NotSet;
			}
			set
			{
				if (value < BulletStyle.NotSet || value > BulletStyle.CustomImage)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["BulletStyle"] = value;
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x060029CB RID: 10699 RVA: 0x00087490 File Offset: 0x00085690
		// (set) Token: 0x060029CC RID: 10700 RVA: 0x000874BD File Offset: 0x000856BD
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("BulletedList_BulletImageUrl")]
		public virtual string BulletImageUrl
		{
			get
			{
				object obj = this.ViewState["BulletImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["BulletImageUrl"] = value;
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x060029CD RID: 10701 RVA: 0x0006099F File Offset: 0x0005EB9F
		public override ControlCollection Controls
		{
			get
			{
				return new EmptyControlCollection(this);
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x060029CE RID: 10702 RVA: 0x000874D0 File Offset: 0x000856D0
		// (set) Token: 0x060029CF RID: 10703 RVA: 0x000874F9 File Offset: 0x000856F9
		[WebCategory("Behavior")]
		[DefaultValue(BulletedListDisplayMode.Text)]
		[WebSysDescription("BulletedList_BulletedListDisplayMode")]
		public virtual BulletedListDisplayMode DisplayMode
		{
			get
			{
				object obj = this.ViewState["DisplayMode"];
				if (obj != null)
				{
					return (BulletedListDisplayMode)obj;
				}
				return BulletedListDisplayMode.Text;
			}
			set
			{
				if (value < BulletedListDisplayMode.Text || value > BulletedListDisplayMode.LinkButton)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["DisplayMode"] = value;
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x060029D0 RID: 10704 RVA: 0x00087524 File Offset: 0x00085724
		// (set) Token: 0x060029D1 RID: 10705 RVA: 0x0008754D File Offset: 0x0008574D
		[WebCategory("Appearance")]
		[DefaultValue(1)]
		[WebSysDescription("BulletedList_FirstBulletNumber")]
		public virtual int FirstBulletNumber
		{
			get
			{
				object obj = this.ViewState["FirstBulletNumber"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 1;
			}
			set
			{
				this.ViewState["FirstBulletNumber"] = value;
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x060029D2 RID: 10706 RVA: 0x00087568 File Offset: 0x00085768
		// (set) Token: 0x060029D3 RID: 10707 RVA: 0x00087591 File Offset: 0x00085791
		[DefaultValue(false)]
		[Themeable(true)]
		[WebCategory("Behavior")]
		[WebSysDescription("ListControl_RenderWhenDataEmpty")]
		public virtual bool RenderWhenDataEmpty
		{
			get
			{
				object obj = this.ViewState["RenderWhenDataEmpty"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["RenderWhenDataEmpty"] = value;
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x060029D4 RID: 10708 RVA: 0x000875A9 File Offset: 0x000857A9
		// (set) Token: 0x060029D5 RID: 10709 RVA: 0x000875B1 File Offset: 0x000857B1
		[Bindable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int SelectedIndex
		{
			get
			{
				return base.SelectedIndex;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("BulletedList_SelectionNotSupported"));
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x000875C2 File Offset: 0x000857C2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ListItem SelectedItem
		{
			get
			{
				return base.SelectedItem;
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x060029D7 RID: 10711 RVA: 0x000875CA File Offset: 0x000857CA
		// (set) Token: 0x060029D8 RID: 10712 RVA: 0x000875B1 File Offset: 0x000857B1
		[Bindable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string SelectedValue
		{
			get
			{
				return base.SelectedValue;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("BulletedList_SelectionNotSupported"));
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x060029D9 RID: 10713 RVA: 0x000875D2 File Offset: 0x000857D2
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return this.TagKeyInternal;
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x060029DA RID: 10714 RVA: 0x000875DC File Offset: 0x000857DC
		internal HtmlTextWriterTag TagKeyInternal
		{
			get
			{
				switch (this.BulletStyle)
				{
				case BulletStyle.NotSet:
					return HtmlTextWriterTag.Ul;
				case BulletStyle.Numbered:
				case BulletStyle.LowerAlpha:
				case BulletStyle.UpperAlpha:
				case BulletStyle.LowerRoman:
				case BulletStyle.UpperRoman:
					return HtmlTextWriterTag.Ol;
				case BulletStyle.Disc:
				case BulletStyle.Circle:
				case BulletStyle.Square:
					return HtmlTextWriterTag.Ul;
				case BulletStyle.CustomImage:
					return HtmlTextWriterTag.Ul;
				default:
					return HtmlTextWriterTag.Ol;
				}
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x060029DB RID: 10715 RVA: 0x00087630 File Offset: 0x00085830
		// (set) Token: 0x060029DC RID: 10716 RVA: 0x000833E9 File Offset: 0x000815E9
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("BulletedList_Target")]
		[TypeConverter(typeof(TargetConverter))]
		public virtual string Target
		{
			get
			{
				object obj = this.ViewState["Target"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x060029DD RID: 10717 RVA: 0x0008765D File Offset: 0x0008585D
		// (set) Token: 0x060029DE RID: 10718 RVA: 0x00087665 File Offset: 0x00085865
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("BulletedList_TextNotSupported"));
			}
		}

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x060029DF RID: 10719 RVA: 0x00087676 File Offset: 0x00085876
		// (remove) Token: 0x060029E0 RID: 10720 RVA: 0x00087689 File Offset: 0x00085889
		[WebCategory("Action")]
		[WebSysDescription("BulletedList_OnClick")]
		public event BulletedListEventHandler Click
		{
			add
			{
				base.Events.AddHandler(BulletedList.EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(BulletedList.EventClick, value);
			}
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x0008769C File Offset: 0x0008589C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			bool flag = false;
			switch (this.BulletStyle)
			{
			case BulletStyle.Numbered:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "decimal");
				flag = true;
				break;
			case BulletStyle.LowerAlpha:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "lower-alpha");
				flag = true;
				break;
			case BulletStyle.UpperAlpha:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "upper-alpha");
				flag = true;
				break;
			case BulletStyle.LowerRoman:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "lower-roman");
				flag = true;
				break;
			case BulletStyle.UpperRoman:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "upper-roman");
				flag = true;
				break;
			case BulletStyle.Disc:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "disc");
				break;
			case BulletStyle.Circle:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "circle");
				break;
			case BulletStyle.Square:
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleType, "square");
				break;
			case BulletStyle.CustomImage:
			{
				string str = base.ResolveClientUrl(this.BulletImageUrl);
				writer.AddStyleAttribute(HtmlTextWriterStyle.ListStyleImage, "url(" + HttpUtility.UrlPathEncode(str) + ")");
				break;
			}
			}
			int firstBulletNumber = this.FirstBulletNumber;
			if (flag && firstBulletNumber != 1)
			{
				writer.AddAttribute("start", firstBulletNumber.ToString(CultureInfo.InvariantCulture));
			}
			base.AddAttributesToRender(writer);
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x000877C4 File Offset: 0x000859C4
		private string GetPostBackEventReference(string eventArgument)
		{
			if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
			{
				return "javascript:" + Util.GetClientValidatedPostback(this, this.ValidationGroup, eventArgument);
			}
			return this.Page.ClientScript.GetPostBackClientHyperlink(this, eventArgument, true);
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x00087820 File Offset: 0x00085A20
		protected virtual void OnClick(BulletedListEventArgs e)
		{
			BulletedListEventHandler bulletedListEventHandler = (BulletedListEventHandler)base.Events[BulletedList.EventClick];
			if (bulletedListEventHandler != null)
			{
				bulletedListEventHandler(this, e);
			}
		}

		// Token: 0x060029E4 RID: 10724 RVA: 0x00087850 File Offset: 0x00085A50
		protected virtual void RenderBulletText(ListItem item, int index, HtmlTextWriter writer)
		{
			switch (this.DisplayMode)
			{
			case BulletedListDisplayMode.Text:
				if (!item.Enabled)
				{
					this.RenderDisabledAttributeHelper(writer, false);
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				HttpUtility.HtmlEncode(item.Text, writer);
				if (!item.Enabled)
				{
					writer.RenderEndTag();
					return;
				}
				break;
			case BulletedListDisplayMode.HyperLink:
				if (this._cachedIsEnabled && item.Enabled)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Href, base.ResolveClientUrl(item.Value));
					string target = this.Target;
					if (!string.IsNullOrEmpty(target))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Target, this.Target);
					}
				}
				else
				{
					this.RenderDisabledAttributeHelper(writer, item.Enabled);
				}
				this.RenderAccessKey(writer, this.AccessKey);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				HttpUtility.HtmlEncode(item.Text, writer);
				writer.RenderEndTag();
				return;
			case BulletedListDisplayMode.LinkButton:
				if (this._cachedIsEnabled && item.Enabled)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Href, this.GetPostBackEventReference(index.ToString(CultureInfo.InvariantCulture)));
				}
				else
				{
					this.RenderDisabledAttributeHelper(writer, item.Enabled);
				}
				this.RenderAccessKey(writer, this.AccessKey);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				HttpUtility.HtmlEncode(item.Text, writer);
				writer.RenderEndTag();
				break;
			default:
				return;
			}
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x00087983 File Offset: 0x00085B83
		private void RenderDisabledAttributeHelper(HtmlTextWriter writer, bool isItemEnabled)
		{
			if (this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
				return;
			}
			if (!isItemEnabled && !string.IsNullOrEmpty(WebControl.DisabledCssClass))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, WebControl.DisabledCssClass);
			}
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x000879B8 File Offset: 0x00085BB8
		internal void RenderAccessKey(HtmlTextWriter writer, string AccessKey)
		{
			if (AccessKey.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, AccessKey);
			}
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000879D8 File Offset: 0x00085BD8
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Items.Count == 0 && !this.RenderWhenDataEmpty)
			{
				return;
			}
			base.Render(writer);
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000879F8 File Offset: 0x00085BF8
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			this._cachedIsEnabled = base.IsEnabled;
			if (this._itemCount == -1)
			{
				for (int i = 0; i < this.Items.Count; i++)
				{
					this.Items[i].RenderAttributes(writer);
					writer.RenderBeginTag(HtmlTextWriterTag.Li);
					this.RenderBulletText(this.Items[i], i, writer);
					writer.RenderEndTag();
				}
				return;
			}
			for (int j = this._firstItem; j < this._firstItem + this._itemCount; j++)
			{
				this.Items[j].RenderAttributes(writer);
				writer.RenderBeginTag(HtmlTextWriterTag.Li);
				this.RenderBulletText(this.Items[j], j, writer);
				writer.RenderEndTag();
			}
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x00087AB6 File Offset: 0x00085CB6
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnClick(new BulletedListEventArgs(int.Parse(eventArgument, CultureInfo.InvariantCulture)));
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x00087AF4 File Offset: 0x00085CF4
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x04001E7C RID: 7804
		private static readonly object EventClick = new object();

		// Token: 0x04001E7D RID: 7805
		private bool _cachedIsEnabled;

		// Token: 0x04001E7E RID: 7806
		private int _firstItem;

		// Token: 0x04001E7F RID: 7807
		private int _itemCount;
	}
}
