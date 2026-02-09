using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;

namespace System.Resources
{
	// Token: 0x020000F0 RID: 240
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class ResXResourceSet : ResourceSet
	{
		// Token: 0x06000390 RID: 912 RVA: 0x0000B25D File Offset: 0x0000945D
		public ResXResourceSet(string fileName)
		{
			this.Reader = new ResXResourceReader(fileName);
			this.Table = new Hashtable();
			this.ReadResources();
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000B282 File Offset: 0x00009482
		public ResXResourceSet(Stream stream)
		{
			this.Reader = new ResXResourceReader(stream);
			this.Table = new Hashtable();
			this.ReadResources();
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000B2A7 File Offset: 0x000094A7
		public override Type GetDefaultReader()
		{
			return typeof(ResXResourceReader);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000B2B3 File Offset: 0x000094B3
		public override Type GetDefaultWriter()
		{
			return typeof(ResXResourceWriter);
		}
	}
}
