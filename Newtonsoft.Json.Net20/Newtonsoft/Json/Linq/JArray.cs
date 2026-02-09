using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200003C RID: 60
	public class JArray : JContainer, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0000E410 File Offset: 0x0000C610
		public override JTokenType Type
		{
			get
			{
				return JTokenType.Array;
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000E414 File Offset: 0x0000C614
		public JArray()
		{
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000E41C File Offset: 0x0000C61C
		public JArray(JArray other) : base(other)
		{
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000E428 File Offset: 0x0000C628
		public JArray(params object[] content) : this(content)
		{
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000E434 File Offset: 0x0000C634
		public JArray(object content)
		{
			base.Add(content);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000E444 File Offset: 0x0000C644
		internal override bool DeepEquals(JToken node)
		{
			JArray jarray = node as JArray;
			return jarray != null && base.ContentsEqual(jarray);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000E46C File Offset: 0x0000C66C
		internal override JToken CloneToken()
		{
			return new JArray(this);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000E474 File Offset: 0x0000C674
		public static JArray Load(JsonReader reader)
		{
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw new Exception("Error reading JArray from JsonReader.");
			}
			if (reader.TokenType != JsonToken.StartArray)
			{
				throw new Exception("Error reading JArray from JsonReader. Current JsonReader item is not an array: {0}".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					reader.TokenType
				}));
			}
			JArray jarray = new JArray();
			jarray.SetLineInfo(reader as IJsonLineInfo);
			if (!reader.Read())
			{
				throw new Exception("Error reading JArray from JsonReader.");
			}
			jarray.ReadContentFrom(reader);
			return jarray;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000E514 File Offset: 0x0000C714
		public static JArray Parse(string json)
		{
			JsonReader reader = new JsonTextReader(new StringReader(json));
			return JArray.Load(reader);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000E538 File Offset: 0x0000C738
		public new static JArray FromObject(object o)
		{
			return JArray.FromObject(o, new JsonSerializer());
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000E548 File Offset: 0x0000C748
		public new static JArray FromObject(object o, JsonSerializer jsonSerializer)
		{
			JToken jtoken = JToken.FromObjectInternal(o, jsonSerializer);
			if (jtoken.Type != JTokenType.Array)
			{
				throw new ArgumentException("Object serialized to {0}. JArray instance expected.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					jtoken.Type
				}));
			}
			return (JArray)jtoken;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000E5A4 File Offset: 0x0000C7A4
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WriteStartArray();
			foreach (JToken jtoken in this.Children())
			{
				jtoken.WriteTo(writer, converters);
			}
			writer.WriteEndArray();
		}

		// Token: 0x17000089 RID: 137
		public override JToken this[object key]
		{
			get
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				if (!(key is int))
				{
					throw new ArgumentException("Accessed JArray values with invalid key value: {0}. Array position index expected.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						MiscellaneousUtils.ToString(key)
					}));
				}
				return this.GetItem((int)key);
			}
			set
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				if (!(key is int))
				{
					throw new ArgumentException("Set JArray values with invalid key value: {0}. Array position index expected.".FormatWith(CultureInfo.InvariantCulture, new object[]
					{
						MiscellaneousUtils.ToString(key)
					}));
				}
				this.SetItem((int)key, value);
			}
		}

		// Token: 0x1700008A RID: 138
		public JToken this[int index]
		{
			get
			{
				return this.GetItem(index);
			}
			set
			{
				this.SetItem(index, value);
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000E6E4 File Offset: 0x0000C8E4
		public int IndexOf(JToken item)
		{
			return base.IndexOfItem(item);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000E6F0 File Offset: 0x0000C8F0
		public void Insert(int index, JToken item)
		{
			this.InsertItem(index, item);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000E6FC File Offset: 0x0000C8FC
		public void RemoveAt(int index)
		{
			this.RemoveItemAt(index);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000E708 File Offset: 0x0000C908
		public void Add(JToken item)
		{
			base.Add(item);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000E714 File Offset: 0x0000C914
		public void Clear()
		{
			this.ClearItems();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000E71C File Offset: 0x0000C91C
		public bool Contains(JToken item)
		{
			return this.ContainsItem(item);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000E728 File Offset: 0x0000C928
		void ICollection<JToken>.CopyTo(JToken[] array, int arrayIndex)
		{
			this.CopyItemsTo(array, arrayIndex);
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0000E734 File Offset: 0x0000C934
		public int Count
		{
			get
			{
				return this.CountItems();
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0000E73C File Offset: 0x0000C93C
		bool ICollection<JToken>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000E740 File Offset: 0x0000C940
		public bool Remove(JToken item)
		{
			return this.RemoveItem(item);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000E74C File Offset: 0x0000C94C
		internal override int GetDeepHashCode()
		{
			return base.ContentsHashCode();
		}
	}
}
