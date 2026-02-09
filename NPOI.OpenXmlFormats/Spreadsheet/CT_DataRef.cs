using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F6 RID: 1270
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DataRef
	{
		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x06003229 RID: 12841 RVA: 0x0007E2F0 File Offset: 0x0007C4F0
		// (set) Token: 0x0600322A RID: 12842 RVA: 0x0007E2F8 File Offset: 0x0007C4F8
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

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x0600322B RID: 12843 RVA: 0x0007E301 File Offset: 0x0007C501
		// (set) Token: 0x0600322C RID: 12844 RVA: 0x0007E309 File Offset: 0x0007C509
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

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x0600322D RID: 12845 RVA: 0x0007E312 File Offset: 0x0007C512
		// (set) Token: 0x0600322E RID: 12846 RVA: 0x0007E31A File Offset: 0x0007C51A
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

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x0600322F RID: 12847 RVA: 0x0007E323 File Offset: 0x0007C523
		// (set) Token: 0x06003230 RID: 12848 RVA: 0x0007E32B File Offset: 0x0007C52B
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

		// Token: 0x06003231 RID: 12849 RVA: 0x0007E334 File Offset: 0x0007C534
		public static CT_DataRef Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_DataRef
			{
				@ref = XmlHelper.ReadString(node.Attributes["ref"]),
				name = XmlHelper.ReadString(node.Attributes["name"]),
				sheet = XmlHelper.ReadString(node.Attributes["sheet"]),
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"])
			};
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x0007E3C0 File Offset: 0x0007C5C0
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

		// Token: 0x0400200B RID: 8203
		private string refField;

		// Token: 0x0400200C RID: 8204
		private string nameField;

		// Token: 0x0400200D RID: 8205
		private string sheetField;

		// Token: 0x0400200E RID: 8206
		private string idField;
	}
}
