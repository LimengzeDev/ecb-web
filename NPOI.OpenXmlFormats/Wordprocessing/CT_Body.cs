using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002CE RID: 718
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Body
	{
		// Token: 0x06001F7A RID: 8058 RVA: 0x0004E7F2 File Offset: 0x0004C9F2
		public CT_Body()
		{
			this.itemsElementNameField = new List<DocumentBodyItemChoiceType>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x0004E810 File Offset: 0x0004CA10
		public static CT_Body Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Body ct_Body = new CT_Body();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "moveTo")
				{
					ct_Body.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.moveTo);
				}
				else if (xmlNode.LocalName == "sectPr")
				{
					ct_Body.sectPr = CT_SectPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_Body.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.oMathPara);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_Body.Items.Add(CT_CustomXmlBlock.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.customXml);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_Body.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.oMath);
				}
				else if (xmlNode.LocalName == "altChunk")
				{
					ct_Body.Items.Add(CT_AltChunk.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.altChunk);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_Body.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_Body.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_Body.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_Body.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_Body.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_Body.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_Body.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_Body.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_Body.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_Body.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_Body.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_Body.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_Body.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_Body.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_Body.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_Body.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_Body.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_Body.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_Body.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "p")
				{
					ct_Body.Items.Add(CT_P.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.p);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_Body.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_Body.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_Body.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.proofErr);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_Body.Items.Add(CT_SdtBlock.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.sdt);
				}
				else if (xmlNode.LocalName == "tbl")
				{
					ct_Body.Items.Add(CT_Tbl.Parse(xmlNode, namespaceManager));
					ct_Body.ItemsElementName.Add(DocumentBodyItemChoiceType.tbl);
				}
			}
			return ct_Body;
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x0004EF04 File Offset: 0x0004D104
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			int num = 0;
			foreach (object obj in this.Items)
			{
				if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.moveTo)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
				}
				else if (obj is CT_OMathPara)
				{
					((CT_OMathPara)obj).Write(sw, "oMathPara");
				}
				else if (obj is CT_CustomXmlBlock)
				{
					((CT_CustomXmlBlock)obj).Write(sw, "customXml");
				}
				else if (obj is CT_OMath)
				{
					((CT_OMath)obj).Write(sw, "oMath");
				}
				else if (obj is CT_AltChunk)
				{
					((CT_AltChunk)obj).Write(sw, "altChunk");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.bookmarkEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
				else if (obj is CT_Bookmark && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.bookmarkStart)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.commentRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.commentRangeStart)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.customXmlDelRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.customXmlDelRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.customXmlInsRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.customXmlInsRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.customXmlMoveFromRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.customXmlMoveFromRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.customXmlMoveToRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.customXmlMoveToRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.del)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.ins)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.moveFrom)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.moveFromRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
				else if (obj is CT_MoveBookmark && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.moveFromRangeStart)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.moveToRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "moveToRangeEnd");
				}
				else if (obj is CT_MoveBookmark && this.itemsElementNameField[num] == DocumentBodyItemChoiceType.moveToRangeStart)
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
				else if (obj is CT_PermStart)
				{
					((CT_PermStart)obj).Write(sw, "permStart");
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
				num++;
			}
			if (this.sectPr != null)
			{
				this.sectPr.Write(sw, "sectPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06001F7D RID: 8061 RVA: 0x0004F460 File Offset: 0x0004D660
		// (set) Token: 0x06001F7E RID: 8062 RVA: 0x0004F468 File Offset: 0x0004D668
		[XmlElement("customXml", typeof(CT_CustomXmlBlock), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("p", typeof(CT_P), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("sdt", typeof(CT_SdtBlock), Order = 0)]
		[XmlElement("tbl", typeof(CT_Tbl), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("altChunk", typeof(CT_AltChunk), Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("del", Type = typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("ins", Type = typeof(CT_RunTrackChange), Order = 0)]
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

		// Token: 0x06001F7F RID: 8063 RVA: 0x0004F474 File Offset: 0x0004D674
		public CT_P AddNewP()
		{
			CT_P ct_P = new CT_P();
			lock (this)
			{
				this.itemsField.Add(ct_P);
				this.itemsElementNameField.Add(DocumentBodyItemChoiceType.p);
			}
			return ct_P;
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06001F80 RID: 8064 RVA: 0x0004F4CC File Offset: 0x0004D6CC
		// (set) Token: 0x06001F81 RID: 8065 RVA: 0x0004F4D4 File Offset: 0x0004D6D4
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public List<DocumentBodyItemChoiceType> ItemsElementName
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

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x0004F4DD File Offset: 0x0004D6DD
		// (set) Token: 0x06001F83 RID: 8067 RVA: 0x0004F4E5 File Offset: 0x0004D6E5
		[XmlElement(Order = 2)]
		public CT_SectPr sectPr
		{
			get
			{
				return this.sectPrField;
			}
			set
			{
				this.sectPrField = value;
			}
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x0004F4F0 File Offset: 0x0004D6F0
		public CT_Tbl AddNewTbl()
		{
			CT_Tbl ct_Tbl = new CT_Tbl();
			lock (this)
			{
				this.itemsField.Add(ct_Tbl);
				this.itemsElementNameField.Add(DocumentBodyItemChoiceType.tbl);
			}
			return ct_Tbl;
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x0004F548 File Offset: 0x0004D748
		public int sizeOfTblArray()
		{
			return this.SizeOfArray(DocumentBodyItemChoiceType.tbl);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x0004F552 File Offset: 0x0004D752
		public List<CT_Tbl> getTblArray()
		{
			return this.GetObjectList<CT_Tbl>(DocumentBodyItemChoiceType.tbl);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x0004F55C File Offset: 0x0004D75C
		public CT_Tbl insertNewTbl(int paramInt)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x0004F563 File Offset: 0x0004D763
		public void removeTbl(int paramInt)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x0004F56A File Offset: 0x0004D76A
		public CT_Tbl GetTblArray(int i)
		{
			return this.GetObjectArray<CT_Tbl>(i, DocumentBodyItemChoiceType.tbl);
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x0004F575 File Offset: 0x0004D775
		public void SetTblArray(int pos, CT_Tbl cT_Tbl)
		{
			this.SetObject<CT_Tbl>(DocumentBodyItemChoiceType.tbl, pos, cT_Tbl);
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x0004F581 File Offset: 0x0004D781
		public CT_Tbl[] GetTblArray()
		{
			return this.GetObjectList<CT_Tbl>(DocumentBodyItemChoiceType.tbl).ToArray();
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x0004F590 File Offset: 0x0004D790
		public CT_P GetPArray(int p)
		{
			return this.GetObjectArray<CT_P>(p, DocumentBodyItemChoiceType.p);
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x0004F59B File Offset: 0x0004D79B
		public void RemoveP(int paraPos)
		{
			this.RemoveObject(DocumentBodyItemChoiceType.p, paraPos);
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x0004F5A6 File Offset: 0x0004D7A6
		public void RemoveTbl(int tablePos)
		{
			this.RemoveObject(DocumentBodyItemChoiceType.tbl, tablePos);
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x0004F5B1 File Offset: 0x0004D7B1
		public CT_SdtBlock AddNewSdt()
		{
			return this.AddNewObject<CT_SdtBlock>(DocumentBodyItemChoiceType.sdt);
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0004F5BC File Offset: 0x0004D7BC
		private List<T> GetObjectList<T>(DocumentBodyItemChoiceType type) where T : class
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

		// Token: 0x06001F91 RID: 8081 RVA: 0x0004F640 File Offset: 0x0004D840
		private int SizeOfArray(DocumentBodyItemChoiceType type)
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

		// Token: 0x06001F92 RID: 8082 RVA: 0x0004F6A8 File Offset: 0x0004D8A8
		private T GetObjectArray<T>(int p, DocumentBodyItemChoiceType type) where T : class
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

		// Token: 0x06001F93 RID: 8083 RVA: 0x0004F720 File Offset: 0x0004D920
		private T AddNewObject<T>(DocumentBodyItemChoiceType type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x0004F77C File Offset: 0x0004D97C
		private void SetObject<T>(DocumentBodyItemChoiceType type, int p, T obj) where T : class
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

		// Token: 0x06001F95 RID: 8085 RVA: 0x0004F830 File Offset: 0x0004DA30
		private int GetObjectIndex(DocumentBodyItemChoiceType type, int p)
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

		// Token: 0x06001F96 RID: 8086 RVA: 0x0004F874 File Offset: 0x0004DA74
		private void RemoveObject(DocumentBodyItemChoiceType type, int p)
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

		// Token: 0x06001F97 RID: 8087 RVA: 0x0004F8E0 File Offset: 0x0004DAE0
		public void SetPArray(int pos, CT_P cT_P)
		{
			this.SetObject<CT_P>(DocumentBodyItemChoiceType.p, pos, cT_P);
		}

		// Token: 0x040010C5 RID: 4293
		private ArrayList itemsField;

		// Token: 0x040010C6 RID: 4294
		private List<DocumentBodyItemChoiceType> itemsElementNameField;

		// Token: 0x040010C7 RID: 4295
		private CT_SectPr sectPrField;
	}
}
