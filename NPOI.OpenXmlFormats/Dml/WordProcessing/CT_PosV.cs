using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000189 RID: 393
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = true)]
	[Serializable]
	public class CT_PosV
	{
		// Token: 0x06000F5B RID: 3931 RVA: 0x00021EB4 File Offset: 0x000200B4
		public static CT_PosV Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PosV ct_PosV = new CT_PosV();
			ct_PosV.posOffset = XmlHelper.ReadInt(node.Attributes["wp:posOffset"]);
			if (node.Attributes["wp:align"] != null)
			{
				ct_PosV.align = (ST_AlignV)Enum.Parse(typeof(ST_AlignV), node.Attributes["wp:align"].Value);
			}
			if (node.Attributes["wp:relativeFrom"] != null)
			{
				ct_PosV.relativeFrom = (ST_RelFromV)Enum.Parse(typeof(ST_RelFromV), node.Attributes["wp:relativeFrom"].Value);
			}
			return ct_PosV;
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00021F6C File Offset: 0x0002016C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<wp:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "wp:posOffset", this.posOffset);
			XmlHelper.WriteAttribute(sw, "wp:align", this.align.ToString());
			XmlHelper.WriteAttribute(sw, "wp:relativeFrom", this.relativeFrom.ToString());
			sw.Write(">");
			sw.Write(string.Format("</wp:{0}>", nodeName));
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x00021FED File Offset: 0x000201ED
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x00021FF5 File Offset: 0x000201F5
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

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x00021FFE File Offset: 0x000201FE
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x00022006 File Offset: 0x00020206
		public ST_AlignV align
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

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x0002200F File Offset: 0x0002020F
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x00022017 File Offset: 0x00020217
		[XmlAttribute]
		public ST_RelFromV relativeFrom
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

		// Token: 0x04000876 RID: 2166
		private ST_RelFromV relativeFromField;

		// Token: 0x04000877 RID: 2167
		private int posOffsetField;

		// Token: 0x04000878 RID: 2168
		private ST_AlignV alignField;
	}
}
