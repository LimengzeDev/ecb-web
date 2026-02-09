using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002EF RID: 751
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FFData
	{
		// Token: 0x06002042 RID: 8258 RVA: 0x000506AF File Offset: 0x0004E8AF
		public CT_FFData()
		{
			this.itemsElementNameField = new List<FFDataItemsType>();
			this.itemsField = new List<object>();
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x000506CD File Offset: 0x0004E8CD
		// (set) Token: 0x06002044 RID: 8260 RVA: 0x000506DA File Offset: 0x0004E8DA
		[XmlElement("name", typeof(CT_FFName), Order = 0)]
		[XmlElement("calcOnExit", typeof(CT_OnOff), Order = 0)]
		[XmlElement("checkBox", typeof(CT_FFCheckBox), Order = 0)]
		[XmlElement("helpText", typeof(CT_FFHelpText), Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("statusText", typeof(CT_FFStatusText), Order = 0)]
		[XmlElement("textInput", typeof(CT_FFTextInput), Order = 0)]
		[XmlElement("ddList", typeof(CT_FFDDList), Order = 0)]
		[XmlElement("enabled", typeof(CT_OnOff), Order = 0)]
		[XmlElement("entryMacro", typeof(CT_MacroName), Order = 0)]
		[XmlElement("exitMacro", typeof(CT_MacroName), Order = 0)]
		public object[] Items
		{
			get
			{
				return this.itemsField.ToArray();
			}
			set
			{
				this.itemsField.Clear();
				this.itemsField.AddRange(value);
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06002045 RID: 8261 RVA: 0x000506F3 File Offset: 0x0004E8F3
		// (set) Token: 0x06002046 RID: 8262 RVA: 0x00050700 File Offset: 0x0004E900
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public FFDataItemsType[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField.ToArray();
			}
			set
			{
				this.itemsElementNameField.Clear();
				this.itemsElementNameField.AddRange(value);
			}
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x0005071C File Offset: 0x0004E91C
		internal static CT_FFData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FFData ct_FFData = new CT_FFData();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "name")
				{
					ct_FFData.AddNewObject(CT_FFName.Parse(xmlNode, namespaceManager), FFDataItemsType.name);
				}
				else if (xmlNode.LocalName == "enabled")
				{
					ct_FFData.AddNewObject(CT_OnOff.Parse(xmlNode, namespaceManager), FFDataItemsType.name);
				}
				else if (xmlNode.LocalName == "calcOnExit")
				{
					ct_FFData.AddNewObject(CT_OnOff.Parse(xmlNode, namespaceManager), FFDataItemsType.calcOnExit);
				}
				else if (xmlNode.LocalName == "checkBox")
				{
					ct_FFData.AddNewObject(CT_FFCheckBox.Parse(xmlNode, namespaceManager), FFDataItemsType.checkBox);
				}
				else if (xmlNode.LocalName == "ddList")
				{
					ct_FFData.AddNewObject(CT_FFDDList.Parse(xmlNode, namespaceManager), FFDataItemsType.ddList);
				}
				else if (xmlNode.LocalName == "entryMacro")
				{
					ct_FFData.AddNewObject(CT_MacroName.Parse(xmlNode, namespaceManager), FFDataItemsType.entryMacro);
				}
				else if (xmlNode.LocalName == "exitMacro")
				{
					ct_FFData.AddNewObject(CT_MacroName.Parse(xmlNode, namespaceManager), FFDataItemsType.exitMacro);
				}
				else if (xmlNode.LocalName == "helpText")
				{
					ct_FFData.AddNewObject(CT_FFHelpText.Parse(xmlNode, namespaceManager), FFDataItemsType.helpText);
				}
				else if (xmlNode.LocalName == "statusText")
				{
					ct_FFData.AddNewObject(CT_FFStatusText.Parse(xmlNode, namespaceManager), FFDataItemsType.statusText);
				}
				else if (xmlNode.LocalName == "textInput")
				{
					ct_FFData.AddNewObject(CT_FFTextInput.Parse(xmlNode, namespaceManager), FFDataItemsType.textInput);
				}
			}
			return ct_FFData;
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000508F4 File Offset: 0x0004EAF4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			for (int i = 0; i < this.itemsElementNameField.Count; i++)
			{
				if (this.itemsElementNameField[i] == FFDataItemsType.name)
				{
					(this.itemsField[i] as CT_FFName).Write(sw, "name");
				}
				else if (this.itemsElementNameField[i] == FFDataItemsType.enabled)
				{
					(this.itemsField[i] as CT_OnOff).Write(sw, "enabled");
				}
				else if (this.itemsElementNameField[i] == FFDataItemsType.calcOnExit)
				{
					(this.itemsField[i] as CT_OnOff).Write(sw, "calcOnExit");
				}
				else if (this.itemsElementNameField[i] == FFDataItemsType.ddList)
				{
					(this.itemsField[i] as CT_FFDDList).Write(sw, "ddList");
				}
				else if (this.itemsElementNameField[i] == FFDataItemsType.checkBox)
				{
					(this.itemsField[i] as CT_FFCheckBox).Write(sw, "checkBox");
				}
				else if (this.itemsElementNameField[i] == FFDataItemsType.entryMacro)
				{
					(this.itemsField[i] as CT_MacroName).Write(sw, "entryMacro");
				}
				else if (this.itemsElementNameField[i] == FFDataItemsType.exitMacro)
				{
					(this.itemsField[i] as CT_MacroName).Write(sw, "exitMacro");
				}
				else if (this.itemsElementNameField[i] == FFDataItemsType.helpText)
				{
					(this.itemsField[i] as CT_FFHelpText).Write(sw, "helpText");
				}
				else if (this.itemsElementNameField[i] == FFDataItemsType.statusText)
				{
					(this.itemsField[i] as CT_FFStatusText).Write(sw, "statusText");
				}
				else if (this.itemsElementNameField[i] == FFDataItemsType.textInput)
				{
					(this.itemsField[i] as CT_FFTextInput).Write(sw, "textInput");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x00050B14 File Offset: 0x0004ED14
		private void AddNewObject(object obj, FFDataItemsType type)
		{
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(obj);
			}
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x00050B64 File Offset: 0x0004ED64
		private List<T> GetObjectList<T>(FFDataItemsType type) where T : class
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

		// Token: 0x0600204B RID: 8267 RVA: 0x00050BE8 File Offset: 0x0004EDE8
		private int SizeOfObjectArray(FFDataItemsType type)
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

		// Token: 0x0600204C RID: 8268 RVA: 0x00050C50 File Offset: 0x0004EE50
		private T GetObjectArray<T>(int p, FFDataItemsType type) where T : class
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

		// Token: 0x0600204D RID: 8269 RVA: 0x00050CC8 File Offset: 0x0004EEC8
		private T InsertNewObject<T>(FFDataItemsType type, int p) where T : class, new()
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

		// Token: 0x0600204E RID: 8270 RVA: 0x00050D2C File Offset: 0x0004EF2C
		private T AddNewObject<T>(FFDataItemsType type) where T : class, new()
		{
			T t = Activator.CreateInstance<T>();
			lock (this)
			{
				this.itemsElementNameField.Add(type);
				this.itemsField.Add(t);
			}
			return t;
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x00050D88 File Offset: 0x0004EF88
		private void SetObjectArray<T>(FFDataItemsType type, int p, T obj) where T : class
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

		// Token: 0x06002050 RID: 8272 RVA: 0x00050E3C File Offset: 0x0004F03C
		private int GetObjectIndex(FFDataItemsType type, int p)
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

		// Token: 0x06002051 RID: 8273 RVA: 0x00050E80 File Offset: 0x0004F080
		private void RemoveObject(FFDataItemsType type, int p)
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

		// Token: 0x06002052 RID: 8274 RVA: 0x00050EEC File Offset: 0x0004F0EC
		public List<CT_FFCheckBox> GetCheckBoxList()
		{
			return this.GetObjectList<CT_FFCheckBox>(FFDataItemsType.checkBox);
		}

		// Token: 0x0400118A RID: 4490
		private List<object> itemsField;

		// Token: 0x0400118B RID: 4491
		private List<FFDataItemsType> itemsElementNameField;
	}
}
