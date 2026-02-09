using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000664 RID: 1636
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblBorders
	{
		// Token: 0x0600450D RID: 17677 RVA: 0x000A567C File Offset: 0x000A387C
		public static CT_TblBorders Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblBorders ct_TblBorders = new CT_TblBorders();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "top")
				{
					ct_TblBorders.top = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "left")
				{
					ct_TblBorders.left = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bottom")
				{
					ct_TblBorders.bottom = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "right")
				{
					ct_TblBorders.right = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "insideH")
				{
					ct_TblBorders.insideH = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "insideV")
				{
					ct_TblBorders.insideV = CT_Border.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TblBorders;
		}

		// Token: 0x0600450E RID: 17678 RVA: 0x000A57AC File Offset: 0x000A39AC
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
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A46 RID: 6726
		// (get) Token: 0x0600450F RID: 17679 RVA: 0x000A587C File Offset: 0x000A3A7C
		// (set) Token: 0x06004510 RID: 17680 RVA: 0x000A5884 File Offset: 0x000A3A84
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

		// Token: 0x17001A47 RID: 6727
		// (get) Token: 0x06004511 RID: 17681 RVA: 0x000A588D File Offset: 0x000A3A8D
		// (set) Token: 0x06004512 RID: 17682 RVA: 0x000A5895 File Offset: 0x000A3A95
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

		// Token: 0x17001A48 RID: 6728
		// (get) Token: 0x06004513 RID: 17683 RVA: 0x000A589E File Offset: 0x000A3A9E
		// (set) Token: 0x06004514 RID: 17684 RVA: 0x000A58A6 File Offset: 0x000A3AA6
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

		// Token: 0x17001A49 RID: 6729
		// (get) Token: 0x06004515 RID: 17685 RVA: 0x000A58AF File Offset: 0x000A3AAF
		// (set) Token: 0x06004516 RID: 17686 RVA: 0x000A58B7 File Offset: 0x000A3AB7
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

		// Token: 0x17001A4A RID: 6730
		// (get) Token: 0x06004517 RID: 17687 RVA: 0x000A58C0 File Offset: 0x000A3AC0
		// (set) Token: 0x06004518 RID: 17688 RVA: 0x000A58C8 File Offset: 0x000A3AC8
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

		// Token: 0x17001A4B RID: 6731
		// (get) Token: 0x06004519 RID: 17689 RVA: 0x000A58D1 File Offset: 0x000A3AD1
		// (set) Token: 0x0600451A RID: 17690 RVA: 0x000A58D9 File Offset: 0x000A3AD9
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

		// Token: 0x0600451B RID: 17691 RVA: 0x000A58E2 File Offset: 0x000A3AE2
		public CT_Border AddNewBottom()
		{
			if (this.bottomField == null)
			{
				this.bottomField = new CT_Border();
			}
			return this.bottomField;
		}

		// Token: 0x0600451C RID: 17692 RVA: 0x000A58FD File Offset: 0x000A3AFD
		public CT_Border AddNewLeft()
		{
			if (this.leftField == null)
			{
				this.leftField = new CT_Border();
			}
			return this.leftField;
		}

		// Token: 0x0600451D RID: 17693 RVA: 0x000A5918 File Offset: 0x000A3B18
		public CT_Border AddNewRight()
		{
			if (this.rightField == null)
			{
				this.rightField = new CT_Border();
			}
			return this.rightField;
		}

		// Token: 0x0600451E RID: 17694 RVA: 0x000A5933 File Offset: 0x000A3B33
		public CT_Border AddNewTop()
		{
			if (this.topField == null)
			{
				this.topField = new CT_Border();
			}
			return this.topField;
		}

		// Token: 0x0600451F RID: 17695 RVA: 0x000A594E File Offset: 0x000A3B4E
		public CT_Border AddNewInsideH()
		{
			if (this.insideHField == null)
			{
				this.insideHField = new CT_Border();
			}
			return this.insideHField;
		}

		// Token: 0x06004520 RID: 17696 RVA: 0x000A5969 File Offset: 0x000A3B69
		public CT_Border AddNewInsideV()
		{
			if (this.insideVField == null)
			{
				this.insideVField = new CT_Border();
			}
			return this.insideVField;
		}

		// Token: 0x06004521 RID: 17697 RVA: 0x000A5984 File Offset: 0x000A3B84
		public bool IsSetInsideH()
		{
			return this.insideH != null;
		}

		// Token: 0x06004522 RID: 17698 RVA: 0x000A5992 File Offset: 0x000A3B92
		public bool IsSetInsideV()
		{
			return this.insideV != null;
		}

		// Token: 0x04002B8D RID: 11149
		private CT_Border topField;

		// Token: 0x04002B8E RID: 11150
		private CT_Border leftField;

		// Token: 0x04002B8F RID: 11151
		private CT_Border bottomField;

		// Token: 0x04002B90 RID: 11152
		private CT_Border rightField;

		// Token: 0x04002B91 RID: 11153
		private CT_Border insideHField;

		// Token: 0x04002B92 RID: 11154
		private CT_Border insideVField;
	}
}
