using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000688 RID: 1672
	public class ModelBindingExecutionContext
	{
		// Token: 0x06005106 RID: 20742 RVA: 0x00117239 File Offset: 0x00115439
		public ModelBindingExecutionContext(HttpContextBase httpContext, ModelStateDictionary modelState)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			if (modelState == null)
			{
				throw new ArgumentNullException("modelState");
			}
			this._httpContext = httpContext;
			this._modelState = modelState;
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x06005107 RID: 20743 RVA: 0x00117276 File Offset: 0x00115476
		public virtual HttpContextBase HttpContext
		{
			get
			{
				return this._httpContext;
			}
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x06005108 RID: 20744 RVA: 0x0011727E File Offset: 0x0011547E
		public virtual ModelStateDictionary ModelState
		{
			get
			{
				return this._modelState;
			}
		}

		// Token: 0x06005109 RID: 20745 RVA: 0x00117286 File Offset: 0x00115486
		public virtual void PublishService<TService>(TService service)
		{
			this._services[typeof(TService)] = service;
		}

		// Token: 0x0600510A RID: 20746 RVA: 0x001172A3 File Offset: 0x001154A3
		public virtual TService GetService<TService>()
		{
			return (TService)((object)this._services[typeof(TService)]);
		}

		// Token: 0x0600510B RID: 20747 RVA: 0x001172C0 File Offset: 0x001154C0
		public virtual TService TryGetService<TService>()
		{
			if (this._services.ContainsKey(typeof(TService)))
			{
				return (TService)((object)this._services[typeof(TService)]);
			}
			return default(TService);
		}

		// Token: 0x04002ADB RID: 10971
		private Dictionary<Type, object> _services = new Dictionary<Type, object>();

		// Token: 0x04002ADC RID: 10972
		private HttpContextBase _httpContext;

		// Token: 0x04002ADD RID: 10973
		private ModelStateDictionary _modelState;
	}
}
