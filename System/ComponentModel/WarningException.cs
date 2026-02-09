using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005B9 RID: 1465
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[Serializable]
	public class WarningException : SystemException
	{
		// Token: 0x060036F2 RID: 14066 RVA: 0x000EECC1 File Offset: 0x000ECEC1
		public WarningException() : this(null, null, null)
		{
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x000EECCC File Offset: 0x000ECECC
		public WarningException(string message) : this(message, null, null)
		{
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x000EECD7 File Offset: 0x000ECED7
		public WarningException(string message, string helpUrl) : this(message, helpUrl, null)
		{
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x000EECE2 File Offset: 0x000ECEE2
		public WarningException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x000EECEC File Offset: 0x000ECEEC
		public WarningException(string message, string helpUrl, string helpTopic) : base(message)
		{
			this.helpUrl = helpUrl;
			this.helpTopic = helpTopic;
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x000EED04 File Offset: 0x000ECF04
		protected WarningException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.helpUrl = (string)info.GetValue("helpUrl", typeof(string));
			this.helpTopic = (string)info.GetValue("helpTopic", typeof(string));
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x060036F8 RID: 14072 RVA: 0x000EED59 File Offset: 0x000ECF59
		public string HelpUrl
		{
			get
			{
				return this.helpUrl;
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x060036F9 RID: 14073 RVA: 0x000EED61 File Offset: 0x000ECF61
		public string HelpTopic
		{
			get
			{
				return this.helpTopic;
			}
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x000EED69 File Offset: 0x000ECF69
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("helpUrl", this.helpUrl);
			info.AddValue("helpTopic", this.helpTopic);
			base.GetObjectData(info, context);
		}

		// Token: 0x04002A9C RID: 10908
		private readonly string helpUrl;

		// Token: 0x04002A9D RID: 10909
		private readonly string helpTopic;
	}
}
