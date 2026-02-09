using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200007B RID: 123
	public class JArray : JContainer, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
	{
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000151C6 File Offset: 0x000133C6
		protected override IList<JToken> ChildrenTokens
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x000151CE File Offset: 0x000133CE
		public override JTokenType Type
		{
			get
			{
				return JTokenType.Array;
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000151D1 File Offset: 0x000133D1
		public JArray()
		{
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000151E4 File Offset: 0x000133E4
		public JArray(JArray other) : base(other)
		{
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x000151F8 File Offset: 0x000133F8
		public JArray(params object[] content) : this(content)
		{
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00015201 File Offset: 0x00013401
		public JArray(object content)
		{
			this.Add(content);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001521C File Offset: 0x0001341C
		internal override bool DeepEquals(JToken node)
		{
			JArray jarray = node as JArray;
			return jarray != null && base.ContentsEqual(jarray);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0001523C File Offset: 0x0001343C
		internal override JToken CloneToken()
		{
			return new JArray(this);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00015244 File Offset: 0x00013444
		public new static JArray Load(JsonReader reader)
		{
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw JsonReaderException.Create(reader, "Error reading JArray from JsonReader.");
			}
			while (reader.TokenType == JsonToken.Comment)
			{
				reader.Read();
			}
			if (reader.TokenType != JsonToken.StartArray)
			{
				throw JsonReaderException.Create(reader, "Error reading JArray from JsonReader. Current JsonReader item is not an array: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JArray jarray = new JArray();
			jarray.SetLineInfo(reader as IJsonLineInfo);
			jarray.ReadTokenFrom(reader);
			return jarray;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x000152C4 File Offset: 0x000134C4
		public new static JArray Parse(string json)
		{
			JsonReader jsonReader = new JsonTextReader(new StringReader(json));
			JArray result = JArray.Load(jsonReader);
			if (jsonReader.Read() && jsonReader.TokenType != JsonToken.Comment)
			{
				throw JsonReaderException.Create(jsonReader, "Additional text found in JSON string after parsing content.");
			}
			return result;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00015302 File Offset: 0x00013502
		public new static JArray FromObject(object o)
		{
			return JArray.FromObject(o, new JsonSerializer());
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00015310 File Offset: 0x00013510
		public new static JArray FromObject(object o, JsonSerializer jsonSerializer)
		{
			JToken jtoken = JToken.FromObjectInternal(o, jsonSerializer);
			if (jtoken.Type != JTokenType.Array)
			{
				throw new ArgumentException("Object serialized to {0}. JArray instance expected.".FormatWith(CultureInfo.InvariantCulture, jtoken.Type));
			}
			return (JArray)jtoken;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00015354 File Offset: 0x00013554
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WriteStartArray();
			for (int i = 0; i < this._values.Count; i++)
			{
				this._values[i].WriteTo(writer, converters);
			}
			writer.WriteEndArray();
		}

		// Token: 0x17000131 RID: 305
		public override JToken this[object key]
		{
			get
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				if (!(key is int))
				{
					throw new ArgumentException("Accessed JArray values with invalid key value: {0}. Array position index expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
				}
				return this.GetItem((int)key);
			}
			set
			{
				ValidationUtils.ArgumentNotNull(key, "o");
				if (!(key is int))
				{
					throw new ArgumentException("Set JArray values with invalid key value: {0}. Array position index expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
				}
				this.SetItem((int)key, value);
			}
		}

		// Token: 0x17000132 RID: 306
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

		// Token: 0x0600061E RID: 1566 RVA: 0x00015422 File Offset: 0x00013622
		public int IndexOf(JToken item)
		{
			return base.IndexOfItem(item);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0001542B File Offset: 0x0001362B
		public void Insert(int index, JToken item)
		{
			this.InsertItem(index, item, false);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00015436 File Offset: 0x00013636
		public void RemoveAt(int index)
		{
			this.RemoveItemAt(index);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001543F File Offset: 0x0001363F
		public void Add(JToken item)
		{
			this.Add(item);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00015448 File Offset: 0x00013648
		public void Clear()
		{
			this.ClearItems();
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00015450 File Offset: 0x00013650
		public bool Contains(JToken item)
		{
			return this.ContainsItem(item);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00015459 File Offset: 0x00013659
		void ICollection<JToken>.CopyTo(JToken[] array, int arrayIndex)
		{
			this.CopyItemsTo(array, arrayIndex);
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00015463 File Offset: 0x00013663
		bool ICollection<JToken>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00015466 File Offset: 0x00013666
		public bool Remove(JToken item)
		{
			return this.RemoveItem(item);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001546F File Offset: 0x0001366F
		internal override int GetDeepHashCode()
		{
			return base.ContentsHashCode();
		}

		// Token: 0x040001AC RID: 428
		private readonly List<JToken> _values = new List<JToken>();
	}
}
