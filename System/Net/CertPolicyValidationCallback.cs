using System;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace System.Net
{
	// Token: 0x020000C8 RID: 200
	internal class CertPolicyValidationCallback
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x00025341 File Offset: 0x00023541
		internal CertPolicyValidationCallback()
		{
			this.m_CertificatePolicy = new DefaultCertPolicy();
			this.m_Context = null;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0002535B File Offset: 0x0002355B
		internal CertPolicyValidationCallback(ICertificatePolicy certificatePolicy)
		{
			this.m_CertificatePolicy = certificatePolicy;
			this.m_Context = ExecutionContext.Capture();
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00025375 File Offset: 0x00023575
		internal ICertificatePolicy CertificatePolicy
		{
			get
			{
				return this.m_CertificatePolicy;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0002537D File Offset: 0x0002357D
		internal bool UsesDefault
		{
			get
			{
				return this.m_Context == null;
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00025388 File Offset: 0x00023588
		internal void Callback(object state)
		{
			CertPolicyValidationCallback.CallbackContext callbackContext = (CertPolicyValidationCallback.CallbackContext)state;
			callbackContext.result = callbackContext.policyWrapper.CheckErrors(callbackContext.hostName, callbackContext.certificate, callbackContext.chain, callbackContext.sslPolicyErrors);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x000253C8 File Offset: 0x000235C8
		internal bool Invoke(string hostName, ServicePoint servicePoint, X509Certificate certificate, WebRequest request, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			PolicyWrapper policyWrapper = new PolicyWrapper(this.m_CertificatePolicy, servicePoint, request);
			if (this.m_Context == null)
			{
				return policyWrapper.CheckErrors(hostName, certificate, chain, sslPolicyErrors);
			}
			ExecutionContext executionContext = this.m_Context.CreateCopy();
			CertPolicyValidationCallback.CallbackContext callbackContext = new CertPolicyValidationCallback.CallbackContext(policyWrapper, hostName, certificate, chain, sslPolicyErrors);
			ExecutionContext.Run(executionContext, new ContextCallback(this.Callback), callbackContext);
			return callbackContext.result;
		}

		// Token: 0x04000C88 RID: 3208
		private readonly ICertificatePolicy m_CertificatePolicy;

		// Token: 0x04000C89 RID: 3209
		private readonly ExecutionContext m_Context;

		// Token: 0x020006EC RID: 1772
		private class CallbackContext
		{
			// Token: 0x0600404F RID: 16463 RVA: 0x0010D754 File Offset: 0x0010B954
			internal CallbackContext(PolicyWrapper policyWrapper, string hostName, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
			{
				this.policyWrapper = policyWrapper;
				this.hostName = hostName;
				this.certificate = certificate;
				this.chain = chain;
				this.sslPolicyErrors = sslPolicyErrors;
			}

			// Token: 0x04003059 RID: 12377
			internal readonly PolicyWrapper policyWrapper;

			// Token: 0x0400305A RID: 12378
			internal readonly string hostName;

			// Token: 0x0400305B RID: 12379
			internal readonly X509Certificate certificate;

			// Token: 0x0400305C RID: 12380
			internal readonly X509Chain chain;

			// Token: 0x0400305D RID: 12381
			internal readonly SslPolicyErrors sslPolicyErrors;

			// Token: 0x0400305E RID: 12382
			internal bool result;
		}
	}
}
