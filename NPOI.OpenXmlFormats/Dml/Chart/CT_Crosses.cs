using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B3 RID: 179
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Crosses
	{
		// Token: 0x0600069C RID: 1692 RVA: 0x0000F69C File Offset: 0x0000D89C
		public static CT_Crosses Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Crosses ct_Crosses = new CT_Crosses();
			if (node.Attributes["val"] != null)
			{
				ct_Crosses.val = (ST_Crosses)Enum.Parse(typeof(ST_Crosses), node.Attributes["val"].Value);
			}
			return ct_Crosses;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0000F6F8 File Offset: 0x0000D8F8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0000F74D File Offset: 0x0000D94D
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x0000F755 File Offset: 0x0000D955
		[XmlAttribute]
		public ST_Crosses val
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

		// Token: 0x040003C1 RID: 961
		private ST_Crosses valField;
	}
}
