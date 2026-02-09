using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000527 RID: 1319
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CustomChartsheetView
	{
		// Token: 0x0600345B RID: 13403 RVA: 0x00083AE5 File Offset: 0x00081CE5
		public CT_CustomChartsheetView()
		{
			this.scaleField = 100U;
			this.stateField = ST_SheetState.visible;
			this.zoomToFitField = false;
		}

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x0600345C RID: 13404 RVA: 0x00083B03 File Offset: 0x00081D03
		// (set) Token: 0x0600345D RID: 13405 RVA: 0x00083B0B File Offset: 0x00081D0B
		public CT_PageMargins pageMargins
		{
			get
			{
				return this.pageMarginsField;
			}
			set
			{
				this.pageMarginsField = value;
			}
		}

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x0600345E RID: 13406 RVA: 0x00083B14 File Offset: 0x00081D14
		// (set) Token: 0x0600345F RID: 13407 RVA: 0x00083B1C File Offset: 0x00081D1C
		public CT_CsPageSetup pageSetup
		{
			get
			{
				return this.pageSetupField;
			}
			set
			{
				this.pageSetupField = value;
			}
		}

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x06003460 RID: 13408 RVA: 0x00083B25 File Offset: 0x00081D25
		// (set) Token: 0x06003461 RID: 13409 RVA: 0x00083B2D File Offset: 0x00081D2D
		public CT_HeaderFooter headerFooter
		{
			get
			{
				return this.headerFooterField;
			}
			set
			{
				this.headerFooterField = value;
			}
		}

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x06003462 RID: 13410 RVA: 0x00083B36 File Offset: 0x00081D36
		// (set) Token: 0x06003463 RID: 13411 RVA: 0x00083B3E File Offset: 0x00081D3E
		public string guid
		{
			get
			{
				return this.guidField;
			}
			set
			{
				this.guidField = value;
			}
		}

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x06003464 RID: 13412 RVA: 0x00083B47 File Offset: 0x00081D47
		// (set) Token: 0x06003465 RID: 13413 RVA: 0x00083B4F File Offset: 0x00081D4F
		[DefaultValue(typeof(uint), "100")]
		public uint scale
		{
			get
			{
				return this.scaleField;
			}
			set
			{
				this.scaleField = value;
			}
		}

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x06003466 RID: 13414 RVA: 0x00083B58 File Offset: 0x00081D58
		// (set) Token: 0x06003467 RID: 13415 RVA: 0x00083B60 File Offset: 0x00081D60
		[DefaultValue(ST_SheetState.visible)]
		public ST_SheetState state
		{
			get
			{
				return this.stateField;
			}
			set
			{
				this.stateField = value;
			}
		}

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x06003468 RID: 13416 RVA: 0x00083B69 File Offset: 0x00081D69
		// (set) Token: 0x06003469 RID: 13417 RVA: 0x00083B71 File Offset: 0x00081D71
		[DefaultValue(false)]
		public bool zoomToFit
		{
			get
			{
				return this.zoomToFitField;
			}
			set
			{
				this.zoomToFitField = value;
			}
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x00083B7C File Offset: 0x00081D7C
		public static CT_CustomChartsheetView Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomChartsheetView ct_CustomChartsheetView = new CT_CustomChartsheetView();
			ct_CustomChartsheetView.guid = XmlHelper.ReadString(node.Attributes["guid"]);
			if (node.Attributes["scale"] != null)
			{
				ct_CustomChartsheetView.scale = XmlHelper.ReadUInt(node.Attributes["scale"]);
			}
			if (node.Attributes["state"] != null)
			{
				ct_CustomChartsheetView.state = (ST_SheetState)Enum.Parse(typeof(ST_SheetState), node.Attributes["state"].Value);
			}
			if (node.Attributes["zoomToFit"] != null)
			{
				ct_CustomChartsheetView.zoomToFit = XmlHelper.ReadBool(node.Attributes["zoomToFit"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pageMargins")
				{
					ct_CustomChartsheetView.pageMargins = CT_PageMargins.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageSetup")
				{
					ct_CustomChartsheetView.pageSetup = CT_CsPageSetup.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "headerFooter")
				{
					ct_CustomChartsheetView.headerFooter = CT_HeaderFooter.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CustomChartsheetView;
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x00083CF4 File Offset: 0x00081EF4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "guid", this.guid);
			if (this.scale != 100U)
			{
				XmlHelper.WriteAttribute(sw, "scale", this.scale);
			}
			if (this.state != ST_SheetState.visible)
			{
				XmlHelper.WriteAttribute(sw, "state", this.state.ToString());
			}
			if (this.zoomToFit)
			{
				XmlHelper.WriteAttribute(sw, "zoomToFit", this.zoomToFit);
			}
			sw.Write(">");
			if (this.pageMargins != null)
			{
				this.pageMargins.Write(sw, "pageMargins");
			}
			if (this.pageSetup != null)
			{
				this.pageSetup.Write(sw, "pageSetup");
			}
			if (this.headerFooter != null)
			{
				this.headerFooter.Write(sw, "headerFooter");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0400215C RID: 8540
		private CT_PageMargins pageMarginsField;

		// Token: 0x0400215D RID: 8541
		private CT_CsPageSetup pageSetupField;

		// Token: 0x0400215E RID: 8542
		private CT_HeaderFooter headerFooterField;

		// Token: 0x0400215F RID: 8543
		private string guidField;

		// Token: 0x04002160 RID: 8544
		private uint scaleField;

		// Token: 0x04002161 RID: 8545
		private ST_SheetState stateField;

		// Token: 0x04002162 RID: 8546
		private bool zoomToFitField;
	}
}
