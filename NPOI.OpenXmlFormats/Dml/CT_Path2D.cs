using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000406 RID: 1030
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Path2D
	{
		// Token: 0x060027BF RID: 10175 RVA: 0x0006B3C8 File Offset: 0x000695C8
		public static CT_Path2D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Path2D ct_Path2D = new CT_Path2D();
			ct_Path2D.w = XmlHelper.ReadLong(node.Attributes["w"]);
			ct_Path2D.h = XmlHelper.ReadLong(node.Attributes["h"]);
			if (node.Attributes["fill"] != null)
			{
				ct_Path2D.fill = (ST_PathFillMode)Enum.Parse(typeof(ST_PathFillMode), node.Attributes["fill"].Value);
			}
			ct_Path2D.stroke = XmlHelper.ReadBool(node.Attributes["stroke"]);
			ct_Path2D.extrusionOk = XmlHelper.ReadBool(node.Attributes["extrusionOk"]);
			return ct_Path2D;
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x0006B490 File Offset: 0x00069690
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w", (double)this.w);
			XmlHelper.WriteAttribute(sw, "h", (double)this.h);
			XmlHelper.WriteAttribute(sw, "fill", this.fill.ToString());
			XmlHelper.WriteAttribute(sw, "stroke", this.stroke);
			XmlHelper.WriteAttribute(sw, "extrusionOk", this.extrusionOk);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x0006B52B File Offset: 0x0006972B
		public CT_Path2D()
		{
			this.wField = 0L;
			this.hField = 0L;
			this.fillField = ST_PathFillMode.norm;
			this.strokeField = true;
			this.extrusionOkField = true;
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x060027C2 RID: 10178 RVA: 0x0006B558 File Offset: 0x00069758
		// (set) Token: 0x060027C3 RID: 10179 RVA: 0x0006B560 File Offset: 0x00069760
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long w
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

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x060027C4 RID: 10180 RVA: 0x0006B569 File Offset: 0x00069769
		// (set) Token: 0x060027C5 RID: 10181 RVA: 0x0006B571 File Offset: 0x00069771
		[DefaultValue(typeof(long), "0")]
		[XmlAttribute]
		public long h
		{
			get
			{
				return this.hField;
			}
			set
			{
				this.hField = value;
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x0006B57A File Offset: 0x0006977A
		// (set) Token: 0x060027C7 RID: 10183 RVA: 0x0006B582 File Offset: 0x00069782
		[XmlAttribute]
		[DefaultValue(ST_PathFillMode.norm)]
		public ST_PathFillMode fill
		{
			get
			{
				return this.fillField;
			}
			set
			{
				this.fillField = value;
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x060027C8 RID: 10184 RVA: 0x0006B58B File Offset: 0x0006978B
		// (set) Token: 0x060027C9 RID: 10185 RVA: 0x0006B593 File Offset: 0x00069793
		[DefaultValue(true)]
		[XmlAttribute]
		public bool stroke
		{
			get
			{
				return this.strokeField;
			}
			set
			{
				this.strokeField = value;
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x060027CA RID: 10186 RVA: 0x0006B59C File Offset: 0x0006979C
		// (set) Token: 0x060027CB RID: 10187 RVA: 0x0006B5A4 File Offset: 0x000697A4
		[XmlAttribute]
		[DefaultValue(true)]
		public bool extrusionOk
		{
			get
			{
				return this.extrusionOkField;
			}
			set
			{
				this.extrusionOkField = value;
			}
		}

		// Token: 0x04001A3C RID: 6716
		private long wField;

		// Token: 0x04001A3D RID: 6717
		private long hField;

		// Token: 0x04001A3E RID: 6718
		private ST_PathFillMode fillField;

		// Token: 0x04001A3F RID: 6719
		private bool strokeField;

		// Token: 0x04001A40 RID: 6720
		private bool extrusionOkField;
	}
}
