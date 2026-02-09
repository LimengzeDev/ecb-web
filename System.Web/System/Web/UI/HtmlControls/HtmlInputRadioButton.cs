using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000352 RID: 850
	[DefaultEvent("ServerChange")]
	[SupportsEventValidation]
	public class HtmlInputRadioButton : HtmlInputControl, IPostBackDataHandler
	{
		// Token: 0x06002721 RID: 10017 RVA: 0x0007F889 File Offset: 0x0007DA89
		public HtmlInputRadioButton() : base("radio")
		{
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06002722 RID: 10018 RVA: 0x0007F898 File Offset: 0x0007DA98
		// (set) Token: 0x06002723 RID: 10019 RVA: 0x0007EFFA File Offset: 0x0007D1FA
		[WebCategory("Default")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Checked
		{
			get
			{
				string text = base.Attributes["checked"];
				return text != null && text.Equals("checked");
			}
			set
			{
				if (value)
				{
					base.Attributes["checked"] = "checked";
					return;
				}
				base.Attributes["checked"] = null;
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06002724 RID: 10020 RVA: 0x0007F8C8 File Offset: 0x0007DAC8
		// (set) Token: 0x06002725 RID: 10021 RVA: 0x0007E0E4 File Offset: 0x0007C2E4
		public override string Name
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

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06002726 RID: 10022 RVA: 0x0007F8F0 File Offset: 0x0007DAF0
		// (set) Token: 0x06002727 RID: 10023 RVA: 0x0007F920 File Offset: 0x0007DB20
		public override string Value
		{
			get
			{
				string text = base.Value;
				if (text.Length != 0)
				{
					return text;
				}
				text = this.ID;
				if (text != null)
				{
					return text;
				}
				return this.UniqueID;
			}
			set
			{
				base.Value = value;
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06002728 RID: 10024 RVA: 0x0007F92C File Offset: 0x0007DB2C
		internal override string RenderedNameAttribute
		{
			get
			{
				string text = base.RenderedNameAttribute;
				string uniqueID = this.UniqueID;
				int num = uniqueID.LastIndexOf(base.IdSeparator);
				if (num >= 0)
				{
					text = uniqueID.Substring(0, num + 1) + text;
				}
				return text;
			}
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06002729 RID: 10025 RVA: 0x0007F96A File Offset: 0x0007DB6A
		// (remove) Token: 0x0600272A RID: 10026 RVA: 0x0007F97D File Offset: 0x0007DB7D
		[WebCategory("Action")]
		[WebSysDescription("Control_OnServerCheckChanged")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputRadioButton.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputRadioButton.EventServerChange, value);
			}
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x0007F990 File Offset: 0x0007DB90
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && !base.Disabled)
			{
				this.Page.RegisterRequiresPostBack(this);
				this.Page.RegisterEnabledControl(this);
			}
			if (base.Events[HtmlInputRadioButton.EventServerChange] == null && !base.Disabled)
			{
				this.ViewState.SetItemDirty("checked", false);
			}
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x0007F9F8 File Offset: 0x0007DBF8
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputRadioButton.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600272D RID: 10029 RVA: 0x0007FA28 File Offset: 0x0007DC28
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.Value, this.RenderedNameAttribute);
			}
			writer.WriteAttribute("value", this.Value);
			base.Attributes.Remove("value");
			base.RenderAttributes(writer);
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x0007FA81 File Offset: 0x0007DC81
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x0007FA8C File Offset: 0x0007DC8C
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.RenderedNameAttribute];
			bool result = false;
			if (text != null && text.Equals(this.Value))
			{
				if (!this.Checked)
				{
					base.ValidateEvent(this.Value, this.RenderedNameAttribute);
					this.Checked = true;
					result = true;
				}
			}
			else if (this.Checked)
			{
				this.Checked = false;
			}
			return result;
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x0007FAEE File Offset: 0x0007DCEE
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x0007FAF6 File Offset: 0x0007DCF6
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DCB RID: 7627
		private static readonly object EventServerChange = new object();
	}
}
