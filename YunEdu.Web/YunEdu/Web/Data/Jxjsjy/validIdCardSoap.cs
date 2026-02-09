using System;
using System.CodeDom.Compiler;
using System.ServiceModel;

namespace YunEdu.Web.Data.Jxjsjy
{
	// Token: 0x0200021E RID: 542
	[ServiceContract(ConfigurationName = "Data.Jxjsjy.validIdCardSoap")]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	public interface validIdCardSoap
	{
		// Token: 0x06000FE6 RID: 4070
		[OperationContract(Action = "http://tempuri.org/Valid", ReplyAction = "*")]
		ValidResponse Valid(ValidRequest request);
	}
}
