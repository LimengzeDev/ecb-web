using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Xml;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000526 RID: 1318
	internal sealed class XmlHierarchyData : IHierarchyData, ICustomTypeDescriptor
	{
		// Token: 0x060042BD RID: 17085 RVA: 0x000D9AD4 File Offset: 0x000D7CD4
		internal XmlHierarchyData(XmlHierarchicalEnumerable parent, XmlNode item)
		{
			this._parent = parent;
			this._item = item;
		}

		// Token: 0x060042BE RID: 17086 RVA: 0x000D9AEA File Offset: 0x000D7CEA
		private string CreateRecursivePath(XmlNode node)
		{
			if (node.ParentNode == null)
			{
				return string.Empty;
			}
			return this.CreateRecursivePath(node.ParentNode) + this.FindNodePosition(node);
		}

		// Token: 0x060042BF RID: 17087 RVA: 0x000D9B14 File Offset: 0x000D7D14
		private string FindNodePosition(XmlNode node)
		{
			XmlNodeList childNodes = node.ParentNode.ChildNodes;
			int num = 0;
			for (int i = 0; i < childNodes.Count; i++)
			{
				if (childNodes[i].NodeType == XmlNodeType.Element)
				{
					num++;
				}
				if (childNodes[i] == node)
				{
					return "/*[position()=" + Convert.ToString(num, CultureInfo.InvariantCulture) + "]";
				}
			}
			throw new ArgumentException(SR.GetString("XmlHierarchyData_CouldNotFindNode"));
		}

		// Token: 0x060042C0 RID: 17088 RVA: 0x000D9B87 File Offset: 0x000D7D87
		public override string ToString()
		{
			return this._item.Name;
		}

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x060042C1 RID: 17089 RVA: 0x000D9B94 File Offset: 0x000D7D94
		bool IHierarchyData.HasChildren
		{
			get
			{
				return this._item.HasChildNodes;
			}
		}

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x060042C2 RID: 17090 RVA: 0x000D9BA1 File Offset: 0x000D7DA1
		object IHierarchyData.Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x060042C3 RID: 17091 RVA: 0x000D9BAC File Offset: 0x000D7DAC
		string IHierarchyData.Path
		{
			get
			{
				if (this._path == null)
				{
					if (this._parent != null)
					{
						if (this._parent.Path == null)
						{
							this._parent.Path = this.CreateRecursivePath(this._item.ParentNode);
						}
						this._path = this._parent.Path + this.FindNodePosition(this._item);
					}
					else
					{
						this._path = this.CreateRecursivePath(this._item);
					}
				}
				return this._path;
			}
		}

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x060042C4 RID: 17092 RVA: 0x000D9B87 File Offset: 0x000D7D87
		string IHierarchyData.Type
		{
			get
			{
				return this._item.Name;
			}
		}

		// Token: 0x060042C5 RID: 17093 RVA: 0x000D9C2E File Offset: 0x000D7E2E
		IHierarchicalEnumerable IHierarchyData.GetChildren()
		{
			return new XmlHierarchicalEnumerable(this._item.ChildNodes);
		}

		// Token: 0x060042C6 RID: 17094 RVA: 0x000D9C40 File Offset: 0x000D7E40
		IHierarchyData IHierarchyData.GetParent()
		{
			XmlNode parentNode = this._item.ParentNode;
			if (parentNode == null)
			{
				return null;
			}
			return new XmlHierarchyData(null, parentNode);
		}

		// Token: 0x060042C7 RID: 17095 RVA: 0x000D9931 File Offset: 0x000D7B31
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return AttributeCollection.Empty;
		}

		// Token: 0x060042C8 RID: 17096 RVA: 0x000A99E5 File Offset: 0x000A7BE5
		string ICustomTypeDescriptor.GetClassName()
		{
			return base.GetType().Name;
		}

		// Token: 0x060042C9 RID: 17097 RVA: 0x00002AA3 File Offset: 0x00000CA3
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x060042CA RID: 17098 RVA: 0x00002AA3 File Offset: 0x00000CA3
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x00002AA3 File Offset: 0x00000CA3
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x060042CC RID: 17100 RVA: 0x000D9C65 File Offset: 0x000D7E65
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Name");
		}

		// Token: 0x060042CD RID: 17101 RVA: 0x00002AA3 File Offset: 0x00000CA3
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x00002AA3 File Offset: 0x00000CA3
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return null;
		}

		// Token: 0x060042CF RID: 17103 RVA: 0x00002AA3 File Offset: 0x00000CA3
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attrs)
		{
			return null;
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x0009EBA5 File Offset: 0x0009CDA5
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x060042D1 RID: 17105 RVA: 0x000D9C74 File Offset: 0x000D7E74
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attrFilter)
		{
			List<PropertyDescriptor> list = new List<PropertyDescriptor>();
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Name"));
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#Value"));
			list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor("#InnerText"));
			XmlAttributeCollection attributes = this._item.Attributes;
			if (attributes != null)
			{
				for (int i = 0; i < attributes.Count; i++)
				{
					list.Add(new XmlHierarchyData.XmlHierarchyDataPropertyDescriptor(attributes[i].Name));
				}
			}
			return new PropertyDescriptorCollection(list.ToArray());
		}

		// Token: 0x060042D2 RID: 17106 RVA: 0x000D9CF9 File Offset: 0x000D7EF9
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			if (pd is XmlHierarchyData.XmlHierarchyDataPropertyDescriptor)
			{
				return this;
			}
			return null;
		}

		// Token: 0x04002582 RID: 9602
		private XmlNode _item;

		// Token: 0x04002583 RID: 9603
		private XmlHierarchicalEnumerable _parent;

		// Token: 0x04002584 RID: 9604
		private string _path;

		// Token: 0x020009E3 RID: 2531
		private class XmlHierarchyDataPropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06006CFA RID: 27898 RVA: 0x00186049 File Offset: 0x00184249
			public XmlHierarchyDataPropertyDescriptor(string name) : base(name, null)
			{
				this._name = name;
			}

			// Token: 0x17001DFD RID: 7677
			// (get) Token: 0x06006CFB RID: 27899 RVA: 0x0018605A File Offset: 0x0018425A
			public override Type ComponentType
			{
				get
				{
					return typeof(XmlHierarchyData);
				}
			}

			// Token: 0x17001DFE RID: 7678
			// (get) Token: 0x06006CFC RID: 27900 RVA: 0x000098C3 File Offset: 0x00007AC3
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001DFF RID: 7679
			// (get) Token: 0x06006CFD RID: 27901 RVA: 0x00185DEE File Offset: 0x00183FEE
			public override Type PropertyType
			{
				get
				{
					return typeof(string);
				}
			}

			// Token: 0x06006CFE RID: 27902 RVA: 0x0000782E File Offset: 0x00005A2E
			public override bool CanResetValue(object o)
			{
				return false;
			}

			// Token: 0x06006CFF RID: 27903 RVA: 0x00186068 File Offset: 0x00184268
			public override object GetValue(object o)
			{
				XmlHierarchyData xmlHierarchyData = o as XmlHierarchyData;
				if (xmlHierarchyData != null)
				{
					string name = this._name;
					if (name == "#Name")
					{
						return xmlHierarchyData._item.Name;
					}
					if (name == "#Value")
					{
						return xmlHierarchyData._item.Value;
					}
					if (name == "#InnerText")
					{
						return xmlHierarchyData._item.InnerText;
					}
					XmlAttributeCollection attributes = xmlHierarchyData._item.Attributes;
					if (attributes != null)
					{
						XmlAttribute xmlAttribute = attributes[this._name];
						if (xmlAttribute != null)
						{
							return xmlAttribute.Value;
						}
					}
				}
				return string.Empty;
			}

			// Token: 0x06006D00 RID: 27904 RVA: 0x00003A85 File Offset: 0x00001C85
			public override void ResetValue(object o)
			{
			}

			// Token: 0x06006D01 RID: 27905 RVA: 0x00003A85 File Offset: 0x00001C85
			public override void SetValue(object o, object value)
			{
			}

			// Token: 0x06006D02 RID: 27906 RVA: 0x000098C3 File Offset: 0x00007AC3
			public override bool ShouldSerializeValue(object o)
			{
				return true;
			}

			// Token: 0x040039FF RID: 14847
			private string _name;
		}
	}
}
