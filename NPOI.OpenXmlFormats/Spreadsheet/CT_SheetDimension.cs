using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004DD RID: 1245
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SheetDimension
	{
		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x0007A816 File Offset: 0x00078A16
		// (set) Token: 0x06003089 RID: 12425 RVA: 0x0007A81E File Offset: 0x00078A1E
		[XmlAttribute("ref")]
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x0007A828 File Offset: 0x00078A28
		public static CT_SheetDimension Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SheetDimension
			{
				@ref = XmlHelper.ReadString(node.Attributes["ref"])
			};
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x0007A85C File Offset: 0x00078A5C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			sw.Write("/>");
		}

		// Token: 0x04001F49 RID: 8009
		private string refField;
	}
}
