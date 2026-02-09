using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001EC RID: 492
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_Pages
	{
		// Token: 0x06001247 RID: 4679 RVA: 0x0002B860 File Offset: 0x00029A60
		public static CT_Pages Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Pages ct_Pages = new CT_Pages();
			if (node.Attributes["count"] != null)
			{
				ct_Pages.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_Pages.page = new List<CT_PCDSCPage>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "page")
				{
					ct_Pages.page.Add(CT_PCDSCPage.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Pages;
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0002B91C File Offset: 0x00029B1C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.page != null)
			{
				foreach (CT_PCDSCPage ct_PCDSCPage in this.page)
				{
					ct_PCDSCPage.Write(sw, "page");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x0002B9BC File Offset: 0x00029BBC
		public CT_Pages()
		{
			this.pageField = new List<CT_PCDSCPage>();
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x0002B9CF File Offset: 0x00029BCF
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x0002B9D7 File Offset: 0x00029BD7
		[XmlElement("page", Order = 0)]
		public List<CT_PCDSCPage> page
		{
			get
			{
				return this.pageField;
			}
			set
			{
				this.pageField = value;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x0002B9E0 File Offset: 0x00029BE0
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x0002B9E8 File Offset: 0x00029BE8
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x0002B9F1 File Offset: 0x00029BF1
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x0002B9F9 File Offset: 0x00029BF9
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x04000A42 RID: 2626
		private List<CT_PCDSCPage> pageField;

		// Token: 0x04000A43 RID: 2627
		private uint countField;

		// Token: 0x04000A44 RID: 2628
		private bool countFieldSpecified;
	}
}
