using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000E8 RID: 232
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_SurfaceChart
	{
		// Token: 0x060008BE RID: 2238 RVA: 0x00014D80 File Offset: 0x00012F80
		public static CT_SurfaceChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SurfaceChart ct_SurfaceChart = new CT_SurfaceChart();
			ct_SurfaceChart.ser = new List<CT_SurfaceSer>();
			ct_SurfaceChart.bandFmts = new List<CT_BandFmt>();
			ct_SurfaceChart.axId = new List<CT_UnsignedInt>();
			ct_SurfaceChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "wireframe")
				{
					ct_SurfaceChart.wireframe = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_SurfaceChart.ser.Add(CT_SurfaceSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "bandFmts")
				{
					ct_SurfaceChart.bandFmts.Add(CT_BandFmt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_SurfaceChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_SurfaceChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SurfaceChart;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00014ECC File Offset: 0x000130CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.wireframe != null)
			{
				this.wireframe.Write(sw, "wireframe");
			}
			if (this.ser != null)
			{
				foreach (CT_SurfaceSer ct_SurfaceSer in this.ser)
				{
					ct_SurfaceSer.Write(sw, "ser");
				}
			}
			if (this.bandFmts != null)
			{
				foreach (CT_BandFmt ct_BandFmt in this.bandFmts)
				{
					ct_BandFmt.Write(sw, "bandFmts");
				}
			}
			if (this.axId != null)
			{
				foreach (CT_UnsignedInt ct_UnsignedInt in this.axId)
				{
					ct_UnsignedInt.Write(sw, "axId");
				}
			}
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x00015064 File Offset: 0x00013264
		// (set) Token: 0x060008C1 RID: 2241 RVA: 0x0001506C File Offset: 0x0001326C
		[XmlElement(Order = 0)]
		public CT_Boolean wireframe
		{
			get
			{
				return this.wireframeField;
			}
			set
			{
				this.wireframeField = value;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x00015075 File Offset: 0x00013275
		// (set) Token: 0x060008C3 RID: 2243 RVA: 0x0001507D File Offset: 0x0001327D
		[XmlElement("ser", Order = 1)]
		public List<CT_SurfaceSer> ser
		{
			get
			{
				return this.serField;
			}
			set
			{
				this.serField = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x00015086 File Offset: 0x00013286
		// (set) Token: 0x060008C5 RID: 2245 RVA: 0x0001508E File Offset: 0x0001328E
		[XmlElement(Order = 2)]
		public List<CT_BandFmt> bandFmts
		{
			get
			{
				return this.bandFmtsField;
			}
			set
			{
				this.bandFmtsField = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00015097 File Offset: 0x00013297
		// (set) Token: 0x060008C7 RID: 2247 RVA: 0x0001509F File Offset: 0x0001329F
		[XmlElement("axId", Order = 3)]
		public List<CT_UnsignedInt> axId
		{
			get
			{
				return this.axIdField;
			}
			set
			{
				this.axIdField = value;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x000150A8 File Offset: 0x000132A8
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x000150B0 File Offset: 0x000132B0
		[XmlElement(Order = 4)]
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

		// Token: 0x040004CB RID: 1227
		private CT_Boolean wireframeField;

		// Token: 0x040004CC RID: 1228
		private List<CT_SurfaceSer> serField;

		// Token: 0x040004CD RID: 1229
		private List<CT_BandFmt> bandFmtsField;

		// Token: 0x040004CE RID: 1230
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x040004CF RID: 1231
		private List<CT_Extension> extLstField;
	}
}
