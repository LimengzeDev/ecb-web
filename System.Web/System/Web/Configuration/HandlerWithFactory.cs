using System;

namespace System.Web.Configuration
{
	// Token: 0x020006EC RID: 1772
	internal class HandlerWithFactory
	{
		// Token: 0x06005527 RID: 21799 RVA: 0x0012989B File Offset: 0x00127A9B
		internal HandlerWithFactory(IHttpHandler handler, IHttpHandlerFactory factory)
		{
			this._handler = handler;
			this._factory = factory;
		}

		// Token: 0x06005528 RID: 21800 RVA: 0x001298B1 File Offset: 0x00127AB1
		internal void Recycle()
		{
			this._factory.ReleaseHandler(this._handler);
		}

		// Token: 0x04002C97 RID: 11415
		private IHttpHandler _handler;

		// Token: 0x04002C98 RID: 11416
		private IHttpHandlerFactory _factory;
	}
}
