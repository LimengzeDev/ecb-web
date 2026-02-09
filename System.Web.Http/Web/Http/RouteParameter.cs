using System;

namespace System.Web.Http
{
	// Token: 0x0200006D RID: 109
	public sealed class RouteParameter
	{
		// Token: 0x06000251 RID: 593 RVA: 0x00009DBA File Offset: 0x00007FBA
		private RouteParameter()
		{
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00009DC2 File Offset: 0x00007FC2
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x040000A7 RID: 167
		public static readonly RouteParameter Optional = new RouteParameter();
	}
}
