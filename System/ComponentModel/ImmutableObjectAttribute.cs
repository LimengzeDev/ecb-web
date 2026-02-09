using System;

namespace System.ComponentModel
{
	// Token: 0x02000563 RID: 1379
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ImmutableObjectAttribute : Attribute
	{
		// Token: 0x06003398 RID: 13208 RVA: 0x000E34B7 File Offset: 0x000E16B7
		public ImmutableObjectAttribute(bool immutable)
		{
			this.immutable = immutable;
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06003399 RID: 13209 RVA: 0x000E34CD File Offset: 0x000E16CD
		public bool Immutable
		{
			get
			{
				return this.immutable;
			}
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x000E34D8 File Offset: 0x000E16D8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ImmutableObjectAttribute immutableObjectAttribute = obj as ImmutableObjectAttribute;
			return immutableObjectAttribute != null && immutableObjectAttribute.Immutable == this.immutable;
		}

		// Token: 0x0600339B RID: 13211 RVA: 0x000E3505 File Offset: 0x000E1705
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x000E350D File Offset: 0x000E170D
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ImmutableObjectAttribute.Default);
		}

		// Token: 0x0400299D RID: 10653
		public static readonly ImmutableObjectAttribute Yes = new ImmutableObjectAttribute(true);

		// Token: 0x0400299E RID: 10654
		public static readonly ImmutableObjectAttribute No = new ImmutableObjectAttribute(false);

		// Token: 0x0400299F RID: 10655
		public static readonly ImmutableObjectAttribute Default = ImmutableObjectAttribute.No;

		// Token: 0x040029A0 RID: 10656
		private bool immutable = true;
	}
}
