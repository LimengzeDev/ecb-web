using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000620 RID: 1568
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblStylePr
	{
		// Token: 0x0600413F RID: 16703 RVA: 0x0009B64C File Offset: 0x0009984C
		public static CT_TblStylePr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblStylePr ct_TblStylePr = new CT_TblStylePr();
			if (node.Attributes["w:type"] != null)
			{
				ct_TblStylePr.type = (ST_TblStyleOverrideType)Enum.Parse(typeof(ST_TblStyleOverrideType), node.Attributes["w:type"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pPr")
				{
					ct_TblStylePr.pPr = CT_PPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rPr")
				{
					ct_TblStylePr.rPr = CT_RPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblPr")
				{
					ct_TblStylePr.tblPr = CT_TblPrBase.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "trPr")
				{
					ct_TblStylePr.trPr = CT_TrPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcPr")
				{
					ct_TblStylePr.tcPr = CT_TcPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TblStylePr;
		}

		// Token: 0x06004140 RID: 16704 RVA: 0x0009B798 File Offset: 0x00099998
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:type", this.type.ToString());
			sw.Write(">");
			if (this.pPr != null)
			{
				this.pPr.Write(sw, "pPr");
			}
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			if (this.tblPr != null)
			{
				this.tblPr.Write(sw, "tblPr");
			}
			if (this.trPr != null)
			{
				this.trPr.Write(sw, "trPr");
			}
			if (this.tcPr != null)
			{
				this.tcPr.Write(sw, "tcPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170018B4 RID: 6324
		// (get) Token: 0x06004142 RID: 16706 RVA: 0x0009B872 File Offset: 0x00099A72
		// (set) Token: 0x06004143 RID: 16707 RVA: 0x0009B87A File Offset: 0x00099A7A
		[XmlElement(Order = 0)]
		public CT_PPr pPr
		{
			get
			{
				return this.pPrField;
			}
			set
			{
				this.pPrField = value;
			}
		}

		// Token: 0x170018B5 RID: 6325
		// (get) Token: 0x06004144 RID: 16708 RVA: 0x0009B883 File Offset: 0x00099A83
		// (set) Token: 0x06004145 RID: 16709 RVA: 0x0009B88B File Offset: 0x00099A8B
		[XmlElement(Order = 1)]
		public CT_RPr rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x170018B6 RID: 6326
		// (get) Token: 0x06004146 RID: 16710 RVA: 0x0009B894 File Offset: 0x00099A94
		// (set) Token: 0x06004147 RID: 16711 RVA: 0x0009B89C File Offset: 0x00099A9C
		[XmlElement(Order = 2)]
		public CT_TblPrBase tblPr
		{
			get
			{
				return this.tblPrField;
			}
			set
			{
				this.tblPrField = value;
			}
		}

		// Token: 0x170018B7 RID: 6327
		// (get) Token: 0x06004148 RID: 16712 RVA: 0x0009B8A5 File Offset: 0x00099AA5
		// (set) Token: 0x06004149 RID: 16713 RVA: 0x0009B8AD File Offset: 0x00099AAD
		[XmlElement(Order = 3)]
		public CT_TrPr trPr
		{
			get
			{
				return this.trPrField;
			}
			set
			{
				this.trPrField = value;
			}
		}

		// Token: 0x170018B8 RID: 6328
		// (get) Token: 0x0600414A RID: 16714 RVA: 0x0009B8B6 File Offset: 0x00099AB6
		// (set) Token: 0x0600414B RID: 16715 RVA: 0x0009B8BE File Offset: 0x00099ABE
		[XmlElement(Order = 4)]
		public CT_TcPr tcPr
		{
			get
			{
				return this.tcPrField;
			}
			set
			{
				this.tcPrField = value;
			}
		}

		// Token: 0x170018B9 RID: 6329
		// (get) Token: 0x0600414C RID: 16716 RVA: 0x0009B8C7 File Offset: 0x00099AC7
		// (set) Token: 0x0600414D RID: 16717 RVA: 0x0009B8CF File Offset: 0x00099ACF
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TblStyleOverrideType type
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

		// Token: 0x04002971 RID: 10609
		private CT_PPr pPrField;

		// Token: 0x04002972 RID: 10610
		private CT_RPr rPrField;

		// Token: 0x04002973 RID: 10611
		private CT_TblPrBase tblPrField;

		// Token: 0x04002974 RID: 10612
		private CT_TrPr trPrField;

		// Token: 0x04002975 RID: 10613
		private CT_TcPr tcPrField;

		// Token: 0x04002976 RID: 10614
		private ST_TblStyleOverrideType typeField;
	}
}
