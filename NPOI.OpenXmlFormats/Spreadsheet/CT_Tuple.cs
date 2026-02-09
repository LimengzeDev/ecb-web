using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001FE RID: 510
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Tuple
	{
		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x0002E534 File Offset: 0x0002C734
		// (set) Token: 0x0600136F RID: 4975 RVA: 0x0002E53C File Offset: 0x0002C73C
		[XmlAttribute]
		public uint fld
		{
			get
			{
				return this.fldField;
			}
			set
			{
				this.fldField = value;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001370 RID: 4976 RVA: 0x0002E545 File Offset: 0x0002C745
		// (set) Token: 0x06001371 RID: 4977 RVA: 0x0002E54D File Offset: 0x0002C74D
		[XmlIgnore]
		public bool fldSpecified
		{
			get
			{
				return this.fldFieldSpecified;
			}
			set
			{
				this.fldFieldSpecified = value;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001372 RID: 4978 RVA: 0x0002E556 File Offset: 0x0002C756
		// (set) Token: 0x06001373 RID: 4979 RVA: 0x0002E55E File Offset: 0x0002C75E
		[XmlAttribute]
		public uint hier
		{
			get
			{
				return this.hierField;
			}
			set
			{
				this.hierField = value;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001374 RID: 4980 RVA: 0x0002E567 File Offset: 0x0002C767
		// (set) Token: 0x06001375 RID: 4981 RVA: 0x0002E56F File Offset: 0x0002C76F
		[XmlIgnore]
		public bool hierSpecified
		{
			get
			{
				return this.hierFieldSpecified;
			}
			set
			{
				this.hierFieldSpecified = value;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001376 RID: 4982 RVA: 0x0002E578 File Offset: 0x0002C778
		// (set) Token: 0x06001377 RID: 4983 RVA: 0x0002E580 File Offset: 0x0002C780
		[XmlAttribute]
		public uint item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x0002E58C File Offset: 0x0002C78C
		public static CT_Tuple Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Tuple ct_Tuple = new CT_Tuple();
			if (node.Attributes["fld"] != null)
			{
				ct_Tuple.fld = XmlHelper.ReadUInt(node.Attributes["fld"]);
			}
			if (node.Attributes["hier"] != null)
			{
				ct_Tuple.hier = XmlHelper.ReadUInt(node.Attributes["hier"]);
			}
			if (node.Attributes["item"] != null)
			{
				ct_Tuple.item = XmlHelper.ReadUInt(node.Attributes["item"]);
			}
			return ct_Tuple;
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0002E62C File Offset: 0x0002C82C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "fld", this.fld);
			XmlHelper.WriteAttribute(sw, "hier", this.hier);
			XmlHelper.WriteAttribute(sw, "item", this.item);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04000ABF RID: 2751
		private uint fldField;

		// Token: 0x04000AC0 RID: 2752
		private bool fldFieldSpecified;

		// Token: 0x04000AC1 RID: 2753
		private uint hierField;

		// Token: 0x04000AC2 RID: 2754
		private bool hierFieldSpecified;

		// Token: 0x04000AC3 RID: 2755
		private uint itemField;
	}
}
