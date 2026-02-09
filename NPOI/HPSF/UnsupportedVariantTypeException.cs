using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200015A RID: 346
	[Serializable]
	public abstract class UnsupportedVariantTypeException : VariantTypeException
	{
		// Token: 0x060009EE RID: 2542 RVA: 0x00027238 File Offset: 0x00025438
		public UnsupportedVariantTypeException(long variantType, object value) : base(variantType, value, string.Concat(new object[]
		{
			"HPSF does not yet support the variant type ",
			variantType,
			" (",
			Variant.GetVariantName(variantType),
			", ",
			HexDump.ToHex(variantType),
			"). If you want support for this variant type in one of the next POI releases please submit a request for enhancement (RFE) To <http://issues.apache.org/bugzilla/>! Thank you!"
		}))
		{
		}
	}
}
