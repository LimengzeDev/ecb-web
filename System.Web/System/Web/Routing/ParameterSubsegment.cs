using System;

namespace System.Web.Routing
{
	// Token: 0x02000143 RID: 323
	internal sealed class ParameterSubsegment : PathSubsegment
	{
		// Token: 0x06001309 RID: 4873 RVA: 0x00036AE4 File Offset: 0x00034CE4
		public ParameterSubsegment(string parameterName)
		{
			if (parameterName.StartsWith("*", StringComparison.Ordinal))
			{
				this.ParameterName = parameterName.Substring(1);
				this.IsCatchAll = true;
				return;
			}
			this.ParameterName = parameterName;
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x00036B16 File Offset: 0x00034D16
		// (set) Token: 0x0600130B RID: 4875 RVA: 0x00036B1E File Offset: 0x00034D1E
		public bool IsCatchAll { get; private set; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x00036B27 File Offset: 0x00034D27
		// (set) Token: 0x0600130D RID: 4877 RVA: 0x00036B2F File Offset: 0x00034D2F
		public string ParameterName { get; private set; }
	}
}
