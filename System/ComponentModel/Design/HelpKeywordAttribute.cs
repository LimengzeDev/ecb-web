using System;

namespace System.ComponentModel.Design
{
	// Token: 0x020005DF RID: 1503
	[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = false)]
	[Serializable]
	public sealed class HelpKeywordAttribute : Attribute
	{
		// Token: 0x060037C1 RID: 14273 RVA: 0x000F03AD File Offset: 0x000EE5AD
		public HelpKeywordAttribute()
		{
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x000F03B5 File Offset: 0x000EE5B5
		public HelpKeywordAttribute(string keyword)
		{
			if (keyword == null)
			{
				throw new ArgumentNullException("keyword");
			}
			this.contextKeyword = keyword;
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x000F03D2 File Offset: 0x000EE5D2
		public HelpKeywordAttribute(Type t)
		{
			if (t == null)
			{
				throw new ArgumentNullException("t");
			}
			this.contextKeyword = t.FullName;
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x060037C4 RID: 14276 RVA: 0x000F03FA File Offset: 0x000EE5FA
		public string HelpKeyword
		{
			get
			{
				return this.contextKeyword;
			}
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x000F0402 File Offset: 0x000EE602
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is HelpKeywordAttribute && ((HelpKeywordAttribute)obj).HelpKeyword == this.HelpKeyword);
		}

		// Token: 0x060037C6 RID: 14278 RVA: 0x000F042D File Offset: 0x000EE62D
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x000F0435 File Offset: 0x000EE635
		public override bool IsDefaultAttribute()
		{
			return this.Equals(HelpKeywordAttribute.Default);
		}

		// Token: 0x04002AE7 RID: 10983
		public static readonly HelpKeywordAttribute Default = new HelpKeywordAttribute();

		// Token: 0x04002AE8 RID: 10984
		private string contextKeyword;
	}
}
