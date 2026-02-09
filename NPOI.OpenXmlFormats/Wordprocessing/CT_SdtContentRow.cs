using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000336 RID: 822
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SdtContentRow
	{
		// Token: 0x0600226F RID: 8815 RVA: 0x00057118 File Offset: 0x00055318
		public CT_SdtContentRow()
		{
			this.itemsElementNameField = new List<ItemsChoiceType22>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x00057138 File Offset: 0x00055338
		public static CT_SdtContentRow Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtContentRow ct_SdtContentRow = new CT_SdtContentRow();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "oMath")
				{
					ct_SdtContentRow.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_SdtContentRow.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_SdtContentRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_SdtContentRow.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_SdtContentRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_SdtContentRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_SdtContentRow.Items.Add(CT_CustomXmlRow.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_SdtContentRow.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_SdtContentRow.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_SdtContentRow.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_SdtContentRow.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_SdtContentRow.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_SdtContentRow.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_SdtContentRow.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_SdtContentRow.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_SdtContentRow.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_SdtContentRow.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_SdtContentRow.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_SdtContentRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_SdtContentRow.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_SdtContentRow.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_SdtContentRow.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_SdtContentRow.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_SdtContentRow.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_SdtContentRow.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_SdtContentRow.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.proofErr);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_SdtContentRow.Items.Add(CT_SdtRow.Parse(xmlNode, namespaceManager));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.sdt);
				}
				else if (xmlNode.LocalName == "tr")
				{
					ct_SdtContentRow.Items.Add(CT_Row.Parse(xmlNode, namespaceManager, ct_SdtContentRow));
					ct_SdtContentRow.ItemsElementName.Add(ItemsChoiceType22.tr);
				}
			}
			return ct_SdtContentRow;
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x0005779C File Offset: 0x0005599C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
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
				else if (obj is CT_CustomXmlRow)
				{
					((CT_CustomXmlRow)obj).Write(sw, "customXml");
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
				else if (obj is CT_SdtRow)
				{
					((CT_SdtRow)obj).Write(sw, "sdt");
				}
				else if (obj is CT_Row)
				{
					((CT_Row)obj).Write(sw, "tr");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06002272 RID: 8818 RVA: 0x00057B60 File Offset: 0x00055D60
		// (set) Token: 0x06002273 RID: 8819 RVA: 0x00057B68 File Offset: 0x00055D68
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("sdt", typeof(CT_SdtRow), Order = 0)]
		[XmlElement("tr", typeof(CT_Row), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXml", typeof(CT_CustomXmlRow), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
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

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06002274 RID: 8820 RVA: 0x00057B71 File Offset: 0x00055D71
		// (set) Token: 0x06002275 RID: 8821 RVA: 0x00057B79 File Offset: 0x00055D79
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public List<ItemsChoiceType22> ItemsElementName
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

		// Token: 0x04001334 RID: 4916
		private ArrayList itemsField;

		// Token: 0x04001335 RID: 4917
		private List<ItemsChoiceType22> itemsElementNameField;
	}
}
