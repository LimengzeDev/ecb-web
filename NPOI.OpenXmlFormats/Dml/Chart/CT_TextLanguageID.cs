using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000FE RID: 254
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_TextLanguageID
	{
		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0001789D File Offset: 0x00015A9D
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x000178A5 File Offset: 0x00015AA5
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

		// Token: 0x0600099C RID: 2460 RVA: 0x000178B0 File Offset: 0x00015AB0
		public static CT_TextLanguageID Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TextLanguageID
			{
				val = XmlHelper.ReadString(node.Attributes["val"])
			};
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x000178E4 File Offset: 0x00015AE4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000527 RID: 1319
		private string valField;
	}
}
