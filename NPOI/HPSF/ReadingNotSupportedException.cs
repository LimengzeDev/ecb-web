using System;

namespace NPOI.HPSF
{
	// Token: 0x0200015B RID: 347
	[Serializable]
	public class ReadingNotSupportedException : UnsupportedVariantTypeException
	{
		// Token: 0x060009EF RID: 2543 RVA: 0x00027295 File Offset: 0x00025495
		public ReadingNotSupportedException(long variantType, object value) : base(variantType, value)
		{
		}
	}
}
