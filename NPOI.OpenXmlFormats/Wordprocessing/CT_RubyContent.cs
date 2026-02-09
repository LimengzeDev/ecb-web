using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000391 RID: 913
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_RubyContent
	{
		// Token: 0x060024C2 RID: 9410 RVA: 0x00061D6A File Offset: 0x0005FF6A
		public CT_RubyContent()
		{
			this.itemsElementNameField = new List<ItemsChoiceType16>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x060024C3 RID: 9411 RVA: 0x00061D88 File Offset: 0x0005FF88
		// (set) Token: 0x060024C4 RID: 9412 RVA: 0x00061D90 File Offset: 0x0005FF90
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("r", typeof(CT_R), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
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

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x060024C5 RID: 9413 RVA: 0x00061D99 File Offset: 0x0005FF99
		// (set) Token: 0x060024C6 RID: 9414 RVA: 0x00061DA1 File Offset: 0x0005FFA1
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public List<ItemsChoiceType16> ItemsElementName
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

		// Token: 0x060024C7 RID: 9415 RVA: 0x00061DAC File Offset: 0x0005FFAC
		public static CT_RubyContent Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RubyContent ct_RubyContent = new CT_RubyContent();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "oMath")
				{
					ct_RubyContent.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.oMath);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_RubyContent.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_RubyContent.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.proofErr);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_RubyContent.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.permEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_RubyContent.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_RubyContent.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_RubyContent.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.moveTo);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_RubyContent.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_RubyContent.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_RubyContent.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.moveFrom);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_RubyContent.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_RubyContent.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_RubyContent.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_RubyContent.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_RubyContent.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_RubyContent.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_RubyContent.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_RubyContent.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.ins);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_RubyContent.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_RubyContent.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.commentRangeStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_RubyContent.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_RubyContent.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.bookmarkStart);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_RubyContent.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_RubyContent.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.oMathPara);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_RubyContent.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_RubyContent.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_RubyContent.ItemsElementName.Add(ItemsChoiceType16.r);
				}
			}
			return ct_RubyContent;
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x000623A0 File Offset: 0x000605A0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			int num = 0;
			foreach (object obj in this.Items)
			{
				if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_Perm)
				{
					((CT_Perm)obj).Write(sw, "permEnd");
				}
				else if (obj is CT_MoveBookmark && this.itemsElementNameField[num] == ItemsChoiceType16.moveToRangeStart)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveToRangeStart");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType16.moveToRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "moveToRangeEnd");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ItemsChoiceType16.moveTo)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ItemsChoiceType16.moveFrom)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_MoveBookmark && this.itemsElementNameField[num] == ItemsChoiceType16.moveFromRangeStart)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType16.moveFromRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ItemsChoiceType16.customXmlInsRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ItemsChoiceType16.customXmlInsRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ItemsChoiceType16.customXmlMoveFromRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ItemsChoiceType16.customXmlMoveFromRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ItemsChoiceType16.customXmlMoveToRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ItemsChoiceType16.customXmlMoveToRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ItemsChoiceType16.del)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ItemsChoiceType16.ins)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ItemsChoiceType16.customXmlDelRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ItemsChoiceType16.customXmlDelRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType16.commentRangeStart)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType16.commentRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
				}
				else if (obj is CT_Bookmark)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType16.bookmarkEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_R)
				{
					((CT_R)obj).Write(sw, "r");
				}
				num++;
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x04001568 RID: 5480
		private ArrayList itemsField;

		// Token: 0x04001569 RID: 5481
		private List<ItemsChoiceType16> itemsElementNameField;
	}
}
