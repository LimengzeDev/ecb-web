using System;

namespace NPOI.HPSF
{
	// Token: 0x020001BE RID: 446
	public class ReadingNotSupportedException : UnsupportedVariantTypeException
	{
		// Token: 0x06001105 RID: 4357 RVA: 0x0002D56E File Offset: 0x0002B76E
		public ReadingNotSupportedException(long variantType, object value) : base(variantType, value)
		{
		}
	}
}
