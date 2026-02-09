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
	// Token: 0x020002C5 RID: 709
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_CustomXmlBlock
	{
		// Token: 0x06001F51 RID: 8017 RVA: 0x0004CFC4 File Offset: 0x0004B1C4
		public CT_CustomXmlBlock()
		{
			this.itemsElementNameField = new List<ItemsChoiceType26>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x0004CFE2 File Offset: 0x0004B1E2
		// (set) Token: 0x06001F53 RID: 8019 RVA: 0x0004CFEA File Offset: 0x0004B1EA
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

		// Token: 0x06001F54 RID: 8020 RVA: 0x0004CFF4 File Offset: 0x0004B1F4
		public static CT_CustomXmlBlock Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomXmlBlock ct_CustomXmlBlock = new CT_CustomXmlBlock();
			ct_CustomXmlBlock.uri = XmlHelper.ReadString(node.Attributes["w:uri"]);
			ct_CustomXmlBlock.element = XmlHelper.ReadString(node.Attributes["w:element"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "del")
				{
					ct_CustomXmlBlock.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.del);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_CustomXmlBlock.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.moveFrom);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_CustomXmlBlock.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.moveTo);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_CustomXmlBlock.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_CustomXmlBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_CustomXmlBlock.Items.Add(CT_CustomXmlBlock.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_CustomXmlBlock.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_CustomXmlBlock.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_CustomXmlBlock.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_CustomXmlBlock.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_CustomXmlBlock.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_CustomXmlBlock.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_CustomXmlBlock.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_CustomXmlBlock.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_CustomXmlBlock.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.oMath);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_CustomXmlBlock.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.ins);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_CustomXmlBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_CustomXmlBlock.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_CustomXmlBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_CustomXmlBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_CustomXmlBlock.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "p")
				{
					ct_CustomXmlBlock.Items.Add(CT_P.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.p);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_CustomXmlBlock.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.permEnd);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_CustomXmlBlock.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_CustomXmlBlock.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.proofErr);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_CustomXmlBlock.Items.Add(CT_SdtBlock.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.sdt);
				}
				else if (xmlNode.LocalName == "tbl")
				{
					ct_CustomXmlBlock.Items.Add(CT_Tbl.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.tbl);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_CustomXmlBlock.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.permStart);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_CustomXmlBlock.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_CustomXmlBlock.ItemsElementName.Add(ItemsChoiceType26.oMathPara);
				}
			}
			return ct_CustomXmlBlock;
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x0004D6C4 File Offset: 0x0004B8C4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:uri", this.uri);
			XmlHelper.WriteAttribute(sw, "w:element", this.element);
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
				}
				else if (obj is CT_Bookmark)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_CustomXmlBlock)
				{
					((CT_CustomXmlBlock)obj).Write(sw, "customXml");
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
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_RunTrackChange)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "moveToRangeEnd");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveToRangeStart");
				}
				else if (obj is CT_P)
				{
					((CT_P)obj).Write(sw, "p");
				}
				else if (obj is CT_Perm)
				{
					((CT_Perm)obj).Write(sw, "permEnd");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_SdtBlock)
				{
					((CT_SdtBlock)obj).Write(sw, "sdt");
				}
				else if (obj is CT_Tbl)
				{
					((CT_Tbl)obj).Write(sw, "tbl");
				}
				else if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x0004DAC8 File Offset: 0x0004BCC8
		// (set) Token: 0x06001F57 RID: 8023 RVA: 0x0004DAD0 File Offset: 0x0004BCD0
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("p", typeof(CT_P), Order = 1)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 1)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 1)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 1)]
		[XmlElement("sdt", typeof(CT_SdtBlock), Order = 1)]
		[XmlElement("tbl", typeof(CT_Tbl), Order = 1)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 1)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXml", typeof(CT_CustomXmlBlock), Order = 1)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 1)]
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

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x0004DAD9 File Offset: 0x0004BCD9
		// (set) Token: 0x06001F59 RID: 8025 RVA: 0x0004DAE1 File Offset: 0x0004BCE1
		[XmlElement("ItemsElementName", Order = 2)]
		[XmlIgnore]
		public List<ItemsChoiceType26> ItemsElementName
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

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06001F5A RID: 8026 RVA: 0x0004DAEA File Offset: 0x0004BCEA
		// (set) Token: 0x06001F5B RID: 8027 RVA: 0x0004DAF2 File Offset: 0x0004BCF2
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

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x0004DAFB File Offset: 0x0004BCFB
		// (set) Token: 0x06001F5D RID: 8029 RVA: 0x0004DB03 File Offset: 0x0004BD03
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

		// Token: 0x0400105F RID: 4191
		private CT_CustomXmlPr customXmlPrField;

		// Token: 0x04001060 RID: 4192
		private ArrayList itemsField;

		// Token: 0x04001061 RID: 4193
		private List<ItemsChoiceType26> itemsElementNameField;

		// Token: 0x04001062 RID: 4194
		private string uriField;

		// Token: 0x04001063 RID: 4195
		private string elementField;
	}
}
