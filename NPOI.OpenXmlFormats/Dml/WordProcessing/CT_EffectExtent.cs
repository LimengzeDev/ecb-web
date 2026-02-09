using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000184 RID: 388
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = true)]
	[Serializable]
	public class CT_EffectExtent
	{
		// Token: 0x06000F08 RID: 3848 RVA: 0x00021574 File Offset: 0x0001F774
		public static CT_EffectExtent Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_EffectExtent
			{
				l = XmlHelper.ReadLong(node.Attributes["l"]),
				t = XmlHelper.ReadLong(node.Attributes["t"]),
				r = XmlHelper.ReadLong(node.Attributes["r"]),
				b = XmlHelper.ReadLong(node.Attributes["b"])
			};
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x000215FC File Offset: 0x0001F7FC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<wp:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "l", (double)this.l, true);
			XmlHelper.WriteAttribute(sw, "t", (double)this.t, true);
			XmlHelper.WriteAttribute(sw, "r", (double)this.r, true);
			XmlHelper.WriteAttribute(sw, "b", (double)this.b, true);
			sw.Write(">");
			sw.Write(string.Format("</wp:{0}>", nodeName));
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x00021682 File Offset: 0x0001F882
		// (set) Token: 0x06000F0B RID: 3851 RVA: 0x0002168A File Offset: 0x0001F88A
		[XmlAttribute]
		public long l
		{
			get
			{
				return this.lField;
			}
			set
			{
				this.lField = value;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x00021693 File Offset: 0x0001F893
		// (set) Token: 0x06000F0D RID: 3853 RVA: 0x0002169B File Offset: 0x0001F89B
		[XmlAttribute]
		public long t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000F0E RID: 3854 RVA: 0x000216A4 File Offset: 0x0001F8A4
		// (set) Token: 0x06000F0F RID: 3855 RVA: 0x000216AC File Offset: 0x0001F8AC
		[XmlAttribute]
		public long r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000F10 RID: 3856 RVA: 0x000216B5 File Offset: 0x0001F8B5
		// (set) Token: 0x06000F11 RID: 3857 RVA: 0x000216BD File Offset: 0x0001F8BD
		[XmlAttribute]
		public long b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
			}
		}

		// Token: 0x04000842 RID: 2114
		private long lField;

		// Token: 0x04000843 RID: 2115
		private long tField;

		// Token: 0x04000844 RID: 2116
		private long rField;

		// Token: 0x04000845 RID: 2117
		private long bField;
	}
}
