using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000451 RID: 1105
	[ControlBuilder(typeof(LinkButtonControlBuilder))]
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("Click")]
	[DefaultProperty("Text")]
	[ToolboxData("<{0}:LinkButton runat=\"server\">LinkButton</{0}:LinkButton>")]
	[Designer("System.Web.UI.Design.WebControls.LinkButtonDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(false)]
	[SupportsEventValidation]
	public class LinkButton : WebControl, IButtonControl, IPostBackEventHandler
	{
		// Token: 0x0600353D RID: 13629 RVA: 0x000A9B16 File Offset: 0x000A7D16
		public LinkButton() : base(HtmlTextWriterTag.A)
		{
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x0600353E RID: 13630 RVA: 0x000AC7E8 File Offset: 0x000AA9E8
		// (set) Token: 0x0600353F RID: 13631 RVA: 0x00087B85 File Offset: 0x00085D85
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("WebControl_CommandName")]
		public string CommandName
		{
			get
			{
				string text = (string)this.ViewState["CommandName"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CommandName"] = value;
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06003540 RID: 13632 RVA: 0x000AC818 File Offset: 0x000AAA18
		// (set) Token: 0x06003541 RID: 13633 RVA: 0x00087BC5 File Offset: 0x00085DC5
		[Bindable(true)]
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("WebControl_CommandArgument")]
		public string CommandArgument
		{
			get
			{
				string text = (string)this.ViewState["CommandArgument"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CommandArgument"] = value;
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x000AC848 File Offset: 0x000AAA48
		// (set) Token: 0x06003543 RID: 13635 RVA: 0x0007E079 File Offset: 0x0007C279
		[DefaultValue(true)]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Button_CausesValidation")]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = this.ViewState["CausesValidation"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["CausesValidation"] = value;
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06003544 RID: 13636 RVA: 0x000AC874 File Offset: 0x000AAA74
		// (set) Token: 0x06003545 RID: 13637 RVA: 0x00087C05 File Offset: 0x00085E05
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Behavior")]
		[WebSysDescription("Button_OnClientClick")]
		public virtual string OnClientClick
		{
			get
			{
				string text = (string)this.ViewState["OnClientClick"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["OnClientClick"] = value;
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06003546 RID: 13638 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06003547 RID: 13639 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override bool RequiresLegacyRendering
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06003548 RID: 13640 RVA: 0x000AC8A4 File Offset: 0x000AAAA4
		// (set) Token: 0x06003549 RID: 13641 RVA: 0x000A9C8D File Offset: 0x000A7E8D
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("LinkButton_Text")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (this.HasControls())
				{
					this.Controls.Clear();
				}
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x0600354A RID: 13642 RVA: 0x000AC8D4 File Offset: 0x000AAAD4
		// (set) Token: 0x0600354B RID: 13643 RVA: 0x00087C45 File Offset: 0x00085E45
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[UrlProperty("*.aspx")]
		[WebCategory("Behavior")]
		[WebSysDescription("Button_PostBackUrl")]
		public virtual string PostBackUrl
		{
			get
			{
				string text = (string)this.ViewState["PostBackUrl"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["PostBackUrl"] = value;
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x0600354C RID: 13644 RVA: 0x000AC904 File Offset: 0x000AAB04
		// (set) Token: 0x0600354D RID: 13645 RVA: 0x0007E1A9 File Offset: 0x0007C3A9
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("PostBackControl_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				string text = (string)this.ViewState["ValidationGroup"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ValidationGroup"] = value;
			}
		}

		// Token: 0x140000AE RID: 174
		// (add) Token: 0x0600354E RID: 13646 RVA: 0x000AC931 File Offset: 0x000AAB31
		// (remove) Token: 0x0600354F RID: 13647 RVA: 0x000AC944 File Offset: 0x000AAB44
		[WebCategory("Action")]
		[WebSysDescription("LinkButton_OnClick")]
		public event EventHandler Click
		{
			add
			{
				base.Events.AddHandler(LinkButton.EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(LinkButton.EventClick, value);
			}
		}

		// Token: 0x140000AF RID: 175
		// (add) Token: 0x06003550 RID: 13648 RVA: 0x000AC957 File Offset: 0x000AAB57
		// (remove) Token: 0x06003551 RID: 13649 RVA: 0x000AC96A File Offset: 0x000AAB6A
		[WebCategory("Action")]
		[WebSysDescription("Button_OnCommand")]
		public event CommandEventHandler Command
		{
			add
			{
				base.Events.AddHandler(LinkButton.EventCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(LinkButton.EventCommand, value);
			}
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x000AC980 File Offset: 0x000AAB80
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			string text = Util.EnsureEndWithSemiColon(this.OnClientClick);
			if (base.HasAttributes)
			{
				string text2 = base.Attributes["onclick"];
				if (text2 != null)
				{
					text += Util.EnsureEndWithSemiColon(text2);
					base.Attributes.Remove("onclick");
				}
			}
			if (text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, text);
			}
			bool isEnabled = base.IsEnabled;
			if (this.Enabled && !isEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			base.AddAttributesToRender(writer);
			if (isEnabled && this.Page != null)
			{
				PostBackOptions postBackOptions = this.GetPostBackOptions();
				string value = null;
				if (postBackOptions != null)
				{
					value = this.Page.ClientScript.GetPostBackEventReference(postBackOptions, true);
				}
				if (string.IsNullOrEmpty(value))
				{
					value = "javascript:void(0)";
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
			}
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x000ACA6C File Offset: 0x000AAC6C
		protected override void AddParsedSubObject(object obj)
		{
			if (this.HasControls())
			{
				base.AddParsedSubObject(obj);
				return;
			}
			if (obj is LiteralControl)
			{
				if (this._textSetByAddParsedSubObject)
				{
					this.Text += ((LiteralControl)obj).Text;
				}
				else
				{
					this.Text = ((LiteralControl)obj).Text;
				}
				this._textSetByAddParsedSubObject = true;
				return;
			}
			string text = this.Text;
			if (text.Length != 0)
			{
				this.Text = string.Empty;
				base.AddParsedSubObject(new LiteralControl(text));
			}
			base.AddParsedSubObject(obj);
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x000ACB00 File Offset: 0x000AAD00
		protected virtual PostBackOptions GetPostBackOptions()
		{
			PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
			postBackOptions.RequiresJavaScriptProtocol = true;
			if (!string.IsNullOrEmpty(this.PostBackUrl))
			{
				postBackOptions.ActionUrl = HttpUtility.UrlPathEncode(base.ResolveClientUrl(this.PostBackUrl));
				if (!base.DesignMode && this.Page != null && string.Equals(this.Page.Request.Browser.Browser, "IE", StringComparison.OrdinalIgnoreCase))
				{
					postBackOptions.ActionUrl = Util.QuoteJScriptString(postBackOptions.ActionUrl, true);
				}
			}
			if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
			{
				postBackOptions.PerformValidation = true;
				postBackOptions.ValidationGroup = this.ValidationGroup;
			}
			return postBackOptions;
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x000ACBC0 File Offset: 0x000AADC0
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				base.LoadViewState(savedState);
				string text = (string)this.ViewState["Text"];
				if (text != null && this.HasControls())
				{
					this.Controls.Clear();
				}
			}
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x000ACC04 File Offset: 0x000AAE04
		protected virtual void OnClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[LinkButton.EventClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06003557 RID: 13655 RVA: 0x000ACC34 File Offset: 0x000AAE34
		protected virtual void OnCommand(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = (CommandEventHandler)base.Events[LinkButton.EventCommand];
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
			base.RaiseBubbleEvent(this, e);
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x000ACC6A File Offset: 0x000AAE6A
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x000ACC74 File Offset: 0x000AAE74
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnClick(EventArgs.Empty);
			this.OnCommand(new CommandEventArgs(this.CommandName, this.CommandArgument));
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x000ACCCC File Offset: 0x000AAECC
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && this.Enabled)
			{
				this.Page.RegisterPostBackScript();
				if ((this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0) || !string.IsNullOrEmpty(this.PostBackUrl))
				{
					this.Page.RegisterWebFormsScript();
				}
			}
		}

		// Token: 0x0600355B RID: 13659 RVA: 0x000ACD34 File Offset: 0x000AAF34
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (base.HasRenderingData())
			{
				base.RenderContents(writer);
				return;
			}
			writer.Write(this.Text);
		}

		// Token: 0x040021B9 RID: 8633
		private bool _textSetByAddParsedSubObject;

		// Token: 0x040021BA RID: 8634
		private static readonly object EventClick = new object();

		// Token: 0x040021BB RID: 8635
		private static readonly object EventCommand = new object();
	}
}
