using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000337 RID: 823
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SdtPr
	{
		// Token: 0x06002276 RID: 8822 RVA: 0x00057B82 File Offset: 0x00055D82
		public CT_SdtPr()
		{
			this.itemsElementNameField = new List<SdtPrElementType>();
			this.itemsField = new ArrayList();
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06002277 RID: 8823 RVA: 0x00057BA0 File Offset: 0x00055DA0
		// (set) Token: 0x06002278 RID: 8824 RVA: 0x00057BA8 File Offset: 0x00055DA8
		[XmlElement("rPr", typeof(CT_RPr), Order = 0)]
		[XmlElement("temporary", typeof(CT_OnOff), Order = 0)]
		[XmlElement("text", typeof(CT_SdtText), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("dropDownList", typeof(CT_SdtDropDownList), Order = 0)]
		[XmlElement("showingPlcHdr", typeof(CT_OnOff), Order = 0)]
		[XmlElement("alias", typeof(CT_String), Order = 0)]
		[XmlElement("bibliography", typeof(CT_Empty), Order = 0)]
		[XmlElement("citation", typeof(CT_Empty), Order = 0)]
		[XmlElement("comboBox", typeof(CT_SdtComboBox), Order = 0)]
		[XmlElement("dataBinding", typeof(CT_DataBinding), Order = 0)]
		[XmlElement("date", typeof(CT_SdtDate), Order = 0)]
		[XmlElement("docPartList", typeof(CT_SdtDocPart), Order = 0)]
		[XmlElement("docPartObj", typeof(CT_SdtDocPart), Order = 0)]
		[XmlElement("tag", typeof(CT_String), Order = 0)]
		[XmlElement("equation", typeof(CT_Empty), Order = 0)]
		[XmlElement("group", typeof(CT_Empty), Order = 0)]
		[XmlElement("id", typeof(CT_DecimalNumber), Order = 0)]
		[XmlElement("lock", typeof(CT_Lock), Order = 0)]
		[XmlElement("picture", typeof(CT_Empty), Order = 0)]
		[XmlElement("placeholder", typeof(CT_Placeholder), Order = 0)]
		[XmlElement("richText", typeof(CT_Empty), Order = 0)]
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

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06002279 RID: 8825 RVA: 0x00057BB1 File Offset: 0x00055DB1
		// (set) Token: 0x0600227A RID: 8826 RVA: 0x00057BB9 File Offset: 0x00055DB9
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public List<SdtPrElementType> ItemsElementName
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

		// Token: 0x0600227B RID: 8827 RVA: 0x00057BC4 File Offset: 0x00055DC4
		public static CT_SdtPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtPr ct_SdtPr = new CT_SdtPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "richText")
				{
					ct_SdtPr.Items.Add(new CT_Empty());
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.richText);
				}
				else if (xmlNode.LocalName == "docPartList")
				{
					ct_SdtPr.Items.Add(CT_SdtDocPart.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.docPartList);
				}
				else if (xmlNode.LocalName == "docPartObj")
				{
					ct_SdtPr.Items.Add(CT_SdtDocPart.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.docPartObj);
				}
				else if (xmlNode.LocalName == "dropDownList")
				{
					ct_SdtPr.Items.Add(CT_SdtDropDownList.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.dropDownList);
				}
				else if (xmlNode.LocalName == "equation")
				{
					ct_SdtPr.Items.Add(new CT_Empty());
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.equation);
				}
				else if (xmlNode.LocalName == "group")
				{
					ct_SdtPr.Items.Add(new CT_Empty());
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.group);
				}
				else if (xmlNode.LocalName == "id")
				{
					ct_SdtPr.Items.Add(CT_DecimalNumber.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.id);
				}
				else if (xmlNode.LocalName == "lock")
				{
					ct_SdtPr.Items.Add(CT_Lock.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.@lock);
				}
				else if (xmlNode.LocalName == "date")
				{
					ct_SdtPr.Items.Add(CT_SdtDate.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.date);
				}
				else if (xmlNode.LocalName == "placeholder")
				{
					ct_SdtPr.Items.Add(CT_Placeholder.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.placeholder);
				}
				else if (xmlNode.LocalName == "rPr")
				{
					ct_SdtPr.Items.Add(CT_RPr.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.rPr);
				}
				else if (xmlNode.LocalName == "showingPlcHdr")
				{
					ct_SdtPr.Items.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.showingPlcHdr);
				}
				else if (xmlNode.LocalName == "tag")
				{
					ct_SdtPr.Items.Add(CT_String.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.tag);
				}
				else if (xmlNode.LocalName == "temporary")
				{
					ct_SdtPr.Items.Add(CT_OnOff.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.temporary);
				}
				else if (xmlNode.LocalName == "text")
				{
					ct_SdtPr.Items.Add(CT_SdtText.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.text);
				}
				else if (xmlNode.LocalName == "picture")
				{
					ct_SdtPr.Items.Add(new CT_Empty());
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.picture);
				}
				else if (xmlNode.LocalName == "alias")
				{
					ct_SdtPr.Items.Add(CT_String.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.alias);
				}
				else if (xmlNode.LocalName == "bibliography")
				{
					ct_SdtPr.Items.Add(new CT_Empty());
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.bibliography);
				}
				else if (xmlNode.LocalName == "citation")
				{
					ct_SdtPr.Items.Add(new CT_Empty());
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.citation);
				}
				else if (xmlNode.LocalName == "comboBox")
				{
					ct_SdtPr.Items.Add(CT_SdtComboBox.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.comboBox);
				}
				else if (xmlNode.LocalName == "dataBinding")
				{
					ct_SdtPr.Items.Add(CT_DataBinding.Parse(xmlNode, namespaceManager));
					ct_SdtPr.ItemsElementName.Add(SdtPrElementType.dataBinding);
				}
			}
			return ct_SdtPr;
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00058098 File Offset: 0x00056298
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			for (int i = 0; i < this.Items.Count; i++)
			{
				object obj = this.Items[i];
				SdtPrElementType sdtPrElementType = this.itemsElementNameField[i];
				if (obj is CT_Empty && sdtPrElementType == SdtPrElementType.richText)
				{
					sw.Write("<richText/>");
				}
				else if (obj is CT_SdtDocPart && sdtPrElementType == SdtPrElementType.docPartList)
				{
					((CT_SdtDocPart)obj).Write(sw, "docPartList");
				}
				else if (obj is CT_SdtDocPart && sdtPrElementType == SdtPrElementType.docPartObj)
				{
					((CT_SdtDocPart)obj).Write(sw, "docPartObj");
				}
				else if (obj is CT_SdtDropDownList)
				{
					((CT_SdtDropDownList)obj).Write(sw, "dropDownList");
				}
				else if (obj is CT_Empty && sdtPrElementType == SdtPrElementType.equation)
				{
					sw.Write("<equation/>");
				}
				else if (obj is CT_Empty && sdtPrElementType == SdtPrElementType.group)
				{
					sw.Write("<group/>");
				}
				else if (obj is CT_DecimalNumber && sdtPrElementType == SdtPrElementType.id)
				{
					((CT_DecimalNumber)obj).Write(sw, "id");
				}
				else if (obj is CT_Lock)
				{
					((CT_Lock)obj).Write(sw, "lock");
				}
				else if (obj is CT_SdtDate)
				{
					((CT_SdtDate)obj).Write(sw, "date");
				}
				else if (obj is CT_Placeholder)
				{
					((CT_Placeholder)obj).Write(sw, "placeholder");
				}
				else if (obj is CT_RPr)
				{
					((CT_RPr)obj).Write(sw, "rPr");
				}
				else if (obj is CT_OnOff && sdtPrElementType == SdtPrElementType.showingPlcHdr)
				{
					((CT_OnOff)obj).Write(sw, "showingPlcHdr");
				}
				else if (obj is CT_String && sdtPrElementType == SdtPrElementType.tag)
				{
					((CT_String)obj).Write(sw, "tag");
				}
				else if (obj is CT_OnOff && sdtPrElementType == SdtPrElementType.temporary)
				{
					((CT_OnOff)obj).Write(sw, "temporary");
				}
				else if (obj is CT_SdtText)
				{
					((CT_SdtText)obj).Write(sw, "text");
				}
				else if (obj is CT_Empty && sdtPrElementType == SdtPrElementType.picture)
				{
					sw.Write("<picture/>");
				}
				else if (obj is CT_String && sdtPrElementType == SdtPrElementType.alias)
				{
					((CT_String)obj).Write(sw, "alias");
				}
				else if (obj is CT_Empty && sdtPrElementType == SdtPrElementType.bibliography)
				{
					sw.Write("<bibliography/>");
				}
				else if (obj is CT_Empty && sdtPrElementType == SdtPrElementType.citation)
				{
					sw.Write("<citation/>");
				}
				else if (obj is CT_SdtComboBox)
				{
					((CT_SdtComboBox)obj).Write(sw, "comboBox");
				}
				else if (obj is CT_DataBinding)
				{
					((CT_DataBinding)obj).Write(sw, "dataBinding");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x00058384 File Offset: 0x00056584
		public CT_DecimalNumber AddNewId()
		{
			return this.AddNewObject<CT_DecimalNumber>(SdtPrElementType.id);
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x0005838E File Offset: 0x0005658E
		public CT_SdtDocPart AddNewDocPartObj()
		{
			return this.AddNewObject<CT_SdtDocPart>(SdtPrElementType.docPartObj);
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x00058397 File Offset: 0x00056597
		public CT_String[] GetAliasArray()
		{
			return this.GetObjectList<CT_String>(SdtPrElementType.alias).ToArray();
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x000583A8 File Offset: 0x000565A8
		public List<T> GetObjectList<T>(SdtPrElementType type) where T : class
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

		// Token: 0x06002281 RID: 8833 RVA: 0x0005842C File Offset: 0x0005662C
		private int SizeOfArray(SdtPrElementType type)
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

		// Token: 0x06002282 RID: 8834 RVA: 0x00058494 File Offset: 0x00056694
		private T GetObjectArray<T>(int p, SdtPrElementType type) where T : class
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

		// Token: 0x06002283 RID: 8835 RVA: 0x0005850C File Offset: 0x0005670C
		private T InsertNewObject<T>(SdtPrElementType type, int p) where T : class, new()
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

		// Token: 0x06002284 RID: 8836 RVA: 0x00058570 File Offset: 0x00056770
		private T AddNewObject<T>(SdtPrElementType type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x000585CC File Offset: 0x000567CC
		private void SetObject<T>(SdtPrElementType type, int p, T obj) where T : class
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

		// Token: 0x06002286 RID: 8838 RVA: 0x00058680 File Offset: 0x00056880
		private int GetObjectIndex(SdtPrElementType type, int p)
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

		// Token: 0x06002287 RID: 8839 RVA: 0x000586C4 File Offset: 0x000568C4
		private void RemoveObject(SdtPrElementType type, int p)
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

		// Token: 0x04001336 RID: 4918
		private ArrayList itemsField;

		// Token: 0x04001337 RID: 4919
		private List<SdtPrElementType> itemsElementNameField;
	}
}
