using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002AE RID: 686
	public class FtrDocument
	{
		// Token: 0x06001EC3 RID: 7875 RVA: 0x00048F64 File Offset: 0x00047164
		public FtrDocument()
		{
			this.ftr = new CT_Ftr();
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x00048F78 File Offset: 0x00047178
		public static FtrDocument Parse(XmlDocument doc, XmlNamespaceManager namespaceMgr)
		{
			CT_Ftr ct_Ftr = CT_Ftr.Parse(doc.DocumentElement, namespaceMgr);
			return new FtrDocument(ct_Ftr);
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x00048F98 File Offset: 0x00047198
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.ftr.Write(streamWriter);
			}
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x00048FD4 File Offset: 0x000471D4
		public FtrDocument(CT_Ftr ftr)
		{
			this.ftr = ftr;
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x00048FE3 File Offset: 0x000471E3
		public CT_Ftr Ftr
		{
			get
			{
				return this.ftr;
			}
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x00048FEB File Offset: 0x000471EB
		public void SetFtr(CT_Ftr ftr)
		{
			this.ftr = ftr;
		}

		// Token: 0x04000F9C RID: 3996
		private CT_Ftr ftr;
	}
}
