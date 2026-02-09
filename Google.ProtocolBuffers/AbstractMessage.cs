using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public abstract class AbstractMessage<TMessage, TBuilder> : AbstractMessageLite<TMessage, TBuilder>, IMessage<TMessage, TBuilder>, IMessage<TMessage>, IMessage, IMessageLite<TMessage, TBuilder>, IMessageLite<TMessage>, IMessageLite where TMessage : AbstractMessage<TMessage, TBuilder> where TBuilder : AbstractBuilder<TMessage, TBuilder>
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D7 RID: 215
		public abstract MessageDescriptor DescriptorForType { get; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000D8 RID: 216
		public abstract IDictionary<FieldDescriptor, object> AllFields { get; }

		// Token: 0x060000D9 RID: 217
		public abstract bool HasField(FieldDescriptor field);

		// Token: 0x1700002E RID: 46
		public abstract object this[FieldDescriptor field]
		{
			get;
		}

		// Token: 0x060000DB RID: 219
		public abstract int GetRepeatedFieldCount(FieldDescriptor field);

		// Token: 0x1700002F RID: 47
		public abstract object this[FieldDescriptor field, int index]
		{
			get;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000DD RID: 221
		public abstract UnknownFieldSet UnknownFields { get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000DE RID: 222 RVA: 0x0000297C File Offset: 0x00000B7C
		public override bool IsInitialized
		{
			get
			{
				foreach (FieldDescriptor fieldDescriptor in this.DescriptorForType.Fields)
				{
					if (fieldDescriptor.IsRequired && !this.HasField(fieldDescriptor))
					{
						return false;
					}
				}
				foreach (KeyValuePair<FieldDescriptor, object> keyValuePair in this.AllFields)
				{
					FieldDescriptor key = keyValuePair.Key;
					if (key.MappedType == MappedType.Message)
					{
						if (key.IsRepeated)
						{
							using (IEnumerator enumerator3 = ((IEnumerable)keyValuePair.Value).GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									object obj = enumerator3.Current;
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

		// Token: 0x060000DF RID: 223 RVA: 0x00002AB8 File Offset: 0x00000CB8
		public sealed override string ToString()
		{
			return TextFormat.PrintToString(this);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00002AC0 File Offset: 0x00000CC0
		public sealed override void PrintTo(TextWriter writer)
		{
			TextFormat.Print(this, writer);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00002ACC File Offset: 0x00000CCC
		public override void WriteTo(ICodedOutputStream output)
		{
			foreach (KeyValuePair<FieldDescriptor, object> keyValuePair in this.AllFields)
			{
				FieldDescriptor key = keyValuePair.Key;
				if (key.IsRepeated)
				{
					IEnumerable list = (IEnumerable)keyValuePair.Value;
					if (key.IsPacked)
					{
						output.WritePackedArray(key.FieldType, key.FieldNumber, key.Name, list);
					}
					else
					{
						output.WriteArray(key.FieldType, key.FieldNumber, key.Name, list);
					}
				}
				else
				{
					output.WriteField(key.FieldType, key.FieldNumber, key.Name, keyValuePair.Value);
				}
			}
			UnknownFieldSet unknownFields = this.UnknownFields;
			if (this.DescriptorForType.Options.MessageSetWireFormat)
			{
				unknownFields.WriteAsMessageSetTo(output);
				return;
			}
			unknownFields.WriteTo(output);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00002BC0 File Offset: 0x00000DC0
		public override int SerializedSize
		{
			get
			{
				if (this.memoizedSize != null)
				{
					return this.memoizedSize.Value;
				}
				int num = 0;
				foreach (KeyValuePair<FieldDescriptor, object> keyValuePair in this.AllFields)
				{
					FieldDescriptor key = keyValuePair.Key;
					if (key.IsRepeated)
					{
						IEnumerable enumerable = (IEnumerable)keyValuePair.Value;
						if (key.IsPacked)
						{
							int num2 = 0;
							foreach (object value in enumerable)
							{
								num2 += CodedOutputStream.ComputeFieldSizeNoTag(key.FieldType, value);
							}
							num += num2;
							num += CodedOutputStream.ComputeTagSize(key.FieldNumber);
							num += CodedOutputStream.ComputeRawVarint32Size((uint)num2);
							continue;
						}
						using (IEnumerator enumerator3 = enumerable.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								object value2 = enumerator3.Current;
								num += CodedOutputStream.ComputeFieldSize(key.FieldType, key.FieldNumber, value2);
							}
							continue;
						}
					}
					num += CodedOutputStream.ComputeFieldSize(key.FieldType, key.FieldNumber, keyValuePair.Value);
				}
				UnknownFieldSet unknownFields = this.UnknownFields;
				if (this.DescriptorForType.Options.MessageSetWireFormat)
				{
					num += unknownFields.SerializedSizeAsMessageSet;
				}
				else
				{
					num += unknownFields.SerializedSize;
				}
				this.memoizedSize = new int?(num);
				return num;
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00002D98 File Offset: 0x00000F98
		public override bool Equals(object other)
		{
			if (other == this)
			{
				return true;
			}
			IMessage message = other as IMessage;
			return message != null && message.DescriptorForType == this.DescriptorForType && Dictionaries.Equals<FieldDescriptor, object>(this.AllFields, message.AllFields) && this.UnknownFields.Equals(message.UnknownFields);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00002DEC File Offset: 0x00000FEC
		public override int GetHashCode()
		{
			int num = 41;
			num = 19 * num + this.DescriptorForType.GetHashCode();
			num = 53 * num + Dictionaries.GetHashCode<FieldDescriptor, object>(this.AllFields);
			return 29 * num + this.UnknownFields.GetHashCode();
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00002E30 File Offset: 0x00001030
		IBuilder IMessage.WeakCreateBuilderForType()
		{
			return this.CreateBuilderForType();
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00002E3D File Offset: 0x0000103D
		IBuilder IMessage.WeakToBuilder()
		{
			return this.ToBuilder();
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00002E4A File Offset: 0x0000104A
		IMessage IMessage.WeakDefaultInstanceForType
		{
			get
			{
				return this.DefaultInstanceForType;
			}
		}

		// Token: 0x04000008 RID: 8
		private int? memoizedSize = null;
	}
}
