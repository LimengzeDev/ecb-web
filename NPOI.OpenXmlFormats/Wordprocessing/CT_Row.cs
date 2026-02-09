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
	// Token: 0x0200067B RID: 1659
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Row
	{
		// Token: 0x0600460F RID: 17935 RVA: 0x000A9A7C File Offset: 0x000A7C7C
		public CT_Row()
		{
			this.itemsElementNameField = new List<ItemsChoiceTableRowType>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17001A8F RID: 6799
		// (get) Token: 0x06004610 RID: 17936 RVA: 0x000A9A9A File Offset: 0x000A7C9A
		[XmlIgnore]
		public object Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x06004611 RID: 17937 RVA: 0x000A9AA4 File Offset: 0x000A7CA4
		public static CT_Row Parse(XmlNode node, XmlNamespaceManager namespaceManager, object parent)
		{
			if (node == null)
			{
				return null;
			}
			CT_Row ct_Row = new CT_Row();
			if (parent != null)
			{
				ct_Row.parent = parent;
			}
			ct_Row.rsidRPr = XmlHelper.ReadBytes(node.Attributes["w:rsidRPr"]);
			ct_Row.rsidR = XmlHelper.ReadBytes(node.Attributes["w:rsidR"]);
			ct_Row.rsidDel = XmlHelper.ReadBytes(node.Attributes["w:rsidDel"]);
			ct_Row.rsidTr = XmlHelper.ReadBytes(node.Attributes["w:rsidTr"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tblPrEx")
				{
					ct_Row.tblPrEx = CT_TblPrEx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "trPr")
				{
					ct_Row.trPr = CT_TrPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_Row.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_Row.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_Row.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_Row.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_Row.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_Row.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_Row.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_Row.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.del);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_Row.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.moveTo);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_Row.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_Row.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.oMathPara);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_Row.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_Row.Items.Add(CT_CustomXmlCell.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_Row.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_Row.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_Row.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_Row.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_Row.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_Row.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_Row.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_Row.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_Row.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_Row.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_Row.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_Row.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_Row.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.proofErr);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_Row.Items.Add(CT_SdtCell.Parse(xmlNode, namespaceManager));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.sdt);
				}
				else if (xmlNode.LocalName == "tc")
				{
					ct_Row.Items.Add(CT_Tc.Parse(xmlNode, namespaceManager, ct_Row));
					ct_Row.ItemsElementName.Add(ItemsChoiceTableRowType.tc);
				}
			}
			return ct_Row;
		}

		// Token: 0x06004612 RID: 17938 RVA: 0x000AA1C4 File Offset: 0x000A83C4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:rsidRPr", this.rsidRPr);
			XmlHelper.WriteAttribute(sw, "w:rsidR", this.rsidR);
			XmlHelper.WriteAttribute(sw, "w:rsidDel", this.rsidDel);
			XmlHelper.WriteAttribute(sw, "w:rsidTr", this.rsidTr);
			sw.Write(">");
			if (this.tblPrEx != null)
			{
				this.tblPrEx.Write(sw, "tblPrEx");
			}
			if (this.trPr != null)
			{
				this.trPr.Write(sw, "trPr");
			}
			foreach (object obj in this.Items)
			{
				if (obj is CT_Bookmark)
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
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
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
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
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
				else if (obj is CT_CustomXmlCell)
				{
					((CT_CustomXmlCell)obj).Write(sw, "customXml");
				}
				else if (obj is CT_TrackChange)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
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
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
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
				else if (obj is CT_SdtCell)
				{
					((CT_SdtCell)obj).Write(sw, "sdt");
				}
				else if (obj is CT_Tc)
				{
					((CT_Tc)obj).Write(sw, "tc");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x06004613 RID: 17939 RVA: 0x000AA600 File Offset: 0x000A8800
		public void RemoveTc(int pos)
		{
			this.RemoveObject(ItemsChoiceTableRowType.tc, pos);
		}

		// Token: 0x17001A90 RID: 6800
		// (get) Token: 0x06004614 RID: 17940 RVA: 0x000AA60B File Offset: 0x000A880B
		// (set) Token: 0x06004615 RID: 17941 RVA: 0x000AA613 File Offset: 0x000A8813
		[XmlElement(Order = 0)]
		public CT_TblPrEx tblPrEx
		{
			get
			{
				return this.tblPrExField;
			}
			set
			{
				this.tblPrExField = value;
			}
		}

		// Token: 0x17001A91 RID: 6801
		// (get) Token: 0x06004616 RID: 17942 RVA: 0x000AA61C File Offset: 0x000A881C
		// (set) Token: 0x06004617 RID: 17943 RVA: 0x000AA624 File Offset: 0x000A8824
		[XmlElement(Order = 1)]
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

		// Token: 0x17001A92 RID: 6802
		// (get) Token: 0x06004618 RID: 17944 RVA: 0x000AA62D File Offset: 0x000A882D
		// (set) Token: 0x06004619 RID: 17945 RVA: 0x000AA635 File Offset: 0x000A8835
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 2)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 2)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 2)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 2)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 2)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 2)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 2)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 2)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 2)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 2)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 2)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 2)]
		[XmlElement("customXml", typeof(CT_CustomXmlCell), Order = 2)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 2)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 2)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 2)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 2)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 2)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 2)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 2)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 2)]
		[XmlElement("sdt", typeof(CT_SdtCell), Order = 2)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 2)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 2)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 2)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 2)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 2)]
		[XmlElement("tc", typeof(CT_Tc), Order = 2)]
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

		// Token: 0x17001A93 RID: 6803
		// (get) Token: 0x0600461A RID: 17946 RVA: 0x000AA63E File Offset: 0x000A883E
		// (set) Token: 0x0600461B RID: 17947 RVA: 0x000AA646 File Offset: 0x000A8846
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 3)]
		public List<ItemsChoiceTableRowType> ItemsElementName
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

		// Token: 0x17001A94 RID: 6804
		// (get) Token: 0x0600461C RID: 17948 RVA: 0x000AA64F File Offset: 0x000A884F
		// (set) Token: 0x0600461D RID: 17949 RVA: 0x000AA657 File Offset: 0x000A8857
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

		// Token: 0x17001A95 RID: 6805
		// (get) Token: 0x0600461E RID: 17950 RVA: 0x000AA660 File Offset: 0x000A8860
		// (set) Token: 0x0600461F RID: 17951 RVA: 0x000AA668 File Offset: 0x000A8868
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

		// Token: 0x17001A96 RID: 6806
		// (get) Token: 0x06004620 RID: 17952 RVA: 0x000AA671 File Offset: 0x000A8871
		// (set) Token: 0x06004621 RID: 17953 RVA: 0x000AA679 File Offset: 0x000A8879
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

		// Token: 0x17001A97 RID: 6807
		// (get) Token: 0x06004622 RID: 17954 RVA: 0x000AA682 File Offset: 0x000A8882
		// (set) Token: 0x06004623 RID: 17955 RVA: 0x000AA68A File Offset: 0x000A888A
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidTr
		{
			get
			{
				return this.rsidTrField;
			}
			set
			{
				this.rsidTrField = value;
			}
		}

		// Token: 0x17001A98 RID: 6808
		// (get) Token: 0x06004624 RID: 17956 RVA: 0x000AA693 File Offset: 0x000A8893
		// (set) Token: 0x06004625 RID: 17957 RVA: 0x000AA69B File Offset: 0x000A889B
		[XmlIgnore]
		public CT_Tbl Table
		{
			get
			{
				return this._table;
			}
			set
			{
				this._table = value;
			}
		}

		// Token: 0x06004626 RID: 17958 RVA: 0x000AA6A4 File Offset: 0x000A88A4
		public IList<CT_Tc> GetTcList()
		{
			return this.GetObjectList<CT_Tc>(ItemsChoiceTableRowType.tc);
		}

		// Token: 0x06004627 RID: 17959 RVA: 0x000AA6AE File Offset: 0x000A88AE
		public bool IsSetTrPr()
		{
			return this.trPrField != null && this.trPrField.Items.Count > 0;
		}

		// Token: 0x06004628 RID: 17960 RVA: 0x000AA6CD File Offset: 0x000A88CD
		public CT_TrPr AddNewTrPr()
		{
			if (this.trPrField == null)
			{
				this.trPrField = new CT_TrPr();
			}
			return this.trPrField;
		}

		// Token: 0x06004629 RID: 17961 RVA: 0x000AA6E8 File Offset: 0x000A88E8
		public CT_Tc AddNewTc()
		{
			return this.AddNewObject<CT_Tc>(ItemsChoiceTableRowType.tc);
		}

		// Token: 0x0600462A RID: 17962 RVA: 0x000AA6F2 File Offset: 0x000A88F2
		public int SizeOfTcArray()
		{
			return this.SizeOfArray(ItemsChoiceTableRowType.tc);
		}

		// Token: 0x0600462B RID: 17963 RVA: 0x000AA6FC File Offset: 0x000A88FC
		public CT_Tc GetTcArray(int p)
		{
			return this.GetObjectArray<CT_Tc>(p, ItemsChoiceTableRowType.tc);
		}

		// Token: 0x0600462C RID: 17964 RVA: 0x000AA708 File Offset: 0x000A8908
		private List<T> GetObjectList<T>(ItemsChoiceTableRowType type) where T : class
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

		// Token: 0x0600462D RID: 17965 RVA: 0x000AA78C File Offset: 0x000A898C
		private int SizeOfArray(ItemsChoiceTableRowType type)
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

		// Token: 0x0600462E RID: 17966 RVA: 0x000AA7F4 File Offset: 0x000A89F4
		private T GetObjectArray<T>(int p, ItemsChoiceTableRowType type) where T : class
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

		// Token: 0x0600462F RID: 17967 RVA: 0x000AA86C File Offset: 0x000A8A6C
		private T InsertNewObject<T>(ItemsChoiceTableRowType type, int p) where T : class, new()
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

		// Token: 0x06004630 RID: 17968 RVA: 0x000AA8D0 File Offset: 0x000A8AD0
		private T AddNewObject<T>(ItemsChoiceTableRowType type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06004631 RID: 17969 RVA: 0x000AA92C File Offset: 0x000A8B2C
		private void SetObject<T>(ItemsChoiceTableRowType type, int p, T obj) where T : class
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

		// Token: 0x06004632 RID: 17970 RVA: 0x000AA9E0 File Offset: 0x000A8BE0
		private int GetObjectIndex(ItemsChoiceTableRowType type, int p)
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

		// Token: 0x06004633 RID: 17971 RVA: 0x000AAA24 File Offset: 0x000A8C24
		private void RemoveObject(ItemsChoiceTableRowType type, int p)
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

		// Token: 0x04002BFE RID: 11262
		private CT_TblPrEx tblPrExField;

		// Token: 0x04002BFF RID: 11263
		private CT_TrPr trPrField;

		// Token: 0x04002C00 RID: 11264
		private ArrayList itemsField;

		// Token: 0x04002C01 RID: 11265
		private List<ItemsChoiceTableRowType> itemsElementNameField;

		// Token: 0x04002C02 RID: 11266
		private byte[] rsidRPrField;

		// Token: 0x04002C03 RID: 11267
		private byte[] rsidRField;

		// Token: 0x04002C04 RID: 11268
		private byte[] rsidDelField;

		// Token: 0x04002C05 RID: 11269
		private byte[] rsidTrField;

		// Token: 0x04002C06 RID: 11270
		private object parent;

		// Token: 0x04002C07 RID: 11271
		private CT_Tbl _table;
	}
}
