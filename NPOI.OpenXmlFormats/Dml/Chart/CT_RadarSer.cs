using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000021 RID: 33
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_RadarSer
	{
		// Token: 0x06000152 RID: 338 RVA: 0x000053FC File Offset: 0x000035FC
		public static CT_RadarSer Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RadarSer ct_RadarSer = new CT_RadarSer();
			ct_RadarSer.dPt = new List<CT_DPt>();
			ct_RadarSer.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idx")
				{
					ct_RadarSer.idx = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "order")
				{
					ct_RadarSer.order = CT_UnsignedInt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_RadarSer.tx = CT_SerTx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_RadarSer.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "marker")
				{
					ct_RadarSer.marker = CT_Marker.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dLbls")
				{
					ct_RadarSer.dLbls = CT_DLbls.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cat")
				{
					ct_RadarSer.cat = CT_AxDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "val")
				{
					ct_RadarSer.val = CT_NumDataSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dPt")
				{
					ct_RadarSer.dPt.Add(CT_DPt.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_RadarSer.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_RadarSer;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000055E8 File Offset: 0x000037E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.idx != null)
			{
				this.idx.Write(sw, "idx");
			}
			if (this.order != null)
			{
				this.order.Write(sw, "order");
			}
			if (this.tx != null)
			{
				this.tx.Write(sw, "tx");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.marker != null)
			{
				this.marker.Write(sw, "marker");
			}
			if (this.dLbls != null)
			{
				this.dLbls.Write(sw, "dLbls");
			}
			if (this.cat != null)
			{
				this.cat.Write(sw, "cat");
			}
			if (this.val != null)
			{
				this.val.Write(sw, "val");
			}
			if (this.dPt != null)
			{
				foreach (CT_DPt ct_DPt in this.dPt)
				{
					ct_DPt.Write(sw, "dPt");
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000154 RID: 340 RVA: 0x0000578C File Offset: 0x0000398C
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00005794 File Offset: 0x00003994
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

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000579D File Offset: 0x0000399D
		// (set) Token: 0x06000157 RID: 343 RVA: 0x000057A5 File Offset: 0x000039A5
		[XmlElement(Order = 1)]
		public CT_UnsignedInt order
		{
			get
			{
				return this.orderField;
			}
			set
			{
				this.orderField = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000158 RID: 344 RVA: 0x000057AE File Offset: 0x000039AE
		// (set) Token: 0x06000159 RID: 345 RVA: 0x000057B6 File Offset: 0x000039B6
		[XmlElement(Order = 2)]
		public CT_SerTx tx
		{
			get
			{
				return this.txField;
			}
			set
			{
				this.txField = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600015A RID: 346 RVA: 0x000057BF File Offset: 0x000039BF
		// (set) Token: 0x0600015B RID: 347 RVA: 0x000057C7 File Offset: 0x000039C7
		[XmlElement(Order = 3)]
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

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600015C RID: 348 RVA: 0x000057D0 File Offset: 0x000039D0
		// (set) Token: 0x0600015D RID: 349 RVA: 0x000057D8 File Offset: 0x000039D8
		[XmlElement(Order = 4)]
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

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600015E RID: 350 RVA: 0x000057E1 File Offset: 0x000039E1
		// (set) Token: 0x0600015F RID: 351 RVA: 0x000057E9 File Offset: 0x000039E9
		[XmlElement("dPt", Order = 5)]
		public List<CT_DPt> dPt
		{
			get
			{
				return this.dPtField;
			}
			set
			{
				this.dPtField = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000160 RID: 352 RVA: 0x000057F2 File Offset: 0x000039F2
		// (set) Token: 0x06000161 RID: 353 RVA: 0x000057FA File Offset: 0x000039FA
		[XmlElement(Order = 6)]
		public CT_DLbls dLbls
		{
			get
			{
				return this.dLblsField;
			}
			set
			{
				this.dLblsField = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00005803 File Offset: 0x00003A03
		// (set) Token: 0x06000163 RID: 355 RVA: 0x0000580B File Offset: 0x00003A0B
		[XmlElement(Order = 7)]
		public CT_AxDataSource cat
		{
			get
			{
				return this.catField;
			}
			set
			{
				this.catField = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00005814 File Offset: 0x00003A14
		// (set) Token: 0x06000165 RID: 357 RVA: 0x0000581C File Offset: 0x00003A1C
		[XmlElement(Order = 8)]
		public CT_NumDataSource val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00005825 File Offset: 0x00003A25
		// (set) Token: 0x06000167 RID: 359 RVA: 0x0000582D File Offset: 0x00003A2D
		[XmlElement(Order = 9)]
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

		// Token: 0x04000097 RID: 151
		private CT_UnsignedInt idxField;

		// Token: 0x04000098 RID: 152
		private CT_UnsignedInt orderField;

		// Token: 0x04000099 RID: 153
		private CT_SerTx txField;

		// Token: 0x0400009A RID: 154
		private CT_ShapeProperties spPrField;

		// Token: 0x0400009B RID: 155
		private CT_Marker markerField;

		// Token: 0x0400009C RID: 156
		private List<CT_DPt> dPtField;

		// Token: 0x0400009D RID: 157
		private CT_DLbls dLblsField;

		// Token: 0x0400009E RID: 158
		private CT_AxDataSource catField;

		// Token: 0x0400009F RID: 159
		private CT_NumDataSource valField;

		// Token: 0x040000A0 RID: 160
		private List<CT_Extension> extLstField;
	}
}
