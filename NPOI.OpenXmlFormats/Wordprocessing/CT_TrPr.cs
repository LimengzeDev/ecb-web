using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200066D RID: 1645
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TrPr : CT_TrPrBase
	{
		// Token: 0x0600457C RID: 17788 RVA: 0x000A7B78 File Offset: 0x000A5D78
		public new static CT_TrPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TrPr ct_TrPr = new CT_TrPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ins")
				{
					ct_TrPr.ins = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_TrPr.del = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "trPrChange")
				{
					ct_TrPr.trPrChange = CT_TrPrChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gridBefore")
				{
					ct_TrPr.Items.Add(CT_DecimalNumber.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.gridBefore);
				}
				else if (xmlNode.LocalName == "cantSplit")
				{
					ct_TrPr.Items.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.cantSplit);
				}
				else if (xmlNode.LocalName == "cnfStyle")
				{
					ct_TrPr.Items.Add(CT_Cnf.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.cnfStyle);
				}
				else if (xmlNode.LocalName == "divId")
				{
					ct_TrPr.Items.Add(CT_DecimalNumber.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.divId);
				}
				else if (xmlNode.LocalName == "gridAfter")
				{
					ct_TrPr.Items.Add(CT_DecimalNumber.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.gridAfter);
				}
				else if (xmlNode.LocalName == "trHeight")
				{
					ct_TrPr.Items.Add(CT_Height.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.trHeight);
				}
				else if (xmlNode.LocalName == "hidden")
				{
					ct_TrPr.Items.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.hidden);
				}
				else if (xmlNode.LocalName == "tblCellSpacing")
				{
					ct_TrPr.Items.Add(CT_TblWidth.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.tblCellSpacing);
				}
				else if (xmlNode.LocalName == "tblHeader")
				{
					ct_TrPr.Items.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.tblHeader);
				}
				else if (xmlNode.LocalName == "jc")
				{
					ct_TrPr.Items.Add(CT_Jc.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.jc);
				}
				else if (xmlNode.LocalName == "wAfter")
				{
					ct_TrPr.Items.Add(CT_TblWidth.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.wAfter);
				}
				else if (xmlNode.LocalName == "wBefore")
				{
					ct_TrPr.Items.Add(CT_TblWidth.Parse(xmlNode, namespaceManager));
					ct_TrPr.ItemsElementName.Add(ItemsChoiceType2.wBefore);
				}
			}
			return ct_TrPr;
		}

		// Token: 0x0600457D RID: 17789 RVA: 0x000A7ED4 File Offset: 0x000A60D4
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.ins != null)
			{
				this.ins.Write(sw, "ins");
			}
			if (this.del != null)
			{
				this.del.Write(sw, "del");
			}
			if (this.trPrChange != null)
			{
				this.trPrChange.Write(sw, "trPrChange");
			}
			for (int i = 0; i < base.Items.Count; i++)
			{
				object obj = base.Items[i];
				if (obj is CT_DecimalNumber && base.ItemsElementName[i] == ItemsChoiceType2.gridBefore)
				{
					((CT_DecimalNumber)obj).Write(sw, "gridBefore");
				}
				else if (obj is CT_OnOff && base.ItemsElementName[i] == ItemsChoiceType2.cantSplit)
				{
					((CT_OnOff)obj).Write(sw, "cantSplit");
				}
				else if (obj is CT_Cnf && base.ItemsElementName[i] == ItemsChoiceType2.cnfStyle)
				{
					((CT_Cnf)obj).Write(sw, "cnfStyle");
				}
				else if (obj is CT_DecimalNumber && base.ItemsElementName[i] == ItemsChoiceType2.divId)
				{
					((CT_DecimalNumber)obj).Write(sw, "divId");
				}
				else if (obj is CT_DecimalNumber && base.ItemsElementName[i] == ItemsChoiceType2.gridAfter)
				{
					((CT_DecimalNumber)obj).Write(sw, "gridAfter");
				}
				else if (obj is CT_Height && base.ItemsElementName[i] == ItemsChoiceType2.trHeight)
				{
					((CT_Height)obj).Write(sw, "trHeight");
				}
				else if (obj is CT_OnOff && base.ItemsElementName[i] == ItemsChoiceType2.hidden)
				{
					((CT_OnOff)obj).Write(sw, "hidden");
				}
				else if (obj is CT_TblWidth && base.ItemsElementName[i] == ItemsChoiceType2.tblCellSpacing)
				{
					((CT_TblWidth)obj).Write(sw, "tblCellSpacing");
				}
				else if (obj is CT_OnOff && base.ItemsElementName[i] == ItemsChoiceType2.tblHeader)
				{
					((CT_OnOff)obj).Write(sw, "tblHeader");
				}
				else if (obj is CT_Jc && base.ItemsElementName[i] == ItemsChoiceType2.jc)
				{
					((CT_Jc)obj).Write(sw, "jc");
				}
				else if (obj is CT_TblWidth && base.ItemsElementName[i] == ItemsChoiceType2.wAfter)
				{
					((CT_TblWidth)obj).Write(sw, "wAfter");
				}
				else if (obj is CT_TblWidth && base.ItemsElementName[i] == ItemsChoiceType2.wBefore)
				{
					((CT_TblWidth)obj).Write(sw, "wBefore");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A5A RID: 6746
		// (get) Token: 0x0600457E RID: 17790 RVA: 0x000A8192 File Offset: 0x000A6392
		// (set) Token: 0x0600457F RID: 17791 RVA: 0x000A819A File Offset: 0x000A639A
		[XmlElement(Order = 0)]
		public CT_TrackChange ins
		{
			get
			{
				return this.insField;
			}
			set
			{
				this.insField = value;
			}
		}

		// Token: 0x17001A5B RID: 6747
		// (get) Token: 0x06004580 RID: 17792 RVA: 0x000A81A3 File Offset: 0x000A63A3
		// (set) Token: 0x06004581 RID: 17793 RVA: 0x000A81AB File Offset: 0x000A63AB
		[XmlElement(Order = 1)]
		public CT_TrackChange del
		{
			get
			{
				return this.delField;
			}
			set
			{
				this.delField = value;
			}
		}

		// Token: 0x17001A5C RID: 6748
		// (get) Token: 0x06004582 RID: 17794 RVA: 0x000A81B4 File Offset: 0x000A63B4
		// (set) Token: 0x06004583 RID: 17795 RVA: 0x000A81BC File Offset: 0x000A63BC
		[XmlElement(Order = 2)]
		public CT_TrPrChange trPrChange
		{
			get
			{
				return this.trPrChangeField;
			}
			set
			{
				this.trPrChangeField = value;
			}
		}

		// Token: 0x04002BC3 RID: 11203
		private CT_TrackChange insField;

		// Token: 0x04002BC4 RID: 11204
		private CT_TrackChange delField;

		// Token: 0x04002BC5 RID: 11205
		private CT_TrPrChange trPrChangeField;
	}
}
