using System;

namespace System.Web.Http.Routing
{
	// Token: 0x0200007F RID: 127
	internal sealed class PathLiteralSubsegment : PathSubsegment
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x0000B8FC File Offset: 0x00009AFC
		public PathLiteralSubsegment(string literal)
		{
			this.Literal = literal;
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000B90B File Offset: 0x00009B0B
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000B913 File Offset: 0x00009B13
		public string Literal { get; private set; }
	}
}
