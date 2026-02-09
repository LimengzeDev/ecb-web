using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000637 RID: 1591
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Odso
	{
		// Token: 0x060042A4 RID: 17060 RVA: 0x0009ED94 File Offset: 0x0009CF94
		public static CT_Odso Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Odso ct_Odso = new CT_Odso();
			ct_Odso.fieldMapData = new List<CT_OdsoFieldMapData>();
			ct_Odso.recipientData = new List<CT_Rel>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "udl")
				{
					ct_Odso.udl = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "table")
				{
					ct_Odso.table = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "src")
				{
					ct_Odso.src = CT_Rel.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "colDelim")
				{
					ct_Odso.colDelim = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "type")
				{
					ct_Odso.type = CT_MailMergeSourceType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fHdr")
				{
					ct_Odso.fHdr = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fieldMapData")
				{
					ct_Odso.fieldMapData.Add(CT_OdsoFieldMapData.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "recipientData")
				{
					ct_Odso.recipientData.Add(CT_Rel.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Odso;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x0009EF38 File Offset: 0x0009D138
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.udl != null)
			{
				this.udl.Write(sw, "udl");
			}
			if (this.table != null)
			{
				this.table.Write(sw, "table");
			}
			if (this.src != null)
			{
				this.src.Write(sw, "src");
			}
			if (this.colDelim != null)
			{
				this.colDelim.Write(sw, "colDelim");
			}
			if (this.type != null)
			{
				this.type.Write(sw, "type");
			}
			if (this.fHdr != null)
			{
				this.fHdr.Write(sw, "fHdr");
			}
			if (this.fieldMapData != null)
			{
				foreach (CT_OdsoFieldMapData ct_OdsoFieldMapData in this.fieldMapData)
				{
					ct_OdsoFieldMapData.Write(sw, "fieldMapData");
				}
			}
			if (this.recipientData != null)
			{
				foreach (CT_Rel ct_Rel in this.recipientData)
				{
					ct_Rel.Write(sw, "recipientData");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001951 RID: 6481
		// (get) Token: 0x060042A6 RID: 17062 RVA: 0x0009F0AC File Offset: 0x0009D2AC
		// (set) Token: 0x060042A7 RID: 17063 RVA: 0x0009F0B4 File Offset: 0x0009D2B4
		[XmlElement(Order = 0)]
		public CT_String udl
		{
			get
			{
				return this.udlField;
			}
			set
			{
				this.udlField = value;
			}
		}

		// Token: 0x17001952 RID: 6482
		// (get) Token: 0x060042A8 RID: 17064 RVA: 0x0009F0BD File Offset: 0x0009D2BD
		// (set) Token: 0x060042A9 RID: 17065 RVA: 0x0009F0C5 File Offset: 0x0009D2C5
		[XmlElement(Order = 1)]
		public CT_String table
		{
			get
			{
				return this.tableField;
			}
			set
			{
				this.tableField = value;
			}
		}

		// Token: 0x17001953 RID: 6483
		// (get) Token: 0x060042AA RID: 17066 RVA: 0x0009F0CE File Offset: 0x0009D2CE
		// (set) Token: 0x060042AB RID: 17067 RVA: 0x0009F0D6 File Offset: 0x0009D2D6
		[XmlElement(Order = 2)]
		public CT_Rel src
		{
			get
			{
				return this.srcField;
			}
			set
			{
				this.srcField = value;
			}
		}

		// Token: 0x17001954 RID: 6484
		// (get) Token: 0x060042AC RID: 17068 RVA: 0x0009F0DF File Offset: 0x0009D2DF
		// (set) Token: 0x060042AD RID: 17069 RVA: 0x0009F0E7 File Offset: 0x0009D2E7
		[XmlElement(Order = 3)]
		public CT_DecimalNumber colDelim
		{
			get
			{
				return this.colDelimField;
			}
			set
			{
				this.colDelimField = value;
			}
		}

		// Token: 0x17001955 RID: 6485
		// (get) Token: 0x060042AE RID: 17070 RVA: 0x0009F0F0 File Offset: 0x0009D2F0
		// (set) Token: 0x060042AF RID: 17071 RVA: 0x0009F0F8 File Offset: 0x0009D2F8
		[XmlElement(Order = 4)]
		public CT_MailMergeSourceType type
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

		// Token: 0x17001956 RID: 6486
		// (get) Token: 0x060042B0 RID: 17072 RVA: 0x0009F101 File Offset: 0x0009D301
		// (set) Token: 0x060042B1 RID: 17073 RVA: 0x0009F109 File Offset: 0x0009D309
		[XmlElement(Order = 5)]
		public CT_OnOff fHdr
		{
			get
			{
				return this.fHdrField;
			}
			set
			{
				this.fHdrField = value;
			}
		}

		// Token: 0x17001957 RID: 6487
		// (get) Token: 0x060042B2 RID: 17074 RVA: 0x0009F112 File Offset: 0x0009D312
		// (set) Token: 0x060042B3 RID: 17075 RVA: 0x0009F11A File Offset: 0x0009D31A
		[XmlElement("fieldMapData", Order = 6)]
		public List<CT_OdsoFieldMapData> fieldMapData
		{
			get
			{
				return this.fieldMapDataField;
			}
			set
			{
				this.fieldMapDataField = value;
			}
		}

		// Token: 0x17001958 RID: 6488
		// (get) Token: 0x060042B4 RID: 17076 RVA: 0x0009F123 File Offset: 0x0009D323
		// (set) Token: 0x060042B5 RID: 17077 RVA: 0x0009F12B File Offset: 0x0009D32B
		[XmlElement("recipientData", Order = 7)]
		public List<CT_Rel> recipientData
		{
			get
			{
				return this.recipientDataField;
			}
			set
			{
				this.recipientDataField = value;
			}
		}

		// Token: 0x04002A49 RID: 10825
		private CT_String udlField;

		// Token: 0x04002A4A RID: 10826
		private CT_String tableField;

		// Token: 0x04002A4B RID: 10827
		private CT_Rel srcField;

		// Token: 0x04002A4C RID: 10828
		private CT_DecimalNumber colDelimField;

		// Token: 0x04002A4D RID: 10829
		private CT_MailMergeSourceType typeField;

		// Token: 0x04002A4E RID: 10830
		private CT_OnOff fHdrField;

		// Token: 0x04002A4F RID: 10831
		private List<CT_OdsoFieldMapData> fieldMapDataField;

		// Token: 0x04002A50 RID: 10832
		private List<CT_Rel> recipientDataField;
	}
}
