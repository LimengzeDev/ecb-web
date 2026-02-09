using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000163 RID: 355
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_LineEndProperties
	{
		// Token: 0x06000E15 RID: 3605 RVA: 0x0001F1F4 File Offset: 0x0001D3F4
		public static CT_LineEndProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LineEndProperties ct_LineEndProperties = new CT_LineEndProperties();
			if (node.Attributes["type"] != null)
			{
				ct_LineEndProperties.type = (ST_LineEndType)Enum.Parse(typeof(ST_LineEndType), node.Attributes["type"].Value);
			}
			if (node.Attributes["w"] != null)
			{
				ct_LineEndProperties.w = (ST_LineEndWidth)Enum.Parse(typeof(ST_LineEndWidth), node.Attributes["w"].Value);
			}
			if (node.Attributes["len"] != null)
			{
				ct_LineEndProperties.len = (ST_LineEndLength)Enum.Parse(typeof(ST_LineEndLength), node.Attributes["len"].Value);
			}
			return ct_LineEndProperties;
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0001F2D0 File Offset: 0x0001D4D0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			if (this.type != ST_LineEndType.none)
			{
				XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			}
			if (this.w != ST_LineEndWidth.sm)
			{
				XmlHelper.WriteAttribute(sw, "w", this.w.ToString());
			}
			if (this.len != ST_LineEndLength.sm)
			{
				XmlHelper.WriteAttribute(sw, "len", this.len.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0001F362 File Offset: 0x0001D562
		// (set) Token: 0x06000E18 RID: 3608 RVA: 0x0001F36A File Offset: 0x0001D56A
		[XmlAttribute]
		public ST_LineEndType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0001F373 File Offset: 0x0001D573
		// (set) Token: 0x06000E1A RID: 3610 RVA: 0x0001F37B File Offset: 0x0001D57B
		[XmlAttribute]
		public ST_LineEndWidth w
		{
			get
			{
				return this.wField;
			}
			set
			{
				this.wField = value;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x0001F384 File Offset: 0x0001D584
		// (set) Token: 0x06000E1C RID: 3612 RVA: 0x0001F38C File Offset: 0x0001D58C
		[XmlAttribute]
		public ST_LineEndLength len
		{
			get
			{
				return this.lenField;
			}
			set
			{
				this.lenField = value;
			}
		}

		// Token: 0x0400073E RID: 1854
		private ST_LineEndType typeField;

		// Token: 0x0400073F RID: 1855
		private ST_LineEndWidth wField;

		// Token: 0x04000740 RID: 1856
		private ST_LineEndLength lenField;
	}
}
