using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B0 RID: 688
	public class NumberingDocument
	{
		// Token: 0x06001ECE RID: 7886 RVA: 0x0004907B File Offset: 0x0004727B
		public NumberingDocument()
		{
			this.numbering = new CT_Numbering();
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x0004908E File Offset: 0x0004728E
		public NumberingDocument(CT_Numbering numbering)
		{
			this.numbering = numbering;
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06001ED0 RID: 7888 RVA: 0x0004909D File Offset: 0x0004729D
		public CT_Numbering Numbering
		{
			get
			{
				return this.numbering;
			}
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x000490A8 File Offset: 0x000472A8
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.numbering.Write(streamWriter);
			}
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x000490E4 File Offset: 0x000472E4
		public static NumberingDocument Parse(XmlDocument doc, XmlNamespaceManager NameSpaceManager)
		{
			CT_Numbering ct_Numbering = CT_Numbering.Parse(doc.DocumentElement, NameSpaceManager);
			return new NumberingDocument(ct_Numbering);
		}

		// Token: 0x04000F9E RID: 3998
		private CT_Numbering numbering;
	}
}
