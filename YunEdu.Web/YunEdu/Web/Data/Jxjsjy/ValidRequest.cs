using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;

namespace YunEdu.Web.Data.Jxjsjy
{
	// Token: 0x0200021F RID: 543
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	[MessageContract(IsWrapped = false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ValidRequest
	{
		// Token: 0x06000FE7 RID: 4071 RVA: 0x0014D5C8 File Offset: 0x0014B7C8
		public ValidRequest()
		{
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0014D5D0 File Offset: 0x0014B7D0
		public ValidRequest(ValidRequestBody Body)
		{
			this.Body = Body;
		}

		// Token: 0x04001FC3 RID: 8131
		[MessageBodyMember(Name = "Valid", Namespace = "http://tempuri.org/", Order = 0)]
		public ValidRequestBody Body;
	}
}
