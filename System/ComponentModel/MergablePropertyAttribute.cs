using System;

namespace System.ComponentModel
{
	// Token: 0x0200058F RID: 1423
	[AttributeUsage(AttributeTargets.All)]
	public sealed class MergablePropertyAttribute : Attribute
	{
		// Token: 0x060034EA RID: 13546 RVA: 0x000E6B0E File Offset: 0x000E4D0E
		public MergablePropertyAttribute(bool allowMerge)
		{
			this.allowMerge = allowMerge;
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x060034EB RID: 13547 RVA: 0x000E6B1D File Offset: 0x000E4D1D
		public bool AllowMerge
		{
			get
			{
				return this.allowMerge;
			}
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x000E6B28 File Offset: 0x000E4D28
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			MergablePropertyAttribute mergablePropertyAttribute = obj as MergablePropertyAttribute;
			return mergablePropertyAttribute != null && mergablePropertyAttribute.AllowMerge == this.allowMerge;
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x000E6B55 File Offset: 0x000E4D55
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x000E6B5D File Offset: 0x000E4D5D
		public override bool IsDefaultAttribute()
		{
			return this.Equals(MergablePropertyAttribute.Default);
		}

		// Token: 0x04002A10 RID: 10768
		public static readonly MergablePropertyAttribute Yes = new MergablePropertyAttribute(true);

		// Token: 0x04002A11 RID: 10769
		public static readonly MergablePropertyAttribute No = new MergablePropertyAttribute(false);

		// Token: 0x04002A12 RID: 10770
		public static readonly MergablePropertyAttribute Default = MergablePropertyAttribute.Yes;

		// Token: 0x04002A13 RID: 10771
		private bool allowMerge;
	}
}
