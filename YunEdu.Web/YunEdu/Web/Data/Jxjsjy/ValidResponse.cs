using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;

namespace YunEdu.Web.Data.Jxjsjy
{
	// Token: 0x02000221 RID: 545
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[DebuggerStepThrough]
	public class ValidResponse
	{
		// Token: 0x06000FEB RID: 4075 RVA: 0x0014D5F6 File Offset: 0x0014B7F6
		public ValidResponse()
		{
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x0014D5FE File Offset: 0x0014B7FE
		public ValidResponse(ValidResponseBody Body)
		{
			this.Body = Body;
		}

		// Token: 0x04001FC5 RID: 8133
		[MessageBodyMember(Name = "ValidResponse", Namespace = "http://tempuri.org/", Order = 0)]
		public ValidResponseBody Body;
	}
}
