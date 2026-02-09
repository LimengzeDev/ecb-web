using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200034B RID: 843
	[DefaultEvent("ServerClick")]
	[SupportsEventValidation]
	public class HtmlInputButton : HtmlInputControl, IPostBackEventHandler
	{
		// Token: 0x060026C7 RID: 9927 RVA: 0x0007EE02 File Offset: 0x0007D002
		public HtmlInputButton() : base("button")
		{
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x0007DF59 File Offset: 0x0007C159
		public HtmlInputButton(string type) : base(type)
		{
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x060026C9 RID: 9929 RVA: 0x0007EE10 File Offset: 0x0007D010
		// (set) Token: 0x060026CA RID: 9930 RVA: 0x0007E079 File Offset: 0x0007C279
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

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x0007EE3C File Offset: 0x0007D03C
		// (set) Token: 0x060026CC RID: 9932 RVA: 0x0007E1A9 File Offset: 0x0007C3A9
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

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x060026CD RID: 9933 RVA: 0x0007EE69 File Offset: 0x0007D069
		// (remove) Token: 0x060026CE RID: 9934 RVA: 0x0007EE7C File Offset: 0x0007D07C
		[WebCategory("Action")]
		[WebSysDescription("HtmlControl_OnServerClick")]
		public event EventHandler ServerClick
		{
			add
			{
				base.Events.AddHandler(HtmlInputButton.EventServerClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputButton.EventServerClick, value);
			}
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x0007EE8F File Offset: 0x0007D08F
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && base.Events[HtmlInputButton.EventServerClick] != null)
			{
				this.Page.RegisterPostBackScript();
			}
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x0007EEBD File Offset: 0x0007D0BD
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			this.RenderAttributesInternal(writer);
			base.RenderAttributes(writer);
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x0007EED0 File Offset: 0x0007D0D0
		internal virtual void RenderAttributesInternal(HtmlTextWriter writer)
		{
			bool flag = base.Events[HtmlInputButton.EventServerClick] != null;
			if (this.Page != null)
			{
				if (flag)
				{
					Util.WriteOnClickAttribute(writer, this, false, flag, this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0, this.ValidationGroup);
					return;
				}
				this.Page.ClientScript.RegisterForEventValidation(this.UniqueID);
			}
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x0007EF48 File Offset: 0x0007D148
		protected virtual void OnServerClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputButton.EventServerClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x0007EF76 File Offset: 0x0007D176
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x0007EF7F File Offset: 0x0007D17F
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnServerClick(EventArgs.Empty);
		}

		// Token: 0x04001DC3 RID: 7619
		private static readonly object EventServerClick = new object();
	}
}
