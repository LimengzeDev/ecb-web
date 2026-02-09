using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Shared;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000372 RID: 882
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_HdrFtr
	{
		// Token: 0x060023D3 RID: 9171 RVA: 0x0005D324 File Offset: 0x0005B524
		public CT_HdrFtr()
		{
			this.itemsElementNameField = new List<ItemsChoiceType8>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x0005D344 File Offset: 0x0005B544
		public static CT_HdrFtr Parse(CT_HdrFtr ctObj, XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ctObj.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ctObj.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ctObj.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ctObj.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ctObj.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.del);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ctObj.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.ins);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ctObj.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ctObj.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ctObj.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ctObj.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ctObj.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ctObj.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "p")
				{
					ctObj.Items.Add(CT_P.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.p);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ctObj.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ctObj.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ctObj.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.proofErr);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ctObj.Items.Add(CT_SdtBlock.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.sdt);
				}
				else if (xmlNode.LocalName == "tbl")
				{
					ctObj.Items.Add(CT_Tbl.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.tbl);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ctObj.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ctObj.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ctObj.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.oMathPara);
				}
				else if (xmlNode.LocalName == "altChunk")
				{
					ctObj.Items.Add(CT_AltChunk.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.altChunk);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ctObj.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ctObj.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ctObj.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ctObj.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ctObj.Items.Add(CT_CustomXmlBlock.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.customXml);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ctObj.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ctObj.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ctObj.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ctObj.ItemsElementName.Add(ItemsChoiceType8.customXmlInsRangeEnd);
				}
			}
			return ctObj;
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x0005DA0C File Offset: 0x0005BC0C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write(string.Format("<w:{0} ", nodeName));
			sw.Write("xmlns:ve=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" ");
			sw.Write("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" ");
			sw.Write("xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" ");
			sw.Write("xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" ");
			sw.Write("xmlns:wne=\"http://schemas.microsoft.com/office/word/2006/wordml\" ");
			sw.Write("xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" ");
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_TrackChange)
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
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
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
				else if (obj is CT_MarkupRange)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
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
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x060023D6 RID: 9174 RVA: 0x0005DE58 File Offset: 0x0005C058
		// (set) Token: 0x060023D7 RID: 9175 RVA: 0x0005DE60 File Offset: 0x0005C060
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("ins", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("altChunk", typeof(CT_AltChunk), Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("customXml", typeof(CT_CustomXmlBlock), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlInsRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlInsRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveFromRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("customXmlMoveFromRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("customXmlMoveToRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("del", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("moveFrom", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveFromRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("p", typeof(CT_P), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("sdt", typeof(CT_SdtBlock), Order = 0)]
		[XmlElement("tbl", typeof(CT_Tbl), Order = 0)]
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

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x060023D8 RID: 9176 RVA: 0x0005DE69 File Offset: 0x0005C069
		// (set) Token: 0x060023D9 RID: 9177 RVA: 0x0005DE71 File Offset: 0x0005C071
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public List<ItemsChoiceType8> ItemsElementName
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

		// Token: 0x060023DA RID: 9178 RVA: 0x0005DE7A File Offset: 0x0005C07A
		public CT_Tbl GetTblArray(int i)
		{
			return this.GetObjectArray<CT_Tbl>(i, ItemsChoiceType8.tbl);
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x0005DE85 File Offset: 0x0005C085
		public IList<CT_Tbl> GetTblList()
		{
			return this.GetObjectList<CT_Tbl>(ItemsChoiceType8.tbl);
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x0005DE8F File Offset: 0x0005C08F
		public CT_P AddNewP()
		{
			return this.AddNewObject<CT_P>(ItemsChoiceType8.p);
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x0005DE99 File Offset: 0x0005C099
		public void SetPArray(int i, CT_P cT_P)
		{
			this.SetObject<CT_P>(ItemsChoiceType8.p, i, cT_P);
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x0005DEA8 File Offset: 0x0005C0A8
		private List<T> GetObjectList<T>(ItemsChoiceType8 type) where T : class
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

		// Token: 0x060023DF RID: 9183 RVA: 0x0005DF2C File Offset: 0x0005C12C
		private int SizeOfArray(ItemsChoiceType8 type)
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

		// Token: 0x060023E0 RID: 9184 RVA: 0x0005DF94 File Offset: 0x0005C194
		private T GetObjectArray<T>(int p, ItemsChoiceType8 type) where T : class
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

		// Token: 0x060023E1 RID: 9185 RVA: 0x0005E00C File Offset: 0x0005C20C
		private T AddNewObject<T>(ItemsChoiceType8 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x0005E068 File Offset: 0x0005C268
		private void SetObject<T>(ItemsChoiceType8 type, int p, T obj) where T : class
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

		// Token: 0x060023E3 RID: 9187 RVA: 0x0005E11C File Offset: 0x0005C31C
		private int GetObjectIndex(ItemsChoiceType8 type, int p)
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

		// Token: 0x060023E4 RID: 9188 RVA: 0x0005E160 File Offset: 0x0005C360
		private void RemoveObject(ItemsChoiceType8 type, int p)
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

		// Token: 0x040014B8 RID: 5304
		private ArrayList itemsField;

		// Token: 0x040014B9 RID: 5305
		private List<ItemsChoiceType8> itemsElementNameField;
	}
}
