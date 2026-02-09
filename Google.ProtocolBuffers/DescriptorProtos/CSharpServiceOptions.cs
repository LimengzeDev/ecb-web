using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x0200003D RID: 61
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	public sealed class CSharpServiceOptions : GeneratedMessage<CSharpServiceOptions, CSharpServiceOptions.Builder>
	{
		// Token: 0x06000416 RID: 1046 RVA: 0x0000A94F File Offset: 0x00008B4F
		private CSharpServiceOptions()
		{
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000A969 File Offset: 0x00008B69
		public static CSharpServiceOptions DefaultInstance
		{
			get
			{
				return CSharpServiceOptions.defaultInstance;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0000A970 File Offset: 0x00008B70
		public override CSharpServiceOptions DefaultInstanceForType
		{
			get
			{
				return CSharpServiceOptions.DefaultInstance;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0000A977 File Offset: 0x00008B77
		protected override CSharpServiceOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000A97A File Offset: 0x00008B7A
		public static MessageDescriptor Descriptor
		{
			get
			{
				return CSharpOptions.internal__static_google_protobuf_CSharpServiceOptions__Descriptor;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000A981 File Offset: 0x00008B81
		protected override FieldAccessorTable<CSharpServiceOptions, CSharpServiceOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return CSharpOptions.internal__static_google_protobuf_CSharpServiceOptions__FieldAccessorTable;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0000A988 File Offset: 0x00008B88
		public bool HasInterfaceId
		{
			get
			{
				return this.hasInterfaceId;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000A990 File Offset: 0x00008B90
		public string InterfaceId
		{
			get
			{
				return this.interfaceId_;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0000A998 File Offset: 0x00008B98
		public override bool IsInitialized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000A99C File Offset: 0x00008B9C
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] cSharpServiceOptionsFieldNames = CSharpServiceOptions._cSharpServiceOptionsFieldNames;
			if (this.hasInterfaceId)
			{
				output.WriteString(1, cSharpServiceOptionsFieldNames[0], this.InterfaceId);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000A9DC File Offset: 0x00008BDC
		public override int SerializedSize
		{
			get
			{
				int num = this.memoizedSerializedSize;
				if (num != -1)
				{
					return num;
				}
				num = 0;
				if (this.hasInterfaceId)
				{
					num += CodedOutputStream.ComputeStringSize(1, this.InterfaceId);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000AA25 File Offset: 0x00008C25
		public static CSharpServiceOptions ParseFrom(ByteString data)
		{
			return CSharpServiceOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000AA37 File Offset: 0x00008C37
		public static CSharpServiceOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return CSharpServiceOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000AA4A File Offset: 0x00008C4A
		public static CSharpServiceOptions ParseFrom(byte[] data)
		{
			return CSharpServiceOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000AA5C File Offset: 0x00008C5C
		public static CSharpServiceOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return CSharpServiceOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000AA6F File Offset: 0x00008C6F
		public static CSharpServiceOptions ParseFrom(Stream input)
		{
			return CSharpServiceOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000AA81 File Offset: 0x00008C81
		public static CSharpServiceOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpServiceOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000AA94 File Offset: 0x00008C94
		public static CSharpServiceOptions ParseDelimitedFrom(Stream input)
		{
			return CSharpServiceOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000AAA6 File Offset: 0x00008CA6
		public static CSharpServiceOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpServiceOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000AAB9 File Offset: 0x00008CB9
		public static CSharpServiceOptions ParseFrom(ICodedInputStream input)
		{
			return CSharpServiceOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000AACB File Offset: 0x00008CCB
		public static CSharpServiceOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpServiceOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000AADE File Offset: 0x00008CDE
		private CSharpServiceOptions MakeReadOnly()
		{
			return this;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000AAE1 File Offset: 0x00008CE1
		public static CSharpServiceOptions.Builder CreateBuilder()
		{
			return new CSharpServiceOptions.Builder();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000AAE8 File Offset: 0x00008CE8
		public override CSharpServiceOptions.Builder ToBuilder()
		{
			return CSharpServiceOptions.CreateBuilder(this);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000AAF0 File Offset: 0x00008CF0
		public override CSharpServiceOptions.Builder CreateBuilderForType()
		{
			return new CSharpServiceOptions.Builder();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000AAF7 File Offset: 0x00008CF7
		public static CSharpServiceOptions.Builder CreateBuilder(CSharpServiceOptions prototype)
		{
			return new CSharpServiceOptions.Builder(prototype);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000AB00 File Offset: 0x00008D00
		static CSharpServiceOptions()
		{
			object.ReferenceEquals(CSharpOptions.Descriptor, null);
		}

		// Token: 0x0400008E RID: 142
		public const int InterfaceIdFieldNumber = 1;

		// Token: 0x0400008F RID: 143
		private static readonly CSharpServiceOptions defaultInstance = new CSharpServiceOptions().MakeReadOnly();

		// Token: 0x04000090 RID: 144
		private static readonly string[] _cSharpServiceOptionsFieldNames = new string[]
		{
			"interface_id"
		};

		// Token: 0x04000091 RID: 145
		private static readonly uint[] _cSharpServiceOptionsFieldTags = new uint[]
		{
			10U
		};

		// Token: 0x04000092 RID: 146
		private bool hasInterfaceId;

		// Token: 0x04000093 RID: 147
		private string interfaceId_ = "";

		// Token: 0x04000094 RID: 148
		private int memoizedSerializedSize = -1;

		// Token: 0x0200003E RID: 62
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public sealed class Builder : GeneratedBuilder<CSharpServiceOptions, CSharpServiceOptions.Builder>
		{
			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000AB4F File Offset: 0x00008D4F
			protected override CSharpServiceOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000432 RID: 1074 RVA: 0x0000AB52 File Offset: 0x00008D52
			public Builder()
			{
				this.result = CSharpServiceOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000433 RID: 1075 RVA: 0x0000AB6C File Offset: 0x00008D6C
			internal Builder(CSharpServiceOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x0000AB84 File Offset: 0x00008D84
			private CSharpServiceOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					CSharpServiceOptions other = this.result;
					this.result = new CSharpServiceOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000435 RID: 1077 RVA: 0x0000ABC0 File Offset: 0x00008DC0
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x06000436 RID: 1078 RVA: 0x0000ABCD File Offset: 0x00008DCD
			protected override CSharpServiceOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000437 RID: 1079 RVA: 0x0000ABD5 File Offset: 0x00008DD5
			public override CSharpServiceOptions.Builder Clear()
			{
				this.result = CSharpServiceOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x06000438 RID: 1080 RVA: 0x0000ABEA File Offset: 0x00008DEA
			public override CSharpServiceOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new CSharpServiceOptions.Builder(this.result);
				}
				return new CSharpServiceOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x06000439 RID: 1081 RVA: 0x0000AC10 File Offset: 0x00008E10
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return CSharpServiceOptions.Descriptor;
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x0600043A RID: 1082 RVA: 0x0000AC17 File Offset: 0x00008E17
			public override CSharpServiceOptions DefaultInstanceForType
			{
				get
				{
					return CSharpServiceOptions.DefaultInstance;
				}
			}

			// Token: 0x0600043B RID: 1083 RVA: 0x0000AC1E File Offset: 0x00008E1E
			public override CSharpServiceOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x0600043C RID: 1084 RVA: 0x0000AC41 File Offset: 0x00008E41
			public override CSharpServiceOptions.Builder MergeFrom(IMessage other)
			{
				if (other is CSharpServiceOptions)
				{
					return this.MergeFrom((CSharpServiceOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x0600043D RID: 1085 RVA: 0x0000AC61 File Offset: 0x00008E61
			public override CSharpServiceOptions.Builder MergeFrom(CSharpServiceOptions other)
			{
				if (other == CSharpServiceOptions.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasInterfaceId)
				{
					this.InterfaceId = other.InterfaceId;
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x0600043E RID: 1086 RVA: 0x0000AC96 File Offset: 0x00008E96
			public override CSharpServiceOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x0600043F RID: 1087 RVA: 0x0000ACA4 File Offset: 0x00008EA4
			public override CSharpServiceOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(CSharpServiceOptions._cSharpServiceOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = CSharpServiceOptions._cSharpServiceOptionsFieldTags[num2];
					}
					uint num3 = num;
					if (num3 == 0U)
					{
						throw InvalidProtocolBufferException.InvalidTag();
					}
					if (num3 != 10U)
					{
						if (WireFormat.IsEndGroupTag(num))
						{
							if (builder != null)
							{
								this.UnknownFields = builder.Build();
							}
							return this;
						}
						if (builder == null)
						{
							builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
						}
						this.ParseUnknownField(input, builder, extensionRegistry, num, text);
					}
					else
					{
						this.result.hasInterfaceId = input.ReadString(ref this.result.interfaceId_);
					}
				}
				if (builder != null)
				{
					this.UnknownFields = builder.Build();
				}
				return this;
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x06000440 RID: 1088 RVA: 0x0000AD88 File Offset: 0x00008F88
			public bool HasInterfaceId
			{
				get
				{
					return this.result.hasInterfaceId;
				}
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x06000441 RID: 1089 RVA: 0x0000AD95 File Offset: 0x00008F95
			// (set) Token: 0x06000442 RID: 1090 RVA: 0x0000ADA2 File Offset: 0x00008FA2
			public string InterfaceId
			{
				get
				{
					return this.result.InterfaceId;
				}
				set
				{
					this.SetInterfaceId(value);
				}
			}

			// Token: 0x06000443 RID: 1091 RVA: 0x0000ADAC File Offset: 0x00008FAC
			public CSharpServiceOptions.Builder SetInterfaceId(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasInterfaceId = true;
				this.result.interfaceId_ = value;
				return this;
			}

			// Token: 0x06000444 RID: 1092 RVA: 0x0000ADD9 File Offset: 0x00008FD9
			public CSharpServiceOptions.Builder ClearInterfaceId()
			{
				this.PrepareBuilder();
				this.result.hasInterfaceId = false;
				this.result.interfaceId_ = "";
				return this;
			}

			// Token: 0x04000095 RID: 149
			private bool resultIsReadOnly;

			// Token: 0x04000096 RID: 150
			private CSharpServiceOptions result;
		}
	}
}
