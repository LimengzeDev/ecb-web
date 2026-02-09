using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000513 RID: 1299
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class AttributeCollection : ICollection, IEnumerable
	{
		// Token: 0x0600312D RID: 12589 RVA: 0x000DE524 File Offset: 0x000DC724
		public AttributeCollection(params Attribute[] attributes)
		{
			if (attributes == null)
			{
				attributes = new Attribute[0];
			}
			this._attributes = attributes;
			for (int i = 0; i < attributes.Length; i++)
			{
				if (attributes[i] == null)
				{
					throw new ArgumentNullException("attributes");
				}
			}
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x000DE567 File Offset: 0x000DC767
		protected AttributeCollection()
		{
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x000DE570 File Offset: 0x000DC770
		public static AttributeCollection FromExisting(AttributeCollection existing, params Attribute[] newAttributes)
		{
			if (existing == null)
			{
				throw new ArgumentNullException("existing");
			}
			if (newAttributes == null)
			{
				newAttributes = new Attribute[0];
			}
			Attribute[] array = new Attribute[existing.Count + newAttributes.Length];
			int count = existing.Count;
			existing.CopyTo(array, 0);
			for (int i = 0; i < newAttributes.Length; i++)
			{
				if (newAttributes[i] == null)
				{
					throw new ArgumentNullException("newAttributes");
				}
				bool flag = false;
				for (int j = 0; j < existing.Count; j++)
				{
					if (array[j].TypeId.Equals(newAttributes[i].TypeId))
					{
						flag = true;
						array[j] = newAttributes[i];
						break;
					}
				}
				if (!flag)
				{
					array[count++] = newAttributes[i];
				}
			}
			Attribute[] array2;
			if (count < array.Length)
			{
				array2 = new Attribute[count];
				Array.Copy(array, 0, array2, 0, count);
			}
			else
			{
				array2 = array;
			}
			return new AttributeCollection(array2);
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06003130 RID: 12592 RVA: 0x000DE640 File Offset: 0x000DC840
		protected virtual Attribute[] Attributes
		{
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06003131 RID: 12593 RVA: 0x000DE648 File Offset: 0x000DC848
		public int Count
		{
			get
			{
				return this.Attributes.Length;
			}
		}

		// Token: 0x17000C03 RID: 3075
		public virtual Attribute this[int index]
		{
			get
			{
				return this.Attributes[index];
			}
		}

		// Token: 0x17000C04 RID: 3076
		public virtual Attribute this[Type attributeType]
		{
			get
			{
				object obj = AttributeCollection.internalSyncObject;
				Attribute defaultAttribute;
				lock (obj)
				{
					if (this._foundAttributeTypes == null)
					{
						this._foundAttributeTypes = new AttributeCollection.AttributeEntry[5];
					}
					int i = 0;
					while (i < 5)
					{
						if (this._foundAttributeTypes[i].type == attributeType)
						{
							int index = this._foundAttributeTypes[i].index;
							if (index != -1)
							{
								return this.Attributes[index];
							}
							return this.GetDefaultAttribute(attributeType);
						}
						else
						{
							if (this._foundAttributeTypes[i].type == null)
							{
								break;
							}
							i++;
						}
					}
					int index2 = this._index;
					this._index = index2 + 1;
					i = index2;
					if (this._index >= 5)
					{
						this._index = 0;
					}
					this._foundAttributeTypes[i].type = attributeType;
					int num = this.Attributes.Length;
					for (int j = 0; j < num; j++)
					{
						Attribute attribute = this.Attributes[j];
						Type type = attribute.GetType();
						if (type == attributeType)
						{
							this._foundAttributeTypes[i].index = j;
							return attribute;
						}
					}
					for (int k = 0; k < num; k++)
					{
						Attribute attribute2 = this.Attributes[k];
						Type type2 = attribute2.GetType();
						if (attributeType.IsAssignableFrom(type2))
						{
							this._foundAttributeTypes[i].index = k;
							return attribute2;
						}
					}
					this._foundAttributeTypes[i].index = -1;
					defaultAttribute = this.GetDefaultAttribute(attributeType);
				}
				return defaultAttribute;
			}
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x000DE814 File Offset: 0x000DCA14
		public bool Contains(Attribute attribute)
		{
			Attribute attribute2 = this[attribute.GetType()];
			return attribute2 != null && attribute2.Equals(attribute);
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x000DE840 File Offset: 0x000DCA40
		public bool Contains(Attribute[] attributes)
		{
			if (attributes == null)
			{
				return true;
			}
			for (int i = 0; i < attributes.Length; i++)
			{
				if (!this.Contains(attributes[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x000DE870 File Offset: 0x000DCA70
		protected Attribute GetDefaultAttribute(Type attributeType)
		{
			object obj = AttributeCollection.internalSyncObject;
			Attribute result;
			lock (obj)
			{
				if (AttributeCollection._defaultAttributes == null)
				{
					AttributeCollection._defaultAttributes = new Hashtable();
				}
				if (AttributeCollection._defaultAttributes.ContainsKey(attributeType))
				{
					result = (Attribute)AttributeCollection._defaultAttributes[attributeType];
				}
				else
				{
					Attribute attribute = null;
					Type reflectionType = TypeDescriptor.GetReflectionType(attributeType);
					FieldInfo field = reflectionType.GetField("Default", BindingFlags.Static | BindingFlags.Public | BindingFlags.GetField);
					if (field != null && field.IsStatic)
					{
						attribute = (Attribute)field.GetValue(null);
					}
					else
					{
						ConstructorInfo constructor = reflectionType.UnderlyingSystemType.GetConstructor(new Type[0]);
						if (constructor != null)
						{
							attribute = (Attribute)constructor.Invoke(new object[0]);
							if (!attribute.IsDefaultAttribute())
							{
								attribute = null;
							}
						}
					}
					AttributeCollection._defaultAttributes[attributeType] = attribute;
					result = attribute;
				}
			}
			return result;
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x000DE968 File Offset: 0x000DCB68
		public IEnumerator GetEnumerator()
		{
			return this.Attributes.GetEnumerator();
		}

		// Token: 0x06003138 RID: 12600 RVA: 0x000DE978 File Offset: 0x000DCB78
		public bool Matches(Attribute attribute)
		{
			for (int i = 0; i < this.Attributes.Length; i++)
			{
				if (this.Attributes[i].Match(attribute))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x000DE9AC File Offset: 0x000DCBAC
		public bool Matches(Attribute[] attributes)
		{
			for (int i = 0; i < attributes.Length; i++)
			{
				if (!this.Matches(attributes[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x0600313A RID: 12602 RVA: 0x000DE9D5 File Offset: 0x000DCBD5
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x0600313B RID: 12603 RVA: 0x000DE9DD File Offset: 0x000DCBDD
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x0600313C RID: 12604 RVA: 0x000DE9E0 File Offset: 0x000DCBE0
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600313D RID: 12605 RVA: 0x000DE9E3 File Offset: 0x000DCBE3
		public void CopyTo(Array array, int index)
		{
			Array.Copy(this.Attributes, 0, array, index, this.Attributes.Length);
		}

		// Token: 0x0600313E RID: 12606 RVA: 0x000DE9FB File Offset: 0x000DCBFB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040028EF RID: 10479
		public static readonly AttributeCollection Empty = new AttributeCollection(null);

		// Token: 0x040028F0 RID: 10480
		private static Hashtable _defaultAttributes;

		// Token: 0x040028F1 RID: 10481
		private Attribute[] _attributes;

		// Token: 0x040028F2 RID: 10482
		private static object internalSyncObject = new object();

		// Token: 0x040028F3 RID: 10483
		private const int FOUND_TYPES_LIMIT = 5;

		// Token: 0x040028F4 RID: 10484
		private AttributeCollection.AttributeEntry[] _foundAttributeTypes;

		// Token: 0x040028F5 RID: 10485
		private int _index;

		// Token: 0x0200088B RID: 2187
		private struct AttributeEntry
		{
			// Token: 0x040037A1 RID: 14241
			public Type type;

			// Token: 0x040037A2 RID: 14242
			public int index;
		}
	}
}
