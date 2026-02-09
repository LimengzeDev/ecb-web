using System;

namespace System.ComponentModel
{
	// Token: 0x0200051D RID: 1309
	[AttributeUsage(AttributeTargets.All)]
	public sealed class BrowsableAttribute : Attribute
	{
		// Token: 0x060031B8 RID: 12728 RVA: 0x000DF83C File Offset: 0x000DDA3C
		public BrowsableAttribute(bool browsable)
		{
			this.browsable = browsable;
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x060031B9 RID: 12729 RVA: 0x000DF852 File Offset: 0x000DDA52
		public bool Browsable
		{
			get
			{
				return this.browsable;
			}
		}

		// Token: 0x060031BA RID: 12730 RVA: 0x000DF85C File Offset: 0x000DDA5C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			BrowsableAttribute browsableAttribute = obj as BrowsableAttribute;
			return browsableAttribute != null && browsableAttribute.Browsable == this.browsable;
		}

		// Token: 0x060031BB RID: 12731 RVA: 0x000DF889 File Offset: 0x000DDA89
		public override int GetHashCode()
		{
			return this.browsable.GetHashCode();
		}

		// Token: 0x060031BC RID: 12732 RVA: 0x000DF896 File Offset: 0x000DDA96
		public override bool IsDefaultAttribute()
		{
			return this.Equals(BrowsableAttribute.Default);
		}

		// Token: 0x0400291D RID: 10525
		public static readonly BrowsableAttribute Yes = new BrowsableAttribute(true);

		// Token: 0x0400291E RID: 10526
		public static readonly BrowsableAttribute No = new BrowsableAttribute(false);

		// Token: 0x0400291F RID: 10527
		public static readonly BrowsableAttribute Default = BrowsableAttribute.Yes;

		// Token: 0x04002920 RID: 10528
		private bool browsable = true;
	}
}
