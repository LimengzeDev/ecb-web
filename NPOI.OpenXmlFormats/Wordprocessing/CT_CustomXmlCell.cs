using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002C7 RID: 711
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_CustomXmlCell
	{
		// Token: 0x06001F5E RID: 8030 RVA: 0x0004DB0C File Offset: 0x0004BD0C
		public CT_CustomXmlCell()
		{
			this.itemsElementNameField = new List<ItemsChoiceType27>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x0004DB2C File Offset: 0x0004BD2C
		public static CT_CustomXmlCell Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomXmlCell ct_CustomXmlCell = new CT_CustomXmlCell();
			ct_CustomXmlCell.uri = XmlHelper.ReadString(node.Attributes["w:uri"]);
			ct_CustomXmlCell.element = XmlHelper.ReadString(node.Attributes["w:element"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_CustomXmlCell.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlPr")
				{
					ct_CustomXmlCell.customXmlPr = CT_CustomXmlPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_CustomXmlCell.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_CustomXmlCell.Items.Add(CT_SdtCell.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.sdt);
				}
				else if (xmlNode.LocalName == "tc")
				{
					ct_CustomXmlCell.Items.Add(CT_Tc.Parse(xmlNode, namespaceManager, ct_CustomXmlCell));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.tc);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_CustomXmlCell.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.permEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_CustomXmlCell.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_CustomXmlCell.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_CustomXmlCell.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_CustomXmlCell.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_CustomXmlCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_CustomXmlCell.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_CustomXmlCell.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_CustomXmlCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_CustomXmlCell.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_CustomXmlCell.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_CustomXmlCell.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_CustomXmlCell.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.proofErr);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_CustomXmlCell.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_CustomXmlCell.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_CustomXmlCell.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_CustomXmlCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_CustomXmlCell.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_CustomXmlCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_CustomXmlCell.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_CustomXmlCell.Items.Add(CT_CustomXmlCell.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_CustomXmlCell.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_CustomXmlCell.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_CustomXmlCell.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlCell.ItemsElementName.Add(ItemsChoiceType27.customXmlInsRangeEnd);
				}
			}
			return ct_CustomXmlCell;
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x0004E1E8 File Offset: 0x0004C3E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:uri", this.uri);
			XmlHelper.WriteAttribute(sw, "w:element", this.element);
			sw.Write(">");
			if (this.customXmlPr != null)
			{
				this.customXmlPr.Write(sw, "customXmlPr");
			}
			foreach (object obj in this.Items)
			{
				if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_SdtCell)
				{
					((CT_SdtCell)obj).Write(sw, "sdt");
				}
				else if (obj is CT_Tc)
				{
					((CT_Tc)obj).Write(sw, "tc");
				}
				else if (obj is CT_Perm)
				{
					((CT_Perm)obj).Write(sw, "permEnd");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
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
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_OMath)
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
				else if (obj is CT_CustomXmlCell)
				{
					((CT_CustomXmlCell)obj).Write(sw, "customXml");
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
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06001F61 RID: 8033 RVA: 0x0004E5E8 File Offset: 0x0004C7E8
		// (set) Token: 0x06001F62 RID: 8034 RVA: 0x0004E5F0 File Offset: 0x0004C7F0
		[XmlElement(Order = 0)]
		public CT_CustomXmlPr customXmlPr
		{
			get
			{
				return this.customXmlPrField;
			}
			set
			{
				this.customXmlPrField = value;
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06001F63 RID: 8035 RVA: 0x0004E5F9 File Offset: 0x0004C7F9
		// (set) Token: 0x06001F64 RID: 8036 RVA: 0x0004E601 File Offset: 0x0004C801
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXml", typeof(CT_CustomXmlCell), Order = 1)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 1)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 1)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 1)]
		[XmlElement("sdt", typeof(CT_SdtCell), Order = 1)]
		[XmlElement("tc", typeof(CT_Tc), Order = 1)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 1)]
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

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06001F65 RID: 8037 RVA: 0x0004E60A File Offset: 0x0004C80A
		// (set) Token: 0x06001F66 RID: 8038 RVA: 0x0004E612 File Offset: 0x0004C812
		[XmlElement("ItemsElementName", Order = 2)]
		[XmlIgnore]
		public List<ItemsChoiceType27> ItemsElementName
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

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06001F67 RID: 8039 RVA: 0x0004E61B File Offset: 0x0004C81B
		// (set) Token: 0x06001F68 RID: 8040 RVA: 0x0004E623 File Offset: 0x0004C823
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string uri
		{
			get
			{
				return this.uriField;
			}
			set
			{
				this.uriField = value;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06001F69 RID: 8041 RVA: 0x0004E62C File Offset: 0x0004C82C
		// (set) Token: 0x06001F6A RID: 8042 RVA: 0x0004E634 File Offset: 0x0004C834
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string element
		{
			get
			{
				return this.elementField;
			}
			set
			{
				this.elementField = value;
			}
		}

		// Token: 0x04001082 RID: 4226
		private CT_CustomXmlPr customXmlPrField;

		// Token: 0x04001083 RID: 4227
		private ArrayList itemsField;

		// Token: 0x04001084 RID: 4228
		private List<ItemsChoiceType27> itemsElementNameField;

		// Token: 0x04001085 RID: 4229
		private string uriField;

		// Token: 0x04001086 RID: 4230
		private string elementField;
	}
}
