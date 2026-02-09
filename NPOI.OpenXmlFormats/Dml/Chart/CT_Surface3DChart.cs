using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000033 RID: 51
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Surface3DChart
	{
		// Token: 0x06000226 RID: 550 RVA: 0x00007CC0 File Offset: 0x00005EC0
		public static CT_Surface3DChart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Surface3DChart ct_Surface3DChart = new CT_Surface3DChart();
			ct_Surface3DChart.ser = new List<CT_SurfaceSer>();
			ct_Surface3DChart.bandFmts = new List<CT_BandFmt>();
			ct_Surface3DChart.axId = new List<CT_UnsignedInt>();
			ct_Surface3DChart.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "wireframe")
				{
					ct_Surface3DChart.wireframe = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ser")
				{
					ct_Surface3DChart.ser.Add(CT_SurfaceSer.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "bandFmts")
				{
					ct_Surface3DChart.bandFmts.Add(CT_BandFmt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "axId")
				{
					ct_Surface3DChart.axId.Add(CT_UnsignedInt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Surface3DChart.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Surface3DChart;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00007E0C File Offset: 0x0000600C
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00007FA4 File Offset: 0x000061A4
		// (set) Token: 0x06000229 RID: 553 RVA: 0x00007FAC File Offset: 0x000061AC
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00007FB5 File Offset: 0x000061B5
		// (set) Token: 0x0600022B RID: 555 RVA: 0x00007FBD File Offset: 0x000061BD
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

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00007FC6 File Offset: 0x000061C6
		// (set) Token: 0x0600022D RID: 557 RVA: 0x00007FCE File Offset: 0x000061CE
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

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00007FD7 File Offset: 0x000061D7
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00007FDF File Offset: 0x000061DF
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

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00007FE8 File Offset: 0x000061E8
		// (set) Token: 0x06000231 RID: 561 RVA: 0x00007FF0 File Offset: 0x000061F0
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

		// Token: 0x040000F5 RID: 245
		private CT_Boolean wireframeField;

		// Token: 0x040000F6 RID: 246
		private List<CT_SurfaceSer> serField;

		// Token: 0x040000F7 RID: 247
		private List<CT_BandFmt> bandFmtsField;

		// Token: 0x040000F8 RID: 248
		private List<CT_UnsignedInt> axIdField;

		// Token: 0x040000F9 RID: 249
		private List<CT_Extension> extLstField;
	}
}
