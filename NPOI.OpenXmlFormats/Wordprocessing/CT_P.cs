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
	// Token: 0x0200060A RID: 1546
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_P
	{
		// Token: 0x06003E4B RID: 15947 RVA: 0x0009142F File Offset: 0x0008F62F
		public CT_P()
		{
			this.itemsElementNameField = new List<ParagraphItemsChoiceType>();
			this.itemsField = new ArrayList();
			this.pPrField = new CT_PPr();
		}

		// Token: 0x1700178A RID: 6026
		// (get) Token: 0x06003E4C RID: 15948 RVA: 0x00091458 File Offset: 0x0008F658
		// (set) Token: 0x06003E4D RID: 15949 RVA: 0x00091460 File Offset: 0x0008F660
		[XmlElement(Order = 0)]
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

		// Token: 0x06003E4E RID: 15950 RVA: 0x0009146C File Offset: 0x0008F66C
		public static CT_P Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_P ct_P = new CT_P();
			ct_P.rsidRPr = XmlHelper.ReadBytes(node.Attributes["w:rsidRPr"]);
			ct_P.rsidR = XmlHelper.ReadBytes(node.Attributes["w:rsidR"]);
			ct_P.rsidDel = XmlHelper.ReadBytes(node.Attributes["w:rsidDel"]);
			ct_P.rsidP = XmlHelper.ReadBytes(node.Attributes["w:rsidP"]);
			ct_P.rsidRDefault = XmlHelper.ReadBytes(node.Attributes["w:rsidRDefault"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pPr")
				{
					ct_P.pPr = CT_PPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_P.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_P.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_P.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.moveTo);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_P.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.oMathPara);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_P.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.oMath);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_P.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_P.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_P.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_P.Items.Add(CT_CustomXmlRun.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_P.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_P.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_P.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_P.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_P.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_P.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_P.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_P.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_P.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.del);
				}
				else if (xmlNode.LocalName == "fldSimple")
				{
					ct_P.Items.Add(CT_SimpleField.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.fldSimple);
				}
				else if (xmlNode.LocalName == "hyperlink")
				{
					ct_P.Items.Add(CT_Hyperlink1.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.hyperlink);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_P.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_P.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_P.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_P.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_P.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_P.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_P.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_P.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.proofErr);
				}
				else if (xmlNode.LocalName == "r")
				{
					ct_P.Items.Add(CT_R.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.r);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_P.Items.Add(CT_SdtRun.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.sdt);
				}
				else if (xmlNode.LocalName == "smartTag")
				{
					ct_P.Items.Add(CT_SmartTagRun.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.smartTag);
				}
				else if (xmlNode.LocalName == "subDoc")
				{
					ct_P.Items.Add(CT_Rel.Parse(xmlNode, namespaceManager));
					ct_P.ItemsElementName.Add(ParagraphItemsChoiceType.subDoc);
				}
			}
			return ct_P;
		}

		// Token: 0x06003E4F RID: 15951 RVA: 0x00091C54 File Offset: 0x0008FE54
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:rsidR", this.rsidR);
			XmlHelper.WriteAttribute(sw, "w:rsidRPr", this.rsidRPr);
			XmlHelper.WriteAttribute(sw, "w:rsidRDefault", this.rsidRDefault);
			XmlHelper.WriteAttribute(sw, "w:rsidP", this.rsidP);
			XmlHelper.WriteAttribute(sw, "w:rsidDel", this.rsidDel);
			sw.Write(">");
			if (this.pPr != null)
			{
				this.pPr.Write(sw, "pPr");
			}
			int num = 0;
			foreach (object obj in this.Items)
			{
				if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.bookmarkEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
				else if (obj is CT_MoveBookmark && this.itemsElementNameField[num] == ParagraphItemsChoiceType.moveFromRangeStart)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.moveTo)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_Bookmark && this.itemsElementNameField[num] == ParagraphItemsChoiceType.bookmarkStart)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.commentRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.commentRangeStart)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_CustomXmlRun)
				{
					((CT_CustomXmlRun)obj).Write(sw, "customXml");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ParagraphItemsChoiceType.customXmlDelRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.customXmlDelRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ParagraphItemsChoiceType.customXmlInsRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.customXmlInsRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ParagraphItemsChoiceType.customXmlMoveFromRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.customXmlMoveFromRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ParagraphItemsChoiceType.customXmlMoveToRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.customXmlMoveToRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.del)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_SimpleField)
				{
					((CT_SimpleField)obj).Write(sw, "fldSimple");
				}
				else if (obj is CT_Hyperlink1)
				{
					((CT_Hyperlink1)obj).Write(sw, "hyperlink");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.ins)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.moveFrom)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.moveFromRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ParagraphItemsChoiceType.moveToRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "moveToRangeEnd");
				}
				else if (obj is CT_MoveBookmark && this.itemsElementNameField[num] == ParagraphItemsChoiceType.moveToRangeStart)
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
				else if (obj is CT_Rel)
				{
					((CT_Rel)obj).Write(sw, "subDoc");
				}
				num++;
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x1700178B RID: 6027
		// (get) Token: 0x06003E50 RID: 15952 RVA: 0x00092240 File Offset: 0x00090440
		// (set) Token: 0x06003E51 RID: 15953 RVA: 0x00092248 File Offset: 0x00090448
		[XmlElement("permStart", typeof(CT_PermStart), Order = 1)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("fldSimple", typeof(CT_SimpleField), Order = 1)]
		[XmlElement("hyperlink", typeof(CT_Hyperlink1), Order = 1)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 1)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 1)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 1)]
		[XmlElement("r", typeof(CT_R), Order = 1)]
		[XmlElement("sdt", typeof(CT_SdtRun), Order = 1)]
		[XmlElement("smartTag", typeof(CT_SmartTagRun), Order = 1)]
		[XmlElement("subDoc", typeof(CT_Rel), Order = 1)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 1)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 1)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXml", typeof(CT_CustomXmlRun), Order = 1)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 1)]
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

		// Token: 0x06003E52 RID: 15954 RVA: 0x00092254 File Offset: 0x00090454
		public CT_R AddNewR()
		{
			CT_R ct_R = new CT_R();
			lock (this)
			{
				this.itemsField.Add(ct_R);
				this.itemsElementNameField.Add(ParagraphItemsChoiceType.r);
			}
			return ct_R;
		}

		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x06003E53 RID: 15955 RVA: 0x000922AC File Offset: 0x000904AC
		// (set) Token: 0x06003E54 RID: 15956 RVA: 0x000922B4 File Offset: 0x000904B4
		[XmlElement("ItemsElementName", Order = 2)]
		[XmlIgnore]
		public List<ParagraphItemsChoiceType> ItemsElementName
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

		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x06003E55 RID: 15957 RVA: 0x000922BD File Offset: 0x000904BD
		// (set) Token: 0x06003E56 RID: 15958 RVA: 0x000922C5 File Offset: 0x000904C5
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidRPr
		{
			get
			{
				return this.rsidRPrField;
			}
			set
			{
				this.rsidRPrField = value;
			}
		}

		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x06003E57 RID: 15959 RVA: 0x000922CE File Offset: 0x000904CE
		// (set) Token: 0x06003E58 RID: 15960 RVA: 0x000922D6 File Offset: 0x000904D6
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidR
		{
			get
			{
				return this.rsidRField;
			}
			set
			{
				this.rsidRField = value;
			}
		}

		// Token: 0x1700178F RID: 6031
		// (get) Token: 0x06003E59 RID: 15961 RVA: 0x000922DF File Offset: 0x000904DF
		// (set) Token: 0x06003E5A RID: 15962 RVA: 0x000922E7 File Offset: 0x000904E7
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidDel
		{
			get
			{
				return this.rsidDelField;
			}
			set
			{
				this.rsidDelField = value;
			}
		}

		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x06003E5B RID: 15963 RVA: 0x000922F0 File Offset: 0x000904F0
		// (set) Token: 0x06003E5C RID: 15964 RVA: 0x000922F8 File Offset: 0x000904F8
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidP
		{
			get
			{
				return this.rsidPField;
			}
			set
			{
				this.rsidPField = value;
			}
		}

		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x06003E5D RID: 15965 RVA: 0x00092301 File Offset: 0x00090501
		// (set) Token: 0x06003E5E RID: 15966 RVA: 0x00092309 File Offset: 0x00090509
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidRDefault
		{
			get
			{
				return this.rsidRDefaultField;
			}
			set
			{
				this.rsidRDefaultField = value;
			}
		}

		// Token: 0x06003E5F RID: 15967 RVA: 0x00092312 File Offset: 0x00090512
		public CT_PPr AddNewPPr()
		{
			if (this.pPrField == null)
			{
				this.pPrField = new CT_PPr();
			}
			return this.pPrField;
		}

		// Token: 0x06003E60 RID: 15968 RVA: 0x0009232D File Offset: 0x0009052D
		public void SetRArray(int pos, CT_R Run)
		{
			this.SetObject<CT_R>(ParagraphItemsChoiceType.r, pos, Run);
		}

		// Token: 0x06003E61 RID: 15969 RVA: 0x00092339 File Offset: 0x00090539
		public CT_R InsertNewR(int pos)
		{
			return this.InsertNewObject<CT_R>(ParagraphItemsChoiceType.r, pos);
		}

		// Token: 0x06003E62 RID: 15970 RVA: 0x00092344 File Offset: 0x00090544
		public int SizeOfRArray()
		{
			return this.SizeOfArray(ParagraphItemsChoiceType.r);
		}

		// Token: 0x06003E63 RID: 15971 RVA: 0x0009234E File Offset: 0x0009054E
		public void RemoveR(int pos)
		{
			this.RemoveObject(ParagraphItemsChoiceType.r, pos);
		}

		// Token: 0x06003E64 RID: 15972 RVA: 0x00092359 File Offset: 0x00090559
		public IEnumerable<CT_MarkupRange> GetCommentRangeStartList()
		{
			return this.GetObjectList<CT_MarkupRange>(ParagraphItemsChoiceType.commentRangeStart);
		}

		// Token: 0x06003E65 RID: 15973 RVA: 0x00092362 File Offset: 0x00090562
		public IEnumerable<CT_Hyperlink1> GetHyperlinkList()
		{
			return this.GetObjectList<CT_Hyperlink1>(ParagraphItemsChoiceType.hyperlink);
		}

		// Token: 0x06003E66 RID: 15974 RVA: 0x0009236C File Offset: 0x0009056C
		private List<T> GetObjectList<T>(ParagraphItemsChoiceType type) where T : class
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

		// Token: 0x06003E67 RID: 15975 RVA: 0x000923F0 File Offset: 0x000905F0
		private int SizeOfArray(ParagraphItemsChoiceType type)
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

		// Token: 0x06003E68 RID: 15976 RVA: 0x00092458 File Offset: 0x00090658
		private T GetObjectArray<T>(int p, ParagraphItemsChoiceType type) where T : class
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

		// Token: 0x06003E69 RID: 15977 RVA: 0x000924D0 File Offset: 0x000906D0
		private T InsertNewObject<T>(ParagraphItemsChoiceType type, int p) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				int num = this.GetObjectIndex(type, p);
				if (num == -1)
				{
					num = 0;
				}
				this.itemsElementNameField.Insert(num, type);
				this.itemsField.Insert(num, t);
			}
			return t;
		}

		// Token: 0x06003E6A RID: 15978 RVA: 0x0009253C File Offset: 0x0009073C
		private T AddNewObject<T>(ParagraphItemsChoiceType type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06003E6B RID: 15979 RVA: 0x00092598 File Offset: 0x00090798
		private void SetObject<T>(ParagraphItemsChoiceType type, int p, T obj) where T : class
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

		// Token: 0x06003E6C RID: 15980 RVA: 0x0009264C File Offset: 0x0009084C
		private int GetObjectIndex(ParagraphItemsChoiceType type, int p)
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

		// Token: 0x06003E6D RID: 15981 RVA: 0x00092690 File Offset: 0x00090890
		private void RemoveObject(ParagraphItemsChoiceType type, int p)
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

		// Token: 0x06003E6E RID: 15982 RVA: 0x000926FC File Offset: 0x000908FC
		public IList<CT_R> GetRList()
		{
			return this.GetObjectList<CT_R>(ParagraphItemsChoiceType.r);
		}

		// Token: 0x06003E6F RID: 15983 RVA: 0x00092706 File Offset: 0x00090906
		public int SizeOfBookmarkStartArray()
		{
			return this.SizeOfArray(ParagraphItemsChoiceType.bookmarkStart);
		}

		// Token: 0x06003E70 RID: 15984 RVA: 0x0009270F File Offset: 0x0009090F
		public int SizeOfBookmarkEndArray()
		{
			return this.SizeOfArray(ParagraphItemsChoiceType.bookmarkEnd);
		}

		// Token: 0x06003E71 RID: 15985 RVA: 0x00092718 File Offset: 0x00090918
		public CT_Bookmark GetBookmarkStartArray(int p)
		{
			return this.GetObjectArray<CT_Bookmark>(p, ParagraphItemsChoiceType.bookmarkStart);
		}

		// Token: 0x06003E72 RID: 15986 RVA: 0x00092722 File Offset: 0x00090922
		public IEnumerable<CT_Bookmark> GetBookmarkStartList()
		{
			return this.GetObjectList<CT_Bookmark>(ParagraphItemsChoiceType.bookmarkStart);
		}

		// Token: 0x040027F2 RID: 10226
		private CT_PPr pPrField;

		// Token: 0x040027F3 RID: 10227
		private ArrayList itemsField;

		// Token: 0x040027F4 RID: 10228
		private List<ParagraphItemsChoiceType> itemsElementNameField;

		// Token: 0x040027F5 RID: 10229
		private byte[] rsidRPrField;

		// Token: 0x040027F6 RID: 10230
		private byte[] rsidRField;

		// Token: 0x040027F7 RID: 10231
		private byte[] rsidDelField;

		// Token: 0x040027F8 RID: 10232
		private byte[] rsidPField;

		// Token: 0x040027F9 RID: 10233
		private byte[] rsidRDefaultField;
	}
}
