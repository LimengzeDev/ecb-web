using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x0200003F RID: 63
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	public sealed class CSharpMethodOptions : GeneratedMessage<CSharpMethodOptions, CSharpMethodOptions.Builder>
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x0000ADFF File Offset: 0x00008FFF
		private CSharpMethodOptions()
		{
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0000AE0E File Offset: 0x0000900E
		public static CSharpMethodOptions DefaultInstance
		{
			get
			{
				return CSharpMethodOptions.defaultInstance;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0000AE15 File Offset: 0x00009015
		public override CSharpMethodOptions DefaultInstanceForType
		{
			get
			{
				return CSharpMethodOptions.DefaultInstance;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0000AE1C File Offset: 0x0000901C
		protected override CSharpMethodOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0000AE1F File Offset: 0x0000901F
		public static MessageDescriptor Descriptor
		{
			get
			{
				return CSharpOptions.internal__static_google_protobuf_CSharpMethodOptions__Descriptor;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0000AE26 File Offset: 0x00009026
		protected override FieldAccessorTable<CSharpMethodOptions, CSharpMethodOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return CSharpOptions.internal__static_google_protobuf_CSharpMethodOptions__FieldAccessorTable;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0000AE2D File Offset: 0x0000902D
		public bool HasDispatchId
		{
			get
			{
				return this.hasDispatchId;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0000AE35 File Offset: 0x00009035
		public int DispatchId
		{
			get
			{
				return this.dispatchId_;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000AE3D File Offset: 0x0000903D
		public override bool IsInitialized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0000AE40 File Offset: 0x00009040
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] cSharpMethodOptionsFieldNames = CSharpMethodOptions._cSharpMethodOptionsFieldNames;
			if (this.hasDispatchId)
			{
				output.WriteInt32(1, cSharpMethodOptionsFieldNames[0], this.DispatchId);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0000AE80 File Offset: 0x00009080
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
				if (this.hasDispatchId)
				{
					num += CodedOutputStream.ComputeInt32Size(1, this.DispatchId);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0000AEC9 File Offset: 0x000090C9
		public static CSharpMethodOptions ParseFrom(ByteString data)
		{
			return CSharpMethodOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0000AEDB File Offset: 0x000090DB
		public static CSharpMethodOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return CSharpMethodOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0000AEEE File Offset: 0x000090EE
		public static CSharpMethodOptions ParseFrom(byte[] data)
		{
			return CSharpMethodOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0000AF00 File Offset: 0x00009100
		public static CSharpMethodOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return CSharpMethodOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0000AF13 File Offset: 0x00009113
		public static CSharpMethodOptions ParseFrom(Stream input)
		{
			return CSharpMethodOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0000AF25 File Offset: 0x00009125
		public static CSharpMethodOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpMethodOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0000AF38 File Offset: 0x00009138
		public static CSharpMethodOptions ParseDelimitedFrom(Stream input)
		{
			return CSharpMethodOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0000AF4A File Offset: 0x0000914A
		public static CSharpMethodOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpMethodOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000AF5D File Offset: 0x0000915D
		public static CSharpMethodOptions ParseFrom(ICodedInputStream input)
		{
			return CSharpMethodOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000AF6F File Offset: 0x0000916F
		public static CSharpMethodOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpMethodOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0000AF82 File Offset: 0x00009182
		private CSharpMethodOptions MakeReadOnly()
		{
			return this;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000AF85 File Offset: 0x00009185
		public static CSharpMethodOptions.Builder CreateBuilder()
		{
			return new CSharpMethodOptions.Builder();
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0000AF8C File Offset: 0x0000918C
		public override CSharpMethodOptions.Builder ToBuilder()
		{
			return CSharpMethodOptions.CreateBuilder(this);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0000AF94 File Offset: 0x00009194
		public override CSharpMethodOptions.Builder CreateBuilderForType()
		{
			return new CSharpMethodOptions.Builder();
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0000AF9B File Offset: 0x0000919B
		public static CSharpMethodOptions.Builder CreateBuilder(CSharpMethodOptions prototype)
		{
			return new CSharpMethodOptions.Builder(prototype);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0000AFA4 File Offset: 0x000091A4
		static CSharpMethodOptions()
		{
			object.ReferenceEquals(CSharpOptions.Descriptor, null);
		}

		// Token: 0x04000097 RID: 151
		public const int DispatchIdFieldNumber = 1;

		// Token: 0x04000098 RID: 152
		private static readonly CSharpMethodOptions defaultInstance = new CSharpMethodOptions().MakeReadOnly();

		// Token: 0x04000099 RID: 153
		private static readonly string[] _cSharpMethodOptionsFieldNames = new string[]
		{
			"dispatch_id"
		};

		// Token: 0x0400009A RID: 154
		private static readonly uint[] _cSharpMethodOptionsFieldTags = new uint[]
		{
			8U
		};

		// Token: 0x0400009B RID: 155
		private bool hasDispatchId;

		// Token: 0x0400009C RID: 156
		private int dispatchId_;

		// Token: 0x0400009D RID: 157
		private int memoizedSerializedSize = -1;

		// Token: 0x02000040 RID: 64
		[DebuggerNonUserCode]
		[CompilerGenerated]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		public sealed class Builder : GeneratedBuilder<CSharpMethodOptions, CSharpMethodOptions.Builder>
		{
			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x06000460 RID: 1120 RVA: 0x0000AFF2 File Offset: 0x000091F2
			protected override CSharpMethodOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000461 RID: 1121 RVA: 0x0000AFF5 File Offset: 0x000091F5
			public Builder()
			{
				this.result = CSharpMethodOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000462 RID: 1122 RVA: 0x0000B00F File Offset: 0x0000920F
			internal Builder(CSharpMethodOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000463 RID: 1123 RVA: 0x0000B028 File Offset: 0x00009228
			private CSharpMethodOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					CSharpMethodOptions other = this.result;
					this.result = new CSharpMethodOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x06000464 RID: 1124 RVA: 0x0000B064 File Offset: 0x00009264
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x06000465 RID: 1125 RVA: 0x0000B071 File Offset: 0x00009271
			protected override CSharpMethodOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000466 RID: 1126 RVA: 0x0000B079 File Offset: 0x00009279
			public override CSharpMethodOptions.Builder Clear()
			{
				this.result = CSharpMethodOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x06000467 RID: 1127 RVA: 0x0000B08E File Offset: 0x0000928E
			public override CSharpMethodOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new CSharpMethodOptions.Builder(this.result);
				}
				return new CSharpMethodOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x06000468 RID: 1128 RVA: 0x0000B0B4 File Offset: 0x000092B4
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return CSharpMethodOptions.Descriptor;
				}
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x06000469 RID: 1129 RVA: 0x0000B0BB File Offset: 0x000092BB
			public override CSharpMethodOptions DefaultInstanceForType
			{
				get
				{
					return CSharpMethodOptions.DefaultInstance;
				}
			}

			// Token: 0x0600046A RID: 1130 RVA: 0x0000B0C2 File Offset: 0x000092C2
			public override CSharpMethodOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x0600046B RID: 1131 RVA: 0x0000B0E5 File Offset: 0x000092E5
			public override CSharpMethodOptions.Builder MergeFrom(IMessage other)
			{
				if (other is CSharpMethodOptions)
				{
					return this.MergeFrom((CSharpMethodOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x0600046C RID: 1132 RVA: 0x0000B105 File Offset: 0x00009305
			public override CSharpMethodOptions.Builder MergeFrom(CSharpMethodOptions other)
			{
				if (other == CSharpMethodOptions.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasDispatchId)
				{
					this.DispatchId = other.DispatchId;
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x0600046D RID: 1133 RVA: 0x0000B13A File Offset: 0x0000933A
			public override CSharpMethodOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x0600046E RID: 1134 RVA: 0x0000B148 File Offset: 0x00009348
			public override CSharpMethodOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(CSharpMethodOptions._cSharpMethodOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = CSharpMethodOptions._cSharpMethodOptionsFieldTags[num2];
					}
					uint num3 = num;
					if (num3 == 0U)
					{
						throw InvalidProtocolBufferException.InvalidTag();
					}
					if (num3 != 8U)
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
						this.result.hasDispatchId = input.ReadInt32(ref this.result.dispatchId_);
					}
				}
				if (builder != null)
				{
					this.UnknownFields = builder.Build();
				}
				return this;
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000B22B File Offset: 0x0000942B
			public bool HasDispatchId
			{
				get
				{
					return this.result.hasDispatchId;
				}
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x06000470 RID: 1136 RVA: 0x0000B238 File Offset: 0x00009438
			// (set) Token: 0x06000471 RID: 1137 RVA: 0x0000B245 File Offset: 0x00009445
			public int DispatchId
			{
				get
				{
					return this.result.DispatchId;
				}
				set
				{
					this.SetDispatchId(value);
				}
			}

			// Token: 0x06000472 RID: 1138 RVA: 0x0000B24F File Offset: 0x0000944F
			public CSharpMethodOptions.Builder SetDispatchId(int value)
			{
				this.PrepareBuilder();
				this.result.hasDispatchId = true;
				this.result.dispatchId_ = value;
				return this;
			}

			// Token: 0x06000473 RID: 1139 RVA: 0x0000B271 File Offset: 0x00009471
			public CSharpMethodOptions.Builder ClearDispatchId()
			{
				this.PrepareBuilder();
				this.result.hasDispatchId = false;
				this.result.dispatchId_ = 0;
				return this;
			}

			// Token: 0x0400009E RID: 158
			private bool resultIsReadOnly;

			// Token: 0x0400009F RID: 159
			private CSharpMethodOptions result;
		}
	}
}
