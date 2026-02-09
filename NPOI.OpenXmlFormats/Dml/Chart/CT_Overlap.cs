using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000EF RID: 239
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_Overlap
	{
		// Token: 0x060008DE RID: 2270 RVA: 0x000153B8 File Offset: 0x000135B8
		public static CT_Overlap Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Overlap ct_Overlap = new CT_Overlap();
			if (node.Attributes["val"] != null)
			{
				ct_Overlap.val = XmlHelper.ReadSByte(node.Attributes["val"]);
			}
			return ct_Overlap;
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x000153FE File Offset: 0x000135FE
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0001543E File Offset: 0x0001363E
		public CT_Overlap()
		{
			this.valField = 0;
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0001544D File Offset: 0x0001364D
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x00015455 File Offset: 0x00013655
		[DefaultValue(typeof(sbyte), "0")]
		[XmlAttribute]
		public sbyte val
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

		// Token: 0x040004E1 RID: 1249
		private sbyte valField;
	}
}
