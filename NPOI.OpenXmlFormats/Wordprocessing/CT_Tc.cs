using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200066B RID: 1643
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Tc
	{
		// Token: 0x06004560 RID: 17760 RVA: 0x000A6C64 File Offset: 0x000A4E64
		public CT_Tc()
		{
			this.itemsElementNameField = new List<ItemsChoiceTableCellType>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17001A56 RID: 6742
		// (get) Token: 0x06004561 RID: 17761 RVA: 0x000A6C82 File Offset: 0x000A4E82
		// (set) Token: 0x06004562 RID: 17762 RVA: 0x000A6C8A File Offset: 0x000A4E8A
		[XmlElement(Order = 0)]
		public CT_TcPr tcPr
		{
			get
			{
				return this.tcPrField;
			}
			set
			{
				this.tcPrField = value;
			}
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x000A6C94 File Offset: 0x000A4E94
		public static CT_Tc Parse(XmlNode node, XmlNamespaceManager namespaceManager, object parent)
		{
			if (node == null)
			{
				return null;
			}
			CT_Tc ct_Tc = new CT_Tc();
			if (parent != null)
			{
				ct_Tc.parent = parent;
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_Tc.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "tcPr")
				{
					ct_Tc.tcPr = CT_TcPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_Tc.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_Tc.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.oMathPara);
				}
				else if (xmlNode.LocalName == "altChunk")
				{
					ct_Tc.Items.Add(CT_AltChunk.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.altChunk);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_Tc.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_Tc.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.bookmarkStart);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_Tc.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_Tc.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_Tc.Items.Add(CT_CustomXmlBlock.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_Tc.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_Tc.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_Tc.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_Tc.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_Tc.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_Tc.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_Tc.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_Tc.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_Tc.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_Tc.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_Tc.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_Tc.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_Tc.Items.Add(CT_SdtBlock.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.sdt);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_Tc.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_Tc.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_Tc.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "p")
				{
					ct_Tc.Items.Add(CT_P.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.p);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_Tc.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.permEnd);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_Tc.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.proofErr);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_Tc.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.permStart);
				}
				else if (xmlNode.LocalName == "tbl")
				{
					ct_Tc.Items.Add(CT_Tbl.Parse(xmlNode, namespaceManager));
					ct_Tc.ItemsElementName.Add(ItemsChoiceTableCellType.tbl);
				}
			}
			return ct_Tc;
		}

		// Token: 0x06004564 RID: 17764 RVA: 0x000A7390 File Offset: 0x000A5590
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.tcPr != null)
			{
				this.tcPr.Write(sw, "tcPr");
			}
			foreach (object obj in this.Items)
			{
				if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_AltChunk)
				{
					((CT_AltChunk)obj).Write(sw, "altChunk");
				}
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
				else if (obj is CT_Bookmark)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_MoveBookmark)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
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
				else if (obj is CT_SdtBlock)
				{
					((CT_SdtBlock)obj).Write(sw, "sdt");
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
				else if (obj is CT_P)
				{
					((CT_P)obj).Write(sw, "p");
				}
				else if (obj is CT_Perm)
				{
					((CT_Perm)obj).Write(sw, "permEnd");
				}
				else if (obj is CT_ProofErr)
				{
					((CT_ProofErr)obj).Write(sw, "proofErr");
				}
				else if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
				}
				else if (obj is CT_Tbl)
				{
					((CT_Tbl)obj).Write(sw, "tbl");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A57 RID: 6743
		// (get) Token: 0x06004565 RID: 17765 RVA: 0x000A77A8 File Offset: 0x000A59A8
		// (set) Token: 0x06004566 RID: 17766 RVA: 0x000A77B0 File Offset: 0x000A59B0
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 1)]
		[XmlElement("altChunk", typeof(CT_AltChunk), Order = 1)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 1)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 1)]
		[XmlElement("customXml", typeof(CT_CustomXmlBlock), Order = 1)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 1)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 1)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 1)]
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
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 1)]
		[XmlElement("sdt", typeof(CT_SdtBlock), Order = 1)]
		[XmlElement("tbl", typeof(CT_Tbl), Order = 1)]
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

		// Token: 0x17001A58 RID: 6744
		// (get) Token: 0x06004567 RID: 17767 RVA: 0x000A77B9 File Offset: 0x000A59B9
		// (set) Token: 0x06004568 RID: 17768 RVA: 0x000A77C1 File Offset: 0x000A59C1
		[XmlElement("ItemsElementName", Order = 2)]
		[XmlIgnore]
		public List<ItemsChoiceTableCellType> ItemsElementName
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

		// Token: 0x17001A59 RID: 6745
		// (get) Token: 0x06004569 RID: 17769 RVA: 0x000A77CA File Offset: 0x000A59CA
		[XmlIgnore]
		public object Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x0600456A RID: 17770 RVA: 0x000A77D4 File Offset: 0x000A59D4
		private List<T> GetObjectList<T>(ItemsChoiceTableCellType type) where T : class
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

		// Token: 0x0600456B RID: 17771 RVA: 0x000A7858 File Offset: 0x000A5A58
		private int SizeOfArray(ItemsChoiceTableCellType type)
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

		// Token: 0x0600456C RID: 17772 RVA: 0x000A78C0 File Offset: 0x000A5AC0
		private T GetObjectArray<T>(int p, ItemsChoiceTableCellType type) where T : class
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

		// Token: 0x0600456D RID: 17773 RVA: 0x000A7938 File Offset: 0x000A5B38
		private int GetObjectIndex(ItemsChoiceTableCellType type, int p)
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

		// Token: 0x0600456E RID: 17774 RVA: 0x000A797C File Offset: 0x000A5B7C
		private void RemoveObject(ItemsChoiceTableCellType type, int p)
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

		// Token: 0x0600456F RID: 17775 RVA: 0x000A79E8 File Offset: 0x000A5BE8
		private void SetObject<T>(ItemsChoiceTableCellType type, int p, T obj) where T : class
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

		// Token: 0x06004570 RID: 17776 RVA: 0x000A7A9C File Offset: 0x000A5C9C
		private T AddNewObject<T>(ItemsChoiceTableCellType type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06004571 RID: 17777 RVA: 0x000A7AF8 File Offset: 0x000A5CF8
		public CT_P AddNewP()
		{
			return this.AddNewObject<CT_P>(ItemsChoiceTableCellType.p);
		}

		// Token: 0x06004572 RID: 17778 RVA: 0x000A7B02 File Offset: 0x000A5D02
		public IList<CT_P> GetPList()
		{
			return this.GetObjectList<CT_P>(ItemsChoiceTableCellType.p);
		}

		// Token: 0x06004573 RID: 17779 RVA: 0x000A7B0C File Offset: 0x000A5D0C
		public int SizeOfPArray()
		{
			return this.SizeOfArray(ItemsChoiceTableCellType.p);
		}

		// Token: 0x06004574 RID: 17780 RVA: 0x000A7B16 File Offset: 0x000A5D16
		public void SetPArray(int p, CT_P cT_P)
		{
			this.SetObject<CT_P>(ItemsChoiceTableCellType.p, p, cT_P);
		}

		// Token: 0x06004575 RID: 17781 RVA: 0x000A7B22 File Offset: 0x000A5D22
		public void RemoveP(int pos)
		{
			this.RemoveObject(ItemsChoiceTableCellType.p, pos);
		}

		// Token: 0x06004576 RID: 17782 RVA: 0x000A7B2D File Offset: 0x000A5D2D
		public CT_P GetPArray(int p)
		{
			return this.GetObjectArray<CT_P>(p, ItemsChoiceTableCellType.p);
		}

		// Token: 0x06004577 RID: 17783 RVA: 0x000A7B38 File Offset: 0x000A5D38
		public IList<CT_Tbl> GetTblList()
		{
			return this.GetObjectList<CT_Tbl>(ItemsChoiceTableCellType.tbl);
		}

		// Token: 0x06004578 RID: 17784 RVA: 0x000A7B42 File Offset: 0x000A5D42
		public CT_Tbl GetTblArray(int p)
		{
			return this.GetObjectArray<CT_Tbl>(p, ItemsChoiceTableCellType.tbl);
		}

		// Token: 0x06004579 RID: 17785 RVA: 0x000A7B4D File Offset: 0x000A5D4D
		public CT_TcPr AddNewTcPr()
		{
			this.tcPrField = new CT_TcPr();
			return this.tcPrField;
		}

		// Token: 0x0600457A RID: 17786 RVA: 0x000A7B60 File Offset: 0x000A5D60
		public bool IsSetTcPr()
		{
			return this.tcPrField != null;
		}

		// Token: 0x04002BA0 RID: 11168
		private CT_TcPr tcPrField;

		// Token: 0x04002BA1 RID: 11169
		private ArrayList itemsField;

		// Token: 0x04002BA2 RID: 11170
		private List<ItemsChoiceTableCellType> itemsElementNameField;

		// Token: 0x04002BA3 RID: 11171
		private object parent;
	}
}
