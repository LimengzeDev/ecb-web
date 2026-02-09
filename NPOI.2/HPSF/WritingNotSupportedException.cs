using System;

namespace NPOI.HPSF
{
	// Token: 0x0200004B RID: 75
	public class WritingNotSupportedException : UnsupportedVariantTypeException
	{
		// Token: 0x0600025C RID: 604 RVA: 0x00006C51 File Offset: 0x00004E51
		public WritingNotSupportedException(long variantType, object value) : base(variantType, value)
		{
		}
	}
}
