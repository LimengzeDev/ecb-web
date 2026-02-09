using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000517 RID: 1303
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellSmartTag
	{
		// Token: 0x060033BF RID: 13247 RVA: 0x00082230 File Offset: 0x00080430
		public CT_CellSmartTag()
		{
			this.cellSmartTagPrField = new List<CT_CellSmartTagPr>();
			this.deletedField = false;
			this.xmlBasedField = false;
		}

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x060033C0 RID: 13248 RVA: 0x00082251 File Offset: 0x00080451
		// (set) Token: 0x060033C1 RID: 13249 RVA: 0x00082259 File Offset: 0x00080459
		public List<CT_CellSmartTagPr> cellSmartTagPr
		{
			get
			{
				return this.cellSmartTagPrField;
			}
			set
			{
				this.cellSmartTagPrField = value;
			}
		}

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x060033C2 RID: 13250 RVA: 0x00082262 File Offset: 0x00080462
		// (set) Token: 0x060033C3 RID: 13251 RVA: 0x0008226A File Offset: 0x0008046A
		public uint type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x060033C4 RID: 13252 RVA: 0x00082273 File Offset: 0x00080473
		// (set) Token: 0x060033C5 RID: 13253 RVA: 0x0008227B File Offset: 0x0008047B
		[DefaultValue(false)]
		public bool deleted
		{
			get
			{
				return this.deletedField;
			}
			set
			{
				this.deletedField = value;
			}
		}

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x060033C6 RID: 13254 RVA: 0x00082284 File Offset: 0x00080484
		// (set) Token: 0x060033C7 RID: 13255 RVA: 0x0008228C File Offset: 0x0008048C
		[DefaultValue(false)]
		public bool xmlBased
		{
			get
			{
				return this.xmlBasedField;
			}
			set
			{
				this.xmlBasedField = value;
			}
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x00082298 File Offset: 0x00080498
		public static CT_CellSmartTag Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellSmartTag ct_CellSmartTag = new CT_CellSmartTag();
			ct_CellSmartTag.type = XmlHelper.ReadUInt(node.Attributes["type"]);
			ct_CellSmartTag.deleted = XmlHelper.ReadBool(node.Attributes["deleted"]);
			ct_CellSmartTag.xmlBased = XmlHelper.ReadBool(node.Attributes["xmlBased"]);
			ct_CellSmartTag.cellSmartTagPr = new List<CT_CellSmartTagPr>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cellSmartTagPr")
				{
					ct_CellSmartTag.cellSmartTagPr.Add(CT_CellSmartTagPr.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CellSmartTag;
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x00082378 File Offset: 0x00080578
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "type", this.type);
			XmlHelper.WriteAttribute(sw, "deleted", this.deleted);
			XmlHelper.WriteAttribute(sw, "xmlBased", this.xmlBased);
			sw.Write(">");
			if (this.cellSmartTagPr != null)
			{
				foreach (CT_CellSmartTagPr ct_CellSmartTagPr in this.cellSmartTagPr)
				{
					ct_CellSmartTagPr.Write(sw, "cellSmartTagPr");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002113 RID: 8467
		private List<CT_CellSmartTagPr> cellSmartTagPrField;

		// Token: 0x04002114 RID: 8468
		private uint typeField;

		// Token: 0x04002115 RID: 8469
		private bool deletedField;

		// Token: 0x04002116 RID: 8470
		private bool xmlBasedField;
	}
}
