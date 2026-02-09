using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000B4 RID: 180
	public sealed class UninitializedMessageException : Exception
	{
		// Token: 0x06000BE9 RID: 3049 RVA: 0x0001DEDF File Offset: 0x0001C0DF
		private UninitializedMessageException(IList<string> missingFields) : base(UninitializedMessageException.BuildDescription(missingFields))
		{
			this.missingFields = new List<string>(missingFields);
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x0001DEF9 File Offset: 0x0001C0F9
		public IList<string> MissingFields
		{
			get
			{
				return this.missingFields;
			}
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0001DF01 File Offset: 0x0001C101
		public InvalidProtocolBufferException AsInvalidProtocolBufferException()
		{
			return new InvalidProtocolBufferException(this.Message);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0001DF10 File Offset: 0x0001C110
		private static string BuildDescription(IEnumerable<string> missingFields)
		{
			StringBuilder stringBuilder = new StringBuilder("Message missing required fields: ");
			bool flag = true;
			foreach (string value in missingFields)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0001DF80 File Offset: 0x0001C180
		public UninitializedMessageException(IMessageLite message) : base(string.Format("Message {0} is missing required fields", message.GetType()))
		{
			this.missingFields = new List<string>();
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0001DFA3 File Offset: 0x0001C1A3
		public UninitializedMessageException(IMessage message) : this(UninitializedMessageException.FindMissingFields(message))
		{
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0001DFB4 File Offset: 0x0001C1B4
		private static IList<string> FindMissingFields(IMessage message)
		{
			List<string> list = new List<string>();
			UninitializedMessageException.FindMissingFields(message, "", list);
			return list;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0001DFD4 File Offset: 0x0001C1D4
		private static void FindMissingFields(IMessage message, string prefix, List<string> results)
		{
			foreach (FieldDescriptor fieldDescriptor in message.DescriptorForType.Fields)
			{
				if (fieldDescriptor.IsRequired && !message.HasField(fieldDescriptor))
				{
					results.Add(prefix + fieldDescriptor.Name);
				}
			}
			foreach (KeyValuePair<FieldDescriptor, object> keyValuePair in message.AllFields)
			{
				FieldDescriptor key = keyValuePair.Key;
				object value = keyValuePair.Value;
				if (key.MappedType == MappedType.Message)
				{
					if (key.IsRepeated)
					{
						int num = 0;
						using (IEnumerator enumerator3 = ((IEnumerable)value).GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								object obj = enumerator3.Current;
								if (obj is IMessage)
								{
									UninitializedMessageException.FindMissingFields((IMessage)obj, UninitializedMessageException.SubMessagePrefix(prefix, key, num++), results);
								}
								else
								{
									results.Add(prefix + key.Name);
								}
							}
							continue;
						}
					}
					if (message.HasField(key))
					{
						if (value is IMessage)
						{
							UninitializedMessageException.FindMissingFields((IMessage)value, UninitializedMessageException.SubMessagePrefix(prefix, key, -1), results);
						}
						else
						{
							results.Add(prefix + key.Name);
						}
					}
				}
			}
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0001E164 File Offset: 0x0001C364
		private static string SubMessagePrefix(string prefix, FieldDescriptor field, int index)
		{
			StringBuilder stringBuilder = new StringBuilder(prefix);
			if (field.IsExtension)
			{
				stringBuilder.Append('(').Append(field.FullName).Append(')');
			}
			else
			{
				stringBuilder.Append(field.Name);
			}
			if (index != -1)
			{
				stringBuilder.Append('[').Append(index).Append(']');
			}
			stringBuilder.Append('.');
			return stringBuilder.ToString();
		}

		// Token: 0x040002C7 RID: 711
		private readonly IList<string> missingFields;
	}
}
