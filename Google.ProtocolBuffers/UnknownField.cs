using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Google.ProtocolBuffers.Collections;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000B5 RID: 181
	public sealed class UnknownField
	{
		// Token: 0x06000BF2 RID: 3058 RVA: 0x0001E1D3 File Offset: 0x0001C3D3
		private UnknownField(ReadOnlyCollection<ulong> varintList, ReadOnlyCollection<uint> fixed32List, ReadOnlyCollection<ulong> fixed64List, ReadOnlyCollection<ByteString> lengthDelimitedList, ReadOnlyCollection<UnknownFieldSet> groupList)
		{
			this.varintList = varintList;
			this.fixed32List = fixed32List;
			this.fixed64List = fixed64List;
			this.lengthDelimitedList = lengthDelimitedList;
			this.groupList = groupList;
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0001E200 File Offset: 0x0001C400
		public static UnknownField DefaultInstance
		{
			get
			{
				return UnknownField.defaultInstance;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x0001E207 File Offset: 0x0001C407
		public IList<ulong> VarintList
		{
			get
			{
				return this.varintList;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x0001E20F File Offset: 0x0001C40F
		public IList<uint> Fixed32List
		{
			get
			{
				return this.fixed32List;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0001E217 File Offset: 0x0001C417
		public IList<ulong> Fixed64List
		{
			get
			{
				return this.fixed64List;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0001E21F File Offset: 0x0001C41F
		public IList<ByteString> LengthDelimitedList
		{
			get
			{
				return this.lengthDelimitedList;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x0001E227 File Offset: 0x0001C427
		public IList<UnknownFieldSet> GroupList
		{
			get
			{
				return this.groupList;
			}
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0001E230 File Offset: 0x0001C430
		public override bool Equals(object other)
		{
			if (object.ReferenceEquals(this, other))
			{
				return true;
			}
			UnknownField unknownField = other as UnknownField;
			return unknownField != null && Lists.Equals<ulong>(this.varintList, unknownField.varintList) && Lists.Equals<uint>(this.fixed32List, unknownField.fixed32List) && Lists.Equals<ulong>(this.fixed64List, unknownField.fixed64List) && Lists.Equals<ByteString>(this.lengthDelimitedList, unknownField.lengthDelimitedList) && Lists.Equals<UnknownFieldSet>(this.groupList, unknownField.groupList);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0001E2B4 File Offset: 0x0001C4B4
		public override int GetHashCode()
		{
			int num = 43;
			num = num * 47 + Lists.GetHashCode<ulong>(this.varintList);
			num = num * 47 + Lists.GetHashCode<uint>(this.fixed32List);
			num = num * 47 + Lists.GetHashCode<ulong>(this.fixed64List);
			num = num * 47 + Lists.GetHashCode<ByteString>(this.lengthDelimitedList);
			return num * 47 + Lists.GetHashCode<UnknownFieldSet>(this.groupList);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0001E31A File Offset: 0x0001C51A
		public static UnknownField.Builder CreateBuilder()
		{
			return new UnknownField.Builder();
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0001E321 File Offset: 0x0001C521
		public static UnknownField.Builder CreateBuilder(UnknownField copyFrom)
		{
			return new UnknownField.Builder().MergeFrom(copyFrom);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0001E330 File Offset: 0x0001C530
		public void WriteTo(int fieldNumber, ICodedOutputStream output)
		{
			foreach (ulong value in this.varintList)
			{
				output.WriteUnknownField(fieldNumber, WireFormat.WireType.Varint, value);
			}
			foreach (uint num in this.fixed32List)
			{
				output.WriteUnknownField(fieldNumber, WireFormat.WireType.Fixed32, (ulong)num);
			}
			foreach (ulong value2 in this.fixed64List)
			{
				output.WriteUnknownField(fieldNumber, WireFormat.WireType.Fixed64, value2);
			}
			foreach (ByteString value3 in this.lengthDelimitedList)
			{
				output.WriteUnknownBytes(fieldNumber, value3);
			}
			foreach (UnknownFieldSet value4 in this.groupList)
			{
				output.WriteUnknownGroup(fieldNumber, value4);
			}
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0001E494 File Offset: 0x0001C694
		public int GetSerializedSize(int fieldNumber)
		{
			int num = 0;
			foreach (ulong value in this.varintList)
			{
				num += CodedOutputStream.ComputeUInt64Size(fieldNumber, value);
			}
			foreach (uint value2 in this.fixed32List)
			{
				num += CodedOutputStream.ComputeFixed32Size(fieldNumber, value2);
			}
			foreach (ulong value3 in this.fixed64List)
			{
				num += CodedOutputStream.ComputeFixed64Size(fieldNumber, value3);
			}
			foreach (ByteString value4 in this.lengthDelimitedList)
			{
				num += CodedOutputStream.ComputeBytesSize(fieldNumber, value4);
			}
			foreach (UnknownFieldSet value5 in this.groupList)
			{
				num += CodedOutputStream.ComputeUnknownGroupSize(fieldNumber, value5);
			}
			return num;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0001E600 File Offset: 0x0001C800
		public void WriteAsMessageSetExtensionTo(int fieldNumber, ICodedOutputStream output)
		{
			foreach (ByteString value in this.lengthDelimitedList)
			{
				output.WriteMessageSetExtension(fieldNumber, "unknown_field", value);
			}
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0001E654 File Offset: 0x0001C854
		public int GetSerializedSizeAsMessageSetExtension(int fieldNumber)
		{
			int num = 0;
			foreach (ByteString value in this.lengthDelimitedList)
			{
				num += CodedOutputStream.ComputeRawMessageSetExtensionSize(fieldNumber, value);
			}
			return num;
		}

		// Token: 0x040002C8 RID: 712
		public const string UnknownFieldName = "unknown_field";

		// Token: 0x040002C9 RID: 713
		private static readonly UnknownField defaultInstance = UnknownField.CreateBuilder().Build();

		// Token: 0x040002CA RID: 714
		private readonly ReadOnlyCollection<ulong> varintList;

		// Token: 0x040002CB RID: 715
		private readonly ReadOnlyCollection<uint> fixed32List;

		// Token: 0x040002CC RID: 716
		private readonly ReadOnlyCollection<ulong> fixed64List;

		// Token: 0x040002CD RID: 717
		private readonly ReadOnlyCollection<ByteString> lengthDelimitedList;

		// Token: 0x040002CE RID: 718
		private readonly ReadOnlyCollection<UnknownFieldSet> groupList;

		// Token: 0x020000B6 RID: 182
		public sealed class Builder
		{
			// Token: 0x06000C02 RID: 3074 RVA: 0x0001E6B9 File Offset: 0x0001C8B9
			public UnknownField Build()
			{
				return new UnknownField(UnknownField.Builder.MakeReadOnly<ulong>(ref this.varintList), UnknownField.Builder.MakeReadOnly<uint>(ref this.fixed32List), UnknownField.Builder.MakeReadOnly<ulong>(ref this.fixed64List), UnknownField.Builder.MakeReadOnly<ByteString>(ref this.lengthDelimitedList), UnknownField.Builder.MakeReadOnly<UnknownFieldSet>(ref this.groupList));
			}

			// Token: 0x06000C03 RID: 3075 RVA: 0x0001E6F8 File Offset: 0x0001C8F8
			public UnknownField.Builder MergeFrom(UnknownField other)
			{
				this.varintList = UnknownField.Builder.AddAll<ulong>(this.varintList, other.VarintList);
				this.fixed32List = UnknownField.Builder.AddAll<uint>(this.fixed32List, other.Fixed32List);
				this.fixed64List = UnknownField.Builder.AddAll<ulong>(this.fixed64List, other.Fixed64List);
				this.lengthDelimitedList = UnknownField.Builder.AddAll<ByteString>(this.lengthDelimitedList, other.LengthDelimitedList);
				this.groupList = UnknownField.Builder.AddAll<UnknownFieldSet>(this.groupList, other.GroupList);
				return this;
			}

			// Token: 0x06000C04 RID: 3076 RVA: 0x0001E779 File Offset: 0x0001C979
			private static List<T> AddAll<T>(List<T> current, IList<T> extras)
			{
				if (extras.Count == 0)
				{
					return current;
				}
				if (current == null)
				{
					current = new List<T>(extras);
				}
				else
				{
					current.AddRange(extras);
				}
				return current;
			}

			// Token: 0x06000C05 RID: 3077 RVA: 0x0001E79A File Offset: 0x0001C99A
			public UnknownField.Builder Clear()
			{
				this.varintList = null;
				this.fixed32List = null;
				this.fixed64List = null;
				this.lengthDelimitedList = null;
				this.groupList = null;
				return this;
			}

			// Token: 0x06000C06 RID: 3078 RVA: 0x0001E7C0 File Offset: 0x0001C9C0
			[CLSCompliant(false)]
			public UnknownField.Builder AddVarint(ulong value)
			{
				this.varintList = UnknownField.Builder.Add<ulong>(this.varintList, value);
				return this;
			}

			// Token: 0x06000C07 RID: 3079 RVA: 0x0001E7D5 File Offset: 0x0001C9D5
			[CLSCompliant(false)]
			public UnknownField.Builder AddFixed32(uint value)
			{
				this.fixed32List = UnknownField.Builder.Add<uint>(this.fixed32List, value);
				return this;
			}

			// Token: 0x06000C08 RID: 3080 RVA: 0x0001E7EA File Offset: 0x0001C9EA
			[CLSCompliant(false)]
			public UnknownField.Builder AddFixed64(ulong value)
			{
				this.fixed64List = UnknownField.Builder.Add<ulong>(this.fixed64List, value);
				return this;
			}

			// Token: 0x06000C09 RID: 3081 RVA: 0x0001E7FF File Offset: 0x0001C9FF
			public UnknownField.Builder AddLengthDelimited(ByteString value)
			{
				this.lengthDelimitedList = UnknownField.Builder.Add<ByteString>(this.lengthDelimitedList, value);
				return this;
			}

			// Token: 0x06000C0A RID: 3082 RVA: 0x0001E814 File Offset: 0x0001CA14
			public UnknownField.Builder AddGroup(UnknownFieldSet value)
			{
				this.groupList = UnknownField.Builder.Add<UnknownFieldSet>(this.groupList, value);
				return this;
			}

			// Token: 0x06000C0B RID: 3083 RVA: 0x0001E829 File Offset: 0x0001CA29
			private static List<T> Add<T>(List<T> list, T value)
			{
				if (list == null)
				{
					list = new List<T>();
				}
				list.Add(value);
				return list;
			}

			// Token: 0x06000C0C RID: 3084 RVA: 0x0001E840 File Offset: 0x0001CA40
			private static ReadOnlyCollection<T> MakeReadOnly<T>(ref List<T> list)
			{
				ReadOnlyCollection<T> result = (list == null) ? Lists<T>.Empty : new ReadOnlyCollection<T>(list);
				list = null;
				return result;
			}

			// Token: 0x040002CF RID: 719
			private List<ulong> varintList;

			// Token: 0x040002D0 RID: 720
			private List<uint> fixed32List;

			// Token: 0x040002D1 RID: 721
			private List<ulong> fixed64List;

			// Token: 0x040002D2 RID: 722
			private List<ByteString> lengthDelimitedList;

			// Token: 0x040002D3 RID: 723
			private List<UnknownFieldSet> groupList;
		}
	}
}
