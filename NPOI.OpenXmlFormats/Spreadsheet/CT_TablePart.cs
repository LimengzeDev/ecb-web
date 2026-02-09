using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000521 RID: 1313
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_TablePart
	{
		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06003413 RID: 13331 RVA: 0x00082EAC File Offset: 0x000810AC
		// (set) Token: 0x06003414 RID: 13332 RVA: 0x00082EB4 File Offset: 0x000810B4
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

		// Token: 0x06003415 RID: 13333 RVA: 0x00082EC0 File Offset: 0x000810C0
		public static CT_TablePart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TablePart
			{
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"])
			};
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x00082EF9 File Offset: 0x000810F9
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002141 RID: 8513
		private string idField;
	}
}
