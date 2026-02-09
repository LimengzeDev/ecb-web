using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200042D RID: 1069
	[ControlValueProperty("Value")]
	[DefaultEvent("ValueChanged")]
	[DefaultProperty("Value")]
	[Designer("System.Web.UI.Design.WebControls.HiddenFieldDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[NonVisualControl]
	[SupportsEventValidation]
	public class HiddenField : Control, IPostBackDataHandler
	{
		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060033D9 RID: 13273 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x060033DA RID: 13274 RVA: 0x00060F57 File Offset: 0x0005F157
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool EnableTheming
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x060033DB RID: 13275 RVA: 0x00028862 File Offset: 0x00026A62
		// (set) Token: 0x060033DC RID: 13276 RVA: 0x00060F57 File Offset: 0x0005F157
		[DefaultValue("")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string SkinID
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x060033DD RID: 13277 RVA: 0x000A90F0 File Offset: 0x000A72F0
		// (set) Token: 0x060033DE RID: 13278 RVA: 0x000A911D File Offset: 0x000A731D
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("HiddenField_Value")]
		public virtual string Value
		{
			get
			{
				string text = (string)this.ViewState["Value"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Value"] = value;
			}
		}

		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x060033DF RID: 13279 RVA: 0x000A9130 File Offset: 0x000A7330
		// (remove) Token: 0x060033E0 RID: 13280 RVA: 0x000A9143 File Offset: 0x000A7343
		[WebCategory("Action")]
		[WebSysDescription("HiddenField_OnValueChanged")]
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(HiddenField.EventValueChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(HiddenField.EventValueChanged, value);
			}
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x00060FD9 File Offset: 0x0005F1D9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[]
			{
				base.GetType().Name
			}));
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x000A9158 File Offset: 0x000A7358
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			base.ValidateEvent(this.UniqueID);
			string value = this.Value;
			string value2 = postCollection[postDataKey];
			if (!value.Equals(value2, StringComparison.Ordinal))
			{
				this.Value = value2;
				return true;
			}
			return false;
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x000A9194 File Offset: 0x000A7394
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.SaveValueViewState)
			{
				this.ViewState.SetItemDirty("Value", false);
			}
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x000A91B8 File Offset: 0x000A73B8
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HiddenField.EventValueChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x000A91E6 File Offset: 0x000A73E6
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnValueChanged(EventArgs.Empty);
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x000A91F4 File Offset: 0x000A73F4
		protected internal override void Render(HtmlTextWriter writer)
		{
			string uniqueID = this.UniqueID;
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
				this.Page.ClientScript.RegisterForEventValidation(uniqueID);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
			if (uniqueID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			if (this.ID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			}
			string value = this.Value;
			if (value.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Value, value);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x060033E8 RID: 13288 RVA: 0x000A9283 File Offset: 0x000A7483
		private bool SaveValueViewState
		{
			get
			{
				return base.Events[HiddenField.EventValueChanged] != null || !this.Visible || base.GetType() != typeof(HiddenField);
			}
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x000A92B9 File Offset: 0x000A74B9
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x000A92C3 File Offset: 0x000A74C3
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0400217F RID: 8575
		private static readonly object EventValueChanged = new object();
	}
}
