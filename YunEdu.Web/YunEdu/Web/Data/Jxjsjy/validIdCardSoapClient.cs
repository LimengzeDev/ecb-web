using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace YunEdu.Web.Data.Jxjsjy
{
	// Token: 0x02000224 RID: 548
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	public class validIdCardSoapClient : ClientBase<validIdCardSoap>, validIdCardSoap
	{
		// Token: 0x06000FEF RID: 4079 RVA: 0x0014D624 File Offset: 0x0014B824
		public validIdCardSoapClient()
		{
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0014D62C File Offset: 0x0014B82C
		public validIdCardSoapClient(string endpointConfigurationName) : base(endpointConfigurationName)
		{
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0014D635 File Offset: 0x0014B835
		public validIdCardSoapClient(string endpointConfigurationName, string remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0014D63F File Offset: 0x0014B83F
		public validIdCardSoapClient(string endpointConfigurationName, EndpointAddress remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0014D649 File Offset: 0x0014B849
		public validIdCardSoapClient(Binding binding, EndpointAddress remoteAddress) : base(binding, remoteAddress)
		{
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0014D653 File Offset: 0x0014B853
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		ValidResponse validIdCardSoap.Valid(ValidRequest request)
		{
			return base.Channel.Valid(request);
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0014D664 File Offset: 0x0014B864
		public int Valid(string idCard)
		{
			ValidResponse validResponse = ((validIdCardSoap)this).Valid(new ValidRequest
			{
				Body = new ValidRequestBody(),
				Body = 
				{
					idCard = idCard
				}
			});
			return validResponse.Body.ValidResult;
		}
	}
}
