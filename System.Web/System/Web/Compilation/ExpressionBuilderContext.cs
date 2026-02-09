using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200083A RID: 2106
	public sealed class ExpressionBuilderContext
	{
		// Token: 0x06006489 RID: 25737 RVA: 0x00160570 File Offset: 0x0015E770
		internal ExpressionBuilderContext(VirtualPath virtualPath)
		{
			this._virtualPath = virtualPath;
		}

		// Token: 0x0600648A RID: 25738 RVA: 0x0016057F File Offset: 0x0015E77F
		public ExpressionBuilderContext(string virtualPath)
		{
			this._virtualPath = System.Web.VirtualPath.Create(virtualPath);
		}

		// Token: 0x0600648B RID: 25739 RVA: 0x00160593 File Offset: 0x0015E793
		public ExpressionBuilderContext(TemplateControl templateControl)
		{
			this._templateControl = templateControl;
		}

		// Token: 0x17001C4E RID: 7246
		// (get) Token: 0x0600648C RID: 25740 RVA: 0x001605A2 File Offset: 0x0015E7A2
		public TemplateControl TemplateControl
		{
			get
			{
				return this._templateControl;
			}
		}

		// Token: 0x17001C4F RID: 7247
		// (get) Token: 0x0600648D RID: 25741 RVA: 0x001605AA File Offset: 0x0015E7AA
		public string VirtualPath
		{
			get
			{
				if (this._virtualPath == null && this._templateControl != null)
				{
					return this._templateControl.AppRelativeVirtualPath;
				}
				return System.Web.VirtualPath.GetVirtualPathString(this._virtualPath);
			}
		}

		// Token: 0x17001C50 RID: 7248
		// (get) Token: 0x0600648E RID: 25742 RVA: 0x001605D9 File Offset: 0x0015E7D9
		internal VirtualPath VirtualPathObject
		{
			get
			{
				if (this._virtualPath == null && this._templateControl != null)
				{
					return this._templateControl.VirtualPath;
				}
				return this._virtualPath;
			}
		}

		// Token: 0x040033E0 RID: 13280
		private TemplateControl _templateControl;

		// Token: 0x040033E1 RID: 13281
		private VirtualPath _virtualPath;
	}
}
