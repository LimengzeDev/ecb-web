using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F2 RID: 498
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_WorksheetSource
	{
		// Token: 0x0600128B RID: 4747 RVA: 0x0002C254 File Offset: 0x0002A454
		public static CT_WorksheetSource Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_WorksheetSource
			{
				@ref = XmlHelper.ReadString(node.Attributes["ref"]),
				name = XmlHelper.ReadString(node.Attributes["name"]),
				sheet = XmlHelper.ReadString(node.Attributes["sheet"]),
				id = XmlHelper.ReadString(node.Attributes["r:id"])
			};
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x0002C2DC File Offset: 0x0002A4DC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "sheet", this.sheet);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x0002C35A File Offset: 0x0002A55A
		// (set) Token: 0x0600128E RID: 4750 RVA: 0x0002C362 File Offset: 0x0002A562
		[XmlAttribute]
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x0002C36B File Offset: 0x0002A56B
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x0002C373 File Offset: 0x0002A573
		[XmlAttribute]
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

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x0002C37C File Offset: 0x0002A57C
		// (set) Token: 0x06001292 RID: 4754 RVA: 0x0002C384 File Offset: 0x0002A584
		[XmlAttribute]
		public string sheet
		{
			get
			{
				return this.sheetField;
			}
			set
			{
				this.sheetField = value;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x0002C38D File Offset: 0x0002A58D
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x0002C395 File Offset: 0x0002A595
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

		// Token: 0x04000A5B RID: 2651
		private string refField;

		// Token: 0x04000A5C RID: 2652
		private string nameField;

		// Token: 0x04000A5D RID: 2653
		private string sheetField;

		// Token: 0x04000A5E RID: 2654
		private string idField;
	}
}
