using System;
using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq.ComponentModel
{
	// Token: 0x02000013 RID: 19
	public class JTypeDescriptor : ICustomTypeDescriptor
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x000052B8 File Offset: 0x000034B8
		public JTypeDescriptor(JObject value)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			this._value = value;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000052D4 File Offset: 0x000034D4
		public virtual PropertyDescriptorCollection GetProperties()
		{
			return this.GetProperties(null);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000052E0 File Offset: 0x000034E0
		private static Type GetTokenPropertyType(JToken token)
		{
			if (!(token is JValue))
			{
				return token.GetType();
			}
			JValue jvalue = (JValue)token;
			if (jvalue.Value == null)
			{
				return typeof(object);
			}
			return jvalue.Value.GetType();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000532C File Offset: 0x0000352C
		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
			if (this._value != null)
			{
				foreach (KeyValuePair<string, JToken> keyValuePair in this._value)
				{
					propertyDescriptorCollection.Add(new JPropertyDescriptor(keyValuePair.Key, JTypeDescriptor.GetTokenPropertyType(keyValuePair.Value)));
				}
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000053B0 File Offset: 0x000035B0
		public AttributeCollection GetAttributes()
		{
			return AttributeCollection.Empty;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000053B8 File Offset: 0x000035B8
		public string GetClassName()
		{
			return null;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000053BC File Offset: 0x000035BC
		public string GetComponentName()
		{
			return null;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000053C0 File Offset: 0x000035C0
		public TypeConverter GetConverter()
		{
			return new TypeConverter();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000053C8 File Offset: 0x000035C8
		public EventDescriptor GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000053CC File Offset: 0x000035CC
		public PropertyDescriptor GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000053D0 File Offset: 0x000035D0
		public object GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000053D4 File Offset: 0x000035D4
		public EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return EventDescriptorCollection.Empty;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000053DC File Offset: 0x000035DC
		public EventDescriptorCollection GetEvents()
		{
			return EventDescriptorCollection.Empty;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000053E4 File Offset: 0x000035E4
		public object GetPropertyOwner(PropertyDescriptor pd)
		{
			return null;
		}

		// Token: 0x0400003E RID: 62
		private readonly JObject _value;
	}
}
