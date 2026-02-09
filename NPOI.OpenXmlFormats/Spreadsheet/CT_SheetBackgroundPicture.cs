using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020005A2 RID: 1442
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SheetBackgroundPicture
	{
		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x060038EC RID: 14572 RVA: 0x00089B58 File Offset: 0x00087D58
		// (set) Token: 0x060038ED RID: 14573 RVA: 0x00089B60 File Offset: 0x00087D60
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

		// Token: 0x060038EE RID: 14574 RVA: 0x00089B6C File Offset: 0x00087D6C
		public static CT_SheetBackgroundPicture Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SheetBackgroundPicture
			{
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"])
			};
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x00089BA5 File Offset: 0x00087DA5
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x040023DD RID: 9181
		private string idField;
	}
}
