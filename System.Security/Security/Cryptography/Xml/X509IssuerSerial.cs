using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200004B RID: 75
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public struct X509IssuerSerial
	{
		// Token: 0x06000256 RID: 598 RVA: 0x0000A4A0 File Offset: 0x000086A0
		internal X509IssuerSerial(string issuerName, string serialNumber)
		{
			if (issuerName == null || issuerName.Length == 0)
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Arg_EmptyOrNullString"), "issuerName");
			}
			if (serialNumber == null || serialNumber.Length == 0)
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Arg_EmptyOrNullString"), "serialNumber");
			}
			this.issuerName = issuerName;
			this.serialNumber = serialNumber;
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000A4FB File Offset: 0x000086FB
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000A503 File Offset: 0x00008703
		public string IssuerName
		{
			get
			{
				return this.issuerName;
			}
			set
			{
				this.issuerName = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000A50C File Offset: 0x0000870C
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000A514 File Offset: 0x00008714
		public string SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
			set
			{
				this.serialNumber = value;
			}
		}

		// Token: 0x040003EE RID: 1006
		private string issuerName;

		// Token: 0x040003EF RID: 1007
		private string serialNumber;
	}
}
