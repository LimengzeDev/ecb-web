using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000549 RID: 1353
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_XmlColumnPr
	{
		// Token: 0x060035B9 RID: 13753 RVA: 0x00085928 File Offset: 0x00083B28
		public static CT_XmlColumnPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_XmlColumnPr ct_XmlColumnPr = new CT_XmlColumnPr();
			if (node.Attributes["mapId"] != null)
			{
				ct_XmlColumnPr.mapId = XmlHelper.ReadUInt(node.Attributes["mapId"]);
			}
			ct_XmlColumnPr.xpath = XmlHelper.ReadString(node.Attributes["xpath"]);
			if (node.Attributes["denormalized"] != null)
			{
				ct_XmlColumnPr.denormalized = XmlHelper.ReadBool(node.Attributes["denormalized"]);
			}
			if (node.Attributes["xmlDataType"] != null)
			{
				ct_XmlColumnPr.xmlDataType = (ST_XmlDataType)Enum.Parse(typeof(ST_XmlDataType), node.Attributes["xmlDataType"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_XmlColumnPr.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_XmlColumnPr;
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x00085A5C File Offset: 0x00083C5C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "mapId", this.mapId);
			XmlHelper.WriteAttribute(sw, "xpath", this.xpath);
			XmlHelper.WriteAttribute(sw, "denormalized", this.denormalized);
			XmlHelper.WriteAttribute(sw, "xmlDataType", this.xmlDataType.ToString());
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x00085AFD File Offset: 0x00083CFD
		public CT_XmlColumnPr()
		{
			this.denormalizedField = false;
		}

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x060035BC RID: 13756 RVA: 0x00085B0C File Offset: 0x00083D0C
		// (set) Token: 0x060035BD RID: 13757 RVA: 0x00085B14 File Offset: 0x00083D14
		[XmlElement]
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x060035BE RID: 13758 RVA: 0x00085B1D File Offset: 0x00083D1D
		// (set) Token: 0x060035BF RID: 13759 RVA: 0x00085B25 File Offset: 0x00083D25
		[XmlAttribute]
		public uint mapId
		{
			get
			{
				return this.mapIdField;
			}
			set
			{
				this.mapIdField = value;
			}
		}

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x060035C0 RID: 13760 RVA: 0x00085B2E File Offset: 0x00083D2E
		// (set) Token: 0x060035C1 RID: 13761 RVA: 0x00085B36 File Offset: 0x00083D36
		[XmlAttribute]
		public string xpath
		{
			get
			{
				return this.xpathField;
			}
			set
			{
				this.xpathField = value;
			}
		}

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x060035C2 RID: 13762 RVA: 0x00085B3F File Offset: 0x00083D3F
		// (set) Token: 0x060035C3 RID: 13763 RVA: 0x00085B47 File Offset: 0x00083D47
		[XmlAttribute]
		[DefaultValue(false)]
		public bool denormalized
		{
			get
			{
				return this.denormalizedField;
			}
			set
			{
				this.denormalizedField = value;
			}
		}

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x060035C4 RID: 13764 RVA: 0x00085B50 File Offset: 0x00083D50
		// (set) Token: 0x060035C5 RID: 13765 RVA: 0x00085B58 File Offset: 0x00083D58
		[XmlAttribute]
		public ST_XmlDataType xmlDataType
		{
			get
			{
				return this.xmlDataTypeField;
			}
			set
			{
				this.xmlDataTypeField = value;
			}
		}

		// Token: 0x04002206 RID: 8710
		private CT_ExtensionList extLstField;

		// Token: 0x04002207 RID: 8711
		private uint mapIdField;

		// Token: 0x04002208 RID: 8712
		private string xpathField;

		// Token: 0x04002209 RID: 8713
		private bool denormalizedField;

		// Token: 0x0400220A RID: 8714
		private ST_XmlDataType xmlDataTypeField;
	}
}
