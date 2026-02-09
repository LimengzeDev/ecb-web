using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.Model
{
	// Token: 0x0200009B RID: 155
	public class XMLParagraph
	{
		// Token: 0x060008FA RID: 2298 RVA: 0x000233CE File Offset: 0x000215CE
		public XMLParagraph(CT_P paragraph)
		{
			this.paragraph = paragraph;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x000233DD File Offset: 0x000215DD
		public CT_P GetCTP()
		{
			return this.paragraph;
		}

		// Token: 0x0400020A RID: 522
		protected CT_P paragraph;
	}
}
