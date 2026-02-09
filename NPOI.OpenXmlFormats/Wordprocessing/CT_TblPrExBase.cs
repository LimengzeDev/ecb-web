using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000662 RID: 1634
	[XmlInclude(typeof(CT_TblPrEx))]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TblPrExBase
	{
		// Token: 0x060044F2 RID: 17650 RVA: 0x000A4FF4 File Offset: 0x000A31F4
		public static CT_TblPrExBase Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblPrExBase ct_TblPrExBase = new CT_TblPrExBase();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tblW")
				{
					ct_TblPrExBase.tblW = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "jc")
				{
					ct_TblPrExBase.jc = CT_Jc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblCellSpacing")
				{
					ct_TblPrExBase.tblCellSpacing = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblInd")
				{
					ct_TblPrExBase.tblInd = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblBorders")
				{
					ct_TblPrExBase.tblBorders = CT_TblBorders.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_TblPrExBase.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblLayout")
				{
					ct_TblPrExBase.tblLayout = CT_TblLayoutType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblCellMar")
				{
					ct_TblPrExBase.tblCellMar = CT_TblCellMar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblLook")
				{
					ct_TblPrExBase.tblLook = CT_ShortHexNumber.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TblPrExBase;
		}

		// Token: 0x060044F3 RID: 17651 RVA: 0x000A519C File Offset: 0x000A339C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.tblW != null)
			{
				this.tblW.Write(sw, "tblW");
			}
			if (this.jc != null)
			{
				this.jc.Write(sw, "jc");
			}
			if (this.tblCellSpacing != null)
			{
				this.tblCellSpacing.Write(sw, "tblCellSpacing");
			}
			if (this.tblInd != null)
			{
				this.tblInd.Write(sw, "tblInd");
			}
			if (this.tblBorders != null)
			{
				this.tblBorders.Write(sw, "tblBorders");
			}
			if (this.shd != null)
			{
				this.shd.Write(sw, "shd");
			}
			if (this.tblLayout != null)
			{
				this.tblLayout.Write(sw, "tblLayout");
			}
			if (this.tblCellMar != null)
			{
				this.tblCellMar.Write(sw, "tblCellMar");
			}
			if (this.tblLook != null)
			{
				this.tblLook.Write(sw, "tblLook");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A3C RID: 6716
		// (get) Token: 0x060044F5 RID: 17653 RVA: 0x000A52BF File Offset: 0x000A34BF
		// (set) Token: 0x060044F6 RID: 17654 RVA: 0x000A52C7 File Offset: 0x000A34C7
		[XmlElement(Order = 0)]
		public CT_TblWidth tblW
		{
			get
			{
				return this.tblWField;
			}
			set
			{
				this.tblWField = value;
			}
		}

		// Token: 0x17001A3D RID: 6717
		// (get) Token: 0x060044F7 RID: 17655 RVA: 0x000A52D0 File Offset: 0x000A34D0
		// (set) Token: 0x060044F8 RID: 17656 RVA: 0x000A52D8 File Offset: 0x000A34D8
		[XmlElement(Order = 1)]
		public CT_Jc jc
		{
			get
			{
				return this.jcField;
			}
			set
			{
				this.jcField = value;
			}
		}

		// Token: 0x17001A3E RID: 6718
		// (get) Token: 0x060044F9 RID: 17657 RVA: 0x000A52E1 File Offset: 0x000A34E1
		// (set) Token: 0x060044FA RID: 17658 RVA: 0x000A52E9 File Offset: 0x000A34E9
		[XmlElement(Order = 2)]
		public CT_TblWidth tblCellSpacing
		{
			get
			{
				return this.tblCellSpacingField;
			}
			set
			{
				this.tblCellSpacingField = value;
			}
		}

		// Token: 0x17001A3F RID: 6719
		// (get) Token: 0x060044FB RID: 17659 RVA: 0x000A52F2 File Offset: 0x000A34F2
		// (set) Token: 0x060044FC RID: 17660 RVA: 0x000A52FA File Offset: 0x000A34FA
		[XmlElement(Order = 3)]
		public CT_TblWidth tblInd
		{
			get
			{
				return this.tblIndField;
			}
			set
			{
				this.tblIndField = value;
			}
		}

		// Token: 0x17001A40 RID: 6720
		// (get) Token: 0x060044FD RID: 17661 RVA: 0x000A5303 File Offset: 0x000A3503
		// (set) Token: 0x060044FE RID: 17662 RVA: 0x000A530B File Offset: 0x000A350B
		[XmlElement(Order = 4)]
		public CT_TblBorders tblBorders
		{
			get
			{
				return this.tblBordersField;
			}
			set
			{
				this.tblBordersField = value;
			}
		}

		// Token: 0x17001A41 RID: 6721
		// (get) Token: 0x060044FF RID: 17663 RVA: 0x000A5314 File Offset: 0x000A3514
		// (set) Token: 0x06004500 RID: 17664 RVA: 0x000A531C File Offset: 0x000A351C
		[XmlElement(Order = 5)]
		public CT_Shd shd
		{
			get
			{
				return this.shdField;
			}
			set
			{
				this.shdField = value;
			}
		}

		// Token: 0x17001A42 RID: 6722
		// (get) Token: 0x06004501 RID: 17665 RVA: 0x000A5325 File Offset: 0x000A3525
		// (set) Token: 0x06004502 RID: 17666 RVA: 0x000A532D File Offset: 0x000A352D
		[XmlElement(Order = 6)]
		public CT_TblLayoutType tblLayout
		{
			get
			{
				return this.tblLayoutField;
			}
			set
			{
				this.tblLayoutField = value;
			}
		}

		// Token: 0x17001A43 RID: 6723
		// (get) Token: 0x06004503 RID: 17667 RVA: 0x000A5336 File Offset: 0x000A3536
		// (set) Token: 0x06004504 RID: 17668 RVA: 0x000A533E File Offset: 0x000A353E
		[XmlElement(Order = 7)]
		public CT_TblCellMar tblCellMar
		{
			get
			{
				return this.tblCellMarField;
			}
			set
			{
				this.tblCellMarField = value;
			}
		}

		// Token: 0x17001A44 RID: 6724
		// (get) Token: 0x06004505 RID: 17669 RVA: 0x000A5347 File Offset: 0x000A3547
		// (set) Token: 0x06004506 RID: 17670 RVA: 0x000A534F File Offset: 0x000A354F
		[XmlElement(Order = 8)]
		public CT_ShortHexNumber tblLook
		{
			get
			{
				return this.tblLookField;
			}
			set
			{
				this.tblLookField = value;
			}
		}

		// Token: 0x04002B83 RID: 11139
		private CT_TblWidth tblWField;

		// Token: 0x04002B84 RID: 11140
		private CT_Jc jcField;

		// Token: 0x04002B85 RID: 11141
		private CT_TblWidth tblCellSpacingField;

		// Token: 0x04002B86 RID: 11142
		private CT_TblWidth tblIndField;

		// Token: 0x04002B87 RID: 11143
		private CT_TblBorders tblBordersField;

		// Token: 0x04002B88 RID: 11144
		private CT_Shd shdField;

		// Token: 0x04002B89 RID: 11145
		private CT_TblLayoutType tblLayoutField;

		// Token: 0x04002B8A RID: 11146
		private CT_TblCellMar tblCellMarField;

		// Token: 0x04002B8B RID: 11147
		private CT_ShortHexNumber tblLookField;
	}
}
