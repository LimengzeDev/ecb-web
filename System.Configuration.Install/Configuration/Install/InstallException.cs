using System;
using System.Runtime.Serialization;

namespace System.Configuration.Install
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class InstallException : SystemException
	{
		// Token: 0x06000089 RID: 137 RVA: 0x000048D1 File Offset: 0x00002AD1
		public InstallException()
		{
			base.HResult = -2146232057;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000048E4 File Offset: 0x00002AE4
		public InstallException(string message) : base(message)
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000048ED File Offset: 0x00002AED
		public InstallException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000048F7 File Offset: 0x00002AF7
		protected InstallException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
