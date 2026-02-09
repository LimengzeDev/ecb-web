using System;

namespace System.Web.Configuration
{
	// Token: 0x020006EA RID: 1770
	internal class HandlerFactoryWrapper : IHttpHandlerFactory
	{
		// Token: 0x06005521 RID: 21793 RVA: 0x001297FE File Offset: 0x001279FE
		internal HandlerFactoryWrapper(IHttpHandler handler, Type handlerType)
		{
			this._handler = handler;
			this._handlerType = handlerType;
		}

		// Token: 0x06005522 RID: 21794 RVA: 0x00129814 File Offset: 0x00127A14
		public IHttpHandler GetHandler(HttpContext context, string requestType, string url, string pathTranslated)
		{
			if (this._handler == null)
			{
				this._handler = (IHttpHandler)HttpRuntime.CreateNonPublicInstanceByWebObjectActivator(this._handlerType);
			}
			return this._handler;
		}

		// Token: 0x06005523 RID: 21795 RVA: 0x0012983A File Offset: 0x00127A3A
		public void ReleaseHandler(IHttpHandler handler)
		{
			if (this._handler != null && !this._handler.IsReusable)
			{
				this._handler = null;
			}
		}

		// Token: 0x04002C92 RID: 11410
		private IHttpHandler _handler;

		// Token: 0x04002C93 RID: 11411
		private Type _handlerType;
	}
}
