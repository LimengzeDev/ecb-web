using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000340 RID: 832
	[DefaultEvent("ServerChange")]
	[ValidationProperty("Value")]
	public class HtmlInputGenericControl : HtmlInputControl, IPostBackDataHandler
	{
		// Token: 0x06002653 RID: 9811 RVA: 0x0007DF4C File Offset: 0x0007C14C
		public HtmlInputGenericControl() : base("text")
		{
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x0007DF59 File Offset: 0x0007C159
		public HtmlInputGenericControl(string type) : base(type)
		{
		}

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06002655 RID: 9813 RVA: 0x0007DF62 File Offset: 0x0007C162
		// (remove) Token: 0x06002656 RID: 9814 RVA: 0x0007DF75 File Offset: 0x0007C175
		[WebCategory("Action")]
		[WebSysDescription("HtmlInputText_ServerChange")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputGenericControl.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputGenericControl.EventServerChange, value);
			}
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x0007DF88 File Offset: 0x0007C188
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputGenericControl.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x0007DFB6 File Offset: 0x0007C1B6
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!base.Disabled && this.Page != null)
			{
				this.Page.RegisterEnabledControl(this);
			}
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x0007DFDB File Offset: 0x0007C1DB
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x0007DFE8 File Offset: 0x0007C1E8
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

		// Token: 0x0600265B RID: 9819 RVA: 0x0007E020 File Offset: 0x0007C220
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x0007E028 File Offset: 0x0007C228
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DB4 RID: 7604
		private static readonly object EventServerChange = new object();
	}
}
