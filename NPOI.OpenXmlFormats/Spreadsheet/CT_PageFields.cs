using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000235 RID: 565
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PageFields
	{
		// Token: 0x06001751 RID: 5969 RVA: 0x00037F60 File Offset: 0x00036160
		public static CT_PageFields Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PageFields ct_PageFields = new CT_PageFields();
			if (node.Attributes["count"] != null)
			{
				ct_PageFields.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_PageFields.pageField = new List<CT_PageField>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pageField")
				{
					ct_PageFields.pageField.Add(CT_PageField.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PageFields;
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x0003801C File Offset: 0x0003621C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.pageField != null)
			{
				foreach (CT_PageField ct_PageField in this.pageField)
				{
					ct_PageField.Write(sw, "pageField");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x000380BC File Offset: 0x000362BC
		public CT_PageFields()
		{
			this.pageFieldField = new List<CT_PageField>();
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001754 RID: 5972 RVA: 0x000380CF File Offset: 0x000362CF
		// (set) Token: 0x06001755 RID: 5973 RVA: 0x000380D7 File Offset: 0x000362D7
		[XmlElement("pageField", Order = 0)]
		public List<CT_PageField> pageField
		{
			get
			{
				return this.pageFieldField;
			}
			set
			{
				this.pageFieldField = value;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001756 RID: 5974 RVA: 0x000380E0 File Offset: 0x000362E0
		// (set) Token: 0x06001757 RID: 5975 RVA: 0x000380E8 File Offset: 0x000362E8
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

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001758 RID: 5976 RVA: 0x000380F1 File Offset: 0x000362F1
		// (set) Token: 0x06001759 RID: 5977 RVA: 0x000380F9 File Offset: 0x000362F9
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

		// Token: 0x0600175A RID: 5978 RVA: 0x00038104 File Offset: 0x00036304
		public CT_PageField AddNewPageField()
		{
			if (this.pageFieldField == null)
			{
				this.pageFieldField = new List<CT_PageField>();
			}
			CT_PageField ct_PageField = new CT_PageField();
			this.pageFieldField.Add(ct_PageField);
			return ct_PageField;
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x00038137 File Offset: 0x00036337
		public uint SizeOfPageFieldArray()
		{
			if (this.pageFieldField == null)
			{
				this.pageFieldField = new List<CT_PageField>();
			}
			return (uint)this.pageFieldField.Count;
		}

		// Token: 0x04000C7E RID: 3198
		private List<CT_PageField> pageFieldField;

		// Token: 0x04000C7F RID: 3199
		private uint countField;

		// Token: 0x04000C80 RID: 3200
		private bool countFieldSpecified;
	}
}
