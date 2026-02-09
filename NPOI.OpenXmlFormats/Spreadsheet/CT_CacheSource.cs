using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F4 RID: 500
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_CacheSource
	{
		// Token: 0x06001296 RID: 4758 RVA: 0x0002C3A8 File Offset: 0x0002A5A8
		public static CT_CacheSource Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CacheSource ct_CacheSource = new CT_CacheSource();
			if (node.Attributes["type"] != null)
			{
				ct_CacheSource.type = (ST_SourceType)Enum.Parse(typeof(ST_SourceType), node.Attributes["type"].Value);
			}
			if (node.Attributes["connectionId"] != null)
			{
				ct_CacheSource.connectionId = XmlHelper.ReadUInt(node.Attributes["connectionId"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "worksheetSource")
				{
					ct_CacheSource.worksheetSource = CT_WorksheetSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "consolidation")
				{
					ct_CacheSource.consolidation = CT_Consolidation.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_CacheSource.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CacheSource;
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x0002C4D8 File Offset: 0x0002A6D8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "connectionId", this.connectionId);
			sw.Write(">");
			if (this.worksheetSource != null)
			{
				this.worksheetSource.Write(sw, "worksheetSource");
			}
			if (this.consolidation != null)
			{
				this.consolidation.Write(sw, "consolidation");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x0002C589 File Offset: 0x0002A789
		public CT_CacheSource()
		{
			this.connectionIdField = 0U;
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x0002C598 File Offset: 0x0002A798
		// (set) Token: 0x0600129A RID: 4762 RVA: 0x0002C5A0 File Offset: 0x0002A7A0
		[XmlElement("extLst", typeof(CT_ExtensionList), Order = 0)]
		[XmlElement("consolidation", typeof(CT_Consolidation), Order = 0)]
		[XmlElement("worksheetSource", typeof(CT_WorksheetSource), Order = 0)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x0002C5A9 File Offset: 0x0002A7A9
		// (set) Token: 0x0600129C RID: 4764 RVA: 0x0002C5B1 File Offset: 0x0002A7B1
		[XmlAttribute]
		public ST_SourceType type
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

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x0002C5BA File Offset: 0x0002A7BA
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x0002C5C2 File Offset: 0x0002A7C2
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint connectionId
		{
			get
			{
				return this.connectionIdField;
			}
			set
			{
				this.connectionIdField = value;
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x0002C5CB File Offset: 0x0002A7CB
		// (set) Token: 0x060012A0 RID: 4768 RVA: 0x0002C5D3 File Offset: 0x0002A7D3
		public CT_WorksheetSource worksheetSource
		{
			get
			{
				return this.worksheetSourceField;
			}
			set
			{
				this.worksheetSourceField = value;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x0002C5DC File Offset: 0x0002A7DC
		// (set) Token: 0x060012A2 RID: 4770 RVA: 0x0002C5E4 File Offset: 0x0002A7E4
		public CT_Consolidation consolidation
		{
			get
			{
				return this.consolidationField;
			}
			set
			{
				this.consolidationField = value;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x060012A3 RID: 4771 RVA: 0x0002C5ED File Offset: 0x0002A7ED
		// (set) Token: 0x060012A4 RID: 4772 RVA: 0x0002C5F5 File Offset: 0x0002A7F5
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

		// Token: 0x060012A5 RID: 4773 RVA: 0x0002C5FE File Offset: 0x0002A7FE
		public CT_WorksheetSource AddNewWorksheetSource()
		{
			this.worksheetSourceField = new CT_WorksheetSource();
			return this.worksheetSourceField;
		}

		// Token: 0x04000A64 RID: 2660
		private object itemField;

		// Token: 0x04000A65 RID: 2661
		private ST_SourceType typeField;

		// Token: 0x04000A66 RID: 2662
		private uint connectionIdField;

		// Token: 0x04000A67 RID: 2663
		private CT_WorksheetSource worksheetSourceField;

		// Token: 0x04000A68 RID: 2664
		private CT_ExtensionList extLstField;

		// Token: 0x04000A69 RID: 2665
		private CT_Consolidation consolidationField;
	}
}
