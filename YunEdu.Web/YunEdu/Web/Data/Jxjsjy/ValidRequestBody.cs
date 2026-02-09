using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace YunEdu.Web.Data.Jxjsjy
{
	// Token: 0x02000220 RID: 544
	[DebuggerStepThrough]
	[DataContract(Namespace = "http://tempuri.org/")]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ValidRequestBody
	{
		// Token: 0x06000FE9 RID: 4073 RVA: 0x0014D5DF File Offset: 0x0014B7DF
		public ValidRequestBody()
		{
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0014D5E7 File Offset: 0x0014B7E7
		public ValidRequestBody(string idCard)
		{
			this.idCard = idCard;
		}

		// Token: 0x04001FC4 RID: 8132
		[DataMember(EmitDefaultValue = false, Order = 0)]
		public string idCard;
	}
}
