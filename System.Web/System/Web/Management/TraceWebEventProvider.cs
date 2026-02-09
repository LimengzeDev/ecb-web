using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Web.Util;

namespace System.Web.Management
{
	// Token: 0x020001A2 RID: 418
	public sealed class TraceWebEventProvider : WebEventProvider, IInternalWebEventProvider
	{
		// Token: 0x060015FF RID: 5631 RVA: 0x0003C7F5 File Offset: 0x0003A9F5
		internal TraceWebEventProvider()
		{
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x0003D010 File Offset: 0x0003B210
		public override void Initialize(string name, NameValueCollection config)
		{
			base.Initialize(name, config);
			ProviderUtil.CheckUnrecognizedAttributes(config, name);
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x00043D4C File Offset: 0x00041F4C
		public override void ProcessEvent(WebBaseEvent eventRaised)
		{
			if (eventRaised is WebBaseErrorEvent)
			{
				Trace.TraceError(eventRaised.ToString());
				return;
			}
			Trace.TraceInformation(eventRaised.ToString());
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void Flush()
		{
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void Shutdown()
		{
		}
	}
}
