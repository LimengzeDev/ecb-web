using System;
using System.Collections.Specialized;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Management
{
	// Token: 0x02000170 RID: 368
	public sealed class IisTraceWebEventProvider : WebEventProvider
	{
		// Token: 0x06001478 RID: 5240 RVA: 0x0003CFD0 File Offset: 0x0003B1D0
		public IisTraceWebEventProvider()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && !HttpRuntime.UseIntegratedPipeline && !(httpContext.WorkerRequest is ISAPIWorkerRequestInProcForIIS7))
			{
				throw new PlatformNotSupportedException(SR.GetString("Requires_Iis_7"));
			}
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0003D010 File Offset: 0x0003B210
		public override void Initialize(string name, NameValueCollection config)
		{
			base.Initialize(name, config);
			ProviderUtil.CheckUnrecognizedAttributes(config, name);
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0003D024 File Offset: 0x0003B224
		public override void ProcessEvent(WebBaseEvent eventRaised)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.WorkerRequest.RaiseTraceEvent(eventRaised);
			}
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void Flush()
		{
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void Shutdown()
		{
		}
	}
}
