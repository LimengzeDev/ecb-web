using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000522 RID: 1314
	internal sealed class XmlDataSourceNodeDescriptor : ICustomTypeDescriptor, IXPathNavigable
	{
		// Token: 0x060042A5 RID: 17061 RVA: 0x000D9922 File Offset: 0x000D7B22
		public XmlDataSourceNodeDescriptor(XmlNode node)
		{
			this._node = node;
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x000D9931 File Offset: 0x000D7B31
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return AttributeCollection.Empty;
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x000A99E5 File Offset: 0x000A7BE5
		string ICustomTypeDescriptor.GetClassName()
		{
			return base.GetType().Name;
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x00002AA3 File Offset: 0x00000CA3
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x00002AA3 File Offset: 0x00000CA3
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x00002AA3 File Offset: 0x00000CA3
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x00002AA3 File Offset: 0x00000CA3
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x060042AC RID: 17068 RVA: 0x00002AA3 File Offset: 0x00000CA3
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x00002AA3 File Offset: 0x00000CA3
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return null;
		}

		// Token: 0x060042AE RID: 17070 RVA: 0x00002AA3 File Offset: 0x00000CA3
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attrs)
		{
			return null;
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x0009EBA5 File Offset: 0x0009CDA5
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x000D9938 File Offset: 0x000D7B38
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attrFilter)
		{
			List<PropertyDescriptor> list = new List<PropertyDescriptor>();
			XmlAttributeCollection attributes = this._node.Attributes;
			if (attributes != null)
			{
				for (int i = 0; i < attributes.Count; i++)
				{
					list.Add(new XmlDataSourceNodeDescriptor.XmlDataSourcePropertyDescriptor(attributes[i].Name));
				}
			}
			return new PropertyDescriptorCollection(list.ToArray());
		}

		// Token: 0x060042B1 RID: 17073 RVA: 0x000D998D File Offset: 0x000D7B8D
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			if (pd is XmlDataSourceNodeDescriptor.XmlDataSourcePropertyDescriptor)
			{
				return this;
			}
			return null;
		}

		// Token: 0x060042B2 RID: 17074 RVA: 0x000D999A File Offset: 0x000D7B9A
		XPathNavigator IXPathNavigable.CreateNavigator()
		{
			return this._node.CreateNavigator();
		}

		// Token: 0x0400257C RID: 9596
		private XmlNode _node;

		// Token: 0x020009E0 RID: 2528
		private class XmlDataSourcePropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06006CE4 RID: 27876 RVA: 0x00185DD1 File Offset: 0x00183FD1
			public XmlDataSourcePropertyDescriptor(string name) : base(name, null)
			{
				this._name = name;
			}

			// Token: 0x17001DF5 RID: 7669
			// (get) Token: 0x06006CE5 RID: 27877 RVA: 0x00185DE2 File Offset: 0x00183FE2
			public override Type ComponentType
			{
				get
				{
					return typeof(XmlDataSourceNodeDescriptor);
				}
			}

			// Token: 0x17001DF6 RID: 7670
			// (get) Token: 0x06006CE6 RID: 27878 RVA: 0x000098C3 File Offset: 0x00007AC3
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001DF7 RID: 7671
			// (get) Token: 0x06006CE7 RID: 27879 RVA: 0x00185DEE File Offset: 0x00183FEE
			public override Type PropertyType
			{
				get
				{
					return typeof(string);
				}
			}

			// Token: 0x06006CE8 RID: 27880 RVA: 0x0000782E File Offset: 0x00005A2E
			public override bool CanResetValue(object o)
			{
				return false;
			}

			// Token: 0x06006CE9 RID: 27881 RVA: 0x00185DFC File Offset: 0x00183FFC
			public override object GetValue(object o)
			{
				XmlDataSourceNodeDescriptor xmlDataSourceNodeDescriptor = o as XmlDataSourceNodeDescriptor;
				if (xmlDataSourceNodeDescriptor != null)
				{
					XmlAttributeCollection attributes = xmlDataSourceNodeDescriptor._node.Attributes;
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

			// Token: 0x06006CEA RID: 27882 RVA: 0x00003A85 File Offset: 0x00001C85
			public override void ResetValue(object o)
			{
			}

			// Token: 0x06006CEB RID: 27883 RVA: 0x00003A85 File Offset: 0x00001C85
			public override void SetValue(object o, object value)
			{
			}

			// Token: 0x06006CEC RID: 27884 RVA: 0x000098C3 File Offset: 0x00007AC3
			public override bool ShouldSerializeValue(object o)
			{
				return true;
			}

			// Token: 0x040039F8 RID: 14840
			private string _name;
		}
	}
}
