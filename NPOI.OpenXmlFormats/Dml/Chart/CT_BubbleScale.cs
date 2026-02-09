using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000017 RID: 23
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_BubbleScale
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x000037BA File Offset: 0x000019BA
		public CT_BubbleScale()
		{
			this.valField = 100U;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000037CC File Offset: 0x000019CC
		public static CT_BubbleScale Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BubbleScale ct_BubbleScale = new CT_BubbleScale();
			if (node.Attributes["val"] != null)
			{
				ct_BubbleScale.val = XmlHelper.ReadUInt(node.Attributes["val"]);
			}
			return ct_BubbleScale;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003812 File Offset: 0x00001A12
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003852 File Offset: 0x00001A52
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x0000385A File Offset: 0x00001A5A
		[DefaultValue(typeof(uint), "100")]
		[XmlAttribute]
		public uint val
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

		// Token: 0x04000053 RID: 83
		private uint valField;
	}
}
