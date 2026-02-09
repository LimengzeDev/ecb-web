using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200008B RID: 139
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_PageSetup
	{
		// Token: 0x0600052D RID: 1325 RVA: 0x0000BC8C File Offset: 0x00009E8C
		public CT_PageSetup()
		{
			this.paperSizeField = 1U;
			this.firstPageNumberField = 1U;
			this.orientationField = ST_PageSetupOrientation.@default;
			this.blackAndWhiteField = false;
			this.draftField = false;
			this.useFirstPageNumberField = false;
			this.horizontalDpiField = 600;
			this.verticalDpiField = 600;
			this.copiesField = 1U;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0000BCE8 File Offset: 0x00009EE8
		public static CT_PageSetup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PageSetup ct_PageSetup = new CT_PageSetup();
			if (node.Attributes["paperSize"] != null)
			{
				ct_PageSetup.paperSize = XmlHelper.ReadUInt(node.Attributes["paperSize"]);
			}
			if (node.Attributes["firstPageNumber"] != null)
			{
				ct_PageSetup.firstPageNumber = XmlHelper.ReadUInt(node.Attributes["firstPageNumber"]);
			}
			if (node.Attributes["orientation"] != null)
			{
				ct_PageSetup.orientation = (ST_PageSetupOrientation)Enum.Parse(typeof(ST_PageSetupOrientation), node.Attributes["orientation"].Value);
			}
			if (node.Attributes["blackAndWhite"] != null)
			{
				ct_PageSetup.blackAndWhite = XmlHelper.ReadBool(node.Attributes["blackAndWhite"]);
			}
			if (node.Attributes["draft"] != null)
			{
				ct_PageSetup.draft = XmlHelper.ReadBool(node.Attributes["draft"]);
			}
			if (node.Attributes["useFirstPageNumber"] != null)
			{
				ct_PageSetup.useFirstPageNumber = XmlHelper.ReadBool(node.Attributes["useFirstPageNumber"]);
			}
			if (node.Attributes["horizontalDpi"] != null)
			{
				ct_PageSetup.horizontalDpi = XmlHelper.ReadInt(node.Attributes["horizontalDpi"]);
			}
			if (node.Attributes["verticalDpi"] != null)
			{
				ct_PageSetup.verticalDpi = XmlHelper.ReadInt(node.Attributes["verticalDpi"]);
			}
			if (node.Attributes["copies"] != null)
			{
				ct_PageSetup.copies = XmlHelper.ReadUInt(node.Attributes["copies"]);
			}
			return ct_PageSetup;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0000BEAC File Offset: 0x0000A0AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "paperSize", this.paperSize);
			XmlHelper.WriteAttribute(sw, "firstPageNumber", this.firstPageNumber);
			XmlHelper.WriteAttribute(sw, "orientation", this.orientation.ToString());
			XmlHelper.WriteAttribute(sw, "blackAndWhite", this.blackAndWhite);
			XmlHelper.WriteAttribute(sw, "draft", this.draft);
			XmlHelper.WriteAttribute(sw, "useFirstPageNumber", this.useFirstPageNumber);
			XmlHelper.WriteAttribute(sw, "horizontalDpi", this.horizontalDpi);
			XmlHelper.WriteAttribute(sw, "verticalDpi", this.verticalDpi);
			XmlHelper.WriteAttribute(sw, "copies", this.copies);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000BF89 File Offset: 0x0000A189
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x0000BF91 File Offset: 0x0000A191
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint paperSize
		{
			get
			{
				return this.paperSizeField;
			}
			set
			{
				this.paperSizeField = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000BF9A File Offset: 0x0000A19A
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x0000BFA2 File Offset: 0x0000A1A2
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint firstPageNumber
		{
			get
			{
				return this.firstPageNumberField;
			}
			set
			{
				this.firstPageNumberField = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0000BFAB File Offset: 0x0000A1AB
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x0000BFB3 File Offset: 0x0000A1B3
		[DefaultValue(ST_PageSetupOrientation.@default)]
		[XmlAttribute]
		public ST_PageSetupOrientation orientation
		{
			get
			{
				return this.orientationField;
			}
			set
			{
				this.orientationField = value;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0000BFBC File Offset: 0x0000A1BC
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x0000BFC4 File Offset: 0x0000A1C4
		[DefaultValue(false)]
		[XmlAttribute]
		public bool blackAndWhite
		{
			get
			{
				return this.blackAndWhiteField;
			}
			set
			{
				this.blackAndWhiteField = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0000BFCD File Offset: 0x0000A1CD
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x0000BFD5 File Offset: 0x0000A1D5
		[DefaultValue(false)]
		[XmlAttribute]
		public bool draft
		{
			get
			{
				return this.draftField;
			}
			set
			{
				this.draftField = value;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0000BFDE File Offset: 0x0000A1DE
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x0000BFE6 File Offset: 0x0000A1E6
		[DefaultValue(false)]
		[XmlAttribute]
		public bool useFirstPageNumber
		{
			get
			{
				return this.useFirstPageNumberField;
			}
			set
			{
				this.useFirstPageNumberField = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0000BFEF File Offset: 0x0000A1EF
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x0000BFF7 File Offset: 0x0000A1F7
		[XmlAttribute]
		[DefaultValue(600)]
		public int horizontalDpi
		{
			get
			{
				return this.horizontalDpiField;
			}
			set
			{
				this.horizontalDpiField = value;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0000C000 File Offset: 0x0000A200
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x0000C008 File Offset: 0x0000A208
		[XmlAttribute]
		[DefaultValue(600)]
		public int verticalDpi
		{
			get
			{
				return this.verticalDpiField;
			}
			set
			{
				this.verticalDpiField = value;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0000C011 File Offset: 0x0000A211
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x0000C019 File Offset: 0x0000A219
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint copies
		{
			get
			{
				return this.copiesField;
			}
			set
			{
				this.copiesField = value;
			}
		}

		// Token: 0x04000326 RID: 806
		private uint paperSizeField;

		// Token: 0x04000327 RID: 807
		private uint firstPageNumberField;

		// Token: 0x04000328 RID: 808
		private ST_PageSetupOrientation orientationField;

		// Token: 0x04000329 RID: 809
		private bool blackAndWhiteField;

		// Token: 0x0400032A RID: 810
		private bool draftField;

		// Token: 0x0400032B RID: 811
		private bool useFirstPageNumberField;

		// Token: 0x0400032C RID: 812
		private int horizontalDpiField;

		// Token: 0x0400032D RID: 813
		private int verticalDpiField;

		// Token: 0x0400032E RID: 814
		private uint copiesField;
	}
}
