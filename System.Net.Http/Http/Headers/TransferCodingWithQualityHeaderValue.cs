using System;

namespace System.Net.Http.Headers
{
	// Token: 0x02000035 RID: 53
	public sealed class TransferCodingWithQualityHeaderValue : TransferCodingHeaderValue, ICloneable
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000BBAA File Offset: 0x00009DAA
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000BBB7 File Offset: 0x00009DB7
		public double? Quality
		{
			get
			{
				return HeaderUtilities.GetQuality(base.Parameters);
			}
			set
			{
				HeaderUtilities.SetQuality(base.Parameters, value);
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000BBC5 File Offset: 0x00009DC5
		internal TransferCodingWithQualityHeaderValue()
		{
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000BBCD File Offset: 0x00009DCD
		public TransferCodingWithQualityHeaderValue(string value) : base(value)
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000BBD6 File Offset: 0x00009DD6
		public TransferCodingWithQualityHeaderValue(string value, double quality) : base(value)
		{
			this.Quality = new double?(quality);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000BBEB File Offset: 0x00009DEB
		private TransferCodingWithQualityHeaderValue(TransferCodingWithQualityHeaderValue source) : base(source)
		{
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000BBF4 File Offset: 0x00009DF4
		object ICloneable.Clone()
		{
			return new TransferCodingWithQualityHeaderValue(this);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000BBFC File Offset: 0x00009DFC
		public new static TransferCodingWithQualityHeaderValue Parse(string input)
		{
			int num = 0;
			return (TransferCodingWithQualityHeaderValue)TransferCodingHeaderParser.SingleValueWithQualityParser.ParseValue(input, null, ref num);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000BC20 File Offset: 0x00009E20
		public static bool TryParse(string input, out TransferCodingWithQualityHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (TransferCodingHeaderParser.SingleValueWithQualityParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (TransferCodingWithQualityHeaderValue)obj;
				return true;
			}
			return false;
		}
	}
}
