using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000228 RID: 552
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PivotFields
	{
		// Token: 0x06001671 RID: 5745 RVA: 0x00035A0C File Offset: 0x00033C0C
		public static CT_PivotFields Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotFields ct_PivotFields = new CT_PivotFields();
			if (node.Attributes["count"] != null)
			{
				ct_PivotFields.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_PivotFields.pivotField = new List<CT_PivotField>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotField")
				{
					ct_PivotFields.pivotField.Add(CT_PivotField.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotFields;
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x00035AC8 File Offset: 0x00033CC8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.pivotField != null)
			{
				foreach (CT_PivotField ct_PivotField in this.pivotField)
				{
					ct_PivotField.Write(sw, "pivotField");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x00035B68 File Offset: 0x00033D68
		public CT_PivotFields()
		{
			this.pivotFieldField = new List<CT_PivotField>();
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001674 RID: 5748 RVA: 0x00035B7B File Offset: 0x00033D7B
		// (set) Token: 0x06001675 RID: 5749 RVA: 0x00035B83 File Offset: 0x00033D83
		[XmlElement("pivotField", Order = 0)]
		public List<CT_PivotField> pivotField
		{
			get
			{
				return this.pivotFieldField;
			}
			set
			{
				this.pivotFieldField = value;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001676 RID: 5750 RVA: 0x00035B8C File Offset: 0x00033D8C
		// (set) Token: 0x06001677 RID: 5751 RVA: 0x00035B94 File Offset: 0x00033D94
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

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001678 RID: 5752 RVA: 0x00035B9D File Offset: 0x00033D9D
		// (set) Token: 0x06001679 RID: 5753 RVA: 0x00035BA5 File Offset: 0x00033DA5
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

		// Token: 0x0600167A RID: 5754 RVA: 0x00035BAE File Offset: 0x00033DAE
		public void SetPivotFieldArray(int columnIndex, CT_PivotField pivotField)
		{
			this.pivotFieldField[columnIndex] = pivotField;
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x00035BC0 File Offset: 0x00033DC0
		public CT_PivotField AddNewPivotField()
		{
			if (this.pivotFieldField == null)
			{
				this.pivotFieldField = new List<CT_PivotField>();
			}
			CT_PivotField ct_PivotField = new CT_PivotField();
			this.pivotFieldField.Add(ct_PivotField);
			return ct_PivotField;
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x00035BF3 File Offset: 0x00033DF3
		public uint SizeOfPivotFieldArray()
		{
			if (this.pivotFieldField == null)
			{
				this.pivotFieldField = new List<CT_PivotField>();
			}
			return (uint)this.pivotFieldField.Count;
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x00035C13 File Offset: 0x00033E13
		public CT_PivotField GetPivotFieldArray(int columnIndex)
		{
			if (this.pivotFieldField == null)
			{
				this.pivotFieldField = new List<CT_PivotField>();
			}
			return this.pivotFieldField[columnIndex];
		}

		// Token: 0x04000C11 RID: 3089
		private List<CT_PivotField> pivotFieldField;

		// Token: 0x04000C12 RID: 3090
		private uint countField;

		// Token: 0x04000C13 RID: 3091
		private bool countFieldSpecified;
	}
}
