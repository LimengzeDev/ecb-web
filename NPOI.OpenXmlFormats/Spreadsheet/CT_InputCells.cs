using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F3 RID: 1267
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_InputCells
	{
		// Token: 0x06003206 RID: 12806 RVA: 0x0007DD8C File Offset: 0x0007BF8C
		public CT_InputCells()
		{
			this.deletedField = false;
			this.undoneField = false;
		}

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x06003207 RID: 12807 RVA: 0x0007DDA2 File Offset: 0x0007BFA2
		// (set) Token: 0x06003208 RID: 12808 RVA: 0x0007DDAA File Offset: 0x0007BFAA
		public string r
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

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06003209 RID: 12809 RVA: 0x0007DDB3 File Offset: 0x0007BFB3
		// (set) Token: 0x0600320A RID: 12810 RVA: 0x0007DDBB File Offset: 0x0007BFBB
		[DefaultValue(false)]
		public bool deleted
		{
			get
			{
				return this.deletedField;
			}
			set
			{
				this.deletedField = value;
			}
		}

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x0600320B RID: 12811 RVA: 0x0007DDC4 File Offset: 0x0007BFC4
		// (set) Token: 0x0600320C RID: 12812 RVA: 0x0007DDCC File Offset: 0x0007BFCC
		[DefaultValue(false)]
		public bool undone
		{
			get
			{
				return this.undoneField;
			}
			set
			{
				this.undoneField = value;
			}
		}

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x0600320D RID: 12813 RVA: 0x0007DDD5 File Offset: 0x0007BFD5
		// (set) Token: 0x0600320E RID: 12814 RVA: 0x0007DDDD File Offset: 0x0007BFDD
		public string val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x0600320F RID: 12815 RVA: 0x0007DDE6 File Offset: 0x0007BFE6
		// (set) Token: 0x06003210 RID: 12816 RVA: 0x0007DDEE File Offset: 0x0007BFEE
		public uint numFmtId
		{
			get
			{
				return this.numFmtIdField;
			}
			set
			{
				this.numFmtIdField = value;
			}
		}

		// Token: 0x06003211 RID: 12817 RVA: 0x0007DDF8 File Offset: 0x0007BFF8
		public static CT_InputCells Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_InputCells
			{
				r = XmlHelper.ReadString(node.Attributes["r"]),
				deleted = XmlHelper.ReadBool(node.Attributes["deleted"]),
				undone = XmlHelper.ReadBool(node.Attributes["undone"]),
				val = XmlHelper.ReadString(node.Attributes["val"]),
				numFmtId = XmlHelper.ReadUInt(node.Attributes["numFmtId"])
			};
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x0007DE98 File Offset: 0x0007C098
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r", this.r);
			XmlHelper.WriteAttribute(sw, "deleted", this.deleted);
			XmlHelper.WriteAttribute(sw, "undone", this.undone);
			XmlHelper.WriteAttribute(sw, "val", this.val);
			XmlHelper.WriteAttribute(sw, "numFmtId", this.numFmtId, true);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04001FFD RID: 8189
		private string rField;

		// Token: 0x04001FFE RID: 8190
		private bool deletedField;

		// Token: 0x04001FFF RID: 8191
		private bool undoneField;

		// Token: 0x04002000 RID: 8192
		private string valField;

		// Token: 0x04002001 RID: 8193
		private uint numFmtIdField;

		// Token: 0x04002002 RID: 8194
		private bool numFmtIdFieldSpecified;
	}
}
