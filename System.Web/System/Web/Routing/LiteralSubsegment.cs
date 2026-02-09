using System;

namespace System.Web.Routing
{
	// Token: 0x02000142 RID: 322
	internal sealed class LiteralSubsegment : PathSubsegment
	{
		// Token: 0x06001306 RID: 4870 RVA: 0x00036AC4 File Offset: 0x00034CC4
		public LiteralSubsegment(string literal)
		{
			this.Literal = literal;
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001307 RID: 4871 RVA: 0x00036AD3 File Offset: 0x00034CD3
		// (set) Token: 0x06001308 RID: 4872 RVA: 0x00036ADB File Offset: 0x00034CDB
		public string Literal { get; private set; }
	}
}
