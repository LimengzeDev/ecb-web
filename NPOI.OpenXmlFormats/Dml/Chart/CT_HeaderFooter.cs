using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200008E RID: 142
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_HeaderFooter
	{
		// Token: 0x06000551 RID: 1361 RVA: 0x0000C25A File Offset: 0x0000A45A
		public CT_HeaderFooter()
		{
			this.alignWithMarginsField = true;
			this.differentOddEvenField = false;
			this.differentFirstField = false;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0000C278 File Offset: 0x0000A478
		public static CT_HeaderFooter Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_HeaderFooter ct_HeaderFooter = new CT_HeaderFooter();
			if (node.Attributes["alignWithMargins"] != null)
			{
				ct_HeaderFooter.alignWithMargins = XmlHelper.ReadBool(node.Attributes["alignWithMargins"]);
			}
			else
			{
				ct_HeaderFooter.alignWithMargins = true;
			}
			if (node.Attributes["differentOddEven"] != null)
			{
				ct_HeaderFooter.differentOddEven = XmlHelper.ReadBool(node.Attributes["differentOddEven"]);
			}
			if (node.Attributes["differentFirst"] != null)
			{
				ct_HeaderFooter.differentFirst = XmlHelper.ReadBool(node.Attributes["differentFirst"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "oddHeader")
				{
					ct_HeaderFooter.oddHeader = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "oddFooter")
				{
					ct_HeaderFooter.oddFooter = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "evenHeader")
				{
					ct_HeaderFooter.evenHeader = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "evenFooter")
				{
					ct_HeaderFooter.evenFooter = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "firstHeader")
				{
					ct_HeaderFooter.firstHeader = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "firstFooter")
				{
					ct_HeaderFooter.firstFooter = xmlNode.InnerText;
				}
			}
			return ct_HeaderFooter;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0000C430 File Offset: 0x0000A630
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			if (!this.alignWithMargins)
			{
				XmlHelper.WriteAttribute(sw, "alignWithMargins", this.alignWithMargins, true);
			}
			if (this.differentOddEven)
			{
				XmlHelper.WriteAttribute(sw, "differentOddEven", this.differentOddEven);
			}
			if (this.differentFirst)
			{
				XmlHelper.WriteAttribute(sw, "differentFirst", this.differentFirst);
			}
			sw.Write(">");
			if (this.oddHeader != null)
			{
				sw.Write(string.Format("<oddHeader>{0}</oddHeader>", this.oddHeader));
			}
			if (this.oddFooter != null)
			{
				sw.Write(string.Format("<oddFooter>{0}</oddFooter>", this.oddFooter));
			}
			if (this.evenHeader != null)
			{
				sw.Write(string.Format("<evenHeader>{0}</evenHeader>", this.evenHeader));
			}
			if (this.evenFooter != null)
			{
				sw.Write(string.Format("<evenFooter>{0}</evenFooter>", this.evenFooter));
			}
			if (this.firstHeader != null)
			{
				sw.Write(string.Format("<firstHeader>{0}</firstHeader>", this.firstHeader));
			}
			if (this.firstFooter != null)
			{
				sw.Write(string.Format("<firstFooter>{0}</firstFooter>", this.firstFooter));
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0000C56A File Offset: 0x0000A76A
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x0000C572 File Offset: 0x0000A772
		[XmlElement(Order = 0)]
		public string oddHeader
		{
			get
			{
				return this.oddHeaderField;
			}
			set
			{
				this.oddHeaderField = value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0000C57B File Offset: 0x0000A77B
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x0000C583 File Offset: 0x0000A783
		[XmlElement(Order = 1)]
		public string oddFooter
		{
			get
			{
				return this.oddFooterField;
			}
			set
			{
				this.oddFooterField = value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0000C58C File Offset: 0x0000A78C
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x0000C594 File Offset: 0x0000A794
		[XmlElement(Order = 2)]
		public string evenHeader
		{
			get
			{
				return this.evenHeaderField;
			}
			set
			{
				this.evenHeaderField = value;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0000C59D File Offset: 0x0000A79D
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0000C5A5 File Offset: 0x0000A7A5
		[XmlElement(Order = 3)]
		public string evenFooter
		{
			get
			{
				return this.evenFooterField;
			}
			set
			{
				this.evenFooterField = value;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0000C5AE File Offset: 0x0000A7AE
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x0000C5B6 File Offset: 0x0000A7B6
		[XmlElement(Order = 4)]
		public string firstHeader
		{
			get
			{
				return this.firstHeaderField;
			}
			set
			{
				this.firstHeaderField = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0000C5BF File Offset: 0x0000A7BF
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x0000C5C7 File Offset: 0x0000A7C7
		[XmlElement(Order = 5)]
		public string firstFooter
		{
			get
			{
				return this.firstFooterField;
			}
			set
			{
				this.firstFooterField = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x0000C5D0 File Offset: 0x0000A7D0
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x0000C5D8 File Offset: 0x0000A7D8
		[XmlAttribute]
		[DefaultValue(true)]
		public bool alignWithMargins
		{
			get
			{
				return this.alignWithMarginsField;
			}
			set
			{
				this.alignWithMarginsField = value;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0000C5E1 File Offset: 0x0000A7E1
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x0000C5E9 File Offset: 0x0000A7E9
		[XmlAttribute]
		[DefaultValue(false)]
		public bool differentOddEven
		{
			get
			{
				return this.differentOddEvenField;
			}
			set
			{
				this.differentOddEvenField = value;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0000C5F2 File Offset: 0x0000A7F2
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0000C5FA File Offset: 0x0000A7FA
		[XmlAttribute]
		[DefaultValue(false)]
		public bool differentFirst
		{
			get
			{
				return this.differentFirstField;
			}
			set
			{
				this.differentFirstField = value;
			}
		}

		// Token: 0x04000339 RID: 825
		private string oddHeaderField;

		// Token: 0x0400033A RID: 826
		private string oddFooterField;

		// Token: 0x0400033B RID: 827
		private string evenHeaderField;

		// Token: 0x0400033C RID: 828
		private string evenFooterField;

		// Token: 0x0400033D RID: 829
		private string firstHeaderField;

		// Token: 0x0400033E RID: 830
		private string firstFooterField;

		// Token: 0x0400033F RID: 831
		private bool alignWithMarginsField;

		// Token: 0x04000340 RID: 832
		private bool differentOddEvenField;

		// Token: 0x04000341 RID: 833
		private bool differentFirstField;
	}
}
