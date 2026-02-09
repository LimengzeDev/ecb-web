using System;

namespace System.ComponentModel
{
	// Token: 0x0200059D RID: 1437
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ReadOnlyAttribute : Attribute
	{
		// Token: 0x0600357D RID: 13693 RVA: 0x000E80E4 File Offset: 0x000E62E4
		public ReadOnlyAttribute(bool isReadOnly)
		{
			this.isReadOnly = isReadOnly;
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x0600357E RID: 13694 RVA: 0x000E80F3 File Offset: 0x000E62F3
		public bool IsReadOnly
		{
			get
			{
				return this.isReadOnly;
			}
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x000E80FC File Offset: 0x000E62FC
		public override bool Equals(object value)
		{
			if (this == value)
			{
				return true;
			}
			ReadOnlyAttribute readOnlyAttribute = value as ReadOnlyAttribute;
			return readOnlyAttribute != null && readOnlyAttribute.IsReadOnly == this.IsReadOnly;
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x000E8129 File Offset: 0x000E6329
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003581 RID: 13697 RVA: 0x000E8131 File Offset: 0x000E6331
		public override bool IsDefaultAttribute()
		{
			return this.IsReadOnly == ReadOnlyAttribute.Default.IsReadOnly;
		}

		// Token: 0x04002A31 RID: 10801
		private bool isReadOnly;

		// Token: 0x04002A32 RID: 10802
		public static readonly ReadOnlyAttribute Yes = new ReadOnlyAttribute(true);

		// Token: 0x04002A33 RID: 10803
		public static readonly ReadOnlyAttribute No = new ReadOnlyAttribute(false);

		// Token: 0x04002A34 RID: 10804
		public static readonly ReadOnlyAttribute Default = ReadOnlyAttribute.No;
	}
}
