using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000186 RID: 390
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = true)]
	[Serializable]
	public class CT_PosH
	{
		// Token: 0x06000F52 RID: 3922 RVA: 0x00021D40 File Offset: 0x0001FF40
		public static CT_PosH Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PosH ct_PosH = new CT_PosH();
			ct_PosH.posOffset = XmlHelper.ReadInt(node.Attributes["wp:posOffset"]);
			if (node.Attributes["wp:align"] != null)
			{
				ct_PosH.align = (ST_AlignH)Enum.Parse(typeof(ST_AlignH), node.Attributes["wp:align"].Value);
			}
			if (node.Attributes["wp:relativeFrom"] != null)
			{
				ct_PosH.relativeFrom = (ST_RelFromH)Enum.Parse(typeof(ST_RelFromH), node.Attributes["wp:relativeFrom"].Value);
			}
			return ct_PosH;
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00021DF8 File Offset: 0x0001FFF8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<wp:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "wp:posOffset", this.posOffset);
			XmlHelper.WriteAttribute(sw, "wp:align", this.align.ToString());
			XmlHelper.WriteAttribute(sw, "wp:relativeFrom", this.relativeFrom.ToString());
			sw.Write(">");
			sw.Write(string.Format("</wp:{0}>", nodeName));
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x00021E79 File Offset: 0x00020079
		// (set) Token: 0x06000F55 RID: 3925 RVA: 0x00021E81 File Offset: 0x00020081
		public int posOffset
		{
			get
			{
				return this.posOffsetField;
			}
			set
			{
				this.posOffsetField = value;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x00021E8A File Offset: 0x0002008A
		// (set) Token: 0x06000F57 RID: 3927 RVA: 0x00021E92 File Offset: 0x00020092
		public ST_AlignH align
		{
			get
			{
				return this.alignField;
			}
			set
			{
				this.alignField = value;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x00021E9B File Offset: 0x0002009B
		// (set) Token: 0x06000F59 RID: 3929 RVA: 0x00021EA3 File Offset: 0x000200A3
		[XmlAttribute]
		public ST_RelFromH relativeFrom
		{
			get
			{
				return this.relativeFromField;
			}
			set
			{
				this.relativeFromField = value;
			}
		}

		// Token: 0x04000864 RID: 2148
		private ST_RelFromH relativeFromField;

		// Token: 0x04000865 RID: 2149
		private int posOffsetField;

		// Token: 0x04000866 RID: 2150
		private ST_AlignH alignField;
	}
}
