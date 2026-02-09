using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200003A RID: 58
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class DataReference : EncryptedReference
	{
		// Token: 0x060001A3 RID: 419 RVA: 0x00007DAA File Offset: 0x00005FAA
		public DataReference()
		{
			base.ReferenceType = "DataReference";
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00007DBD File Offset: 0x00005FBD
		public DataReference(string uri) : base(uri)
		{
			base.ReferenceType = "DataReference";
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00007DD1 File Offset: 0x00005FD1
		public DataReference(string uri, TransformChain transformChain) : base(uri, transformChain)
		{
			base.ReferenceType = "DataReference";
		}
	}
}
