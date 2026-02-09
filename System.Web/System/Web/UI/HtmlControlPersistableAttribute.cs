using System;

namespace System.Web.UI
{
	// Token: 0x02000290 RID: 656
	[AttributeUsage(AttributeTargets.Property)]
	internal sealed class HtmlControlPersistableAttribute : Attribute
	{
		// Token: 0x06001EF9 RID: 7929 RVA: 0x000634A9 File Offset: 0x000616A9
		internal HtmlControlPersistableAttribute(bool persistable)
		{
			this.persistable = persistable;
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001EFA RID: 7930 RVA: 0x000634BF File Offset: 0x000616BF
		internal bool HtmlControlPersistable
		{
			get
			{
				return this.persistable;
			}
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x000634C8 File Offset: 0x000616C8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			HtmlControlPersistableAttribute htmlControlPersistableAttribute = obj as HtmlControlPersistableAttribute;
			return htmlControlPersistableAttribute != null && htmlControlPersistableAttribute.HtmlControlPersistable == this.persistable;
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x000634F5 File Offset: 0x000616F5
		public override int GetHashCode()
		{
			return this.persistable.GetHashCode();
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x00063502 File Offset: 0x00061702
		public override bool IsDefaultAttribute()
		{
			return this.Equals(HtmlControlPersistableAttribute.Default);
		}

		// Token: 0x040019C0 RID: 6592
		internal static readonly HtmlControlPersistableAttribute Yes = new HtmlControlPersistableAttribute(true);

		// Token: 0x040019C1 RID: 6593
		internal static readonly HtmlControlPersistableAttribute No = new HtmlControlPersistableAttribute(false);

		// Token: 0x040019C2 RID: 6594
		internal static readonly HtmlControlPersistableAttribute Default = HtmlControlPersistableAttribute.Yes;

		// Token: 0x040019C3 RID: 6595
		private bool persistable = true;
	}
}
