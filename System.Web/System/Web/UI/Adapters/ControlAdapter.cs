using System;
using System.ComponentModel;

namespace System.Web.UI.Adapters
{
	// Token: 0x02000336 RID: 822
	public abstract class ControlAdapter
	{
		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x0600260C RID: 9740 RVA: 0x0007D6E8 File Offset: 0x0007B8E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected Control Control
		{
			get
			{
				return this._control;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x0600260D RID: 9741 RVA: 0x0007D6F0 File Offset: 0x0007B8F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected Page Page
		{
			get
			{
				if (this.Control != null)
				{
					return this.Control.Page;
				}
				return null;
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x0600260E RID: 9742 RVA: 0x0007D707 File Offset: 0x0007B907
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected PageAdapter PageAdapter
		{
			get
			{
				if (this.Control != null && this.Control.Page != null)
				{
					return this.Control.Page.PageAdapter;
				}
				return null;
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x0600260F RID: 9743 RVA: 0x0007D730 File Offset: 0x0007B930
		protected HttpBrowserCapabilities Browser
		{
			get
			{
				if (this._browser == null)
				{
					if (this.Page.RequestInternal != null)
					{
						this._browser = this.Page.RequestInternal.Browser;
					}
					else
					{
						HttpContext httpContext = HttpContext.Current;
						if (httpContext != null && httpContext.Request != null)
						{
							this._browser = httpContext.Request.Browser;
						}
					}
				}
				return this._browser;
			}
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x0007D792 File Offset: 0x0007B992
		protected internal virtual void OnInit(EventArgs e)
		{
			this.Control.OnInit(e);
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x0007D7A0 File Offset: 0x0007B9A0
		protected internal virtual void OnLoad(EventArgs e)
		{
			this.Control.OnLoad(e);
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x0007D7AE File Offset: 0x0007B9AE
		protected internal virtual void OnPreRender(EventArgs e)
		{
			this.Control.OnPreRender(e);
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x0007D7BC File Offset: 0x0007B9BC
		protected internal virtual void Render(HtmlTextWriter writer)
		{
			if (this._control != null)
			{
				this._control.Render(writer);
			}
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x0007D7D2 File Offset: 0x0007B9D2
		protected virtual void RenderChildren(HtmlTextWriter writer)
		{
			if (this._control != null)
			{
				this._control.RenderChildren(writer);
			}
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x0007D7E8 File Offset: 0x0007B9E8
		protected internal virtual void OnUnload(EventArgs e)
		{
			this.Control.OnUnload(e);
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x0007D7F6 File Offset: 0x0007B9F6
		protected internal virtual void BeginRender(HtmlTextWriter writer)
		{
			writer.BeginRender();
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x0007D7FE File Offset: 0x0007B9FE
		protected internal virtual void CreateChildControls()
		{
			this.Control.CreateChildControls();
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x0007D80B File Offset: 0x0007BA0B
		protected internal virtual void EndRender(HtmlTextWriter writer)
		{
			writer.EndRender();
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal virtual void LoadAdapterControlState(object state)
		{
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal virtual void LoadAdapterViewState(object state)
		{
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected internal virtual object SaveAdapterControlState()
		{
			return null;
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected internal virtual object SaveAdapterViewState()
		{
			return null;
		}

		// Token: 0x04001DB1 RID: 7601
		private HttpBrowserCapabilities _browser;

		// Token: 0x04001DB2 RID: 7602
		internal Control _control;
	}
}
