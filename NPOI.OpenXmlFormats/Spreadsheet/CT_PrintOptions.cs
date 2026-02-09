using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004FB RID: 1275
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_PrintOptions
	{
		// Token: 0x0600329B RID: 12955 RVA: 0x0007F2CC File Offset: 0x0007D4CC
		public static CT_PrintOptions Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PrintOptions
			{
				horizontalCentered = XmlHelper.ReadBool(node.Attributes["horizontalCentered"]),
				verticalCentered = XmlHelper.ReadBool(node.Attributes["verticalCentered"]),
				headings = XmlHelper.ReadBool(node.Attributes["headings"]),
				gridLines = XmlHelper.ReadBool(node.Attributes["gridLines"]),
				gridLinesSet = XmlHelper.ReadBool(node.Attributes["gridLinesSet"])
			};
		}

		// Token: 0x0600329C RID: 12956 RVA: 0x0007F36C File Offset: 0x0007D56C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "horizontalCentered", this.horizontalCentered);
			XmlHelper.WriteAttribute(sw, "verticalCentered", this.verticalCentered);
			XmlHelper.WriteAttribute(sw, "headings", this.headings);
			XmlHelper.WriteAttribute(sw, "gridLines", this.gridLines);
			XmlHelper.WriteAttribute(sw, "gridLinesSet", this.gridLinesSet);
			sw.Write("/>");
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x0007F3EA File Offset: 0x0007D5EA
		public CT_PrintOptions()
		{
			this.horizontalCenteredField = false;
			this.verticalCenteredField = false;
			this.headingsField = false;
			this.gridLinesField = false;
			this.gridLinesSetField = true;
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x0600329E RID: 12958 RVA: 0x0007F415 File Offset: 0x0007D615
		// (set) Token: 0x0600329F RID: 12959 RVA: 0x0007F41D File Offset: 0x0007D61D
		[XmlAttribute]
		[DefaultValue(false)]
		public bool horizontalCentered
		{
			get
			{
				return this.horizontalCenteredField;
			}
			set
			{
				this.horizontalCenteredField = value;
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x060032A0 RID: 12960 RVA: 0x0007F426 File Offset: 0x0007D626
		// (set) Token: 0x060032A1 RID: 12961 RVA: 0x0007F42E File Offset: 0x0007D62E
		[DefaultValue(false)]
		[XmlAttribute]
		public bool verticalCentered
		{
			get
			{
				return this.verticalCenteredField;
			}
			set
			{
				this.verticalCenteredField = value;
			}
		}

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x060032A2 RID: 12962 RVA: 0x0007F437 File Offset: 0x0007D637
		// (set) Token: 0x060032A3 RID: 12963 RVA: 0x0007F43F File Offset: 0x0007D63F
		[DefaultValue(false)]
		[XmlAttribute]
		public bool headings
		{
			get
			{
				return this.headingsField;
			}
			set
			{
				this.headingsField = value;
			}
		}

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x060032A4 RID: 12964 RVA: 0x0007F448 File Offset: 0x0007D648
		// (set) Token: 0x060032A5 RID: 12965 RVA: 0x0007F450 File Offset: 0x0007D650
		[XmlAttribute]
		[DefaultValue(false)]
		public bool gridLines
		{
			get
			{
				return this.gridLinesField;
			}
			set
			{
				this.gridLinesField = value;
			}
		}

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x060032A6 RID: 12966 RVA: 0x0007F459 File Offset: 0x0007D659
		// (set) Token: 0x060032A7 RID: 12967 RVA: 0x0007F461 File Offset: 0x0007D661
		[XmlAttribute]
		[DefaultValue(true)]
		public bool gridLinesSet
		{
			get
			{
				return this.gridLinesSetField;
			}
			set
			{
				this.gridLinesSetField = value;
			}
		}

		// Token: 0x0400203B RID: 8251
		private bool horizontalCenteredField;

		// Token: 0x0400203C RID: 8252
		private bool verticalCenteredField;

		// Token: 0x0400203D RID: 8253
		private bool headingsField;

		// Token: 0x0400203E RID: 8254
		private bool gridLinesField;

		// Token: 0x0400203F RID: 8255
		private bool gridLinesSetField;
	}
}
