using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq.ComponentModel;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200003B RID: 59
	[TypeDescriptionProvider(typeof(JTypeDescriptionProvider))]
	public class JObject : JContainer, IDictionary<string, JToken>, ICollection<KeyValuePair<string, JToken>>, IEnumerable<KeyValuePair<string, JToken>>, IEnumerable, INotifyPropertyChanged
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600034C RID: 844 RVA: 0x0000DCB4 File Offset: 0x0000BEB4
		// (remove) Token: 0x0600034D RID: 845 RVA: 0x0000DCD0 File Offset: 0x0000BED0
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x0600034E RID: 846 RVA: 0x0000DCEC File Offset: 0x0000BEEC
		public JObject()
		{
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000DCF4 File Offset: 0x0000BEF4
		public JObject(JObject other) : base(other)
		{
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000DD00 File Offset: 0x0000BF00
		public JObject(params object[] content) : this(content)
		{
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000DD0C File Offset: 0x0000BF0C
		public JObject(object content)
		{
			base.Add(content);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000DD1C File Offset: 0x0000BF1C
		internal override bool DeepEquals(JToken node)
		{
			JObject jobject = node as JObject;
			return jobject != null && base.ContentsEqual(jobject);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000DD44 File Offset: 0x0000BF44
		internal override void ValidateToken(JToken o, JToken existing)
		{
			ValidationUtils.ArgumentNotNull(o, "o");
			if (o.Type != JTokenType.Property)
			{
				throw new ArgumentException("Can not add {0} to {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					o.GetType(),
					base.GetType()
				}));
			}
			JProperty jproperty = (JProperty)o;
			foreach (JToken jtoken in this.Children())
			{
				JProperty jproperty2 = (JProperty)jtoken;
				if (jproperty2 != existing && string.Equals(jproperty2.Name, jproperty.Name, StringComparison.Ordinal))
				{
					throw new ArgumentException("Can not add property {0} to {1}. Property with the same name already exists on object.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						jproperty.Name,
						base.GetType()
					}));
				}
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000DE4C File Offset: 0x0000C04C
		internal void InternalPropertyChanged(JProperty childProperty)
		{
			this.OnPropertyChanged(childProperty.Name);
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemChanged, base.IndexOfItem(childProperty)));
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000DE7C File Offset: 0x0000C07C
		internal void InternalPropertyChanging(JProperty childProperty)
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000DE80 File Offset: 0x0000C080
		internal override JToken CloneToken()
		{
			return new JObject(this);
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0000DE88 File Offset: 0x0000C088
		public override JTokenType Type
		{
			get
			{
				return JTokenType.Object;
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000DE8C File Offset: 0x0000C08C
		public IEnumerable<JProperty> Properties()
		{
			return this.Children().Cast<JProperty>();
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000DEA0 File Offset: 0x0000C0A0
		public JProperty Property(string name)
		{
			return (from p in this.Properties()
			where string.Equals(p.Name, name, StringComparison.Ordinal)
			select p).SingleOrDefault<JProperty>();
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000DEDC File Offset: 0x0000C0DC
		public JEnumerable<JToken> PropertyValues()
		{
			return new JEnumerable<JToken>(from p in this.Properties()
			select p.Value);
		}

		// Token: 0x17000082 RID: 130
		public override JToken this[object key]
		{
			get
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				string text = key as string;
				if (text == null)
				{
					throw new ArgumentException("Accessed JObject values with invalid key value: {0}. Object property name expected.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						MiscellaneousUtils.ToString(key)
					}));
				}
				return this[text];
			}
			set
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				string text = key as string;
				if (text == null)
				{
					throw new ArgumentException("Set JObject values with invalid key value: {0}. Object property name expected.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						MiscellaneousUtils.ToString(key)
					}));
				}
				this[text] = value;
			}
		}

		// Token: 0x17000083 RID: 131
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
				base.Add(new JProperty(propertyName, value));
				this.OnPropertyChanged(propertyName);
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000E038 File Offset: 0x0000C238
		public static JObject Load(JsonReader reader)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw new Exception("Error reading JObject from JsonReader.");
			}
			if (reader.TokenType != JsonToken.StartObject)
			{
				throw new Exception("Error reading JObject from JsonReader. Current JsonReader item is not an object: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					reader.TokenType
				}));
			}
			JObject jobject = new JObject();
			jobject.SetLineInfo(reader as IJsonLineInfo);
			if (!reader.Read())
			{
				throw new Exception("Error reading JObject from JsonReader.");
			}
			jobject.ReadContentFrom(reader);
			return jobject;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000E0E0 File Offset: 0x0000C2E0
		public static JObject Parse(string json)
		{
			JsonReader reader = new JsonTextReader(new StringReader(json));
			return JObject.Load(reader);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000E104 File Offset: 0x0000C304
		public new static JObject FromObject(object o)
		{
			return JObject.FromObject(o, new JsonSerializer());
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000E114 File Offset: 0x0000C314
		public new static JObject FromObject(object o, JsonSerializer jsonSerializer)
		{
			JToken jtoken = JToken.FromObjectInternal(o, jsonSerializer);
			if (jtoken != null && jtoken.Type != JTokenType.Object)
			{
				throw new ArgumentException("Object serialized to {0}. JObject instance expected.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					jtoken.Type
				}));
			}
			return (JObject)jtoken;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000E174 File Offset: 0x0000C374
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WriteStartObject();
			foreach (JProperty jproperty in this.Properties())
			{
				jproperty.WriteTo(writer, converters);
			}
			writer.WriteEndObject();
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
		public void Add(string propertyName, JToken value)
		{
			base.Add(new JProperty(propertyName, value));
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000E1E8 File Offset: 0x0000C3E8
		bool IDictionary<string, JToken>.ContainsKey(string key)
		{
			return this.Property(key) != null;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000E1F8 File Offset: 0x0000C3F8
		ICollection<string> IDictionary<string, JToken>.Keys
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000E200 File Offset: 0x0000C400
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

		// Token: 0x06000368 RID: 872 RVA: 0x0000E228 File Offset: 0x0000C428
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0000E258 File Offset: 0x0000C458
		ICollection<JToken> IDictionary<string, JToken>.Values
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000E260 File Offset: 0x0000C460
		void ICollection<KeyValuePair<string, JToken>>.Add(KeyValuePair<string, JToken> item)
		{
			base.Add(new JProperty(item.Key, item.Value));
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000E27C File Offset: 0x0000C47C
		void ICollection<KeyValuePair<string, JToken>>.Clear()
		{
			base.RemoveAll();
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000E284 File Offset: 0x0000C484
		bool ICollection<KeyValuePair<string, JToken>>.Contains(KeyValuePair<string, JToken> item)
		{
			JProperty jproperty = this.Property(item.Key);
			return jproperty != null && jproperty.Value == item.Value;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000E2BC File Offset: 0x0000C4BC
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
			if (arrayIndex >= array.Length)
			{
				throw new ArgumentException("arrayIndex is equal to or greater than the length of array.");
			}
			if (this.Count > array.Length - arrayIndex)
			{
				throw new ArgumentException("The number of elements in the source JObject is greater than the available space from arrayIndex to the end of the destination array.");
			}
			int num = 0;
			foreach (JProperty jproperty in this.Properties())
			{
				array[arrayIndex + num] = new KeyValuePair<string, JToken>(jproperty.Name, jproperty.Value);
				num++;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000E388 File Offset: 0x0000C588
		public int Count
		{
			get
			{
				return this.Children().Count<JToken>();
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0000E39C File Offset: 0x0000C59C
		bool ICollection<KeyValuePair<string, JToken>>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000E3A0 File Offset: 0x0000C5A0
		bool ICollection<KeyValuePair<string, JToken>>.Remove(KeyValuePair<string, JToken> item)
		{
			if (!((ICollection<KeyValuePair<string, JToken>>)this).Contains(item))
			{
				return false;
			}
			((IDictionary<string, JToken>)this).Remove(item.Key);
			return true;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000E3C0 File Offset: 0x0000C5C0
		internal override int GetDeepHashCode()
		{
			return base.ContentsHashCode();
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000E3C8 File Offset: 0x0000C5C8
		public IEnumerator<KeyValuePair<string, JToken>> GetEnumerator()
		{
			foreach (JProperty property in this.Properties())
			{
				yield return new KeyValuePair<string, JToken>(property.Name, property.Value);
			}
			yield break;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000E3E8 File Offset: 0x0000C5E8
		protected virtual void OnPropertyChanged(string propertyName)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}
	}
}
