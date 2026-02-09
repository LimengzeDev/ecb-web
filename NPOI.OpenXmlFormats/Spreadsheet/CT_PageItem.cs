using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001EE RID: 494
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PageItem
	{
		// Token: 0x06001259 RID: 4697 RVA: 0x0002BBA8 File Offset: 0x00029DA8
		public static CT_PageItem Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PageItem
			{
				name = XmlHelper.ReadString(node.Attributes["name"])
			};
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x0002BBDC File Offset: 0x00029DDC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x0002BC1C File Offset: 0x00029E1C
		// (set) Token: 0x0600125C RID: 4700 RVA: 0x0002BC24 File Offset: 0x00029E24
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

		// Token: 0x04000A48 RID: 2632
		private string nameField;
	}
}
