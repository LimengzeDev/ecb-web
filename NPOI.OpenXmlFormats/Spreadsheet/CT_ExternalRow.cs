using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000581 RID: 1409
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ExternalRow
	{
		// Token: 0x060037E6 RID: 14310 RVA: 0x0008795C File Offset: 0x00085B5C
		public CT_ExternalRow()
		{
			this.cellField = new List<CT_ExternalCell>();
		}

		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x060037E7 RID: 14311 RVA: 0x0008796F File Offset: 0x00085B6F
		// (set) Token: 0x060037E8 RID: 14312 RVA: 0x0008797C File Offset: 0x00085B7C
		[XmlElement("cell")]
		public CT_ExternalCell[] cell
		{
			get
			{
				return this.cellField.ToArray();
			}
			set
			{
				this.cellField.Clear();
				this.cellField.AddRange(value);
			}
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x060037E9 RID: 14313 RVA: 0x00087995 File Offset: 0x00085B95
		// (set) Token: 0x060037EA RID: 14314 RVA: 0x0008799D File Offset: 0x00085B9D
		[XmlAttribute]
		public uint r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x000879A8 File Offset: 0x00085BA8
		internal static CT_ExternalRow Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_ExternalRow ct_ExternalRow = new CT_ExternalRow();
			ct_ExternalRow.r = XmlHelper.ReadUInt(node.Attributes["r"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cell")
				{
					ct_ExternalRow.cellField.Add(CT_ExternalCell.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ExternalRow;
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x00087A40 File Offset: 0x00085C40
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r", this.rField);
			sw.Write(">");
			foreach (CT_ExternalCell ct_ExternalCell in this.cellField)
			{
				ct_ExternalCell.Write(sw, "cell");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002364 RID: 9060
		private List<CT_ExternalCell> cellField;

		// Token: 0x04002365 RID: 9061
		private uint rField;
	}
}
