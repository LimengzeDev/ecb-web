using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Picture
{
	// Token: 0x02000119 RID: 281
	[XmlRoot("pic", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/picture", IsNullable = false)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/picture")]
	[Serializable]
	public class CT_Picture
	{
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00018787 File Offset: 0x00016987
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x0001878F File Offset: 0x0001698F
		[XmlElement(Order = 0)]
		public CT_PictureNonVisual nvPicPr
		{
			get
			{
				return this.nvPicPrField;
			}
			set
			{
				this.nvPicPrField = value;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00018798 File Offset: 0x00016998
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x000187A0 File Offset: 0x000169A0
		[XmlElement(Order = 1)]
		public CT_BlipFillProperties blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x000187A9 File Offset: 0x000169A9
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x000187B1 File Offset: 0x000169B1
		[XmlElement(Order = 2)]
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

		// Token: 0x06000A74 RID: 2676 RVA: 0x000187BA File Offset: 0x000169BA
		public CT_PictureNonVisual AddNewNvPicPr()
		{
			this.nvPicPrField = new CT_PictureNonVisual();
			return this.nvPicPrField;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x000187CD File Offset: 0x000169CD
		public CT_BlipFillProperties AddNewBlipFill()
		{
			this.blipFillField = new CT_BlipFillProperties();
			return this.blipFillField;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x000187E0 File Offset: 0x000169E0
		public CT_ShapeProperties AddNewSpPr()
		{
			this.spPrField = new CT_ShapeProperties();
			return this.spPrField;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x000187F4 File Offset: 0x000169F4
		public void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0} xmlns:pic=\"{1}\">", nodeName, "http://schemas.openxmlformats.org/drawingml/2006/picture"));
			if (this.nvPicPr != null)
			{
				this.nvPicPr.Write(sw, "pic:nvPicPr");
			}
			if (this.blipFill != null)
			{
				this.blipFill.Write(sw, "pic:blipFill");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "pic:spPr");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04000579 RID: 1401
		private CT_PictureNonVisual nvPicPrField = new CT_PictureNonVisual();

		// Token: 0x0400057A RID: 1402
		private CT_BlipFillProperties blipFillField = new CT_BlipFillProperties();

		// Token: 0x0400057B RID: 1403
		private CT_ShapeProperties spPrField = new CT_ShapeProperties();
	}
}
