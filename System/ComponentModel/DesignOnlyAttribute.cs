using System;

namespace System.ComponentModel
{
	// Token: 0x02000543 RID: 1347
	[AttributeUsage(AttributeTargets.All)]
	public sealed class DesignOnlyAttribute : Attribute
	{
		// Token: 0x060032B6 RID: 12982 RVA: 0x000E1F17 File Offset: 0x000E0117
		public DesignOnlyAttribute(bool isDesignOnly)
		{
			this.isDesignOnly = isDesignOnly;
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060032B7 RID: 12983 RVA: 0x000E1F26 File Offset: 0x000E0126
		public bool IsDesignOnly
		{
			get
			{
				return this.isDesignOnly;
			}
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x000E1F2E File Offset: 0x000E012E
		public override bool IsDefaultAttribute()
		{
			return this.IsDesignOnly == DesignOnlyAttribute.Default.IsDesignOnly;
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x000E1F44 File Offset: 0x000E0144
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DesignOnlyAttribute designOnlyAttribute = obj as DesignOnlyAttribute;
			return designOnlyAttribute != null && designOnlyAttribute.isDesignOnly == this.isDesignOnly;
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x000E1F71 File Offset: 0x000E0171
		public override int GetHashCode()
		{
			return this.isDesignOnly.GetHashCode();
		}

		// Token: 0x04002977 RID: 10615
		private bool isDesignOnly;

		// Token: 0x04002978 RID: 10616
		public static readonly DesignOnlyAttribute Yes = new DesignOnlyAttribute(true);

		// Token: 0x04002979 RID: 10617
		public static readonly DesignOnlyAttribute No = new DesignOnlyAttribute(false);

		// Token: 0x0400297A RID: 10618
		public static readonly DesignOnlyAttribute Default = DesignOnlyAttribute.No;
	}
}
