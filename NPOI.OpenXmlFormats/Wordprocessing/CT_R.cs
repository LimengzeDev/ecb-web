using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Dml.WordProcessing;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200038C RID: 908
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_R
	{
		// Token: 0x06002481 RID: 9345 RVA: 0x00060824 File Offset: 0x0005EA24
		public CT_R()
		{
			this.itemsElementNameField = new List<RunItemsChoiceType>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06002482 RID: 9346 RVA: 0x00060842 File Offset: 0x0005EA42
		// (set) Token: 0x06002483 RID: 9347 RVA: 0x0006084A File Offset: 0x0005EA4A
		[XmlElement(Order = 0, IsNullable = true)]
		public CT_RPr rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06002484 RID: 9348 RVA: 0x00060853 File Offset: 0x0005EA53
		// (set) Token: 0x06002485 RID: 9349 RVA: 0x0006085B File Offset: 0x0005EA5B
		[XmlElement("yearLong", typeof(CT_Empty), Order = 1)]
		[XmlElement("endnoteRef", typeof(CT_Empty), Order = 1)]
		[XmlElement("endnoteReference", typeof(CT_FtnEdnRef), Order = 1)]
		[XmlElement("fldChar", typeof(CT_FldChar), Order = 1)]
		[XmlElement("commentReference", typeof(CT_Markup), Order = 1)]
		[XmlElement("tab", typeof(CT_Empty), Order = 1)]
		[XmlElement("footnoteRef", typeof(CT_Empty), Order = 1)]
		[XmlElement("footnoteReference", typeof(CT_FtnEdnRef), Order = 1)]
		[XmlElement("yearShort", typeof(CT_Empty), Order = 1)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("monthShort", typeof(CT_Empty), Order = 1)]
		[XmlElement("drawing", typeof(CT_Drawing), Order = 1)]
		[XmlElement("dayShort", typeof(CT_Empty), Order = 1)]
		[XmlElement("delInstrText", typeof(CT_Text), Order = 1)]
		[XmlElement("instrText", typeof(CT_Text), Order = 1)]
		[XmlElement("continuationSeparator", typeof(CT_Empty), Order = 1)]
		[XmlElement("delText", typeof(CT_Text), Order = 1)]
		[XmlElement("lastRenderedPageBreak", typeof(CT_Empty), Order = 1)]
		[XmlElement("dayLong", typeof(CT_Empty), Order = 1)]
		[XmlElement("monthLong", typeof(CT_Empty), Order = 1)]
		[XmlElement("noBreakHyphen", typeof(CT_Empty), Order = 1)]
		[XmlElement("object", typeof(CT_Object), Order = 1)]
		[XmlElement("pgNum", typeof(CT_Empty), Order = 1)]
		[XmlElement("pict", typeof(CT_Picture), Order = 1)]
		[XmlElement("ptab", typeof(CT_PTab), Order = 1)]
		[XmlElement("ruby", typeof(CT_Ruby), Order = 1)]
		[XmlElement("cr", typeof(CT_Empty), Order = 1)]
		[XmlElement("annotationRef", typeof(CT_Empty), Order = 1)]
		[XmlElement("separator", typeof(CT_Empty), Order = 1)]
		[XmlElement("softHyphen", typeof(CT_Empty), Order = 1)]
		[XmlElement("sym", typeof(CT_Sym), Order = 1)]
		[XmlElement("t", typeof(CT_Text), Order = 1)]
		[XmlElement("br", typeof(CT_Br), Order = 1)]
		public ArrayList Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = new ArrayList();
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06002486 RID: 9350 RVA: 0x00060868 File Offset: 0x0005EA68
		// (set) Token: 0x06002487 RID: 9351 RVA: 0x00060870 File Offset: 0x0005EA70
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 2)]
		public List<RunItemsChoiceType> ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = new List<RunItemsChoiceType>();
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06002488 RID: 9352 RVA: 0x0006087D File Offset: 0x0005EA7D
		// (set) Token: 0x06002489 RID: 9353 RVA: 0x00060885 File Offset: 0x0005EA85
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

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x0600248A RID: 9354 RVA: 0x0006088E File Offset: 0x0005EA8E
		// (set) Token: 0x0600248B RID: 9355 RVA: 0x00060896 File Offset: 0x0005EA96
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

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x0600248C RID: 9356 RVA: 0x0006089F File Offset: 0x0005EA9F
		// (set) Token: 0x0600248D RID: 9357 RVA: 0x000608A7 File Offset: 0x0005EAA7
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

		// Token: 0x0600248E RID: 9358 RVA: 0x000608B0 File Offset: 0x0005EAB0
		public CT_Text AddNewT()
		{
			return this.AddNewObject<CT_Text>(RunItemsChoiceType.t);
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x000608BA File Offset: 0x0005EABA
		public void RemoveT(int pos)
		{
			this.RemoveObject(RunItemsChoiceType.t, pos);
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x000608C5 File Offset: 0x0005EAC5
		public CT_RPr AddNewRPr()
		{
			if (this.rPrField == null)
			{
				this.rPrField = new CT_RPr();
			}
			return this.rPrField;
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000608E0 File Offset: 0x0005EAE0
		public CT_Empty AddNewTab()
		{
			return this.AddNewObject<CT_Empty>(RunItemsChoiceType.tab);
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x000608EA File Offset: 0x0005EAEA
		public CT_FldChar AddNewFldChar()
		{
			return this.AddNewObject<CT_FldChar>(RunItemsChoiceType.fldChar);
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x000608F4 File Offset: 0x0005EAF4
		public CT_Text AddNewInstrText()
		{
			return this.AddNewObject<CT_Text>(RunItemsChoiceType.instrText);
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000608FE File Offset: 0x0005EAFE
		public CT_Empty AddNewCr()
		{
			return this.AddNewObject<CT_Empty>(RunItemsChoiceType.cr);
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x00060907 File Offset: 0x0005EB07
		public CT_Br AddNewBr()
		{
			return this.AddNewObject<CT_Br>(RunItemsChoiceType.br);
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x00060910 File Offset: 0x0005EB10
		public bool IsSetRPr()
		{
			return this.rPrField != null;
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x0006091E File Offset: 0x0005EB1E
		public int SizeOfTArray()
		{
			return this.SizeOfArray(RunItemsChoiceType.t);
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x00060928 File Offset: 0x0005EB28
		public CT_Text GetTArray(int pos)
		{
			return this.GetObjectArray<CT_Text>(pos, RunItemsChoiceType.t);
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x00060933 File Offset: 0x0005EB33
		public List<CT_Text> GetTList()
		{
			return this.GetObjectList<CT_Text>(RunItemsChoiceType.t);
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x0006093D File Offset: 0x0005EB3D
		public CT_Drawing AddNewDrawing()
		{
			return this.AddNewObject<CT_Drawing>(RunItemsChoiceType.drawing);
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x00060947 File Offset: 0x0005EB47
		public IList<CT_Drawing> GetDrawingList()
		{
			return this.GetObjectList<CT_Drawing>(RunItemsChoiceType.drawing);
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x00060951 File Offset: 0x0005EB51
		public IList<CT_Picture> GetPictList()
		{
			return this.GetObjectList<CT_Picture>(RunItemsChoiceType.pict);
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x0006095B File Offset: 0x0005EB5B
		public CT_Picture AddNewPict()
		{
			return this.AddNewObject<CT_Picture>(RunItemsChoiceType.pict);
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x00060968 File Offset: 0x0005EB68
		private List<T> GetObjectList<T>(RunItemsChoiceType type) where T : class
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

		// Token: 0x0600249F RID: 9375 RVA: 0x000609EC File Offset: 0x0005EBEC
		private int SizeOfArray(RunItemsChoiceType type)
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

		// Token: 0x060024A0 RID: 9376 RVA: 0x00060A54 File Offset: 0x0005EC54
		private T GetObjectArray<T>(int p, RunItemsChoiceType type) where T : class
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

		// Token: 0x060024A1 RID: 9377 RVA: 0x00060ACC File Offset: 0x0005ECCC
		private T InsertNewObject<T>(RunItemsChoiceType type, int p) where T : class, new()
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

		// Token: 0x060024A2 RID: 9378 RVA: 0x00060B30 File Offset: 0x0005ED30
		private T AddNewObject<T>(RunItemsChoiceType type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x00060B8C File Offset: 0x0005ED8C
		private void SetObject<T>(RunItemsChoiceType type, int p, T obj) where T : class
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

		// Token: 0x060024A4 RID: 9380 RVA: 0x00060C40 File Offset: 0x0005EE40
		private int GetObjectIndex(RunItemsChoiceType type, int p)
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

		// Token: 0x060024A5 RID: 9381 RVA: 0x00060C84 File Offset: 0x0005EE84
		private void RemoveObject(RunItemsChoiceType type, int p)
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

		// Token: 0x060024A6 RID: 9382 RVA: 0x00060CF0 File Offset: 0x0005EEF0
		public CT_Drawing GetDrawingArray(int p)
		{
			return this.GetObjectArray<CT_Drawing>(p, RunItemsChoiceType.drawing);
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x00060CFB File Offset: 0x0005EEFB
		public int SizeOfCrArray()
		{
			return this.SizeOfArray(RunItemsChoiceType.cr);
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x00060D04 File Offset: 0x0005EF04
		public IList<CT_Empty> GetCrList()
		{
			return this.GetObjectList<CT_Empty>(RunItemsChoiceType.cr);
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x00060D0D File Offset: 0x0005EF0D
		public int SizeOfBrArray()
		{
			return this.SizeOfArray(RunItemsChoiceType.br);
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x00060D18 File Offset: 0x0005EF18
		public static CT_R Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_R ct_R = new CT_R();
			ct_R.rsidRPr = XmlHelper.ReadBytes(node.Attributes["w:rsidRPr"]);
			ct_R.rsidDel = XmlHelper.ReadBytes(node.Attributes["w:rsidDel"]);
			ct_R.rsidR = XmlHelper.ReadBytes(node.Attributes["w:rsidR"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPr")
				{
					ct_R.rPr = CT_RPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "instrText")
				{
					ct_R.Items.Add(CT_Text.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.instrText);
				}
				else if (xmlNode.LocalName == "object")
				{
					ct_R.Items.Add(CT_Object.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.@object);
				}
				else if (xmlNode.LocalName == "pgNum")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.pgNum);
				}
				else if (xmlNode.LocalName == "annotationRef")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.annotationRef);
				}
				else if (xmlNode.LocalName == "br")
				{
					ct_R.Items.Add(CT_Br.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.br);
				}
				else if (xmlNode.LocalName == "commentReference")
				{
					ct_R.Items.Add(CT_Markup.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.commentReference);
				}
				else if (xmlNode.LocalName == "continuationSeparator")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.continuationSeparator);
				}
				else if (xmlNode.LocalName == "cr")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.cr);
				}
				else if (xmlNode.LocalName == "dayLong")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.dayLong);
				}
				else if (xmlNode.LocalName == "dayShort")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.dayShort);
				}
				else if (xmlNode.LocalName == "delInstrText")
				{
					ct_R.Items.Add(CT_Text.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.delInstrText);
				}
				else if (xmlNode.LocalName == "delText")
				{
					ct_R.Items.Add(CT_Text.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.delText);
				}
				else if (xmlNode.LocalName == "drawing")
				{
					ct_R.Items.Add(CT_Drawing.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.drawing);
				}
				else if (xmlNode.LocalName == "endnoteRef")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.endnoteRef);
				}
				else if (xmlNode.LocalName == "endnoteReference")
				{
					ct_R.Items.Add(CT_FtnEdnRef.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.endnoteReference);
				}
				else if (xmlNode.LocalName == "fldChar")
				{
					ct_R.Items.Add(CT_FldChar.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.fldChar);
				}
				else if (xmlNode.LocalName == "footnoteRef")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.footnoteRef);
				}
				else if (xmlNode.LocalName == "footnoteReference")
				{
					ct_R.Items.Add(CT_FtnEdnRef.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.footnoteReference);
				}
				else if (xmlNode.LocalName == "lastRenderedPageBreak")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.lastRenderedPageBreak);
				}
				else if (xmlNode.LocalName == "monthLong")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.monthLong);
				}
				else if (xmlNode.LocalName == "monthShort")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.monthShort);
				}
				else if (xmlNode.LocalName == "noBreakHyphen")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.noBreakHyphen);
				}
				else if (xmlNode.LocalName == "yearLong")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.yearLong);
				}
				else if (xmlNode.LocalName == "pict")
				{
					ct_R.Items.Add(CT_Picture.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.pict);
				}
				else if (xmlNode.LocalName == "ptab")
				{
					ct_R.Items.Add(CT_PTab.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.ptab);
				}
				else if (xmlNode.LocalName == "ruby")
				{
					ct_R.Items.Add(CT_Ruby.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.ruby);
				}
				else if (xmlNode.LocalName == "separator")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.separator);
				}
				else if (xmlNode.LocalName == "softHyphen")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.softHyphen);
				}
				else if (xmlNode.LocalName == "sym")
				{
					ct_R.Items.Add(CT_Sym.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.sym);
				}
				else if (xmlNode.LocalName == "t")
				{
					ct_R.Items.Add(CT_Text.Parse(xmlNode, namespaceManager));
					ct_R.ItemsElementName.Add(RunItemsChoiceType.t);
				}
				else if (xmlNode.LocalName == "tab")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.tab);
				}
				else if (xmlNode.LocalName == "yearShort")
				{
					ct_R.Items.Add(new CT_Empty());
					ct_R.ItemsElementName.Add(RunItemsChoiceType.yearShort);
				}
			}
			return ct_R;
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000614A8 File Offset: 0x0005F6A8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:rsidR", this.rsidR);
			XmlHelper.WriteAttribute(sw, "w:rsidRPr", this.rsidRPr);
			XmlHelper.WriteAttribute(sw, "w:rsidDel", this.rsidDel);
			sw.Write(">");
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			int num = 0;
			foreach (object obj in this.Items)
			{
				if (obj is CT_Text && this.ItemsElementName[num] == RunItemsChoiceType.instrText)
				{
					((CT_Text)obj).Write(sw, "instrText");
				}
				else if (obj is CT_Object)
				{
					((CT_Object)obj).Write(sw, "object");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.pgNum)
				{
					sw.Write("<w:pgNum/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.annotationRef)
				{
					sw.Write("<w:annotationRef/>");
				}
				else if (obj is CT_Br)
				{
					((CT_Br)obj).Write(sw, "br");
				}
				else if (obj is CT_Markup)
				{
					((CT_Markup)obj).Write(sw, "w:commentReference");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.continuationSeparator)
				{
					sw.Write("<w:continuationSeparator/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.cr)
				{
					sw.Write("<w:cr/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.dayLong)
				{
					sw.Write("<w:dayLong/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.dayShort)
				{
					sw.Write("<w:dayShort/>");
				}
				else if (obj is CT_Text && this.ItemsElementName[num] == RunItemsChoiceType.delInstrText)
				{
					((CT_Text)obj).Write(sw, "delInstrText");
				}
				else if (obj is CT_Text && this.ItemsElementName[num] == RunItemsChoiceType.delText)
				{
					((CT_Text)obj).Write(sw, "delText");
				}
				else if (obj is CT_Drawing)
				{
					((CT_Drawing)obj).Write(sw, "drawing");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.endnoteRef)
				{
					sw.Write("<w:endnoteRef/>");
				}
				else if (obj is CT_FtnEdnRef)
				{
					((CT_FtnEdnRef)obj).Write(sw, "endnoteReference");
				}
				else if (obj is CT_FldChar)
				{
					((CT_FldChar)obj).Write(sw, "fldChar");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.footnoteRef)
				{
					sw.Write("<w:footnoteRef/>");
				}
				else if (obj is CT_FtnEdnRef)
				{
					((CT_FtnEdnRef)obj).Write(sw, "footnoteReference");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.lastRenderedPageBreak)
				{
					sw.Write("<w:lastRenderedPageBreak/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.monthLong)
				{
					sw.Write("<w:monthLong/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.monthShort)
				{
					sw.Write("<w:monthShort/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.noBreakHyphen)
				{
					sw.Write("<w:noBreakHyphen/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.yearLong)
				{
					sw.Write("<w:yearLong/>");
				}
				else if (obj is CT_Picture)
				{
					((CT_Picture)obj).Write(sw, "pict");
				}
				else if (obj is CT_PTab)
				{
					((CT_PTab)obj).Write(sw, "ptab");
				}
				else if (obj is CT_Ruby)
				{
					((CT_Ruby)obj).Write(sw, "ruby");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.separator)
				{
					sw.Write("<w:separator/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.softHyphen)
				{
					sw.Write("<w:softHyphen/>");
				}
				else if (obj is CT_Sym)
				{
					((CT_Sym)obj).Write(sw, "sym");
				}
				else if (obj is CT_Text && this.ItemsElementName[num] == RunItemsChoiceType.t)
				{
					((CT_Text)obj).Write(sw, "t");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.tab)
				{
					sw.Write("<w:tab/>");
				}
				else if (obj is CT_Empty && this.ItemsElementName[num] == RunItemsChoiceType.yearShort)
				{
					sw.Write("<w:yearShort/>");
				}
				num++;
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x00061A1C File Offset: 0x0005FC1C
		public int SizeOfTabArray()
		{
			return this.SizeOfArray(RunItemsChoiceType.tab);
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x00061A26 File Offset: 0x0005FC26
		public IList<CT_Empty> GetTabList()
		{
			return this.GetObjectList<CT_Empty>(RunItemsChoiceType.tab);
		}

		// Token: 0x04001533 RID: 5427
		private CT_RPr rPrField;

		// Token: 0x04001534 RID: 5428
		private ArrayList itemsField;

		// Token: 0x04001535 RID: 5429
		private List<RunItemsChoiceType> itemsElementNameField;

		// Token: 0x04001536 RID: 5430
		private byte[] rsidRPrField;

		// Token: 0x04001537 RID: 5431
		private byte[] rsidDelField;

		// Token: 0x04001538 RID: 5432
		private byte[] rsidRField;
	}
}
