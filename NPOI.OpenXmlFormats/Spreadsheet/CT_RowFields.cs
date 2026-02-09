using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200022F RID: 559
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_RowFields
	{
		// Token: 0x0600171B RID: 5915 RVA: 0x00037550 File Offset: 0x00035750
		public static CT_RowFields Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RowFields ct_RowFields = new CT_RowFields();
			if (node.Attributes["count"] != null)
			{
				ct_RowFields.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_RowFields.field = new List<CT_Field>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "field")
				{
					ct_RowFields.field.Add(CT_Field.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_RowFields;
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0003760C File Offset: 0x0003580C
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

		// Token: 0x0600171D RID: 5917 RVA: 0x000376AC File Offset: 0x000358AC
		public CT_RowFields()
		{
			this.fieldField = new List<CT_Field>();
			this.countField = 0U;
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x0600171E RID: 5918 RVA: 0x000376C6 File Offset: 0x000358C6
		// (set) Token: 0x0600171F RID: 5919 RVA: 0x000376CE File Offset: 0x000358CE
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

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001720 RID: 5920 RVA: 0x000376D7 File Offset: 0x000358D7
		// (set) Token: 0x06001721 RID: 5921 RVA: 0x000376DF File Offset: 0x000358DF
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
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

		// Token: 0x06001722 RID: 5922 RVA: 0x000376E8 File Offset: 0x000358E8
		public CT_Field AddNewField()
		{
			CT_Field ct_Field = new CT_Field();
			this.fieldField.Add(ct_Field);
			return ct_Field;
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x00037708 File Offset: 0x00035908
		public uint SizeOfFieldArray()
		{
			return (uint)this.fieldField.Count;
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x00037715 File Offset: 0x00035915
		public List<CT_Field> GetFieldArray()
		{
			return this.fieldField;
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x0003771D File Offset: 0x0003591D
		public CT_Field GetFieldArray(int p)
		{
			return this.fieldField[p];
		}

		// Token: 0x04000C6F RID: 3183
		private List<CT_Field> fieldField;

		// Token: 0x04000C70 RID: 3184
		private uint countField;
	}
}
