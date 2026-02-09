using System;

namespace NPOI.HPSF
{
	// Token: 0x02000165 RID: 357
	[Serializable]
	public class WritingNotSupportedException : UnsupportedVariantTypeException
	{
		// Token: 0x06000A65 RID: 2661 RVA: 0x00028CC2 File Offset: 0x00026EC2
		public WritingNotSupportedException(long variantType, object value) : base(variantType, value)
		{
		}
	}
}
