using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005C8 RID: 1480
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public class CheckoutException : ExternalException
	{
		// Token: 0x06003747 RID: 14151 RVA: 0x000EF7E6 File Offset: 0x000ED9E6
		public CheckoutException()
		{
		}

		// Token: 0x06003748 RID: 14152 RVA: 0x000EF7EE File Offset: 0x000ED9EE
		public CheckoutException(string message) : base(message)
		{
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x000EF7F7 File Offset: 0x000ED9F7
		public CheckoutException(string message, int errorCode) : base(message, errorCode)
		{
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x000EF801 File Offset: 0x000EDA01
		protected CheckoutException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x0600374B RID: 14155 RVA: 0x000EF80B File Offset: 0x000EDA0B
		public CheckoutException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x04002AC8 RID: 10952
		public static readonly CheckoutException Canceled = new CheckoutException(SR.GetString("CHECKOUTCanceled"), -2147467260);
	}
}
