using System;
using System.Collections;
using System.Security.Cryptography.X509Certificates;

namespace System.Net.Mail
{
	// Token: 0x02000298 RID: 664
	internal class SmtpTransport
	{
		// Token: 0x06001894 RID: 6292 RVA: 0x0007CDBA File Offset: 0x0007AFBA
		internal SmtpTransport(SmtpClient client) : this(client, SmtpAuthenticationManager.GetModules())
		{
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x0007CDC8 File Offset: 0x0007AFC8
		internal SmtpTransport(SmtpClient client, ISmtpAuthenticationModule[] authenticationModules)
		{
			this.client = client;
			if (authenticationModules == null)
			{
				throw new ArgumentNullException("authenticationModules");
			}
			this.authenticationModules = authenticationModules;
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001896 RID: 6294 RVA: 0x0007CE02 File Offset: 0x0007B002
		// (set) Token: 0x06001897 RID: 6295 RVA: 0x0007CE0A File Offset: 0x0007B00A
		internal ICredentialsByHost Credentials
		{
			get
			{
				return this.credentials;
			}
			set
			{
				this.credentials = value;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x0007CE13 File Offset: 0x0007B013
		// (set) Token: 0x06001899 RID: 6297 RVA: 0x0007CE1B File Offset: 0x0007B01B
		internal bool IdentityRequired
		{
			get
			{
				return this.m_IdentityRequired;
			}
			set
			{
				this.m_IdentityRequired = value;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x0007CE24 File Offset: 0x0007B024
		internal bool IsConnected
		{
			get
			{
				return this.connection != null && this.connection.IsConnected;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x0007CE3B File Offset: 0x0007B03B
		// (set) Token: 0x0600189C RID: 6300 RVA: 0x0007CE43 File Offset: 0x0007B043
		internal int Timeout
		{
			get
			{
				return this.timeout;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.timeout = value;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x0007CE5B File Offset: 0x0007B05B
		// (set) Token: 0x0600189E RID: 6302 RVA: 0x0007CE63 File Offset: 0x0007B063
		internal bool EnableSsl
		{
			get
			{
				return this.enableSsl;
			}
			set
			{
				this.enableSsl = value;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x0007CE6C File Offset: 0x0007B06C
		internal X509CertificateCollection ClientCertificates
		{
			get
			{
				if (this.clientCertificates == null)
				{
					this.clientCertificates = new X509CertificateCollection();
				}
				return this.clientCertificates;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x0007CE87 File Offset: 0x0007B087
		internal bool ServerSupportsEai
		{
			get
			{
				return this.connection != null && this.connection.ServerSupportsEai;
			}
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x0007CEA0 File Offset: 0x0007B0A0
		private void UpdateServicePoint(ServicePoint servicePoint)
		{
			if (this.lastUsedServicePoint == null)
			{
				this.lastUsedServicePoint = servicePoint;
				return;
			}
			if (this.lastUsedServicePoint.Host != servicePoint.Host || this.lastUsedServicePoint.Port != servicePoint.Port)
			{
				ConnectionPoolManager.CleanupConnectionPool(servicePoint, "");
				this.lastUsedServicePoint = servicePoint;
			}
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0007CEFC File Offset: 0x0007B0FC
		internal void GetConnection(ServicePoint servicePoint)
		{
			this.UpdateServicePoint(servicePoint);
			this.connection = new SmtpConnection(this, this.client, this.credentials, this.authenticationModules);
			this.connection.Timeout = this.timeout;
			if (Logging.On)
			{
				Logging.Associate(Logging.Web, this, this.connection);
			}
			if (this.EnableSsl)
			{
				this.connection.EnableSsl = true;
				this.connection.ClientCertificates = this.ClientCertificates;
			}
			this.connection.GetConnection(servicePoint);
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x0007CF88 File Offset: 0x0007B188
		internal IAsyncResult BeginGetConnection(ServicePoint servicePoint, ContextAwareResult outerResult, AsyncCallback callback, object state)
		{
			IAsyncResult result = null;
			try
			{
				this.UpdateServicePoint(servicePoint);
				this.connection = new SmtpConnection(this, this.client, this.credentials, this.authenticationModules);
				this.connection.Timeout = this.timeout;
				if (Logging.On)
				{
					Logging.Associate(Logging.Web, this, this.connection);
				}
				if (this.EnableSsl)
				{
					this.connection.EnableSsl = true;
					this.connection.ClientCertificates = this.ClientCertificates;
				}
				result = this.connection.BeginGetConnection(servicePoint, outerResult, callback, state);
			}
			catch (Exception innerException)
			{
				throw new SmtpException(SR.GetString("MailHostNotFound"), innerException);
			}
			return result;
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x0007D040 File Offset: 0x0007B240
		internal void EndGetConnection(IAsyncResult result)
		{
			try
			{
				this.connection.EndGetConnection(result);
			}
			finally
			{
			}
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x0007D06C File Offset: 0x0007B26C
		internal IAsyncResult BeginSendMail(MailAddress sender, MailAddressCollection recipients, string deliveryNotify, bool allowUnicode, AsyncCallback callback, object state)
		{
			if (sender == null)
			{
				throw new ArgumentNullException("sender");
			}
			if (recipients == null)
			{
				throw new ArgumentNullException("recipients");
			}
			SendMailAsyncResult sendMailAsyncResult = new SendMailAsyncResult(this.connection, sender, recipients, allowUnicode, this.connection.DSNEnabled ? deliveryNotify : null, callback, state);
			sendMailAsyncResult.Send();
			return sendMailAsyncResult;
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x0007D0C1 File Offset: 0x0007B2C1
		internal void ReleaseConnection()
		{
			if (this.connection != null)
			{
				this.connection.ReleaseConnection();
			}
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x0007D0D6 File Offset: 0x0007B2D6
		internal void Abort()
		{
			if (this.connection != null)
			{
				this.connection.Abort();
			}
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x0007D0EB File Offset: 0x0007B2EB
		internal MailWriter EndSendMail(IAsyncResult result)
		{
			return SendMailAsyncResult.End(result);
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x0007D0F4 File Offset: 0x0007B2F4
		internal MailWriter SendMail(MailAddress sender, MailAddressCollection recipients, string deliveryNotify, bool allowUnicode, out SmtpFailedRecipientException exception)
		{
			if (sender == null)
			{
				throw new ArgumentNullException("sender");
			}
			if (recipients == null)
			{
				throw new ArgumentNullException("recipients");
			}
			MailCommand.Send(this.connection, SmtpCommands.Mail, sender, allowUnicode);
			this.failedRecipientExceptions.Clear();
			exception = null;
			foreach (MailAddress mailAddress in recipients)
			{
				string smtpAddress = mailAddress.GetSmtpAddress(allowUnicode);
				string to = smtpAddress + (this.connection.DSNEnabled ? deliveryNotify : string.Empty);
				string serverResponse;
				if (!RecipientCommand.Send(this.connection, to, out serverResponse))
				{
					this.failedRecipientExceptions.Add(new SmtpFailedRecipientException(this.connection.Reader.StatusCode, smtpAddress, serverResponse));
				}
			}
			if (this.failedRecipientExceptions.Count > 0)
			{
				if (this.failedRecipientExceptions.Count == 1)
				{
					exception = (SmtpFailedRecipientException)this.failedRecipientExceptions[0];
				}
				else
				{
					exception = new SmtpFailedRecipientsException(this.failedRecipientExceptions, this.failedRecipientExceptions.Count == recipients.Count);
				}
				if (this.failedRecipientExceptions.Count == recipients.Count)
				{
					exception.fatal = true;
					throw exception;
				}
			}
			DataCommand.Send(this.connection);
			return new MailWriter(this.connection.GetClosableStream());
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x0007D25C File Offset: 0x0007B45C
		internal void CloseIdleConnections(ServicePoint servicePoint)
		{
			ConnectionPoolManager.CleanupConnectionPool(servicePoint, "");
		}

		// Token: 0x04001876 RID: 6262
		internal const int DefaultPort = 25;

		// Token: 0x04001877 RID: 6263
		private ISmtpAuthenticationModule[] authenticationModules;

		// Token: 0x04001878 RID: 6264
		private SmtpConnection connection;

		// Token: 0x04001879 RID: 6265
		private SmtpClient client;

		// Token: 0x0400187A RID: 6266
		private ICredentialsByHost credentials;

		// Token: 0x0400187B RID: 6267
		private int timeout = 100000;

		// Token: 0x0400187C RID: 6268
		private ArrayList failedRecipientExceptions = new ArrayList();

		// Token: 0x0400187D RID: 6269
		private bool m_IdentityRequired;

		// Token: 0x0400187E RID: 6270
		private bool enableSsl;

		// Token: 0x0400187F RID: 6271
		private X509CertificateCollection clientCertificates;

		// Token: 0x04001880 RID: 6272
		private ServicePoint lastUsedServicePoint;
	}
}
