using System;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace System.Net
{
	// Token: 0x020000C9 RID: 201
	internal class ServerCertValidationCallback
	{
		// Token: 0x060006B5 RID: 1717 RVA: 0x0002542B File Offset: 0x0002362B
		internal ServerCertValidationCallback(RemoteCertificateValidationCallback validationCallback)
		{
			this.m_ValidationCallback = validationCallback;
			this.m_Context = ExecutionContext.Capture();
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00025445 File Offset: 0x00023645
		internal RemoteCertificateValidationCallback ValidationCallback
		{
			get
			{
				return this.m_ValidationCallback;
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00025450 File Offset: 0x00023650
		internal void Callback(object state)
		{
			ServerCertValidationCallback.CallbackContext callbackContext = (ServerCertValidationCallback.CallbackContext)state;
			callbackContext.result = this.m_ValidationCallback(callbackContext.request, callbackContext.certificate, callbackContext.chain, callbackContext.sslPolicyErrors);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00025490 File Offset: 0x00023690
		internal bool Invoke(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if (this.m_Context == null)
			{
				return this.m_ValidationCallback(request, certificate, chain, sslPolicyErrors);
			}
			ExecutionContext executionContext = this.m_Context.CreateCopy();
			ServerCertValidationCallback.CallbackContext callbackContext = new ServerCertValidationCallback.CallbackContext(request, certificate, chain, sslPolicyErrors);
			ExecutionContext.Run(executionContext, new ContextCallback(this.Callback), callbackContext);
			return callbackContext.result;
		}

		// Token: 0x04000C8A RID: 3210
		private readonly RemoteCertificateValidationCallback m_ValidationCallback;

		// Token: 0x04000C8B RID: 3211
		private readonly ExecutionContext m_Context;

		// Token: 0x020006ED RID: 1773
		private class CallbackContext
		{
			// Token: 0x06004050 RID: 16464 RVA: 0x0010D781 File Offset: 0x0010B981
			internal CallbackContext(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
			{
				this.request = request;
				this.certificate = certificate;
				this.chain = chain;
				this.sslPolicyErrors = sslPolicyErrors;
			}

			// Token: 0x0400305F RID: 12383
			internal readonly object request;

			// Token: 0x04003060 RID: 12384
			internal readonly X509Certificate certificate;

			// Token: 0x04003061 RID: 12385
			internal readonly X509Chain chain;

			// Token: 0x04003062 RID: 12386
			internal readonly SslPolicyErrors sslPolicyErrors;

			// Token: 0x04003063 RID: 12387
			internal bool result;
		}
	}
}
