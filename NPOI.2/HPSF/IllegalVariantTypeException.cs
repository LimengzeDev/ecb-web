using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000372 RID: 882
	public class IllegalVariantTypeException : VariantTypeException
	{
		// Token: 0x0600208A RID: 8330 RVA: 0x0005E79B File Offset: 0x0005C99B
		public IllegalVariantTypeException(long variantType, object value, string msg) : base(variantType, value, msg)
		{
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x0005E7A8 File Offset: 0x0005C9A8
		public IllegalVariantTypeException(long variantType, object value) : this(variantType, value, string.Concat(new object[]
		{
			"The variant type ",
			variantType,
			" (",
			Variant.GetVariantName(variantType),
			", ",
			HexDump.ToHex(variantType),
			") is illegal in this context."
		}))
		{
		}
	}
}
