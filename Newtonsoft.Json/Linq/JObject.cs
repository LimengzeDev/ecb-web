using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000079 RID: 121
	public class JObject : JContainer, IDictionary<string, JToken>, ICollection<KeyValuePair<string, JToken>>, IEnumerable<KeyValuePair<string, JToken>>, IEnumerable, INotifyPropertyChanged, ICustomTypeDescriptor, INotifyPropertyChanging
	{
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00014715 File Offset: 0x00012915
		protected override IList<JToken> ChildrenTokens
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060005CB RID: 1483 RVA: 0x00014720 File Offset: 0x00012920
		// (remove) Token: 0x060005CC RID: 1484 RVA: 0x00014758 File Offset: 0x00012958
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060005CD RID: 1485 RVA: 0x00014790 File Offset: 0x00012990
		// (remove) Token: 0x060005CE RID: 1486 RVA: 0x000147C8 File Offset: 0x000129C8
		public event PropertyChangingEventHandler PropertyChanging;

		// Token: 0x060005CF RID: 1487 RVA: 0x000147FD File Offset: 0x000129FD
		public JObject()
		{
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00014810 File Offset: 0x00012A10
		public JObject(JObject other) : base(other)
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00014824 File Offset: 0x00012A24
		public JObject(params object[] content) : this(content)
		{
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001482D File Offset: 0x00012A2D
		public JObject(object content)
		{
			this.Add(content);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00014848 File Offset: 0x00012A48
		internal override bool DeepEquals(JToken node)
		{
			JObject jobject = node as JObject;
			return jobject != null && this._properties.Compare(jobject._properties);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00014872 File Offset: 0x00012A72
		internal override void InsertItem(int index, JToken item, bool skipParentCheck)
		{
			if (item != null && item.Type == JTokenType.Comment)
			{
				return;
			}
			base.InsertItem(index, item, skipParentCheck);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0001488C File Offset: 0x00012A8C
		internal override void ValidateToken(JToken o, JToken existing)
		{
			ValidationUtils.ArgumentNotNull(o, "o");
			if (o.Type != JTokenType.Property)
			{
				throw new ArgumentException("Can not add {0} to {1}.".FormatWith(CultureInfo.InvariantCulture, o.GetType(), base.GetType()));
			}
			JProperty jproperty = (JProperty)o;
			if (existing != null)
			{
				JProperty jproperty2 = (JProperty)existing;
				if (jproperty.Name == jproperty2.Name)
				{
					return;
				}
			}
			if (this._properties.TryGetValue(jproperty.Name, out existing))
			{
				throw new ArgumentException("Can not add property {0} to {1}. Property with the same name already exists on object.".FormatWith(CultureInfo.InvariantCulture, jproperty.Name, base.GetType()));
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001492C File Offset: 0x00012B2C
		internal void InternalPropertyChanged(JProperty childProperty)
		{
			this.OnPropertyChanged(childProperty.Name);
			if (this._listChanged != null)
			{
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemChanged, base.IndexOfItem(childProperty)));
			}
			if (this._collectionChanged != null)
			{
				this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, childProperty, childProperty, base.IndexOfItem(childProperty)));
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001497D File Offset: 0x00012B7D
		internal void InternalPropertyChanging(JProperty childProperty)
		{
			this.OnPropertyChanging(childProperty.Name);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0001498B File Offset: 0x00012B8B
		internal override JToken CloneToken()
		{
			return new JObject(this);
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00014993 File Offset: 0x00012B93
		public override JTokenType Type
		{
			get
			{
				return JTokenType.Object;
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00014996 File Offset: 0x00012B96
		public IEnumerable<JProperty> Properties()
		{
			return this._properties.Cast<JProperty>();
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000149A4 File Offset: 0x00012BA4
		public JProperty Property(string name)
		{
			if (name == null)
			{
				return null;
			}
			JToken jtoken;
			this._properties.TryGetValue(name, out jtoken);
			return (JProperty)jtoken;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000149D3 File Offset: 0x00012BD3
		public JEnumerable<JToken> PropertyValues()
		{
			return new JEnumerable<JToken>(from p in this.Properties()
			select p.Value);
		}

		// Token: 0x1700012A RID: 298
		public override JToken this[object key]
		{
			get
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				string text = key as string;
				if (text == null)
				{
					throw new ArgumentException("Accessed JObject values with invalid key value: {0}. Object property name expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
				}
				return this[text];
			}
			set
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				string text = key as string;
				if (text == null)
				{
					throw new ArgumentException("Set JObject values with invalid key value: {0}. Object property name expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
				}
				this[text] = value;
			}
		}

		// Token: 0x1700012B RID: 299
		public JToken this[string propertyName]
		{
			get
			{
				ValidationUtils.ArgumentNotNull(propertyName, "propertyName");
				JProperty jproperty = this.Property(propertyName);
				if (jproperty == null)
				{
					return null;
				}
				return jproperty.Value;
			}
			set
			{
				JProperty jproperty = this.Property(propertyName);
				if (jproperty != null)
				{
					jproperty.Value = value;
					return;
				}
				this.OnPropertyChanging(propertyName);
				this.Add(new JProperty(propertyName, value));
				this.OnPropertyChanged(propertyName);
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00014AF8 File Offset: 0x00012CF8
		public new static JObject Load(JsonReader reader)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw JsonReaderException.Create(reader, "Error reading JObject from JsonReader.");
			}
			while (reader.TokenType == JsonToken.Comment)
			{
				reader.Read();
			}
			if (reader.TokenType != JsonToken.StartObject)
			{
				throw JsonReaderException.Create(reader, "Error reading JObject from JsonReader. Current JsonReader item is not an object: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JObject jobject = new JObject();
			jobject.SetLineInfo(reader as IJsonLineInfo);
			jobject.ReadTokenFrom(reader);
			return jobject;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00014B80 File Offset: 0x00012D80
		public new static JObject Parse(string json)
		{
			JsonReader jsonReader = new JsonTextReader(new StringReader(json));
			JObject result = JObject.Load(jsonReader);
			if (jsonReader.Read() && jsonReader.TokenType != JsonToken.Comment)
			{
				throw JsonReaderException.Create(jsonReader, "Additional text found in JSON string after parsing content.");
			}
			return result;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00014BBE File Offset: 0x00012DBE
		public new static JObject FromObject(object o)
		{
			return JObject.FromObject(o, new JsonSerializer());
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00014BCC File Offset: 0x00012DCC
		public new static JObject FromObject(object o, JsonSerializer jsonSerializer)
		{
			JToken jtoken = JToken.FromObjectInternal(o, jsonSerializer);
			if (jtoken != null && jtoken.Type != JTokenType.Object)
			{
				throw new ArgumentException("Object serialized to {0}. JObject instance expected.".FormatWith(CultureInfo.InvariantCulture, jtoken.Type));
			}
			return (JObject)jtoken;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00014C14 File Offset: 0x00012E14
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WriteStartObject();
			for (int i = 0; i < this._properties.Count; i++)
			{
				this._properties[i].WriteTo(writer, converters);
			}
			writer.WriteEndObject();
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00014C56 File Offset: 0x00012E56
		public JToken GetValue(string propertyName)
		{
			return this.GetValue(propertyName, StringComparison.Ordinal);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00014C60 File Offset: 0x00012E60
		public JToken GetValue(string propertyName, StringComparison comparison)
		{
			if (propertyName == null)
			{
				return null;
			}
			JProperty jproperty = this.Property(propertyName);
			if (jproperty != null)
			{
				return jproperty.Value;
			}
			if (comparison != StringComparison.Ordinal)
			{
				foreach (JToken jtoken in this._properties)
				{
					JProperty jproperty2 = (JProperty)jtoken;
					if (string.Equals(jproperty2.Name, propertyName, comparison))
					{
						return jproperty2.Value;
					}
				}
			}
			return null;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00014CE4 File Offset: 0x00012EE4
		public bool TryGetValue(string propertyName, StringComparison comparison, out JToken value)
		{
			value = this.GetValue(propertyName, comparison);
			return value != null;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00014CF8 File Offset: 0x00012EF8
		public void Add(string propertyName, JToken value)
		{
			this.Add(new JProperty(propertyName, value));
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00014D07 File Offset: 0x00012F07
		bool IDictionary<string, JToken>.ContainsKey(string key)
		{
			return this._properties.Contains(key);
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00014D15 File Offset: 0x00012F15
		ICollection<string> IDictionary<string, JToken>.Keys
		{
			get
			{
				return this._properties.Keys;
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00014D24 File Offset: 0x00012F24
		public bool Remove(string propertyName)
		{
			JProperty jproperty = this.Property(propertyName);
			if (jproperty == null)
			{
				return false;
			}
			jproperty.Remove();
			return true;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00014D48 File Offset: 0x00012F48
		public bool TryGetValue(string propertyName, out JToken value)
		{
			JProperty jproperty = this.Property(propertyName);
			if (jproperty == null)
			{
				value = null;
				return false;
			}
			value = jproperty.Value;
			return true;
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00014D6E File Offset: 0x00012F6E
		ICollection<JToken> IDictionary<string, JToken>.Values
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00014D75 File Offset: 0x00012F75
		void ICollection<KeyValuePair<string, JToken>>.Add(KeyValuePair<string, JToken> item)
		{
			this.Add(new JProperty(item.Key, item.Value));
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00014D90 File Offset: 0x00012F90
		void ICollection<KeyValuePair<string, JToken>>.Clear()
		{
			base.RemoveAll();
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00014D98 File Offset: 0x00012F98
		bool ICollection<KeyValuePair<string, JToken>>.Contains(KeyValuePair<string, JToken> item)
		{
			JProperty jproperty = this.Property(item.Key);
			return jproperty != null && jproperty.Value == item.Value;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00014DC8 File Offset: 0x00012FC8
		void ICollection<KeyValuePair<string, JToken>>.CopyTo(KeyValuePair<string, JToken>[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex", "arrayIndex is less than 0.");
			}
			if (arrayIndex >= array.Length && arrayIndex != 0)
			{
				throw new ArgumentException("arrayIndex is equal to or greater than the length of array.");
			}
			if (base.Count > array.Length - arrayIndex)
			{
				throw new ArgumentException("The number of elements in the source JObject is greater than the available space from arrayIndex to the end of the destination array.");
			}
			int num = 0;
			foreach (JToken jtoken in this._properties)
			{
				JProperty jproperty = (JProperty)jtoken;
				array[arrayIndex + num] = new KeyValuePair<string, JToken>(jproperty.Name, jproperty.Value);
				num++;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00014E88 File Offset: 0x00013088
		bool ICollection<KeyValuePair<string, JToken>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00014E8B File Offset: 0x0001308B
		bool ICollection<KeyValuePair<string, JToken>>.Remove(KeyValuePair<string, JToken> item)
		{
			if (!((ICollection<KeyValuePair<string, JToken>>)this).Contains(item))
			{
				return false;
			}
			((IDictionary<string, JToken>)this).Remove(item.Key);
			return true;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00014EA7 File Offset: 0x000130A7
		internal override int GetDeepHashCode()
		{
			return base.ContentsHashCode();
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00015004 File Offset: 0x00013204
		public IEnumerator<KeyValuePair<string, JToken>> GetEnumerator()
		{
			foreach (JToken jtoken in this._properties)
			{
				JProperty property = (JProperty)jtoken;
				yield return new KeyValuePair<string, JToken>(property.Name, property.Value);
			}
			yield break;
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00015020 File Offset: 0x00013220
		protected virtual void OnPropertyChanged(string propertyName)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001503C File Offset: 0x0001323C
		protected virtual void OnPropertyChanging(string propertyName)
		{
			if (this.PropertyChanging != null)
			{
				this.PropertyChanging(this, new PropertyChangingEventArgs(propertyName));
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00015058 File Offset: 0x00013258
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00015064 File Offset: 0x00013264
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

		// Token: 0x060005FB RID: 1531 RVA: 0x000150A8 File Offset: 0x000132A8
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
			foreach (KeyValuePair<string, JToken> keyValuePair in this)
			{
				propertyDescriptorCollection.Add(new JPropertyDescriptor(keyValuePair.Key, JObject.GetTokenPropertyType(keyValuePair.Value)));
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00015110 File Offset: 0x00013310
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return AttributeCollection.Empty;
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00015117 File Offset: 0x00013317
		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001511A File Offset: 0x0001331A
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001511D File Offset: 0x0001331D
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return new TypeConverter();
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00015124 File Offset: 0x00013324
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00015127 File Offset: 0x00013327
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001512A File Offset: 0x0001332A
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001512D File Offset: 0x0001332D
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return EventDescriptorCollection.Empty;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00015134 File Offset: 0x00013334
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return EventDescriptorCollection.Empty;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001513B File Offset: 0x0001333B
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return null;
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001513E File Offset: 0x0001333E
		protected override DynamicMetaObject GetMetaObject(Expression parameter)
		{
			return new DynamicProxyMetaObject<JObject>(parameter, this, new JObject.JObjectDynamicProxy(), true);
		}

		// Token: 0x040001A7 RID: 423
		private readonly JPropertyKeyedCollection _properties = new JPropertyKeyedCollection();

		// Token: 0x0200007A RID: 122
		private class JObjectDynamicProxy : DynamicProxy<JObject>
		{
			// Token: 0x06000608 RID: 1544 RVA: 0x0001514D File Offset: 0x0001334D
			public override bool TryGetMember(JObject instance, GetMemberBinder binder, out object result)
			{
				result = instance[binder.Name];
				return true;
			}

			// Token: 0x06000609 RID: 1545 RVA: 0x00015160 File Offset: 0x00013360
			public override bool TrySetMember(JObject instance, SetMemberBinder binder, object value)
			{
				JToken jtoken = value as JToken;
				if (jtoken == null)
				{
					jtoken = new JValue(value);
				}
				instance[binder.Name] = jtoken;
				return true;
			}

			// Token: 0x0600060A RID: 1546 RVA: 0x00015194 File Offset: 0x00013394
			public override IEnumerable<string> GetDynamicMemberNames(JObject instance)
			{
				return from p in instance.Properties()
				select p.Name;
			}
		}
	}
}
