using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F6 RID: 246
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_HPercent
	{
		// Token: 0x06000932 RID: 2354 RVA: 0x00016790 File Offset: 0x00014990
		public static CT_HPercent Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_HPercent
			{
				val = XmlHelper.ReadUShort(node.Attributes["val"])
			};
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x000167C4 File Offset: 0x000149C4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00016804 File Offset: 0x00014A04
		public CT_HPercent()
		{
			this.valField = 100;
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00016814 File Offset: 0x00014A14
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x0001681C File Offset: 0x00014A1C
		[XmlAttribute]
		[DefaultValue(typeof(ushort), "100")]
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

		// Token: 0x04000502 RID: 1282
		private ushort valField;
	}
}
