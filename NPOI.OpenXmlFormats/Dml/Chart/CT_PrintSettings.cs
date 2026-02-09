using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200008F RID: 143
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_PrintSettings
	{
		// Token: 0x06000567 RID: 1383 RVA: 0x0000C60C File Offset: 0x0000A80C
		public static CT_PrintSettings Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PrintSettings ct_PrintSettings = new CT_PrintSettings();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "headerFooter")
				{
					ct_PrintSettings.headerFooter = CT_HeaderFooter.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageMargins")
				{
					ct_PrintSettings.pageMargins = CT_PageMargins.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageSetup")
				{
					ct_PrintSettings.pageSetup = CT_PageSetup.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "legacyDrawingHF")
				{
					ct_PrintSettings.legacyDrawingHF = CT_RelId.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PrintSettings;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0000C6F4 File Offset: 0x0000A8F4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.headerFooter != null)
			{
				this.headerFooter.Write(sw, "headerFooter");
			}
			if (this.pageMargins != null)
			{
				this.pageMargins.Write(sw, "pageMargins");
			}
			if (this.pageSetup != null)
			{
				this.pageSetup.Write(sw, "pageSetup");
			}
			if (this.legacyDrawingHF != null)
			{
				this.legacyDrawingHF.Write(sw, "legacyDrawingHF");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0000C792 File Offset: 0x0000A992
		public CT_HeaderFooter AddNewHeaderFooter()
		{
			this.headerFooterField = new CT_HeaderFooter();
			return this.headerFooterField;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0000C7A5 File Offset: 0x0000A9A5
		public CT_PageSetup AddNewPageSetup()
		{
			this.pageSetupField = new CT_PageSetup();
			return this.pageSetupField;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0000C7B8 File Offset: 0x0000A9B8
		public CT_PageMargins AddNewPageMargins()
		{
			this.pageMarginsField = new CT_PageMargins();
			return this.pageMarginsField;
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0000C7CB File Offset: 0x0000A9CB
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x0000C7D3 File Offset: 0x0000A9D3
		[XmlElement(Order = 0)]
		public CT_HeaderFooter headerFooter
		{
			get
			{
				return this.headerFooterField;
			}
			set
			{
				this.headerFooterField = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0000C7DC File Offset: 0x0000A9DC
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x0000C7E4 File Offset: 0x0000A9E4
		[XmlElement(Order = 1)]
		public CT_PageMargins pageMargins
		{
			get
			{
				return this.pageMarginsField;
			}
			set
			{
				this.pageMarginsField = value;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0000C7ED File Offset: 0x0000A9ED
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x0000C7F5 File Offset: 0x0000A9F5
		[XmlElement(Order = 2)]
		public CT_PageSetup pageSetup
		{
			get
			{
				return this.pageSetupField;
			}
			set
			{
				this.pageSetupField = value;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x0000C7FE File Offset: 0x0000A9FE
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x0000C806 File Offset: 0x0000AA06
		[XmlElement(Order = 3)]
		public CT_RelId legacyDrawingHF
		{
			get
			{
				return this.legacyDrawingHFField;
			}
			set
			{
				this.legacyDrawingHFField = value;
			}
		}

		// Token: 0x04000342 RID: 834
		private CT_HeaderFooter headerFooterField;

		// Token: 0x04000343 RID: 835
		private CT_PageMargins pageMarginsField;

		// Token: 0x04000344 RID: 836
		private CT_PageSetup pageSetupField;

		// Token: 0x04000345 RID: 837
		private CT_RelId legacyDrawingHFField;
	}
}
