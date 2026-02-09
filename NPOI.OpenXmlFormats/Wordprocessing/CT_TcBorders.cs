using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000673 RID: 1651
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TcBorders
	{
		// Token: 0x060045BF RID: 17855 RVA: 0x000A8B24 File Offset: 0x000A6D24
		public static CT_TcBorders Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TcBorders ct_TcBorders = new CT_TcBorders();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "top")
				{
					ct_TcBorders.top = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "left")
				{
					ct_TcBorders.left = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bottom")
				{
					ct_TcBorders.bottom = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "right")
				{
					ct_TcBorders.right = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "insideH")
				{
					ct_TcBorders.insideH = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "insideV")
				{
					ct_TcBorders.insideV = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tl2br")
				{
					ct_TcBorders.tl2br = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tr2bl")
				{
					ct_TcBorders.tr2bl = CT_Border.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TcBorders;
		}

		// Token: 0x060045C0 RID: 17856 RVA: 0x000A8CA8 File Offset: 0x000A6EA8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.top != null)
			{
				this.top.Write(sw, "top");
			}
			if (this.left != null)
			{
				this.left.Write(sw, "left");
			}
			if (this.bottom != null)
			{
				this.bottom.Write(sw, "bottom");
			}
			if (this.right != null)
			{
				this.right.Write(sw, "right");
			}
			if (this.insideH != null)
			{
				this.insideH.Write(sw, "insideH");
			}
			if (this.insideV != null)
			{
				this.insideV.Write(sw, "insideV");
			}
			if (this.tl2br != null)
			{
				this.tl2br.Write(sw, "tl2br");
			}
			if (this.tr2bl != null)
			{
				this.tr2bl.Write(sw, "tr2bl");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A72 RID: 6770
		// (get) Token: 0x060045C2 RID: 17858 RVA: 0x000A8DB2 File Offset: 0x000A6FB2
		// (set) Token: 0x060045C3 RID: 17859 RVA: 0x000A8DBA File Offset: 0x000A6FBA
		[XmlElement(Order = 0)]
		public CT_Border top
		{
			get
			{
				return this.topField;
			}
			set
			{
				this.topField = value;
			}
		}

		// Token: 0x17001A73 RID: 6771
		// (get) Token: 0x060045C4 RID: 17860 RVA: 0x000A8DC3 File Offset: 0x000A6FC3
		// (set) Token: 0x060045C5 RID: 17861 RVA: 0x000A8DCB File Offset: 0x000A6FCB
		[XmlElement(Order = 1)]
		public CT_Border left
		{
			get
			{
				return this.leftField;
			}
			set
			{
				this.leftField = value;
			}
		}

		// Token: 0x17001A74 RID: 6772
		// (get) Token: 0x060045C6 RID: 17862 RVA: 0x000A8DD4 File Offset: 0x000A6FD4
		// (set) Token: 0x060045C7 RID: 17863 RVA: 0x000A8DDC File Offset: 0x000A6FDC
		[XmlElement(Order = 2)]
		public CT_Border bottom
		{
			get
			{
				return this.bottomField;
			}
			set
			{
				this.bottomField = value;
			}
		}

		// Token: 0x17001A75 RID: 6773
		// (get) Token: 0x060045C8 RID: 17864 RVA: 0x000A8DE5 File Offset: 0x000A6FE5
		// (set) Token: 0x060045C9 RID: 17865 RVA: 0x000A8DED File Offset: 0x000A6FED
		[XmlElement(Order = 3)]
		public CT_Border right
		{
			get
			{
				return this.rightField;
			}
			set
			{
				this.rightField = value;
			}
		}

		// Token: 0x17001A76 RID: 6774
		// (get) Token: 0x060045CA RID: 17866 RVA: 0x000A8DF6 File Offset: 0x000A6FF6
		// (set) Token: 0x060045CB RID: 17867 RVA: 0x000A8DFE File Offset: 0x000A6FFE
		[XmlElement(Order = 4)]
		public CT_Border insideH
		{
			get
			{
				return this.insideHField;
			}
			set
			{
				this.insideHField = value;
			}
		}

		// Token: 0x17001A77 RID: 6775
		// (get) Token: 0x060045CC RID: 17868 RVA: 0x000A8E07 File Offset: 0x000A7007
		// (set) Token: 0x060045CD RID: 17869 RVA: 0x000A8E0F File Offset: 0x000A700F
		[XmlElement(Order = 5)]
		public CT_Border insideV
		{
			get
			{
				return this.insideVField;
			}
			set
			{
				this.insideVField = value;
			}
		}

		// Token: 0x17001A78 RID: 6776
		// (get) Token: 0x060045CE RID: 17870 RVA: 0x000A8E18 File Offset: 0x000A7018
		// (set) Token: 0x060045CF RID: 17871 RVA: 0x000A8E20 File Offset: 0x000A7020
		[XmlElement(Order = 6)]
		public CT_Border tl2br
		{
			get
			{
				return this.tl2brField;
			}
			set
			{
				this.tl2brField = value;
			}
		}

		// Token: 0x17001A79 RID: 6777
		// (get) Token: 0x060045D0 RID: 17872 RVA: 0x000A8E29 File Offset: 0x000A7029
		// (set) Token: 0x060045D1 RID: 17873 RVA: 0x000A8E31 File Offset: 0x000A7031
		[XmlElement(Order = 7)]
		public CT_Border tr2bl
		{
			get
			{
				return this.tr2blField;
			}
			set
			{
				this.tr2blField = value;
			}
		}

		// Token: 0x04002BDE RID: 11230
		private CT_Border topField;

		// Token: 0x04002BDF RID: 11231
		private CT_Border leftField;

		// Token: 0x04002BE0 RID: 11232
		private CT_Border bottomField;

		// Token: 0x04002BE1 RID: 11233
		private CT_Border rightField;

		// Token: 0x04002BE2 RID: 11234
		private CT_Border insideHField;

		// Token: 0x04002BE3 RID: 11235
		private CT_Border insideVField;

		// Token: 0x04002BE4 RID: 11236
		private CT_Border tl2brField;

		// Token: 0x04002BE5 RID: 11237
		private CT_Border tr2blField;
	}
}
