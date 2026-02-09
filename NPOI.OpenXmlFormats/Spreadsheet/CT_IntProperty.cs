using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000594 RID: 1428
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_IntProperty
	{
		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x0600385A RID: 14426 RVA: 0x0008894A File Offset: 0x00086B4A
		// (set) Token: 0x0600385B RID: 14427 RVA: 0x00088952 File Offset: 0x00086B52
		[XmlAttribute]
		public int val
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

		// Token: 0x0600385C RID: 14428 RVA: 0x0008895C File Offset: 0x00086B5C
		public static CT_IntProperty Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_IntProperty
			{
				val = XmlHelper.ReadInt(node.Attributes["val"])
			};
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x00088990 File Offset: 0x00086B90
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write("/>");
		}

		// Token: 0x04002395 RID: 9109
		private int valField;
	}
}
