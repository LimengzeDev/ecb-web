using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200051C RID: 1308
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Control
	{
		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x060033E4 RID: 13284 RVA: 0x0008279D File Offset: 0x0008099D
		// (set) Token: 0x060033E5 RID: 13285 RVA: 0x000827A5 File Offset: 0x000809A5
		public uint shapeId
		{
			get
			{
				return this.shapeIdField;
			}
			set
			{
				this.shapeIdField = value;
			}
		}

		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x060033E6 RID: 13286 RVA: 0x000827AE File Offset: 0x000809AE
		// (set) Token: 0x060033E7 RID: 13287 RVA: 0x000827B6 File Offset: 0x000809B6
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

		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x060033E8 RID: 13288 RVA: 0x000827BF File Offset: 0x000809BF
		// (set) Token: 0x060033E9 RID: 13289 RVA: 0x000827C7 File Offset: 0x000809C7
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

		// Token: 0x060033EA RID: 13290 RVA: 0x000827D0 File Offset: 0x000809D0
		public static CT_Control Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Control
			{
				shapeId = XmlHelper.ReadUInt(node.Attributes["shapeId"]),
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"]),
				name = XmlHelper.ReadString(node.Attributes["name"])
			};
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x00082840 File Offset: 0x00080A40
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "shapeId", this.shapeId);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002127 RID: 8487
		private uint shapeIdField;

		// Token: 0x04002128 RID: 8488
		private string idField;

		// Token: 0x04002129 RID: 8489
		private string nameField;
	}
}
