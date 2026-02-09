using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net.Configuration;
using System.Net.NetworkInformation;
using System.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Mail
{
	// Token: 0x0200027B RID: 635
	public class SmtpClient : IDisposable
	{
		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060017AB RID: 6059 RVA: 0x0007898C File Offset: 0x00076B8C
		// (remove) Token: 0x060017AC RID: 6060 RVA: 0x000789C4 File Offset: 0x00076BC4
		public event SendCompletedEventHandler SendCompleted;

		// Token: 0x060017AD RID: 6061 RVA: 0x000789FC File Offset: 0x00076BFC
		public SmtpClient()
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, "SmtpClient", ".ctor", "");
			}
			try
			{
				this.Initialize();
			}
			finally
			{
				if (Logging.On)
				{
					Logging.Exit(Logging.Web, "SmtpClient", ".ctor", this);
				}
			}
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x00078A68 File Offset: 0x00076C68
		public SmtpClient(string host)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, "SmtpClient", ".ctor", "host=" + host);
			}
			try
			{
				this.host = host;
				this.Initialize();
			}
			finally
			{
				if (Logging.On)
				{
					Logging.Exit(Logging.Web, "SmtpClient", ".ctor", this);
				}
			}
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x00078AE0 File Offset: 0x00076CE0
		public SmtpClient(string host, int port)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, "SmtpClient", ".ctor", string.Concat(new object[]
				{
					"host=",
					host,
					", port=",
					port
				}));
			}
			try
			{
				if (port < 0)
				{
					throw new ArgumentOutOfRangeException("port");
				}
				this.host = host;
				this.port = port;
				this.Initialize();
			}
			finally
			{
				if (Logging.On)
				{
					Logging.Exit(Logging.Web, "SmtpClient", ".ctor", this);
				}
			}
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x00078B8C File Offset: 0x00076D8C
		private void Initialize()
		{
			if (this.port == SmtpClient.defaultPort || this.port == 0)
			{
				new SmtpPermission(SmtpAccess.Connect).Demand();
			}
			else
			{
				new SmtpPermission(SmtpAccess.ConnectToUnrestrictedPort).Demand();
			}
			this.transport = new SmtpTransport(this);
			if (Logging.On)
			{
				Logging.Associate(Logging.Web, this, this.transport);
			}
			this.onSendCompletedDelegate = new SendOrPostCallback(this.SendCompletedWaitCallback);
			if (SmtpClient.MailConfiguration.Smtp != null)
			{
				if (SmtpClient.MailConfiguration.Smtp.Network != null)
				{
					if (this.host == null || this.host.Length == 0)
					{
						this.host = SmtpClient.MailConfiguration.Smtp.Network.Host;
					}
					if (this.port == 0)
					{
						this.port = SmtpClient.MailConfiguration.Smtp.Network.Port;
					}
					this.transport.Credentials = SmtpClient.MailConfiguration.Smtp.Network.Credential;
					this.transport.EnableSsl = SmtpClient.MailConfiguration.Smtp.Network.EnableSsl;
					if (SmtpClient.MailConfiguration.Smtp.Network.TargetName != null)
					{
						this.targetName = SmtpClient.MailConfiguration.Smtp.Network.TargetName;
					}
					this.clientDomain = SmtpClient.MailConfiguration.Smtp.Network.ClientDomain;
				}
				this.deliveryFormat = SmtpClient.MailConfiguration.Smtp.DeliveryFormat;
				this.deliveryMethod = SmtpClient.MailConfiguration.Smtp.DeliveryMethod;
				if (SmtpClient.MailConfiguration.Smtp.SpecifiedPickupDirectory != null)
				{
					this.pickupDirectoryLocation = SmtpClient.MailConfiguration.Smtp.SpecifiedPickupDirectory.PickupDirectoryLocation;
				}
			}
			if (this.host != null && this.host.Length != 0)
			{
				this.host = this.host.Trim();
			}
			if (this.port == 0)
			{
				this.port = SmtpClient.defaultPort;
			}
			if (this.targetName == null)
			{
				this.targetName = "SMTPSVC/" + this.host;
			}
			if (this.clientDomain == null)
			{
				string text = IPGlobalProperties.InternalGetIPGlobalProperties().HostName;
				IdnMapping idnMapping = new IdnMapping();
				try
				{
					text = idnMapping.GetAscii(text);
				}
				catch (ArgumentException)
				{
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (char c in text)
				{
					if (c <= '\u007f')
					{
						stringBuilder.Append(c);
					}
				}
				if (stringBuilder.Length > 0)
				{
					this.clientDomain = stringBuilder.ToString();
					return;
				}
				this.clientDomain = "LocalHost";
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x00078E2C File Offset: 0x0007702C
		// (set) Token: 0x060017B2 RID: 6066 RVA: 0x00078E34 File Offset: 0x00077034
		public string Host
		{
			get
			{
				return this.host;
			}
			set
			{
				if (this.InCall)
				{
					throw new InvalidOperationException(SR.GetString("SmtpInvalidOperationDuringSend"));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value == string.Empty)
				{
					throw new ArgumentException(SR.GetString("net_emptystringset"), "value");
				}
				value = value.Trim();
				if (value != this.host)
				{
					this.host = value;
					this.servicePointChanged = true;
				}
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x00078EAD File Offset: 0x000770AD
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x00078EB8 File Offset: 0x000770B8
		public int Port
		{
			get
			{
				return this.port;
			}
			set
			{
				if (this.InCall)
				{
					throw new InvalidOperationException(SR.GetString("SmtpInvalidOperationDuringSend"));
				}
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (value != SmtpClient.defaultPort)
				{
					new SmtpPermission(SmtpAccess.ConnectToUnrestrictedPort).Demand();
				}
				if (value != this.port)
				{
					this.port = value;
					this.servicePointChanged = true;
				}
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x00078F16 File Offset: 0x00077116
		// (set) Token: 0x060017B6 RID: 6070 RVA: 0x00078F2D File Offset: 0x0007712D
		public bool UseDefaultCredentials
		{
			get
			{
				return this.transport.Credentials is SystemNetworkCredential;
			}
			set
			{
				if (this.InCall)
				{
					throw new InvalidOperationException(SR.GetString("SmtpInvalidOperationDuringSend"));
				}
				this.transport.Credentials = (value ? CredentialCache.DefaultNetworkCredentials : null);
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x00078F5D File Offset: 0x0007715D
		// (set) Token: 0x060017B8 RID: 6072 RVA: 0x00078F6A File Offset: 0x0007716A
		public ICredentialsByHost Credentials
		{
			get
			{
				return this.transport.Credentials;
			}
			set
			{
				if (this.InCall)
				{
					throw new InvalidOperationException(SR.GetString("SmtpInvalidOperationDuringSend"));
				}
				this.transport.Credentials = value;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x00078F90 File Offset: 0x00077190
		// (set) Token: 0x060017BA RID: 6074 RVA: 0x00078F9D File Offset: 0x0007719D
		public int Timeout
		{
			get
			{
				return this.transport.Timeout;
			}
			set
			{
				if (this.InCall)
				{
					throw new InvalidOperationException(SR.GetString("SmtpInvalidOperationDuringSend"));
				}
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.transport.Timeout = value;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x00078FD2 File Offset: 0x000771D2
		public ServicePoint ServicePoint
		{
			get
			{
				this.CheckHostAndPort();
				if (this.servicePoint == null || this.servicePointChanged)
				{
					this.servicePoint = ServicePointManager.FindServicePoint(this.host, this.port);
					this.servicePointChanged = false;
				}
				return this.servicePoint;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x060017BC RID: 6076 RVA: 0x0007900E File Offset: 0x0007720E
		// (set) Token: 0x060017BD RID: 6077 RVA: 0x00079016 File Offset: 0x00077216
		public SmtpDeliveryMethod DeliveryMethod
		{
			get
			{
				return this.deliveryMethod;
			}
			set
			{
				this.deliveryMethod = value;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x060017BE RID: 6078 RVA: 0x0007901F File Offset: 0x0007721F
		// (set) Token: 0x060017BF RID: 6079 RVA: 0x00079027 File Offset: 0x00077227
		public SmtpDeliveryFormat DeliveryFormat
		{
			get
			{
				return this.deliveryFormat;
			}
			set
			{
				this.deliveryFormat = value;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x060017C0 RID: 6080 RVA: 0x00079030 File Offset: 0x00077230
		// (set) Token: 0x060017C1 RID: 6081 RVA: 0x00079038 File Offset: 0x00077238
		public string PickupDirectoryLocation
		{
			get
			{
				return this.pickupDirectoryLocation;
			}
			set
			{
				this.pickupDirectoryLocation = value;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060017C2 RID: 6082 RVA: 0x00079041 File Offset: 0x00077241
		// (set) Token: 0x060017C3 RID: 6083 RVA: 0x0007904E File Offset: 0x0007724E
		public bool EnableSsl
		{
			get
			{
				return this.transport.EnableSsl;
			}
			set
			{
				this.transport.EnableSsl = value;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060017C4 RID: 6084 RVA: 0x0007905C File Offset: 0x0007725C
		public X509CertificateCollection ClientCertificates
		{
			get
			{
				return this.transport.ClientCertificates;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060017C6 RID: 6086 RVA: 0x00079072 File Offset: 0x00077272
		// (set) Token: 0x060017C5 RID: 6085 RVA: 0x00079069 File Offset: 0x00077269
		public string TargetName
		{
			get
			{
				return this.targetName;
			}
			set
			{
				this.targetName = value;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x0007907A File Offset: 0x0007727A
		private bool ServerSupportsEai
		{
			get
			{
				return this.transport.ServerSupportsEai;
			}
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x00079087 File Offset: 0x00077287
		private bool IsUnicodeSupported()
		{
			if (this.DeliveryMethod == SmtpDeliveryMethod.Network)
			{
				return this.ServerSupportsEai && this.DeliveryFormat == SmtpDeliveryFormat.International;
			}
			return this.DeliveryFormat == SmtpDeliveryFormat.International;
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x000790B0 File Offset: 0x000772B0
		internal MailWriter GetFileMailWriter(string pickupDirectory)
		{
			if (Logging.On)
			{
				Logging.PrintInfo(Logging.Web, "SmtpClient.Send() pickupDirectory=" + pickupDirectory);
			}
			if (!Path.IsPathRooted(pickupDirectory))
			{
				throw new SmtpException(SR.GetString("SmtpNeedAbsolutePickupDirectory"));
			}
			string path2;
			do
			{
				string path = Guid.NewGuid().ToString() + ".eml";
				path2 = Path.Combine(pickupDirectory, path);
			}
			while (File.Exists(path2));
			FileStream stream = new FileStream(path2, FileMode.CreateNew);
			return new MailWriter(stream);
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0007912D File Offset: 0x0007732D
		protected void OnSendCompleted(AsyncCompletedEventArgs e)
		{
			if (this.SendCompleted != null)
			{
				this.SendCompleted(this, e);
			}
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x00079144 File Offset: 0x00077344
		private void SendCompletedWaitCallback(object operationState)
		{
			this.OnSendCompleted((AsyncCompletedEventArgs)operationState);
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x00079154 File Offset: 0x00077354
		public void Send(string from, string recipients, string subject, string body)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			MailMessage mailMessage = new MailMessage(from, recipients, subject, body);
			this.Send(mailMessage);
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x0007918C File Offset: 0x0007738C
		public void Send(MailMessage message)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, this, "Send", message);
			}
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			try
			{
				if (Logging.On)
				{
					Logging.PrintInfo(Logging.Web, this, "Send", "DeliveryMethod=" + this.DeliveryMethod.ToString());
				}
				if (Logging.On)
				{
					Logging.Associate(Logging.Web, this, message);
				}
				SmtpFailedRecipientException ex = null;
				if (this.InCall)
				{
					throw new InvalidOperationException(SR.GetString("net_inasync"));
				}
				if (message == null)
				{
					throw new ArgumentNullException("message");
				}
				if (this.DeliveryMethod == SmtpDeliveryMethod.Network)
				{
					this.CheckHostAndPort();
				}
				MailAddressCollection mailAddressCollection = new MailAddressCollection();
				if (message.From == null)
				{
					throw new InvalidOperationException(SR.GetString("SmtpFromRequired"));
				}
				if (message.To != null)
				{
					foreach (MailAddress item in message.To)
					{
						mailAddressCollection.Add(item);
					}
				}
				if (message.Bcc != null)
				{
					foreach (MailAddress item2 in message.Bcc)
					{
						mailAddressCollection.Add(item2);
					}
				}
				if (message.CC != null)
				{
					foreach (MailAddress item3 in message.CC)
					{
						mailAddressCollection.Add(item3);
					}
				}
				if (mailAddressCollection.Count == 0)
				{
					throw new InvalidOperationException(SR.GetString("SmtpRecipientRequired"));
				}
				this.transport.IdentityRequired = false;
				try
				{
					this.InCall = true;
					this.timedOut = false;
					this.timer = new Timer(new TimerCallback(this.TimeOutCallback), null, this.Timeout, this.Timeout);
					string pickupDirectory = this.PickupDirectoryLocation;
					switch (this.DeliveryMethod)
					{
					case SmtpDeliveryMethod.Network:
						goto IL_23F;
					case SmtpDeliveryMethod.SpecifiedPickupDirectory:
						break;
					case SmtpDeliveryMethod.PickupDirectoryFromIis:
						pickupDirectory = IisPickupDirectory.GetPickupDirectory();
						break;
					default:
						goto IL_23F;
					}
					if (this.EnableSsl)
					{
						throw new SmtpException(SR.GetString("SmtpPickupDirectoryDoesnotSupportSsl"));
					}
					bool allowUnicode = this.IsUnicodeSupported();
					this.ValidateUnicodeRequirement(message, mailAddressCollection, allowUnicode);
					MailWriter mailWriter = this.GetFileMailWriter(pickupDirectory);
					goto IL_27F;
					IL_23F:
					this.GetConnection();
					allowUnicode = this.IsUnicodeSupported();
					this.ValidateUnicodeRequirement(message, mailAddressCollection, allowUnicode);
					mailWriter = this.transport.SendMail(message.Sender ?? message.From, mailAddressCollection, message.BuildDeliveryStatusNotificationString(), allowUnicode, out ex);
					IL_27F:
					this.message = message;
					message.Send(mailWriter, this.DeliveryMethod > SmtpDeliveryMethod.Network, allowUnicode);
					mailWriter.Close();
					this.transport.ReleaseConnection();
					if (this.DeliveryMethod == SmtpDeliveryMethod.Network && ex != null)
					{
						throw ex;
					}
				}
				catch (Exception ex2)
				{
					if (Logging.On)
					{
						Logging.Exception(Logging.Web, this, "Send", ex2);
					}
					if (ex2 is SmtpFailedRecipientException && !((SmtpFailedRecipientException)ex2).fatal)
					{
						throw;
					}
					this.Abort();
					if (this.timedOut)
					{
						throw new SmtpException(SR.GetString("net_timeout"));
					}
					if (ex2 is SecurityException || ex2 is AuthenticationException || ex2 is SmtpException)
					{
						throw;
					}
					throw new SmtpException(SR.GetString("SmtpSendMailFailure"), ex2);
				}
				finally
				{
					this.InCall = false;
					if (this.timer != null)
					{
						this.timer.Dispose();
					}
				}
			}
			finally
			{
				if (Logging.On)
				{
					Logging.Exit(Logging.Web, this, "Send", null);
				}
			}
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x000795A0 File Offset: 0x000777A0
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public void SendAsync(string from, string recipients, string subject, string body, object userToken)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			this.SendAsync(new MailMessage(from, recipients, subject, body), userToken);
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x000795D0 File Offset: 0x000777D0
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public void SendAsync(MailMessage message, object userToken)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, this, "SendAsync", "DeliveryMethod=" + this.DeliveryMethod.ToString());
			}
			try
			{
				if (this.InCall)
				{
					throw new InvalidOperationException(SR.GetString("net_inasync"));
				}
				if (message == null)
				{
					throw new ArgumentNullException("message");
				}
				if (this.DeliveryMethod == SmtpDeliveryMethod.Network)
				{
					this.CheckHostAndPort();
				}
				this.recipients = new MailAddressCollection();
				if (message.From == null)
				{
					throw new InvalidOperationException(SR.GetString("SmtpFromRequired"));
				}
				if (message.To != null)
				{
					foreach (MailAddress item in message.To)
					{
						this.recipients.Add(item);
					}
				}
				if (message.Bcc != null)
				{
					foreach (MailAddress item2 in message.Bcc)
					{
						this.recipients.Add(item2);
					}
				}
				if (message.CC != null)
				{
					foreach (MailAddress item3 in message.CC)
					{
						this.recipients.Add(item3);
					}
				}
				if (this.recipients.Count == 0)
				{
					throw new InvalidOperationException(SR.GetString("SmtpRecipientRequired"));
				}
				try
				{
					this.InCall = true;
					this.cancelled = false;
					this.message = message;
					string pickupDirectory = this.PickupDirectoryLocation;
					CredentialCache credentialCache;
					this.transport.IdentityRequired = (this.Credentials != null && (this.Credentials is SystemNetworkCredential || (credentialCache = (this.Credentials as CredentialCache)) == null || credentialCache.IsDefaultInCache));
					this.asyncOp = AsyncOperationManager.CreateOperation(userToken);
					switch (this.DeliveryMethod)
					{
					case SmtpDeliveryMethod.Network:
						goto IL_2A9;
					case SmtpDeliveryMethod.SpecifiedPickupDirectory:
						break;
					case SmtpDeliveryMethod.PickupDirectoryFromIis:
						pickupDirectory = IisPickupDirectory.GetPickupDirectory();
						break;
					default:
						goto IL_2A9;
					}
					if (this.EnableSsl)
					{
						throw new SmtpException(SR.GetString("SmtpPickupDirectoryDoesnotSupportSsl"));
					}
					this.writer = this.GetFileMailWriter(pickupDirectory);
					bool allowUnicode = this.IsUnicodeSupported();
					this.ValidateUnicodeRequirement(message, this.recipients, allowUnicode);
					message.Send(this.writer, true, allowUnicode);
					if (this.writer != null)
					{
						this.writer.Close();
					}
					this.transport.ReleaseConnection();
					AsyncCompletedEventArgs arg = new AsyncCompletedEventArgs(null, false, this.asyncOp.UserSuppliedState);
					this.InCall = false;
					this.asyncOp.PostOperationCompleted(this.onSendCompletedDelegate, arg);
					goto IL_324;
					IL_2A9:
					this.operationCompletedResult = new ContextAwareResult(this.transport.IdentityRequired, true, null, this, SmtpClient._ContextSafeCompleteCallback);
					object obj = this.operationCompletedResult.StartPostingAsyncOp();
					lock (obj)
					{
						this.transport.BeginGetConnection(this.ServicePoint, this.operationCompletedResult, new AsyncCallback(this.ConnectCallback), this.operationCompletedResult);
						this.operationCompletedResult.FinishPostingAsyncOp();
					}
					IL_324:;
				}
				catch (Exception ex)
				{
					this.InCall = false;
					if (Logging.On)
					{
						Logging.Exception(Logging.Web, this, "Send", ex);
					}
					if (ex is SmtpFailedRecipientException && !((SmtpFailedRecipientException)ex).fatal)
					{
						throw;
					}
					this.Abort();
					if (this.timedOut)
					{
						throw new SmtpException(SR.GetString("net_timeout"));
					}
					if (ex is SecurityException || ex is AuthenticationException || ex is SmtpException)
					{
						throw;
					}
					throw new SmtpException(SR.GetString("SmtpSendMailFailure"), ex);
				}
			}
			finally
			{
				if (Logging.On)
				{
					Logging.Exit(Logging.Web, this, "SendAsync", null);
				}
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x00079A3C File Offset: 0x00077C3C
		public void SendAsyncCancel()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (Logging.On)
			{
				Logging.Enter(Logging.Web, this, "SendAsyncCancel", null);
			}
			try
			{
				if (this.InCall && !this.cancelled)
				{
					this.cancelled = true;
					this.Abort();
				}
			}
			finally
			{
				if (Logging.On)
				{
					Logging.Exit(Logging.Web, this, "SendAsyncCancel", null);
				}
			}
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x00079AC8 File Offset: 0x00077CC8
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task SendMailAsync(string from, string recipients, string subject, string body)
		{
			MailMessage mailMessage = new MailMessage(from, recipients, subject, body);
			return this.SendMailAsync(mailMessage);
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x00079AE8 File Offset: 0x00077CE8
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task SendMailAsync(MailMessage message)
		{
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			SendCompletedEventHandler handler = null;
			handler = delegate(object sender, AsyncCompletedEventArgs e)
			{
				this.HandleCompletion(tcs, e, handler);
			};
			this.SendCompleted += handler;
			try
			{
				this.SendAsync(message, tcs);
			}
			catch
			{
				this.SendCompleted -= handler;
				throw;
			}
			return tcs.Task;
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x00079B6C File Offset: 0x00077D6C
		private void HandleCompletion(TaskCompletionSource<object> tcs, AsyncCompletedEventArgs e, SendCompletedEventHandler handler)
		{
			if (e.UserState == tcs)
			{
				try
				{
					this.SendCompleted -= handler;
				}
				finally
				{
					if (e.Error != null)
					{
						tcs.TrySetException(e.Error);
					}
					else if (e.Cancelled)
					{
						tcs.TrySetCanceled();
					}
					else
					{
						tcs.TrySetResult(null);
					}
				}
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x00079BCC File Offset: 0x00077DCC
		// (set) Token: 0x060017D5 RID: 6101 RVA: 0x00079BD4 File Offset: 0x00077DD4
		internal bool InCall
		{
			get
			{
				return this.inCall;
			}
			set
			{
				this.inCall = value;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x060017D6 RID: 6102 RVA: 0x00079BDD File Offset: 0x00077DDD
		internal static MailSettingsSectionGroupInternal MailConfiguration
		{
			get
			{
				if (SmtpClient.mailConfiguration == null)
				{
					SmtpClient.mailConfiguration = MailSettingsSectionGroupInternal.GetSection();
				}
				return SmtpClient.mailConfiguration;
			}
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x00079BFC File Offset: 0x00077DFC
		private void CheckHostAndPort()
		{
			if (this.host == null || this.host.Length == 0)
			{
				throw new InvalidOperationException(SR.GetString("UnspecifiedHost"));
			}
			if (this.port <= 0 || this.port > 65535)
			{
				throw new InvalidOperationException(SR.GetString("InvalidPort"));
			}
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x00079C54 File Offset: 0x00077E54
		private void TimeOutCallback(object state)
		{
			if (!this.timedOut)
			{
				this.timedOut = true;
				this.Abort();
			}
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x00079C6C File Offset: 0x00077E6C
		private void Complete(Exception exception, IAsyncResult result)
		{
			ContextAwareResult contextAwareResult = (ContextAwareResult)result.AsyncState;
			try
			{
				if (this.cancelled)
				{
					exception = null;
					this.Abort();
				}
				else if (exception != null && (!(exception is SmtpFailedRecipientException) || ((SmtpFailedRecipientException)exception).fatal))
				{
					this.Abort();
					if (!(exception is SmtpException))
					{
						exception = new SmtpException(SR.GetString("SmtpSendMailFailure"), exception);
					}
				}
				else
				{
					if (this.writer != null)
					{
						try
						{
							this.writer.Close();
						}
						catch (SmtpException ex)
						{
							exception = ex;
						}
					}
					this.transport.ReleaseConnection();
				}
			}
			finally
			{
				contextAwareResult.InvokeCallback(exception);
			}
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x00079D20 File Offset: 0x00077F20
		private static void ContextSafeCompleteCallback(IAsyncResult ar)
		{
			ContextAwareResult contextAwareResult = (ContextAwareResult)ar;
			SmtpClient smtpClient = (SmtpClient)ar.AsyncState;
			Exception error = contextAwareResult.Result as Exception;
			AsyncOperation asyncOperation = smtpClient.asyncOp;
			AsyncCompletedEventArgs arg = new AsyncCompletedEventArgs(error, smtpClient.cancelled, asyncOperation.UserSuppliedState);
			smtpClient.InCall = false;
			smtpClient.failedRecipientException = null;
			asyncOperation.PostOperationCompleted(smtpClient.onSendCompletedDelegate, arg);
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x00079D84 File Offset: 0x00077F84
		private void SendMessageCallback(IAsyncResult result)
		{
			try
			{
				this.message.EndSend(result);
				this.Complete(this.failedRecipientException, result);
			}
			catch (Exception exception)
			{
				this.Complete(exception, result);
			}
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x00079DC8 File Offset: 0x00077FC8
		private void SendMailCallback(IAsyncResult result)
		{
			try
			{
				this.writer = this.transport.EndSendMail(result);
				SendMailAsyncResult sendMailAsyncResult = (SendMailAsyncResult)result;
				this.failedRecipientException = sendMailAsyncResult.GetFailedRecipientException();
			}
			catch (Exception exception)
			{
				this.Complete(exception, result);
				return;
			}
			try
			{
				if (this.cancelled)
				{
					this.Complete(null, result);
				}
				else
				{
					this.message.BeginSend(this.writer, this.DeliveryMethod > SmtpDeliveryMethod.Network, this.ServerSupportsEai, new AsyncCallback(this.SendMessageCallback), result.AsyncState);
				}
			}
			catch (Exception exception2)
			{
				this.Complete(exception2, result);
			}
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00079E78 File Offset: 0x00078078
		private void ConnectCallback(IAsyncResult result)
		{
			try
			{
				this.transport.EndGetConnection(result);
				if (this.cancelled)
				{
					this.Complete(null, result);
				}
				else
				{
					bool allowUnicode = this.IsUnicodeSupported();
					this.ValidateUnicodeRequirement(this.message, this.recipients, allowUnicode);
					this.transport.BeginSendMail(this.message.Sender ?? this.message.From, this.recipients, this.message.BuildDeliveryStatusNotificationString(), allowUnicode, new AsyncCallback(this.SendMailCallback), result.AsyncState);
				}
			}
			catch (Exception exception)
			{
				this.Complete(exception, result);
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x00079F24 File Offset: 0x00078124
		private void ValidateUnicodeRequirement(MailMessage message, MailAddressCollection recipients, bool allowUnicode)
		{
			foreach (MailAddress mailAddress in recipients)
			{
				mailAddress.GetSmtpAddress(allowUnicode);
			}
			if (message.Sender != null)
			{
				message.Sender.GetSmtpAddress(allowUnicode);
			}
			message.From.GetSmtpAddress(allowUnicode);
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x00079F90 File Offset: 0x00078190
		private void GetConnection()
		{
			if (!this.transport.IsConnected)
			{
				this.transport.GetConnection(this.ServicePoint);
			}
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x00079FB0 File Offset: 0x000781B0
		private void Abort()
		{
			try
			{
				this.transport.Abort();
			}
			catch
			{
			}
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x00079FE0 File Offset: 0x000781E0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x00079FF0 File Offset: 0x000781F0
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				if (this.InCall && !this.cancelled)
				{
					this.cancelled = true;
					this.Abort();
				}
				if (this.transport != null && this.servicePoint != null)
				{
					this.transport.CloseIdleConnections(this.servicePoint);
				}
				if (this.timer != null)
				{
					this.timer.Dispose();
				}
				this.disposed = true;
			}
		}

		// Token: 0x040017E9 RID: 6121
		private string host;

		// Token: 0x040017EA RID: 6122
		private int port;

		// Token: 0x040017EB RID: 6123
		private bool inCall;

		// Token: 0x040017EC RID: 6124
		private bool cancelled;

		// Token: 0x040017ED RID: 6125
		private bool timedOut;

		// Token: 0x040017EE RID: 6126
		private string targetName;

		// Token: 0x040017EF RID: 6127
		private SmtpDeliveryMethod deliveryMethod;

		// Token: 0x040017F0 RID: 6128
		private SmtpDeliveryFormat deliveryFormat;

		// Token: 0x040017F1 RID: 6129
		private string pickupDirectoryLocation;

		// Token: 0x040017F2 RID: 6130
		private SmtpTransport transport;

		// Token: 0x040017F3 RID: 6131
		private MailMessage message;

		// Token: 0x040017F4 RID: 6132
		private MailWriter writer;

		// Token: 0x040017F5 RID: 6133
		private MailAddressCollection recipients;

		// Token: 0x040017F6 RID: 6134
		private SendOrPostCallback onSendCompletedDelegate;

		// Token: 0x040017F7 RID: 6135
		private Timer timer;

		// Token: 0x040017F8 RID: 6136
		private static volatile MailSettingsSectionGroupInternal mailConfiguration;

		// Token: 0x040017F9 RID: 6137
		private ContextAwareResult operationCompletedResult;

		// Token: 0x040017FA RID: 6138
		private AsyncOperation asyncOp;

		// Token: 0x040017FB RID: 6139
		private static AsyncCallback _ContextSafeCompleteCallback = new AsyncCallback(SmtpClient.ContextSafeCompleteCallback);

		// Token: 0x040017FC RID: 6140
		private static int defaultPort = 25;

		// Token: 0x040017FD RID: 6141
		internal string clientDomain;

		// Token: 0x040017FE RID: 6142
		private bool disposed;

		// Token: 0x040017FF RID: 6143
		private bool servicePointChanged;

		// Token: 0x04001800 RID: 6144
		private ServicePoint servicePoint;

		// Token: 0x04001801 RID: 6145
		private SmtpFailedRecipientException failedRecipientException;

		// Token: 0x04001802 RID: 6146
		private const int maxPortValue = 65535;
	}
}
