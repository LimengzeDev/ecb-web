using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000442 RID: 1090
	[DefaultEvent("Click")]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class ImageButton : Image, IPostBackDataHandler, IPostBackEventHandler, IButtonControl
	{
		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x060034AA RID: 13482 RVA: 0x000AAFF0 File Offset: 0x000A91F0
		// (set) Token: 0x060034AB RID: 13483 RVA: 0x00087B85 File Offset: 0x00085D85
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("WebControl_CommandName")]
		[Themeable(false)]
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

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x060034AC RID: 13484 RVA: 0x000AB020 File Offset: 0x000A9220
		// (set) Token: 0x060034AD RID: 13485 RVA: 0x00087BC5 File Offset: 0x00085DC5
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

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x060034AE RID: 13486 RVA: 0x000AB050 File Offset: 0x000A9250
		// (set) Token: 0x060034AF RID: 13487 RVA: 0x0007E079 File Offset: 0x0007C279
		[Themeable(false)]
		[DefaultValue(true)]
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

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x060034B0 RID: 13488 RVA: 0x000AB079 File Offset: 0x000A9279
		// (set) Token: 0x060034B1 RID: 13489 RVA: 0x000AB081 File Offset: 0x000A9281
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("WebControl_Enabled")]
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x060034B2 RID: 13490 RVA: 0x000AB08A File Offset: 0x000A928A
		// (set) Token: 0x060034B3 RID: 13491 RVA: 0x000AB092 File Offset: 0x000A9292
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool GenerateEmptyAlternateText
		{
			get
			{
				return base.GenerateEmptyAlternateText;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("Property_Set_Not_Supported", new object[]
				{
					"GenerateEmptyAlternateText",
					base.GetType().ToString()
				}));
			}
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x060034B4 RID: 13492 RVA: 0x000AB0C0 File Offset: 0x000A92C0
		// (set) Token: 0x060034B5 RID: 13493 RVA: 0x00087C05 File Offset: 0x00085E05
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("Button_OnClientClick")]
		[Themeable(false)]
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

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x060034B6 RID: 13494 RVA: 0x000AB0F0 File Offset: 0x000A92F0
		// (set) Token: 0x060034B7 RID: 13495 RVA: 0x00087C45 File Offset: 0x00085E45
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

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x060034B8 RID: 13496 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x060034B9 RID: 13497 RVA: 0x000AB11D File Offset: 0x000A931D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Input;
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x060034BA RID: 13498 RVA: 0x000AB124 File Offset: 0x000A9324
		// (set) Token: 0x060034BB RID: 13499 RVA: 0x0007E1A9 File Offset: 0x0007C3A9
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

		// Token: 0x140000A8 RID: 168
		// (add) Token: 0x060034BC RID: 13500 RVA: 0x000AB151 File Offset: 0x000A9351
		// (remove) Token: 0x060034BD RID: 13501 RVA: 0x000AB164 File Offset: 0x000A9364
		[WebCategory("Action")]
		[WebSysDescription("ImageButton_OnClick")]
		public event ImageClickEventHandler Click
		{
			add
			{
				base.Events.AddHandler(ImageButton.EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ImageButton.EventClick, value);
			}
		}

		// Token: 0x140000A9 RID: 169
		// (add) Token: 0x060034BE RID: 13502 RVA: 0x000AB177 File Offset: 0x000A9377
		// (remove) Token: 0x060034BF RID: 13503 RVA: 0x000AB18A File Offset: 0x000A938A
		event EventHandler IButtonControl.Click
		{
			add
			{
				base.Events.AddHandler(ImageButton.EventButtonClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ImageButton.EventButtonClick, value);
			}
		}

		// Token: 0x140000AA RID: 170
		// (add) Token: 0x060034C0 RID: 13504 RVA: 0x000AB19D File Offset: 0x000A939D
		// (remove) Token: 0x060034C1 RID: 13505 RVA: 0x000AB1B0 File Offset: 0x000A93B0
		[WebCategory("Action")]
		[WebSysDescription("ImageButton_OnCommand")]
		public event CommandEventHandler Command
		{
			add
			{
				base.Events.AddHandler(ImageButton.EventCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(ImageButton.EventCommand, value);
			}
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x000AB1C4 File Offset: 0x000A93C4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			Page page = this.Page;
			if (page != null)
			{
				page.VerifyRenderingInServerForm(this);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "image");
			string uniqueID = this.UniqueID;
			PostBackOptions postBackOptions = this.GetPostBackOptions();
			if (uniqueID != null && (postBackOptions == null || postBackOptions.TargetControl == this))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			bool isEnabled = base.IsEnabled;
			string text = string.Empty;
			if (isEnabled)
			{
				text = Util.EnsureEndWithSemiColon(this.OnClientClick);
				if (base.HasAttributes)
				{
					string text2 = base.Attributes["onclick"];
					if (text2 != null)
					{
						text += Util.EnsureEndWithSemiColon(text2);
						base.Attributes.Remove("onclick");
					}
				}
			}
			if (this.Enabled && !isEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			base.AddAttributesToRender(writer);
			if (page != null && postBackOptions != null)
			{
				page.ClientScript.RegisterForEventValidation(postBackOptions);
				if (isEnabled)
				{
					string postBackEventReference = page.ClientScript.GetPostBackEventReference(postBackOptions, false);
					if (!string.IsNullOrEmpty(postBackEventReference))
					{
						text = Util.MergeScript(text, postBackEventReference);
						if (postBackOptions.ClientSubmit)
						{
							text = Util.EnsureEndWithSemiColon(text) + "return false;";
						}
					}
				}
			}
			if (text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, text);
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute("language", "javascript", false);
				}
			}
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x000AB318 File Offset: 0x000A9518
		protected virtual PostBackOptions GetPostBackOptions()
		{
			PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
			postBackOptions.ClientSubmit = false;
			if (!string.IsNullOrEmpty(this.PostBackUrl))
			{
				postBackOptions.ActionUrl = HttpUtility.UrlPathEncode(base.ResolveClientUrl(this.PostBackUrl));
			}
			if (this.CausesValidation && this.Page != null && this.Page.GetValidators(this.ValidationGroup).Count > 0)
			{
				postBackOptions.PerformValidation = true;
				postBackOptions.ValidationGroup = this.ValidationGroup;
			}
			return postBackOptions;
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x000AB399 File Offset: 0x000A9599
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x000AB3A4 File Offset: 0x000A95A4
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string uniqueID = this.UniqueID;
			string text = postCollection[uniqueID + ".x"];
			string text2 = postCollection[uniqueID + ".y"];
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				this.xRaw = ImageButton.ReadPositionFromPost(text);
				this.yRaw = ImageButton.ReadPositionFromPost(text2);
				this.x = (int)this.xRaw;
				this.y = (int)this.yRaw;
				if (this.Page != null)
				{
					this.Page.RegisterRequiresRaiseEvent(this);
				}
			}
			return false;
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x000AB434 File Offset: 0x000A9634
		internal static double ReadPositionFromPost(string requestValue)
		{
			double result;
			if (HttpUtility.TryParseCoordinates(requestValue, out result))
			{
				return result;
			}
			return 0.0;
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x000AB458 File Offset: 0x000A9658
		protected virtual void OnClick(ImageClickEventArgs e)
		{
			ImageClickEventHandler imageClickEventHandler = (ImageClickEventHandler)base.Events[ImageButton.EventClick];
			if (imageClickEventHandler != null)
			{
				imageClickEventHandler(this, e);
			}
			EventHandler eventHandler = (EventHandler)base.Events[ImageButton.EventButtonClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x000AB4A8 File Offset: 0x000A96A8
		protected virtual void OnCommand(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = (CommandEventHandler)base.Events[ImageButton.EventCommand];
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
			base.RaiseBubbleEvent(this, e);
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x000AB4E0 File Offset: 0x000A96E0
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null)
			{
				this.Page.RegisterRequiresPostBack(this);
				if (base.IsEnabled && ((this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0) || !string.IsNullOrEmpty(this.PostBackUrl)))
				{
					this.Page.RegisterWebFormsScript();
				}
			}
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x000AB549 File Offset: 0x000A9749
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x000AB554 File Offset: 0x000A9754
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnClick(new ImageClickEventArgs(this.x, this.y, this.xRaw, this.yRaw));
			this.OnCommand(new CommandEventArgs(this.CommandName, this.CommandArgument));
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x000AB5C1 File Offset: 0x000A97C1
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x060034CE RID: 13518 RVA: 0x000AB5C9 File Offset: 0x000A97C9
		// (set) Token: 0x060034CF RID: 13519 RVA: 0x000AB5D1 File Offset: 0x000A97D1
		string IButtonControl.Text
		{
			get
			{
				return this.Text;
			}
			set
			{
				this.Text = value;
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x060034D0 RID: 13520 RVA: 0x000AB5DA File Offset: 0x000A97DA
		// (set) Token: 0x060034D1 RID: 13521 RVA: 0x000AB5E2 File Offset: 0x000A97E2
		protected virtual string Text
		{
			get
			{
				return this.AlternateText;
			}
			set
			{
				this.AlternateText = value;
			}
		}

		// Token: 0x040021A7 RID: 8615
		private static readonly object EventClick = new object();

		// Token: 0x040021A8 RID: 8616
		private static readonly object EventButtonClick = new object();

		// Token: 0x040021A9 RID: 8617
		private static readonly object EventCommand = new object();

		// Token: 0x040021AA RID: 8618
		private int x;

		// Token: 0x040021AB RID: 8619
		private int y;

		// Token: 0x040021AC RID: 8620
		private double xRaw;

		// Token: 0x040021AD RID: 8621
		private double yRaw;
	}
}
