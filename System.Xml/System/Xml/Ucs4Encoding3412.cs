using System;

namespace System.Xml
{
	// Token: 0x02000088 RID: 136
	internal class Ucs4Encoding3412 : Ucs4Encoding
	{
		// Token: 0x060004EE RID: 1262 RVA: 0x000128E1 File Offset: 0x00010AE1
		public Ucs4Encoding3412()
		{
			this.ucs4Decoder = new Ucs4Decoder3412();
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x000128F4 File Offset: 0x00010AF4
		public override string EncodingName
		{
			get
			{
				return "ucs-4 (order 3412)";
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000128FB File Offset: 0x00010AFB
		public override byte[] GetPreamble()
		{
			byte[] array = new byte[4];
			array[0] = 254;
			array[1] = byte.MaxValue;
			return array;
		}
	}
}
