using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000321 RID: 801
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_PageMar
	{
		// Token: 0x060021CD RID: 8653 RVA: 0x00054308 File Offset: 0x00052508
		public static CT_PageMar Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_PageMar
			{
				top = XmlHelper.ReadString(node.Attributes["w:top"]),
				right = XmlHelper.ReadULong(node.Attributes["w:right"]),
				bottom = XmlHelper.ReadString(node.Attributes["w:bottom"]),
				left = XmlHelper.ReadULong(node.Attributes["w:left"]),
				header = XmlHelper.ReadULong(node.Attributes["w:header"]),
				footer = XmlHelper.ReadULong(node.Attributes["w:footer"]),
				gutter = XmlHelper.ReadULong(node.Attributes["w:gutter"])
			};
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x000543E0 File Offset: 0x000525E0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:top", this.top);
			XmlHelper.WriteAttribute(sw, "w:right", this.right);
			XmlHelper.WriteAttribute(sw, "w:bottom", this.bottom);
			XmlHelper.WriteAttribute(sw, "w:left", this.left);
			XmlHelper.WriteAttribute(sw, "w:header", this.header);
			XmlHelper.WriteAttribute(sw, "w:footer", this.footer);
			XmlHelper.WriteAttribute(sw, "w:gutter", this.gutter);
			sw.Write("/>");
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x0005448A File Offset: 0x0005268A
		// (set) Token: 0x060021D0 RID: 8656 RVA: 0x00054492 File Offset: 0x00052692
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string top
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

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060021D1 RID: 8657 RVA: 0x0005449B File Offset: 0x0005269B
		// (set) Token: 0x060021D2 RID: 8658 RVA: 0x000544A3 File Offset: 0x000526A3
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong right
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

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x060021D3 RID: 8659 RVA: 0x000544AC File Offset: 0x000526AC
		// (set) Token: 0x060021D4 RID: 8660 RVA: 0x000544B4 File Offset: 0x000526B4
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string bottom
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

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x060021D5 RID: 8661 RVA: 0x000544BD File Offset: 0x000526BD
		// (set) Token: 0x060021D6 RID: 8662 RVA: 0x000544C5 File Offset: 0x000526C5
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong left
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

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x060021D7 RID: 8663 RVA: 0x000544CE File Offset: 0x000526CE
		// (set) Token: 0x060021D8 RID: 8664 RVA: 0x000544D6 File Offset: 0x000526D6
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong header
		{
			get
			{
				return this.headerField;
			}
			set
			{
				this.headerField = value;
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x060021D9 RID: 8665 RVA: 0x000544DF File Offset: 0x000526DF
		// (set) Token: 0x060021DA RID: 8666 RVA: 0x000544E7 File Offset: 0x000526E7
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong footer
		{
			get
			{
				return this.footerField;
			}
			set
			{
				this.footerField = value;
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x060021DB RID: 8667 RVA: 0x000544F0 File Offset: 0x000526F0
		// (set) Token: 0x060021DC RID: 8668 RVA: 0x000544F8 File Offset: 0x000526F8
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong gutter
		{
			get
			{
				return this.gutterField;
			}
			set
			{
				this.gutterField = value;
			}
		}

		// Token: 0x040012B0 RID: 4784
		private string topField;

		// Token: 0x040012B1 RID: 4785
		private ulong rightField;

		// Token: 0x040012B2 RID: 4786
		private string bottomField;

		// Token: 0x040012B3 RID: 4787
		private ulong leftField;

		// Token: 0x040012B4 RID: 4788
		private ulong headerField;

		// Token: 0x040012B5 RID: 4789
		private ulong footerField;

		// Token: 0x040012B6 RID: 4790
		private ulong gutterField;
	}
}
