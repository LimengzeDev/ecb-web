using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200013D RID: 317
	internal class TempAssemblyCacheKey
	{
		// Token: 0x060016E9 RID: 5865 RVA: 0x00065F0D File Offset: 0x0006410D
		internal TempAssemblyCacheKey(string ns, object type)
		{
			this.type = type;
			this.ns = ns;
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x00065F24 File Offset: 0x00064124
		public override bool Equals(object o)
		{
			TempAssemblyCacheKey tempAssemblyCacheKey = o as TempAssemblyCacheKey;
			return tempAssemblyCacheKey != null && tempAssemblyCacheKey.type == this.type && tempAssemblyCacheKey.ns == this.ns;
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x00065F5E File Offset: 0x0006415E
		public override int GetHashCode()
		{
			return ((this.ns != null) ? this.ns.GetHashCode() : 0) ^ ((this.type != null) ? this.type.GetHashCode() : 0);
		}

		// Token: 0x04000AAA RID: 2730
		private string ns;

		// Token: 0x04000AAB RID: 2731
		private object type;
	}
}
