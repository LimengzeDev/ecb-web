using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004E3 RID: 1251
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Selection
	{
		// Token: 0x060030E4 RID: 12516 RVA: 0x0007B5D4 File Offset: 0x000797D4
		public CT_Selection()
		{
			this.paneField = ST_Pane.topLeft;
			this.activeCellIdField = 0U;
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x0007B5EC File Offset: 0x000797EC
		public static CT_Selection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Selection ct_Selection = new CT_Selection();
			if (node.Attributes["pane"] != null)
			{
				ct_Selection.pane = (ST_Pane)Enum.Parse(typeof(ST_Pane), node.Attributes["pane"].Value);
			}
			ct_Selection.activeCell = XmlHelper.ReadString(node.Attributes["activeCell"]);
			ct_Selection.activeCellId = XmlHelper.ReadUInt(node.Attributes["activeCellId"]);
			ct_Selection.sqref = XmlHelper.ReadString(node.Attributes["sqref"]);
			return ct_Selection;
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x0007B698 File Offset: 0x00079898
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.pane != ST_Pane.topLeft)
			{
				XmlHelper.WriteAttribute(sw, "pane", this.pane.ToString());
			}
			XmlHelper.WriteAttribute(sw, "activeCell", this.activeCell);
			XmlHelper.WriteAttribute(sw, "activeCellId", this.activeCellId);
			XmlHelper.WriteAttribute(sw, "sqref", this.sqref);
			sw.Write("/>");
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x0007B718 File Offset: 0x00079918
		public void SetSqref(string[] array)
		{
			if (array.Length > 0)
			{
				this.sqrefField = array[0];
			}
		}

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x060030E8 RID: 12520 RVA: 0x0007B729 File Offset: 0x00079929
		// (set) Token: 0x060030E9 RID: 12521 RVA: 0x0007B731 File Offset: 0x00079931
		[DefaultValue(ST_Pane.topLeft)]
		[XmlAttribute]
		public ST_Pane pane
		{
			get
			{
				return this.paneField;
			}
			set
			{
				this.paneField = value;
			}
		}

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x060030EA RID: 12522 RVA: 0x0007B73A File Offset: 0x0007993A
		// (set) Token: 0x060030EB RID: 12523 RVA: 0x0007B742 File Offset: 0x00079942
		[XmlAttribute]
		public string activeCell
		{
			get
			{
				return this.activeCellField;
			}
			set
			{
				this.activeCellField = value;
			}
		}

		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x060030EC RID: 12524 RVA: 0x0007B74B File Offset: 0x0007994B
		// (set) Token: 0x060030ED RID: 12525 RVA: 0x0007B753 File Offset: 0x00079953
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint activeCellId
		{
			get
			{
				return this.activeCellIdField;
			}
			set
			{
				this.activeCellIdField = value;
			}
		}

		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x0007B75C File Offset: 0x0007995C
		// (set) Token: 0x060030EF RID: 12527 RVA: 0x0007B764 File Offset: 0x00079964
		[XmlAttribute]
		public string sqref
		{
			get
			{
				return this.sqrefField;
			}
			set
			{
				this.sqrefField = value;
			}
		}

		// Token: 0x04001F71 RID: 8049
		private ST_Pane paneField;

		// Token: 0x04001F72 RID: 8050
		private string activeCellField;

		// Token: 0x04001F73 RID: 8051
		private uint activeCellIdField;

		// Token: 0x04001F74 RID: 8052
		private string sqrefField;
	}
}
