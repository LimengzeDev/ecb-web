using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004B6 RID: 1206
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", ElementName = "phoneticPr", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PhoneticPr
	{
		// Token: 0x06002EDD RID: 11997 RVA: 0x000792D0 File Offset: 0x000774D0
		public static CT_PhoneticPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PhoneticPr ct_PhoneticPr = new CT_PhoneticPr();
			ct_PhoneticPr.fontId = XmlHelper.ReadUInt(node.Attributes["fontId"]);
			if (node.Attributes["type"] != null)
			{
				ct_PhoneticPr.type = (ST_PhoneticType)Enum.Parse(typeof(ST_PhoneticType), node.Attributes["type"].Value);
			}
			if (node.Attributes["alignment"] != null)
			{
				ct_PhoneticPr.alignment = (ST_PhoneticAlignment)Enum.Parse(typeof(ST_PhoneticAlignment), node.Attributes["alignment"].Value);
			}
			return ct_PhoneticPr;
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x00079388 File Offset: 0x00077588
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "fontId", this.fontId, true);
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			if (this.alignment != ST_PhoneticAlignment.left)
			{
				XmlHelper.WriteAttribute(sw, "alignment", this.alignment.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x00079404 File Offset: 0x00077604
		public CT_PhoneticPr()
		{
			this.typeField = ST_PhoneticType.fullwidthKatakana;
			this.alignmentField = ST_PhoneticAlignment.left;
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x0007941A File Offset: 0x0007761A
		// (set) Token: 0x06002EE1 RID: 12001 RVA: 0x00079422 File Offset: 0x00077622
		[XmlAttribute]
		public uint fontId
		{
			get
			{
				return this.fontIdField;
			}
			set
			{
				this.fontIdField = value;
			}
		}

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x06002EE2 RID: 12002 RVA: 0x0007942B File Offset: 0x0007762B
		// (set) Token: 0x06002EE3 RID: 12003 RVA: 0x00079433 File Offset: 0x00077633
		[DefaultValue(ST_PhoneticType.fullwidthKatakana)]
		[XmlAttribute]
		public ST_PhoneticType type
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

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x0007943C File Offset: 0x0007763C
		// (set) Token: 0x06002EE5 RID: 12005 RVA: 0x00079444 File Offset: 0x00077644
		[XmlAttribute]
		[DefaultValue(ST_PhoneticAlignment.left)]
		public ST_PhoneticAlignment alignment
		{
			get
			{
				return this.alignmentField;
			}
			set
			{
				this.alignmentField = value;
			}
		}

		// Token: 0x04001E3B RID: 7739
		private uint fontIdField;

		// Token: 0x04001E3C RID: 7740
		private ST_PhoneticType typeField;

		// Token: 0x04001E3D RID: 7741
		private ST_PhoneticAlignment alignmentField;
	}
}
