using System;
using System.Security.Permissions;
using System.Web.Compilation;

namespace System.Web.UI
{
	// Token: 0x020002D7 RID: 727
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class PageHandlerFactory : IHttpHandlerFactory2, IHttpHandlerFactory
	{
		// Token: 0x060021DD RID: 8669 RVA: 0x0006E94B File Offset: 0x0006CB4B
		protected internal PageHandlerFactory()
		{
			this._isInheritedInstance = (base.GetType() != typeof(PageHandlerFactory));
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x0006E96E File Offset: 0x0006CB6E
		public virtual IHttpHandler GetHandler(HttpContext context, string requestType, string virtualPath, string path)
		{
			return this.GetHandlerHelper(context, requestType, VirtualPath.CreateNonRelative(virtualPath), path);
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x0006E980 File Offset: 0x0006CB80
		IHttpHandler IHttpHandlerFactory2.GetHandler(HttpContext context, string requestType, VirtualPath virtualPath, string physicalPath)
		{
			if (this._isInheritedInstance)
			{
				return this.GetHandler(context, requestType, virtualPath.VirtualPathString, physicalPath);
			}
			return this.GetHandlerHelper(context, requestType, virtualPath, physicalPath);
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ReleaseHandler(IHttpHandler handler)
		{
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x0006E9A8 File Offset: 0x0006CBA8
		private IHttpHandler GetHandlerHelper(HttpContext context, string requestType, VirtualPath virtualPath, string physicalPath)
		{
			Page page = BuildManager.CreateInstanceFromVirtualPath(virtualPath, typeof(Page), context, true) as Page;
			if (page == null)
			{
				return null;
			}
			page.TemplateControlVirtualPath = virtualPath;
			return page;
		}

		// Token: 0x04001BF9 RID: 7161
		private bool _isInheritedInstance;
	}
}
