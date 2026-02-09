using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200057E RID: 1406
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ExternalSheetName
	{
		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x060037CC RID: 14284 RVA: 0x000875C2 File Offset: 0x000857C2
		// (set) Token: 0x060037CD RID: 14285 RVA: 0x000875CA File Offset: 0x000857CA
		[XmlAttribute]
		public string val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x060037CE RID: 14286 RVA: 0x000875D4 File Offset: 0x000857D4
		internal static CT_ExternalSheetName Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			return new CT_ExternalSheetName
			{
				val = XmlHelper.ReadString(node.Attributes["val"])
			};
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x00087603 File Offset: 0x00085803
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.valField);
			sw.Write("/>");
		}

		// Token: 0x0400235C RID: 9052
		private string valField;
	}
}
