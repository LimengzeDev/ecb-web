using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000EC RID: 236
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_GapAmount
	{
		// Token: 0x060008D4 RID: 2260 RVA: 0x00015236 File Offset: 0x00013436
		public CT_GapAmount()
		{
			this.valField = 150;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0001524C File Offset: 0x0001344C
		public static CT_GapAmount Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GapAmount ct_GapAmount = new CT_GapAmount();
			if (node.Attributes["val"] != null)
			{
				ct_GapAmount.val = XmlHelper.ReadUShort(node.Attributes["val"]);
			}
			return ct_GapAmount;
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00015292 File Offset: 0x00013492
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x000152D2 File Offset: 0x000134D2
		// (set) Token: 0x060008D8 RID: 2264 RVA: 0x000152DA File Offset: 0x000134DA
		[XmlAttribute]
		[DefaultValue(typeof(ushort), "150")]
		public ushort val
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

		// Token: 0x040004D8 RID: 1240
		private ushort valField;
	}
}
