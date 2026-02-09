using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000EA RID: 234
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_SplitType
	{
		// Token: 0x060008CF RID: 2255 RVA: 0x00015163 File Offset: 0x00013363
		public CT_SplitType()
		{
			this.valField = ST_SplitType.auto;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00015174 File Offset: 0x00013374
		public static CT_SplitType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SplitType ct_SplitType = new CT_SplitType();
			if (node.Attributes["val"] != null)
			{
				ct_SplitType.val = (ST_SplitType)Enum.Parse(typeof(ST_SplitType), node.Attributes["val"].Value);
			}
			return ct_SplitType;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x000151D0 File Offset: 0x000133D0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x00015225 File Offset: 0x00013425
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x0001522D File Offset: 0x0001342D
		[DefaultValue(ST_SplitType.auto)]
		[XmlAttribute]
		public ST_SplitType val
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

		// Token: 0x040004D1 RID: 1233
		private ST_SplitType valField;
	}
}
