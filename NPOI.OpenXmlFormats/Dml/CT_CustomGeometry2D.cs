using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200040B RID: 1035
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_CustomGeometry2D
	{
		// Token: 0x060027E0 RID: 10208 RVA: 0x0006B9E0 File Offset: 0x00069BE0
		public static CT_CustomGeometry2D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomGeometry2D ct_CustomGeometry2D = new CT_CustomGeometry2D();
			ct_CustomGeometry2D.ahLst = new List<object>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rect")
				{
					ct_CustomGeometry2D.rect = CT_GeomRect.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "avLst")
				{
					ct_CustomGeometry2D.avLst = CT_GeomGuideList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gdLst")
				{
					ct_CustomGeometry2D.gdLst = CT_GeomGuideList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cxnLst")
				{
					ct_CustomGeometry2D.cxnLst = CT_ConnectionSiteList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pathLst")
				{
					ct_CustomGeometry2D.pathLst = CT_Path2DList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CustomGeometry2D;
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x0006BAF8 File Offset: 0x00069CF8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.rect != null)
			{
				this.rect.Write(sw, "rect");
			}
			if (this.avLst != null)
			{
				this.avLst.Write(sw, "avLst");
			}
			if (this.gdLst != null)
			{
				this.gdLst.Write(sw, "gdLst");
			}
			if (this.cxnLst != null)
			{
				this.cxnLstField.Write(sw, "cxnLst");
			}
			if (this.pathLst != null)
			{
				this.pathLstField.Write(sw, "pathLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x060027E2 RID: 10210 RVA: 0x0006BBAF File Offset: 0x00069DAF
		// (set) Token: 0x060027E3 RID: 10211 RVA: 0x0006BBB7 File Offset: 0x00069DB7
		[XmlElement(Order = 0)]
		public CT_GeomGuideList avLst
		{
			get
			{
				return this.avLstField;
			}
			set
			{
				this.avLstField = value;
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x060027E4 RID: 10212 RVA: 0x0006BBC0 File Offset: 0x00069DC0
		// (set) Token: 0x060027E5 RID: 10213 RVA: 0x0006BBC8 File Offset: 0x00069DC8
		[XmlElement(Order = 1)]
		public CT_GeomGuideList gdLst
		{
			get
			{
				return this.gdLstField;
			}
			set
			{
				this.gdLstField = value;
			}
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x060027E6 RID: 10214 RVA: 0x0006BBD1 File Offset: 0x00069DD1
		// (set) Token: 0x060027E7 RID: 10215 RVA: 0x0006BBD9 File Offset: 0x00069DD9
		[XmlArray(Order = 2)]
		[XmlArrayItem("ahPolar", typeof(CT_PolarAdjustHandle), IsNullable = false)]
		[XmlArrayItem("ahXY", typeof(CT_XYAdjustHandle), IsNullable = false)]
		public List<object> ahLst
		{
			get
			{
				return this.ahLstField;
			}
			set
			{
				this.ahLstField = value;
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x060027E8 RID: 10216 RVA: 0x0006BBE2 File Offset: 0x00069DE2
		// (set) Token: 0x060027E9 RID: 10217 RVA: 0x0006BBEA File Offset: 0x00069DEA
		[XmlElement(Order = 3)]
		public CT_ConnectionSiteList cxnLst
		{
			get
			{
				return this.cxnLstField;
			}
			set
			{
				this.cxnLstField = value;
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x060027EA RID: 10218 RVA: 0x0006BBF3 File Offset: 0x00069DF3
		// (set) Token: 0x060027EB RID: 10219 RVA: 0x0006BBFB File Offset: 0x00069DFB
		[XmlElement(Order = 4)]
		public CT_GeomRect rect
		{
			get
			{
				return this.rectField;
			}
			set
			{
				this.rectField = value;
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x060027EC RID: 10220 RVA: 0x0006BC04 File Offset: 0x00069E04
		// (set) Token: 0x060027ED RID: 10221 RVA: 0x0006BC0C File Offset: 0x00069E0C
		[XmlElement(Order = 5)]
		public CT_Path2DList pathLst
		{
			get
			{
				return this.pathLstField;
			}
			set
			{
				this.pathLstField = value;
			}
		}

		// Token: 0x04001A4D RID: 6733
		private CT_GeomGuideList avLstField;

		// Token: 0x04001A4E RID: 6734
		private CT_GeomGuideList gdLstField;

		// Token: 0x04001A4F RID: 6735
		private List<object> ahLstField;

		// Token: 0x04001A50 RID: 6736
		private CT_ConnectionSiteList cxnLstField;

		// Token: 0x04001A51 RID: 6737
		private CT_GeomRect rectField;

		// Token: 0x04001A52 RID: 6738
		private CT_Path2DList pathLstField;
	}
}
