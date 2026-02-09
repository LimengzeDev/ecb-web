using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000582 RID: 1410
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ExternalCell
	{
		// Token: 0x060037ED RID: 14317 RVA: 0x00087AD8 File Offset: 0x00085CD8
		public CT_ExternalCell()
		{
			this.tField = ST_CellType.n;
			this.vmField = 0U;
		}

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x060037EE RID: 14318 RVA: 0x00087AEE File Offset: 0x00085CEE
		// (set) Token: 0x060037EF RID: 14319 RVA: 0x00087AF6 File Offset: 0x00085CF6
		public string v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x060037F0 RID: 14320 RVA: 0x00087AFF File Offset: 0x00085CFF
		// (set) Token: 0x060037F1 RID: 14321 RVA: 0x00087B07 File Offset: 0x00085D07
		[XmlAttribute]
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

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x060037F2 RID: 14322 RVA: 0x00087B10 File Offset: 0x00085D10
		// (set) Token: 0x060037F3 RID: 14323 RVA: 0x00087B18 File Offset: 0x00085D18
		[DefaultValue(ST_CellType.n)]
		[XmlAttribute]
		public ST_CellType t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x060037F4 RID: 14324 RVA: 0x00087B21 File Offset: 0x00085D21
		// (set) Token: 0x060037F5 RID: 14325 RVA: 0x00087B29 File Offset: 0x00085D29
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint vm
		{
			get
			{
				return this.vmField;
			}
			set
			{
				this.vmField = value;
			}
		}

		// Token: 0x060037F6 RID: 14326 RVA: 0x00087B34 File Offset: 0x00085D34
		internal static CT_ExternalCell Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_ExternalCell ct_ExternalCell = new CT_ExternalCell();
			ct_ExternalCell.rField = XmlHelper.ReadString(node.Attributes["r"]);
			if (node.Attributes["t"] != null)
			{
				ct_ExternalCell.tField = (ST_CellType)Enum.Parse(typeof(ST_CellType), node.Attributes["t"].Value);
			}
			ct_ExternalCell.vm = XmlHelper.ReadUInt(node.Attributes["vm"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "v")
				{
					ct_ExternalCell.v = xmlNode.InnerText;
				}
			}
			return ct_ExternalCell;
		}

		// Token: 0x060037F7 RID: 14327 RVA: 0x00087C24 File Offset: 0x00085E24
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r", this.rField);
			if (this.t != ST_CellType.n)
			{
				XmlHelper.WriteAttribute(sw, "t", this.tField.ToString());
			}
			XmlHelper.WriteAttribute(sw, "vm", this.vmField);
			if (this.v == null)
			{
				sw.Write("/>");
				return;
			}
			sw.Write(">");
			sw.Write(string.Format("<v>{0}</v>", XmlHelper.EncodeXml(this.v)));
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002366 RID: 9062
		private string vField;

		// Token: 0x04002367 RID: 9063
		private string rField;

		// Token: 0x04002368 RID: 9064
		private ST_CellType tField;

		// Token: 0x04002369 RID: 9065
		private uint vmField;
	}
}
