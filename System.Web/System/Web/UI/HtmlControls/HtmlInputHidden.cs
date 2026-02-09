using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200034F RID: 847
	[DefaultEvent("ServerChange")]
	[SupportsEventValidation]
	public class HtmlInputHidden : HtmlInputControl, IPostBackDataHandler
	{
		// Token: 0x060026FA RID: 9978 RVA: 0x0007F43F File Offset: 0x0007D63F
		public HtmlInputHidden() : base("hidden")
		{
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x060026FB RID: 9979 RVA: 0x0007F44C File Offset: 0x0007D64C
		// (remove) Token: 0x060026FC RID: 9980 RVA: 0x0007F45F File Offset: 0x0007D65F
		[WebCategory("Action")]
		[WebSysDescription("HtmlInputHidden_OnServerChange")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputHidden.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputHidden.EventServerChange, value);
			}
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x0007F474 File Offset: 0x0007D674
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputHidden.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x0007F4A4 File Offset: 0x0007D6A4
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!base.Disabled)
			{
				if (base.Events[HtmlInputHidden.EventServerChange] == null)
				{
					this.ViewState.SetItemDirty("value", false);
				}
				if (this.Page != null)
				{
					this.Page.RegisterEnabledControl(this);
				}
			}
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x0007F4F7 File Offset: 0x0007D6F7
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x0007F504 File Offset: 0x0007D704
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string value = this.Value;
			string value2 = postCollection.GetValues(postDataKey)[0];
			if (!value.Equals(value2))
			{
				base.ValidateEvent(postDataKey);
				this.Value = value2;
				return true;
			}
			return false;
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x0007F12A File Offset: 0x0007D32A
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.RenderAttributes(writer);
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.RenderedNameAttribute);
			}
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x0007F53C File Offset: 0x0007D73C
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x0007F544 File Offset: 0x0007D744
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DC6 RID: 7622
		private static readonly object EventServerChange = new object();
	}
}
