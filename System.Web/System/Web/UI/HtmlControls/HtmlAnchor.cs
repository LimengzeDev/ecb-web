using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000341 RID: 833
	[DefaultEvent("ServerClick")]
	[SupportsEventValidation]
	public class HtmlAnchor : HtmlContainerControl, IPostBackEventHandler
	{
		// Token: 0x0600265E RID: 9822 RVA: 0x0007E041 File Offset: 0x0007C241
		public HtmlAnchor() : base("a")
		{
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x0600265F RID: 9823 RVA: 0x0007E050 File Offset: 0x0007C250
		// (set) Token: 0x06002660 RID: 9824 RVA: 0x0007E079 File Offset: 0x0007C279
		[WebCategory("Behavior")]
		[DefaultValue(true)]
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

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06002661 RID: 9825 RVA: 0x0007E094 File Offset: 0x0007C294
		// (set) Token: 0x06002662 RID: 9826 RVA: 0x0007DD18 File Offset: 0x0007BF18
		[WebCategory("Navigation")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string HRef
		{
			get
			{
				string text = base.Attributes["href"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["href"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06002663 RID: 9827 RVA: 0x0007E0BC File Offset: 0x0007C2BC
		// (set) Token: 0x06002664 RID: 9828 RVA: 0x0007E0E4 File Offset: 0x0007C2E4
		[WebCategory("Navigation")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Name
		{
			get
			{
				string text = base.Attributes["name"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["name"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06002665 RID: 9829 RVA: 0x0007E0FC File Offset: 0x0007C2FC
		// (set) Token: 0x06002666 RID: 9830 RVA: 0x0007E124 File Offset: 0x0007C324
		[WebCategory("Navigation")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Target
		{
			get
			{
				string text = base.Attributes["target"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["target"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06002667 RID: 9831 RVA: 0x0007E13C File Offset: 0x0007C33C
		// (set) Token: 0x06002668 RID: 9832 RVA: 0x0007E164 File Offset: 0x0007C364
		[WebCategory("Appearance")]
		[Localizable(true)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Title
		{
			get
			{
				string text = base.Attributes["title"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["title"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06002669 RID: 9833 RVA: 0x0007E17C File Offset: 0x0007C37C
		// (set) Token: 0x0600266A RID: 9834 RVA: 0x0007E1A9 File Offset: 0x0007C3A9
		[WebCategory("Behavior")]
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

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x0600266B RID: 9835 RVA: 0x0007E1BC File Offset: 0x0007C3BC
		// (remove) Token: 0x0600266C RID: 9836 RVA: 0x0007E1CF File Offset: 0x0007C3CF
		[WebCategory("Action")]
		[WebSysDescription("HtmlControl_OnServerClick")]
		public event EventHandler ServerClick
		{
			add
			{
				base.Events.AddHandler(HtmlAnchor.EventServerClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlAnchor.EventServerClick, value);
			}
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x0007E1E4 File Offset: 0x0007C3E4
		private PostBackOptions GetPostBackOptions()
		{
			PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
			postBackOptions.RequiresJavaScriptProtocol = true;
			if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
			{
				postBackOptions.PerformValidation = true;
				postBackOptions.ValidationGroup = this.ValidationGroup;
			}
			return postBackOptions;
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x0007E23C File Offset: 0x0007C43C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && base.Events[HtmlAnchor.EventServerClick] != null)
			{
				this.Page.RegisterPostBackScript();
				if (this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0)
				{
					this.Page.RegisterWebFormsScript();
				}
			}
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x0007E2A4 File Offset: 0x0007C4A4
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			if (base.Events[HtmlAnchor.EventServerClick] != null)
			{
				base.Attributes.Remove("href");
				base.RenderAttributes(writer);
				PostBackOptions postBackOptions = this.GetPostBackOptions();
				string postBackEventReference = this.Page.ClientScript.GetPostBackEventReference(postBackOptions, true);
				writer.WriteAttribute("href", postBackEventReference, true);
				return;
			}
			base.PreProcessRelativeReferenceAttribute(writer, "href");
			base.RenderAttributes(writer);
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x0007E318 File Offset: 0x0007C518
		protected virtual void OnServerClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlAnchor.EventServerClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x0007E346 File Offset: 0x0007C546
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x0007E34F File Offset: 0x0007C54F
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnServerClick(EventArgs.Empty);
		}

		// Token: 0x04001DB5 RID: 7605
		private static readonly object EventServerClick = new object();
	}
}
