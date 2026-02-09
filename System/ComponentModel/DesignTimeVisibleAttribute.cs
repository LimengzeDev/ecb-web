using System;

namespace System.ComponentModel
{
	// Token: 0x02000544 RID: 1348
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
	public sealed class DesignTimeVisibleAttribute : Attribute
	{
		// Token: 0x060032BC RID: 12988 RVA: 0x000E1FA0 File Offset: 0x000E01A0
		public DesignTimeVisibleAttribute(bool visible)
		{
			this.visible = visible;
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x000E1FAF File Offset: 0x000E01AF
		public DesignTimeVisibleAttribute()
		{
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060032BE RID: 12990 RVA: 0x000E1FB7 File Offset: 0x000E01B7
		public bool Visible
		{
			get
			{
				return this.visible;
			}
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x000E1FC0 File Offset: 0x000E01C0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DesignTimeVisibleAttribute designTimeVisibleAttribute = obj as DesignTimeVisibleAttribute;
			return designTimeVisibleAttribute != null && designTimeVisibleAttribute.Visible == this.visible;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x000E1FED File Offset: 0x000E01ED
		public override int GetHashCode()
		{
			return typeof(DesignTimeVisibleAttribute).GetHashCode() ^ (this.visible ? -1 : 0);
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x000E200B File Offset: 0x000E020B
		public override bool IsDefaultAttribute()
		{
			return this.Visible == DesignTimeVisibleAttribute.Default.Visible;
		}

		// Token: 0x0400297B RID: 10619
		private bool visible;

		// Token: 0x0400297C RID: 10620
		public static readonly DesignTimeVisibleAttribute Yes = new DesignTimeVisibleAttribute(true);

		// Token: 0x0400297D RID: 10621
		public static readonly DesignTimeVisibleAttribute No = new DesignTimeVisibleAttribute(false);

		// Token: 0x0400297E RID: 10622
		public static readonly DesignTimeVisibleAttribute Default = DesignTimeVisibleAttribute.Yes;
	}
}
