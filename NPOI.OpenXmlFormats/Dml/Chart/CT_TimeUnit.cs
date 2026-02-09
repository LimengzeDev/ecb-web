using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B6 RID: 182
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_TimeUnit
	{
		// Token: 0x060006A6 RID: 1702 RVA: 0x0000F808 File Offset: 0x0000DA08
		public static CT_TimeUnit Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TimeUnit ct_TimeUnit = new CT_TimeUnit();
			if (node.Attributes["val"] != null)
			{
				ct_TimeUnit.val = (ST_TimeUnit)Enum.Parse(typeof(ST_TimeUnit), node.Attributes["val"].Value);
			}
			return ct_TimeUnit;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0000F864 File Offset: 0x0000DA64
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0000F8B9 File Offset: 0x0000DAB9
		public CT_TimeUnit()
		{
			this.valField = ST_TimeUnit.days;
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0000F8C8 File Offset: 0x0000DAC8
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x0000F8D0 File Offset: 0x0000DAD0
		[DefaultValue(ST_TimeUnit.days)]
		[XmlAttribute]
		public ST_TimeUnit val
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

		// Token: 0x040003C7 RID: 967
		private ST_TimeUnit valField;
	}
}
