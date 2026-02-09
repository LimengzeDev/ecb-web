using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001BC RID: 444
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_OMathArg
	{
		// Token: 0x06001076 RID: 4214 RVA: 0x00024C72 File Offset: 0x00022E72
		public CT_OMathArg()
		{
			this.itemsElementNameField = new List<ItemsChoiceType7>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x00024C90 File Offset: 0x00022E90
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x00024C98 File Offset: 0x00022E98
		[XmlElement(Order = 0)]
		public CT_OMathArgPr argPr
		{
			get
			{
				return this.argPrField;
			}
			set
			{
				this.argPrField = value;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x00024CA1 File Offset: 0x00022EA1
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x00024CA9 File Offset: 0x00022EA9
		[XmlElement("proofErr", typeof(CT_ProofErr), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("sSubSup", typeof(CT_SSubSup), Order = 1)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("permEnd", typeof(CT_Perm), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("groupChr", typeof(CT_GroupChr), Order = 1)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("sSup", typeof(CT_SSup), Order = 1)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("nary", typeof(CT_Nary), Order = 1)]
		[XmlElement("oMath", typeof(CT_OMath), Order = 1)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("limUpp", typeof(CT_LimUpp), Order = 1)]
		[XmlElement("func", typeof(CT_Func), Order = 1)]
		[XmlElement("acc", typeof(CT_Acc), Order = 1)]
		[XmlElement("bar", typeof(CT_Bar), Order = 1)]
		[XmlElement("borderBox", typeof(CT_BorderBox), Order = 1)]
		[XmlElement("box", typeof(CT_Box), Order = 1)]
		[XmlElement("d", typeof(CT_D), Order = 1)]
		[XmlElement("eqArr", typeof(CT_EqArr), Order = 1)]
		[XmlElement("f", typeof(CT_F), Order = 1)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Order = 1)]
		[XmlElement("phant", typeof(CT_Phant), Order = 1)]
		[XmlElement("r", typeof(CT_R), Order = 1)]
		[XmlElement("rad", typeof(CT_Rad), Order = 1)]
		[XmlElement("sPre", typeof(CT_SPre), Order = 1)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("m", typeof(CT_M), Order = 1)]
		[XmlElement("limLow", typeof(CT_LimLow), Order = 1)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("permStart", typeof(CT_PermStart), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("sSub", typeof(CT_SSub), Order = 1)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
		[XmlElement("del", typeof(CT_RunTrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 1)]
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

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x00024CB2 File Offset: 0x00022EB2
		// (set) Token: 0x0600107C RID: 4220 RVA: 0x00024CBA File Offset: 0x00022EBA
		[XmlElement("ItemsElementName", Order = 2)]
		[XmlIgnore]
		public List<ItemsChoiceType7> ItemsElementName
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

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x00024CC3 File Offset: 0x00022EC3
		// (set) Token: 0x0600107E RID: 4222 RVA: 0x00024CCB File Offset: 0x00022ECB
		[XmlElement(Order = 3)]
		public CT_CtrlPr ctrlPr
		{
			get
			{
				return this.ctrlPrField;
			}
			set
			{
				this.ctrlPrField = value;
			}
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x00024CD4 File Offset: 0x00022ED4
		public static CT_OMathArg Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OMathArg ct_OMathArg = new CT_OMathArg();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "argPr")
				{
					ct_OMathArg.argPr = CT_OMathArgPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "borderBox")
				{
					ct_OMathArg.Items.Add(CT_BorderBox.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.borderBox);
				}
				else if (xmlNode.LocalName == "acc")
				{
					ct_OMathArg.Items.Add(CT_Acc.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.acc);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_OMathArg.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_OMathArg.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.proofErr);
				}
				else if (xmlNode.LocalName == "d")
				{
					ct_OMathArg.Items.Add(CT_D.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.d);
				}
				else if (xmlNode.LocalName == "eqArr")
				{
					ct_OMathArg.Items.Add(CT_EqArr.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.eqArr);
				}
				else if (xmlNode.LocalName == "f")
				{
					ct_OMathArg.Items.Add(CT_F.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.f);
				}
				else if (xmlNode.LocalName == "func")
				{
					ct_OMathArg.Items.Add(CT_Func.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.func);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_OMathArg.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "groupChr")
				{
					ct_OMathArg.Items.Add(CT_GroupChr.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.groupChr);
				}
				else if (xmlNode.LocalName == "limLow")
				{
					ct_OMathArg.Items.Add(CT_LimLow.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.limLow);
				}
				else if (xmlNode.LocalName == "limUpp")
				{
					ct_OMathArg.Items.Add(CT_LimUpp.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.limUpp);
				}
				else if (xmlNode.LocalName == "m")
				{
					ct_OMathArg.Items.Add(CT_M.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.m);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_OMathArg.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_OMathArg.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_OMathArg.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.permStart);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_OMathArg.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_OMathArg.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.oMathPara);
				}
				else if (xmlNode.LocalName == "phant")
				{
					ct_OMathArg.Items.Add(CT_Phant.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.phant);
				}
				else if (xmlNode.LocalName == "bar")
				{
					ct_OMathArg.Items.Add(CT_Bar.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.bar);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_OMathArg.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.r);
				}
				else if (xmlNode.LocalName == "rad")
				{
					ct_OMathArg.Items.Add(CT_Rad.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.rad);
				}
				else if (xmlNode.LocalName == "sPre")
				{
					ct_OMathArg.Items.Add(CT_SPre.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.sPre);
				}
				else if (xmlNode.LocalName == "sSub")
				{
					ct_OMathArg.Items.Add(CT_SSub.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.sSub);
				}
				else if (xmlNode.LocalName == "sSubSup")
				{
					ct_OMathArg.Items.Add(CT_SSubSup.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.sSubSup);
				}
				else if (xmlNode.LocalName == "sSup")
				{
					ct_OMathArg.Items.Add(CT_SSup.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.sSup);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_OMathArg.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_OMathArg.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_OMathArg.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_OMathArg.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.commentRangeStart);
				}
				else if (xmlNode.LocalName == "nary")
				{
					ct_OMathArg.Items.Add(CT_Nary.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.nary);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_OMathArg.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_OMathArg.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_OMathArg.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_OMathArg.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_OMathArg.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_OMathArg.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.ins);
				}
				else if (xmlNode.LocalName == "box")
				{
					ct_OMathArg.Items.Add(CT_Box.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.box);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_OMathArg.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_OMathArg.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_OMathArg.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_OMathArg.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_OMathArg.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_OMathArg.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_OMathArg.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_OMathArg.ItemsElementName.Add(ItemsChoiceType7.permEnd);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_OMathArg.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_OMathArg;
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00025724 File Offset: 0x00023924
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.argPr != null)
			{
				this.argPr.Write(sw, "argPr");
			}
			foreach (object obj in this.Items)
			{
				if (obj is CT_BorderBox)
				{
					((CT_BorderBox)obj).Write(sw, "borderBox");
				}
				else if (obj is CT_Acc)
				{
					((CT_Acc)obj).Write(sw, "acc");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_D)
				{
					((CT_D)obj).Write(sw, "d");
				}
				else if (obj is CT_EqArr)
				{
					((CT_EqArr)obj).Write(sw, "eqArr");
				}
				else if (obj is CT_F)
				{
					((CT_F)obj).Write(sw, "f");
				}
				else if (obj is CT_Func)
				{
					((CT_Func)obj).Write(sw, "func");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_GroupChr)
				{
					((CT_GroupChr)obj).Write(sw, "groupChr");
				}
				else if (obj is CT_LimLow)
				{
					((CT_LimLow)obj).Write(sw, "limLow");
				}
				else if (obj is CT_LimUpp)
				{
					((CT_LimUpp)obj).Write(sw, "limUpp");
				}
				else if (obj is CT_M)
				{
					((CT_M)obj).Write(sw, "m");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_Phant)
				{
					((CT_Phant)obj).Write(sw, "phant");
				}
				else if (obj is CT_Bar)
				{
					((CT_Bar)obj).Write(sw, "bar");
				}
				else if (obj is CT_R)
				{
					((CT_R)obj).Write(sw, "r");
				}
				else if (obj is CT_Rad)
				{
					((CT_Rad)obj).Write(sw, "rad");
				}
				else if (obj is CT_SPre)
				{
					((CT_SPre)obj).Write(sw, "sPre");
				}
				else if (obj is CT_SSub)
				{
					((CT_SSub)obj).Write(sw, "sSub");
				}
				else if (obj is CT_SSubSup)
				{
					((CT_SSubSup)obj).Write(sw, "sSubSup");
				}
				else if (obj is CT_SSup)
				{
					((CT_SSup)obj).Write(sw, "sSup");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
				else if (obj is CT_Bookmark)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_Nary)
				{
					((CT_Nary)obj).Write(sw, "nary");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_Box)
				{
					((CT_Box)obj).Write(sw, "box");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveToRangeEnd");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveToRangeStart");
				}
				else if (obj is CT_Perm)
				{
					((CT_Perm)obj).Write(sw, "permEnd");
				}
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x04000942 RID: 2370
		private CT_OMathArgPr argPrField;

		// Token: 0x04000943 RID: 2371
		private ArrayList itemsField;

		// Token: 0x04000944 RID: 2372
		private List<ItemsChoiceType7> itemsElementNameField;

		// Token: 0x04000945 RID: 2373
		private CT_CtrlPr ctrlPrField;
	}
}
