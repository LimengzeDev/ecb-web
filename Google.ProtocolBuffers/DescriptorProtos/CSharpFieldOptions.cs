using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x0200003B RID: 59
	[CompilerGenerated]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[DebuggerNonUserCode]
	public sealed class CSharpFieldOptions : GeneratedMessage<CSharpFieldOptions, CSharpFieldOptions.Builder>
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x0000A49E File Offset: 0x0000869E
		private CSharpFieldOptions()
		{
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000A4B8 File Offset: 0x000086B8
		public static CSharpFieldOptions DefaultInstance
		{
			get
			{
				return CSharpFieldOptions.defaultInstance;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0000A4BF File Offset: 0x000086BF
		public override CSharpFieldOptions DefaultInstanceForType
		{
			get
			{
				return CSharpFieldOptions.DefaultInstance;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000A4C6 File Offset: 0x000086C6
		protected override CSharpFieldOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x0000A4C9 File Offset: 0x000086C9
		public static MessageDescriptor Descriptor
		{
			get
			{
				return CSharpOptions.internal__static_google_protobuf_CSharpFieldOptions__Descriptor;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000A4D0 File Offset: 0x000086D0
		protected override FieldAccessorTable<CSharpFieldOptions, CSharpFieldOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return CSharpOptions.internal__static_google_protobuf_CSharpFieldOptions__FieldAccessorTable;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x0000A4D7 File Offset: 0x000086D7
		public bool HasPropertyName
		{
			get
			{
				return this.hasPropertyName;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000A4DF File Offset: 0x000086DF
		public string PropertyName
		{
			get
			{
				return this.propertyName_;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0000A4E7 File Offset: 0x000086E7
		public override bool IsInitialized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000A4EC File Offset: 0x000086EC
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] cSharpFieldOptionsFieldNames = CSharpFieldOptions._cSharpFieldOptionsFieldNames;
			if (this.hasPropertyName)
			{
				output.WriteString(1, cSharpFieldOptionsFieldNames[0], this.PropertyName);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0000A52C File Offset: 0x0000872C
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
				if (this.hasPropertyName)
				{
					num += CodedOutputStream.ComputeStringSize(1, this.PropertyName);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000A575 File Offset: 0x00008775
		public static CSharpFieldOptions ParseFrom(ByteString data)
		{
			return CSharpFieldOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000A587 File Offset: 0x00008787
		public static CSharpFieldOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return CSharpFieldOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000A59A File Offset: 0x0000879A
		public static CSharpFieldOptions ParseFrom(byte[] data)
		{
			return CSharpFieldOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000A5AC File Offset: 0x000087AC
		public static CSharpFieldOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return CSharpFieldOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000A5BF File Offset: 0x000087BF
		public static CSharpFieldOptions ParseFrom(Stream input)
		{
			return CSharpFieldOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000A5D1 File Offset: 0x000087D1
		public static CSharpFieldOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpFieldOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000A5E4 File Offset: 0x000087E4
		public static CSharpFieldOptions ParseDelimitedFrom(Stream input)
		{
			return CSharpFieldOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000A5F6 File Offset: 0x000087F6
		public static CSharpFieldOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpFieldOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000A609 File Offset: 0x00008809
		public static CSharpFieldOptions ParseFrom(ICodedInputStream input)
		{
			return CSharpFieldOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000A61B File Offset: 0x0000881B
		public static CSharpFieldOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpFieldOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000A62E File Offset: 0x0000882E
		private CSharpFieldOptions MakeReadOnly()
		{
			return this;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000A631 File Offset: 0x00008831
		public static CSharpFieldOptions.Builder CreateBuilder()
		{
			return new CSharpFieldOptions.Builder();
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000A638 File Offset: 0x00008838
		public override CSharpFieldOptions.Builder ToBuilder()
		{
			return CSharpFieldOptions.CreateBuilder(this);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000A640 File Offset: 0x00008840
		public override CSharpFieldOptions.Builder CreateBuilderForType()
		{
			return new CSharpFieldOptions.Builder();
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000A647 File Offset: 0x00008847
		public static CSharpFieldOptions.Builder CreateBuilder(CSharpFieldOptions prototype)
		{
			return new CSharpFieldOptions.Builder(prototype);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000A650 File Offset: 0x00008850
		static CSharpFieldOptions()
		{
			object.ReferenceEquals(CSharpOptions.Descriptor, null);
		}

		// Token: 0x04000085 RID: 133
		public const int PropertyNameFieldNumber = 1;

		// Token: 0x04000086 RID: 134
		private static readonly CSharpFieldOptions defaultInstance = new CSharpFieldOptions().MakeReadOnly();

		// Token: 0x04000087 RID: 135
		private static readonly string[] _cSharpFieldOptionsFieldNames = new string[]
		{
			"property_name"
		};

		// Token: 0x04000088 RID: 136
		private static readonly uint[] _cSharpFieldOptionsFieldTags = new uint[]
		{
			10U
		};

		// Token: 0x04000089 RID: 137
		private bool hasPropertyName;

		// Token: 0x0400008A RID: 138
		private string propertyName_ = "";

		// Token: 0x0400008B RID: 139
		private int memoizedSerializedSize = -1;

		// Token: 0x0200003C RID: 60
		[CompilerGenerated]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		public sealed class Builder : GeneratedBuilder<CSharpFieldOptions, CSharpFieldOptions.Builder>
		{
			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000A69F File Offset: 0x0000889F
			protected override CSharpFieldOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000403 RID: 1027 RVA: 0x0000A6A2 File Offset: 0x000088A2
			public Builder()
			{
				this.result = CSharpFieldOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000404 RID: 1028 RVA: 0x0000A6BC File Offset: 0x000088BC
			internal Builder(CSharpFieldOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000405 RID: 1029 RVA: 0x0000A6D4 File Offset: 0x000088D4
			private CSharpFieldOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					CSharpFieldOptions other = this.result;
					this.result = new CSharpFieldOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000A710 File Offset: 0x00008910
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000A71D File Offset: 0x0000891D
			protected override CSharpFieldOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000408 RID: 1032 RVA: 0x0000A725 File Offset: 0x00008925
			public override CSharpFieldOptions.Builder Clear()
			{
				this.result = CSharpFieldOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x06000409 RID: 1033 RVA: 0x0000A73A File Offset: 0x0000893A
			public override CSharpFieldOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new CSharpFieldOptions.Builder(this.result);
				}
				return new CSharpFieldOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000A760 File Offset: 0x00008960
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return CSharpFieldOptions.Descriptor;
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000A767 File Offset: 0x00008967
			public override CSharpFieldOptions DefaultInstanceForType
			{
				get
				{
					return CSharpFieldOptions.DefaultInstance;
				}
			}

			// Token: 0x0600040C RID: 1036 RVA: 0x0000A76E File Offset: 0x0000896E
			public override CSharpFieldOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x0600040D RID: 1037 RVA: 0x0000A791 File Offset: 0x00008991
			public override CSharpFieldOptions.Builder MergeFrom(IMessage other)
			{
				if (other is CSharpFieldOptions)
				{
					return this.MergeFrom((CSharpFieldOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x0600040E RID: 1038 RVA: 0x0000A7B1 File Offset: 0x000089B1
			public override CSharpFieldOptions.Builder MergeFrom(CSharpFieldOptions other)
			{
				if (other == CSharpFieldOptions.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasPropertyName)
				{
					this.PropertyName = other.PropertyName;
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x0600040F RID: 1039 RVA: 0x0000A7E6 File Offset: 0x000089E6
			public override CSharpFieldOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x06000410 RID: 1040 RVA: 0x0000A7F4 File Offset: 0x000089F4
			public override CSharpFieldOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(CSharpFieldOptions._cSharpFieldOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = CSharpFieldOptions._cSharpFieldOptionsFieldTags[num2];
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
						this.result.hasPropertyName = input.ReadString(ref this.result.propertyName_);
					}
				}
				if (builder != null)
				{
					this.UnknownFields = builder.Build();
				}
				return this;
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000A8D8 File Offset: 0x00008AD8
			public bool HasPropertyName
			{
				get
				{
					return this.result.hasPropertyName;
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000412 RID: 1042 RVA: 0x0000A8E5 File Offset: 0x00008AE5
			// (set) Token: 0x06000413 RID: 1043 RVA: 0x0000A8F2 File Offset: 0x00008AF2
			public string PropertyName
			{
				get
				{
					return this.result.PropertyName;
				}
				set
				{
					this.SetPropertyName(value);
				}
			}

			// Token: 0x06000414 RID: 1044 RVA: 0x0000A8FC File Offset: 0x00008AFC
			public CSharpFieldOptions.Builder SetPropertyName(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasPropertyName = true;
				this.result.propertyName_ = value;
				return this;
			}

			// Token: 0x06000415 RID: 1045 RVA: 0x0000A929 File Offset: 0x00008B29
			public CSharpFieldOptions.Builder ClearPropertyName()
			{
				this.PrepareBuilder();
				this.result.hasPropertyName = false;
				this.result.propertyName_ = "";
				return this;
			}

			// Token: 0x0400008C RID: 140
			private bool resultIsReadOnly;

			// Token: 0x0400008D RID: 141
			private CSharpFieldOptions result;
		}
	}
}
