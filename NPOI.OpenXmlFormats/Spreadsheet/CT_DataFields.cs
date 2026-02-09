using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000237 RID: 567
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_DataFields
	{
		// Token: 0x0600176F RID: 5999 RVA: 0x000383D8 File Offset: 0x000365D8
		public static CT_DataFields Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DataFields ct_DataFields = new CT_DataFields();
			if (node.Attributes["count"] != null)
			{
				ct_DataFields.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_DataFields.dataField = new List<CT_DataField>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dataField")
				{
					ct_DataFields.dataField.Add(CT_DataField.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DataFields;
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00038494 File Offset: 0x00036694
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.dataField != null)
			{
				foreach (CT_DataField ct_DataField in this.dataField)
				{
					ct_DataField.Write(sw, "dataField");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x00038534 File Offset: 0x00036734
		public CT_DataFields()
		{
			this.dataFieldField = new List<CT_DataField>();
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x00038547 File Offset: 0x00036747
		// (set) Token: 0x06001773 RID: 6003 RVA: 0x0003854F File Offset: 0x0003674F
		[XmlElement("dataField", Order = 0)]
		public List<CT_DataField> dataField
		{
			get
			{
				return this.dataFieldField;
			}
			set
			{
				this.dataFieldField = value;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001774 RID: 6004 RVA: 0x00038558 File Offset: 0x00036758
		// (set) Token: 0x06001775 RID: 6005 RVA: 0x00038560 File Offset: 0x00036760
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

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001776 RID: 6006 RVA: 0x00038569 File Offset: 0x00036769
		// (set) Token: 0x06001777 RID: 6007 RVA: 0x00038571 File Offset: 0x00036771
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

		// Token: 0x06001778 RID: 6008 RVA: 0x0003857C File Offset: 0x0003677C
		public CT_DataField AddNewDataField()
		{
			if (this.dataFieldField == null)
			{
				this.dataFieldField = new List<CT_DataField>();
			}
			CT_DataField ct_DataField = new CT_DataField();
			this.dataFieldField.Add(ct_DataField);
			return ct_DataField;
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x000385AF File Offset: 0x000367AF
		public uint SizeOfDataFieldArray()
		{
			return (uint)this.dataFieldField.Count;
		}

		// Token: 0x04000C89 RID: 3209
		private List<CT_DataField> dataFieldField;

		// Token: 0x04000C8A RID: 3210
		private uint countField;

		// Token: 0x04000C8B RID: 3211
		private bool countFieldSpecified;
	}
}
