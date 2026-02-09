using System;
using System.Collections;
using System.Collections.Generic;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200009D RID: 157
	internal sealed class FieldSet
	{
		// Token: 0x06000B30 RID: 2864 RVA: 0x0001A87E File Offset: 0x00018A7E
		private FieldSet(IDictionary<IFieldDescriptorLite, object> fields)
		{
			this.fields = fields;
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0001A88D File Offset: 0x00018A8D
		public static FieldSet CreateInstance()
		{
			return new FieldSet(new SortedList<IFieldDescriptorLite, object>());
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0001A89C File Offset: 0x00018A9C
		internal FieldSet MakeImmutable()
		{
			bool flag = false;
			foreach (object obj in this.fields.Values)
			{
				IList<object> list = obj as IList<object>;
				if (list != null && !list.IsReadOnly)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				SortedList<IFieldDescriptorLite, object> sortedList = new SortedList<IFieldDescriptorLite, object>();
				foreach (KeyValuePair<IFieldDescriptorLite, object> keyValuePair in this.fields)
				{
					IList<object> list2 = keyValuePair.Value as IList<object>;
					sortedList[keyValuePair.Key] = ((list2 == null) ? keyValuePair.Value : Lists.AsReadOnly<object>(list2));
				}
				this.fields = sortedList;
			}
			this.fields = Dictionaries.AsReadOnly<IFieldDescriptorLite, object>(this.fields);
			return this;
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x0001A990 File Offset: 0x00018B90
		internal static FieldSet DefaultInstance
		{
			get
			{
				return FieldSet.defaultInstance;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0001A997 File Offset: 0x00018B97
		internal IDictionary<IFieldDescriptorLite, object> AllFields
		{
			get
			{
				return Dictionaries.AsReadOnly<IFieldDescriptorLite, object>(this.fields);
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x0001A9A4 File Offset: 0x00018BA4
		internal IDictionary<FieldDescriptor, object> AllFieldDescriptors
		{
			get
			{
				SortedList<FieldDescriptor, object> sortedList = new SortedList<FieldDescriptor, object>();
				foreach (KeyValuePair<IFieldDescriptorLite, object> keyValuePair in this.fields)
				{
					sortedList.Add((FieldDescriptor)keyValuePair.Key, keyValuePair.Value);
				}
				return Dictionaries.AsReadOnly<FieldDescriptor, object>(sortedList);
			}
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0001AA10 File Offset: 0x00018C10
		public bool HasField(IFieldDescriptorLite field)
		{
			if (field.IsRepeated)
			{
				throw new ArgumentException("HasField() can only be called on non-repeated fields.");
			}
			return this.fields.ContainsKey(field);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0001AA31 File Offset: 0x00018C31
		internal void Clear()
		{
			this.fields.Clear();
		}

		// Token: 0x1700036F RID: 879
		internal object this[IFieldDescriptorLite field]
		{
			get
			{
				object result;
				if (this.fields.TryGetValue(field, out result))
				{
					return result;
				}
				if (field.MappedType != MappedType.Message)
				{
					return field.DefaultValue;
				}
				if (field.IsRepeated)
				{
					return new List<object>();
				}
				return null;
			}
			set
			{
				if (field.IsRepeated)
				{
					List<object> list = value as List<object>;
					if (list == null)
					{
						throw new ArgumentException("Wrong object type used with protocol message reflection.");
					}
					List<object> list2 = new List<object>(list);
					foreach (object value2 in list2)
					{
						FieldSet.VerifyType(field, value2);
					}
					value = list2;
				}
				else
				{
					FieldSet.VerifyType(field, value);
				}
				this.fields[field] = value;
			}
		}

		// Token: 0x17000370 RID: 880
		internal object this[IFieldDescriptorLite field, int index]
		{
			get
			{
				if (!field.IsRepeated)
				{
					throw new ArgumentException("Indexer specifying field and index can only be called on repeated fields.");
				}
				return ((IList<object>)this[field])[index];
			}
			set
			{
				if (!field.IsRepeated)
				{
					throw new ArgumentException("Indexer specifying field and index can only be called on repeated fields.");
				}
				FieldSet.VerifyType(field, value);
				object obj;
				if (!this.fields.TryGetValue(field, out obj))
				{
					throw new ArgumentOutOfRangeException();
				}
				((IList<object>)obj)[index] = value;
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0001AB80 File Offset: 0x00018D80
		internal void AddRepeatedField(IFieldDescriptorLite field, object value)
		{
			if (!field.IsRepeated)
			{
				throw new ArgumentException("AddRepeatedField can only be called on repeated fields.");
			}
			FieldSet.VerifyType(field, value);
			object obj;
			if (!this.fields.TryGetValue(field, out obj))
			{
				obj = new List<object>();
				this.fields[field] = obj;
			}
			((IList<object>)obj).Add(value);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0001ABD6 File Offset: 0x00018DD6
		internal IEnumerator<KeyValuePair<IFieldDescriptorLite, object>> GetEnumerator()
		{
			return this.fields.GetEnumerator();
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x0001ABE4 File Offset: 0x00018DE4
		internal bool IsInitialized
		{
			get
			{
				foreach (KeyValuePair<IFieldDescriptorLite, object> keyValuePair in this.fields)
				{
					IFieldDescriptorLite key = keyValuePair.Key;
					if (key.MappedType == MappedType.Message)
					{
						if (key.IsRepeated)
						{
							using (IEnumerator enumerator2 = ((IEnumerable)keyValuePair.Value).GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj = enumerator2.Current;
									IMessageLite messageLite = (IMessageLite)obj;
									if (!messageLite.IsInitialized)
									{
										return false;
									}
								}
								continue;
							}
						}
						if (!((IMessageLite)keyValuePair.Value).IsInitialized)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0001ACC4 File Offset: 0x00018EC4
		internal bool IsInitializedWithRespectTo(IEnumerable typeFields)
		{
			foreach (object obj in typeFields)
			{
				IFieldDescriptorLite fieldDescriptorLite = (IFieldDescriptorLite)obj;
				if (fieldDescriptorLite.IsRequired && !this.HasField(fieldDescriptorLite))
				{
					return false;
				}
			}
			return this.IsInitialized;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0001AD30 File Offset: 0x00018F30
		public void ClearField(IFieldDescriptorLite field)
		{
			this.fields.Remove(field);
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0001AD3F File Offset: 0x00018F3F
		public int GetRepeatedFieldCount(IFieldDescriptorLite field)
		{
			if (!field.IsRepeated)
			{
				throw new ArgumentException("GetRepeatedFieldCount() can only be called on repeated fields.");
			}
			return ((IList<object>)this[field]).Count;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0001AD68 File Offset: 0x00018F68
		public void MergeFrom(IMessage other)
		{
			foreach (KeyValuePair<FieldDescriptor, object> keyValuePair in other.AllFields)
			{
				this.MergeField(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0001ADC4 File Offset: 0x00018FC4
		public void MergeFrom(FieldSet other)
		{
			foreach (KeyValuePair<IFieldDescriptorLite, object> keyValuePair in other.fields)
			{
				this.MergeField(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0001AE20 File Offset: 0x00019020
		private void MergeField(IFieldDescriptorLite field, object mergeValue)
		{
			object obj;
			this.fields.TryGetValue(field, out obj);
			if (field.IsRepeated)
			{
				if (obj == null)
				{
					obj = new List<object>();
					this.fields[field] = obj;
				}
				IList<object> list = (IList<object>)obj;
				using (IEnumerator enumerator = ((IEnumerable)mergeValue).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object item = enumerator.Current;
						list.Add(item);
					}
					return;
				}
			}
			if (field.MappedType == MappedType.Message && obj != null)
			{
				IMessageLite messageLite = (IMessageLite)obj;
				IMessageLite value = messageLite.WeakToBuilder().WeakMergeFrom((IMessageLite)mergeValue).WeakBuild();
				this[field] = value;
				return;
			}
			this[field] = mergeValue;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0001AEF0 File Offset: 0x000190F0
		public void WriteTo(ICodedOutputStream output)
		{
			foreach (KeyValuePair<IFieldDescriptorLite, object> keyValuePair in this.fields)
			{
				this.WriteField(keyValuePair.Key, keyValuePair.Value, output);
			}
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0001AF4C File Offset: 0x0001914C
		public void WriteField(IFieldDescriptorLite field, object value, ICodedOutputStream output)
		{
			if (field.IsExtension && field.MessageSetWireFormat)
			{
				output.WriteMessageSetExtension(field.FieldNumber, field.Name, (IMessageLite)value);
				return;
			}
			if (!field.IsRepeated)
			{
				output.WriteField(field.FieldType, field.FieldNumber, field.Name, value);
				return;
			}
			IEnumerable list = (IEnumerable)value;
			if (field.IsPacked)
			{
				output.WritePackedArray(field.FieldType, field.FieldNumber, field.Name, list);
				return;
			}
			output.WriteArray(field.FieldType, field.FieldNumber, field.Name, list);
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0001AFE8 File Offset: 0x000191E8
		public int SerializedSize
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<IFieldDescriptorLite, object> keyValuePair in this.fields)
				{
					IFieldDescriptorLite key = keyValuePair.Key;
					object value = keyValuePair.Value;
					if (key.IsExtension && key.MessageSetWireFormat)
					{
						num += CodedOutputStream.ComputeMessageSetExtensionSize(key.FieldNumber, (IMessageLite)value);
					}
					else
					{
						if (key.IsRepeated)
						{
							IEnumerable enumerable = (IEnumerable)value;
							if (key.IsPacked)
							{
								int num2 = 0;
								foreach (object value2 in enumerable)
								{
									num2 += CodedOutputStream.ComputeFieldSizeNoTag(key.FieldType, value2);
								}
								num += num2 + CodedOutputStream.ComputeTagSize(key.FieldNumber) + CodedOutputStream.ComputeRawVarint32Size((uint)num2);
								continue;
							}
							using (IEnumerator enumerator3 = enumerable.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									object value3 = enumerator3.Current;
									num += CodedOutputStream.ComputeFieldSize(key.FieldType, key.FieldNumber, value3);
								}
								continue;
							}
						}
						num += CodedOutputStream.ComputeFieldSize(key.FieldType, key.FieldNumber, value);
					}
				}
				return num;
			}
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0001B190 File Offset: 0x00019390
		private static void VerifyType(IFieldDescriptorLite field, object value)
		{
			ThrowHelper.ThrowIfNull(value, "value");
			bool flag = false;
			switch (field.MappedType)
			{
			case MappedType.Int32:
				flag = (value is int);
				break;
			case MappedType.Int64:
				flag = (value is long);
				break;
			case MappedType.UInt32:
				flag = (value is uint);
				break;
			case MappedType.UInt64:
				flag = (value is ulong);
				break;
			case MappedType.Single:
				flag = (value is float);
				break;
			case MappedType.Double:
				flag = (value is double);
				break;
			case MappedType.Boolean:
				flag = (value is bool);
				break;
			case MappedType.String:
				flag = (value is string);
				break;
			case MappedType.ByteString:
				flag = (value is ByteString);
				break;
			case MappedType.Message:
			{
				IMessageLite messageLite = value as IMessageLite;
				flag = (messageLite != null);
				if (flag && messageLite is IMessage && field is FieldDescriptor)
				{
					flag = (((IMessage)messageLite).DescriptorForType == ((FieldDescriptor)field).MessageType);
				}
				break;
			}
			case MappedType.Enum:
			{
				IEnumLite enumLite = value as IEnumLite;
				flag = (enumLite != null && field.EnumType.IsValidValue(enumLite));
				break;
			}
			}
			if (!flag)
			{
				string text = "Wrong object type used with protocol message reflection.";
				FieldDescriptor fieldDescriptor = field as FieldDescriptor;
				if (fieldDescriptor != null)
				{
					text = text + "Message type \"" + fieldDescriptor.ContainingType.FullName;
					text = text + "\", field \"" + (fieldDescriptor.IsExtension ? fieldDescriptor.FullName : fieldDescriptor.Name);
					text = text + "\", value was type \"" + value.GetType().Name + "\".";
				}
				throw new ArgumentException(text);
			}
		}

		// Token: 0x04000299 RID: 665
		private static readonly FieldSet defaultInstance = new FieldSet(new Dictionary<IFieldDescriptorLite, object>()).MakeImmutable();

		// Token: 0x0400029A RID: 666
		private IDictionary<IFieldDescriptorLite, object> fields;
	}
}
