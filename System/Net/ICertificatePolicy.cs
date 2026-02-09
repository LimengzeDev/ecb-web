using System;
using System.Security.Cryptography.X509Certificates;

namespace System.Net
{
	// Token: 0x02000110 RID: 272
	public interface ICertificatePolicy
	{
		// Token: 0x06000AFD RID: 2813
		bool CheckValidationResult(ServicePoint srvPoint, X509Certificate certificate, WebRequest request, int certificateProblem);
	}
}
