using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200027F RID: 639
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot("sheet", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Sheet
	{
		// Token: 0x06001C29 RID: 7209 RVA: 0x00043590 File Offset: 0x00041790
		public static CT_Sheet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Sheet ct_Sheet = new CT_Sheet();
			ct_Sheet.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_Sheet.sheetId = XmlHelper.ReadUInt(node.Attributes["sheetId"]);
			if (node.Attributes["state"] != null)
			{
				ct_Sheet.state = (ST_SheetState)Enum.Parse(typeof(ST_SheetState), node.Attributes["state"].Value);
			}
			ct_Sheet.id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"]);
			return ct_Sheet;
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00043640 File Offset: 0x00041840
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "sheetId", this.sheetId);
			if (this.state != ST_SheetState.visible)
			{
				XmlHelper.WriteAttribute(sw, "state", this.state.ToString());
			}
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x000436D0 File Offset: 0x000418D0
		public CT_Sheet()
		{
			this.stateField = ST_SheetState.visible;
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000436DF File Offset: 0x000418DF
		public void Set(CT_Sheet sheet)
		{
			this.nameField = sheet.nameField;
			this.sheetIdField = sheet.sheetIdField;
			this.stateField = sheet.stateField;
			this.idField = sheet.idField;
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x00043714 File Offset: 0x00041914
		public CT_Sheet Copy()
		{
			return new CT_Sheet
			{
				idField = this.idField,
				sheetIdField = this.sheetIdField,
				nameField = this.nameField,
				stateField = this.stateField
			};
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x00043758 File Offset: 0x00041958
		// (set) Token: 0x06001C2F RID: 7215 RVA: 0x00043760 File Offset: 0x00041960
		[XmlAttribute("name")]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06001C30 RID: 7216 RVA: 0x00043769 File Offset: 0x00041969
		// (set) Token: 0x06001C31 RID: 7217 RVA: 0x00043771 File Offset: 0x00041971
		[XmlAttribute("sheetId")]
		public uint sheetId
		{
			get
			{
				return this.sheetIdField;
			}
			set
			{
				this.sheetIdField = value;
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06001C32 RID: 7218 RVA: 0x0004377A File Offset: 0x0004197A
		// (set) Token: 0x06001C33 RID: 7219 RVA: 0x00043782 File Offset: 0x00041982
		[XmlAttribute("state")]
		[DefaultValue(ST_SheetState.visible)]
		public ST_SheetState state
		{
			get
			{
				return this.stateField;
			}
			set
			{
				this.stateField = value;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06001C34 RID: 7220 RVA: 0x0004378B File Offset: 0x0004198B
		// (set) Token: 0x06001C35 RID: 7221 RVA: 0x00043793 File Offset: 0x00041993
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x04000E9D RID: 3741
		private string nameField;

		// Token: 0x04000E9E RID: 3742
		private uint sheetIdField;

		// Token: 0x04000E9F RID: 3743
		private ST_SheetState stateField;

		// Token: 0x04000EA0 RID: 3744
		private string idField;
	}
}
