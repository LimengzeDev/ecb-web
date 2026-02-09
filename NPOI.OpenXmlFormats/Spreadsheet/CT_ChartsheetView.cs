using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000525 RID: 1317
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ChartsheetView
	{
		// Token: 0x06003445 RID: 13381 RVA: 0x00083722 File Offset: 0x00081922
		public CT_ChartsheetView()
		{
			this.tabSelectedField = false;
			this.zoomScaleField = 100U;
			this.zoomToFitField = false;
		}

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x06003446 RID: 13382 RVA: 0x00083740 File Offset: 0x00081940
		// (set) Token: 0x06003447 RID: 13383 RVA: 0x00083748 File Offset: 0x00081948
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x06003448 RID: 13384 RVA: 0x00083751 File Offset: 0x00081951
		// (set) Token: 0x06003449 RID: 13385 RVA: 0x00083759 File Offset: 0x00081959
		[DefaultValue(false)]
		public bool tabSelected
		{
			get
			{
				return this.tabSelectedField;
			}
			set
			{
				this.tabSelectedField = value;
			}
		}

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x0600344A RID: 13386 RVA: 0x00083762 File Offset: 0x00081962
		// (set) Token: 0x0600344B RID: 13387 RVA: 0x0008376A File Offset: 0x0008196A
		[DefaultValue(typeof(uint), "100")]
		public uint zoomScale
		{
			get
			{
				return this.zoomScaleField;
			}
			set
			{
				this.zoomScaleField = value;
			}
		}

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x0600344C RID: 13388 RVA: 0x00083773 File Offset: 0x00081973
		// (set) Token: 0x0600344D RID: 13389 RVA: 0x0008377B File Offset: 0x0008197B
		public uint workbookViewId
		{
			get
			{
				return this.workbookViewIdField;
			}
			set
			{
				this.workbookViewIdField = value;
			}
		}

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x0600344E RID: 13390 RVA: 0x00083784 File Offset: 0x00081984
		// (set) Token: 0x0600344F RID: 13391 RVA: 0x0008378C File Offset: 0x0008198C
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

		// Token: 0x06003450 RID: 13392 RVA: 0x00083798 File Offset: 0x00081998
		public static CT_ChartsheetView Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ChartsheetView ct_ChartsheetView = new CT_ChartsheetView();
			if (node.Attributes["tabSelected"] != null)
			{
				ct_ChartsheetView.tabSelected = XmlHelper.ReadBool(node.Attributes["tabSelected"]);
			}
			if (node.Attributes["zoomScale"] != null)
			{
				ct_ChartsheetView.zoomScale = XmlHelper.ReadUInt(node.Attributes["zoomScale"]);
			}
			if (node.Attributes["workbookViewId"] != null)
			{
				ct_ChartsheetView.workbookViewId = XmlHelper.ReadUInt(node.Attributes["workbookViewId"]);
			}
			if (node.Attributes["zoomToFit"] != null)
			{
				ct_ChartsheetView.zoomToFit = XmlHelper.ReadBool(node.Attributes["zoomToFit"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_ChartsheetView.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ChartsheetView;
		}

		// Token: 0x06003451 RID: 13393 RVA: 0x000838CC File Offset: 0x00081ACC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.tabSelected)
			{
				XmlHelper.WriteAttribute(sw, "tabSelected", this.tabSelected);
			}
			if (this.zoomScale != 100U)
			{
				XmlHelper.WriteAttribute(sw, "zoomScale", this.zoomScale);
			}
			XmlHelper.WriteAttribute(sw, "workbookViewId", this.workbookViewId);
			if (this.zoomToFit)
			{
				XmlHelper.WriteAttribute(sw, "zoomToFit", this.zoomToFit);
			}
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002154 RID: 8532
		private CT_ExtensionList extLstField;

		// Token: 0x04002155 RID: 8533
		private bool tabSelectedField;

		// Token: 0x04002156 RID: 8534
		private uint zoomScaleField;

		// Token: 0x04002157 RID: 8535
		private uint workbookViewIdField;

		// Token: 0x04002158 RID: 8536
		private bool zoomToFitField;
	}
}
