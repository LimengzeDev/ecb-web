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
	// Token: 0x0200037C RID: 892
	[XmlRoot("endnote", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FtnEdn
	{
		// Token: 0x06002406 RID: 9222 RVA: 0x0005E754 File Offset: 0x0005C954
		public static CT_FtnEdn Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FtnEdn ct_FtnEdn = new CT_FtnEdn();
			if (node.Attributes["w:type"] != null)
			{
				ct_FtnEdn.type = (ST_FtnEdn)Enum.Parse(typeof(ST_FtnEdn), node.Attributes["w:type"].Value);
			}
			ct_FtnEdn.id = XmlHelper.ReadString(node.Attributes["w:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customXmlDelRangeStart")
				{
					ct_FtnEdn.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.customXmlDelRangeStart);
				}
				else if (xmlNode.LocalName == "moveToRangeEnd")
				{
					ct_FtnEdn.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.moveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeEnd")
				{
					ct_FtnEdn.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.customXmlMoveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_FtnEdn.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.ins);
				}
				else if (xmlNode.LocalName == "customXmlDelRangeEnd")
				{
					ct_FtnEdn.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.customXmlDelRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeEnd")
				{
					ct_FtnEdn.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.customXmlInsRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlInsRangeStart")
				{
					ct_FtnEdn.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.customXmlInsRangeStart);
				}
				else if (xmlNode.LocalName == "moveTo")
				{
					ct_FtnEdn.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.moveTo);
				}
				else if (xmlNode.LocalName == "moveToRangeStart")
				{
					ct_FtnEdn.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.moveToRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveFromRangeStart")
				{
					ct_FtnEdn.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.customXmlMoveFromRangeStart);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeEnd")
				{
					ct_FtnEdn.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.customXmlMoveToRangeEnd);
				}
				else if (xmlNode.LocalName == "customXmlMoveToRangeStart")
				{
					ct_FtnEdn.Items.Add(CT_TrackChange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.customXmlMoveToRangeStart);
				}
				else if (xmlNode.LocalName == "del")
				{
					ct_FtnEdn.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.del);
				}
				else if (xmlNode.LocalName == "p")
				{
					ct_FtnEdn.Items.Add(CT_P.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.p);
				}
				else if (xmlNode.LocalName == "permEnd")
				{
					ct_FtnEdn.Items.Add(CT_Perm.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.permEnd);
				}
				else if (xmlNode.LocalName == "permStart")
				{
					ct_FtnEdn.Items.Add(CT_PermStart.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.permStart);
				}
				else if (xmlNode.LocalName == "proofErr")
				{
					ct_FtnEdn.Items.Add(CT_ProofErr.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.proofErr);
				}
				else if (xmlNode.LocalName == "sdt")
				{
					ct_FtnEdn.Items.Add(CT_SdtBlock.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.sdt);
				}
				else if (xmlNode.LocalName == "moveFrom")
				{
					ct_FtnEdn.Items.Add(CT_RunTrackChange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.moveFrom);
				}
				else if (xmlNode.LocalName == "moveFromRangeEnd")
				{
					ct_FtnEdn.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.moveFromRangeEnd);
				}
				else if (xmlNode.LocalName == "tbl")
				{
					ct_FtnEdn.Items.Add(CT_Tbl.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.tbl);
				}
				else if (xmlNode.LocalName == "moveFromRangeStart")
				{
					ct_FtnEdn.Items.Add(CT_MoveBookmark.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.moveFromRangeStart);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_FtnEdn.Items.Add(CT_OMath.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.oMath);
				}
				else if (xmlNode.LocalName == "oMathPara")
				{
					ct_FtnEdn.Items.Add(CT_OMathPara.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.oMathPara);
				}
				else if (xmlNode.LocalName == "altChunk")
				{
					ct_FtnEdn.Items.Add(CT_AltChunk.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.altChunk);
				}
				else if (xmlNode.LocalName == "bookmarkEnd")
				{
					ct_FtnEdn.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.bookmarkEnd);
				}
				else if (xmlNode.LocalName == "bookmarkStart")
				{
					ct_FtnEdn.Items.Add(CT_Bookmark.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.bookmarkStart);
				}
				else if (xmlNode.LocalName == "commentRangeEnd")
				{
					ct_FtnEdn.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.commentRangeEnd);
				}
				else if (xmlNode.LocalName == "commentRangeStart")
				{
					ct_FtnEdn.Items.Add(CT_MarkupRange.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.commentRangeStart);
				}
				else if (xmlNode.LocalName == "customXml")
				{
					ct_FtnEdn.Items.Add(CT_CustomXmlBlock.Parse(xmlNode, namespaceManager));
					ct_FtnEdn.ItemsElementName.Add(ItemsChoiceType7.customXml);
				}
			}
			return ct_FtnEdn;
		}

		// Token: 0x06002407 RID: 9223 RVA: 0x0005EE80 File Offset: 0x0005D080
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "w:id", this.id);
			sw.Write(">");
			int num = 0;
			foreach (object obj in this.Items)
			{
				if (obj is CT_TrackChange && this.itemsElementNameField[num] == ItemsChoiceType7.customXmlDelRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlDelRangeStart");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType7.moveToRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "moveToRangeEnd");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ItemsChoiceType7.customXmlMoveFromRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveFromRangeEnd");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ItemsChoiceType7.ins)
				{
					((CT_RunTrackChange)obj).Write(sw, "ins");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ItemsChoiceType7.customXmlDelRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlDelRangeEnd");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ItemsChoiceType7.customXmlInsRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlInsRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ItemsChoiceType7.customXmlInsRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlInsRangeStart");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ItemsChoiceType7.moveTo)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveTo");
				}
				else if (obj is CT_MoveBookmark && this.itemsElementNameField[num] == ItemsChoiceType7.moveToRangeStart)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveToRangeStart");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ItemsChoiceType7.customXmlMoveFromRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveFromRangeStart");
				}
				else if (obj is CT_Markup && this.itemsElementNameField[num] == ItemsChoiceType7.customXmlMoveToRangeEnd)
				{
					((CT_Markup)obj).Write(sw, "customXmlMoveToRangeEnd");
				}
				else if (obj is CT_TrackChange && this.itemsElementNameField[num] == ItemsChoiceType7.customXmlMoveToRangeStart)
				{
					((CT_TrackChange)obj).Write(sw, "customXmlMoveToRangeStart");
				}
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ItemsChoiceType7.del)
				{
					((CT_RunTrackChange)obj).Write(sw, "del");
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
				else if (obj is CT_RunTrackChange && this.itemsElementNameField[num] == ItemsChoiceType7.moveFrom)
				{
					((CT_RunTrackChange)obj).Write(sw, "moveFrom");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType7.moveFromRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "moveFromRangeEnd");
				}
				else if (obj is CT_Tbl)
				{
					((CT_Tbl)obj).Write(sw, "tbl");
				}
				else if (obj is CT_MoveBookmark && this.itemsElementNameField[num] == ItemsChoiceType7.moveFromRangeStart)
				{
					((CT_MoveBookmark)obj).Write(sw, "moveFromRangeStart");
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
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType7.bookmarkEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "bookmarkEnd");
				}
				else if (obj is CT_Bookmark && this.itemsElementNameField[num] == ItemsChoiceType7.bookmarkStart)
				{
					((CT_Bookmark)obj).Write(sw, "bookmarkStart");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType7.commentRangeEnd)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeEnd");
				}
				else if (obj is CT_MarkupRange && this.itemsElementNameField[num] == ItemsChoiceType7.commentRangeStart)
				{
					((CT_MarkupRange)obj).Write(sw, "commentRangeStart");
				}
				else if (obj is CT_CustomXmlBlock)
				{
					((CT_CustomXmlBlock)obj).Write(sw, "customXml");
				}
				num++;
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06002408 RID: 9224 RVA: 0x0005F3F0 File Offset: 0x0005D5F0
		// (set) Token: 0x06002409 RID: 9225 RVA: 0x0005F3F8 File Offset: 0x0005D5F8
		[XmlElement("bookmarkStart", typeof(CT_Bookmark), Order = 0)]
		[XmlElement("oMath", typeof(CT_OMath), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("commentRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("commentRangeStart", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("oMathPara", typeof(CT_OMathPara), Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", Order = 0)]
		[XmlElement("customXml", typeof(CT_CustomXmlBlock), Order = 0)]
		[XmlElement("customXmlDelRangeEnd", typeof(CT_Markup), Order = 0)]
		[XmlElement("permEnd", typeof(CT_Perm), Order = 0)]
		[XmlElement("bookmarkEnd", typeof(CT_MarkupRange), Order = 0)]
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
		[XmlElement("moveFromRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("moveTo", typeof(CT_RunTrackChange), Order = 0)]
		[XmlElement("moveToRangeEnd", typeof(CT_MarkupRange), Order = 0)]
		[XmlElement("moveToRangeStart", typeof(CT_MoveBookmark), Order = 0)]
		[XmlElement("altChunk", typeof(CT_AltChunk), Order = 0)]
		[XmlElement("customXmlDelRangeStart", typeof(CT_TrackChange), Order = 0)]
		[XmlElement("permStart", typeof(CT_PermStart), Order = 0)]
		[XmlElement("proofErr", typeof(CT_ProofErr), Order = 0)]
		[XmlElement("sdt", typeof(CT_SdtBlock), Order = 0)]
		[XmlElement("tbl", typeof(CT_Tbl), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("p", typeof(CT_P), Order = 0)]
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

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x0005F401 File Offset: 0x0005D601
		// (set) Token: 0x0600240B RID: 9227 RVA: 0x0005F409 File Offset: 0x0005D609
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public List<ItemsChoiceType7> ItemsElementName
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

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x0600240C RID: 9228 RVA: 0x0005F412 File Offset: 0x0005D612
		// (set) Token: 0x0600240D RID: 9229 RVA: 0x0005F41A File Offset: 0x0005D61A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_FtnEdn type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x0600240E RID: 9230 RVA: 0x0005F423 File Offset: 0x0005D623
		// (set) Token: 0x0600240F RID: 9231 RVA: 0x0005F42B File Offset: 0x0005D62B
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x0005F434 File Offset: 0x0005D634
		// (set) Token: 0x06002411 RID: 9233 RVA: 0x0005F43C File Offset: 0x0005D63C
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x0005F445 File Offset: 0x0005D645
		public void Set(CT_FtnEdn note)
		{
			this.idField = note.idField;
			this.itemsElementNameField = note.itemsElementNameField;
			this.itemsField = note.itemsField;
			this.typeField = note.typeField;
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x0005F478 File Offset: 0x0005D678
		private List<T> GetObjectList<T>(ItemsChoiceType7 type) where T : class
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

		// Token: 0x06002414 RID: 9236 RVA: 0x0005F4FC File Offset: 0x0005D6FC
		private int SizeOfArray(ItemsChoiceType7 type)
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

		// Token: 0x06002415 RID: 9237 RVA: 0x0005F564 File Offset: 0x0005D764
		private T GetObjectArray<T>(int p, ItemsChoiceType7 type) where T : class
		{
			T result;
			lock (this)
			{
				int num = 0;
				for (int i = 0; i < this.itemsElementNameField.Count; i++)
				{
					if (this.itemsElementNameField[i] == type)
					{
						if (num == p)
						{
							return this.itemsField[i] as T;
						}
						num++;
					}
				}
				result = default(T);
			}
			return result;
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x0005F5F0 File Offset: 0x0005D7F0
		private T AddNewObject<T>(ItemsChoiceType7 type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x0005F64C File Offset: 0x0005D84C
		private T AddNewObject<T>(ItemsChoiceType7 type, T t) where T : class, new()
		{
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x0005F6A0 File Offset: 0x0005D8A0
		public IList<CT_P> GetPList()
		{
			return this.GetObjectList<CT_P>(ItemsChoiceType7.p);
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x0005F6AA File Offset: 0x0005D8AA
		public IList<CT_Tbl> GetTblList()
		{
			return this.GetObjectList<CT_Tbl>(ItemsChoiceType7.tbl);
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x0005F6B4 File Offset: 0x0005D8B4
		public CT_Tbl GetTblArray(int i)
		{
			return this.GetObjectArray<CT_Tbl>(i, ItemsChoiceType7.tbl);
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x0005F6BF File Offset: 0x0005D8BF
		public CT_Tbl AddNewTbl()
		{
			return this.AddNewObject<CT_Tbl>(ItemsChoiceType7.tbl);
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x0005F6C9 File Offset: 0x0005D8C9
		public CT_P AddNewP()
		{
			return this.AddNewObject<CT_P>(ItemsChoiceType7.p);
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x0005F6D3 File Offset: 0x0005D8D3
		public CT_P AddNewP(CT_P paragraph)
		{
			return this.AddNewObject<CT_P>(ItemsChoiceType7.p, paragraph);
		}

		// Token: 0x040014E9 RID: 5353
		private ArrayList itemsField = new ArrayList();

		// Token: 0x040014EA RID: 5354
		private List<ItemsChoiceType7> itemsElementNameField = new List<ItemsChoiceType7>();

		// Token: 0x040014EB RID: 5355
		private ST_FtnEdn typeField;

		// Token: 0x040014EC RID: 5356
		private bool typeFieldSpecified;

		// Token: 0x040014ED RID: 5357
		private string idField = string.Empty;
	}
}
