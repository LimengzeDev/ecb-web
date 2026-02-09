using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x0200028B RID: 651
	[Serializable]
	public class SmtpFailedRecipientException : SmtpException, ISerializable
	{
		// Token: 0x0600184C RID: 6220 RVA: 0x0007BBC7 File Offset: 0x00079DC7
		public SmtpFailedRecipientException()
		{
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0007BBCF File Offset: 0x00079DCF
		public SmtpFailedRecipientException(string message) : base(message)
		{
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x0007BBD8 File Offset: 0x00079DD8
		public SmtpFailedRecipientException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x0007BBE2 File Offset: 0x00079DE2
		protected SmtpFailedRecipientException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.failedRecipient = info.GetString("failedRecipient");
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x0007BBFD File Offset: 0x00079DFD
		public SmtpFailedRecipientException(SmtpStatusCode statusCode, string failedRecipient) : base(statusCode)
		{
			this.failedRecipient = failedRecipient;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x0007BC0D File Offset: 0x00079E0D
		public SmtpFailedRecipientException(SmtpStatusCode statusCode, string failedRecipient, string serverResponse) : base(statusCode, serverResponse, true)
		{
			this.failedRecipient = failedRecipient;
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x0007BC1F File Offset: 0x00079E1F
		public SmtpFailedRecipientException(string message, string failedRecipient, Exception innerException) : base(message, innerException)
		{
			this.failedRecipient = failedRecipient;
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x0007BC30 File Offset: 0x00079E30
		public string FailedRecipient
		{
			get
			{
				return this.failedRecipient;
			}
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x0007BC38 File Offset: 0x00079E38
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			this.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0007BC42 File Offset: 0x00079E42
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
			serializationInfo.AddValue("failedRecipient", this.failedRecipient, typeof(string));
		}

		// Token: 0x0400183C RID: 6204
		private string failedRecipient;

		// Token: 0x0400183D RID: 6205
		internal bool fatal;
	}
}
