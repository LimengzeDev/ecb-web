using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200014F RID: 335
	[Serializable]
	public class IllegalVariantTypeException : VariantTypeException
	{
		// Token: 0x060009A0 RID: 2464 RVA: 0x00025FB0 File Offset: 0x000241B0
		public IllegalVariantTypeException(long variantType, object value, string msg) : base(variantType, value, msg)
		{
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00025FBC File Offset: 0x000241BC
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
