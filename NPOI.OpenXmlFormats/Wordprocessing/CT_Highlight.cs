using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003AE RID: 942
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Highlight
	{
		// Token: 0x060025A3 RID: 9635 RVA: 0x00065B44 File Offset: 0x00063D44
		public static CT_Highlight Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Highlight ct_Highlight = new CT_Highlight();
			if (node.Attributes["w:val"] != null)
			{
				ct_Highlight.val = (ST_HighlightColor)Enum.Parse(typeof(ST_HighlightColor), node.Attributes["w:val"].Value);
			}
			return ct_Highlight;
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x00065BA0 File Offset: 0x00063DA0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x00065BF5 File Offset: 0x00063DF5
		// (set) Token: 0x060025A6 RID: 9638 RVA: 0x00065BFD File Offset: 0x00063DFD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_HighlightColor val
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

		// Token: 0x0400167A RID: 5754
		private ST_HighlightColor valField;
	}
}
