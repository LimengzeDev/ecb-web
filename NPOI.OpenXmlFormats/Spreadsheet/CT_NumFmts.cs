using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000276 RID: 630
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_NumFmts
	{
		// Token: 0x06001B6F RID: 7023 RVA: 0x00041BBC File Offset: 0x0003FDBC
		public static CT_NumFmts Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumFmts ct_NumFmts = new CT_NumFmts();
			ct_NumFmts.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_NumFmts.numFmt = new List<CT_NumFmt>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "numFmt")
				{
					ct_NumFmts.numFmt.Add(CT_NumFmt.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_NumFmts;
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x00041C64 File Offset: 0x0003FE64
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count, true);
			sw.Write(">");
			if (this.numFmt != null)
			{
				foreach (CT_NumFmt ct_NumFmt in this.numFmt)
				{
					ct_NumFmt.Write(sw, "numFmt");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x00041D08 File Offset: 0x0003FF08
		public CT_NumFmt AddNewNumFmt()
		{
			if (this.numFmtField == null)
			{
				this.numFmtField = new List<CT_NumFmt>();
			}
			CT_NumFmt ct_NumFmt = new CT_NumFmt();
			this.numFmtField.Add(ct_NumFmt);
			return ct_NumFmt;
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06001B72 RID: 7026 RVA: 0x00041D3B File Offset: 0x0003FF3B
		// (set) Token: 0x06001B73 RID: 7027 RVA: 0x00041D43 File Offset: 0x0003FF43
		[XmlElement]
		public List<CT_NumFmt> numFmt
		{
			get
			{
				return this.numFmtField;
			}
			set
			{
				this.numFmtField = value;
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x00041D4C File Offset: 0x0003FF4C
		// (set) Token: 0x06001B75 RID: 7029 RVA: 0x00041D54 File Offset: 0x0003FF54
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

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06001B76 RID: 7030 RVA: 0x00041D5D File Offset: 0x0003FF5D
		// (set) Token: 0x06001B77 RID: 7031 RVA: 0x00041D65 File Offset: 0x0003FF65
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

		// Token: 0x04000E68 RID: 3688
		private List<CT_NumFmt> numFmtField;

		// Token: 0x04000E69 RID: 3689
		private uint countField;

		// Token: 0x04000E6A RID: 3690
		private bool countFieldSpecified;
	}
}
