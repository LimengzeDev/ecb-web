using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000029 RID: 41
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_FirstSliceAng
	{
		// Token: 0x060001B0 RID: 432 RVA: 0x00006657 File Offset: 0x00004857
		public CT_FirstSliceAng()
		{
			this.valField = 0;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00006668 File Offset: 0x00004868
		public static CT_FirstSliceAng Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FirstSliceAng ct_FirstSliceAng = new CT_FirstSliceAng();
			if (node.Attributes["val"] != null)
			{
				ct_FirstSliceAng.val = XmlHelper.ReadUShort(node.Attributes["val"]);
			}
			return ct_FirstSliceAng;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000066AE File Offset: 0x000048AE
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x000066EE File Offset: 0x000048EE
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x000066F6 File Offset: 0x000048F6
		[XmlAttribute]
		[DefaultValue(typeof(ushort), "0")]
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

		// Token: 0x040000C0 RID: 192
		private ushort valField;
	}
}
