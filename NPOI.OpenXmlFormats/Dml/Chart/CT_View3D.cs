using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F8 RID: 248
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_View3D
	{
		// Token: 0x0600093D RID: 2365 RVA: 0x000168C4 File Offset: 0x00014AC4
		public static CT_View3D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_View3D ct_View3D = new CT_View3D();
			ct_View3D.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rotX")
				{
					ct_View3D.rotX = CT_RotX.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hPercent")
				{
					ct_View3D.hPercent = CT_HPercent.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rotY")
				{
					ct_View3D.rotY = CT_RotY.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "depthPercent")
				{
					ct_View3D.depthPercent = CT_DepthPercent.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rAngAx")
				{
					ct_View3D.rAngAx = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "perspective")
				{
					ct_View3D.perspective = CT_Perspective.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_View3D.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_View3D;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00016A34 File Offset: 0x00014C34
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.rotX != null)
			{
				this.rotX.Write(sw, "rotX");
			}
			if (this.hPercent != null)
			{
				this.hPercent.Write(sw, "hPercent");
			}
			if (this.rotY != null)
			{
				this.rotY.Write(sw, "rotY");
			}
			if (this.depthPercent != null)
			{
				this.depthPercent.Write(sw, "depthPercent");
			}
			if (this.rAngAx != null)
			{
				this.rAngAx.Write(sw, "rAngAx");
			}
			if (this.perspective != null)
			{
				this.perspective.Write(sw, "perspective");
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

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x00016B58 File Offset: 0x00014D58
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x00016B60 File Offset: 0x00014D60
		[XmlElement(Order = 0)]
		public CT_RotX rotX
		{
			get
			{
				return this.rotXField;
			}
			set
			{
				this.rotXField = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x00016B69 File Offset: 0x00014D69
		// (set) Token: 0x06000942 RID: 2370 RVA: 0x00016B71 File Offset: 0x00014D71
		[XmlElement(Order = 1)]
		public CT_HPercent hPercent
		{
			get
			{
				return this.hPercentField;
			}
			set
			{
				this.hPercentField = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x00016B7A File Offset: 0x00014D7A
		// (set) Token: 0x06000944 RID: 2372 RVA: 0x00016B82 File Offset: 0x00014D82
		[XmlElement(Order = 2)]
		public CT_RotY rotY
		{
			get
			{
				return this.rotYField;
			}
			set
			{
				this.rotYField = value;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x00016B8B File Offset: 0x00014D8B
		// (set) Token: 0x06000946 RID: 2374 RVA: 0x00016B93 File Offset: 0x00014D93
		[XmlElement(Order = 3)]
		public CT_DepthPercent depthPercent
		{
			get
			{
				return this.depthPercentField;
			}
			set
			{
				this.depthPercentField = value;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00016B9C File Offset: 0x00014D9C
		// (set) Token: 0x06000948 RID: 2376 RVA: 0x00016BA4 File Offset: 0x00014DA4
		[XmlElement(Order = 4)]
		public CT_Boolean rAngAx
		{
			get
			{
				return this.rAngAxField;
			}
			set
			{
				this.rAngAxField = value;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00016BAD File Offset: 0x00014DAD
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x00016BB5 File Offset: 0x00014DB5
		[XmlElement(Order = 5)]
		public CT_Perspective perspective
		{
			get
			{
				return this.perspectiveField;
			}
			set
			{
				this.perspectiveField = value;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00016BBE File Offset: 0x00014DBE
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x00016BC6 File Offset: 0x00014DC6
		[XmlElement(Order = 6)]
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

		// Token: 0x04000504 RID: 1284
		private CT_RotX rotXField;

		// Token: 0x04000505 RID: 1285
		private CT_HPercent hPercentField;

		// Token: 0x04000506 RID: 1286
		private CT_RotY rotYField;

		// Token: 0x04000507 RID: 1287
		private CT_DepthPercent depthPercentField;

		// Token: 0x04000508 RID: 1288
		private CT_Boolean rAngAxField;

		// Token: 0x04000509 RID: 1289
		private CT_Perspective perspectiveField;

		// Token: 0x0400050A RID: 1290
		private List<CT_Extension> extLstField;
	}
}
