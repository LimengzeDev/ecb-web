using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000667 RID: 1639
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TblCellMar
	{
		// Token: 0x0600452A RID: 17706 RVA: 0x000A5A7C File Offset: 0x000A3C7C
		public static CT_TblCellMar Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblCellMar ct_TblCellMar = new CT_TblCellMar();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "top")
				{
					ct_TblCellMar.top = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "left")
				{
					ct_TblCellMar.left = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bottom")
				{
					ct_TblCellMar.bottom = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "right")
				{
					ct_TblCellMar.right = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TblCellMar;
		}

		// Token: 0x0600452B RID: 17707 RVA: 0x000A5B64 File Offset: 0x000A3D64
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
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A4E RID: 6734
		// (get) Token: 0x0600452D RID: 17709 RVA: 0x000A5C0A File Offset: 0x000A3E0A
		// (set) Token: 0x0600452E RID: 17710 RVA: 0x000A5C12 File Offset: 0x000A3E12
		[XmlElement(Order = 0)]
		public CT_TblWidth top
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

		// Token: 0x17001A4F RID: 6735
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x000A5C1B File Offset: 0x000A3E1B
		// (set) Token: 0x06004530 RID: 17712 RVA: 0x000A5C23 File Offset: 0x000A3E23
		[XmlElement(Order = 1)]
		public CT_TblWidth left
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

		// Token: 0x17001A50 RID: 6736
		// (get) Token: 0x06004531 RID: 17713 RVA: 0x000A5C2C File Offset: 0x000A3E2C
		// (set) Token: 0x06004532 RID: 17714 RVA: 0x000A5C34 File Offset: 0x000A3E34
		[XmlElement(Order = 2)]
		public CT_TblWidth bottom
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

		// Token: 0x17001A51 RID: 6737
		// (get) Token: 0x06004533 RID: 17715 RVA: 0x000A5C3D File Offset: 0x000A3E3D
		// (set) Token: 0x06004534 RID: 17716 RVA: 0x000A5C45 File Offset: 0x000A3E45
		[XmlElement(Order = 3)]
		public CT_TblWidth right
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

		// Token: 0x06004535 RID: 17717 RVA: 0x000A5C4E File Offset: 0x000A3E4E
		public bool IsSetLeft()
		{
			return this.leftField != null;
		}

		// Token: 0x06004536 RID: 17718 RVA: 0x000A5C5C File Offset: 0x000A3E5C
		public bool IsSetTop()
		{
			return this.topField != null;
		}

		// Token: 0x06004537 RID: 17719 RVA: 0x000A5C6A File Offset: 0x000A3E6A
		public bool IsSetBottom()
		{
			return this.bottomField != null;
		}

		// Token: 0x06004538 RID: 17720 RVA: 0x000A5C78 File Offset: 0x000A3E78
		public bool IsSetRight()
		{
			return this.rightField != null;
		}

		// Token: 0x06004539 RID: 17721 RVA: 0x000A5C86 File Offset: 0x000A3E86
		public CT_TblWidth AddNewLeft()
		{
			this.leftField = new CT_TblWidth();
			return this.leftField;
		}

		// Token: 0x0600453A RID: 17722 RVA: 0x000A5C99 File Offset: 0x000A3E99
		public CT_TblWidth AddNewTop()
		{
			this.topField = new CT_TblWidth();
			return this.topField;
		}

		// Token: 0x0600453B RID: 17723 RVA: 0x000A5CAC File Offset: 0x000A3EAC
		public CT_TblWidth AddNewBottom()
		{
			this.bottomField = new CT_TblWidth();
			return this.bottomField;
		}

		// Token: 0x0600453C RID: 17724 RVA: 0x000A5CBF File Offset: 0x000A3EBF
		public CT_TblWidth AddNewRight()
		{
			this.rightField = new CT_TblWidth();
			return this.rightField;
		}

		// Token: 0x04002B98 RID: 11160
		private CT_TblWidth topField;

		// Token: 0x04002B99 RID: 11161
		private CT_TblWidth leftField;

		// Token: 0x04002B9A RID: 11162
		private CT_TblWidth bottomField;

		// Token: 0x04002B9B RID: 11163
		private CT_TblWidth rightField;
	}
}
