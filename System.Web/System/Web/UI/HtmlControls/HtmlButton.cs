using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000342 RID: 834
	[DefaultEvent("ServerClick")]
	[SupportsEventValidation]
	public class HtmlButton : HtmlContainerControl, IPostBackEventHandler
	{
		// Token: 0x06002674 RID: 9844 RVA: 0x0007E38E File Offset: 0x0007C58E
		public HtmlButton() : base("button")
		{
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06002675 RID: 9845 RVA: 0x0007E39C File Offset: 0x0007C59C
		// (set) Token: 0x06002676 RID: 9846 RVA: 0x0007E079 File Offset: 0x0007C279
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

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06002677 RID: 9847 RVA: 0x0007E3C8 File Offset: 0x0007C5C8
		// (set) Token: 0x06002678 RID: 9848 RVA: 0x0007E1A9 File Offset: 0x0007C3A9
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

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06002679 RID: 9849 RVA: 0x0007E3F5 File Offset: 0x0007C5F5
		// (remove) Token: 0x0600267A RID: 9850 RVA: 0x0007E408 File Offset: 0x0007C608
		[WebCategory("Action")]
		[WebSysDescription("HtmlControl_OnServerClick")]
		public event EventHandler ServerClick
		{
			add
			{
				base.Events.AddHandler(HtmlButton.EventServerClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlButton.EventServerClick, value);
			}
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x0007E41B File Offset: 0x0007C61B
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && base.Events[HtmlButton.EventServerClick] != null)
			{
				this.Page.RegisterPostBackScript();
			}
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x0007E44C File Offset: 0x0007C64C
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			bool flag = base.Events[HtmlButton.EventServerClick] != null;
			if (this.Page != null && flag)
			{
				Util.WriteOnClickAttribute(writer, this, false, true, this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0, this.ValidationGroup);
			}
			base.RenderAttributes(writer);
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x0007E4B4 File Offset: 0x0007C6B4
		protected virtual void OnServerClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlButton.EventServerClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x0007E4E2 File Offset: 0x0007C6E2
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x0007E4EB File Offset: 0x0007C6EB
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnServerClick(EventArgs.Empty);
		}

		// Token: 0x04001DB6 RID: 7606
		private static readonly object EventServerClick = new object();
	}
}
