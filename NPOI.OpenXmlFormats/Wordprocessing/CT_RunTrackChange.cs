using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200039F RID: 927
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_RunTrackChange : CT_TrackChange
	{
		// Token: 0x060024EB RID: 9451 RVA: 0x00062D92 File Offset: 0x00060F92
		public CT_RunTrackChange()
		{
			this.itemsElementNameField = new List<ItemsChoiceType6>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x00062DB0 File Offset: 0x00060FB0
		public new static CT_RunTrackChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RunTrackChange ct_RunTrackChange = new CT_RunTrackChange();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "func")
				{
					ct_RunTrackChange.Items.Add(CT_Func.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.func);
				}
				else if (xmlNode.LocalName == "sSubSup")
				{
					ct_RunTrackChange.Items.Add(CT_SSubSup.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.sSubSup);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_RunTrackChange.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "acc")
				{
					ct_RunTrackChange.Items.Add(CT_Acc.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.acc);
				}
				else if (xmlNode.LocalName == "bar")
				{
					ct_RunTrackChange.Items.Add(CT_Bar.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.bar);
				}
				else if (xmlNode.LocalName == "borderBox")
				{
					ct_RunTrackChange.Items.Add(CT_BorderBox.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.borderBox);
				}
				else if (xmlNode.LocalName == "box")
				{
					ct_RunTrackChange.Items.Add(CT_Box.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.box);
				}
				else if (xmlNode.LocalName == "d")
				{
					ct_RunTrackChange.Items.Add(CT_D.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.d);
				}
				else if (xmlNode.LocalName == "eqArr")
				{
					ct_RunTrackChange.Items.Add(CT_EqArr.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.eqArr);
				}
				else if (xmlNode.LocalName == "f")
				{
					ct_RunTrackChange.Items.Add(CT_F.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.f);
				}
				else if (xmlNode.LocalName == "groupChr")
				{
					ct_RunTrackChange.Items.Add(CT_GroupChr.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.groupChr);
				}
				else if (xmlNode.LocalName == "limLow")
				{
					ct_RunTrackChange.Items.Add(CT_LimLow.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.limLow);
				}
				else if (xmlNode.LocalName == "m")
				{
					ct_RunTrackChange.Items.Add(CT_M.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.m);
				}
				else if (xmlNode.LocalName == "nary")
				{
					ct_RunTrackChange.Items.Add(CT_Nary.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.nary);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_RunTrackChange.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_RunTrackChange.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.oMathPara);
				}
				else if (xmlNode.LocalName == "phant")
				{
					ct_RunTrackChange.Items.Add(CT_Phant.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.phant);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_RunTrackChange.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.r);
				}
				else if (xmlNode.LocalName == "rad")
				{
					ct_RunTrackChange.Items.Add(CT_Rad.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.rad);
				}
				else if (xmlNode.LocalName == "sPre")
				{
					ct_RunTrackChange.Items.Add(CT_SPre.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.sPre);
				}
				else if (xmlNode.LocalName == "sSub")
				{
					ct_RunTrackChange.Items.Add(CT_SSub.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.sSub);
				}
				else if (xmlNode.LocalName == "sSup")
				{
					ct_RunTrackChange.Items.Add(CT_SSup.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.sSup);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_RunTrackChange.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_RunTrackChange.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_RunTrackChange.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_RunTrackChange.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_RunTrackChange.Items.Add(CT_CustomXmlRun.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_RunTrackChange.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_RunTrackChange.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_RunTrackChange.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "limUpp")
				{
					ct_RunTrackChange.Items.Add(CT_LimUpp.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.limUpp);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_RunTrackChange.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_RunTrackChange.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_RunTrackChange.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_RunTrackChange.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_RunTrackChange.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_RunTrackChange.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_RunTrackChange.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_RunTrackChange.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_RunTrackChange.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_RunTrackChange.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_RunTrackChange.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_RunTrackChange.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_RunTrackChange.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_RunTrackChange.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_RunTrackChange.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.proofErr);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_RunTrackChange.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.r);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_RunTrackChange.Items.Add(CT_SdtRun.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.sdt);
				}
				else if (xmlNode.LocalName == "smartTag")
				{
					ct_RunTrackChange.Items.Add(CT_SmartTagRun.Parse(xmlNode, namespaceManager));
					ct_RunTrackChange.ItemsElementName.Add(ItemsChoiceType6.smartTag);
				}
			}
			return ct_RunTrackChange;
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x00063894 File Offset: 0x00061A94
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_Func)
				{
					((CT_Func)obj).Write(sw, "func");
				}
				else if (obj is CT_SSubSup)
				{
					((CT_SSubSup)obj).Write(sw, "sSubSup");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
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
				else if (obj is CT_GroupChr)
				{
					((CT_GroupChr)obj).Write(sw, "groupChr");
				}
				else if (obj is CT_LimLow)
				{
					((CT_LimLow)obj).Write(sw, "limLow");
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
				else if (obj is CT_CustomXmlRun)
				{
					((CT_CustomXmlRun)obj).Write(sw, "customXml");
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
				else if (obj is CT_LimUpp)
				{
					((CT_LimUpp)obj).Write(sw, "limUpp");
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
					((CT_RunTrackChange)obj).Write(sw, "del");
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
				else if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_R)
				{
					((CT_R)obj).Write(sw, "r");
				}
				else if (obj is CT_SdtRun)
				{
					((CT_SdtRun)obj).Write(sw, "sdt");
				}
				else if (obj is CT_SmartTagRun)
				{
					((CT_SmartTagRun)obj).Write(sw, "smartTag");
				}
			}
			sw.Write(string.Format("</w:{0}", nodeName));
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x060024EE RID: 9454 RVA: 0x00063ED0 File Offset: 0x000620D0
		// (set) Token: 0x060024EF RID: 9455 RVA: 0x00063ED8 File Offset: 0x000620D8
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("sPre", typeof(CT_SPre), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("groupChr", typeof(CT_GroupChr), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("limLow", typeof(CT_LimLow), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("limUpp", typeof(CT_LimUpp), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("m", typeof(CT_M), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("nary", typeof(CT_Nary), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("phant", typeof(CT_Phant), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("r", typeof(CT_R), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("eqArr", typeof(CT_EqArr), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("f", typeof(CT_F), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("sSub", typeof(CT_SSub), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("func", typeof(CT_Func), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("sSubSup", typeof(CT_SSubSup), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("sSup", typeof(CT_SSup), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXml", typeof(CT_CustomXmlRun), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("acc", typeof(CT_Acc), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("d", typeof(CT_D), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("rad", typeof(CT_Rad), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("r", typeof(CT_R), Order = 0)]
		[XmlElement("sdt", typeof(CT_SdtRun), Order = 0)]
		[XmlElement("smartTag", typeof(CT_SmartTagRun), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bar", typeof(CT_Bar), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("borderBox", typeof(CT_BorderBox), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("box", typeof(CT_Box), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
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

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x00063EE1 File Offset: 0x000620E1
		// (set) Token: 0x060024F1 RID: 9457 RVA: 0x00063EE9 File Offset: 0x000620E9
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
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

		// Token: 0x060024F2 RID: 9458 RVA: 0x00063EF2 File Offset: 0x000620F2
		public IEnumerable<CT_R> GetRList()
		{
			return this.GetObjectList<CT_R>(ItemsChoiceType6.r);
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x00063EFC File Offset: 0x000620FC
		private List<T> GetObjectList<T>(ItemsChoiceType6 type) where T : class
		{
			List<T> result;
			lock (this)
			{
				List<T> list = new List<T>();
				for (int i = 0; i < this.itemsElementNameField.Count; i++)
				{
					if (this.itemsElementNameField[i] == type)
					{
						list.Add(this.itemsField[i] as T);
					}
				}
				result = list;
			}
			return result;
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x00063F80 File Offset: 0x00062180
		private int SizeOfArray(ItemsChoiceType6 type)
		{
			int result;
			lock (this)
			{
				int num = 0;
				for (int i = 0; i < this.itemsElementNameField.Count; i++)
				{
					if (this.itemsElementNameField[i] == type)
					{
						num++;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x00063FE8 File Offset: 0x000621E8
		private T GetObjectArray<T>(int p, ItemsChoiceType6 type) where T : class
		{
			T result;
			lock (this)
			{
				int objectIndex = this.GetObjectIndex(type, p);
				if (objectIndex < 0 || objectIndex >= this.itemsField.Count)
				{
					result = default(T);
				}
				else
				{
					result = (this.itemsField[objectIndex] as T);
				}
			}
			return result;
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x00064060 File Offset: 0x00062260
		private T InsertNewObject<T>(ItemsChoiceType6 type, int p) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				int objectIndex = this.GetObjectIndex(type, p);
				this.itemsElementNameField.Insert(objectIndex, type);
				this.itemsField.Insert(objectIndex, t);
			}
			return t;
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x000640C4 File Offset: 0x000622C4
		private T AddNewObject<T>(ItemsChoiceType6 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x00064120 File Offset: 0x00062320
		private void SetObject<T>(ItemsChoiceType6 type, int p, T obj) where T : class
		{
			lock (this)
			{
				int objectIndex = this.GetObjectIndex(type, p);
				if (objectIndex >= 0 && objectIndex < this.itemsField.Count)
				{
					if (!(this.itemsField[objectIndex] is T))
					{
						throw new Exception(string.Format("object types are difference, itemsField[{0}] is {1}, and parameter obj is {2}", objectIndex, this.itemsField[objectIndex].GetType().Name, typeof(T).Name));
					}
					this.itemsField[objectIndex] = obj;
				}
			}
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x000641D4 File Offset: 0x000623D4
		private int GetObjectIndex(ItemsChoiceType6 type, int p)
		{
			int result = -1;
			int num = 0;
			for (int i = 0; i < this.itemsElementNameField.Count; i++)
			{
				if (this.itemsElementNameField[i] == type)
				{
					if (num == p)
					{
						result = i;
						break;
					}
					num++;
				}
			}
			return result;
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x00064218 File Offset: 0x00062418
		private void RemoveObject(ItemsChoiceType6 type, int p)
		{
			lock (this)
			{
				int objectIndex = this.GetObjectIndex(type, p);
				if (objectIndex >= 0 && objectIndex < this.itemsField.Count)
				{
					this.itemsElementNameField.RemoveAt(objectIndex);
					this.itemsField.RemoveAt(objectIndex);
				}
			}
		}

		// Token: 0x040015D7 RID: 5591
		private ArrayList itemsField;

		// Token: 0x040015D8 RID: 5592
		private List<ItemsChoiceType6> itemsElementNameField;
	}
}
