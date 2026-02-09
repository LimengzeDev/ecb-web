using System;

namespace System.Web.Http.Routing
{
	// Token: 0x02000080 RID: 128
	internal sealed class PathParameterSubsegment : PathSubsegment
	{
		// Token: 0x060002AC RID: 684 RVA: 0x0000B91C File Offset: 0x00009B1C
		public PathParameterSubsegment(string parameterName)
		{
			if (parameterName.StartsWith("*", StringComparison.Ordinal))
			{
				this.ParameterName = parameterName.Substring(1);
				this.IsCatchAll = true;
				return;
			}
			this.ParameterName = parameterName;
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000B94E File Offset: 0x00009B4E
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0000B956 File Offset: 0x00009B56
		public bool IsCatchAll { get; private set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000B95F File Offset: 0x00009B5F
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000B967 File Offset: 0x00009B67
		public string ParameterName { get; private set; }
	}
}
