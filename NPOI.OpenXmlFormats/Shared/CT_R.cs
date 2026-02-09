using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Dml.WordProcessing;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B7 RID: 439
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_R
	{
		// Token: 0x06001054 RID: 4180 RVA: 0x00023BE7 File Offset: 0x00021DE7
		public CT_R()
		{
			this.itemsElementNameField = new List<ItemsChoiceType6>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x00023C05 File Offset: 0x00021E05
		// (set) Token: 0x06001056 RID: 4182 RVA: 0x00023C0D File Offset: 0x00021E0D
		[XmlElement(Order = 0)]
		public CT_RPR rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x00023C16 File Offset: 0x00021E16
		// (set) Token: 0x06001058 RID: 4184 RVA: 0x00023C1E File Offset: 0x00021E1E
		[XmlElement("rPr", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		public CT_RPr rPr1
		{
			get
			{
				return this.rPr1Field;
			}
			set
			{
				this.rPr1Field = value;
			}
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00023C28 File Offset: 0x00021E28
		public static CT_R Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_R ct_R = new CT_R();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "endnoteReference")
				{
					ct_R.Items.Add(CT_FtnEdnRef.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.endnoteReference);
				}
				else if (xmlNode.LocalName == "drawing")
				{
					ct_R.Items.Add(CT_Drawing.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.drawing);
				}
				else if (xmlNode.LocalName == "tab")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.tab);
				}
				else if (xmlNode.LocalName == "dayLong")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.dayLong);
				}
				else if (xmlNode.LocalName == "t")
				{
					ct_R.Items.Add(CT_Text1.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.t);
				}
				else if (xmlNode.LocalName == "dayShort")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.dayShort);
				}
				else if (xmlNode.LocalName == "annotationRef")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.annotationRef);
				}
				else if (xmlNode.LocalName == "endnoteRef")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.endnoteRef);
				}
				else if (xmlNode.LocalName == "fldChar")
				{
					ct_R.Items.Add(CT_FldChar.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.fldChar);
				}
				else if (xmlNode.LocalName == "lastRenderedPageBreak")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.lastRenderedPageBreak);
				}
				else if (xmlNode.LocalName == "footnoteReference")
				{
					ct_R.Items.Add(CT_FtnEdnRef.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.footnoteReference);
				}
				else if (xmlNode.LocalName == "delInstrText")
				{
					ct_R.Items.Add(CT_Text.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.delInstrText);
				}
				else if (xmlNode.LocalName == "delText")
				{
					ct_R.Items.Add(CT_Text.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.delText);
				}
				else if (xmlNode.LocalName == "commentReference")
				{
					ct_R.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.commentReference);
				}
				else if (xmlNode.LocalName == "monthLong")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.monthLong);
				}
				else if (xmlNode.LocalName == "monthShort")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.monthShort);
				}
				else if (xmlNode.LocalName == "continuationSeparator")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.continuationSeparator);
				}
				else if (xmlNode.LocalName == "cr")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.cr);
				}
				else if (xmlNode.LocalName == "noBreakHyphen")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.noBreakHyphen);
				}
				else if (xmlNode.LocalName == "object")
				{
					ct_R.Items.Add(CT_Object.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.@object);
				}
				else if (xmlNode.LocalName == "br")
				{
					ct_R.Items.Add(CT_Br.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.br);
				}
				else if (xmlNode.LocalName == "pgNum")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.pgNum);
				}
				else if (xmlNode.LocalName == "pict")
				{
					ct_R.Items.Add(CT_Picture.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.pict);
				}
				else if (xmlNode.LocalName == "ptab")
				{
					ct_R.Items.Add(CT_PTab.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.ptab);
				}
				else if (xmlNode.LocalName == "ruby")
				{
					ct_R.Items.Add(CT_Ruby.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.ruby);
				}
				else if (xmlNode.LocalName == "separator")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.separator);
				}
				else if (xmlNode.LocalName == "softHyphen")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.softHyphen);
				}
				else if (xmlNode.LocalName == "sym")
				{
					ct_R.Items.Add(CT_Sym.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.sym);
				}
				else if (xmlNode.LocalName == "t")
				{
					ct_R.Items.Add(CT_Text1.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.t);
				}
				else if (xmlNode.LocalName == "yearLong")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.yearLong);
				}
				else if (xmlNode.LocalName == "yearShort")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.yearShort);
				}
				else if (xmlNode.LocalName == "instrText")
				{
					ct_R.Items.Add(CT_Text.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(ItemsChoiceType6.instrText);
				}
				else if (xmlNode.LocalName == "footnoteRef")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(ItemsChoiceType6.footnoteRef);
				}
				else if (xmlNode.LocalName == "rPr" && xmlNode.Prefix == "m")
				{
					ct_R.rPr = CT_RPR.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rPr" && xmlNode.Prefix == "w")
				{
					ct_R.rPr1 = CT_RPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_R;
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x000243E4 File Offset: 0x000225E4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			if (this.rPr1 != null)
			{
				this.rPr1.Write(sw, "rPr");
			}
			for (int i = 0; i < this.Items.Count; i++)
			{
				object obj = this.Items[i];
				ItemsChoiceType6 itemsChoiceType = this.ItemsElementName[i];
				if (obj is CT_FtnEdnRef && itemsChoiceType == ItemsChoiceType6.endnoteReference)
				{
					((CT_FtnEdnRef)obj).Write(sw, "endnoteReference");
				}
				else if (obj is CT_Drawing)
				{
					((CT_Drawing)obj).Write(sw, "drawing");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.tab)
				{
					sw.Write("<tab/>");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.dayLong)
				{
					sw.Write("<dayLong/>");
				}
				else if (obj is CT_Text1 && itemsChoiceType == ItemsChoiceType6.t)
				{
					((CT_Text1)obj).Write(sw, "t");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.dayShort)
				{
					sw.Write("<dayShort/>");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.annotationRef)
				{
					sw.Write("<annotationRef/>");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.endnoteRef)
				{
					sw.Write("<endnoteRef/>");
				}
				else if (obj is CT_FldChar)
				{
					((CT_FldChar)obj).Write(sw, "fldChar");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.lastRenderedPageBreak)
				{
					sw.Write("<lastRenderedPageBreak/>");
				}
				else if (obj is CT_FtnEdnRef && itemsChoiceType == ItemsChoiceType6.footnoteReference)
				{
					((CT_FtnEdnRef)obj).Write(sw, "footnoteReference");
				}
				else if (obj is CT_Text && itemsChoiceType == ItemsChoiceType6.delInstrText)
				{
					((CT_Text)obj).Write(sw, "delInstrText");
				}
				else if (obj is CT_Text && itemsChoiceType == ItemsChoiceType6.delText)
				{
					((CT_Text)obj).Write(sw, "delText");
				}
				else if (obj is CT_Markup && itemsChoiceType == ItemsChoiceType6.commentReference)
				{
					((CT_Markup)obj).Write(sw, "commentReference");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.monthLong)
				{
					sw.Write("<monthLong/>");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.monthShort)
				{
					sw.Write("<monthShort/>");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.continuationSeparator)
				{
					sw.Write("<continuationSeparator/>");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.cr)
				{
					sw.Write("<cr/>");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.noBreakHyphen)
				{
					sw.Write("<noBreakHyphen/>");
				}
				else if (obj is CT_Object)
				{
					((CT_Object)obj).Write(sw, "object");
				}
				else if (obj is CT_Br)
				{
					((CT_Br)obj).Write(sw, "br");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.pgNum)
				{
					sw.Write("<pgNum/>");
				}
				else if (obj is CT_Picture)
				{
					((CT_Picture)obj).Write(sw, "pict");
				}
				else if (obj is CT_PTab)
				{
					((CT_PTab)obj).Write(sw, "ptab");
				}
				else if (obj is CT_Ruby)
				{
					((CT_Ruby)obj).Write(sw, "ruby");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.separator)
				{
					sw.Write("<separator/>");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.softHyphen)
				{
					sw.Write("<softHyphen/>");
				}
				else if (obj is CT_Sym)
				{
					((CT_Sym)obj).Write(sw, "sym");
				}
				else if (obj is CT_Text && itemsChoiceType == ItemsChoiceType6.t)
				{
					((CT_Text)obj).Write(sw, "t");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.yearLong)
				{
					sw.Write("<yearLong/>");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.yearShort)
				{
					sw.Write("<yearShort/>");
				}
				else if (obj is CT_Text && itemsChoiceType == ItemsChoiceType6.instrText)
				{
					((CT_Text)obj).Write(sw, "instrText");
				}
				else if (obj is CT_Empty && itemsChoiceType == ItemsChoiceType6.footnoteRef)
				{
					sw.Write("<footnoteRef/>");
				}
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x0002485F File Offset: 0x00022A5F
		// (set) Token: 0x0600105C RID: 4188 RVA: 0x00024867 File Offset: 0x00022A67
		[XmlElement("softHyphen", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("sym", typeof(CT_Sym), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("t", typeof(CT_Text), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("tab", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("yearLong", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("yearShort", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("t", typeof(CT_Text1), Order = 2)]
		[XmlElement("annotationRef", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("br", typeof(CT_Br), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("commentReference", typeof(CT_Markup), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("continuationSeparator", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("cr", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("dayLong", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("dayShort", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("delInstrText", typeof(CT_Text), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("delText", typeof(CT_Text), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("drawing", typeof(CT_Drawing), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("endnoteRef", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("endnoteReference", typeof(CT_FtnEdnRef), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("fldChar", typeof(CT_FldChar), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("footnoteRef", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("footnoteReference", typeof(CT_FtnEdnRef), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("instrText", typeof(CT_Text), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("lastRenderedPageBreak", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("monthLong", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("monthShort", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("noBreakHyphen", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("object", typeof(CT_Object), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("pgNum", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("pict", typeof(CT_Picture), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("ptab", typeof(CT_PTab), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("ruby", typeof(CT_Ruby), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		[XmlElement("separator", typeof(CT_Empty), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 2)]
		public ArrayList Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x00024870 File Offset: 0x00022A70
		// (set) Token: 0x0600105E RID: 4190 RVA: 0x00024878 File Offset: 0x00022A78
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 3)]
		public List<ItemsChoiceType6> ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = value;
			}
		}

		// Token: 0x04000915 RID: 2325
		private CT_RPR rPrField;

		// Token: 0x04000916 RID: 2326
		private CT_RPr rPr1Field;

		// Token: 0x04000917 RID: 2327
		private ArrayList itemsField;

		// Token: 0x04000918 RID: 2328
		private List<ItemsChoiceType6> itemsElementNameField;
	}
}
