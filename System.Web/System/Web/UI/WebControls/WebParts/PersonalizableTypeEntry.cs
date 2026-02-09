using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000555 RID: 1365
	internal sealed class PersonalizableTypeEntry
	{
		// Token: 0x06004560 RID: 17760 RVA: 0x000E4D5C File Offset: 0x000E2F5C
		public PersonalizableTypeEntry(Type type)
		{
			this._type = type;
			this.InitializePersonalizableProperties();
		}

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x06004561 RID: 17761 RVA: 0x000E4D71 File Offset: 0x000E2F71
		public IDictionary PropertyEntries
		{
			get
			{
				return this._propertyEntries;
			}
		}

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x06004562 RID: 17762 RVA: 0x000E4D7C File Offset: 0x000E2F7C
		public ICollection PropertyInfos
		{
			get
			{
				if (this._propertyInfos == null)
				{
					PropertyInfo[] array = new PropertyInfo[this._propertyEntries.Count];
					int num = 0;
					foreach (object obj in this._propertyEntries.Values)
					{
						PersonalizablePropertyEntry personalizablePropertyEntry = (PersonalizablePropertyEntry)obj;
						array[num] = personalizablePropertyEntry.PropertyInfo;
						num++;
					}
					this._propertyInfos = array;
				}
				return this._propertyInfos;
			}
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x000E4E0C File Offset: 0x000E300C
		private void InitializePersonalizableProperties()
		{
			this._propertyEntries = new HybridDictionary(false);
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			PropertyInfo[] properties = this._type.GetProperties(bindingAttr);
			Array.Sort(properties, new PersonalizableTypeEntry.DeclaringTypeComparer());
			if (properties != null && properties.Length != 0)
			{
				foreach (PropertyInfo propertyInfo in properties)
				{
					string name = propertyInfo.Name;
					PersonalizableAttribute personalizableAttribute = Attribute.GetCustomAttribute(propertyInfo, PersonalizableAttribute.PersonalizableAttributeType, true) as PersonalizableAttribute;
					if (personalizableAttribute == null || !personalizableAttribute.IsPersonalizable)
					{
						this._propertyEntries.Remove(name);
					}
					else
					{
						ParameterInfo[] indexParameters = propertyInfo.GetIndexParameters();
						if ((indexParameters != null && indexParameters.Length != 0) || propertyInfo.GetGetMethod() == null || propertyInfo.GetSetMethod() == null)
						{
							throw new HttpException(SR.GetString("PersonalizableTypeEntry_InvalidProperty", new object[]
							{
								name,
								this._type.FullName
							}));
						}
						this._propertyEntries[name] = new PersonalizablePropertyEntry(propertyInfo, personalizableAttribute);
					}
				}
			}
		}

		// Token: 0x04002665 RID: 9829
		private Type _type;

		// Token: 0x04002666 RID: 9830
		private IDictionary _propertyEntries;

		// Token: 0x04002667 RID: 9831
		private PropertyInfo[] _propertyInfos;

		// Token: 0x020009EE RID: 2542
		private sealed class DeclaringTypeComparer : IComparer
		{
			// Token: 0x06006D18 RID: 27928 RVA: 0x00186558 File Offset: 0x00184758
			public int Compare(object x, object y)
			{
				Type declaringType = ((PropertyInfo)x).DeclaringType;
				Type declaringType2 = ((PropertyInfo)y).DeclaringType;
				if (declaringType == declaringType2)
				{
					return 0;
				}
				if (declaringType.IsSubclassOf(declaringType2))
				{
					return 1;
				}
				return -1;
			}
		}
	}
}
