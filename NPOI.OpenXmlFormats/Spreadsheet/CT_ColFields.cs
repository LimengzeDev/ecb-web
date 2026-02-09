using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000233 RID: 563
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_ColFields
	{
		// Token: 0x0600173F RID: 5951 RVA: 0x00037BD0 File Offset: 0x00035DD0
		public static CT_ColFields Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ColFields ct_ColFields = new CT_ColFields();
			if (node.Attributes["count"] != null)
			{
				ct_ColFields.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_ColFields.field = new List<CT_Field>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "field")
				{
					ct_ColFields.field.Add(CT_Field.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ColFields;
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x00037C8C File Offset: 0x00035E8C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.field != null)
			{
				foreach (CT_Field ct_Field in this.field)
				{
					ct_Field.Write(sw, "field");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x00037D2C File Offset: 0x00035F2C
		public CT_ColFields()
		{
			this.fieldField = new List<CT_Field>();
			this.countField = 0U;
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x00037D46 File Offset: 0x00035F46
		// (set) Token: 0x06001743 RID: 5955 RVA: 0x00037D4E File Offset: 0x00035F4E
		[XmlElement("field", Order = 0)]
		public List<CT_Field> field
		{
			get
			{
				return this.fieldField;
			}
			set
			{
				this.fieldField = value;
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x00037D57 File Offset: 0x00035F57
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x00037D5F File Offset: 0x00035F5F
		[DefaultValue(typeof(uint), "0")]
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

		// Token: 0x06001746 RID: 5958 RVA: 0x00037D68 File Offset: 0x00035F68
		public uint SizeOfFieldArray()
		{
			if (this.fieldField == null)
			{
				this.fieldField = new List<CT_Field>();
			}
			return (uint)this.fieldField.Count;
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x00037D88 File Offset: 0x00035F88
		public CT_Field AddNewField()
		{
			if (this.fieldField == null)
			{
				this.fieldField = new List<CT_Field>();
			}
			CT_Field ct_Field = new CT_Field();
			this.fieldField.Add(ct_Field);
			return ct_Field;
		}

		// Token: 0x04000C79 RID: 3193
		private List<CT_Field> fieldField;

		// Token: 0x04000C7A RID: 3194
		private uint countField;
	}
}
