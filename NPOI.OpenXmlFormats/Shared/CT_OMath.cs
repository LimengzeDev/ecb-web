using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E9 RID: 489
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_OMath
	{
		// Token: 0x060011F6 RID: 4598 RVA: 0x00029D12 File Offset: 0x00027F12
		public CT_OMath()
		{
			this.itemsElementNameField = new List<ItemsChoiceType8>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x00029D30 File Offset: 0x00027F30
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x00029D38 File Offset: 0x00027F38
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("sSup", typeof(CT_SSup), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("d", typeof(CT_D), Order = 0)]
		[XmlElement("eqArr", typeof(CT_EqArr), Order = 0)]
		[XmlElement("f", typeof(CT_F), Order = 0)]
		[XmlElement("func", typeof(CT_Func), Order = 0)]
		[XmlElement("groupChr", typeof(CT_GroupChr), Order = 0)]
		[XmlElement("limLow", typeof(CT_LimLow), Order = 0)]
		[XmlElement("limUpp", typeof(CT_LimUpp), Order = 0)]
		[XmlElement("m", typeof(CT_M), Order = 0)]
		[XmlElement("nary", typeof(CT_Nary), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Order = 0)]
		[XmlElement("phant", typeof(CT_Phant), Order = 0)]
		[XmlElement("r", typeof(CT_R), Order = 0)]
		[XmlElement("rad", typeof(CT_Rad), Order = 0)]
		[XmlElement("sPre", typeof(CT_SPre), Order = 0)]
		[XmlElement("sSub", typeof(CT_SSub), Order = 0)]
		[XmlElement("sSubSup", typeof(CT_SSubSup), Order = 0)]
		[XmlElement("box", typeof(CT_Box), Order = 0)]
		[XmlElement("borderBox", typeof(CT_BorderBox), Order = 0)]
		[XmlElement("bar", typeof(CT_Bar), Order = 0)]
		[XmlElement("acc", typeof(CT_Acc), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", Order = 0)]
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

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00029D41 File Offset: 0x00027F41
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x00029D49 File Offset: 0x00027F49
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public List<ItemsChoiceType8> ItemsElementName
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

		// Token: 0x060011FB RID: 4603 RVA: 0x00029D54 File Offset: 0x00027F54
		public static CT_OMath Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OMath ct_OMath = new CT_OMath();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "del")
				{
					ct_OMath.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.del);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_OMath.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "acc")
				{
					ct_OMath.Items.Add(CT_Acc.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.acc);
				}
				else if (xmlNode.LocalName == "bar")
				{
					ct_OMath.Items.Add(CT_Bar.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.bar);
				}
				else if (xmlNode.LocalName == "borderBox")
				{
					ct_OMath.Items.Add(CT_BorderBox.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.borderBox);
				}
				else if (xmlNode.LocalName == "box")
				{
					ct_OMath.Items.Add(CT_Box.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.box);
				}
				else if (xmlNode.LocalName == "d")
				{
					ct_OMath.Items.Add(CT_D.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.d);
				}
				else if (xmlNode.LocalName == "eqArr")
				{
					ct_OMath.Items.Add(CT_EqArr.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.eqArr);
				}
				else if (xmlNode.LocalName == "f")
				{
					ct_OMath.Items.Add(CT_F.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.f);
				}
				else if (xmlNode.LocalName == "func")
				{
					ct_OMath.Items.Add(CT_Func.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.func);
				}
				else if (xmlNode.LocalName == "groupChr")
				{
					ct_OMath.Items.Add(CT_GroupChr.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.groupChr);
				}
				else if (xmlNode.LocalName == "limLow")
				{
					ct_OMath.Items.Add(CT_LimLow.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.limLow);
				}
				else if (xmlNode.LocalName == "limUpp")
				{
					ct_OMath.Items.Add(CT_LimUpp.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.limUpp);
				}
				else if (xmlNode.LocalName == "m")
				{
					ct_OMath.Items.Add(CT_M.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.m);
				}
				else if (xmlNode.LocalName == "nary")
				{
					ct_OMath.Items.Add(CT_Nary.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.nary);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_OMath.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_OMath.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.oMathPara);
				}
				else if (xmlNode.LocalName == "phant")
				{
					ct_OMath.Items.Add(CT_Phant.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.phant);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_OMath.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.r);
				}
				else if (xmlNode.LocalName == "rad")
				{
					ct_OMath.Items.Add(CT_Rad.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.rad);
				}
				else if (xmlNode.LocalName == "sPre")
				{
					ct_OMath.Items.Add(CT_SPre.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.sPre);
				}
				else if (xmlNode.LocalName == "sSub")
				{
					ct_OMath.Items.Add(CT_SSub.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.sSub);
				}
				else if (xmlNode.LocalName == "sSubSup")
				{
					ct_OMath.Items.Add(CT_SSubSup.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.sSubSup);
				}
				else if (xmlNode.LocalName == "sSup")
				{
					ct_OMath.Items.Add(CT_SSup.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.sSup);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_OMath.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_OMath.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_OMath.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_OMath.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_OMath.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_OMath.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_OMath.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_OMath.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_OMath.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_OMath.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_OMath.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_OMath.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_OMath.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_OMath.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_OMath.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_OMath.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_OMath.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_OMath.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_OMath.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_OMath.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_OMath.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_OMath.ItemsElementName.Add(ItemsChoiceType8.proofErr);
				}
			}
			return ct_OMath;
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x0002A75C File Offset: 0x0002895C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_Acc)
				{
					((CT_Acc)obj).Write(sw, "acc");
				}
				else if (obj is CT_Bar)
				{
					((CT_Bar)obj).Write(sw, "bar");
				}
				else if (obj is CT_BorderBox)
				{
					((CT_BorderBox)obj).Write(sw, "borderBox");
				}
				else if (obj is CT_Box)
				{
					((CT_Box)obj).Write(sw, "box");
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
				else if (obj is CT_Nary)
				{
					((CT_Nary)obj).Write(sw, "nary");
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
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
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
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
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
				else if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x040009F0 RID: 2544
		private ArrayList itemsField;

		// Token: 0x040009F1 RID: 2545
		private List<ItemsChoiceType8> itemsElementNameField;
	}
}
