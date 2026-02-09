using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000350 RID: 848
	[DefaultEvent("ServerClick")]
	[SupportsEventValidation]
	public class HtmlInputImage : HtmlInputControl, IPostBackDataHandler, IPostBackEventHandler
	{
		// Token: 0x06002705 RID: 9989 RVA: 0x0007F55D File Offset: 0x0007D75D
		public HtmlInputImage() : base("image")
		{
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06002706 RID: 9990 RVA: 0x0007F56C File Offset: 0x0007D76C
		// (set) Token: 0x06002707 RID: 9991 RVA: 0x0007ECEC File Offset: 0x0007CEEC
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Align
		{
			get
			{
				string text = base.Attributes["align"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["align"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06002708 RID: 9992 RVA: 0x0007F594 File Offset: 0x0007D794
		// (set) Token: 0x06002709 RID: 9993 RVA: 0x0007F5BC File Offset: 0x0007D7BC
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		public string Alt
		{
			get
			{
				string text = base.Attributes["alt"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["alt"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x0600270A RID: 9994 RVA: 0x0007F5D4 File Offset: 0x0007D7D4
		// (set) Token: 0x0600270B RID: 9995 RVA: 0x0007ED32 File Offset: 0x0007CF32
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Border
		{
			get
			{
				string text = base.Attributes["border"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["border"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x0600270C RID: 9996 RVA: 0x0007F604 File Offset: 0x0007D804
		// (set) Token: 0x0600270D RID: 9997 RVA: 0x0007DD88 File Offset: 0x0007BF88
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Src
		{
			get
			{
				string text = base.Attributes["src"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["src"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x0600270E RID: 9998 RVA: 0x0007F62C File Offset: 0x0007D82C
		// (set) Token: 0x0600270F RID: 9999 RVA: 0x0007E079 File Offset: 0x0007C279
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

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06002710 RID: 10000 RVA: 0x0007F658 File Offset: 0x0007D858
		// (set) Token: 0x06002711 RID: 10001 RVA: 0x0007E1A9 File Offset: 0x0007C3A9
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

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06002712 RID: 10002 RVA: 0x0007F685 File Offset: 0x0007D885
		// (remove) Token: 0x06002713 RID: 10003 RVA: 0x0007F698 File Offset: 0x0007D898
		[WebCategory("Action")]
		[WebSysDescription("HtmlInputImage_OnServerClick")]
		public event ImageClickEventHandler ServerClick
		{
			add
			{
				base.Events.AddHandler(HtmlInputImage.EventServerClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputImage.EventServerClick, value);
			}
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x0007F6AB File Offset: 0x0007D8AB
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null)
			{
				if (!base.Disabled)
				{
					this.Page.RegisterRequiresPostBack(this);
				}
				if (this.CausesValidation)
				{
					this.Page.RegisterPostBackScript();
				}
			}
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x0007F6E4 File Offset: 0x0007D8E4
		protected virtual void OnServerClick(ImageClickEventArgs e)
		{
			ImageClickEventHandler imageClickEventHandler = (ImageClickEventHandler)base.Events[HtmlInputImage.EventServerClick];
			if (imageClickEventHandler != null)
			{
				imageClickEventHandler(this, e);
			}
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x0007F712 File Offset: 0x0007D912
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x0007F71B File Offset: 0x0007D91B
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnServerClick(new ImageClickEventArgs(this._x, this._y));
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x0007F74D File Offset: 0x0007D94D
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x0007F758 File Offset: 0x0007D958
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.RenderedNameAttribute + ".x"];
			string text2 = postCollection[this.RenderedNameAttribute + ".y"];
			if (text != null && text2 != null && text.Length > 0 && text2.Length > 0)
			{
				base.ValidateEvent(this.UniqueID);
				this._x = int.Parse(text, CultureInfo.InvariantCulture);
				this._y = int.Parse(text2, CultureInfo.InvariantCulture);
				this.Page.RegisterRequiresRaiseEvent(this);
			}
			return false;
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x0007F7E6 File Offset: 0x0007D9E6
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x0007F7F0 File Offset: 0x0007D9F0
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			if (this.Page != null)
			{
				Util.WriteOnClickAttribute(writer, this, true, false, this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0, this.ValidationGroup);
			}
			base.RenderAttributes(writer);
		}

		// Token: 0x04001DC7 RID: 7623
		private static readonly object EventServerClick = new object();

		// Token: 0x04001DC8 RID: 7624
		private int _x;

		// Token: 0x04001DC9 RID: 7625
		private int _y;
	}
}
