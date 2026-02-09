using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x0200028A RID: 650
	[Serializable]
	public class SmtpException : Exception, ISerializable
	{
		// Token: 0x0600183E RID: 6206 RVA: 0x0007B8A1 File Offset: 0x00079AA1
		private static string GetMessageForStatus(SmtpStatusCode statusCode, string serverResponse)
		{
			return SmtpException.GetMessageForStatus(statusCode) + " " + SR.GetString("MailServerResponse", new object[]
			{
				serverResponse
			});
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x0007B8C8 File Offset: 0x00079AC8
		private static string GetMessageForStatus(SmtpStatusCode statusCode)
		{
			if (statusCode <= SmtpStatusCode.UserNotLocalWillForward)
			{
				if (statusCode <= SmtpStatusCode.ServiceReady)
				{
					if (statusCode == SmtpStatusCode.SystemStatus)
					{
						return SR.GetString("SmtpSystemStatus");
					}
					if (statusCode == SmtpStatusCode.HelpMessage)
					{
						return SR.GetString("SmtpHelpMessage");
					}
					if (statusCode == SmtpStatusCode.ServiceReady)
					{
						return SR.GetString("SmtpServiceReady");
					}
				}
				else
				{
					if (statusCode == SmtpStatusCode.ServiceClosingTransmissionChannel)
					{
						return SR.GetString("SmtpServiceClosingTransmissionChannel");
					}
					if (statusCode == SmtpStatusCode.Ok)
					{
						return SR.GetString("SmtpOK");
					}
					if (statusCode == SmtpStatusCode.UserNotLocalWillForward)
					{
						return SR.GetString("SmtpUserNotLocalWillForward");
					}
				}
			}
			else if (statusCode <= SmtpStatusCode.ClientNotPermitted)
			{
				if (statusCode == SmtpStatusCode.StartMailInput)
				{
					return SR.GetString("SmtpStartMailInput");
				}
				if (statusCode == SmtpStatusCode.ServiceNotAvailable)
				{
					return SR.GetString("SmtpServiceNotAvailable");
				}
				switch (statusCode)
				{
				case SmtpStatusCode.MailboxBusy:
					return SR.GetString("SmtpMailboxBusy");
				case SmtpStatusCode.LocalErrorInProcessing:
					return SR.GetString("SmtpLocalErrorInProcessing");
				case SmtpStatusCode.InsufficientStorage:
					return SR.GetString("SmtpInsufficientStorage");
				case SmtpStatusCode.ClientNotPermitted:
					return SR.GetString("SmtpClientNotPermitted");
				}
			}
			else
			{
				switch (statusCode)
				{
				case SmtpStatusCode.CommandUnrecognized:
					break;
				case SmtpStatusCode.SyntaxError:
					return SR.GetString("SmtpSyntaxError");
				case SmtpStatusCode.CommandNotImplemented:
					return SR.GetString("SmtpCommandNotImplemented");
				case SmtpStatusCode.BadCommandSequence:
					return SR.GetString("SmtpBadCommandSequence");
				case SmtpStatusCode.CommandParameterNotImplemented:
					return SR.GetString("SmtpCommandParameterNotImplemented");
				default:
					if (statusCode == SmtpStatusCode.MustIssueStartTlsFirst)
					{
						return SR.GetString("SmtpMustIssueStartTlsFirst");
					}
					switch (statusCode)
					{
					case SmtpStatusCode.MailboxUnavailable:
						return SR.GetString("SmtpMailboxUnavailable");
					case SmtpStatusCode.UserNotLocalTryAlternatePath:
						return SR.GetString("SmtpUserNotLocalTryAlternatePath");
					case SmtpStatusCode.ExceededStorageAllocation:
						return SR.GetString("SmtpExceededStorageAllocation");
					case SmtpStatusCode.MailboxNameNotAllowed:
						return SR.GetString("SmtpMailboxNameNotAllowed");
					case SmtpStatusCode.TransactionFailed:
						return SR.GetString("SmtpTransactionFailed");
					}
					break;
				}
			}
			return SR.GetString("SmtpCommandUnrecognized");
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x0007BAB8 File Offset: 0x00079CB8
		public SmtpException(SmtpStatusCode statusCode) : base(SmtpException.GetMessageForStatus(statusCode))
		{
			this.statusCode = statusCode;
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x0007BAD4 File Offset: 0x00079CD4
		public SmtpException(SmtpStatusCode statusCode, string message) : base(message)
		{
			this.statusCode = statusCode;
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x0007BAEB File Offset: 0x00079CEB
		public SmtpException() : this(SmtpStatusCode.GeneralFailure)
		{
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x0007BAF4 File Offset: 0x00079CF4
		public SmtpException(string message) : base(message)
		{
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x0007BB04 File Offset: 0x00079D04
		public SmtpException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x0007BB15 File Offset: 0x00079D15
		protected SmtpException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
			this.statusCode = (SmtpStatusCode)serializationInfo.GetInt32("Status");
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x0007BB37 File Offset: 0x00079D37
		internal SmtpException(SmtpStatusCode statusCode, string serverMessage, bool serverResponse) : base(SmtpException.GetMessageForStatus(statusCode, serverMessage))
		{
			this.statusCode = statusCode;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x0007BB54 File Offset: 0x00079D54
		internal SmtpException(string message, string serverResponse) : base(message + " " + SR.GetString("MailServerResponse", new object[]
		{
			serverResponse
		}))
		{
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x0007BB82 File Offset: 0x00079D82
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			this.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x0007BB8C File Offset: 0x00079D8C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
			serializationInfo.AddValue("Status", (int)this.statusCode, typeof(int));
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x0600184A RID: 6218 RVA: 0x0007BBB6 File Offset: 0x00079DB6
		// (set) Token: 0x0600184B RID: 6219 RVA: 0x0007BBBE File Offset: 0x00079DBE
		public SmtpStatusCode StatusCode
		{
			get
			{
				return this.statusCode;
			}
			set
			{
				this.statusCode = value;
			}
		}

		// Token: 0x0400183B RID: 6203
		private SmtpStatusCode statusCode = SmtpStatusCode.GeneralFailure;
	}
}
