using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A6 RID: 934
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Style
	{
		// Token: 0x0600253E RID: 9534 RVA: 0x00064C90 File Offset: 0x00062E90
		public static CT_Style Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Style ct_Style = new CT_Style();
			if (node.Attributes["w:type"] != null)
			{
				ct_Style.type = (ST_StyleType)Enum.Parse(typeof(ST_StyleType), node.Attributes["w:type"].Value);
			}
			ct_Style.styleId = XmlHelper.ReadString(node.Attributes["w:styleId"]);
			if (node.Attributes["w:default"] != null)
			{
				ct_Style.@default = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:default"].Value);
			}
			if (node.Attributes["w:customStyle"] != null)
			{
				ct_Style.customStyle = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:customStyle"].Value);
			}
			ct_Style.tblStylePr = new List<CT_TblStylePr>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "name")
				{
					ct_Style.name = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "aliases")
				{
					ct_Style.aliases = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "basedOn")
				{
					ct_Style.basedOn = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "next")
				{
					ct_Style.next = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "link")
				{
					ct_Style.link = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoRedefine")
				{
					ct_Style.autoRedefine = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hidden")
				{
					ct_Style.hidden = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "uiPriority")
				{
					ct_Style.uiPriority = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "semiHidden")
				{
					ct_Style.semiHidden = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "unhideWhenUsed")
				{
					ct_Style.unhideWhenUsed = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "qFormat")
				{
					ct_Style.qFormat = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "locked")
				{
					ct_Style.locked = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "personal")
				{
					ct_Style.personal = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "personalCompose")
				{
					ct_Style.personalCompose = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "personalReply")
				{
					ct_Style.personalReply = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rsid")
				{
					ct_Style.rsid = CT_LongHexNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pPr")
				{
					ct_Style.pPr = CT_PPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rPr")
				{
					ct_Style.rPr = CT_RPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblPr")
				{
					ct_Style.tblPr = CT_TblPrBase.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "trPr")
				{
					ct_Style.trPr = CT_TrPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcPr")
				{
					ct_Style.tcPr = CT_TcPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblStylePr")
				{
					ct_Style.tblStylePr.Add(CT_TblStylePr.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Style;
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x000650F8 File Offset: 0x000632F8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:type", this.type.ToString());
			if (this.@default != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:default", this.@default.ToString());
			}
			if (this.customStyle == ST_OnOff.on)
			{
				XmlHelper.WriteAttribute(sw, "w:customStyle", "1");
			}
			XmlHelper.WriteAttribute(sw, "w:styleId", this.styleId);
			sw.Write(">");
			if (this.name != null)
			{
				this.name.Write(sw, "name");
			}
			if (this.aliases != null)
			{
				this.aliases.Write(sw, "aliases");
			}
			if (this.basedOn != null)
			{
				this.basedOn.Write(sw, "basedOn");
			}
			if (this.next != null)
			{
				this.next.Write(sw, "next");
			}
			if (this.link != null)
			{
				this.link.Write(sw, "link");
			}
			if (this.autoRedefine != null)
			{
				this.autoRedefine.Write(sw, "autoRedefine");
			}
			if (this.hidden != null)
			{
				this.hidden.Write(sw, "hidden");
			}
			if (this.uiPriority != null)
			{
				this.uiPriority.Write(sw, "uiPriority");
			}
			if (this.semiHidden != null)
			{
				this.semiHidden.Write(sw, "semiHidden");
			}
			if (this.unhideWhenUsed != null)
			{
				this.unhideWhenUsed.Write(sw, "unhideWhenUsed");
			}
			if (this.qFormat != null)
			{
				this.qFormat.Write(sw, "qFormat");
			}
			if (this.locked != null)
			{
				this.locked.Write(sw, "locked");
			}
			if (this.personal != null)
			{
				this.personal.Write(sw, "personal");
			}
			if (this.personalCompose != null)
			{
				this.personalCompose.Write(sw, "personalCompose");
			}
			if (this.personalReply != null)
			{
				this.personalReply.Write(sw, "personalReply");
			}
			if (this.rsid != null)
			{
				this.rsid.Write(sw, "rsid");
			}
			if (this.pPr != null)
			{
				this.pPr.Write(sw, "pPr");
			}
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			if (this.tblPr != null)
			{
				this.tblPr.Write(sw, "tblPr");
			}
			if (this.trPr != null)
			{
				this.trPr.Write(sw, "trPr");
			}
			if (this.tcPr != null)
			{
				this.tcPr.Write(sw, "tcPr");
			}
			if (this.tblStylePr != null)
			{
				foreach (CT_TblStylePr ct_TblStylePr in this.tblStylePr)
				{
					ct_TblStylePr.Write(sw, "tblStylePr");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06002540 RID: 9536 RVA: 0x000653FC File Offset: 0x000635FC
		// (set) Token: 0x06002541 RID: 9537 RVA: 0x00065404 File Offset: 0x00063604
		[XmlElement(Order = 0)]
		public CT_String name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06002542 RID: 9538 RVA: 0x0006540D File Offset: 0x0006360D
		// (set) Token: 0x06002543 RID: 9539 RVA: 0x00065415 File Offset: 0x00063615
		[XmlElement(Order = 1)]
		public CT_String aliases
		{
			get
			{
				return this.aliasesField;
			}
			set
			{
				this.aliasesField = value;
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06002544 RID: 9540 RVA: 0x0006541E File Offset: 0x0006361E
		// (set) Token: 0x06002545 RID: 9541 RVA: 0x00065426 File Offset: 0x00063626
		[XmlElement(Order = 2)]
		public CT_String basedOn
		{
			get
			{
				return this.basedOnField;
			}
			set
			{
				this.basedOnField = value;
			}
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06002546 RID: 9542 RVA: 0x0006542F File Offset: 0x0006362F
		// (set) Token: 0x06002547 RID: 9543 RVA: 0x00065437 File Offset: 0x00063637
		[XmlElement(Order = 3)]
		public CT_String next
		{
			get
			{
				return this.nextField;
			}
			set
			{
				this.nextField = value;
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x00065440 File Offset: 0x00063640
		// (set) Token: 0x06002549 RID: 9545 RVA: 0x00065448 File Offset: 0x00063648
		[XmlElement(Order = 4)]
		public CT_String link
		{
			get
			{
				return this.linkField;
			}
			set
			{
				this.linkField = value;
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x0600254A RID: 9546 RVA: 0x00065451 File Offset: 0x00063651
		// (set) Token: 0x0600254B RID: 9547 RVA: 0x00065459 File Offset: 0x00063659
		[XmlElement(Order = 5)]
		public CT_OnOff autoRedefine
		{
			get
			{
				return this.autoRedefineField;
			}
			set
			{
				this.autoRedefineField = value;
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x00065462 File Offset: 0x00063662
		// (set) Token: 0x0600254D RID: 9549 RVA: 0x0006546A File Offset: 0x0006366A
		[XmlElement(Order = 6)]
		public CT_OnOff hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x0600254E RID: 9550 RVA: 0x00065473 File Offset: 0x00063673
		// (set) Token: 0x0600254F RID: 9551 RVA: 0x0006547B File Offset: 0x0006367B
		[XmlElement(Order = 7)]
		public CT_DecimalNumber uiPriority
		{
			get
			{
				return this.uiPriorityField;
			}
			set
			{
				this.uiPriorityField = value;
			}
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x00065484 File Offset: 0x00063684
		// (set) Token: 0x06002551 RID: 9553 RVA: 0x0006548C File Offset: 0x0006368C
		[XmlElement(Order = 8)]
		public CT_OnOff semiHidden
		{
			get
			{
				return this.semiHiddenField;
			}
			set
			{
				this.semiHiddenField = value;
			}
		}

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x00065495 File Offset: 0x00063695
		// (set) Token: 0x06002553 RID: 9555 RVA: 0x0006549D File Offset: 0x0006369D
		[XmlElement(Order = 9)]
		public CT_OnOff unhideWhenUsed
		{
			get
			{
				return this.unhideWhenUsedField;
			}
			set
			{
				this.unhideWhenUsedField = value;
			}
		}

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06002554 RID: 9556 RVA: 0x000654A6 File Offset: 0x000636A6
		// (set) Token: 0x06002555 RID: 9557 RVA: 0x000654AE File Offset: 0x000636AE
		[XmlElement(Order = 10)]
		public CT_OnOff qFormat
		{
			get
			{
				return this.qFormatField;
			}
			set
			{
				this.qFormatField = value;
			}
		}

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06002556 RID: 9558 RVA: 0x000654B7 File Offset: 0x000636B7
		// (set) Token: 0x06002557 RID: 9559 RVA: 0x000654BF File Offset: 0x000636BF
		[XmlElement(Order = 11)]
		public CT_OnOff locked
		{
			get
			{
				return this.lockedField;
			}
			set
			{
				this.lockedField = value;
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x000654C8 File Offset: 0x000636C8
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x000654D0 File Offset: 0x000636D0
		[XmlElement(Order = 12)]
		public CT_OnOff personal
		{
			get
			{
				return this.personalField;
			}
			set
			{
				this.personalField = value;
			}
		}

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x000654D9 File Offset: 0x000636D9
		// (set) Token: 0x0600255B RID: 9563 RVA: 0x000654E1 File Offset: 0x000636E1
		[XmlElement(Order = 13)]
		public CT_OnOff personalCompose
		{
			get
			{
				return this.personalComposeField;
			}
			set
			{
				this.personalComposeField = value;
			}
		}

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x0600255C RID: 9564 RVA: 0x000654EA File Offset: 0x000636EA
		// (set) Token: 0x0600255D RID: 9565 RVA: 0x000654F2 File Offset: 0x000636F2
		[XmlElement(Order = 14)]
		public CT_OnOff personalReply
		{
			get
			{
				return this.personalReplyField;
			}
			set
			{
				this.personalReplyField = value;
			}
		}

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x0600255E RID: 9566 RVA: 0x000654FB File Offset: 0x000636FB
		// (set) Token: 0x0600255F RID: 9567 RVA: 0x00065503 File Offset: 0x00063703
		[XmlElement(Order = 15)]
		public CT_LongHexNumber rsid
		{
			get
			{
				return this.rsidField;
			}
			set
			{
				this.rsidField = value;
			}
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06002560 RID: 9568 RVA: 0x0006550C File Offset: 0x0006370C
		// (set) Token: 0x06002561 RID: 9569 RVA: 0x00065514 File Offset: 0x00063714
		[XmlElement(Order = 16)]
		public CT_PPr pPr
		{
			get
			{
				return this.pPrField;
			}
			set
			{
				this.pPrField = value;
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06002562 RID: 9570 RVA: 0x0006551D File Offset: 0x0006371D
		// (set) Token: 0x06002563 RID: 9571 RVA: 0x00065525 File Offset: 0x00063725
		[XmlElement(Order = 17)]
		public CT_RPr rPr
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

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06002564 RID: 9572 RVA: 0x0006552E File Offset: 0x0006372E
		// (set) Token: 0x06002565 RID: 9573 RVA: 0x00065536 File Offset: 0x00063736
		[XmlElement(Order = 18)]
		public CT_TblPrBase tblPr
		{
			get
			{
				return this.tblPrField;
			}
			set
			{
				this.tblPrField = value;
			}
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06002566 RID: 9574 RVA: 0x0006553F File Offset: 0x0006373F
		// (set) Token: 0x06002567 RID: 9575 RVA: 0x00065547 File Offset: 0x00063747
		[XmlElement(Order = 19)]
		public CT_TrPr trPr
		{
			get
			{
				return this.trPrField;
			}
			set
			{
				this.trPrField = value;
			}
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06002568 RID: 9576 RVA: 0x00065550 File Offset: 0x00063750
		// (set) Token: 0x06002569 RID: 9577 RVA: 0x00065558 File Offset: 0x00063758
		[XmlElement(Order = 20)]
		public CT_TcPr tcPr
		{
			get
			{
				return this.tcPrField;
			}
			set
			{
				this.tcPrField = value;
			}
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x0600256A RID: 9578 RVA: 0x00065561 File Offset: 0x00063761
		// (set) Token: 0x0600256B RID: 9579 RVA: 0x00065569 File Offset: 0x00063769
		[XmlElement("tblStylePr", Order = 21)]
		public List<CT_TblStylePr> tblStylePr
		{
			get
			{
				return this.tblStylePrField;
			}
			set
			{
				this.tblStylePrField = value;
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x0600256C RID: 9580 RVA: 0x00065572 File Offset: 0x00063772
		// (set) Token: 0x0600256D RID: 9581 RVA: 0x0006557A File Offset: 0x0006377A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_StyleType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x0600256E RID: 9582 RVA: 0x00065583 File Offset: 0x00063783
		// (set) Token: 0x0600256F RID: 9583 RVA: 0x0006558B File Offset: 0x0006378B
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06002570 RID: 9584 RVA: 0x00065594 File Offset: 0x00063794
		// (set) Token: 0x06002571 RID: 9585 RVA: 0x0006559C File Offset: 0x0006379C
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string styleId
		{
			get
			{
				return this.styleIdField;
			}
			set
			{
				this.styleIdField = value;
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06002572 RID: 9586 RVA: 0x000655A5 File Offset: 0x000637A5
		// (set) Token: 0x06002573 RID: 9587 RVA: 0x000655AD File Offset: 0x000637AD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff @default
		{
			get
			{
				return this.defaultField;
			}
			set
			{
				this.defaultField = value;
			}
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06002574 RID: 9588 RVA: 0x000655B6 File Offset: 0x000637B6
		// (set) Token: 0x06002575 RID: 9589 RVA: 0x000655BE File Offset: 0x000637BE
		[XmlIgnore]
		public bool defaultSpecified
		{
			get
			{
				return this.defaultFieldSpecified;
			}
			set
			{
				this.defaultFieldSpecified = value;
			}
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06002576 RID: 9590 RVA: 0x000655C7 File Offset: 0x000637C7
		// (set) Token: 0x06002577 RID: 9591 RVA: 0x000655CF File Offset: 0x000637CF
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff customStyle
		{
			get
			{
				return this.customStyleField;
			}
			set
			{
				this.customStyleField = value;
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06002578 RID: 9592 RVA: 0x000655D8 File Offset: 0x000637D8
		// (set) Token: 0x06002579 RID: 9593 RVA: 0x000655E0 File Offset: 0x000637E0
		[XmlIgnore]
		public bool customStyleSpecified
		{
			get
			{
				return this.customStyleFieldSpecified;
			}
			set
			{
				this.customStyleFieldSpecified = value;
			}
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x000655E9 File Offset: 0x000637E9
		public bool IsSetName()
		{
			return this.name != null;
		}

		// Token: 0x0400161D RID: 5661
		private CT_String nameField;

		// Token: 0x0400161E RID: 5662
		private CT_String aliasesField;

		// Token: 0x0400161F RID: 5663
		private CT_String basedOnField;

		// Token: 0x04001620 RID: 5664
		private CT_String nextField;

		// Token: 0x04001621 RID: 5665
		private CT_String linkField;

		// Token: 0x04001622 RID: 5666
		private CT_OnOff autoRedefineField;

		// Token: 0x04001623 RID: 5667
		private CT_OnOff hiddenField;

		// Token: 0x04001624 RID: 5668
		private CT_DecimalNumber uiPriorityField;

		// Token: 0x04001625 RID: 5669
		private CT_OnOff semiHiddenField;

		// Token: 0x04001626 RID: 5670
		private CT_OnOff unhideWhenUsedField;

		// Token: 0x04001627 RID: 5671
		private CT_OnOff qFormatField;

		// Token: 0x04001628 RID: 5672
		private CT_OnOff lockedField;

		// Token: 0x04001629 RID: 5673
		private CT_OnOff personalField;

		// Token: 0x0400162A RID: 5674
		private CT_OnOff personalComposeField;

		// Token: 0x0400162B RID: 5675
		private CT_OnOff personalReplyField;

		// Token: 0x0400162C RID: 5676
		private CT_LongHexNumber rsidField;

		// Token: 0x0400162D RID: 5677
		private CT_PPr pPrField;

		// Token: 0x0400162E RID: 5678
		private CT_RPr rPrField;

		// Token: 0x0400162F RID: 5679
		private CT_TblPrBase tblPrField;

		// Token: 0x04001630 RID: 5680
		private CT_TrPr trPrField;

		// Token: 0x04001631 RID: 5681
		private CT_TcPr tcPrField;

		// Token: 0x04001632 RID: 5682
		private List<CT_TblStylePr> tblStylePrField;

		// Token: 0x04001633 RID: 5683
		private ST_StyleType typeField;

		// Token: 0x04001634 RID: 5684
		private bool typeFieldSpecified;

		// Token: 0x04001635 RID: 5685
		private string styleIdField;

		// Token: 0x04001636 RID: 5686
		private ST_OnOff defaultField;

		// Token: 0x04001637 RID: 5687
		private bool defaultFieldSpecified;

		// Token: 0x04001638 RID: 5688
		private ST_OnOff customStyleField;

		// Token: 0x04001639 RID: 5689
		private bool customStyleFieldSpecified;
	}
}
