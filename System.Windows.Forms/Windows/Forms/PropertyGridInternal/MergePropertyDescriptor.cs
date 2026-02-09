using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200048E RID: 1166
	internal class MergePropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x06004E71 RID: 20081 RVA: 0x00141D58 File Offset: 0x0013FF58
		public MergePropertyDescriptor(PropertyDescriptor[] descriptors) : base(descriptors[0].Name, null)
		{
			this.descriptors = descriptors;
		}

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x06004E72 RID: 20082 RVA: 0x00141D70 File Offset: 0x0013FF70
		public override Type ComponentType
		{
			get
			{
				return this.descriptors[0].ComponentType;
			}
		}

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x06004E73 RID: 20083 RVA: 0x00141D7F File Offset: 0x0013FF7F
		public override TypeConverter Converter
		{
			get
			{
				return this.descriptors[0].Converter;
			}
		}

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x06004E74 RID: 20084 RVA: 0x00141D8E File Offset: 0x0013FF8E
		public override string DisplayName
		{
			get
			{
				return this.descriptors[0].DisplayName;
			}
		}

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x06004E75 RID: 20085 RVA: 0x00141DA0 File Offset: 0x0013FFA0
		public override bool IsLocalizable
		{
			get
			{
				if (this.localizable == MergePropertyDescriptor.TriState.Unknown)
				{
					this.localizable = MergePropertyDescriptor.TriState.Yes;
					foreach (PropertyDescriptor propertyDescriptor in this.descriptors)
					{
						if (!propertyDescriptor.IsLocalizable)
						{
							this.localizable = MergePropertyDescriptor.TriState.No;
							break;
						}
					}
				}
				return this.localizable == MergePropertyDescriptor.TriState.Yes;
			}
		}

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06004E76 RID: 20086 RVA: 0x00141DF0 File Offset: 0x0013FFF0
		public override bool IsReadOnly
		{
			get
			{
				if (this.readOnly == MergePropertyDescriptor.TriState.Unknown)
				{
					this.readOnly = MergePropertyDescriptor.TriState.No;
					foreach (PropertyDescriptor propertyDescriptor in this.descriptors)
					{
						if (propertyDescriptor.IsReadOnly)
						{
							this.readOnly = MergePropertyDescriptor.TriState.Yes;
							break;
						}
					}
				}
				return this.readOnly == MergePropertyDescriptor.TriState.Yes;
			}
		}

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06004E77 RID: 20087 RVA: 0x00141E3F File Offset: 0x0014003F
		public override Type PropertyType
		{
			get
			{
				return this.descriptors[0].PropertyType;
			}
		}

		// Token: 0x17001375 RID: 4981
		public PropertyDescriptor this[int index]
		{
			get
			{
				return this.descriptors[index];
			}
		}

		// Token: 0x06004E79 RID: 20089 RVA: 0x00141E58 File Offset: 0x00140058
		public override bool CanResetValue(object component)
		{
			if (this.canReset == MergePropertyDescriptor.TriState.Unknown)
			{
				this.canReset = MergePropertyDescriptor.TriState.Yes;
				Array a = (Array)component;
				for (int i = 0; i < this.descriptors.Length; i++)
				{
					if (!this.descriptors[i].CanResetValue(this.GetPropertyOwnerForComponent(a, i)))
					{
						this.canReset = MergePropertyDescriptor.TriState.No;
						break;
					}
				}
			}
			return this.canReset == MergePropertyDescriptor.TriState.Yes;
		}

		// Token: 0x06004E7A RID: 20090 RVA: 0x00141EB8 File Offset: 0x001400B8
		private object CopyValue(object value)
		{
			if (value == null)
			{
				return value;
			}
			Type type = value.GetType();
			if (type.IsValueType)
			{
				return value;
			}
			object obj = null;
			ICloneable cloneable = value as ICloneable;
			if (cloneable != null)
			{
				obj = cloneable.Clone();
			}
			if (obj == null)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(value);
				if (converter.CanConvertTo(typeof(InstanceDescriptor)))
				{
					InstanceDescriptor instanceDescriptor = (InstanceDescriptor)converter.ConvertTo(null, CultureInfo.InvariantCulture, value, typeof(InstanceDescriptor));
					if (instanceDescriptor != null && instanceDescriptor.IsComplete)
					{
						obj = instanceDescriptor.Invoke();
					}
				}
				if (obj == null && converter.CanConvertTo(typeof(string)) && converter.CanConvertFrom(typeof(string)))
				{
					object obj2 = converter.ConvertToInvariantString(value);
					obj = converter.ConvertFromInvariantString((string)obj2);
				}
			}
			if (obj == null && type.IsSerializable)
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				MemoryStream memoryStream = new MemoryStream();
				binaryFormatter.Serialize(memoryStream, value);
				memoryStream.Position = 0L;
				obj = binaryFormatter.Deserialize(memoryStream);
			}
			if (obj != null)
			{
				return obj;
			}
			return value;
		}

		// Token: 0x06004E7B RID: 20091 RVA: 0x00141FBA File Offset: 0x001401BA
		protected override AttributeCollection CreateAttributeCollection()
		{
			return new MergePropertyDescriptor.MergedAttributeCollection(this);
		}

		// Token: 0x06004E7C RID: 20092 RVA: 0x00141FC4 File Offset: 0x001401C4
		private object GetPropertyOwnerForComponent(Array a, int i)
		{
			object obj = a.GetValue(i);
			if (obj is ICustomTypeDescriptor)
			{
				obj = ((ICustomTypeDescriptor)obj).GetPropertyOwner(this.descriptors[i]);
			}
			return obj;
		}

		// Token: 0x06004E7D RID: 20093 RVA: 0x00141FF6 File Offset: 0x001401F6
		public override object GetEditor(Type editorBaseType)
		{
			return this.descriptors[0].GetEditor(editorBaseType);
		}

		// Token: 0x06004E7E RID: 20094 RVA: 0x00142008 File Offset: 0x00140208
		public override object GetValue(object component)
		{
			bool flag;
			return this.GetValue((Array)component, out flag);
		}

		// Token: 0x06004E7F RID: 20095 RVA: 0x00142024 File Offset: 0x00140224
		public object GetValue(Array components, out bool allEqual)
		{
			allEqual = true;
			object value = this.descriptors[0].GetValue(this.GetPropertyOwnerForComponent(components, 0));
			if (value is ICollection)
			{
				if (this.collection == null)
				{
					this.collection = new MergePropertyDescriptor.MultiMergeCollection((ICollection)value);
				}
				else
				{
					if (this.collection.Locked)
					{
						return this.collection;
					}
					this.collection.SetItems((ICollection)value);
				}
			}
			for (int i = 1; i < this.descriptors.Length; i++)
			{
				object value2 = this.descriptors[i].GetValue(this.GetPropertyOwnerForComponent(components, i));
				if (this.collection != null)
				{
					if (!this.collection.MergeCollection((ICollection)value2))
					{
						allEqual = false;
						return null;
					}
				}
				else if ((value != null || value2 != null) && (value == null || !value.Equals(value2)))
				{
					allEqual = false;
					return null;
				}
			}
			if (allEqual && this.collection != null && this.collection.Count == 0)
			{
				return null;
			}
			if (this.collection == null)
			{
				return value;
			}
			return this.collection;
		}

		// Token: 0x06004E80 RID: 20096 RVA: 0x00142120 File Offset: 0x00140320
		internal object[] GetValues(Array components)
		{
			object[] array = new object[components.Length];
			for (int i = 0; i < components.Length; i++)
			{
				array[i] = this.descriptors[i].GetValue(this.GetPropertyOwnerForComponent(components, i));
			}
			return array;
		}

		// Token: 0x06004E81 RID: 20097 RVA: 0x00142164 File Offset: 0x00140364
		public override void ResetValue(object component)
		{
			Array a = (Array)component;
			for (int i = 0; i < this.descriptors.Length; i++)
			{
				this.descriptors[i].ResetValue(this.GetPropertyOwnerForComponent(a, i));
			}
		}

		// Token: 0x06004E82 RID: 20098 RVA: 0x001421A0 File Offset: 0x001403A0
		private void SetCollectionValues(Array a, IList listValue)
		{
			try
			{
				if (this.collection != null)
				{
					this.collection.Locked = true;
				}
				object[] array = new object[listValue.Count];
				listValue.CopyTo(array, 0);
				for (int i = 0; i < this.descriptors.Length; i++)
				{
					IList list = this.descriptors[i].GetValue(this.GetPropertyOwnerForComponent(a, i)) as IList;
					if (list != null)
					{
						list.Clear();
						foreach (object value in array)
						{
							list.Add(value);
						}
					}
				}
			}
			finally
			{
				if (this.collection != null)
				{
					this.collection.Locked = false;
				}
			}
		}

		// Token: 0x06004E83 RID: 20099 RVA: 0x00142258 File Offset: 0x00140458
		public override void SetValue(object component, object value)
		{
			Array a = (Array)component;
			if (value is IList && typeof(IList).IsAssignableFrom(this.PropertyType))
			{
				this.SetCollectionValues(a, (IList)value);
				return;
			}
			for (int i = 0; i < this.descriptors.Length; i++)
			{
				object value2 = this.CopyValue(value);
				this.descriptors[i].SetValue(this.GetPropertyOwnerForComponent(a, i), value2);
			}
		}

		// Token: 0x06004E84 RID: 20100 RVA: 0x001422CC File Offset: 0x001404CC
		public override bool ShouldSerializeValue(object component)
		{
			Array a = (Array)component;
			for (int i = 0; i < this.descriptors.Length; i++)
			{
				if (!this.descriptors[i].ShouldSerializeValue(this.GetPropertyOwnerForComponent(a, i)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04003352 RID: 13138
		private PropertyDescriptor[] descriptors;

		// Token: 0x04003353 RID: 13139
		private MergePropertyDescriptor.TriState localizable;

		// Token: 0x04003354 RID: 13140
		private MergePropertyDescriptor.TriState readOnly;

		// Token: 0x04003355 RID: 13141
		private MergePropertyDescriptor.TriState canReset;

		// Token: 0x04003356 RID: 13142
		private MergePropertyDescriptor.MultiMergeCollection collection;

		// Token: 0x0200082A RID: 2090
		private enum TriState
		{
			// Token: 0x04004280 RID: 17024
			Unknown,
			// Token: 0x04004281 RID: 17025
			Yes,
			// Token: 0x04004282 RID: 17026
			No
		}

		// Token: 0x0200082B RID: 2091
		private class MultiMergeCollection : ICollection, IEnumerable
		{
			// Token: 0x06006EB0 RID: 28336 RVA: 0x0019549B File Offset: 0x0019369B
			public MultiMergeCollection(ICollection original)
			{
				this.SetItems(original);
			}

			// Token: 0x170017EE RID: 6126
			// (get) Token: 0x06006EB1 RID: 28337 RVA: 0x001954AA File Offset: 0x001936AA
			public int Count
			{
				get
				{
					if (this.items != null)
					{
						return this.items.Length;
					}
					return 0;
				}
			}

			// Token: 0x170017EF RID: 6127
			// (get) Token: 0x06006EB2 RID: 28338 RVA: 0x001954BE File Offset: 0x001936BE
			// (set) Token: 0x06006EB3 RID: 28339 RVA: 0x001954C6 File Offset: 0x001936C6
			public bool Locked
			{
				get
				{
					return this.locked;
				}
				set
				{
					this.locked = value;
				}
			}

			// Token: 0x170017F0 RID: 6128
			// (get) Token: 0x06006EB4 RID: 28340 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x170017F1 RID: 6129
			// (get) Token: 0x06006EB5 RID: 28341 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06006EB6 RID: 28342 RVA: 0x001954CF File Offset: 0x001936CF
			public void CopyTo(Array array, int index)
			{
				if (this.items == null)
				{
					return;
				}
				Array.Copy(this.items, 0, array, index, this.items.Length);
			}

			// Token: 0x06006EB7 RID: 28343 RVA: 0x001954F0 File Offset: 0x001936F0
			public IEnumerator GetEnumerator()
			{
				if (this.items != null)
				{
					return this.items.GetEnumerator();
				}
				return new object[0].GetEnumerator();
			}

			// Token: 0x06006EB8 RID: 28344 RVA: 0x00195514 File Offset: 0x00193714
			public bool MergeCollection(ICollection newCollection)
			{
				if (this.locked)
				{
					return true;
				}
				if (this.items.Length != newCollection.Count)
				{
					this.items = new object[0];
					return false;
				}
				object[] array = new object[newCollection.Count];
				newCollection.CopyTo(array, 0);
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == null != (this.items[i] == null) || (this.items[i] != null && !this.items[i].Equals(array[i])))
					{
						this.items = new object[0];
						return false;
					}
				}
				return true;
			}

			// Token: 0x06006EB9 RID: 28345 RVA: 0x001955A9 File Offset: 0x001937A9
			public void SetItems(ICollection collection)
			{
				if (this.locked)
				{
					return;
				}
				this.items = new object[collection.Count];
				collection.CopyTo(this.items, 0);
			}

			// Token: 0x04004283 RID: 17027
			private object[] items;

			// Token: 0x04004284 RID: 17028
			private bool locked;
		}

		// Token: 0x0200082C RID: 2092
		private class MergedAttributeCollection : AttributeCollection
		{
			// Token: 0x06006EBA RID: 28346 RVA: 0x001955D2 File Offset: 0x001937D2
			public MergedAttributeCollection(MergePropertyDescriptor owner) : base(null)
			{
				this.owner = owner;
			}

			// Token: 0x170017F2 RID: 6130
			public override Attribute this[Type attributeType]
			{
				get
				{
					return this.GetCommonAttribute(attributeType);
				}
			}

			// Token: 0x06006EBC RID: 28348 RVA: 0x001955EC File Offset: 0x001937EC
			private Attribute GetCommonAttribute(Type attributeType)
			{
				if (this.attributeCollections == null)
				{
					this.attributeCollections = new AttributeCollection[this.owner.descriptors.Length];
					for (int i = 0; i < this.owner.descriptors.Length; i++)
					{
						this.attributeCollections[i] = this.owner.descriptors[i].Attributes;
					}
				}
				if (this.attributeCollections.Length == 0)
				{
					return base.GetDefaultAttribute(attributeType);
				}
				Attribute attribute;
				if (this.foundAttributes != null)
				{
					attribute = (this.foundAttributes[attributeType] as Attribute);
					if (attribute != null)
					{
						return attribute;
					}
				}
				attribute = this.attributeCollections[0][attributeType];
				if (attribute == null)
				{
					return null;
				}
				for (int j = 1; j < this.attributeCollections.Length; j++)
				{
					Attribute obj = this.attributeCollections[j][attributeType];
					if (!attribute.Equals(obj))
					{
						attribute = base.GetDefaultAttribute(attributeType);
						break;
					}
				}
				if (this.foundAttributes == null)
				{
					this.foundAttributes = new Hashtable();
				}
				this.foundAttributes[attributeType] = attribute;
				return attribute;
			}

			// Token: 0x04004285 RID: 17029
			private MergePropertyDescriptor owner;

			// Token: 0x04004286 RID: 17030
			private AttributeCollection[] attributeCollections;

			// Token: 0x04004287 RID: 17031
			private IDictionary foundAttributes;
		}
	}
}
