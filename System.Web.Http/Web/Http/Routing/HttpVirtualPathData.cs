using System;

namespace System.Web.Http.Routing
{
	// Token: 0x0200007A RID: 122
	public class HttpVirtualPathData : IHttpVirtualPathData
	{
		// Token: 0x0600029B RID: 667 RVA: 0x0000B7CC File Offset: 0x000099CC
		public HttpVirtualPathData(IHttpRoute route, string virtualPath)
		{
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			if (virtualPath == null)
			{
				throw Error.ArgumentNull("virtualPath");
			}
			this.Route = route;
			this.VirtualPath = virtualPath;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000B7FE File Offset: 0x000099FE
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000B806 File Offset: 0x00009A06
		public IHttpRoute Route { get; private set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000B80F File Offset: 0x00009A0F
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000B817 File Offset: 0x00009A17
		public string VirtualPath
		{
			get
			{
				return this._virtualPath;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._virtualPath = value;
			}
		}

		// Token: 0x040000BA RID: 186
		private string _virtualPath;
	}
}
