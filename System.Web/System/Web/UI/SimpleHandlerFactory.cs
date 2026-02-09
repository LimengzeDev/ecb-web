using System;
using System.Web.Compilation;

namespace System.Web.UI
{
	// Token: 0x020002F7 RID: 759
	internal class SimpleHandlerFactory : IHttpHandlerFactory2, IHttpHandlerFactory
	{
		// Token: 0x06002320 RID: 8992 RVA: 0x000031C1 File Offset: 0x000013C1
		internal SimpleHandlerFactory()
		{
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x00072648 File Offset: 0x00070848
		public virtual IHttpHandler GetHandler(HttpContext context, string requestType, string virtualPath, string path)
		{
			return ((IHttpHandlerFactory2)this).GetHandler(context, requestType, VirtualPath.CreateNonRelative(virtualPath), path);
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x0007265C File Offset: 0x0007085C
		IHttpHandler IHttpHandlerFactory2.GetHandler(HttpContext context, string requestType, VirtualPath virtualPath, string physicalPath)
		{
			BuildResultCompiledType buildResultCompiledType = (BuildResultCompiledType)BuildManager.GetVPathBuildResult(context, virtualPath);
			Util.CheckAssignableType(typeof(IHttpHandler), buildResultCompiledType.ResultType);
			return (IHttpHandler)buildResultCompiledType.CreateInstance();
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ReleaseHandler(IHttpHandler handler)
		{
		}
	}
}
