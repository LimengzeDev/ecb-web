using System;

namespace System.ComponentModel
{
	// Token: 0x020005BE RID: 1470
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ParenthesizePropertyNameAttribute : Attribute
	{
		// Token: 0x06003713 RID: 14099 RVA: 0x000EF067 File Offset: 0x000ED267
		public ParenthesizePropertyNameAttribute() : this(false)
		{
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x000EF070 File Offset: 0x000ED270
		public ParenthesizePropertyNameAttribute(bool needParenthesis)
		{
			this.needParenthesis = needParenthesis;
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06003715 RID: 14101 RVA: 0x000EF07F File Offset: 0x000ED27F
		public bool NeedParenthesis
		{
			get
			{
				return this.needParenthesis;
			}
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x000EF087 File Offset: 0x000ED287
		public override bool Equals(object o)
		{
			return o is ParenthesizePropertyNameAttribute && ((ParenthesizePropertyNameAttribute)o).NeedParenthesis == this.needParenthesis;
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x000EF0A6 File Offset: 0x000ED2A6
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x000EF0AE File Offset: 0x000ED2AE
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ParenthesizePropertyNameAttribute.Default);
		}

		// Token: 0x04002AAD RID: 10925
		public static readonly ParenthesizePropertyNameAttribute Default = new ParenthesizePropertyNameAttribute();

		// Token: 0x04002AAE RID: 10926
		private bool needParenthesis;
	}
}
