using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000612 RID: 1554
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PBdr
	{
		// Token: 0x06003FA7 RID: 16295 RVA: 0x000961F0 File Offset: 0x000943F0
		public static CT_PBdr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PBdr ct_PBdr = new CT_PBdr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "top")
				{
					ct_PBdr.top = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "left")
				{
					ct_PBdr.left = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bottom")
				{
					ct_PBdr.bottom = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "right")
				{
					ct_PBdr.right = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "between")
				{
					ct_PBdr.between = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bar")
				{
					ct_PBdr.bar = CT_Border.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PBdr;
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x00096320 File Offset: 0x00094520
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
			if (this.between != null)
			{
				this.between.Write(sw, "between");
			}
			if (this.bar != null)
			{
				this.bar.Write(sw, "bar");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001816 RID: 6166
		// (get) Token: 0x06003FA9 RID: 16297 RVA: 0x000963F0 File Offset: 0x000945F0
		// (set) Token: 0x06003FAA RID: 16298 RVA: 0x000963F8 File Offset: 0x000945F8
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

		// Token: 0x17001817 RID: 6167
		// (get) Token: 0x06003FAB RID: 16299 RVA: 0x00096401 File Offset: 0x00094601
		// (set) Token: 0x06003FAC RID: 16300 RVA: 0x00096409 File Offset: 0x00094609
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

		// Token: 0x17001818 RID: 6168
		// (get) Token: 0x06003FAD RID: 16301 RVA: 0x00096412 File Offset: 0x00094612
		// (set) Token: 0x06003FAE RID: 16302 RVA: 0x0009641A File Offset: 0x0009461A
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

		// Token: 0x17001819 RID: 6169
		// (get) Token: 0x06003FAF RID: 16303 RVA: 0x00096423 File Offset: 0x00094623
		// (set) Token: 0x06003FB0 RID: 16304 RVA: 0x0009642B File Offset: 0x0009462B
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

		// Token: 0x1700181A RID: 6170
		// (get) Token: 0x06003FB1 RID: 16305 RVA: 0x00096434 File Offset: 0x00094634
		// (set) Token: 0x06003FB2 RID: 16306 RVA: 0x0009643C File Offset: 0x0009463C
		[XmlElement(Order = 4)]
		public CT_Border between
		{
			get
			{
				return this.betweenField;
			}
			set
			{
				this.betweenField = value;
			}
		}

		// Token: 0x1700181B RID: 6171
		// (get) Token: 0x06003FB3 RID: 16307 RVA: 0x00096445 File Offset: 0x00094645
		// (set) Token: 0x06003FB4 RID: 16308 RVA: 0x0009644D File Offset: 0x0009464D
		[XmlElement(Order = 5)]
		public CT_Border bar
		{
			get
			{
				return this.barField;
			}
			set
			{
				this.barField = value;
			}
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x00096456 File Offset: 0x00094656
		public bool IsSetTop()
		{
			return this.topField != null && this.topField.val != ST_Border.none && this.topField.val != ST_Border.nil;
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x00096481 File Offset: 0x00094681
		public CT_Border AddNewTop()
		{
			if (this.topField == null)
			{
				this.topField = new CT_Border();
			}
			return this.topField;
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x0009649C File Offset: 0x0009469C
		public void UnsetTop()
		{
			this.topField = new CT_Border();
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x000964A9 File Offset: 0x000946A9
		public bool IsSetBottom()
		{
			return this.bottomField != null && this.bottomField.val != ST_Border.none && this.bottomField.val != ST_Border.nil;
		}

		// Token: 0x06003FB9 RID: 16313 RVA: 0x000964D4 File Offset: 0x000946D4
		public CT_Border AddNewBottom()
		{
			if (this.bottomField == null)
			{
				this.bottomField = new CT_Border();
			}
			return this.bottomField;
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x000964EF File Offset: 0x000946EF
		public void UnsetBottom()
		{
			this.bottomField = null;
		}

		// Token: 0x06003FBB RID: 16315 RVA: 0x000964F8 File Offset: 0x000946F8
		public bool IsSetRight()
		{
			return this.rightField != null && this.rightField.val != ST_Border.none && this.rightField.val != ST_Border.nil;
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x00096523 File Offset: 0x00094723
		public void UnsetRight()
		{
			this.rightField = null;
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x0009652C File Offset: 0x0009472C
		public CT_Border AddNewRight()
		{
			if (this.rightField == null)
			{
				this.rightField = new CT_Border();
			}
			return this.rightField;
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x00096547 File Offset: 0x00094747
		public bool IsSetBetween()
		{
			return this.betweenField != null && this.betweenField.val != ST_Border.none && this.betweenField.val != ST_Border.nil;
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x00096572 File Offset: 0x00094772
		public CT_Border AddNewBetween()
		{
			if (this.betweenField == null)
			{
				this.betweenField = new CT_Border();
			}
			return this.betweenField;
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x0009658D File Offset: 0x0009478D
		public void UnsetBetween()
		{
			this.betweenField = null;
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x00096596 File Offset: 0x00094796
		public bool IsSetLeft()
		{
			return this.leftField != null && this.leftField.val != ST_Border.none && this.leftField.val != ST_Border.nil;
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x000965C1 File Offset: 0x000947C1
		public CT_Border AddNewLeft()
		{
			if (this.leftField == null)
			{
				this.leftField = new CT_Border();
			}
			return this.leftField;
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x000965DC File Offset: 0x000947DC
		public void UnsetLeft()
		{
			this.leftField = null;
		}

		// Token: 0x0400289D RID: 10397
		private CT_Border topField;

		// Token: 0x0400289E RID: 10398
		private CT_Border leftField;

		// Token: 0x0400289F RID: 10399
		private CT_Border bottomField;

		// Token: 0x040028A0 RID: 10400
		private CT_Border rightField;

		// Token: 0x040028A1 RID: 10401
		private CT_Border betweenField;

		// Token: 0x040028A2 RID: 10402
		private CT_Border barField;
	}
}
