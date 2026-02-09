using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace YunEdu.Web.Data.Jxjsjy
{
	// Token: 0x02000222 RID: 546
	[DataContract(Namespace = "http://tempuri.org/")]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[DebuggerStepThrough]
	public class ValidResponseBody
	{
		// Token: 0x06000FED RID: 4077 RVA: 0x0014D60D File Offset: 0x0014B80D
		public ValidResponseBody()
		{
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0014D615 File Offset: 0x0014B815
		public ValidResponseBody(int ValidResult)
		{
			this.ValidResult = ValidResult;
		}

		// Token: 0x04001FC6 RID: 8134
		[DataMember(Order = 0)]
		public int ValidResult;
	}
}
