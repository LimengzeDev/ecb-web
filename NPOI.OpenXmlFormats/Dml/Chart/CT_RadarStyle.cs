using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000022 RID: 34
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_RadarStyle
	{
		// Token: 0x06000168 RID: 360 RVA: 0x00005836 File Offset: 0x00003A36
		public CT_RadarStyle()
		{
			this.valField = ST_RadarStyle.standard;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00005848 File Offset: 0x00003A48
		public static CT_RadarStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RadarStyle ct_RadarStyle = new CT_RadarStyle();
			if (node.Attributes["val"] != null)
			{
				ct_RadarStyle.val = (ST_RadarStyle)Enum.Parse(typeof(ST_RadarStyle), node.Attributes["val"].Value);
			}
			return ct_RadarStyle;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000058A4 File Offset: 0x00003AA4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600016B RID: 363 RVA: 0x000058F9 File Offset: 0x00003AF9
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00005901 File Offset: 0x00003B01
		[DefaultValue(ST_RadarStyle.standard)]
		[XmlAttribute]
		public ST_RadarStyle val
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

		// Token: 0x040000A1 RID: 161
		private ST_RadarStyle valField;
	}
}
