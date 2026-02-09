using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200027D RID: 637
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_MergeCell
	{
		// Token: 0x06001BF5 RID: 7157 RVA: 0x00042EDC File Offset: 0x000410DC
		public static CT_MergeCell Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_MergeCell
			{
				@ref = XmlHelper.ReadString(node.Attributes["ref"])
			};
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x00042F10 File Offset: 0x00041110
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			sw.Write("/>");
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x00042F3F File Offset: 0x0004113F
		// (set) Token: 0x06001BF8 RID: 7160 RVA: 0x00042F47 File Offset: 0x00041147
		[XmlAttribute]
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

		// Token: 0x04000E8E RID: 3726
		private string refField;
	}
}
