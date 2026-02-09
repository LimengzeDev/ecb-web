using System;
using System.Text;

namespace HtmlAgilityPack
{
	// Token: 0x02000011 RID: 17
	internal class EncodingFoundException : Exception
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x000066ED File Offset: 0x000048ED
		internal EncodingFoundException(Encoding encoding)
		{
			this._encoding = encoding;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000066FC File Offset: 0x000048FC
		internal Encoding Encoding
		{
			get
			{
				return this._encoding;
			}
		}

		// Token: 0x0400004D RID: 77
		private Encoding _encoding;
	}
}
