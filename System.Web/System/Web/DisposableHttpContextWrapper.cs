using System;
using System.Web.Hosting;

namespace System.Web
{
	// Token: 0x02000090 RID: 144
	internal class DisposableHttpContextWrapper : IDisposable
	{
		// Token: 0x06000983 RID: 2435 RVA: 0x00015D5D File Offset: 0x00013F5D
		internal static HttpContext SwitchContext(HttpContext context)
		{
			return ContextBase.SwitchContext(context) as HttpContext;
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00015D6A File Offset: 0x00013F6A
		internal DisposableHttpContextWrapper(HttpContext context)
		{
			if (context != null)
			{
				this._savedContext = DisposableHttpContextWrapper.SwitchContext(context);
				this._needToUndo = (this._savedContext != context);
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00015D93 File Offset: 0x00013F93
		void IDisposable.Dispose()
		{
			if (this._needToUndo)
			{
				DisposableHttpContextWrapper.SwitchContext(this._savedContext);
				this._savedContext = null;
				this._needToUndo = false;
			}
		}

		// Token: 0x04000383 RID: 899
		private bool _needToUndo;

		// Token: 0x04000384 RID: 900
		private HttpContext _savedContext;
	}
}
