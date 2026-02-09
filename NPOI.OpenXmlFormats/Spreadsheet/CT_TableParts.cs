using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000520 RID: 1312
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_TableParts
	{
		// Token: 0x06003409 RID: 13321 RVA: 0x00082CFC File Offset: 0x00080EFC
		public CT_TableParts()
		{
			this.tablePartField = new List<CT_TablePart>();
		}

		// Token: 0x0600340A RID: 13322 RVA: 0x00082D10 File Offset: 0x00080F10
		public CT_TablePart AddNewTablePart()
		{
			CT_TablePart ct_TablePart = new CT_TablePart();
			this.tablePart.Add(ct_TablePart);
			return ct_TablePart;
		}

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x0600340B RID: 13323 RVA: 0x00082D30 File Offset: 0x00080F30
		// (set) Token: 0x0600340C RID: 13324 RVA: 0x00082D38 File Offset: 0x00080F38
		[XmlElement]
		public List<CT_TablePart> tablePart
		{
			get
			{
				return this.tablePartField;
			}
			set
			{
				this.tablePartField = value;
			}
		}

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x0600340D RID: 13325 RVA: 0x00082D41 File Offset: 0x00080F41
		// (set) Token: 0x0600340E RID: 13326 RVA: 0x00082D49 File Offset: 0x00080F49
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

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x0600340F RID: 13327 RVA: 0x00082D52 File Offset: 0x00080F52
		// (set) Token: 0x06003410 RID: 13328 RVA: 0x00082D5A File Offset: 0x00080F5A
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

		// Token: 0x06003411 RID: 13329 RVA: 0x00082D64 File Offset: 0x00080F64
		public static CT_TableParts Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TableParts ct_TableParts = new CT_TableParts();
			ct_TableParts.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_TableParts.tablePart = new List<CT_TablePart>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tablePart")
				{
					ct_TableParts.tablePart.Add(CT_TablePart.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_TableParts;
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x00082E0C File Offset: 0x0008100C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.tablePart != null)
			{
				foreach (CT_TablePart ct_TablePart in this.tablePart)
				{
					ct_TablePart.Write(sw, "tablePart");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0400213E RID: 8510
		private List<CT_TablePart> tablePartField;

		// Token: 0x0400213F RID: 8511
		private uint countField;

		// Token: 0x04002140 RID: 8512
		private bool countFieldSpecified;
	}
}
