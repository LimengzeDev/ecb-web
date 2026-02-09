using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004FA RID: 1274
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PageMargins
	{
		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x0600328C RID: 12940 RVA: 0x0007F107 File Offset: 0x0007D307
		// (set) Token: 0x0600328D RID: 12941 RVA: 0x0007F10F File Offset: 0x0007D30F
		[XmlAttribute]
		public double left
		{
			get
			{
				return this.leftField;
			}
			set
			{
				this.leftField = value;
			}
		}

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x0600328E RID: 12942 RVA: 0x0007F118 File Offset: 0x0007D318
		// (set) Token: 0x0600328F RID: 12943 RVA: 0x0007F120 File Offset: 0x0007D320
		[XmlAttribute]
		public double right
		{
			get
			{
				return this.rightField;
			}
			set
			{
				this.rightField = value;
			}
		}

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06003290 RID: 12944 RVA: 0x0007F129 File Offset: 0x0007D329
		// (set) Token: 0x06003291 RID: 12945 RVA: 0x0007F131 File Offset: 0x0007D331
		[XmlAttribute]
		public double top
		{
			get
			{
				return this.topField;
			}
			set
			{
				this.topField = value;
			}
		}

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06003292 RID: 12946 RVA: 0x0007F13A File Offset: 0x0007D33A
		// (set) Token: 0x06003293 RID: 12947 RVA: 0x0007F142 File Offset: 0x0007D342
		[XmlAttribute]
		public double bottom
		{
			get
			{
				return this.bottomField;
			}
			set
			{
				this.bottomField = value;
			}
		}

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06003294 RID: 12948 RVA: 0x0007F14B File Offset: 0x0007D34B
		// (set) Token: 0x06003295 RID: 12949 RVA: 0x0007F153 File Offset: 0x0007D353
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

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06003296 RID: 12950 RVA: 0x0007F15C File Offset: 0x0007D35C
		// (set) Token: 0x06003297 RID: 12951 RVA: 0x0007F164 File Offset: 0x0007D364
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

		// Token: 0x06003298 RID: 12952 RVA: 0x0007F170 File Offset: 0x0007D370
		public static CT_PageMargins Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PageMargins
			{
				left = XmlHelper.ReadDouble(node.Attributes["left"]),
				right = XmlHelper.ReadDouble(node.Attributes["right"]),
				top = XmlHelper.ReadDouble(node.Attributes["top"]),
				bottom = XmlHelper.ReadDouble(node.Attributes["bottom"]),
				header = XmlHelper.ReadDouble(node.Attributes["header"]),
				footer = XmlHelper.ReadDouble(node.Attributes["footer"])
			};
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x0007F22C File Offset: 0x0007D42C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "left", this.left, true);
			XmlHelper.WriteAttribute(sw, "right", this.right, true);
			XmlHelper.WriteAttribute(sw, "top", this.top, true);
			XmlHelper.WriteAttribute(sw, "bottom", this.bottom, true);
			XmlHelper.WriteAttribute(sw, "header", this.header, true);
			XmlHelper.WriteAttribute(sw, "footer", this.footer, true);
			sw.Write("/>");
		}

		// Token: 0x04002035 RID: 8245
		private double leftField;

		// Token: 0x04002036 RID: 8246
		private double rightField;

		// Token: 0x04002037 RID: 8247
		private double topField;

		// Token: 0x04002038 RID: 8248
		private double bottomField;

		// Token: 0x04002039 RID: 8249
		private double headerField;

		// Token: 0x0400203A RID: 8250
		private double footerField;
	}
}
