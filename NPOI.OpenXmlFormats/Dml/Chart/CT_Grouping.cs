using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F0 RID: 240
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_Grouping
	{
		// Token: 0x060008E3 RID: 2275 RVA: 0x0001545E File Offset: 0x0001365E
		public CT_Grouping()
		{
			this.valField = ST_Grouping.standard;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00015470 File Offset: 0x00013670
		public static CT_Grouping Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Grouping ct_Grouping = new CT_Grouping();
			if (node.Attributes["val"] != null)
			{
				ct_Grouping.val = (ST_Grouping)Enum.Parse(typeof(ST_Grouping), node.Attributes["val"].Value);
			}
			return ct_Grouping;
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x000154CC File Offset: 0x000136CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x00015521 File Offset: 0x00013721
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x00015529 File Offset: 0x00013729
		[XmlAttribute]
		[DefaultValue(ST_Grouping.standard)]
		public ST_Grouping val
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

		// Token: 0x040004E2 RID: 1250
		private ST_Grouping valField;
	}
}
