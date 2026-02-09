using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005D2 RID: 1490
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class DesignerOptionService : IDesignerOptionService
	{
		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06003771 RID: 14193 RVA: 0x000EF9BD File Offset: 0x000EDBBD
		public DesignerOptionService.DesignerOptionCollection Options
		{
			get
			{
				if (this._options == null)
				{
					this._options = new DesignerOptionService.DesignerOptionCollection(this, null, string.Empty, null);
				}
				return this._options;
			}
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x000EF9E0 File Offset: 0x000EDBE0
		protected DesignerOptionService.DesignerOptionCollection CreateOptionCollection(DesignerOptionService.DesignerOptionCollection parent, string name, object value)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
				{
					name.Length.ToString(CultureInfo.CurrentCulture),
					0.ToString(CultureInfo.CurrentCulture)
				}), "name.Length");
			}
			return new DesignerOptionService.DesignerOptionCollection(this, parent, name, value);
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x000EFA5C File Offset: 0x000EDC5C
		private PropertyDescriptor GetOptionProperty(string pageName, string valueName)
		{
			if (pageName == null)
			{
				throw new ArgumentNullException("pageName");
			}
			if (valueName == null)
			{
				throw new ArgumentNullException("valueName");
			}
			string[] array = pageName.Split(new char[]
			{
				'\\'
			});
			DesignerOptionService.DesignerOptionCollection designerOptionCollection = this.Options;
			foreach (string name in array)
			{
				designerOptionCollection = designerOptionCollection[name];
				if (designerOptionCollection == null)
				{
					return null;
				}
			}
			return designerOptionCollection.Properties[valueName];
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x000EFACD File Offset: 0x000EDCCD
		protected virtual void PopulateOptionCollection(DesignerOptionService.DesignerOptionCollection options)
		{
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x000EFACF File Offset: 0x000EDCCF
		protected virtual bool ShowDialog(DesignerOptionService.DesignerOptionCollection options, object optionObject)
		{
			return false;
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x000EFAD4 File Offset: 0x000EDCD4
		object IDesignerOptionService.GetOptionValue(string pageName, string valueName)
		{
			PropertyDescriptor optionProperty = this.GetOptionProperty(pageName, valueName);
			if (optionProperty != null)
			{
				return optionProperty.GetValue(null);
			}
			return null;
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x000EFAF8 File Offset: 0x000EDCF8
		void IDesignerOptionService.SetOptionValue(string pageName, string valueName, object value)
		{
			PropertyDescriptor optionProperty = this.GetOptionProperty(pageName, valueName);
			if (optionProperty != null)
			{
				optionProperty.SetValue(null, value);
			}
		}

		// Token: 0x04002AD5 RID: 10965
		private DesignerOptionService.DesignerOptionCollection _options;

		// Token: 0x020008A9 RID: 2217
		[TypeConverter(typeof(DesignerOptionService.DesignerOptionConverter))]
		[Editor("", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public sealed class DesignerOptionCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x060045D8 RID: 17880 RVA: 0x001235D0 File Offset: 0x001217D0
			internal DesignerOptionCollection(DesignerOptionService service, DesignerOptionService.DesignerOptionCollection parent, string name, object value)
			{
				this._service = service;
				this._parent = parent;
				this._name = name;
				this._value = value;
				if (this._parent != null)
				{
					if (this._parent._children == null)
					{
						this._parent._children = new ArrayList(1);
					}
					this._parent._children.Add(this);
				}
			}

			// Token: 0x17000FC7 RID: 4039
			// (get) Token: 0x060045D9 RID: 17881 RVA: 0x00123638 File Offset: 0x00121838
			public int Count
			{
				get
				{
					this.EnsurePopulated();
					return this._children.Count;
				}
			}

			// Token: 0x17000FC8 RID: 4040
			// (get) Token: 0x060045DA RID: 17882 RVA: 0x0012364B File Offset: 0x0012184B
			public string Name
			{
				get
				{
					return this._name;
				}
			}

			// Token: 0x17000FC9 RID: 4041
			// (get) Token: 0x060045DB RID: 17883 RVA: 0x00123653 File Offset: 0x00121853
			public DesignerOptionService.DesignerOptionCollection Parent
			{
				get
				{
					return this._parent;
				}
			}

			// Token: 0x17000FCA RID: 4042
			// (get) Token: 0x060045DC RID: 17884 RVA: 0x0012365C File Offset: 0x0012185C
			public PropertyDescriptorCollection Properties
			{
				get
				{
					if (this._properties == null)
					{
						ArrayList arrayList;
						if (this._value != null)
						{
							PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this._value);
							arrayList = new ArrayList(properties.Count);
							using (IEnumerator enumerator = properties.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									PropertyDescriptor property = (PropertyDescriptor)obj;
									arrayList.Add(new DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor(property, this._value));
								}
								goto IL_7A;
							}
						}
						arrayList = new ArrayList(1);
						IL_7A:
						this.EnsurePopulated();
						foreach (object obj2 in this._children)
						{
							DesignerOptionService.DesignerOptionCollection designerOptionCollection = (DesignerOptionService.DesignerOptionCollection)obj2;
							arrayList.AddRange(designerOptionCollection.Properties);
						}
						PropertyDescriptor[] properties2 = (PropertyDescriptor[])arrayList.ToArray(typeof(PropertyDescriptor));
						this._properties = new PropertyDescriptorCollection(properties2, true);
					}
					return this._properties;
				}
			}

			// Token: 0x17000FCB RID: 4043
			public DesignerOptionService.DesignerOptionCollection this[int index]
			{
				get
				{
					this.EnsurePopulated();
					if (index < 0 || index >= this._children.Count)
					{
						throw new IndexOutOfRangeException("index");
					}
					return (DesignerOptionService.DesignerOptionCollection)this._children[index];
				}
			}

			// Token: 0x17000FCC RID: 4044
			public DesignerOptionService.DesignerOptionCollection this[string name]
			{
				get
				{
					this.EnsurePopulated();
					foreach (object obj in this._children)
					{
						DesignerOptionService.DesignerOptionCollection designerOptionCollection = (DesignerOptionService.DesignerOptionCollection)obj;
						if (string.Compare(designerOptionCollection.Name, name, true, CultureInfo.InvariantCulture) == 0)
						{
							return designerOptionCollection;
						}
					}
					return null;
				}
			}

			// Token: 0x060045DF RID: 17887 RVA: 0x00123824 File Offset: 0x00121A24
			public void CopyTo(Array array, int index)
			{
				this.EnsurePopulated();
				this._children.CopyTo(array, index);
			}

			// Token: 0x060045E0 RID: 17888 RVA: 0x00123839 File Offset: 0x00121A39
			private void EnsurePopulated()
			{
				if (this._children == null)
				{
					this._service.PopulateOptionCollection(this);
					if (this._children == null)
					{
						this._children = new ArrayList(1);
					}
				}
			}

			// Token: 0x060045E1 RID: 17889 RVA: 0x00123863 File Offset: 0x00121A63
			public IEnumerator GetEnumerator()
			{
				this.EnsurePopulated();
				return this._children.GetEnumerator();
			}

			// Token: 0x060045E2 RID: 17890 RVA: 0x00123876 File Offset: 0x00121A76
			public int IndexOf(DesignerOptionService.DesignerOptionCollection value)
			{
				this.EnsurePopulated();
				return this._children.IndexOf(value);
			}

			// Token: 0x060045E3 RID: 17891 RVA: 0x0012388C File Offset: 0x00121A8C
			private static object RecurseFindValue(DesignerOptionService.DesignerOptionCollection options)
			{
				if (options._value != null)
				{
					return options._value;
				}
				foreach (object obj in options)
				{
					DesignerOptionService.DesignerOptionCollection options2 = (DesignerOptionService.DesignerOptionCollection)obj;
					object obj2 = DesignerOptionService.DesignerOptionCollection.RecurseFindValue(options2);
					if (obj2 != null)
					{
						return obj2;
					}
				}
				return null;
			}

			// Token: 0x060045E4 RID: 17892 RVA: 0x001238FC File Offset: 0x00121AFC
			public bool ShowDialog()
			{
				object obj = DesignerOptionService.DesignerOptionCollection.RecurseFindValue(this);
				return obj != null && this._service.ShowDialog(this, obj);
			}

			// Token: 0x17000FCD RID: 4045
			// (get) Token: 0x060045E5 RID: 17893 RVA: 0x00123922 File Offset: 0x00121B22
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000FCE RID: 4046
			// (get) Token: 0x060045E6 RID: 17894 RVA: 0x00123925 File Offset: 0x00121B25
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17000FCF RID: 4047
			// (get) Token: 0x060045E7 RID: 17895 RVA: 0x00123928 File Offset: 0x00121B28
			bool IList.IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000FD0 RID: 4048
			// (get) Token: 0x060045E8 RID: 17896 RVA: 0x0012392B File Offset: 0x00121B2B
			bool IList.IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000FD1 RID: 4049
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x060045EB RID: 17899 RVA: 0x0012393E File Offset: 0x00121B3E
			int IList.Add(object value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045EC RID: 17900 RVA: 0x00123945 File Offset: 0x00121B45
			void IList.Clear()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045ED RID: 17901 RVA: 0x0012394C File Offset: 0x00121B4C
			bool IList.Contains(object value)
			{
				this.EnsurePopulated();
				return this._children.Contains(value);
			}

			// Token: 0x060045EE RID: 17902 RVA: 0x00123960 File Offset: 0x00121B60
			int IList.IndexOf(object value)
			{
				this.EnsurePopulated();
				return this._children.IndexOf(value);
			}

			// Token: 0x060045EF RID: 17903 RVA: 0x00123974 File Offset: 0x00121B74
			void IList.Insert(int index, object value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045F0 RID: 17904 RVA: 0x0012397B File Offset: 0x00121B7B
			void IList.Remove(object value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045F1 RID: 17905 RVA: 0x00123982 File Offset: 0x00121B82
			void IList.RemoveAt(int index)
			{
				throw new NotSupportedException();
			}

			// Token: 0x040037E0 RID: 14304
			private DesignerOptionService _service;

			// Token: 0x040037E1 RID: 14305
			private DesignerOptionService.DesignerOptionCollection _parent;

			// Token: 0x040037E2 RID: 14306
			private string _name;

			// Token: 0x040037E3 RID: 14307
			private object _value;

			// Token: 0x040037E4 RID: 14308
			private ArrayList _children;

			// Token: 0x040037E5 RID: 14309
			private PropertyDescriptorCollection _properties;

			// Token: 0x02000935 RID: 2357
			private sealed class WrappedPropertyDescriptor : PropertyDescriptor
			{
				// Token: 0x060046AF RID: 18095 RVA: 0x00126FC0 File Offset: 0x001251C0
				internal WrappedPropertyDescriptor(PropertyDescriptor property, object target) : base(property.Name, null)
				{
					this.property = property;
					this.target = target;
				}

				// Token: 0x17000FE5 RID: 4069
				// (get) Token: 0x060046B0 RID: 18096 RVA: 0x00126FDD File Offset: 0x001251DD
				public override AttributeCollection Attributes
				{
					get
					{
						return this.property.Attributes;
					}
				}

				// Token: 0x17000FE6 RID: 4070
				// (get) Token: 0x060046B1 RID: 18097 RVA: 0x00126FEA File Offset: 0x001251EA
				public override Type ComponentType
				{
					get
					{
						return this.property.ComponentType;
					}
				}

				// Token: 0x17000FE7 RID: 4071
				// (get) Token: 0x060046B2 RID: 18098 RVA: 0x00126FF7 File Offset: 0x001251F7
				public override bool IsReadOnly
				{
					get
					{
						return this.property.IsReadOnly;
					}
				}

				// Token: 0x17000FE8 RID: 4072
				// (get) Token: 0x060046B3 RID: 18099 RVA: 0x00127004 File Offset: 0x00125204
				public override Type PropertyType
				{
					get
					{
						return this.property.PropertyType;
					}
				}

				// Token: 0x060046B4 RID: 18100 RVA: 0x00127011 File Offset: 0x00125211
				public override bool CanResetValue(object component)
				{
					return this.property.CanResetValue(this.target);
				}

				// Token: 0x060046B5 RID: 18101 RVA: 0x00127024 File Offset: 0x00125224
				public override object GetValue(object component)
				{
					return this.property.GetValue(this.target);
				}

				// Token: 0x060046B6 RID: 18102 RVA: 0x00127037 File Offset: 0x00125237
				public override void ResetValue(object component)
				{
					this.property.ResetValue(this.target);
				}

				// Token: 0x060046B7 RID: 18103 RVA: 0x0012704A File Offset: 0x0012524A
				public override void SetValue(object component, object value)
				{
					this.property.SetValue(this.target, value);
				}

				// Token: 0x060046B8 RID: 18104 RVA: 0x0012705E File Offset: 0x0012525E
				public override bool ShouldSerializeValue(object component)
				{
					return this.property.ShouldSerializeValue(this.target);
				}

				// Token: 0x04003DCF RID: 15823
				private object target;

				// Token: 0x04003DD0 RID: 15824
				private PropertyDescriptor property;
			}
		}

		// Token: 0x020008AA RID: 2218
		internal sealed class DesignerOptionConverter : TypeConverter
		{
			// Token: 0x060045F2 RID: 17906 RVA: 0x00123989 File Offset: 0x00121B89
			public override bool GetPropertiesSupported(ITypeDescriptorContext cxt)
			{
				return true;
			}

			// Token: 0x060045F3 RID: 17907 RVA: 0x0012398C File Offset: 0x00121B8C
			public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext cxt, object value, Attribute[] attributes)
			{
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
				DesignerOptionService.DesignerOptionCollection designerOptionCollection = value as DesignerOptionService.DesignerOptionCollection;
				if (designerOptionCollection == null)
				{
					return propertyDescriptorCollection;
				}
				foreach (object obj in designerOptionCollection)
				{
					DesignerOptionService.DesignerOptionCollection option = (DesignerOptionService.DesignerOptionCollection)obj;
					propertyDescriptorCollection.Add(new DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor(option));
				}
				foreach (object obj2 in designerOptionCollection.Properties)
				{
					PropertyDescriptor value2 = (PropertyDescriptor)obj2;
					propertyDescriptorCollection.Add(value2);
				}
				return propertyDescriptorCollection;
			}

			// Token: 0x060045F4 RID: 17908 RVA: 0x00123A50 File Offset: 0x00121C50
			public override object ConvertTo(ITypeDescriptorContext cxt, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == typeof(string))
				{
					return SR.GetString("CollectionConverterText");
				}
				return base.ConvertTo(cxt, culture, value, destinationType);
			}

			// Token: 0x02000936 RID: 2358
			private class OptionPropertyDescriptor : PropertyDescriptor
			{
				// Token: 0x060046B9 RID: 18105 RVA: 0x00127071 File Offset: 0x00125271
				internal OptionPropertyDescriptor(DesignerOptionService.DesignerOptionCollection option) : base(option.Name, null)
				{
					this._option = option;
				}

				// Token: 0x17000FE9 RID: 4073
				// (get) Token: 0x060046BA RID: 18106 RVA: 0x00127087 File Offset: 0x00125287
				public override Type ComponentType
				{
					get
					{
						return this._option.GetType();
					}
				}

				// Token: 0x17000FEA RID: 4074
				// (get) Token: 0x060046BB RID: 18107 RVA: 0x00127094 File Offset: 0x00125294
				public override bool IsReadOnly
				{
					get
					{
						return true;
					}
				}

				// Token: 0x17000FEB RID: 4075
				// (get) Token: 0x060046BC RID: 18108 RVA: 0x00127097 File Offset: 0x00125297
				public override Type PropertyType
				{
					get
					{
						return this._option.GetType();
					}
				}

				// Token: 0x060046BD RID: 18109 RVA: 0x001270A4 File Offset: 0x001252A4
				public override bool CanResetValue(object component)
				{
					return false;
				}

				// Token: 0x060046BE RID: 18110 RVA: 0x001270A7 File Offset: 0x001252A7
				public override object GetValue(object component)
				{
					return this._option;
				}

				// Token: 0x060046BF RID: 18111 RVA: 0x001270AF File Offset: 0x001252AF
				public override void ResetValue(object component)
				{
				}

				// Token: 0x060046C0 RID: 18112 RVA: 0x001270B1 File Offset: 0x001252B1
				public override void SetValue(object component, object value)
				{
				}

				// Token: 0x060046C1 RID: 18113 RVA: 0x001270B3 File Offset: 0x001252B3
				public override bool ShouldSerializeValue(object component)
				{
					return false;
				}

				// Token: 0x04003DD1 RID: 15825
				private DesignerOptionService.DesignerOptionCollection _option;
			}
		}
	}
}
