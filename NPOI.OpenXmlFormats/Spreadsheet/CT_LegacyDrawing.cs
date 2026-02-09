using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200052A RID: 1322
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_LegacyDrawing
	{
		// Token: 0x0600348A RID: 13450 RVA: 0x0008430C File Offset: 0x0008250C
		public static CT_LegacyDrawing Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_LegacyDrawing
			{
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"])
			};
		}

		// Token: 0x0600348B RID: 13451 RVA: 0x00084345 File Offset: 0x00082545
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write("/>");
		}

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x0600348C RID: 13452 RVA: 0x00084374 File Offset: 0x00082574
		// (set) Token: 0x0600348D RID: 13453 RVA: 0x0008437C File Offset: 0x0008257C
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

		// Token: 0x0400216F RID: 8559
		private string idField = string.Empty;
	}
}
