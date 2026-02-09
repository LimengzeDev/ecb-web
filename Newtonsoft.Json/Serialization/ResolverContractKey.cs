using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008E RID: 142
	internal struct ResolverContractKey : IEquatable<ResolverContractKey>
	{
		// Token: 0x06000715 RID: 1813 RVA: 0x000188F7 File Offset: 0x00016AF7
		public ResolverContractKey(Type resolverType, Type contractType)
		{
			this._resolverType = resolverType;
			this._contractType = contractType;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00018907 File Offset: 0x00016B07
		public override int GetHashCode()
		{
			return this._resolverType.GetHashCode() ^ this._contractType.GetHashCode();
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00018920 File Offset: 0x00016B20
		public override bool Equals(object obj)
		{
			return obj is ResolverContractKey && this.Equals((ResolverContractKey)obj);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00018938 File Offset: 0x00016B38
		public bool Equals(ResolverContractKey other)
		{
			return this._resolverType == other._resolverType && this._contractType == other._contractType;
		}

		// Token: 0x04000200 RID: 512
		private readonly Type _resolverType;

		// Token: 0x04000201 RID: 513
		private readonly Type _contractType;
	}
}
