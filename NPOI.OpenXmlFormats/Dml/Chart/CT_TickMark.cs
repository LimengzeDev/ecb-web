using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000AF RID: 175
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_TickMark
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x0000F532 File Offset: 0x0000D732
		public CT_TickMark()
		{
			this.valField = ST_TickMark.cross;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0000F544 File Offset: 0x0000D744
		public static CT_TickMark Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TickMark ct_TickMark = new CT_TickMark();
			if (node.Attributes["val"] != null)
			{
				ct_TickMark.val = (ST_TickMark)Enum.Parse(typeof(ST_TickMark), node.Attributes["val"].Value);
			}
			return ct_TickMark;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0000F59E File Offset: 0x0000D79E
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0000F5D7 File Offset: 0x0000D7D7
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x0000F5DF File Offset: 0x0000D7DF
		[XmlAttribute]
		[DefaultValue(ST_TickMark.cross)]
		public ST_TickMark val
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

		// Token: 0x040003B5 RID: 949
		private ST_TickMark valField;
	}
}
