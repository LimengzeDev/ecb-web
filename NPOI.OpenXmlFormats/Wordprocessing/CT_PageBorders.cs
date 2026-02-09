using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000323 RID: 803
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PageBorders
	{
		// Token: 0x060021E6 RID: 8678 RVA: 0x000545EC File Offset: 0x000527EC
		public static CT_PageBorders Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PageBorders ct_PageBorders = new CT_PageBorders();
			if (node.Attributes["w:zOrder"] != null)
			{
				ct_PageBorders.zOrder = (ST_PageBorderZOrder)Enum.Parse(typeof(ST_PageBorderZOrder), node.Attributes["w:zOrder"].Value);
			}
			if (node.Attributes["w:display"] != null)
			{
				ct_PageBorders.display = (ST_PageBorderDisplay)Enum.Parse(typeof(ST_PageBorderDisplay), node.Attributes["w:display"].Value);
			}
			if (node.Attributes["w:offsetFrom"] != null)
			{
				ct_PageBorders.offsetFrom = (ST_PageBorderOffset)Enum.Parse(typeof(ST_PageBorderOffset), node.Attributes["w:offsetFrom"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "top")
				{
					ct_PageBorders.top = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "left")
				{
					ct_PageBorders.left = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bottom")
				{
					ct_PageBorders.bottom = CT_Border.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "right")
				{
					ct_PageBorders.right = CT_Border.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PageBorders;
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x00054798 File Offset: 0x00052998
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:zOrder", this.zOrder.ToString());
			XmlHelper.WriteAttribute(sw, "w:display", this.display.ToString());
			XmlHelper.WriteAttribute(sw, "w:offsetFrom", this.offsetFrom.ToString());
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

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x00054887 File Offset: 0x00052A87
		// (set) Token: 0x060021E9 RID: 8681 RVA: 0x0005488F File Offset: 0x00052A8F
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

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x00054898 File Offset: 0x00052A98
		// (set) Token: 0x060021EB RID: 8683 RVA: 0x000548A0 File Offset: 0x00052AA0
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

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x000548A9 File Offset: 0x00052AA9
		// (set) Token: 0x060021ED RID: 8685 RVA: 0x000548B1 File Offset: 0x00052AB1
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

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x000548BA File Offset: 0x00052ABA
		// (set) Token: 0x060021EF RID: 8687 RVA: 0x000548C2 File Offset: 0x00052AC2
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

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x000548CB File Offset: 0x00052ACB
		// (set) Token: 0x060021F1 RID: 8689 RVA: 0x000548D3 File Offset: 0x00052AD3
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_PageBorderZOrder zOrder
		{
			get
			{
				return this.zOrderField;
			}
			set
			{
				this.zOrderField = value;
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x000548DC File Offset: 0x00052ADC
		// (set) Token: 0x060021F3 RID: 8691 RVA: 0x000548E4 File Offset: 0x00052AE4
		[XmlIgnore]
		public bool zOrderSpecified
		{
			get
			{
				return this.zOrderFieldSpecified;
			}
			set
			{
				this.zOrderFieldSpecified = value;
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x060021F4 RID: 8692 RVA: 0x000548ED File Offset: 0x00052AED
		// (set) Token: 0x060021F5 RID: 8693 RVA: 0x000548F5 File Offset: 0x00052AF5
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_PageBorderDisplay display
		{
			get
			{
				return this.displayField;
			}
			set
			{
				this.displayField = value;
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x060021F6 RID: 8694 RVA: 0x000548FE File Offset: 0x00052AFE
		// (set) Token: 0x060021F7 RID: 8695 RVA: 0x00054906 File Offset: 0x00052B06
		[XmlIgnore]
		public bool displaySpecified
		{
			get
			{
				return this.displayFieldSpecified;
			}
			set
			{
				this.displayFieldSpecified = value;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x060021F8 RID: 8696 RVA: 0x0005490F File Offset: 0x00052B0F
		// (set) Token: 0x060021F9 RID: 8697 RVA: 0x00054917 File Offset: 0x00052B17
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_PageBorderOffset offsetFrom
		{
			get
			{
				return this.offsetFromField;
			}
			set
			{
				this.offsetFromField = value;
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x060021FA RID: 8698 RVA: 0x00054920 File Offset: 0x00052B20
		// (set) Token: 0x060021FB RID: 8699 RVA: 0x00054928 File Offset: 0x00052B28
		[XmlIgnore]
		public bool offsetFromSpecified
		{
			get
			{
				return this.offsetFromFieldSpecified;
			}
			set
			{
				this.offsetFromFieldSpecified = value;
			}
		}

		// Token: 0x040012B9 RID: 4793
		private CT_Border topField;

		// Token: 0x040012BA RID: 4794
		private CT_Border leftField;

		// Token: 0x040012BB RID: 4795
		private CT_Border bottomField;

		// Token: 0x040012BC RID: 4796
		private CT_Border rightField;

		// Token: 0x040012BD RID: 4797
		private ST_PageBorderZOrder zOrderField;

		// Token: 0x040012BE RID: 4798
		private bool zOrderFieldSpecified;

		// Token: 0x040012BF RID: 4799
		private ST_PageBorderDisplay displayField;

		// Token: 0x040012C0 RID: 4800
		private bool displayFieldSpecified;

		// Token: 0x040012C1 RID: 4801
		private ST_PageBorderOffset offsetFromField;

		// Token: 0x040012C2 RID: 4802
		private bool offsetFromFieldSpecified;
	}
}
