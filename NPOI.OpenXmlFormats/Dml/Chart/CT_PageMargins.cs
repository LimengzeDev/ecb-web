using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200008D RID: 141
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_PageMargins
	{
		// Token: 0x06000542 RID: 1346 RVA: 0x0000C024 File Offset: 0x0000A224
		public static CT_PageMargins Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PageMargins ct_PageMargins = new CT_PageMargins();
			if (node.Attributes["l"] != null)
			{
				ct_PageMargins.l = XmlHelper.ReadDouble(node.Attributes["l"]);
			}
			if (node.Attributes["r"] != null)
			{
				ct_PageMargins.r = XmlHelper.ReadDouble(node.Attributes["r"]);
			}
			if (node.Attributes["t"] != null)
			{
				ct_PageMargins.t = XmlHelper.ReadDouble(node.Attributes["t"]);
			}
			if (node.Attributes["b"] != null)
			{
				ct_PageMargins.b = XmlHelper.ReadDouble(node.Attributes["b"]);
			}
			if (node.Attributes["header"] != null)
			{
				ct_PageMargins.header = XmlHelper.ReadDouble(node.Attributes["header"]);
			}
			if (node.Attributes["footer"] != null)
			{
				ct_PageMargins.footer = XmlHelper.ReadDouble(node.Attributes["footer"]);
			}
			return ct_PageMargins;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0000C14C File Offset: 0x0000A34C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "l", this.l);
			XmlHelper.WriteAttribute(sw, "r", this.r);
			XmlHelper.WriteAttribute(sw, "t", this.t);
			XmlHelper.WriteAttribute(sw, "b", this.b);
			XmlHelper.WriteAttribute(sw, "header", this.header);
			XmlHelper.WriteAttribute(sw, "footer", this.footer);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0000C1EC File Offset: 0x0000A3EC
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
		[XmlAttribute]
		public double l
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

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0000C1FD File Offset: 0x0000A3FD
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x0000C205 File Offset: 0x0000A405
		[XmlAttribute]
		public double r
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

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0000C20E File Offset: 0x0000A40E
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x0000C216 File Offset: 0x0000A416
		[XmlAttribute]
		public double t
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

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0000C21F File Offset: 0x0000A41F
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x0000C227 File Offset: 0x0000A427
		[XmlAttribute]
		public double b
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

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0000C230 File Offset: 0x0000A430
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x0000C238 File Offset: 0x0000A438
		[XmlAttribute]
		public double header
		{
			get
			{
				return this.headerField;
			}
			set
			{
				this.headerField = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0000C241 File Offset: 0x0000A441
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x0000C249 File Offset: 0x0000A449
		[XmlAttribute]
		public double footer
		{
			get
			{
				return this.footerField;
			}
			set
			{
				this.footerField = value;
			}
		}

		// Token: 0x04000333 RID: 819
		private double lField;

		// Token: 0x04000334 RID: 820
		private double rField;

		// Token: 0x04000335 RID: 821
		private double tField;

		// Token: 0x04000336 RID: 822
		private double bField;

		// Token: 0x04000337 RID: 823
		private double headerField;

		// Token: 0x04000338 RID: 824
		private double footerField;
	}
}
