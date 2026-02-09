using System;
using System.Web.UI.Adapters;

namespace System.Web.UI.WebControls.Adapters
{
	// Token: 0x020005C1 RID: 1473
	public class WebControlAdapter : ControlAdapter
	{
		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x06004AB4 RID: 19124 RVA: 0x000F8F7B File Offset: 0x000F717B
		protected new WebControl Control
		{
			get
			{
				return (WebControl)base.Control;
			}
		}

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x06004AB5 RID: 19125 RVA: 0x000F8F88 File Offset: 0x000F7188
		protected bool IsEnabled
		{
			get
			{
				return this.Control.IsEnabled;
			}
		}

		// Token: 0x06004AB6 RID: 19126 RVA: 0x000F8F95 File Offset: 0x000F7195
		protected virtual void RenderBeginTag(HtmlTextWriter writer)
		{
			this.Control.RenderBeginTag(writer);
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x000F8FA3 File Offset: 0x000F71A3
		protected virtual void RenderEndTag(HtmlTextWriter writer)
		{
			this.Control.RenderEndTag(writer);
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x000F8FB1 File Offset: 0x000F71B1
		protected virtual void RenderContents(HtmlTextWriter writer)
		{
			this.Control.RenderContents(writer);
		}

		// Token: 0x06004AB9 RID: 19129 RVA: 0x000F8FBF File Offset: 0x000F71BF
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderBeginTag(writer);
			this.RenderContents(writer);
			this.RenderEndTag(writer);
		}
	}
}
