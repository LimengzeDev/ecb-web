using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000529 RID: 1321
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Drawing
	{
		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x06003485 RID: 13445 RVA: 0x0008426C File Offset: 0x0008246C
		// (set) Token: 0x06003486 RID: 13446 RVA: 0x00084274 File Offset: 0x00082474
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

		// Token: 0x06003487 RID: 13447 RVA: 0x00084280 File Offset: 0x00082480
		public static CT_Drawing Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Drawing
			{
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"])
			};
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x000842B9 File Offset: 0x000824B9
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0400216E RID: 8558
		private string idField = string.Empty;
	}
}
