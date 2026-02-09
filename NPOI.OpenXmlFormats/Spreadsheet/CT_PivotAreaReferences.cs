using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004E6 RID: 1254
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PivotAreaReferences
	{
		// Token: 0x0600313E RID: 12606 RVA: 0x0007C240 File Offset: 0x0007A440
		public static CT_PivotAreaReferences Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotAreaReferences ct_PivotAreaReferences = new CT_PivotAreaReferences();
			ct_PivotAreaReferences.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_PivotAreaReferences.reference = new List<CT_PivotAreaReference>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "reference")
				{
					ct_PivotAreaReferences.reference.Add(CT_PivotAreaReference.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotAreaReferences;
		}

		// Token: 0x0600313F RID: 12607 RVA: 0x0007C2E8 File Offset: 0x0007A4E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.reference != null)
			{
				foreach (CT_PivotAreaReference ct_PivotAreaReference in this.reference)
				{
					ct_PivotAreaReference.Write(sw, "reference");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06003140 RID: 12608 RVA: 0x0007C388 File Offset: 0x0007A588
		public CT_PivotAreaReferences()
		{
			this.referenceField = new List<CT_PivotAreaReference>();
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x0007C39B File Offset: 0x0007A59B
		// (set) Token: 0x06003142 RID: 12610 RVA: 0x0007C3A3 File Offset: 0x0007A5A3
		public List<CT_PivotAreaReference> reference
		{
			get
			{
				return this.referenceField;
			}
			set
			{
				this.referenceField = value;
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06003143 RID: 12611 RVA: 0x0007C3AC File Offset: 0x0007A5AC
		// (set) Token: 0x06003144 RID: 12612 RVA: 0x0007C3B4 File Offset: 0x0007A5B4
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

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06003145 RID: 12613 RVA: 0x0007C3BD File Offset: 0x0007A5BD
		// (set) Token: 0x06003146 RID: 12614 RVA: 0x0007C3C5 File Offset: 0x0007A5C5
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

		// Token: 0x04001F99 RID: 8089
		private List<CT_PivotAreaReference> referenceField;

		// Token: 0x04001F9A RID: 8090
		private uint countField;

		// Token: 0x04001F9B RID: 8091
		private bool countFieldSpecified;
	}
}
