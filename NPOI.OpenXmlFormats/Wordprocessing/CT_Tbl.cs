using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000652 RID: 1618
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Tbl
	{
		// Token: 0x0600444A RID: 17482 RVA: 0x000A270C File Offset: 0x000A090C
		public CT_Tbl()
		{
			this.items1ElementNameField = new List<Items1ChoiceType>();
			this.items1Field = new ArrayList();
			this.itemsElementNameField = new List<ItemsChoiceType30>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x0600444B RID: 17483 RVA: 0x000A2740 File Offset: 0x000A0940
		public static CT_Tbl Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Tbl ct_Tbl = new CT_Tbl();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_Tbl.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "tblPr")
				{
					ct_Tbl.tblPr = CT_TblPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblGrid")
				{
					ct_Tbl.tblGrid = CT_TblGrid.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_Tbl.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_Tbl.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_Tbl.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_Tbl.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_Tbl.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_Tbl.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_Tbl.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_Tbl.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_Tbl.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_Tbl.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_Tbl.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_Tbl.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_Tbl.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_Tbl.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_Tbl.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.ItemsElementName.Add(ItemsChoiceType30.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_Tbl.Items1.Add(CT_SdtRow.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.sdt);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_Tbl.Items1.Add(CT_CustomXmlRow.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.customXml);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_Tbl.Items1.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_Tbl.Items1.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_Tbl.Items1.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_Tbl.Items1.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_Tbl.Items1.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_Tbl.Items1.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_Tbl.Items1.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_Tbl.Items1.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_Tbl.Items1.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_Tbl.Items1.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_Tbl.Items1.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.commentRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_Tbl.Items1.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_Tbl.Items1.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_Tbl.Items1.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_Tbl.Items1.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_Tbl.Items1.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_Tbl.Items1.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.proofErr);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_Tbl.Items1.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.oMath);
				}
				else if (xmlNode.LocalName == "tr")
				{
					ct_Tbl.Items1.Add(CT_Row.Parse(xmlNode, namespaceManager, ct_Tbl));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.tr);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_Tbl.Items1.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_Tbl.Items1.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_Tbl.Items1.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_Tbl.Items1.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_Tbl.Items1.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_Tbl.Items1.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_Tbl.Items1.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tbl.Items1ElementName.Add(Items1ChoiceType.commentRangeEnd);
				}
			}
			return ct_Tbl;
		}

		// Token: 0x0600444C RID: 17484 RVA: 0x000A3150 File Offset: 0x000A1350
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveToRangeEnd");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveToRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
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
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
			}
			if (this.tblPr != null)
			{
				this.tblPr.Write(sw, "tblPr");
			}
			if (this.tblGrid != null)
			{
				this.tblGrid.Write(sw, "tblGrid");
			}
			foreach (object obj2 in this.Items1)
			{
				if (obj2 is CT_SdtRow)
				{
					((CT_SdtRow)obj2).Write(sw, "sdt");
				}
				else if (obj2 is CT_CustomXmlRow)
				{
					((CT_CustomXmlRow)obj2).Write(sw, "customXml");
				}
				else if (obj2 is CT_Markup)
				{
					((CT_Markup)obj2).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj2 is CT_TrackChange)
				{
					((CT_TrackChange)obj2).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj2 is CT_Markup)
				{
					((CT_Markup)obj2).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj2 is CT_TrackChange)
				{
					((CT_TrackChange)obj2).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj2 is CT_Markup)
				{
					((CT_Markup)obj2).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj2 is CT_TrackChange)
				{
					((CT_TrackChange)obj2).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj2 is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj2).Write(sw, "del");
				}
				else if (obj2 is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj2).Write(sw, "ins");
				}
				else if (obj2 is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj2).Write(sw, "moveFrom");
				}
				else if (obj2 is CT_MarkupRange)
				{
					((CT_MarkupRange)obj2).Write(sw, "moveFromRangeEnd");
				}
				else if (obj2 is CT_MarkupRange)
				{
					((CT_MarkupRange)obj2).Write(sw, "commentRangeStart");
				}
				else if (obj2 is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj2).Write(sw, "moveTo");
				}
				else if (obj2 is CT_MarkupRange)
				{
					((CT_MarkupRange)obj2).Write(sw, "moveToRangeEnd");
				}
				else if (obj2 is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj2).Write(sw, "moveToRangeStart");
				}
				else if (obj2 is CT_Perm)
				{
					((CT_Perm)obj2).Write(sw, "permEnd");
				}
				else if (obj2 is CT_PermStart)
				{
					((CT_PermStart)obj2).Write(sw, "permStart");
				}
				else if (obj2 is CT_ProofErr)
				{
					((CT_ProofErr)obj2).Write(sw, "proofErr");
				}
				else if (obj2 is CT_OMath)
				{
					((CT_OMath)obj2).Write(sw, "oMath");
				}
				else if (obj2 is CT_Row)
				{
					((CT_Row)obj2).Write(sw, "tr");
				}
				else if (obj2 is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj2).Write(sw, "moveFromRangeStart");
				}
				else if (obj2 is CT_Markup)
				{
					((CT_Markup)obj2).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj2 is CT_TrackChange)
				{
					((CT_TrackChange)obj2).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj2 is CT_OMathPara)
				{
					((CT_OMathPara)obj2).Write(sw, "oMathPara");
				}
				else if (obj2 is CT_MarkupRange)
				{
					((CT_MarkupRange)obj2).Write(sw, "bookmarkEnd");
				}
				else if (obj2 is CT_Bookmark)
				{
					((CT_Bookmark)obj2).Write(sw, "bookmarkStart");
				}
				else if (obj2 is CT_MarkupRange)
				{
					((CT_MarkupRange)obj2).Write(sw, "commentRangeEnd");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A08 RID: 6664
		// (get) Token: 0x0600444D RID: 17485 RVA: 0x000A376C File Offset: 0x000A196C
		// (set) Token: 0x0600444E RID: 17486 RVA: 0x000A3774 File Offset: 0x000A1974
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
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

		// Token: 0x17001A09 RID: 6665
		// (get) Token: 0x0600444F RID: 17487 RVA: 0x000A377D File Offset: 0x000A197D
		// (set) Token: 0x06004450 RID: 17488 RVA: 0x000A3785 File Offset: 0x000A1985
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public List<ItemsChoiceType30> ItemsElementName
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

		// Token: 0x17001A0A RID: 6666
		// (get) Token: 0x06004451 RID: 17489 RVA: 0x000A378E File Offset: 0x000A198E
		// (set) Token: 0x06004452 RID: 17490 RVA: 0x000A3796 File Offset: 0x000A1996
		[XmlElement(Order = 2)]
		public CT_TblPr tblPr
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

		// Token: 0x17001A0B RID: 6667
		// (get) Token: 0x06004453 RID: 17491 RVA: 0x000A379F File Offset: 0x000A199F
		// (set) Token: 0x06004454 RID: 17492 RVA: 0x000A37A7 File Offset: 0x000A19A7
		[XmlElement(Order = 3)]
		public CT_TblGrid tblGrid
		{
			get
			{
				return this.tblGridField;
			}
			set
			{
				this.tblGridField = value;
			}
		}

		// Token: 0x17001A0C RID: 6668
		// (get) Token: 0x06004455 RID: 17493 RVA: 0x000A37B0 File Offset: 0x000A19B0
		// (set) Token: 0x06004456 RID: 17494 RVA: 0x000A37B8 File Offset: 0x000A19B8
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 4)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 4)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 4)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 4)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 4)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 4)]
		[XmlElement("customXml", typeof(CT_CustomXmlRow), Order = 4)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 4)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 4)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 4)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 4)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 4)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 4)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 4)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 4)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 4)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 4)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 4)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 4)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 4)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 4)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 4)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 4)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 4)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 4)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 4)]
		[XmlElement("sdt", typeof(CT_SdtRow), Order = 4)]
		[XmlElement("tr", typeof(CT_Row), Order = 4)]
		[XmlChoiceIdentifier("Items1ElementName")]
		public ArrayList Items1
		{
			get
			{
				return this.items1Field;
			}
			set
			{
				this.items1Field = value;
			}
		}

		// Token: 0x17001A0D RID: 6669
		// (get) Token: 0x06004457 RID: 17495 RVA: 0x000A37C1 File Offset: 0x000A19C1
		// (set) Token: 0x06004458 RID: 17496 RVA: 0x000A37C9 File Offset: 0x000A19C9
		[XmlElement("Items1ElementName", Order = 5)]
		[XmlIgnore]
		public List<Items1ChoiceType> Items1ElementName
		{
			get
			{
				return this.items1ElementNameField;
			}
			set
			{
				this.items1ElementNameField = value;
			}
		}

		// Token: 0x06004459 RID: 17497 RVA: 0x000A37D4 File Offset: 0x000A19D4
		public void Set(CT_Tbl table)
		{
			this.items1ElementNameField = new List<Items1ChoiceType>(table.Items1ElementName);
			this.items1Field = new ArrayList(table.items1Field);
			this.itemsElementNameField = new List<ItemsChoiceType30>(table.itemsElementNameField);
			this.itemsField = new ArrayList(table.itemsField);
			this.tblGridField = table.tblGridField;
			this.tblPrField = table.tblPrField;
		}

		// Token: 0x0600445A RID: 17498 RVA: 0x000A383D File Offset: 0x000A1A3D
		public void RemoveTr(int pos)
		{
			this.RemoveItems1(Items1ChoiceType.tr, pos);
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x000A3848 File Offset: 0x000A1A48
		public CT_Row InsertNewTr(int pos)
		{
			return this.InsertNewItems1<CT_Row>(Items1ChoiceType.tr, pos);
		}

		// Token: 0x0600445C RID: 17500 RVA: 0x000A3853 File Offset: 0x000A1A53
		public void SetTrArray(int pos, CT_Row cT_Row)
		{
			this.SetItems1Array<CT_Row>(Items1ChoiceType.tr, pos, cT_Row);
		}

		// Token: 0x0600445D RID: 17501 RVA: 0x000A385F File Offset: 0x000A1A5F
		public CT_Row AddNewTr()
		{
			return this.AddNewItems1<CT_Row>(Items1ChoiceType.tr);
		}

		// Token: 0x0600445E RID: 17502 RVA: 0x000A3869 File Offset: 0x000A1A69
		public CT_TblPr AddNewTblPr()
		{
			if (this.tblPrField == null)
			{
				this.tblPrField = new CT_TblPr();
			}
			return this.tblPrField;
		}

		// Token: 0x0600445F RID: 17503 RVA: 0x000A3884 File Offset: 0x000A1A84
		public int SizeOfTrArray()
		{
			return this.SizeOfItems1Array(Items1ChoiceType.tr);
		}

		// Token: 0x06004460 RID: 17504 RVA: 0x000A388E File Offset: 0x000A1A8E
		public CT_Row GetTrArray(int p)
		{
			return this.GetItems1Array<CT_Row>(p, Items1ChoiceType.tr);
		}

		// Token: 0x06004461 RID: 17505 RVA: 0x000A3899 File Offset: 0x000A1A99
		public List<CT_Row> GetTrList()
		{
			return this.GetItems1List<CT_Row>(Items1ChoiceType.tr);
		}

		// Token: 0x06004462 RID: 17506 RVA: 0x000A38A4 File Offset: 0x000A1AA4
		private List<T> GetItems1List<T>(Items1ChoiceType type) where T : class
		{
			List<T> result;
			lock (this)
			{
				List<T> list = new List<T>();
				for (int i = 0; i < this.items1ElementNameField.Count; i++)
				{
					if (this.items1ElementNameField[i] == type)
					{
						list.Add(this.items1Field[i] as T);
					}
				}
				result = list;
			}
			return result;
		}

		// Token: 0x06004463 RID: 17507 RVA: 0x000A3928 File Offset: 0x000A1B28
		private int SizeOfItems1Array(Items1ChoiceType type)
		{
			int result;
			lock (this)
			{
				int num = 0;
				for (int i = 0; i < this.items1ElementNameField.Count; i++)
				{
					if (this.items1ElementNameField[i] == type)
					{
						num++;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06004464 RID: 17508 RVA: 0x000A3990 File Offset: 0x000A1B90
		private T GetItems1Array<T>(int p, Items1ChoiceType type) where T : class
		{
			T result;
			lock (this)
			{
				int items1Index = this.GetItems1Index(type, p);
				if (items1Index < 0 || items1Index >= this.items1Field.Count)
				{
					result = default(T);
				}
				else
				{
					result = (this.items1Field[items1Index] as T);
				}
			}
			return result;
		}

		// Token: 0x06004465 RID: 17509 RVA: 0x000A3A08 File Offset: 0x000A1C08
		private T InsertNewItems1<T>(Items1ChoiceType type, int p) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				int items1Index = this.GetItems1Index(type, p);
				this.items1ElementNameField.Insert(items1Index, type);
				this.items1Field.Insert(items1Index, t);
			}
			return t;
		}

		// Token: 0x06004466 RID: 17510 RVA: 0x000A3A6C File Offset: 0x000A1C6C
		private T AddNewItems1<T>(Items1ChoiceType type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.items1ElementNameField.Add(type);
				this.items1Field.Add(t);
			}
			return t;
		}

		// Token: 0x06004467 RID: 17511 RVA: 0x000A3AC8 File Offset: 0x000A1CC8
		private void SetItems1Array<T>(Items1ChoiceType type, int p, T obj) where T : class
		{
			lock (this)
			{
				int items1Index = this.GetItems1Index(type, p);
				if (items1Index >= 0 && items1Index < this.items1Field.Count)
				{
					if (!(this.items1Field[items1Index] is T))
					{
						throw new Exception(string.Format("object types are difference, itemsField[{0}] is {1}, and parameter obj is {2}", items1Index, this.items1Field[items1Index].GetType().Name, typeof(T).Name));
					}
					this.items1Field[items1Index] = obj;
				}
			}
		}

		// Token: 0x06004468 RID: 17512 RVA: 0x000A3B7C File Offset: 0x000A1D7C
		private int GetItems1Index(Items1ChoiceType type, int p)
		{
			int result = -1;
			int num = 0;
			for (int i = 0; i < this.items1ElementNameField.Count; i++)
			{
				if (this.items1ElementNameField[i] == type)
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

		// Token: 0x06004469 RID: 17513 RVA: 0x000A3BC0 File Offset: 0x000A1DC0
		private void RemoveItems1(Items1ChoiceType type, int p)
		{
			lock (this)
			{
				int items1Index = this.GetItems1Index(type, p);
				if (items1Index >= 0 && items1Index < this.items1Field.Count)
				{
					this.items1ElementNameField.RemoveAt(items1Index);
					this.items1Field.RemoveAt(items1Index);
				}
			}
		}

		// Token: 0x0600446A RID: 17514 RVA: 0x000A3C2C File Offset: 0x000A1E2C
		public CT_TblGrid AddNewTblGrid()
		{
			this.tblGrid = new CT_TblGrid();
			return this.tblGrid;
		}

		// Token: 0x04002B29 RID: 11049
		private ArrayList itemsField;

		// Token: 0x04002B2A RID: 11050
		private List<ItemsChoiceType30> itemsElementNameField;

		// Token: 0x04002B2B RID: 11051
		private CT_TblPr tblPrField;

		// Token: 0x04002B2C RID: 11052
		private CT_TblGrid tblGridField;

		// Token: 0x04002B2D RID: 11053
		private ArrayList items1Field;

		// Token: 0x04002B2E RID: 11054
		private List<Items1ChoiceType> items1ElementNameField;
	}
}
