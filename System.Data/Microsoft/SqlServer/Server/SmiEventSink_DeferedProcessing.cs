using System;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x0200003E RID: 62
	internal class SmiEventSink_DeferedProcessing : SmiEventSink_Default
	{
		// Token: 0x060001FD RID: 509 RVA: 0x0003B920 File Offset: 0x0003AD20
		internal SmiEventSink_DeferedProcessing(SmiEventSink parent) : base(parent)
		{
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0003B934 File Offset: 0x0003AD34
		protected override void DispatchMessages(bool ignoreNonFatalMessages)
		{
		}
	}
}
