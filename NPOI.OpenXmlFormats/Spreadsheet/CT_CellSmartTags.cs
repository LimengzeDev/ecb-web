using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000516 RID: 1302
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellSmartTags
	{
		// Token: 0x060033B8 RID: 13240 RVA: 0x000820B2 File Offset: 0x000802B2
		public CT_CellSmartTags()
		{
			this.cellSmartTagField = new List<CT_CellSmartTag>();
		}

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x060033B9 RID: 13241 RVA: 0x000820C5 File Offset: 0x000802C5
		// (set) Token: 0x060033BA RID: 13242 RVA: 0x000820CD File Offset: 0x000802CD
		public List<CT_CellSmartTag> cellSmartTag
		{
			get
			{
				return this.cellSmartTagField;
			}
			set
			{
				this.cellSmartTagField = value;
			}
		}

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x060033BB RID: 13243 RVA: 0x000820D6 File Offset: 0x000802D6
		// (set) Token: 0x060033BC RID: 13244 RVA: 0x000820DE File Offset: 0x000802DE
		public string r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x060033BD RID: 13245 RVA: 0x000820E8 File Offset: 0x000802E8
		public static CT_CellSmartTags Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellSmartTags ct_CellSmartTags = new CT_CellSmartTags();
			ct_CellSmartTags.r = XmlHelper.ReadString(node.Attributes["r"]);
			ct_CellSmartTags.cellSmartTag = new List<CT_CellSmartTag>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cellSmartTag")
				{
					ct_CellSmartTags.cellSmartTag.Add(CT_CellSmartTag.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CellSmartTags;
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x00082190 File Offset: 0x00080390
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r", this.r);
			sw.Write(">");
			if (this.cellSmartTag != null)
			{
				foreach (CT_CellSmartTag ct_CellSmartTag in this.cellSmartTag)
				{
					ct_CellSmartTag.Write(sw, "cellSmartTag");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002111 RID: 8465
		private List<CT_CellSmartTag> cellSmartTagField;

		// Token: 0x04002112 RID: 8466
		private string rField;
	}
}
