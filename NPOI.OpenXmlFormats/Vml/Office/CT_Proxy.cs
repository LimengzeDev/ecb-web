using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005E3 RID: 1507
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public class CT_Proxy
	{
		// Token: 0x1700170F RID: 5903
		// (get) Token: 0x06003D38 RID: 15672 RVA: 0x0009028B File Offset: 0x0008E48B
		// (set) Token: 0x06003D39 RID: 15673 RVA: 0x00090293 File Offset: 0x0008E493
		[XmlAttribute]
		[DefaultValue(ST_TrueFalseBlank.@false)]
		public ST_TrueFalseBlank start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x17001710 RID: 5904
		// (get) Token: 0x06003D3A RID: 15674 RVA: 0x0009029C File Offset: 0x0008E49C
		[XmlIgnore]
		public bool startSpecified
		{
			get
			{
				return ST_TrueFalseBlank.NONE != this.startField;
			}
		}

		// Token: 0x17001711 RID: 5905
		// (get) Token: 0x06003D3B RID: 15675 RVA: 0x000902AA File Offset: 0x0008E4AA
		// (set) Token: 0x06003D3C RID: 15676 RVA: 0x000902B2 File Offset: 0x0008E4B2
		[XmlAttribute]
		[DefaultValue(ST_TrueFalseBlank.@false)]
		public ST_TrueFalseBlank end
		{
			get
			{
				return this.endField;
			}
			set
			{
				this.endField = value;
			}
		}

		// Token: 0x17001712 RID: 5906
		// (get) Token: 0x06003D3D RID: 15677 RVA: 0x000902BB File Offset: 0x0008E4BB
		[XmlIgnore]
		public bool endSpecified
		{
			get
			{
				return ST_TrueFalseBlank.NONE != this.endField;
			}
		}

		// Token: 0x17001713 RID: 5907
		// (get) Token: 0x06003D3E RID: 15678 RVA: 0x000902C9 File Offset: 0x0008E4C9
		// (set) Token: 0x06003D3F RID: 15679 RVA: 0x000902D1 File Offset: 0x0008E4D1
		[XmlAttribute]
		public string idref
		{
			get
			{
				return this.idrefField;
			}
			set
			{
				this.idrefField = value;
			}
		}

		// Token: 0x17001714 RID: 5908
		// (get) Token: 0x06003D40 RID: 15680 RVA: 0x000902DA File Offset: 0x0008E4DA
		[XmlIgnore]
		public bool idrefSpecified
		{
			get
			{
				return null != this.idrefField;
			}
		}

		// Token: 0x17001715 RID: 5909
		// (get) Token: 0x06003D41 RID: 15681 RVA: 0x000902E8 File Offset: 0x0008E4E8
		// (set) Token: 0x06003D42 RID: 15682 RVA: 0x000902F5 File Offset: 0x0008E4F5
		[XmlAttribute]
		public int connectloc
		{
			get
			{
				return this.connectlocField.Value;
			}
			set
			{
				this.connectlocField = new int?(value);
			}
		}

		// Token: 0x17001716 RID: 5910
		// (get) Token: 0x06003D43 RID: 15683 RVA: 0x00090303 File Offset: 0x0008E503
		[XmlIgnore]
		public bool connectlocSpecified
		{
			get
			{
				return this.connectlocField != null;
			}
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x00090310 File Offset: 0x0008E510
		public static CT_Proxy Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Proxy ct_Proxy = new CT_Proxy();
			if (node.Attributes["start"] != null)
			{
				ct_Proxy.start = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalseBlank(node.Attributes["start"]);
			}
			if (node.Attributes["end"] != null)
			{
				ct_Proxy.end = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalseBlank(node.Attributes["end"]);
			}
			ct_Proxy.idref = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["idref"]);
			if (node.Attributes["connectloc"] != null)
			{
				ct_Proxy.connectloc = NPOI.OpenXml4Net.Util.XmlHelper.ReadInt(node.Attributes["connectloc"]);
			}
			return ct_Proxy;
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x000903CC File Offset: 0x0008E5CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<o:{0}", nodeName));
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "start", this.start);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "end", this.end);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "idref", this.idref);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "connectloc", this.connectloc);
			sw.Write(">");
			sw.Write(string.Format("</o:{0}>", nodeName));
		}

		// Token: 0x04002698 RID: 9880
		private ST_TrueFalseBlank startField;

		// Token: 0x04002699 RID: 9881
		private ST_TrueFalseBlank endField;

		// Token: 0x0400269A RID: 9882
		private string idrefField;

		// Token: 0x0400269B RID: 9883
		private int? connectlocField;
	}
}
