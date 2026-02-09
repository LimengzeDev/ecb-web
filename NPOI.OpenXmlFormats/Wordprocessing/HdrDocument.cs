using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002AD RID: 685
	public class HdrDocument
	{
		// Token: 0x06001EBD RID: 7869 RVA: 0x00048ED4 File Offset: 0x000470D4
		public HdrDocument()
		{
			this.hdr = new CT_Hdr();
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x00048EE8 File Offset: 0x000470E8
		public static HdrDocument Parse(XmlDocument doc, XmlNamespaceManager namespaceMgr)
		{
			CT_Hdr ct_Hdr = CT_Hdr.Parse(doc.DocumentElement, namespaceMgr);
			return new HdrDocument(ct_Hdr);
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x00048F08 File Offset: 0x00047108
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.hdr.Write(streamWriter);
			}
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x00048F44 File Offset: 0x00047144
		public HdrDocument(CT_Hdr hdr)
		{
			this.hdr = hdr;
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x00048F53 File Offset: 0x00047153
		public CT_Hdr Hdr
		{
			get
			{
				return this.hdr;
			}
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x00048F5B File Offset: 0x0004715B
		public void SetHdr(CT_Hdr hdr)
		{
			this.hdr = hdr;
		}

		// Token: 0x04000F9B RID: 3995
		private CT_Hdr hdr;
	}
}
