using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200035F RID: 863
	[DefaultEvent("ServerChange")]
	[SupportsEventValidation]
	[ValidationProperty("Value")]
	public class HtmlTextArea : HtmlContainerControl, IPostBackDataHandler
	{
		// Token: 0x060027F8 RID: 10232 RVA: 0x000814B8 File Offset: 0x0007F6B8
		public HtmlTextArea() : base("textarea")
		{
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x060027F9 RID: 10233 RVA: 0x000814C8 File Offset: 0x0007F6C8
		// (set) Token: 0x060027FA RID: 10234 RVA: 0x000814F6 File Offset: 0x0007F6F6
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Cols
		{
			get
			{
				string text = base.Attributes["cols"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["cols"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x060027FB RID: 10235 RVA: 0x0007F197 File Offset: 0x0007D397
		// (set) Token: 0x060027FC RID: 10236 RVA: 0x00003A85 File Offset: 0x00001C85
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Name
		{
			get
			{
				return this.UniqueID;
			}
			set
			{
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x060027FD RID: 10237 RVA: 0x0008150E File Offset: 0x0007F70E
		internal string RenderedNameAttribute
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x00081518 File Offset: 0x0007F718
		// (set) Token: 0x060027FF RID: 10239 RVA: 0x00081546 File Offset: 0x0007F746
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Rows
		{
			get
			{
				string text = base.Attributes["rows"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["rows"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x0008155E File Offset: 0x0007F75E
		// (set) Token: 0x06002801 RID: 10241 RVA: 0x00081566 File Offset: 0x0007F766
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Value
		{
			get
			{
				return this.InnerText;
			}
			set
			{
				this.InnerText = value;
			}
		}

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06002802 RID: 10242 RVA: 0x0008156F File Offset: 0x0007F76F
		// (remove) Token: 0x06002803 RID: 10243 RVA: 0x00081582 File Offset: 0x0007F782
		[WebCategory("Action")]
		[WebSysDescription("HtmlTextArea_OnServerChange")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlTextArea.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlTextArea.EventServerChange, value);
			}
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x00081598 File Offset: 0x0007F798
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl || obj is DataBoundLiteralControl)
			{
				base.AddParsedSubObject(obj);
				return;
			}
			throw new HttpException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
			{
				"HtmlTextArea",
				obj.GetType().Name.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x000815F4 File Offset: 0x0007F7F4
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.RenderedNameAttribute);
			}
			writer.WriteAttribute("name", this.RenderedNameAttribute);
			base.Attributes.Remove("name");
			base.RenderAttributes(writer);
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x00081648 File Offset: 0x0007F848
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlTextArea.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x00081678 File Offset: 0x0007F878
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!base.Disabled)
			{
				if (base.Events[HtmlTextArea.EventServerChange] == null)
				{
					this.ViewState.SetItemDirty("value", false);
				}
				if (this.Page != null)
				{
					this.Page.RegisterEnabledControl(this);
				}
			}
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x000816CB File Offset: 0x0007F8CB
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x000816D8 File Offset: 0x0007F8D8
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string value = this.Value;
			string value2 = postCollection.GetValues(postDataKey)[0];
			if (value == null || !value.Equals(value2))
			{
				base.ValidateEvent(postDataKey);
				this.Value = value2;
				return true;
			}
			return false;
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x00081713 File Offset: 0x0007F913
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x0008171B File Offset: 0x0007F91B
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DDD RID: 7645
		private static readonly object EventServerChange = new object();
	}
}
