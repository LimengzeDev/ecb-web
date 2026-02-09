using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x02000042 RID: 66
	[DebuggerNonUserCode]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[CompilerGenerated]
	public sealed class FileDescriptorSet : GeneratedMessage<FileDescriptorSet, FileDescriptorSet.Builder>
	{
		// Token: 0x06000478 RID: 1144 RVA: 0x0000B90C File Offset: 0x00009B0C
		private FileDescriptorSet()
		{
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0000B926 File Offset: 0x00009B26
		public static FileDescriptorSet DefaultInstance
		{
			get
			{
				return FileDescriptorSet.defaultInstance;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0000B92D File Offset: 0x00009B2D
		public override FileDescriptorSet DefaultInstanceForType
		{
			get
			{
				return FileDescriptorSet.DefaultInstance;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0000B934 File Offset: 0x00009B34
		protected override FileDescriptorSet ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000B937 File Offset: 0x00009B37
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorSet__Descriptor;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0000B93E File Offset: 0x00009B3E
		protected override FieldAccessorTable<FileDescriptorSet, FileDescriptorSet.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorSet__FieldAccessorTable;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0000B945 File Offset: 0x00009B45
		public IList<FileDescriptorProto> FileList
		{
			get
			{
				return this.file_;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000B94D File Offset: 0x00009B4D
		public int FileCount
		{
			get
			{
				return this.file_.Count;
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0000B95A File Offset: 0x00009B5A
		public FileDescriptorProto GetFile(int index)
		{
			return this.file_[index];
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000B968 File Offset: 0x00009B68
		public override bool IsInitialized
		{
			get
			{
				foreach (FileDescriptorProto fileDescriptorProto in this.FileList)
				{
					if (!fileDescriptorProto.IsInitialized)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] fileDescriptorSetFieldNames = FileDescriptorSet._fileDescriptorSetFieldNames;
			if (this.file_.Count > 0)
			{
				output.WriteMessageArray<FileDescriptorProto>(1, fileDescriptorSetFieldNames[0], this.file_);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000BA04 File Offset: 0x00009C04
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
				foreach (FileDescriptorProto value in this.FileList)
				{
					num += CodedOutputStream.ComputeMessageSize(1, value);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0000BA7C File Offset: 0x00009C7C
		public static FileDescriptorSet ParseFrom(ByteString data)
		{
			return FileDescriptorSet.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0000BA8E File Offset: 0x00009C8E
		public static FileDescriptorSet ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorSet.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0000BAA1 File Offset: 0x00009CA1
		public static FileDescriptorSet ParseFrom(byte[] data)
		{
			return FileDescriptorSet.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0000BAB3 File Offset: 0x00009CB3
		public static FileDescriptorSet ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorSet.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0000BAC6 File Offset: 0x00009CC6
		public static FileDescriptorSet ParseFrom(Stream input)
		{
			return FileDescriptorSet.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0000BAD8 File Offset: 0x00009CD8
		public static FileDescriptorSet ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorSet.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0000BAEB File Offset: 0x00009CEB
		public static FileDescriptorSet ParseDelimitedFrom(Stream input)
		{
			return FileDescriptorSet.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000BAFD File Offset: 0x00009CFD
		public static FileDescriptorSet ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorSet.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0000BB10 File Offset: 0x00009D10
		public static FileDescriptorSet ParseFrom(ICodedInputStream input)
		{
			return FileDescriptorSet.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000BB22 File Offset: 0x00009D22
		public static FileDescriptorSet ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorSet.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000BB35 File Offset: 0x00009D35
		private FileDescriptorSet MakeReadOnly()
		{
			this.file_.MakeReadOnly();
			return this;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0000BB43 File Offset: 0x00009D43
		public static FileDescriptorSet.Builder CreateBuilder()
		{
			return new FileDescriptorSet.Builder();
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000BB4A File Offset: 0x00009D4A
		public override FileDescriptorSet.Builder ToBuilder()
		{
			return FileDescriptorSet.CreateBuilder(this);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000BB52 File Offset: 0x00009D52
		public override FileDescriptorSet.Builder CreateBuilderForType()
		{
			return new FileDescriptorSet.Builder();
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000BB59 File Offset: 0x00009D59
		public static FileDescriptorSet.Builder CreateBuilder(FileDescriptorSet prototype)
		{
			return new FileDescriptorSet.Builder(prototype);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000BB64 File Offset: 0x00009D64
		static FileDescriptorSet()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040000CA RID: 202
		public const int FileFieldNumber = 1;

		// Token: 0x040000CB RID: 203
		private static readonly FileDescriptorSet defaultInstance = new FileDescriptorSet().MakeReadOnly();

		// Token: 0x040000CC RID: 204
		private static readonly string[] _fileDescriptorSetFieldNames = new string[]
		{
			"file"
		};

		// Token: 0x040000CD RID: 205
		private static readonly uint[] _fileDescriptorSetFieldTags = new uint[]
		{
			10U
		};

		// Token: 0x040000CE RID: 206
		private PopsicleList<FileDescriptorProto> file_ = new PopsicleList<FileDescriptorProto>();

		// Token: 0x040000CF RID: 207
		private int memoizedSerializedSize = -1;

		// Token: 0x02000043 RID: 67
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public sealed class Builder : GeneratedBuilder<FileDescriptorSet, FileDescriptorSet.Builder>
		{
			// Token: 0x170000FA RID: 250
			// (get) Token: 0x06000494 RID: 1172 RVA: 0x0000BBB3 File Offset: 0x00009DB3
			protected override FileDescriptorSet.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000495 RID: 1173 RVA: 0x0000BBB6 File Offset: 0x00009DB6
			public Builder()
			{
				this.result = FileDescriptorSet.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000496 RID: 1174 RVA: 0x0000BBD0 File Offset: 0x00009DD0
			internal Builder(FileDescriptorSet cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000497 RID: 1175 RVA: 0x0000BBE8 File Offset: 0x00009DE8
			private FileDescriptorSet PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					FileDescriptorSet other = this.result;
					this.result = new FileDescriptorSet();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06000498 RID: 1176 RVA: 0x0000BC24 File Offset: 0x00009E24
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06000499 RID: 1177 RVA: 0x0000BC31 File Offset: 0x00009E31
			protected override FileDescriptorSet MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x0600049A RID: 1178 RVA: 0x0000BC39 File Offset: 0x00009E39
			public override FileDescriptorSet.Builder Clear()
			{
				this.result = FileDescriptorSet.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x0600049B RID: 1179 RVA: 0x0000BC4E File Offset: 0x00009E4E
			public override FileDescriptorSet.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new FileDescriptorSet.Builder(this.result);
				}
				return new FileDescriptorSet.Builder().MergeFrom(this.result);
			}

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x0600049C RID: 1180 RVA: 0x0000BC74 File Offset: 0x00009E74
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return FileDescriptorSet.Descriptor;
				}
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600049D RID: 1181 RVA: 0x0000BC7B File Offset: 0x00009E7B
			public override FileDescriptorSet DefaultInstanceForType
			{
				get
				{
					return FileDescriptorSet.DefaultInstance;
				}
			}

			// Token: 0x0600049E RID: 1182 RVA: 0x0000BC82 File Offset: 0x00009E82
			public override FileDescriptorSet BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x0600049F RID: 1183 RVA: 0x0000BCA5 File Offset: 0x00009EA5
			public override FileDescriptorSet.Builder MergeFrom(IMessage other)
			{
				if (other is FileDescriptorSet)
				{
					return this.MergeFrom((FileDescriptorSet)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x060004A0 RID: 1184 RVA: 0x0000BCC8 File Offset: 0x00009EC8
			public override FileDescriptorSet.Builder MergeFrom(FileDescriptorSet other)
			{
				if (other == FileDescriptorSet.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.file_.Count != 0)
				{
					this.result.file_.Add(other.file_);
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x060004A1 RID: 1185 RVA: 0x0000BD17 File Offset: 0x00009F17
			public override FileDescriptorSet.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x060004A2 RID: 1186 RVA: 0x0000BD28 File Offset: 0x00009F28
			public override FileDescriptorSet.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(FileDescriptorSet._fileDescriptorSetFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = FileDescriptorSet._fileDescriptorSetFieldTags[num2];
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
						input.ReadMessageArray<FileDescriptorProto>(num, text, this.result.file_, FileDescriptorProto.DefaultInstance, extensionRegistry);
					}
				}
				if (builder != null)
				{
					this.UnknownFields = builder.Build();
				}
				return this;
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0000BE09 File Offset: 0x0000A009
			public IPopsicleList<FileDescriptorProto> FileList
			{
				get
				{
					return this.PrepareBuilder().file_;
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0000BE16 File Offset: 0x0000A016
			public int FileCount
			{
				get
				{
					return this.result.FileCount;
				}
			}

			// Token: 0x060004A5 RID: 1189 RVA: 0x0000BE23 File Offset: 0x0000A023
			public FileDescriptorProto GetFile(int index)
			{
				return this.result.GetFile(index);
			}

			// Token: 0x060004A6 RID: 1190 RVA: 0x0000BE31 File Offset: 0x0000A031
			public FileDescriptorSet.Builder SetFile(int index, FileDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.file_[index] = value;
				return this;
			}

			// Token: 0x060004A7 RID: 1191 RVA: 0x0000BE58 File Offset: 0x0000A058
			public FileDescriptorSet.Builder SetFile(int index, FileDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.file_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060004A8 RID: 1192 RVA: 0x0000BE84 File Offset: 0x0000A084
			public FileDescriptorSet.Builder AddFile(FileDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.file_.Add(value);
				return this;
			}

			// Token: 0x060004A9 RID: 1193 RVA: 0x0000BEAA File Offset: 0x0000A0AA
			public FileDescriptorSet.Builder AddFile(FileDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.file_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060004AA RID: 1194 RVA: 0x0000BED5 File Offset: 0x0000A0D5
			public FileDescriptorSet.Builder AddRangeFile(IEnumerable<FileDescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.file_.Add(values);
				return this;
			}

			// Token: 0x060004AB RID: 1195 RVA: 0x0000BEF0 File Offset: 0x0000A0F0
			public FileDescriptorSet.Builder ClearFile()
			{
				this.PrepareBuilder();
				this.result.file_.Clear();
				return this;
			}

			// Token: 0x040000D0 RID: 208
			private bool resultIsReadOnly;

			// Token: 0x040000D1 RID: 209
			private FileDescriptorSet result;
		}
	}
}
