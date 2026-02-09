using System;
using System.Collections.Specialized;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200000D RID: 13
	public abstract class BasePostBackControl : BaseRichControl, IPostBackEventHandler, IPostBackDataHandler
	{
		// Token: 0x06000081 RID: 129 RVA: 0x000039BC File Offset: 0x000029BC
		protected virtual bool ProcessData(string szData)
		{
			return false;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000039CC File Offset: 0x000029CC
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			this.EnsureChildControls();
			if (this.NeedHelper)
			{
				string text = postCollection[this.HelperID];
				if (text != null)
				{
					return this.ProcessData(text);
				}
			}
			return false;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003A00 File Offset: 0x00002A00
		protected virtual void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003A10 File Offset: 0x00002A10
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003A20 File Offset: 0x00002A20
		protected virtual bool NeedHelper
		{
			get
			{
				return this.IsUpLevelBrowser;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00003A34 File Offset: 0x00002A34
		protected virtual string HelperID
		{
			get
			{
				if (this._szHelperID == null)
				{
					this._szHelperID = "__" + this.ClientID + "_State__";
				}
				return this._szHelperID;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003A6C File Offset: 0x00002A6C
		protected internal virtual string ClientHelperID
		{
			get
			{
				Control control = Util.FindForm(this);
				if (control != null)
				{
					return "document." + control.ClientID + "." + this.HelperID;
				}
				return this.HelperID;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00003AA8 File Offset: 0x00002AA8
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00003ABC File Offset: 0x00002ABC
		protected virtual string HelperData
		{
			get
			{
				return this._szHelperData;
			}
			set
			{
				this._szHelperData = value;
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003AD0 File Offset: 0x00002AD0
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.NeedHelper && this.Page != null)
			{
				this.Page.RegisterRequiresPostBack(this);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003B00 File Offset: 0x00002B00
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.NeedHelper && this.Page != null)
			{
				this.Page.RegisterHiddenField(this.HelperID, this.HelperData);
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003B3C File Offset: 0x00002B3C
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003B54 File Offset: 0x00002B54
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003B68 File Offset: 0x00002B68
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x0400001D RID: 29
		private string _szHelperID;

		// Token: 0x0400001E RID: 30
		private string _szHelperData = string.Empty;
	}
}
