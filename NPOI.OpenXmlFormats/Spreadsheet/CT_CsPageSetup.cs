using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000528 RID: 1320
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CsPageSetup
	{
		// Token: 0x0600346C RID: 13420 RVA: 0x00083DE4 File Offset: 0x00081FE4
		public CT_CsPageSetup()
		{
			this.paperSizeField = 1U;
			this.firstPageNumberField = 1U;
			this.orientationField = ST_Orientation.@default;
			this.usePrinterDefaultsField = true;
			this.blackAndWhiteField = false;
			this.draftField = false;
			this.useFirstPageNumberField = false;
			this.horizontalDpiField = 600U;
			this.verticalDpiField = 600U;
			this.copiesField = 1U;
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x00083E48 File Offset: 0x00082048
		public static CT_CsPageSetup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CsPageSetup ct_CsPageSetup = new CT_CsPageSetup();
			if (node.Attributes["paperSize"] != null)
			{
				ct_CsPageSetup.paperSize = XmlHelper.ReadUInt(node.Attributes["paperSize"]);
			}
			if (node.Attributes["firstPageNumber"] != null)
			{
				ct_CsPageSetup.firstPageNumber = XmlHelper.ReadUInt(node.Attributes["firstPageNumber"]);
			}
			if (node.Attributes["orientation"] != null)
			{
				ct_CsPageSetup.orientation = (ST_Orientation)Enum.Parse(typeof(ST_Orientation), node.Attributes["orientation"].Value);
			}
			if (node.Attributes["usePrinterDefaults"] != null)
			{
				ct_CsPageSetup.usePrinterDefaults = XmlHelper.ReadBool(node.Attributes["usePrinterDefaults"]);
			}
			if (node.Attributes["blackAndWhite"] != null)
			{
				ct_CsPageSetup.blackAndWhite = XmlHelper.ReadBool(node.Attributes["blackAndWhite"]);
			}
			if (node.Attributes["draft"] != null)
			{
				ct_CsPageSetup.draft = XmlHelper.ReadBool(node.Attributes["draft"]);
			}
			if (node.Attributes["useFirstPageNumber"] != null)
			{
				ct_CsPageSetup.useFirstPageNumber = XmlHelper.ReadBool(node.Attributes["useFirstPageNumber"]);
			}
			if (node.Attributes["horizontalDpi"] != null)
			{
				ct_CsPageSetup.horizontalDpi = XmlHelper.ReadUInt(node.Attributes["horizontalDpi"]);
			}
			if (node.Attributes["verticalDpi"] != null)
			{
				ct_CsPageSetup.verticalDpi = XmlHelper.ReadUInt(node.Attributes["verticalDpi"]);
			}
			if (node.Attributes["copies"] != null)
			{
				ct_CsPageSetup.copies = XmlHelper.ReadUInt(node.Attributes["copies"]);
			}
			ct_CsPageSetup.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			return ct_CsPageSetup;
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x00084054 File Offset: 0x00082254
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.paperSize != 1U)
			{
				XmlHelper.WriteAttribute(sw, "paperSize", this.paperSize);
			}
			if (this.paperSize != 1U)
			{
				XmlHelper.WriteAttribute(sw, "firstPageNumber", this.firstPageNumber);
			}
			if (this.orientation != ST_Orientation.@default)
			{
				XmlHelper.WriteAttribute(sw, "orientation", this.orientation.ToString());
			}
			if (!this.usePrinterDefaults)
			{
				XmlHelper.WriteAttribute(sw, "usePrinterDefaults", this.usePrinterDefaults);
			}
			if (this.blackAndWhite)
			{
				XmlHelper.WriteAttribute(sw, "blackAndWhite", this.blackAndWhite);
			}
			if (this.draft)
			{
				XmlHelper.WriteAttribute(sw, "draft", this.draft);
			}
			if (this.useFirstPageNumber)
			{
				XmlHelper.WriteAttribute(sw, "useFirstPageNumber", this.useFirstPageNumber);
			}
			if (this.horizontalDpi != 600U)
			{
				XmlHelper.WriteAttribute(sw, "horizontalDpi", this.horizontalDpi);
			}
			if (this.verticalDpi != 600U)
			{
				XmlHelper.WriteAttribute(sw, "verticalDpi", this.verticalDpi);
			}
			if (this.copies != 1U)
			{
				XmlHelper.WriteAttribute(sw, "copies", this.copies);
			}
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x0600346F RID: 13423 RVA: 0x000841B1 File Offset: 0x000823B1
		// (set) Token: 0x06003470 RID: 13424 RVA: 0x000841B9 File Offset: 0x000823B9
		[DefaultValue(typeof(uint), "1")]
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

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x06003471 RID: 13425 RVA: 0x000841C2 File Offset: 0x000823C2
		// (set) Token: 0x06003472 RID: 13426 RVA: 0x000841CA File Offset: 0x000823CA
		[DefaultValue(typeof(uint), "1")]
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

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x06003473 RID: 13427 RVA: 0x000841D3 File Offset: 0x000823D3
		// (set) Token: 0x06003474 RID: 13428 RVA: 0x000841DB File Offset: 0x000823DB
		[DefaultValue(ST_Orientation.@default)]
		public ST_Orientation orientation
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

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x06003475 RID: 13429 RVA: 0x000841E4 File Offset: 0x000823E4
		// (set) Token: 0x06003476 RID: 13430 RVA: 0x000841EC File Offset: 0x000823EC
		[DefaultValue(true)]
		public bool usePrinterDefaults
		{
			get
			{
				return this.usePrinterDefaultsField;
			}
			set
			{
				this.usePrinterDefaultsField = value;
			}
		}

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x06003477 RID: 13431 RVA: 0x000841F5 File Offset: 0x000823F5
		// (set) Token: 0x06003478 RID: 13432 RVA: 0x000841FD File Offset: 0x000823FD
		[DefaultValue(false)]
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

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x06003479 RID: 13433 RVA: 0x00084206 File Offset: 0x00082406
		// (set) Token: 0x0600347A RID: 13434 RVA: 0x0008420E File Offset: 0x0008240E
		[DefaultValue(false)]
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

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x0600347B RID: 13435 RVA: 0x00084217 File Offset: 0x00082417
		// (set) Token: 0x0600347C RID: 13436 RVA: 0x0008421F File Offset: 0x0008241F
		[DefaultValue(false)]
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

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x0600347D RID: 13437 RVA: 0x00084228 File Offset: 0x00082428
		// (set) Token: 0x0600347E RID: 13438 RVA: 0x00084230 File Offset: 0x00082430
		[DefaultValue(typeof(uint), "600")]
		public uint horizontalDpi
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

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x0600347F RID: 13439 RVA: 0x00084239 File Offset: 0x00082439
		// (set) Token: 0x06003480 RID: 13440 RVA: 0x00084241 File Offset: 0x00082441
		[DefaultValue(typeof(uint), "600")]
		public uint verticalDpi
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

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x06003481 RID: 13441 RVA: 0x0008424A File Offset: 0x0008244A
		// (set) Token: 0x06003482 RID: 13442 RVA: 0x00084252 File Offset: 0x00082452
		[DefaultValue(typeof(uint), "1")]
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

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x06003483 RID: 13443 RVA: 0x0008425B File Offset: 0x0008245B
		// (set) Token: 0x06003484 RID: 13444 RVA: 0x00084263 File Offset: 0x00082463
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x04002163 RID: 8547
		private uint paperSizeField;

		// Token: 0x04002164 RID: 8548
		private uint firstPageNumberField;

		// Token: 0x04002165 RID: 8549
		private ST_Orientation orientationField;

		// Token: 0x04002166 RID: 8550
		private bool usePrinterDefaultsField;

		// Token: 0x04002167 RID: 8551
		private bool blackAndWhiteField;

		// Token: 0x04002168 RID: 8552
		private bool draftField;

		// Token: 0x04002169 RID: 8553
		private bool useFirstPageNumberField;

		// Token: 0x0400216A RID: 8554
		private uint horizontalDpiField;

		// Token: 0x0400216B RID: 8555
		private uint verticalDpiField;

		// Token: 0x0400216C RID: 8556
		private uint copiesField;

		// Token: 0x0400216D RID: 8557
		private string idField;
	}
}
