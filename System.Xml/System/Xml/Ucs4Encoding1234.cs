using System;

namespace System.Xml
{
	// Token: 0x02000085 RID: 133
	internal class Ucs4Encoding1234 : Ucs4Encoding
	{
		// Token: 0x060004E5 RID: 1253 RVA: 0x0001284B File Offset: 0x00010A4B
		public Ucs4Encoding1234()
		{
			this.ucs4Decoder = new Ucs4Decoder1234();
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0001285E File Offset: 0x00010A5E
		public override string EncodingName
		{
			get
			{
				return "ucs-4 (Bigendian)";
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00012865 File Offset: 0x00010A65
		public override byte[] GetPreamble()
		{
			return new byte[]
			{
				0,
				0,
				254,
				byte.MaxValue
			};
		}
	}
}
