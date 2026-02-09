using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000249 RID: 585
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Member
	{
		// Token: 0x0600182D RID: 6189 RVA: 0x0003A474 File Offset: 0x00038674
		public static CT_Member Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Member
			{
				name = XmlHelper.ReadString(node.Attributes["name"])
			};
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x0003A4A8 File Offset: 0x000386A8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x0003A4E8 File Offset: 0x000386E8
		// (set) Token: 0x06001830 RID: 6192 RVA: 0x0003A4F0 File Offset: 0x000386F0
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

		// Token: 0x04000CEA RID: 3306
		private string nameField;
	}
}
