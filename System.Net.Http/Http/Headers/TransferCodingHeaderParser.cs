using System;

namespace System.Net.Http.Headers
{
	// Token: 0x02000033 RID: 51
	internal class TransferCodingHeaderParser : BaseHeaderParser
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x0000B8C2 File Offset: 0x00009AC2
		private TransferCodingHeaderParser(bool supportsMultipleValues, Func<TransferCodingHeaderValue> transferCodingCreator) : base(supportsMultipleValues)
		{
			this.transferCodingCreator = transferCodingCreator;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000B8D4 File Offset: 0x00009AD4
		protected override int GetParsedValueLength(string value, int startIndex, object storeValue, out object parsedValue)
		{
			TransferCodingHeaderValue transferCodingHeaderValue = null;
			int transferCodingLength = TransferCodingHeaderValue.GetTransferCodingLength(value, startIndex, this.transferCodingCreator, out transferCodingHeaderValue);
			parsedValue = transferCodingHeaderValue;
			return transferCodingLength;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000B8F8 File Offset: 0x00009AF8
		private static TransferCodingHeaderValue CreateTransferCoding()
		{
			return new TransferCodingHeaderValue();
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000B8FF File Offset: 0x00009AFF
		private static TransferCodingHeaderValue CreateTransferCodingWithQuality()
		{
			return new TransferCodingWithQualityHeaderValue();
		}

		// Token: 0x040000C7 RID: 199
		private Func<TransferCodingHeaderValue> transferCodingCreator;

		// Token: 0x040000C8 RID: 200
		internal static readonly TransferCodingHeaderParser SingleValueParser = new TransferCodingHeaderParser(false, new Func<TransferCodingHeaderValue>(TransferCodingHeaderParser.CreateTransferCoding));

		// Token: 0x040000C9 RID: 201
		internal static readonly TransferCodingHeaderParser MultipleValueParser = new TransferCodingHeaderParser(true, new Func<TransferCodingHeaderValue>(TransferCodingHeaderParser.CreateTransferCoding));

		// Token: 0x040000CA RID: 202
		internal static readonly TransferCodingHeaderParser SingleValueWithQualityParser = new TransferCodingHeaderParser(false, new Func<TransferCodingHeaderValue>(TransferCodingHeaderParser.CreateTransferCodingWithQuality));

		// Token: 0x040000CB RID: 203
		internal static readonly TransferCodingHeaderParser MultipleValueWithQualityParser = new TransferCodingHeaderParser(true, new Func<TransferCodingHeaderValue>(TransferCodingHeaderParser.CreateTransferCodingWithQuality));
	}
}
