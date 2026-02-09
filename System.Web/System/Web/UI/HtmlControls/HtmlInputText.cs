using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000355 RID: 853
	[DefaultEvent("ServerChange")]
	[SupportsEventValidation]
	[ValidationProperty("Value")]
	public class HtmlInputText : HtmlInputControl, IPostBackDataHandler
	{
		// Token: 0x0600273F RID: 10047 RVA: 0x0007DF4C File Offset: 0x0007C14C
		public HtmlInputText() : base("text")
		{
		}

		// Token: 0x06002740 RID: 10048 RVA: 0x0007DF59 File Offset: 0x0007C159
		public HtmlInputText(string type) : base(type)
		{
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06002741 RID: 10049 RVA: 0x0007FBA4 File Offset: 0x0007DDA4
		// (set) Token: 0x06002742 RID: 10050 RVA: 0x0007F32A File Offset: 0x0007D52A
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int MaxLength
		{
			get
			{
				string text = (string)this.ViewState["maxlength"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["maxlength"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x0007FBD8 File Offset: 0x0007DDD8
		// (set) Token: 0x06002744 RID: 10052 RVA: 0x0007F38E File Offset: 0x0007D58E
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Size
		{
			get
			{
				string text = base.Attributes["size"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["size"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x0007FC08 File Offset: 0x0007DE08
		// (set) Token: 0x06002746 RID: 10054 RVA: 0x0007F1D0 File Offset: 0x0007D3D0
		public override string Value
		{
			get
			{
				string text = base.Attributes["value"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["value"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06002747 RID: 10055 RVA: 0x0007FC30 File Offset: 0x0007DE30
		// (remove) Token: 0x06002748 RID: 10056 RVA: 0x0007FC43 File Offset: 0x0007DE43
		[WebCategory("Action")]
		[WebSysDescription("HtmlInputText_ServerChange")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputText.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputText.EventServerChange, value);
			}
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x0007FC58 File Offset: 0x0007DE58
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputText.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x0007FC88 File Offset: 0x0007DE88
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			bool disabled = base.Disabled;
			if (!disabled && this.Page != null)
			{
				this.Page.RegisterEnabledControl(this);
			}
			if ((!disabled && base.Events[HtmlInputText.EventServerChange] == null) || base.Type.Equals("password", StringComparison.OrdinalIgnoreCase))
			{
				this.ViewState.SetItemDirty("value", false);
			}
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x0007F12A File Offset: 0x0007D32A
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.RenderAttributes(writer);
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.RenderedNameAttribute);
			}
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x0007FCF3 File Offset: 0x0007DEF3
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x0007FD00 File Offset: 0x0007DF00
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

		// Token: 0x0600274E RID: 10062 RVA: 0x0007FD38 File Offset: 0x0007DF38
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0600274F RID: 10063 RVA: 0x0007FD40 File Offset: 0x0007DF40
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DCC RID: 7628
		private static readonly object EventServerChange = new object();
	}
}
