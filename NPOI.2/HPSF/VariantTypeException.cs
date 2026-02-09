using System;

namespace NPOI.HPSF
{
	// Token: 0x02000049 RID: 73
	public abstract class VariantTypeException : HPSFException
	{
		// Token: 0x06000258 RID: 600 RVA: 0x00006BCA File Offset: 0x00004DCA
		public VariantTypeException(long variantType, object value, string msg) : base(msg)
		{
			this.variantType = variantType;
			this.value = value;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00006BE1 File Offset: 0x00004DE1
		public long VariantType
		{
			get
			{
				return this.variantType;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00006BE9 File Offset: 0x00004DE9
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x04000129 RID: 297
		private object value;

		// Token: 0x0400012A RID: 298
		private long variantType;
	}
}
