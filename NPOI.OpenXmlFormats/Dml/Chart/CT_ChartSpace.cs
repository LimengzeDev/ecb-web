using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000088 RID: 136
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot("chartSpace", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = false)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ChartSpace
	{
		// Token: 0x06000503 RID: 1283 RVA: 0x0000B5CC File Offset: 0x000097CC
		public static CT_ChartSpace Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ChartSpace ct_ChartSpace = new CT_ChartSpace();
			ct_ChartSpace.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "date1904")
				{
					ct_ChartSpace.date1904 = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lang")
				{
					ct_ChartSpace.lang = CT_TextLanguageID.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "roundedCorners")
				{
					ct_ChartSpace.roundedCorners = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "style")
				{
					ct_ChartSpace.style = CT_Style.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "clrMapOvr")
				{
					ct_ChartSpace.clrMapOvr = CT_ColorMapping.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pivotSource")
				{
					ct_ChartSpace.pivotSource = CT_PivotSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "protection")
				{
					ct_ChartSpace.protection = CT_Protection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "chart")
				{
					ct_ChartSpace.chart = CT_Chart.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_ChartSpace.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_ChartSpace.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "externalData")
				{
					ct_ChartSpace.externalData = CT_ExternalData.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printSettings")
				{
					ct_ChartSpace.printSettings = CT_PrintSettings.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "userShapes")
				{
					ct_ChartSpace.userShapes = CT_RelId.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ChartSpace.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ChartSpace;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0000B838 File Offset: 0x00009A38
		internal void Write(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				streamWriter.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
				streamWriter.Write("<c:chartSpace");
				streamWriter.Write(" xmlns:c=\"http://schemas.openxmlformats.org/drawingml/2006/chart\" xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\"");
				streamWriter.Write(" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"");
				streamWriter.Write(">");
				if (this.date1904 != null)
				{
					this.date1904.Write(streamWriter, "date1904");
				}
				if (this.lang != null)
				{
					this.lang.Write(streamWriter, "lang");
				}
				if (this.roundedCorners != null)
				{
					this.roundedCorners.Write(streamWriter, "roundedCorners");
				}
				if (this.style != null)
				{
					this.style.Write(streamWriter, "style");
				}
				if (this.clrMapOvr != null)
				{
					this.clrMapOvr.Write(streamWriter, "clrMapOvr");
				}
				if (this.pivotSource != null)
				{
					this.pivotSource.Write(streamWriter, "pivotSource");
				}
				if (this.protection != null)
				{
					this.protection.Write(streamWriter, "protection");
				}
				if (this.chart != null)
				{
					this.chart.Write(streamWriter, "chart");
				}
				if (this.spPr != null)
				{
					this.spPr.Write(streamWriter, "spPr");
				}
				if (this.txPr != null)
				{
					this.txPr.Write(streamWriter, "txPr");
				}
				if (this.externalData != null)
				{
					this.externalData.Write(streamWriter, "externalData");
				}
				if (this.printSettings != null)
				{
					this.printSettings.Write(streamWriter, "printSettings");
				}
				if (this.userShapes != null)
				{
					this.userShapes.Write(streamWriter, "userShapes");
				}
				if (this.extLst != null)
				{
					foreach (CT_Extension ct_Extension in this.extLst)
					{
						ct_Extension.Write(streamWriter, "extLst");
					}
				}
				streamWriter.Write("</c:chartSpace>");
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0000BA58 File Offset: 0x00009C58
		public CT_Chart AddNewChart()
		{
			this.chartField = new CT_Chart();
			return this.chartField;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0000BA6B File Offset: 0x00009C6B
		public CT_PrintSettings AddNewPrintSettings()
		{
			this.printSettingsField = new CT_PrintSettings();
			return this.printSettingsField;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0000BA7E File Offset: 0x00009C7E
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0000BA86 File Offset: 0x00009C86
		[XmlElement(Order = 0)]
		public CT_Boolean date1904
		{
			get
			{
				return this.date1904Field;
			}
			set
			{
				this.date1904Field = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0000BA8F File Offset: 0x00009C8F
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0000BA97 File Offset: 0x00009C97
		[XmlElement(Order = 1)]
		public CT_TextLanguageID lang
		{
			get
			{
				return this.langField;
			}
			set
			{
				this.langField = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0000BAA0 File Offset: 0x00009CA0
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x0000BAA8 File Offset: 0x00009CA8
		[XmlElement(Order = 2)]
		public CT_Boolean roundedCorners
		{
			get
			{
				return this.roundedCornersField;
			}
			set
			{
				this.roundedCornersField = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0000BAB1 File Offset: 0x00009CB1
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x0000BAB9 File Offset: 0x00009CB9
		[XmlElement(Order = 3)]
		public CT_Style style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0000BAC2 File Offset: 0x00009CC2
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0000BACA File Offset: 0x00009CCA
		[XmlElement(Order = 4)]
		public CT_ColorMapping clrMapOvr
		{
			get
			{
				return this.clrMapOvrField;
			}
			set
			{
				this.clrMapOvrField = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0000BAD3 File Offset: 0x00009CD3
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0000BADB File Offset: 0x00009CDB
		[XmlElement(Order = 5)]
		public CT_PivotSource pivotSource
		{
			get
			{
				return this.pivotSourceField;
			}
			set
			{
				this.pivotSourceField = value;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0000BAE4 File Offset: 0x00009CE4
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x0000BAEC File Offset: 0x00009CEC
		[XmlElement(Order = 6)]
		public CT_Protection protection
		{
			get
			{
				return this.protectionField;
			}
			set
			{
				this.protectionField = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0000BAF5 File Offset: 0x00009CF5
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0000BAFD File Offset: 0x00009CFD
		[XmlElement(Order = 7)]
		public CT_Chart chart
		{
			get
			{
				return this.chartField;
			}
			set
			{
				this.chartField = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0000BB06 File Offset: 0x00009D06
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x0000BB0E File Offset: 0x00009D0E
		[XmlElement(Order = 8)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0000BB17 File Offset: 0x00009D17
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0000BB1F File Offset: 0x00009D1F
		[XmlElement(Order = 9)]
		public CT_TextBody txPr
		{
			get
			{
				return this.txPrField;
			}
			set
			{
				this.txPrField = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0000BB28 File Offset: 0x00009D28
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0000BB30 File Offset: 0x00009D30
		[XmlElement(Order = 10)]
		public CT_ExternalData externalData
		{
			get
			{
				return this.externalDataField;
			}
			set
			{
				this.externalDataField = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0000BB39 File Offset: 0x00009D39
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0000BB41 File Offset: 0x00009D41
		[XmlElement(Order = 11)]
		public CT_PrintSettings printSettings
		{
			get
			{
				return this.printSettingsField;
			}
			set
			{
				this.printSettingsField = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0000BB4A File Offset: 0x00009D4A
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0000BB52 File Offset: 0x00009D52
		[XmlElement(Order = 12)]
		public CT_RelId userShapes
		{
			get
			{
				return this.userShapesField;
			}
			set
			{
				this.userShapesField = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0000BB5B File Offset: 0x00009D5B
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0000BB63 File Offset: 0x00009D63
		[XmlArrayItem("ext", IsNullable = false)]
		[XmlArray(Order = 13)]
		public List<CT_Extension> extLst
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

		// Token: 0x04000316 RID: 790
		private CT_Boolean date1904Field;

		// Token: 0x04000317 RID: 791
		private CT_TextLanguageID langField;

		// Token: 0x04000318 RID: 792
		private CT_Boolean roundedCornersField;

		// Token: 0x04000319 RID: 793
		private CT_Style styleField;

		// Token: 0x0400031A RID: 794
		private CT_ColorMapping clrMapOvrField;

		// Token: 0x0400031B RID: 795
		private CT_PivotSource pivotSourceField;

		// Token: 0x0400031C RID: 796
		private CT_Protection protectionField;

		// Token: 0x0400031D RID: 797
		private CT_Chart chartField;

		// Token: 0x0400031E RID: 798
		private CT_ShapeProperties spPrField;

		// Token: 0x0400031F RID: 799
		private CT_TextBody txPrField;

		// Token: 0x04000320 RID: 800
		private CT_ExternalData externalDataField;

		// Token: 0x04000321 RID: 801
		private CT_PrintSettings printSettingsField;

		// Token: 0x04000322 RID: 802
		private CT_RelId userShapesField;

		// Token: 0x04000323 RID: 803
		private List<CT_Extension> extLstField;
	}
}
