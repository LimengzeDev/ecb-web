using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004B5 RID: 1205
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", ElementName = "rPh", IsNullable = false)]
	[Serializable]
	public class CT_PhoneticRun
	{
		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06002ED4 RID: 11988 RVA: 0x00079140 File Offset: 0x00077340
		// (set) Token: 0x06002ED5 RID: 11989 RVA: 0x00079148 File Offset: 0x00077348
		[XmlAttribute]
		public string t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06002ED6 RID: 11990 RVA: 0x00079151 File Offset: 0x00077351
		// (set) Token: 0x06002ED7 RID: 11991 RVA: 0x00079159 File Offset: 0x00077359
		[XmlAttribute]
		public uint sb
		{
			get
			{
				return this.sbField;
			}
			set
			{
				this.sbField = value;
			}
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x00079162 File Offset: 0x00077362
		// (set) Token: 0x06002ED9 RID: 11993 RVA: 0x0007916A File Offset: 0x0007736A
		[XmlAttribute]
		public uint eb
		{
			get
			{
				return this.ebField;
			}
			set
			{
				this.ebField = value;
			}
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x00079174 File Offset: 0x00077374
		public static CT_PhoneticRun Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PhoneticRun ct_PhoneticRun = new CT_PhoneticRun();
			ct_PhoneticRun.sb = XmlHelper.ReadUInt(node.Attributes["sb"]);
			ct_PhoneticRun.eb = XmlHelper.ReadUInt(node.Attributes["eb"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "t")
				{
					ct_PhoneticRun.t = xmlNode.InnerText;
				}
			}
			return ct_PhoneticRun;
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x00079228 File Offset: 0x00077428
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "sb", this.sb.ToString(), true);
			XmlHelper.WriteAttribute(sw, "eb", this.eb.ToString(), true);
			sw.Write(">");
			sw.Write("<t>");
			if (this.t != null)
			{
				sw.Write(XmlHelper.EncodeXml(this.t));
			}
			sw.Write("</t>");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04001E38 RID: 7736
		private string tField;

		// Token: 0x04001E39 RID: 7737
		private uint sbField;

		// Token: 0x04001E3A RID: 7738
		private uint ebField;
	}
}
