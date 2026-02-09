using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200001D RID: 29
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_BarGrouping
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00004856 File Offset: 0x00002A56
		public CT_BarGrouping()
		{
			this.valField = ST_BarGrouping.clustered;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00004868 File Offset: 0x00002A68
		public static CT_BarGrouping Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BarGrouping ct_BarGrouping = new CT_BarGrouping();
			if (node.Attributes["val"] != null)
			{
				ct_BarGrouping.val = (ST_BarGrouping)Enum.Parse(typeof(ST_BarGrouping), node.Attributes["val"].Value);
			}
			return ct_BarGrouping;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000048C4 File Offset: 0x00002AC4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00004919 File Offset: 0x00002B19
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00004921 File Offset: 0x00002B21
		[DefaultValue(ST_BarGrouping.clustered)]
		[XmlAttribute]
		public ST_BarGrouping val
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

		// Token: 0x04000079 RID: 121
		private ST_BarGrouping valField;
	}
}
