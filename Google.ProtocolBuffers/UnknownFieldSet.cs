using System;
using System.Collections.Generic;
using System.IO;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000B7 RID: 183
	public sealed class UnknownFieldSet : IMessageLite
	{
		// Token: 0x06000C0E RID: 3086 RVA: 0x0001E86C File Offset: 0x0001CA6C
		private UnknownFieldSet(IDictionary<int, UnknownField> fields)
		{
			this.fields = fields;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0001E87B File Offset: 0x0001CA7B
		public static UnknownFieldSet.Builder CreateBuilder()
		{
			return new UnknownFieldSet.Builder();
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0001E882 File Offset: 0x0001CA82
		public static UnknownFieldSet.Builder CreateBuilder(UnknownFieldSet original)
		{
			return new UnknownFieldSet.Builder().MergeFrom(original);
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0001E88F File Offset: 0x0001CA8F
		public static UnknownFieldSet DefaultInstance
		{
			get
			{
				return UnknownFieldSet.defaultInstance;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x0001E896 File Offset: 0x0001CA96
		public IDictionary<int, UnknownField> FieldDictionary
		{
			get
			{
				return Dictionaries.AsReadOnly<int, UnknownField>(this.fields);
			}
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0001E8A3 File Offset: 0x0001CAA3
		public bool HasField(int field)
		{
			return this.fields.ContainsKey(field);
		}

		// Token: 0x17000395 RID: 917
		public UnknownField this[int number]
		{
			get
			{
				UnknownField result;
				if (!this.fields.TryGetValue(number, out result))
				{
					result = UnknownField.DefaultInstance;
				}
				return result;
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0001E8D8 File Offset: 0x0001CAD8
		public void WriteTo(ICodedOutputStream output)
		{
			foreach (KeyValuePair<int, UnknownField> keyValuePair in this.fields)
			{
				keyValuePair.Value.WriteTo(keyValuePair.Key, output);
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x0001E934 File Offset: 0x0001CB34
		public int SerializedSize
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<int, UnknownField> keyValuePair in this.fields)
				{
					num += keyValuePair.Value.GetSerializedSize(keyValuePair.Key);
				}
				return num;
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0001E994 File Offset: 0x0001CB94
		public override string ToString()
		{
			return TextFormat.PrintToString(this);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0001E99C File Offset: 0x0001CB9C
		public void PrintTo(TextWriter writer)
		{
			TextFormat.Print(this, writer);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0001E9A8 File Offset: 0x0001CBA8
		public ByteString ToByteString()
		{
			ByteString.CodedBuilder codedBuilder = new ByteString.CodedBuilder(this.SerializedSize);
			this.WriteTo(codedBuilder.CodedOutput);
			return codedBuilder.Build();
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0001E9D4 File Offset: 0x0001CBD4
		public byte[] ToByteArray()
		{
			byte[] array = new byte[this.SerializedSize];
			CodedOutputStream codedOutputStream = CodedOutputStream.CreateInstance(array);
			this.WriteTo(codedOutputStream);
			codedOutputStream.CheckNoSpaceLeft();
			return array;
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0001EA04 File Offset: 0x0001CC04
		public void WriteTo(Stream output)
		{
			CodedOutputStream codedOutputStream = CodedOutputStream.CreateInstance(output);
			this.WriteTo(codedOutputStream);
			codedOutputStream.Flush();
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0001EA28 File Offset: 0x0001CC28
		public void WriteAsMessageSetTo(ICodedOutputStream output)
		{
			foreach (KeyValuePair<int, UnknownField> keyValuePair in this.fields)
			{
				keyValuePair.Value.WriteAsMessageSetExtensionTo(keyValuePair.Key, output);
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x0001EA84 File Offset: 0x0001CC84
		public int SerializedSizeAsMessageSet
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<int, UnknownField> keyValuePair in this.fields)
				{
					num += keyValuePair.Value.GetSerializedSizeAsMessageSetExtension(keyValuePair.Key);
				}
				return num;
			}
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0001EAE4 File Offset: 0x0001CCE4
		public override bool Equals(object other)
		{
			if (object.ReferenceEquals(this, other))
			{
				return true;
			}
			UnknownFieldSet unknownFieldSet = other as UnknownFieldSet;
			return unknownFieldSet != null && Dictionaries.Equals<int, UnknownField>(this.fields, unknownFieldSet.fields);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0001EB19 File Offset: 0x0001CD19
		public override int GetHashCode()
		{
			return Dictionaries.GetHashCode<int, UnknownField>(this.fields);
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0001EB26 File Offset: 0x0001CD26
		public static UnknownFieldSet ParseFrom(ICodedInputStream input)
		{
			return UnknownFieldSet.CreateBuilder().MergeFrom(input).Build();
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0001EB38 File Offset: 0x0001CD38
		public static UnknownFieldSet ParseFrom(ByteString data)
		{
			return UnknownFieldSet.CreateBuilder().MergeFrom(data).Build();
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0001EB4A File Offset: 0x0001CD4A
		public static UnknownFieldSet ParseFrom(byte[] data)
		{
			return UnknownFieldSet.CreateBuilder().MergeFrom(data).Build();
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0001EB5C File Offset: 0x0001CD5C
		public static UnknownFieldSet ParseFrom(Stream input)
		{
			return UnknownFieldSet.CreateBuilder().MergeFrom(input).Build();
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x0001EB6E File Offset: 0x0001CD6E
		public bool IsInitialized
		{
			get
			{
				return this.fields != null;
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0001EB7C File Offset: 0x0001CD7C
		public void WriteDelimitedTo(Stream output)
		{
			CodedOutputStream codedOutputStream = CodedOutputStream.CreateInstance(output);
			codedOutputStream.WriteRawVarint32((uint)this.SerializedSize);
			this.WriteTo(codedOutputStream);
			codedOutputStream.Flush();
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0001EBA9 File Offset: 0x0001CDA9
		public IBuilderLite WeakCreateBuilderForType()
		{
			return new UnknownFieldSet.Builder();
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0001EBB0 File Offset: 0x0001CDB0
		public IBuilderLite WeakToBuilder()
		{
			return new UnknownFieldSet.Builder(this.fields);
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x0001EBBD File Offset: 0x0001CDBD
		public IMessageLite WeakDefaultInstanceForType
		{
			get
			{
				return UnknownFieldSet.defaultInstance;
			}
		}

		// Token: 0x040002D4 RID: 724
		private static readonly UnknownFieldSet defaultInstance = new UnknownFieldSet(new Dictionary<int, UnknownField>());

		// Token: 0x040002D5 RID: 725
		private readonly IDictionary<int, UnknownField> fields;

		// Token: 0x020000B8 RID: 184
		public sealed class Builder : IBuilderLite
		{
			// Token: 0x06000C2A RID: 3114 RVA: 0x0001EBD5 File Offset: 0x0001CDD5
			internal Builder()
			{
				this.fields = new SortedList<int, UnknownField>();
			}

			// Token: 0x06000C2B RID: 3115 RVA: 0x0001EBE8 File Offset: 0x0001CDE8
			internal Builder(IDictionary<int, UnknownField> dictionary)
			{
				this.fields = new SortedList<int, UnknownField>(dictionary);
			}

			// Token: 0x06000C2C RID: 3116 RVA: 0x0001EBFC File Offset: 0x0001CDFC
			private UnknownField.Builder GetFieldBuilder(int number)
			{
				if (this.lastField != null)
				{
					if (number == this.lastFieldNumber)
					{
						return this.lastField;
					}
					this.AddField(this.lastFieldNumber, this.lastField.Build());
				}
				if (number == 0)
				{
					return null;
				}
				this.lastField = UnknownField.CreateBuilder();
				UnknownField other;
				if (this.fields.TryGetValue(number, out other))
				{
					this.lastField.MergeFrom(other);
				}
				this.lastFieldNumber = number;
				return this.lastField;
			}

			// Token: 0x06000C2D RID: 3117 RVA: 0x0001EC74 File Offset: 0x0001CE74
			public UnknownFieldSet Build()
			{
				this.GetFieldBuilder(0);
				UnknownFieldSet result = (this.fields.Count == 0) ? UnknownFieldSet.DefaultInstance : new UnknownFieldSet(this.fields);
				this.fields = null;
				return result;
			}

			// Token: 0x06000C2E RID: 3118 RVA: 0x0001ECB4 File Offset: 0x0001CEB4
			public UnknownFieldSet.Builder AddField(int number, UnknownField field)
			{
				if (number == 0)
				{
					throw new ArgumentOutOfRangeException("number", "Zero is not a valid field number.");
				}
				if (this.lastField != null && this.lastFieldNumber == number)
				{
					this.lastField = null;
					this.lastFieldNumber = 0;
				}
				this.fields[number] = field;
				return this;
			}

			// Token: 0x06000C2F RID: 3119 RVA: 0x0001ED01 File Offset: 0x0001CF01
			public UnknownFieldSet.Builder Clear()
			{
				this.fields.Clear();
				this.lastFieldNumber = 0;
				this.lastField = null;
				return this;
			}

			// Token: 0x06000C30 RID: 3120 RVA: 0x0001ED20 File Offset: 0x0001CF20
			public UnknownFieldSet.Builder MergeFrom(ICodedInputStream input)
			{
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U)
					{
						if (!input.SkipField())
						{
							break;
						}
					}
					else if (!this.MergeFieldFrom(num, input))
					{
						break;
					}
				}
				return this;
			}

			// Token: 0x06000C31 RID: 3121 RVA: 0x0001ED54 File Offset: 0x0001CF54
			[CLSCompliant(false)]
			public bool MergeFieldFrom(uint tag, ICodedInputStream input)
			{
				if (tag == 0U)
				{
					input.SkipField();
					return true;
				}
				int tagFieldNumber = WireFormat.GetTagFieldNumber(tag);
				switch (WireFormat.GetTagWireType(tag))
				{
				case WireFormat.WireType.Varint:
				{
					ulong value = 0UL;
					if (input.ReadUInt64(ref value))
					{
						this.GetFieldBuilder(tagFieldNumber).AddVarint(value);
					}
					return true;
				}
				case WireFormat.WireType.Fixed64:
				{
					ulong value2 = 0UL;
					if (input.ReadFixed64(ref value2))
					{
						this.GetFieldBuilder(tagFieldNumber).AddFixed64(value2);
					}
					return true;
				}
				case WireFormat.WireType.LengthDelimited:
				{
					ByteString value3 = null;
					if (input.ReadBytes(ref value3))
					{
						this.GetFieldBuilder(tagFieldNumber).AddLengthDelimited(value3);
					}
					return true;
				}
				case WireFormat.WireType.StartGroup:
				{
					UnknownFieldSet.Builder builder = UnknownFieldSet.CreateBuilder();
					input.ReadUnknownGroup(tagFieldNumber, builder);
					this.GetFieldBuilder(tagFieldNumber).AddGroup(builder.Build());
					return true;
				}
				case WireFormat.WireType.EndGroup:
					return false;
				case WireFormat.WireType.Fixed32:
				{
					uint value4 = 0U;
					if (input.ReadFixed32(ref value4))
					{
						this.GetFieldBuilder(tagFieldNumber).AddFixed32(value4);
					}
					return true;
				}
				default:
					throw InvalidProtocolBufferException.InvalidWireType();
				}
			}

			// Token: 0x06000C32 RID: 3122 RVA: 0x0001EE44 File Offset: 0x0001D044
			public UnknownFieldSet.Builder MergeFrom(Stream input)
			{
				CodedInputStream codedInputStream = CodedInputStream.CreateInstance(input);
				this.MergeFrom(codedInputStream);
				codedInputStream.CheckLastTagWas(0U);
				return this;
			}

			// Token: 0x06000C33 RID: 3123 RVA: 0x0001EE68 File Offset: 0x0001D068
			public UnknownFieldSet.Builder MergeFrom(ByteString data)
			{
				CodedInputStream codedInputStream = data.CreateCodedInput();
				this.MergeFrom(codedInputStream);
				codedInputStream.CheckLastTagWas(0U);
				return this;
			}

			// Token: 0x06000C34 RID: 3124 RVA: 0x0001EE8C File Offset: 0x0001D08C
			public UnknownFieldSet.Builder MergeFrom(byte[] data)
			{
				CodedInputStream codedInputStream = CodedInputStream.CreateInstance(data);
				this.MergeFrom(codedInputStream);
				codedInputStream.CheckLastTagWas(0U);
				return this;
			}

			// Token: 0x06000C35 RID: 3125 RVA: 0x0001EEB0 File Offset: 0x0001D0B0
			[CLSCompliant(false)]
			public UnknownFieldSet.Builder MergeVarintField(int number, ulong value)
			{
				if (number == 0)
				{
					throw new ArgumentOutOfRangeException("number", "Zero is not a valid field number.");
				}
				this.GetFieldBuilder(number).AddVarint(value);
				return this;
			}

			// Token: 0x06000C36 RID: 3126 RVA: 0x0001EED4 File Offset: 0x0001D0D4
			public UnknownFieldSet.Builder MergeFrom(UnknownFieldSet other)
			{
				if (other != UnknownFieldSet.DefaultInstance)
				{
					foreach (KeyValuePair<int, UnknownField> keyValuePair in other.fields)
					{
						this.MergeField(keyValuePair.Key, keyValuePair.Value);
					}
				}
				return this;
			}

			// Token: 0x06000C37 RID: 3127 RVA: 0x0001EF38 File Offset: 0x0001D138
			public bool HasField(int number)
			{
				if (number == 0)
				{
					throw new ArgumentOutOfRangeException("number", "Zero is not a valid field number.");
				}
				return number == this.lastFieldNumber || this.fields.ContainsKey(number);
			}

			// Token: 0x06000C38 RID: 3128 RVA: 0x0001EF64 File Offset: 0x0001D164
			public UnknownFieldSet.Builder MergeField(int number, UnknownField field)
			{
				if (number == 0)
				{
					throw new ArgumentOutOfRangeException("number", "Zero is not a valid field number.");
				}
				if (this.HasField(number))
				{
					this.GetFieldBuilder(number).MergeFrom(field);
				}
				else
				{
					this.AddField(number, field);
				}
				return this;
			}

			// Token: 0x06000C39 RID: 3129 RVA: 0x0001EF9C File Offset: 0x0001D19C
			internal void MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry, IBuilder builder)
			{
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						FieldDescriptor fieldDescriptor = builder.DescriptorForType.FindFieldByName(text);
						if (fieldDescriptor != null)
						{
							num = WireFormat.MakeTag(fieldDescriptor);
						}
						else
						{
							ExtensionInfo extensionInfo = extensionRegistry.FindByName(builder.DescriptorForType, text);
							if (extensionInfo != null)
							{
								num = WireFormat.MakeTag(extensionInfo.Descriptor);
							}
						}
					}
					if (num == 0U)
					{
						if (!input.SkipField())
						{
							break;
						}
					}
					else if (!this.MergeFieldFrom(input, extensionRegistry, builder, num, text))
					{
						return;
					}
				}
			}

			// Token: 0x06000C3A RID: 3130 RVA: 0x0001F010 File Offset: 0x0001D210
			internal bool MergeFieldFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry, IBuilder builder, uint tag, string fieldName)
			{
				if (tag == 0U && fieldName != null)
				{
					FieldDescriptor fieldDescriptor = builder.DescriptorForType.FindFieldByName(fieldName);
					if (fieldDescriptor != null)
					{
						tag = WireFormat.MakeTag(fieldDescriptor);
					}
					else
					{
						ExtensionInfo extensionInfo = extensionRegistry.FindByName(builder.DescriptorForType, fieldName);
						if (extensionInfo != null)
						{
							tag = WireFormat.MakeTag(extensionInfo.Descriptor);
						}
					}
				}
				MessageDescriptor descriptorForType = builder.DescriptorForType;
				if (descriptorForType.Options.MessageSetWireFormat && tag == WireFormat.MessageSetTag.ItemStart)
				{
					this.MergeMessageSetExtensionFromCodedStream(input, extensionRegistry, builder);
					return true;
				}
				WireFormat.WireType tagWireType = WireFormat.GetTagWireType(tag);
				int tagFieldNumber = WireFormat.GetTagFieldNumber(tag);
				IMessageLite messageLite = null;
				FieldDescriptor fieldDescriptor2;
				if (descriptorForType.IsExtensionNumber(tagFieldNumber))
				{
					ExtensionInfo extensionInfo2 = extensionRegistry[descriptorForType, tagFieldNumber];
					if (extensionInfo2 == null)
					{
						fieldDescriptor2 = null;
					}
					else
					{
						fieldDescriptor2 = extensionInfo2.Descriptor;
						messageLite = extensionInfo2.DefaultInstance;
					}
				}
				else
				{
					fieldDescriptor2 = descriptorForType.FindFieldByNumber(tagFieldNumber);
				}
				if (fieldDescriptor2 == null)
				{
					return this.MergeFieldFrom(tag, input);
				}
				if (tagWireType != WireFormat.GetWireType(fieldDescriptor2))
				{
					WireFormat.WireType wireType = WireFormat.GetWireType(fieldDescriptor2.FieldType);
					if (tagWireType != wireType && (!fieldDescriptor2.IsRepeated || tagWireType != WireFormat.WireType.LengthDelimited || (wireType != WireFormat.WireType.Varint && wireType != WireFormat.WireType.Fixed32 && wireType != WireFormat.WireType.Fixed64)))
					{
						return this.MergeFieldFrom(tag, input);
					}
				}
				FieldType fieldType = fieldDescriptor2.FieldType;
				switch (fieldType)
				{
				case FieldType.Group:
				case FieldType.Message:
				{
					IBuilderLite builderLite = (messageLite != null) ? messageLite.WeakCreateBuilderForType() : builder.CreateBuilderForField(fieldDescriptor2);
					if (fieldDescriptor2.IsRepeated)
					{
						List<IMessageLite> list = new List<IMessageLite>();
						if (fieldDescriptor2.FieldType == FieldType.Group)
						{
							input.ReadGroupArray<IMessageLite>(tag, fieldName, list, builderLite.WeakDefaultInstanceForType, extensionRegistry);
						}
						else
						{
							input.ReadMessageArray<IMessageLite>(tag, fieldName, list, builderLite.WeakDefaultInstanceForType, extensionRegistry);
						}
						foreach (IMessageLite value in list)
						{
							builder.WeakAddRepeatedField(fieldDescriptor2, value);
						}
						return true;
					}
					builderLite.WeakMergeFrom((IMessageLite)builder[fieldDescriptor2]);
					if (fieldDescriptor2.FieldType == FieldType.Group)
					{
						input.ReadGroup(fieldDescriptor2.FieldNumber, builderLite, extensionRegistry);
					}
					else
					{
						input.ReadMessage(builderLite, extensionRegistry);
					}
					builder[fieldDescriptor2] = builderLite.WeakBuild();
					break;
				}
				default:
					if (fieldType == FieldType.Enum)
					{
						if (!fieldDescriptor2.IsRepeated)
						{
							IEnumLite value2 = null;
							object obj;
							if (input.ReadEnum(ref value2, out obj, fieldDescriptor2.EnumType))
							{
								builder[fieldDescriptor2] = value2;
								break;
							}
							if (obj is int)
							{
								this.MergeVarintField(tagFieldNumber, (ulong)((long)((int)obj)));
								break;
							}
							break;
						}
						else
						{
							List<IEnumLite> list2 = new List<IEnumLite>();
							ICollection<object> collection;
							input.ReadEnumArray(tag, fieldName, list2, out collection, fieldDescriptor2.EnumType);
							foreach (IEnumLite value3 in list2)
							{
								builder.WeakAddRepeatedField(fieldDescriptor2, value3);
							}
							if (collection == null)
							{
								break;
							}
							using (IEnumerator<object> enumerator3 = collection.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									object obj2 = enumerator3.Current;
									if (obj2 is int)
									{
										this.MergeVarintField(tagFieldNumber, (ulong)((long)((int)obj2)));
									}
								}
								break;
							}
						}
					}
					if (!fieldDescriptor2.IsRepeated)
					{
						object value4 = null;
						if (input.ReadPrimitiveField(fieldDescriptor2.FieldType, ref value4))
						{
							builder[fieldDescriptor2] = value4;
						}
					}
					else
					{
						List<object> list3 = new List<object>();
						input.ReadPrimitiveArray(fieldDescriptor2.FieldType, tag, fieldName, list3);
						foreach (object value5 in list3)
						{
							builder.WeakAddRepeatedField(fieldDescriptor2, value5);
						}
					}
					break;
				}
				return true;
			}

			// Token: 0x06000C3B RID: 3131 RVA: 0x0001F3D8 File Offset: 0x0001D5D8
			private void MergeMessageSetExtensionFromCodedStream(ICodedInputStream input, ExtensionRegistry extensionRegistry, IBuilder builder)
			{
				MessageDescriptor descriptorForType = builder.DescriptorForType;
				int num = 0;
				ByteString byteString = null;
				IBuilderLite builderLite = null;
				FieldDescriptor field = null;
				uint num2 = WireFormat.MessageSetTag.ItemStart;
				uint num3;
				string text;
				while (input.ReadTag(out num3, out text))
				{
					if (num3 == 0U && text != null)
					{
						if (text == "type_id")
						{
							num3 = WireFormat.MessageSetTag.TypeID;
						}
						else if (text == "message")
						{
							num3 = WireFormat.MessageSetTag.Message;
						}
					}
					if (num3 == 0U)
					{
						if (!input.SkipField())
						{
							break;
						}
					}
					else
					{
						num2 = num3;
						if (num3 == WireFormat.MessageSetTag.TypeID)
						{
							num = 0;
							if (input.ReadInt32(ref num) && num != 0)
							{
								ExtensionInfo extensionInfo = extensionRegistry[descriptorForType, num];
								if (extensionInfo != null)
								{
									field = extensionInfo.Descriptor;
									builderLite = extensionInfo.DefaultInstance.WeakCreateBuilderForType();
									IMessageLite messageLite = (IMessageLite)builder[field];
									if (messageLite != null)
									{
										builderLite.WeakMergeFrom(messageLite);
									}
									if (byteString != null)
									{
										builderLite.WeakMergeFrom(byteString.CreateCodedInput());
										byteString = null;
									}
								}
								else if (byteString != null)
								{
									this.MergeField(num, UnknownField.CreateBuilder().AddLengthDelimited(byteString).Build());
									byteString = null;
								}
							}
						}
						else if (num3 == WireFormat.MessageSetTag.Message)
						{
							if (builderLite != null)
							{
								input.ReadMessage(builderLite, extensionRegistry);
							}
							else if (input.ReadBytes(ref byteString) && num != 0)
							{
								this.MergeField(num, UnknownField.CreateBuilder().AddLengthDelimited(byteString).Build());
							}
						}
						else if (!input.SkipField())
						{
							break;
						}
					}
				}
				if (num2 != WireFormat.MessageSetTag.ItemEnd)
				{
					throw InvalidProtocolBufferException.InvalidEndTag();
				}
				if (builderLite != null)
				{
					builder[field] = builderLite.WeakBuild();
				}
			}

			// Token: 0x1700039A RID: 922
			// (get) Token: 0x06000C3C RID: 3132 RVA: 0x0001F555 File Offset: 0x0001D755
			bool IBuilderLite.IsInitialized
			{
				get
				{
					return this.fields != null;
				}
			}

			// Token: 0x06000C3D RID: 3133 RVA: 0x0001F563 File Offset: 0x0001D763
			IBuilderLite IBuilderLite.WeakClear()
			{
				return this.Clear();
			}

			// Token: 0x06000C3E RID: 3134 RVA: 0x0001F56B File Offset: 0x0001D76B
			IBuilderLite IBuilderLite.WeakMergeFrom(IMessageLite message)
			{
				return this.MergeFrom((UnknownFieldSet)message);
			}

			// Token: 0x06000C3F RID: 3135 RVA: 0x0001F579 File Offset: 0x0001D779
			IBuilderLite IBuilderLite.WeakMergeFrom(ByteString data)
			{
				return this.MergeFrom(data);
			}

			// Token: 0x06000C40 RID: 3136 RVA: 0x0001F582 File Offset: 0x0001D782
			IBuilderLite IBuilderLite.WeakMergeFrom(ByteString data, ExtensionRegistry registry)
			{
				return this.MergeFrom(data);
			}

			// Token: 0x06000C41 RID: 3137 RVA: 0x0001F58B File Offset: 0x0001D78B
			IBuilderLite IBuilderLite.WeakMergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input);
			}

			// Token: 0x06000C42 RID: 3138 RVA: 0x0001F594 File Offset: 0x0001D794
			IBuilderLite IBuilderLite.WeakMergeFrom(ICodedInputStream input, ExtensionRegistry registry)
			{
				return this.MergeFrom(input);
			}

			// Token: 0x06000C43 RID: 3139 RVA: 0x0001F59D File Offset: 0x0001D79D
			IMessageLite IBuilderLite.WeakBuild()
			{
				return this.Build();
			}

			// Token: 0x06000C44 RID: 3140 RVA: 0x0001F5A5 File Offset: 0x0001D7A5
			IMessageLite IBuilderLite.WeakBuildPartial()
			{
				return this.Build();
			}

			// Token: 0x06000C45 RID: 3141 RVA: 0x0001F5AD File Offset: 0x0001D7AD
			IBuilderLite IBuilderLite.WeakClone()
			{
				return this.Build().WeakToBuilder();
			}

			// Token: 0x1700039B RID: 923
			// (get) Token: 0x06000C46 RID: 3142 RVA: 0x0001F5BA File Offset: 0x0001D7BA
			IMessageLite IBuilderLite.WeakDefaultInstanceForType
			{
				get
				{
					return UnknownFieldSet.DefaultInstance;
				}
			}

			// Token: 0x040002D6 RID: 726
			private IDictionary<int, UnknownField> fields;

			// Token: 0x040002D7 RID: 727
			private int lastFieldNumber;

			// Token: 0x040002D8 RID: 728
			private UnknownField.Builder lastField;
		}
	}
}
