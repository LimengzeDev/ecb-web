using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000D4 RID: 212
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_TrendlineType
	{
		// Token: 0x06000828 RID: 2088 RVA: 0x00013374 File Offset: 0x00011574
		public CT_TrendlineType()
		{
			this.valField = ST_TrendlineType.linear;
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00013384 File Offset: 0x00011584
		public static CT_TrendlineType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TrendlineType ct_TrendlineType = new CT_TrendlineType();
			if (node.Attributes["val"] != null)
			{
				ct_TrendlineType.val = (ST_TrendlineType)Enum.Parse(typeof(ST_TrendlineType), node.Attributes["val"].Value);
			}
			return ct_TrendlineType;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x000133E0 File Offset: 0x000115E0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00013435 File Offset: 0x00011635
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x0001343D File Offset: 0x0001163D
		[DefaultValue(ST_TrendlineType.linear)]
		[XmlAttribute]
		public ST_TrendlineType val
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

		// Token: 0x04000489 RID: 1161
		private ST_TrendlineType valField;
	}
}
