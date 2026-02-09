using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Spreadsheet.Document
{
	// Token: 0x02000225 RID: 549
	public class ExternalLinkDocument
	{
		// Token: 0x06001597 RID: 5527 RVA: 0x00033A83 File Offset: 0x00031C83
		public ExternalLinkDocument()
		{
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x00033A8B File Offset: 0x00031C8B
		public ExternalLinkDocument(CT_ExternalLink link)
		{
			this.link = link;
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x00033A9C File Offset: 0x00031C9C
		public static ExternalLinkDocument Parse(XmlDocument xmldoc, XmlNamespaceManager namespaceMgr)
		{
			CT_ExternalLink ct_ExternalLink = CT_ExternalLink.Parse(xmldoc.DocumentElement, namespaceMgr);
			return new ExternalLinkDocument(ct_ExternalLink);
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x0600159A RID: 5530 RVA: 0x00033ABC File Offset: 0x00031CBC
		// (set) Token: 0x0600159B RID: 5531 RVA: 0x00033AC4 File Offset: 0x00031CC4
		public CT_ExternalLink ExternalLink
		{
			get
			{
				return this.link;
			}
			set
			{
				this.link = value;
			}
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x00033AD0 File Offset: 0x00031CD0
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.link.Write(streamWriter);
			}
		}

		// Token: 0x04000BAD RID: 2989
		private CT_ExternalLink link;
	}
}
