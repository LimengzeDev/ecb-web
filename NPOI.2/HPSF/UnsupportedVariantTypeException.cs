using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200004A RID: 74
	public abstract class UnsupportedVariantTypeException : VariantTypeException
	{
		// Token: 0x0600025B RID: 603 RVA: 0x00006BF4 File Offset: 0x00004DF4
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
