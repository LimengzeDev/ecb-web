using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000207 RID: 519
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_FieldsUsage
	{
		// Token: 0x0600142C RID: 5164 RVA: 0x00030194 File Offset: 0x0002E394
		public static CT_FieldsUsage Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FieldsUsage ct_FieldsUsage = new CT_FieldsUsage();
			if (node.Attributes["count"] != null)
			{
				ct_FieldsUsage.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_FieldsUsage.fieldUsage = new List<CT_FieldUsage>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fieldUsage")
				{
					ct_FieldsUsage.fieldUsage.Add(CT_FieldUsage.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_FieldsUsage;
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00030250 File Offset: 0x0002E450
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.fieldUsage != null)
			{
				foreach (CT_FieldUsage ct_FieldUsage in this.fieldUsage)
				{
					ct_FieldUsage.Write(sw, "fieldUsage");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x000302F0 File Offset: 0x0002E4F0
		public CT_FieldsUsage()
		{
			this.fieldUsageField = new List<CT_FieldUsage>();
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x00030303 File Offset: 0x0002E503
		// (set) Token: 0x06001430 RID: 5168 RVA: 0x0003030B File Offset: 0x0002E50B
		[XmlElement("fieldUsage", Order = 0)]
		public List<CT_FieldUsage> fieldUsage
		{
			get
			{
				return this.fieldUsageField;
			}
			set
			{
				this.fieldUsageField = value;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001431 RID: 5169 RVA: 0x00030314 File Offset: 0x0002E514
		// (set) Token: 0x06001432 RID: 5170 RVA: 0x0003031C File Offset: 0x0002E51C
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

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001433 RID: 5171 RVA: 0x00030325 File Offset: 0x0002E525
		// (set) Token: 0x06001434 RID: 5172 RVA: 0x0003032D File Offset: 0x0002E52D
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

		// Token: 0x04000B1B RID: 2843
		private List<CT_FieldUsage> fieldUsageField;

		// Token: 0x04000B1C RID: 2844
		private uint countField;

		// Token: 0x04000B1D RID: 2845
		private bool countFieldSpecified;
	}
}
