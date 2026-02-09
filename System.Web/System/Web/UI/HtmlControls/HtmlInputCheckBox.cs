using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200034C RID: 844
	[DefaultEvent("ServerChange")]
	[SupportsEventValidation]
	public class HtmlInputCheckBox : HtmlInputControl, IPostBackDataHandler
	{
		// Token: 0x060026D6 RID: 9942 RVA: 0x0007EFBE File Offset: 0x0007D1BE
		public HtmlInputCheckBox() : base("checkbox")
		{
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x060026D7 RID: 9943 RVA: 0x0007EFCC File Offset: 0x0007D1CC
		// (set) Token: 0x060026D8 RID: 9944 RVA: 0x0007EFFA File Offset: 0x0007D1FA
		[WebCategory("Default")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(MinimizableAttributeTypeConverter))]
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

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x060026D9 RID: 9945 RVA: 0x0007F026 File Offset: 0x0007D226
		// (remove) Token: 0x060026DA RID: 9946 RVA: 0x0007F039 File Offset: 0x0007D239
		[WebCategory("Action")]
		[WebSysDescription("Control_OnServerCheckChanged")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputCheckBox.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputCheckBox.EventServerChange, value);
			}
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x0007F04C File Offset: 0x0007D24C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && !base.Disabled)
			{
				this.Page.RegisterRequiresPostBack(this);
				this.Page.RegisterEnabledControl(this);
			}
			if (base.Events[HtmlInputCheckBox.EventServerChange] == null && !base.Disabled)
			{
				this.ViewState.SetItemDirty("checked", false);
			}
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x0007F0B4 File Offset: 0x0007D2B4
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputCheckBox.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x0007F0E2 File Offset: 0x0007D2E2
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x0007F0EC File Offset: 0x0007D2EC
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string value = postCollection[postDataKey];
			bool flag = !string.IsNullOrEmpty(value);
			bool result = flag != this.Checked;
			this.Checked = flag;
			if (flag)
			{
				base.ValidateEvent(postDataKey);
			}
			return result;
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x0007F12A File Offset: 0x0007D32A
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.RenderAttributes(writer);
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.RenderedNameAttribute);
			}
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x0007F151 File Offset: 0x0007D351
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x0007F159 File Offset: 0x0007D359
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DC4 RID: 7620
		private static readonly object EventServerChange = new object();
	}
}
