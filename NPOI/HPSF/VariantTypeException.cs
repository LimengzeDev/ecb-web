using System;

namespace NPOI.HPSF
{
	// Token: 0x0200014E RID: 334
	[Serializable]
	public abstract class VariantTypeException : HPSFException
	{
		// Token: 0x0600099D RID: 2461 RVA: 0x00025F89 File Offset: 0x00024189
		public VariantTypeException(long variantType, object value, string msg) : base(msg)
		{
			this.variantType = variantType;
			this.value = value;
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x00025FA0 File Offset: 0x000241A0
		public long VariantType
		{
			get
			{
				return this.variantType;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x00025FA8 File Offset: 0x000241A8
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x040006F0 RID: 1776
		private object value;

		// Token: 0x040006F1 RID: 1777
		private long variantType;
	}
}
