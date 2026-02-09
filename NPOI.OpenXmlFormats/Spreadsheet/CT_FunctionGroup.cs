using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004D8 RID: 1240
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_FunctionGroup
	{
		// Token: 0x0600306A RID: 12394 RVA: 0x0007A3B4 File Offset: 0x000785B4
		public static CT_FunctionGroup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FunctionGroup
			{
				name = XmlHelper.ReadString(node.Attributes["name"])
			};
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x0007A3E8 File Offset: 0x000785E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x0600306C RID: 12396 RVA: 0x0007A428 File Offset: 0x00078628
		// (set) Token: 0x0600306D RID: 12397 RVA: 0x0007A430 File Offset: 0x00078630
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

		// Token: 0x04001F3C RID: 7996
		private string nameField;
	}
}
