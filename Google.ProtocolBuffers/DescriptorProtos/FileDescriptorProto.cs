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
	// Token: 0x02000045 RID: 69
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	public sealed class FileDescriptorProto : GeneratedMessage<FileDescriptorProto, FileDescriptorProto.Builder>, IDescriptorProto<FileOptions>
	{
		// Token: 0x060004AE RID: 1198 RVA: 0x0000BF0C File Offset: 0x0000A10C
		private FileDescriptorProto()
		{
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0000BF73 File Offset: 0x0000A173
		public static FileDescriptorProto DefaultInstance
		{
			get
			{
				return FileDescriptorProto.defaultInstance;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0000BF7A File Offset: 0x0000A17A
		public override FileDescriptorProto DefaultInstanceForType
		{
			get
			{
				return FileDescriptorProto.DefaultInstance;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000BF81 File Offset: 0x0000A181
		protected override FileDescriptorProto ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0000BF84 File Offset: 0x0000A184
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorProto__Descriptor;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000BF8B File Offset: 0x0000A18B
		protected override FieldAccessorTable<FileDescriptorProto, FileDescriptorProto.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorProto__FieldAccessorTable;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0000BF92 File Offset: 0x0000A192
		public bool HasName
		{
			get
			{
				return this.hasName;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0000BF9A File Offset: 0x0000A19A
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0000BFA2 File Offset: 0x0000A1A2
		public bool HasPackage
		{
			get
			{
				return this.hasPackage;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0000BFAA File Offset: 0x0000A1AA
		public string Package
		{
			get
			{
				return this.package_;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0000BFB2 File Offset: 0x0000A1B2
		public IList<string> DependencyList
		{
			get
			{
				return Lists.AsReadOnly<string>(this.dependency_);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000BFBF File Offset: 0x0000A1BF
		public int DependencyCount
		{
			get
			{
				return this.dependency_.Count;
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0000BFCC File Offset: 0x0000A1CC
		public string GetDependency(int index)
		{
			return this.dependency_[index];
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x0000BFDA File Offset: 0x0000A1DA
		public IList<DescriptorProto> MessageTypeList
		{
			get
			{
				return this.messageType_;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0000BFE2 File Offset: 0x0000A1E2
		public int MessageTypeCount
		{
			get
			{
				return this.messageType_.Count;
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0000BFEF File Offset: 0x0000A1EF
		public DescriptorProto GetMessageType(int index)
		{
			return this.messageType_[index];
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x0000BFFD File Offset: 0x0000A1FD
		public IList<EnumDescriptorProto> EnumTypeList
		{
			get
			{
				return this.enumType_;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0000C005 File Offset: 0x0000A205
		public int EnumTypeCount
		{
			get
			{
				return this.enumType_.Count;
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0000C012 File Offset: 0x0000A212
		public EnumDescriptorProto GetEnumType(int index)
		{
			return this.enumType_[index];
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0000C020 File Offset: 0x0000A220
		public IList<ServiceDescriptorProto> ServiceList
		{
			get
			{
				return this.service_;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0000C028 File Offset: 0x0000A228
		public int ServiceCount
		{
			get
			{
				return this.service_.Count;
			}
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0000C035 File Offset: 0x0000A235
		public ServiceDescriptorProto GetService(int index)
		{
			return this.service_[index];
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0000C043 File Offset: 0x0000A243
		public IList<FieldDescriptorProto> ExtensionList
		{
			get
			{
				return this.extension_;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0000C04B File Offset: 0x0000A24B
		public int ExtensionCount
		{
			get
			{
				return this.extension_.Count;
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0000C058 File Offset: 0x0000A258
		public FieldDescriptorProto GetExtension(int index)
		{
			return this.extension_[index];
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0000C066 File Offset: 0x0000A266
		public bool HasOptions
		{
			get
			{
				return this.hasOptions;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0000C06E File Offset: 0x0000A26E
		public FileOptions Options
		{
			get
			{
				return this.options_ ?? FileOptions.DefaultInstance;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0000C07F File Offset: 0x0000A27F
		public bool HasSourceCodeInfo
		{
			get
			{
				return this.hasSourceCodeInfo;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0000C087 File Offset: 0x0000A287
		public SourceCodeInfo SourceCodeInfo
		{
			get
			{
				return this.sourceCodeInfo_ ?? SourceCodeInfo.DefaultInstance;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0000C098 File Offset: 0x0000A298
		public override bool IsInitialized
		{
			get
			{
				foreach (DescriptorProto descriptorProto in this.MessageTypeList)
				{
					if (!descriptorProto.IsInitialized)
					{
						return false;
					}
				}
				foreach (EnumDescriptorProto enumDescriptorProto in this.EnumTypeList)
				{
					if (!enumDescriptorProto.IsInitialized)
					{
						return false;
					}
				}
				foreach (ServiceDescriptorProto serviceDescriptorProto in this.ServiceList)
				{
					if (!serviceDescriptorProto.IsInitialized)
					{
						return false;
					}
				}
				foreach (FieldDescriptorProto fieldDescriptorProto in this.ExtensionList)
				{
					if (!fieldDescriptorProto.IsInitialized)
					{
						return false;
					}
				}
				return !this.HasOptions || this.Options.IsInitialized;
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] fileDescriptorProtoFieldNames = FileDescriptorProto._fileDescriptorProtoFieldNames;
			if (this.hasName)
			{
				output.WriteString(1, fileDescriptorProtoFieldNames[4], this.Name);
			}
			if (this.hasPackage)
			{
				output.WriteString(2, fileDescriptorProtoFieldNames[6], this.Package);
			}
			if (this.dependency_.Count > 0)
			{
				output.WriteStringArray(3, fileDescriptorProtoFieldNames[0], this.dependency_);
			}
			if (this.messageType_.Count > 0)
			{
				output.WriteMessageArray<DescriptorProto>(4, fileDescriptorProtoFieldNames[3], this.messageType_);
			}
			if (this.enumType_.Count > 0)
			{
				output.WriteMessageArray<EnumDescriptorProto>(5, fileDescriptorProtoFieldNames[1], this.enumType_);
			}
			if (this.service_.Count > 0)
			{
				output.WriteMessageArray<ServiceDescriptorProto>(6, fileDescriptorProtoFieldNames[7], this.service_);
			}
			if (this.extension_.Count > 0)
			{
				output.WriteMessageArray<FieldDescriptorProto>(7, fileDescriptorProtoFieldNames[2], this.extension_);
			}
			if (this.hasOptions)
			{
				output.WriteMessage(8, fileDescriptorProtoFieldNames[5], this.Options);
			}
			if (this.hasSourceCodeInfo)
			{
				output.WriteMessage(9, fileDescriptorProtoFieldNames[8], this.SourceCodeInfo);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0000C308 File Offset: 0x0000A508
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
				if (this.hasName)
				{
					num += CodedOutputStream.ComputeStringSize(1, this.Name);
				}
				if (this.hasPackage)
				{
					num += CodedOutputStream.ComputeStringSize(2, this.Package);
				}
				int num2 = 0;
				foreach (string value in this.DependencyList)
				{
					num2 += CodedOutputStream.ComputeStringSizeNoTag(value);
				}
				num += num2;
				num += this.dependency_.Count;
				foreach (DescriptorProto value2 in this.MessageTypeList)
				{
					num += CodedOutputStream.ComputeMessageSize(4, value2);
				}
				foreach (EnumDescriptorProto value3 in this.EnumTypeList)
				{
					num += CodedOutputStream.ComputeMessageSize(5, value3);
				}
				foreach (ServiceDescriptorProto value4 in this.ServiceList)
				{
					num += CodedOutputStream.ComputeMessageSize(6, value4);
				}
				foreach (FieldDescriptorProto value5 in this.ExtensionList)
				{
					num += CodedOutputStream.ComputeMessageSize(7, value5);
				}
				if (this.hasOptions)
				{
					num += CodedOutputStream.ComputeMessageSize(8, this.Options);
				}
				if (this.hasSourceCodeInfo)
				{
					num += CodedOutputStream.ComputeMessageSize(9, this.SourceCodeInfo);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0000C508 File Offset: 0x0000A708
		public static FileDescriptorProto ParseFrom(ByteString data)
		{
			return FileDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0000C51A File Offset: 0x0000A71A
		public static FileDescriptorProto ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0000C52D File Offset: 0x0000A72D
		public static FileDescriptorProto ParseFrom(byte[] data)
		{
			return FileDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0000C53F File Offset: 0x0000A73F
		public static FileDescriptorProto ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0000C552 File Offset: 0x0000A752
		public static FileDescriptorProto ParseFrom(Stream input)
		{
			return FileDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0000C564 File Offset: 0x0000A764
		public static FileDescriptorProto ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0000C577 File Offset: 0x0000A777
		public static FileDescriptorProto ParseDelimitedFrom(Stream input)
		{
			return FileDescriptorProto.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0000C589 File Offset: 0x0000A789
		public static FileDescriptorProto ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorProto.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0000C59C File Offset: 0x0000A79C
		public static FileDescriptorProto ParseFrom(ICodedInputStream input)
		{
			return FileDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0000C5AE File Offset: 0x0000A7AE
		public static FileDescriptorProto ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return FileDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0000C5C1 File Offset: 0x0000A7C1
		private FileDescriptorProto MakeReadOnly()
		{
			this.dependency_.MakeReadOnly();
			this.messageType_.MakeReadOnly();
			this.enumType_.MakeReadOnly();
			this.service_.MakeReadOnly();
			this.extension_.MakeReadOnly();
			return this;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0000C5FB File Offset: 0x0000A7FB
		public static FileDescriptorProto.Builder CreateBuilder()
		{
			return new FileDescriptorProto.Builder();
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0000C602 File Offset: 0x0000A802
		public override FileDescriptorProto.Builder ToBuilder()
		{
			return FileDescriptorProto.CreateBuilder(this);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0000C60A File Offset: 0x0000A80A
		public override FileDescriptorProto.Builder CreateBuilderForType()
		{
			return new FileDescriptorProto.Builder();
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0000C611 File Offset: 0x0000A811
		public static FileDescriptorProto.Builder CreateBuilder(FileDescriptorProto prototype)
		{
			return new FileDescriptorProto.Builder(prototype);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0000C644 File Offset: 0x0000A844
		static FileDescriptorProto()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040000D2 RID: 210
		public const int NameFieldNumber = 1;

		// Token: 0x040000D3 RID: 211
		public const int PackageFieldNumber = 2;

		// Token: 0x040000D4 RID: 212
		public const int DependencyFieldNumber = 3;

		// Token: 0x040000D5 RID: 213
		public const int MessageTypeFieldNumber = 4;

		// Token: 0x040000D6 RID: 214
		public const int EnumTypeFieldNumber = 5;

		// Token: 0x040000D7 RID: 215
		public const int ServiceFieldNumber = 6;

		// Token: 0x040000D8 RID: 216
		public const int ExtensionFieldNumber = 7;

		// Token: 0x040000D9 RID: 217
		public const int OptionsFieldNumber = 8;

		// Token: 0x040000DA RID: 218
		public const int SourceCodeInfoFieldNumber = 9;

		// Token: 0x040000DB RID: 219
		private static readonly FileDescriptorProto defaultInstance = new FileDescriptorProto().MakeReadOnly();

		// Token: 0x040000DC RID: 220
		private static readonly string[] _fileDescriptorProtoFieldNames = new string[]
		{
			"dependency",
			"enum_type",
			"extension",
			"message_type",
			"name",
			"options",
			"package",
			"service",
			"source_code_info"
		};

		// Token: 0x040000DD RID: 221
		private static readonly uint[] _fileDescriptorProtoFieldTags = new uint[]
		{
			26U,
			42U,
			58U,
			34U,
			10U,
			66U,
			18U,
			50U,
			74U
		};

		// Token: 0x040000DE RID: 222
		private bool hasName;

		// Token: 0x040000DF RID: 223
		private string name_ = "";

		// Token: 0x040000E0 RID: 224
		private bool hasPackage;

		// Token: 0x040000E1 RID: 225
		private string package_ = "";

		// Token: 0x040000E2 RID: 226
		private PopsicleList<string> dependency_ = new PopsicleList<string>();

		// Token: 0x040000E3 RID: 227
		private PopsicleList<DescriptorProto> messageType_ = new PopsicleList<DescriptorProto>();

		// Token: 0x040000E4 RID: 228
		private PopsicleList<EnumDescriptorProto> enumType_ = new PopsicleList<EnumDescriptorProto>();

		// Token: 0x040000E5 RID: 229
		private PopsicleList<ServiceDescriptorProto> service_ = new PopsicleList<ServiceDescriptorProto>();

		// Token: 0x040000E6 RID: 230
		private PopsicleList<FieldDescriptorProto> extension_ = new PopsicleList<FieldDescriptorProto>();

		// Token: 0x040000E7 RID: 231
		private bool hasOptions;

		// Token: 0x040000E8 RID: 232
		private FileOptions options_;

		// Token: 0x040000E9 RID: 233
		private bool hasSourceCodeInfo;

		// Token: 0x040000EA RID: 234
		private SourceCodeInfo sourceCodeInfo_;

		// Token: 0x040000EB RID: 235
		private int memoizedSerializedSize = -1;

		// Token: 0x02000046 RID: 70
		[DebuggerNonUserCode]
		[CompilerGenerated]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		public sealed class Builder : GeneratedBuilder<FileDescriptorProto, FileDescriptorProto.Builder>
		{
			// Token: 0x1700011C RID: 284
			// (get) Token: 0x060004DE RID: 1246 RVA: 0x0000C6D9 File Offset: 0x0000A8D9
			protected override FileDescriptorProto.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x060004DF RID: 1247 RVA: 0x0000C6DC File Offset: 0x0000A8DC
			public Builder()
			{
				this.result = FileDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060004E0 RID: 1248 RVA: 0x0000C6F6 File Offset: 0x0000A8F6
			internal Builder(FileDescriptorProto cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060004E1 RID: 1249 RVA: 0x0000C70C File Offset: 0x0000A90C
			private FileDescriptorProto PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					FileDescriptorProto other = this.result;
					this.result = new FileDescriptorProto();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0000C748 File Offset: 0x0000A948
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0000C755 File Offset: 0x0000A955
			protected override FileDescriptorProto MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x060004E4 RID: 1252 RVA: 0x0000C75D File Offset: 0x0000A95D
			public override FileDescriptorProto.Builder Clear()
			{
				this.result = FileDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x060004E5 RID: 1253 RVA: 0x0000C772 File Offset: 0x0000A972
			public override FileDescriptorProto.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new FileDescriptorProto.Builder(this.result);
				}
				return new FileDescriptorProto.Builder().MergeFrom(this.result);
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0000C798 File Offset: 0x0000A998
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return FileDescriptorProto.Descriptor;
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0000C79F File Offset: 0x0000A99F
			public override FileDescriptorProto DefaultInstanceForType
			{
				get
				{
					return FileDescriptorProto.DefaultInstance;
				}
			}

			// Token: 0x060004E8 RID: 1256 RVA: 0x0000C7A6 File Offset: 0x0000A9A6
			public override FileDescriptorProto BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x060004E9 RID: 1257 RVA: 0x0000C7C9 File Offset: 0x0000A9C9
			public override FileDescriptorProto.Builder MergeFrom(IMessage other)
			{
				if (other is FileDescriptorProto)
				{
					return this.MergeFrom((FileDescriptorProto)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x060004EA RID: 1258 RVA: 0x0000C7EC File Offset: 0x0000A9EC
			public override FileDescriptorProto.Builder MergeFrom(FileDescriptorProto other)
			{
				if (other == FileDescriptorProto.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasName)
				{
					this.Name = other.Name;
				}
				if (other.HasPackage)
				{
					this.Package = other.Package;
				}
				if (other.dependency_.Count != 0)
				{
					this.result.dependency_.Add(other.dependency_);
				}
				if (other.messageType_.Count != 0)
				{
					this.result.messageType_.Add(other.messageType_);
				}
				if (other.enumType_.Count != 0)
				{
					this.result.enumType_.Add(other.enumType_);
				}
				if (other.service_.Count != 0)
				{
					this.result.service_.Add(other.service_);
				}
				if (other.extension_.Count != 0)
				{
					this.result.extension_.Add(other.extension_);
				}
				if (other.HasOptions)
				{
					this.MergeOptions(other.Options);
				}
				if (other.HasSourceCodeInfo)
				{
					this.MergeSourceCodeInfo(other.SourceCodeInfo);
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x060004EB RID: 1259 RVA: 0x0000C919 File Offset: 0x0000AB19
			public override FileDescriptorProto.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x060004EC RID: 1260 RVA: 0x0000C928 File Offset: 0x0000AB28
			public override FileDescriptorProto.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(FileDescriptorProto._fileDescriptorProtoFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = FileDescriptorProto._fileDescriptorProtoFieldTags[num2];
					}
					uint num3 = num;
					if (num3 <= 34U)
					{
						if (num3 <= 10U)
						{
							if (num3 == 0U)
							{
								throw InvalidProtocolBufferException.InvalidTag();
							}
							if (num3 == 10U)
							{
								this.result.hasName = input.ReadString(ref this.result.name_);
								continue;
							}
						}
						else
						{
							if (num3 == 18U)
							{
								this.result.hasPackage = input.ReadString(ref this.result.package_);
								continue;
							}
							if (num3 == 26U)
							{
								input.ReadStringArray(num, text, this.result.dependency_);
								continue;
							}
							if (num3 == 34U)
							{
								input.ReadMessageArray<DescriptorProto>(num, text, this.result.messageType_, DescriptorProto.DefaultInstance, extensionRegistry);
								continue;
							}
						}
					}
					else if (num3 <= 50U)
					{
						if (num3 == 42U)
						{
							input.ReadMessageArray<EnumDescriptorProto>(num, text, this.result.enumType_, EnumDescriptorProto.DefaultInstance, extensionRegistry);
							continue;
						}
						if (num3 == 50U)
						{
							input.ReadMessageArray<ServiceDescriptorProto>(num, text, this.result.service_, ServiceDescriptorProto.DefaultInstance, extensionRegistry);
							continue;
						}
					}
					else
					{
						if (num3 == 58U)
						{
							input.ReadMessageArray<FieldDescriptorProto>(num, text, this.result.extension_, FieldDescriptorProto.DefaultInstance, extensionRegistry);
							continue;
						}
						if (num3 == 66U)
						{
							FileOptions.Builder builder2 = FileOptions.CreateBuilder();
							if (this.result.hasOptions)
							{
								builder2.MergeFrom(this.Options);
							}
							input.ReadMessage(builder2, extensionRegistry);
							this.Options = builder2.BuildPartial();
							continue;
						}
						if (num3 == 74U)
						{
							SourceCodeInfo.Builder builder3 = SourceCodeInfo.CreateBuilder();
							if (this.result.hasSourceCodeInfo)
							{
								builder3.MergeFrom(this.SourceCodeInfo);
							}
							input.ReadMessage(builder3, extensionRegistry);
							this.SourceCodeInfo = builder3.BuildPartial();
							continue;
						}
					}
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
				if (builder != null)
				{
					this.UnknownFields = builder.Build();
				}
				return this;
			}

			// Token: 0x17000121 RID: 289
			// (get) Token: 0x060004ED RID: 1261 RVA: 0x0000CB9A File Offset: 0x0000AD9A
			public bool HasName
			{
				get
				{
					return this.result.hasName;
				}
			}

			// Token: 0x17000122 RID: 290
			// (get) Token: 0x060004EE RID: 1262 RVA: 0x0000CBA7 File Offset: 0x0000ADA7
			// (set) Token: 0x060004EF RID: 1263 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
			public string Name
			{
				get
				{
					return this.result.Name;
				}
				set
				{
					this.SetName(value);
				}
			}

			// Token: 0x060004F0 RID: 1264 RVA: 0x0000CBBE File Offset: 0x0000ADBE
			public FileDescriptorProto.Builder SetName(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasName = true;
				this.result.name_ = value;
				return this;
			}

			// Token: 0x060004F1 RID: 1265 RVA: 0x0000CBEB File Offset: 0x0000ADEB
			public FileDescriptorProto.Builder ClearName()
			{
				this.PrepareBuilder();
				this.result.hasName = false;
				this.result.name_ = "";
				return this;
			}

			// Token: 0x17000123 RID: 291
			// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0000CC11 File Offset: 0x0000AE11
			public bool HasPackage
			{
				get
				{
					return this.result.hasPackage;
				}
			}

			// Token: 0x17000124 RID: 292
			// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0000CC1E File Offset: 0x0000AE1E
			// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0000CC2B File Offset: 0x0000AE2B
			public string Package
			{
				get
				{
					return this.result.Package;
				}
				set
				{
					this.SetPackage(value);
				}
			}

			// Token: 0x060004F5 RID: 1269 RVA: 0x0000CC35 File Offset: 0x0000AE35
			public FileDescriptorProto.Builder SetPackage(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasPackage = true;
				this.result.package_ = value;
				return this;
			}

			// Token: 0x060004F6 RID: 1270 RVA: 0x0000CC62 File Offset: 0x0000AE62
			public FileDescriptorProto.Builder ClearPackage()
			{
				this.PrepareBuilder();
				this.result.hasPackage = false;
				this.result.package_ = "";
				return this;
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0000CC88 File Offset: 0x0000AE88
			public IPopsicleList<string> DependencyList
			{
				get
				{
					return this.PrepareBuilder().dependency_;
				}
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0000CC95 File Offset: 0x0000AE95
			public int DependencyCount
			{
				get
				{
					return this.result.DependencyCount;
				}
			}

			// Token: 0x060004F9 RID: 1273 RVA: 0x0000CCA2 File Offset: 0x0000AEA2
			public string GetDependency(int index)
			{
				return this.result.GetDependency(index);
			}

			// Token: 0x060004FA RID: 1274 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
			public FileDescriptorProto.Builder SetDependency(int index, string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.dependency_[index] = value;
				return this;
			}

			// Token: 0x060004FB RID: 1275 RVA: 0x0000CCD7 File Offset: 0x0000AED7
			public FileDescriptorProto.Builder AddDependency(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.dependency_.Add(value);
				return this;
			}

			// Token: 0x060004FC RID: 1276 RVA: 0x0000CCFD File Offset: 0x0000AEFD
			public FileDescriptorProto.Builder AddRangeDependency(IEnumerable<string> values)
			{
				this.PrepareBuilder();
				this.result.dependency_.Add(values);
				return this;
			}

			// Token: 0x060004FD RID: 1277 RVA: 0x0000CD18 File Offset: 0x0000AF18
			public FileDescriptorProto.Builder ClearDependency()
			{
				this.PrepareBuilder();
				this.result.dependency_.Clear();
				return this;
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x060004FE RID: 1278 RVA: 0x0000CD32 File Offset: 0x0000AF32
			public IPopsicleList<DescriptorProto> MessageTypeList
			{
				get
				{
					return this.PrepareBuilder().messageType_;
				}
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x060004FF RID: 1279 RVA: 0x0000CD3F File Offset: 0x0000AF3F
			public int MessageTypeCount
			{
				get
				{
					return this.result.MessageTypeCount;
				}
			}

			// Token: 0x06000500 RID: 1280 RVA: 0x0000CD4C File Offset: 0x0000AF4C
			public DescriptorProto GetMessageType(int index)
			{
				return this.result.GetMessageType(index);
			}

			// Token: 0x06000501 RID: 1281 RVA: 0x0000CD5A File Offset: 0x0000AF5A
			public FileDescriptorProto.Builder SetMessageType(int index, DescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.messageType_[index] = value;
				return this;
			}

			// Token: 0x06000502 RID: 1282 RVA: 0x0000CD81 File Offset: 0x0000AF81
			public FileDescriptorProto.Builder SetMessageType(int index, DescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.messageType_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x06000503 RID: 1283 RVA: 0x0000CDAD File Offset: 0x0000AFAD
			public FileDescriptorProto.Builder AddMessageType(DescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.messageType_.Add(value);
				return this;
			}

			// Token: 0x06000504 RID: 1284 RVA: 0x0000CDD3 File Offset: 0x0000AFD3
			public FileDescriptorProto.Builder AddMessageType(DescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.messageType_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x06000505 RID: 1285 RVA: 0x0000CDFE File Offset: 0x0000AFFE
			public FileDescriptorProto.Builder AddRangeMessageType(IEnumerable<DescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.messageType_.Add(values);
				return this;
			}

			// Token: 0x06000506 RID: 1286 RVA: 0x0000CE19 File Offset: 0x0000B019
			public FileDescriptorProto.Builder ClearMessageType()
			{
				this.PrepareBuilder();
				this.result.messageType_.Clear();
				return this;
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x06000507 RID: 1287 RVA: 0x0000CE33 File Offset: 0x0000B033
			public IPopsicleList<EnumDescriptorProto> EnumTypeList
			{
				get
				{
					return this.PrepareBuilder().enumType_;
				}
			}

			// Token: 0x1700012A RID: 298
			// (get) Token: 0x06000508 RID: 1288 RVA: 0x0000CE40 File Offset: 0x0000B040
			public int EnumTypeCount
			{
				get
				{
					return this.result.EnumTypeCount;
				}
			}

			// Token: 0x06000509 RID: 1289 RVA: 0x0000CE4D File Offset: 0x0000B04D
			public EnumDescriptorProto GetEnumType(int index)
			{
				return this.result.GetEnumType(index);
			}

			// Token: 0x0600050A RID: 1290 RVA: 0x0000CE5B File Offset: 0x0000B05B
			public FileDescriptorProto.Builder SetEnumType(int index, EnumDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.enumType_[index] = value;
				return this;
			}

			// Token: 0x0600050B RID: 1291 RVA: 0x0000CE82 File Offset: 0x0000B082
			public FileDescriptorProto.Builder SetEnumType(int index, EnumDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.enumType_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x0600050C RID: 1292 RVA: 0x0000CEAE File Offset: 0x0000B0AE
			public FileDescriptorProto.Builder AddEnumType(EnumDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.enumType_.Add(value);
				return this;
			}

			// Token: 0x0600050D RID: 1293 RVA: 0x0000CED4 File Offset: 0x0000B0D4
			public FileDescriptorProto.Builder AddEnumType(EnumDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.enumType_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x0600050E RID: 1294 RVA: 0x0000CEFF File Offset: 0x0000B0FF
			public FileDescriptorProto.Builder AddRangeEnumType(IEnumerable<EnumDescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.enumType_.Add(values);
				return this;
			}

			// Token: 0x0600050F RID: 1295 RVA: 0x0000CF1A File Offset: 0x0000B11A
			public FileDescriptorProto.Builder ClearEnumType()
			{
				this.PrepareBuilder();
				this.result.enumType_.Clear();
				return this;
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x06000510 RID: 1296 RVA: 0x0000CF34 File Offset: 0x0000B134
			public IPopsicleList<ServiceDescriptorProto> ServiceList
			{
				get
				{
					return this.PrepareBuilder().service_;
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x06000511 RID: 1297 RVA: 0x0000CF41 File Offset: 0x0000B141
			public int ServiceCount
			{
				get
				{
					return this.result.ServiceCount;
				}
			}

			// Token: 0x06000512 RID: 1298 RVA: 0x0000CF4E File Offset: 0x0000B14E
			public ServiceDescriptorProto GetService(int index)
			{
				return this.result.GetService(index);
			}

			// Token: 0x06000513 RID: 1299 RVA: 0x0000CF5C File Offset: 0x0000B15C
			public FileDescriptorProto.Builder SetService(int index, ServiceDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.service_[index] = value;
				return this;
			}

			// Token: 0x06000514 RID: 1300 RVA: 0x0000CF83 File Offset: 0x0000B183
			public FileDescriptorProto.Builder SetService(int index, ServiceDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.service_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x06000515 RID: 1301 RVA: 0x0000CFAF File Offset: 0x0000B1AF
			public FileDescriptorProto.Builder AddService(ServiceDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.service_.Add(value);
				return this;
			}

			// Token: 0x06000516 RID: 1302 RVA: 0x0000CFD5 File Offset: 0x0000B1D5
			public FileDescriptorProto.Builder AddService(ServiceDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.service_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x06000517 RID: 1303 RVA: 0x0000D000 File Offset: 0x0000B200
			public FileDescriptorProto.Builder AddRangeService(IEnumerable<ServiceDescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.service_.Add(values);
				return this;
			}

			// Token: 0x06000518 RID: 1304 RVA: 0x0000D01B File Offset: 0x0000B21B
			public FileDescriptorProto.Builder ClearService()
			{
				this.PrepareBuilder();
				this.result.service_.Clear();
				return this;
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x06000519 RID: 1305 RVA: 0x0000D035 File Offset: 0x0000B235
			public IPopsicleList<FieldDescriptorProto> ExtensionList
			{
				get
				{
					return this.PrepareBuilder().extension_;
				}
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x0600051A RID: 1306 RVA: 0x0000D042 File Offset: 0x0000B242
			public int ExtensionCount
			{
				get
				{
					return this.result.ExtensionCount;
				}
			}

			// Token: 0x0600051B RID: 1307 RVA: 0x0000D04F File Offset: 0x0000B24F
			public FieldDescriptorProto GetExtension(int index)
			{
				return this.result.GetExtension(index);
			}

			// Token: 0x0600051C RID: 1308 RVA: 0x0000D05D File Offset: 0x0000B25D
			public FileDescriptorProto.Builder SetExtension(int index, FieldDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.extension_[index] = value;
				return this;
			}

			// Token: 0x0600051D RID: 1309 RVA: 0x0000D084 File Offset: 0x0000B284
			public FileDescriptorProto.Builder SetExtension(int index, FieldDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.extension_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x0600051E RID: 1310 RVA: 0x0000D0B0 File Offset: 0x0000B2B0
			public FileDescriptorProto.Builder AddExtension(FieldDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.extension_.Add(value);
				return this;
			}

			// Token: 0x0600051F RID: 1311 RVA: 0x0000D0D6 File Offset: 0x0000B2D6
			public FileDescriptorProto.Builder AddExtension(FieldDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.extension_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x06000520 RID: 1312 RVA: 0x0000D101 File Offset: 0x0000B301
			public FileDescriptorProto.Builder AddRangeExtension(IEnumerable<FieldDescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.extension_.Add(values);
				return this;
			}

			// Token: 0x06000521 RID: 1313 RVA: 0x0000D11C File Offset: 0x0000B31C
			public FileDescriptorProto.Builder ClearExtension()
			{
				this.PrepareBuilder();
				this.result.extension_.Clear();
				return this;
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x06000522 RID: 1314 RVA: 0x0000D136 File Offset: 0x0000B336
			public bool HasOptions
			{
				get
				{
					return this.result.hasOptions;
				}
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x06000523 RID: 1315 RVA: 0x0000D143 File Offset: 0x0000B343
			// (set) Token: 0x06000524 RID: 1316 RVA: 0x0000D150 File Offset: 0x0000B350
			public FileOptions Options
			{
				get
				{
					return this.result.Options;
				}
				set
				{
					this.SetOptions(value);
				}
			}

			// Token: 0x06000525 RID: 1317 RVA: 0x0000D15A File Offset: 0x0000B35A
			public FileDescriptorProto.Builder SetOptions(FileOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = value;
				return this;
			}

			// Token: 0x06000526 RID: 1318 RVA: 0x0000D187 File Offset: 0x0000B387
			public FileDescriptorProto.Builder SetOptions(FileOptions.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = builderForValue.Build();
				return this;
			}

			// Token: 0x06000527 RID: 1319 RVA: 0x0000D1BC File Offset: 0x0000B3BC
			public FileDescriptorProto.Builder MergeOptions(FileOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				if (this.result.hasOptions && this.result.options_ != FileOptions.DefaultInstance)
				{
					this.result.options_ = FileOptions.CreateBuilder(this.result.options_).MergeFrom(value).BuildPartial();
				}
				else
				{
					this.result.options_ = value;
				}
				this.result.hasOptions = true;
				return this;
			}

			// Token: 0x06000528 RID: 1320 RVA: 0x0000D23B File Offset: 0x0000B43B
			public FileDescriptorProto.Builder ClearOptions()
			{
				this.PrepareBuilder();
				this.result.hasOptions = false;
				this.result.options_ = null;
				return this;
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x06000529 RID: 1321 RVA: 0x0000D25D File Offset: 0x0000B45D
			public bool HasSourceCodeInfo
			{
				get
				{
					return this.result.hasSourceCodeInfo;
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x0600052A RID: 1322 RVA: 0x0000D26A File Offset: 0x0000B46A
			// (set) Token: 0x0600052B RID: 1323 RVA: 0x0000D277 File Offset: 0x0000B477
			public SourceCodeInfo SourceCodeInfo
			{
				get
				{
					return this.result.SourceCodeInfo;
				}
				set
				{
					this.SetSourceCodeInfo(value);
				}
			}

			// Token: 0x0600052C RID: 1324 RVA: 0x0000D281 File Offset: 0x0000B481
			public FileDescriptorProto.Builder SetSourceCodeInfo(SourceCodeInfo value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasSourceCodeInfo = true;
				this.result.sourceCodeInfo_ = value;
				return this;
			}

			// Token: 0x0600052D RID: 1325 RVA: 0x0000D2AE File Offset: 0x0000B4AE
			public FileDescriptorProto.Builder SetSourceCodeInfo(SourceCodeInfo.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.hasSourceCodeInfo = true;
				this.result.sourceCodeInfo_ = builderForValue.Build();
				return this;
			}

			// Token: 0x0600052E RID: 1326 RVA: 0x0000D2E0 File Offset: 0x0000B4E0
			public FileDescriptorProto.Builder MergeSourceCodeInfo(SourceCodeInfo value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				if (this.result.hasSourceCodeInfo && this.result.sourceCodeInfo_ != SourceCodeInfo.DefaultInstance)
				{
					this.result.sourceCodeInfo_ = SourceCodeInfo.CreateBuilder(this.result.sourceCodeInfo_).MergeFrom(value).BuildPartial();
				}
				else
				{
					this.result.sourceCodeInfo_ = value;
				}
				this.result.hasSourceCodeInfo = true;
				return this;
			}

			// Token: 0x0600052F RID: 1327 RVA: 0x0000D35F File Offset: 0x0000B55F
			public FileDescriptorProto.Builder ClearSourceCodeInfo()
			{
				this.PrepareBuilder();
				this.result.hasSourceCodeInfo = false;
				this.result.sourceCodeInfo_ = null;
				return this;
			}

			// Token: 0x040000EC RID: 236
			private bool resultIsReadOnly;

			// Token: 0x040000ED RID: 237
			private FileDescriptorProto result;
		}
	}
}
