using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000C6 RID: 198
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_DPt
	{
		// Token: 0x06000786 RID: 1926 RVA: 0x00011844 File Offset: 0x0000FA44
		public static CT_DPt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DPt ct_DPt = new CT_DPt();
			ct_DPt.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_DPt.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "invertIfNegative")
				{
					ct_DPt.invertIfNegative = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "marker")
				{
					ct_DPt.marker = CT_Marker.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bubble3D")
				{
					ct_DPt.bubble3D = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "explosion")
				{
					ct_DPt.explosion = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_DPt.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pictureOptions")
				{
					ct_DPt.pictureOptions = CT_PictureOptions.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_DPt.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DPt;
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000119D8 File Offset: 0x0000FBD8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.idx != null)
			{
				this.idx.Write(sw, "idx");
			}
			if (this.invertIfNegative != null)
			{
				this.invertIfNegative.Write(sw, "invertIfNegative");
			}
			if (this.marker != null)
			{
				this.marker.Write(sw, "marker");
			}
			if (this.bubble3D != null)
			{
				this.bubble3D.Write(sw, "bubble3D");
			}
			if (this.explosion != null)
			{
				this.explosion.Write(sw, "explosion");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.pictureOptions != null)
			{
				this.pictureOptions.Write(sw, "pictureOptions");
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

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x00011B1C File Offset: 0x0000FD1C
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x00011B24 File Offset: 0x0000FD24
		[XmlElement(Order = 0)]
		public CT_UnsignedInt idx
		{
			get
			{
				return this.idxField;
			}
			set
			{
				this.idxField = value;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x00011B2D File Offset: 0x0000FD2D
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x00011B35 File Offset: 0x0000FD35
		[XmlElement(Order = 1)]
		public CT_Boolean invertIfNegative
		{
			get
			{
				return this.invertIfNegativeField;
			}
			set
			{
				this.invertIfNegativeField = value;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00011B3E File Offset: 0x0000FD3E
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x00011B46 File Offset: 0x0000FD46
		[XmlElement(Order = 2)]
		public CT_Marker marker
		{
			get
			{
				return this.markerField;
			}
			set
			{
				this.markerField = value;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00011B4F File Offset: 0x0000FD4F
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x00011B57 File Offset: 0x0000FD57
		[XmlElement(Order = 3)]
		public CT_Boolean bubble3D
		{
			get
			{
				return this.bubble3DField;
			}
			set
			{
				this.bubble3DField = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00011B60 File Offset: 0x0000FD60
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00011B68 File Offset: 0x0000FD68
		[XmlElement(Order = 4)]
		public CT_UnsignedInt explosion
		{
			get
			{
				return this.explosionField;
			}
			set
			{
				this.explosionField = value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x00011B71 File Offset: 0x0000FD71
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x00011B79 File Offset: 0x0000FD79
		[XmlElement(Order = 5)]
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

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00011B82 File Offset: 0x0000FD82
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x00011B8A File Offset: 0x0000FD8A
		[XmlElement(Order = 6)]
		public CT_PictureOptions pictureOptions
		{
			get
			{
				return this.pictureOptionsField;
			}
			set
			{
				this.pictureOptionsField = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00011B93 File Offset: 0x0000FD93
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x00011B9B File Offset: 0x0000FD9B
		[XmlElement(Order = 7)]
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

		// Token: 0x0400042F RID: 1071
		private CT_UnsignedInt idxField;

		// Token: 0x04000430 RID: 1072
		private CT_Boolean invertIfNegativeField;

		// Token: 0x04000431 RID: 1073
		private CT_Marker markerField;

		// Token: 0x04000432 RID: 1074
		private CT_Boolean bubble3DField;

		// Token: 0x04000433 RID: 1075
		private CT_UnsignedInt explosionField;

		// Token: 0x04000434 RID: 1076
		private CT_ShapeProperties spPrField;

		// Token: 0x04000435 RID: 1077
		private CT_PictureOptions pictureOptionsField;

		// Token: 0x04000436 RID: 1078
		private List<CT_Extension> extLstField;
	}
}
