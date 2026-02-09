using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000037 RID: 55
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_UpDownBars
	{
		// Token: 0x06000279 RID: 633 RVA: 0x00008CDC File Offset: 0x00006EDC
		public static CT_UpDownBars Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_UpDownBars ct_UpDownBars = new CT_UpDownBars();
			ct_UpDownBars.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "gapWidth")
				{
					ct_UpDownBars.gapWidth = CT_GapAmount.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "upBars")
				{
					ct_UpDownBars.upBars = CT_UpDownBar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "downBars")
				{
					ct_UpDownBars.downBars = CT_UpDownBar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_UpDownBars.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_UpDownBars;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00008DD4 File Offset: 0x00006FD4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.gapWidth != null)
			{
				this.gapWidth.Write(sw, "gapWidth");
			}
			if (this.upBars != null)
			{
				this.upBars.Write(sw, "upBars");
			}
			if (this.downBars != null)
			{
				this.downBars.Write(sw, "downBars");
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

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00008EAC File Offset: 0x000070AC
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00008EB4 File Offset: 0x000070B4
		[XmlElement(Order = 0)]
		public CT_GapAmount gapWidth
		{
			get
			{
				return this.gapWidthField;
			}
			set
			{
				this.gapWidthField = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00008EBD File Offset: 0x000070BD
		// (set) Token: 0x0600027E RID: 638 RVA: 0x00008EC5 File Offset: 0x000070C5
		[XmlElement(Order = 1)]
		public CT_UpDownBar upBars
		{
			get
			{
				return this.upBarsField;
			}
			set
			{
				this.upBarsField = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00008ECE File Offset: 0x000070CE
		// (set) Token: 0x06000280 RID: 640 RVA: 0x00008ED6 File Offset: 0x000070D6
		[XmlElement(Order = 2)]
		public CT_UpDownBar downBars
		{
			get
			{
				return this.downBarsField;
			}
			set
			{
				this.downBarsField = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00008EDF File Offset: 0x000070DF
		// (set) Token: 0x06000282 RID: 642 RVA: 0x00008EE7 File Offset: 0x000070E7
		[XmlElement(Order = 3)]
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

		// Token: 0x04000116 RID: 278
		private CT_GapAmount gapWidthField;

		// Token: 0x04000117 RID: 279
		private CT_UpDownBar upBarsField;

		// Token: 0x04000118 RID: 280
		private CT_UpDownBar downBarsField;

		// Token: 0x04000119 RID: 281
		private List<CT_Extension> extLstField;
	}
}
