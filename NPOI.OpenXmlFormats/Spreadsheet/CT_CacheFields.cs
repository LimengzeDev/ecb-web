using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F5 RID: 501
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_CacheFields
	{
		// Token: 0x060012A6 RID: 4774 RVA: 0x0002C614 File Offset: 0x0002A814
		public static CT_CacheFields Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CacheFields ct_CacheFields = new CT_CacheFields();
			if (node.Attributes["count"] != null)
			{
				ct_CacheFields.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_CacheFields.cacheField = new List<CT_CacheField>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cacheField")
				{
					ct_CacheFields.cacheField.Add(CT_CacheField.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CacheFields;
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0002C6D0 File Offset: 0x0002A8D0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.cacheField != null)
			{
				foreach (CT_CacheField ct_CacheField in this.cacheField)
				{
					ct_CacheField.Write(sw, "cacheField");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0002C770 File Offset: 0x0002A970
		public CT_CacheFields()
		{
			this.cacheFieldField = new List<CT_CacheField>();
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x060012A9 RID: 4777 RVA: 0x0002C783 File Offset: 0x0002A983
		// (set) Token: 0x060012AA RID: 4778 RVA: 0x0002C78B File Offset: 0x0002A98B
		[XmlElement("cacheField", Order = 0)]
		public List<CT_CacheField> cacheField
		{
			get
			{
				return this.cacheFieldField;
			}
			set
			{
				this.cacheFieldField = value;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x060012AB RID: 4779 RVA: 0x0002C794 File Offset: 0x0002A994
		// (set) Token: 0x060012AC RID: 4780 RVA: 0x0002C79C File Offset: 0x0002A99C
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

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x060012AD RID: 4781 RVA: 0x0002C7A5 File Offset: 0x0002A9A5
		// (set) Token: 0x060012AE RID: 4782 RVA: 0x0002C7AD File Offset: 0x0002A9AD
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

		// Token: 0x060012AF RID: 4783 RVA: 0x0002C7B8 File Offset: 0x0002A9B8
		public CT_CacheField AddNewCacheField()
		{
			CT_CacheField ct_CacheField = new CT_CacheField();
			this.cacheFieldField.Add(ct_CacheField);
			return ct_CacheField;
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x0002C7D8 File Offset: 0x0002A9D8
		public uint SizeOfCacheFieldArray()
		{
			if (this.cacheFieldField == null)
			{
				return 0U;
			}
			return (uint)this.cacheFieldField.Count;
		}

		// Token: 0x04000A6A RID: 2666
		private List<CT_CacheField> cacheFieldField;

		// Token: 0x04000A6B RID: 2667
		private uint countField;

		// Token: 0x04000A6C RID: 2668
		private bool countFieldSpecified;
	}
}
