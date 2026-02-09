using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x02000039 RID: 57
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	public sealed class CSharpFileOptions : GeneratedMessage<CSharpFileOptions, CSharpFileOptions.Builder>
	{
		// Token: 0x06000356 RID: 854 RVA: 0x00009148 File Offset: 0x00007348
		private CSharpFileOptions()
		{
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000357 RID: 855 RVA: 0x000091AE File Offset: 0x000073AE
		public static CSharpFileOptions DefaultInstance
		{
			get
			{
				return CSharpFileOptions.defaultInstance;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000358 RID: 856 RVA: 0x000091B5 File Offset: 0x000073B5
		public override CSharpFileOptions DefaultInstanceForType
		{
			get
			{
				return CSharpFileOptions.DefaultInstance;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000359 RID: 857 RVA: 0x000091BC File Offset: 0x000073BC
		protected override CSharpFileOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600035A RID: 858 RVA: 0x000091BF File Offset: 0x000073BF
		public static MessageDescriptor Descriptor
		{
			get
			{
				return CSharpOptions.internal__static_google_protobuf_CSharpFileOptions__Descriptor;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600035B RID: 859 RVA: 0x000091C6 File Offset: 0x000073C6
		protected override FieldAccessorTable<CSharpFileOptions, CSharpFileOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return CSharpOptions.internal__static_google_protobuf_CSharpFileOptions__FieldAccessorTable;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600035C RID: 860 RVA: 0x000091CD File Offset: 0x000073CD
		public bool HasNamespace
		{
			get
			{
				return this.hasNamespace;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600035D RID: 861 RVA: 0x000091D5 File Offset: 0x000073D5
		public string Namespace
		{
			get
			{
				return this.namespace_;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600035E RID: 862 RVA: 0x000091DD File Offset: 0x000073DD
		public bool HasUmbrellaClassname
		{
			get
			{
				return this.hasUmbrellaClassname;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600035F RID: 863 RVA: 0x000091E5 File Offset: 0x000073E5
		public string UmbrellaClassname
		{
			get
			{
				return this.umbrellaClassname_;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000360 RID: 864 RVA: 0x000091ED File Offset: 0x000073ED
		public bool HasPublicClasses
		{
			get
			{
				return this.hasPublicClasses;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000361 RID: 865 RVA: 0x000091F5 File Offset: 0x000073F5
		public bool PublicClasses
		{
			get
			{
				return this.publicClasses_;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000362 RID: 866 RVA: 0x000091FD File Offset: 0x000073FD
		public bool HasMultipleFiles
		{
			get
			{
				return this.hasMultipleFiles;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00009205 File Offset: 0x00007405
		public bool MultipleFiles
		{
			get
			{
				return this.multipleFiles_;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0000920D File Offset: 0x0000740D
		public bool HasNestClasses
		{
			get
			{
				return this.hasNestClasses;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00009215 File Offset: 0x00007415
		public bool NestClasses
		{
			get
			{
				return this.nestClasses_;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000921D File Offset: 0x0000741D
		public bool HasCodeContracts
		{
			get
			{
				return this.hasCodeContracts;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00009225 File Offset: 0x00007425
		public bool CodeContracts
		{
			get
			{
				return this.codeContracts_;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000922D File Offset: 0x0000742D
		public bool HasExpandNamespaceDirectories
		{
			get
			{
				return this.hasExpandNamespaceDirectories;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000369 RID: 873 RVA: 0x00009235 File Offset: 0x00007435
		public bool ExpandNamespaceDirectories
		{
			get
			{
				return this.expandNamespaceDirectories_;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000923D File Offset: 0x0000743D
		public bool HasClsCompliance
		{
			get
			{
				return this.hasClsCompliance;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00009245 File Offset: 0x00007445
		public bool ClsCompliance
		{
			get
			{
				return this.clsCompliance_;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000924D File Offset: 0x0000744D
		public bool HasAddSerializable
		{
			get
			{
				return this.hasAddSerializable;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00009255 File Offset: 0x00007455
		public bool AddSerializable
		{
			get
			{
				return this.addSerializable_;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000925D File Offset: 0x0000745D
		public bool HasGeneratePrivateCtor
		{
			get
			{
				return this.hasGeneratePrivateCtor;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00009265 File Offset: 0x00007465
		public bool GeneratePrivateCtor
		{
			get
			{
				return this.generatePrivateCtor_;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000926D File Offset: 0x0000746D
		public bool HasFileExtension
		{
			get
			{
				return this.hasFileExtension;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00009275 File Offset: 0x00007475
		public string FileExtension
		{
			get
			{
				return this.fileExtension_;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000927D File Offset: 0x0000747D
		public bool HasUmbrellaNamespace
		{
			get
			{
				return this.hasUmbrellaNamespace;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00009285 File Offset: 0x00007485
		public string UmbrellaNamespace
		{
			get
			{
				return this.umbrellaNamespace_;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000928D File Offset: 0x0000748D
		public bool HasOutputDirectory
		{
			get
			{
				return this.hasOutputDirectory;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00009295 File Offset: 0x00007495
		public string OutputDirectory
		{
			get
			{
				return this.outputDirectory_;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000929D File Offset: 0x0000749D
		public bool HasIgnoreGoogleProtobuf
		{
			get
			{
				return this.hasIgnoreGoogleProtobuf;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000377 RID: 887 RVA: 0x000092A5 File Offset: 0x000074A5
		public bool IgnoreGoogleProtobuf
		{
			get
			{
				return this.ignoreGoogleProtobuf_;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000092AD File Offset: 0x000074AD
		public bool HasServiceGeneratorType
		{
			get
			{
				return this.hasServiceGeneratorType;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000379 RID: 889 RVA: 0x000092B5 File Offset: 0x000074B5
		public CSharpServiceType ServiceGeneratorType
		{
			get
			{
				return this.serviceGeneratorType_;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000092BD File Offset: 0x000074BD
		public override bool IsInitialized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x000092C0 File Offset: 0x000074C0
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] cSharpFileOptionsFieldNames = CSharpFileOptions._cSharpFileOptionsFieldNames;
			if (this.hasNamespace)
			{
				output.WriteString(1, cSharpFileOptionsFieldNames[8], this.Namespace);
			}
			if (this.hasUmbrellaClassname)
			{
				output.WriteString(2, cSharpFileOptionsFieldNames[13], this.UmbrellaClassname);
			}
			if (this.hasPublicClasses)
			{
				output.WriteBool(3, cSharpFileOptionsFieldNames[11], this.PublicClasses);
			}
			if (this.hasMultipleFiles)
			{
				output.WriteBool(4, cSharpFileOptionsFieldNames[7], this.MultipleFiles);
			}
			if (this.hasNestClasses)
			{
				output.WriteBool(5, cSharpFileOptionsFieldNames[9], this.NestClasses);
			}
			if (this.hasCodeContracts)
			{
				output.WriteBool(6, cSharpFileOptionsFieldNames[2], this.CodeContracts);
			}
			if (this.hasExpandNamespaceDirectories)
			{
				output.WriteBool(7, cSharpFileOptionsFieldNames[3], this.ExpandNamespaceDirectories);
			}
			if (this.hasClsCompliance)
			{
				output.WriteBool(8, cSharpFileOptionsFieldNames[1], this.ClsCompliance);
			}
			if (this.hasAddSerializable)
			{
				output.WriteBool(9, cSharpFileOptionsFieldNames[0], this.AddSerializable);
			}
			if (this.hasGeneratePrivateCtor)
			{
				output.WriteBool(10, cSharpFileOptionsFieldNames[5], this.GeneratePrivateCtor);
			}
			if (this.hasFileExtension)
			{
				output.WriteString(221, cSharpFileOptionsFieldNames[4], this.FileExtension);
			}
			if (this.hasUmbrellaNamespace)
			{
				output.WriteString(222, cSharpFileOptionsFieldNames[14], this.UmbrellaNamespace);
			}
			if (this.hasOutputDirectory)
			{
				output.WriteString(223, cSharpFileOptionsFieldNames[10], this.OutputDirectory);
			}
			if (this.hasIgnoreGoogleProtobuf)
			{
				output.WriteBool(224, cSharpFileOptionsFieldNames[6], this.IgnoreGoogleProtobuf);
			}
			if (this.hasServiceGeneratorType)
			{
				output.WriteEnum(225, cSharpFileOptionsFieldNames[12], (int)this.ServiceGeneratorType, this.ServiceGeneratorType);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00009478 File Offset: 0x00007678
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
				if (this.hasNamespace)
				{
					num += CodedOutputStream.ComputeStringSize(1, this.Namespace);
				}
				if (this.hasUmbrellaClassname)
				{
					num += CodedOutputStream.ComputeStringSize(2, this.UmbrellaClassname);
				}
				if (this.hasPublicClasses)
				{
					num += CodedOutputStream.ComputeBoolSize(3, this.PublicClasses);
				}
				if (this.hasMultipleFiles)
				{
					num += CodedOutputStream.ComputeBoolSize(4, this.MultipleFiles);
				}
				if (this.hasNestClasses)
				{
					num += CodedOutputStream.ComputeBoolSize(5, this.NestClasses);
				}
				if (this.hasCodeContracts)
				{
					num += CodedOutputStream.ComputeBoolSize(6, this.CodeContracts);
				}
				if (this.hasExpandNamespaceDirectories)
				{
					num += CodedOutputStream.ComputeBoolSize(7, this.ExpandNamespaceDirectories);
				}
				if (this.hasClsCompliance)
				{
					num += CodedOutputStream.ComputeBoolSize(8, this.ClsCompliance);
				}
				if (this.hasAddSerializable)
				{
					num += CodedOutputStream.ComputeBoolSize(9, this.AddSerializable);
				}
				if (this.hasGeneratePrivateCtor)
				{
					num += CodedOutputStream.ComputeBoolSize(10, this.GeneratePrivateCtor);
				}
				if (this.hasFileExtension)
				{
					num += CodedOutputStream.ComputeStringSize(221, this.FileExtension);
				}
				if (this.hasUmbrellaNamespace)
				{
					num += CodedOutputStream.ComputeStringSize(222, this.UmbrellaNamespace);
				}
				if (this.hasOutputDirectory)
				{
					num += CodedOutputStream.ComputeStringSize(223, this.OutputDirectory);
				}
				if (this.hasIgnoreGoogleProtobuf)
				{
					num += CodedOutputStream.ComputeBoolSize(224, this.IgnoreGoogleProtobuf);
				}
				if (this.hasServiceGeneratorType)
				{
					num += CodedOutputStream.ComputeEnumSize(225, (int)this.ServiceGeneratorType);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00009619 File Offset: 0x00007819
		public static CSharpFileOptions ParseFrom(ByteString data)
		{
			return CSharpFileOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000962B File Offset: 0x0000782B
		public static CSharpFileOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return CSharpFileOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000963E File Offset: 0x0000783E
		public static CSharpFileOptions ParseFrom(byte[] data)
		{
			return CSharpFileOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00009650 File Offset: 0x00007850
		public static CSharpFileOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return CSharpFileOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00009663 File Offset: 0x00007863
		public static CSharpFileOptions ParseFrom(Stream input)
		{
			return CSharpFileOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00009675 File Offset: 0x00007875
		public static CSharpFileOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpFileOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00009688 File Offset: 0x00007888
		public static CSharpFileOptions ParseDelimitedFrom(Stream input)
		{
			return CSharpFileOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000969A File Offset: 0x0000789A
		public static CSharpFileOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpFileOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000096AD File Offset: 0x000078AD
		public static CSharpFileOptions ParseFrom(ICodedInputStream input)
		{
			return CSharpFileOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000096BF File Offset: 0x000078BF
		public static CSharpFileOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return CSharpFileOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000096D2 File Offset: 0x000078D2
		private CSharpFileOptions MakeReadOnly()
		{
			return this;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000096D5 File Offset: 0x000078D5
		public static CSharpFileOptions.Builder CreateBuilder()
		{
			return new CSharpFileOptions.Builder();
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000096DC File Offset: 0x000078DC
		public override CSharpFileOptions.Builder ToBuilder()
		{
			return CSharpFileOptions.CreateBuilder(this);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000096E4 File Offset: 0x000078E4
		public override CSharpFileOptions.Builder CreateBuilderForType()
		{
			return new CSharpFileOptions.Builder();
		}

		// Token: 0x0600038B RID: 907 RVA: 0x000096EB File Offset: 0x000078EB
		public static CSharpFileOptions.Builder CreateBuilder(CSharpFileOptions prototype)
		{
			return new CSharpFileOptions.Builder(prototype);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00009734 File Offset: 0x00007934
		static CSharpFileOptions()
		{
			object.ReferenceEquals(CSharpOptions.Descriptor, null);
		}

		// Token: 0x04000052 RID: 82
		public const int NamespaceFieldNumber = 1;

		// Token: 0x04000053 RID: 83
		public const int UmbrellaClassnameFieldNumber = 2;

		// Token: 0x04000054 RID: 84
		public const int PublicClassesFieldNumber = 3;

		// Token: 0x04000055 RID: 85
		public const int MultipleFilesFieldNumber = 4;

		// Token: 0x04000056 RID: 86
		public const int NestClassesFieldNumber = 5;

		// Token: 0x04000057 RID: 87
		public const int CodeContractsFieldNumber = 6;

		// Token: 0x04000058 RID: 88
		public const int ExpandNamespaceDirectoriesFieldNumber = 7;

		// Token: 0x04000059 RID: 89
		public const int ClsComplianceFieldNumber = 8;

		// Token: 0x0400005A RID: 90
		public const int AddSerializableFieldNumber = 9;

		// Token: 0x0400005B RID: 91
		public const int GeneratePrivateCtorFieldNumber = 10;

		// Token: 0x0400005C RID: 92
		public const int FileExtensionFieldNumber = 221;

		// Token: 0x0400005D RID: 93
		public const int UmbrellaNamespaceFieldNumber = 222;

		// Token: 0x0400005E RID: 94
		public const int OutputDirectoryFieldNumber = 223;

		// Token: 0x0400005F RID: 95
		public const int IgnoreGoogleProtobufFieldNumber = 224;

		// Token: 0x04000060 RID: 96
		public const int ServiceGeneratorTypeFieldNumber = 225;

		// Token: 0x04000061 RID: 97
		private static readonly CSharpFileOptions defaultInstance = new CSharpFileOptions().MakeReadOnly();

		// Token: 0x04000062 RID: 98
		private static readonly string[] _cSharpFileOptionsFieldNames = new string[]
		{
			"add_serializable",
			"cls_compliance",
			"code_contracts",
			"expand_namespace_directories",
			"file_extension",
			"generate_private_ctor",
			"ignore_google_protobuf",
			"multiple_files",
			"namespace",
			"nest_classes",
			"output_directory",
			"public_classes",
			"service_generator_type",
			"umbrella_classname",
			"umbrella_namespace"
		};

		// Token: 0x04000063 RID: 99
		private static readonly uint[] _cSharpFileOptionsFieldTags = new uint[]
		{
			72U,
			64U,
			48U,
			56U,
			1770U,
			80U,
			1792U,
			32U,
			10U,
			40U,
			1786U,
			24U,
			1800U,
			18U,
			1778U
		};

		// Token: 0x04000064 RID: 100
		private bool hasNamespace;

		// Token: 0x04000065 RID: 101
		private string namespace_ = "";

		// Token: 0x04000066 RID: 102
		private bool hasUmbrellaClassname;

		// Token: 0x04000067 RID: 103
		private string umbrellaClassname_ = "";

		// Token: 0x04000068 RID: 104
		private bool hasPublicClasses;

		// Token: 0x04000069 RID: 105
		private bool publicClasses_ = true;

		// Token: 0x0400006A RID: 106
		private bool hasMultipleFiles;

		// Token: 0x0400006B RID: 107
		private bool multipleFiles_;

		// Token: 0x0400006C RID: 108
		private bool hasNestClasses;

		// Token: 0x0400006D RID: 109
		private bool nestClasses_;

		// Token: 0x0400006E RID: 110
		private bool hasCodeContracts;

		// Token: 0x0400006F RID: 111
		private bool codeContracts_;

		// Token: 0x04000070 RID: 112
		private bool hasExpandNamespaceDirectories;

		// Token: 0x04000071 RID: 113
		private bool expandNamespaceDirectories_;

		// Token: 0x04000072 RID: 114
		private bool hasClsCompliance;

		// Token: 0x04000073 RID: 115
		private bool clsCompliance_ = true;

		// Token: 0x04000074 RID: 116
		private bool hasAddSerializable;

		// Token: 0x04000075 RID: 117
		private bool addSerializable_;

		// Token: 0x04000076 RID: 118
		private bool hasGeneratePrivateCtor;

		// Token: 0x04000077 RID: 119
		private bool generatePrivateCtor_ = true;

		// Token: 0x04000078 RID: 120
		private bool hasFileExtension;

		// Token: 0x04000079 RID: 121
		private string fileExtension_ = ".cs";

		// Token: 0x0400007A RID: 122
		private bool hasUmbrellaNamespace;

		// Token: 0x0400007B RID: 123
		private string umbrellaNamespace_ = "";

		// Token: 0x0400007C RID: 124
		private bool hasOutputDirectory;

		// Token: 0x0400007D RID: 125
		private string outputDirectory_ = ".";

		// Token: 0x0400007E RID: 126
		private bool hasIgnoreGoogleProtobuf;

		// Token: 0x0400007F RID: 127
		private bool ignoreGoogleProtobuf_;

		// Token: 0x04000080 RID: 128
		private bool hasServiceGeneratorType;

		// Token: 0x04000081 RID: 129
		private CSharpServiceType serviceGeneratorType_;

		// Token: 0x04000082 RID: 130
		private int memoizedSerializedSize = -1;

		// Token: 0x0200003A RID: 58
		[CompilerGenerated]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		public sealed class Builder : GeneratedBuilder<CSharpFileOptions, CSharpFileOptions.Builder>
		{
			// Token: 0x1700009D RID: 157
			// (get) Token: 0x0600038D RID: 909 RVA: 0x000097FF File Offset: 0x000079FF
			protected override CSharpFileOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x0600038E RID: 910 RVA: 0x00009802 File Offset: 0x00007A02
			public Builder()
			{
				this.result = CSharpFileOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x0600038F RID: 911 RVA: 0x0000981C File Offset: 0x00007A1C
			internal Builder(CSharpFileOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000390 RID: 912 RVA: 0x00009834 File Offset: 0x00007A34
			private CSharpFileOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					CSharpFileOptions other = this.result;
					this.result = new CSharpFileOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000391 RID: 913 RVA: 0x00009870 File Offset: 0x00007A70
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x06000392 RID: 914 RVA: 0x0000987D File Offset: 0x00007A7D
			protected override CSharpFileOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000393 RID: 915 RVA: 0x00009885 File Offset: 0x00007A85
			public override CSharpFileOptions.Builder Clear()
			{
				this.result = CSharpFileOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x06000394 RID: 916 RVA: 0x0000989A File Offset: 0x00007A9A
			public override CSharpFileOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new CSharpFileOptions.Builder(this.result);
				}
				return new CSharpFileOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x06000395 RID: 917 RVA: 0x000098C0 File Offset: 0x00007AC0
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return CSharpFileOptions.Descriptor;
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x06000396 RID: 918 RVA: 0x000098C7 File Offset: 0x00007AC7
			public override CSharpFileOptions DefaultInstanceForType
			{
				get
				{
					return CSharpFileOptions.DefaultInstance;
				}
			}

			// Token: 0x06000397 RID: 919 RVA: 0x000098CE File Offset: 0x00007ACE
			public override CSharpFileOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x06000398 RID: 920 RVA: 0x000098F1 File Offset: 0x00007AF1
			public override CSharpFileOptions.Builder MergeFrom(IMessage other)
			{
				if (other is CSharpFileOptions)
				{
					return this.MergeFrom((CSharpFileOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x06000399 RID: 921 RVA: 0x00009914 File Offset: 0x00007B14
			public override CSharpFileOptions.Builder MergeFrom(CSharpFileOptions other)
			{
				if (other == CSharpFileOptions.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasNamespace)
				{
					this.Namespace = other.Namespace;
				}
				if (other.HasUmbrellaClassname)
				{
					this.UmbrellaClassname = other.UmbrellaClassname;
				}
				if (other.HasPublicClasses)
				{
					this.PublicClasses = other.PublicClasses;
				}
				if (other.HasMultipleFiles)
				{
					this.MultipleFiles = other.MultipleFiles;
				}
				if (other.HasNestClasses)
				{
					this.NestClasses = other.NestClasses;
				}
				if (other.HasCodeContracts)
				{
					this.CodeContracts = other.CodeContracts;
				}
				if (other.HasExpandNamespaceDirectories)
				{
					this.ExpandNamespaceDirectories = other.ExpandNamespaceDirectories;
				}
				if (other.HasClsCompliance)
				{
					this.ClsCompliance = other.ClsCompliance;
				}
				if (other.HasAddSerializable)
				{
					this.AddSerializable = other.AddSerializable;
				}
				if (other.HasGeneratePrivateCtor)
				{
					this.GeneratePrivateCtor = other.GeneratePrivateCtor;
				}
				if (other.HasFileExtension)
				{
					this.FileExtension = other.FileExtension;
				}
				if (other.HasUmbrellaNamespace)
				{
					this.UmbrellaNamespace = other.UmbrellaNamespace;
				}
				if (other.HasOutputDirectory)
				{
					this.OutputDirectory = other.OutputDirectory;
				}
				if (other.HasIgnoreGoogleProtobuf)
				{
					this.IgnoreGoogleProtobuf = other.IgnoreGoogleProtobuf;
				}
				if (other.HasServiceGeneratorType)
				{
					this.ServiceGeneratorType = other.ServiceGeneratorType;
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x0600039A RID: 922 RVA: 0x00009A6C File Offset: 0x00007C6C
			public override CSharpFileOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x0600039B RID: 923 RVA: 0x00009A7C File Offset: 0x00007C7C
			public override CSharpFileOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(CSharpFileOptions._cSharpFileOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = CSharpFileOptions._cSharpFileOptionsFieldTags[num2];
					}
					uint num3 = num;
					if (num3 <= 56U)
					{
						if (num3 <= 24U)
						{
							if (num3 <= 10U)
							{
								if (num3 == 0U)
								{
									throw InvalidProtocolBufferException.InvalidTag();
								}
								if (num3 == 10U)
								{
									this.result.hasNamespace = input.ReadString(ref this.result.namespace_);
									continue;
								}
							}
							else
							{
								if (num3 == 18U)
								{
									this.result.hasUmbrellaClassname = input.ReadString(ref this.result.umbrellaClassname_);
									continue;
								}
								if (num3 == 24U)
								{
									this.result.hasPublicClasses = input.ReadBool(ref this.result.publicClasses_);
									continue;
								}
							}
						}
						else if (num3 <= 40U)
						{
							if (num3 == 32U)
							{
								this.result.hasMultipleFiles = input.ReadBool(ref this.result.multipleFiles_);
								continue;
							}
							if (num3 == 40U)
							{
								this.result.hasNestClasses = input.ReadBool(ref this.result.nestClasses_);
								continue;
							}
						}
						else
						{
							if (num3 == 48U)
							{
								this.result.hasCodeContracts = input.ReadBool(ref this.result.codeContracts_);
								continue;
							}
							if (num3 == 56U)
							{
								this.result.hasExpandNamespaceDirectories = input.ReadBool(ref this.result.expandNamespaceDirectories_);
								continue;
							}
						}
					}
					else if (num3 <= 1770U)
					{
						if (num3 <= 72U)
						{
							if (num3 == 64U)
							{
								this.result.hasClsCompliance = input.ReadBool(ref this.result.clsCompliance_);
								continue;
							}
							if (num3 == 72U)
							{
								this.result.hasAddSerializable = input.ReadBool(ref this.result.addSerializable_);
								continue;
							}
						}
						else
						{
							if (num3 == 80U)
							{
								this.result.hasGeneratePrivateCtor = input.ReadBool(ref this.result.generatePrivateCtor_);
								continue;
							}
							if (num3 == 1770U)
							{
								this.result.hasFileExtension = input.ReadString(ref this.result.fileExtension_);
								continue;
							}
						}
					}
					else if (num3 <= 1786U)
					{
						if (num3 == 1778U)
						{
							this.result.hasUmbrellaNamespace = input.ReadString(ref this.result.umbrellaNamespace_);
							continue;
						}
						if (num3 == 1786U)
						{
							this.result.hasOutputDirectory = input.ReadString(ref this.result.outputDirectory_);
							continue;
						}
					}
					else
					{
						if (num3 == 1792U)
						{
							this.result.hasIgnoreGoogleProtobuf = input.ReadBool(ref this.result.ignoreGoogleProtobuf_);
							continue;
						}
						if (num3 == 1800U)
						{
							object obj;
							if (input.ReadEnum<CSharpServiceType>(ref this.result.serviceGeneratorType_, out obj))
							{
								this.result.hasServiceGeneratorType = true;
								continue;
							}
							if (obj is int)
							{
								if (builder == null)
								{
									builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
								}
								builder.MergeVarintField(225, (ulong)((long)((int)obj)));
								continue;
							}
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

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x0600039C RID: 924 RVA: 0x00009E3B File Offset: 0x0000803B
			public bool HasNamespace
			{
				get
				{
					return this.result.hasNamespace;
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x0600039D RID: 925 RVA: 0x00009E48 File Offset: 0x00008048
			// (set) Token: 0x0600039E RID: 926 RVA: 0x00009E55 File Offset: 0x00008055
			public string Namespace
			{
				get
				{
					return this.result.Namespace;
				}
				set
				{
					this.SetNamespace(value);
				}
			}

			// Token: 0x0600039F RID: 927 RVA: 0x00009E5F File Offset: 0x0000805F
			public CSharpFileOptions.Builder SetNamespace(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasNamespace = true;
				this.result.namespace_ = value;
				return this;
			}

			// Token: 0x060003A0 RID: 928 RVA: 0x00009E8C File Offset: 0x0000808C
			public CSharpFileOptions.Builder ClearNamespace()
			{
				this.PrepareBuilder();
				this.result.hasNamespace = false;
				this.result.namespace_ = "";
				return this;
			}

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x060003A1 RID: 929 RVA: 0x00009EB2 File Offset: 0x000080B2
			public bool HasUmbrellaClassname
			{
				get
				{
					return this.result.hasUmbrellaClassname;
				}
			}

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x060003A2 RID: 930 RVA: 0x00009EBF File Offset: 0x000080BF
			// (set) Token: 0x060003A3 RID: 931 RVA: 0x00009ECC File Offset: 0x000080CC
			public string UmbrellaClassname
			{
				get
				{
					return this.result.UmbrellaClassname;
				}
				set
				{
					this.SetUmbrellaClassname(value);
				}
			}

			// Token: 0x060003A4 RID: 932 RVA: 0x00009ED6 File Offset: 0x000080D6
			public CSharpFileOptions.Builder SetUmbrellaClassname(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasUmbrellaClassname = true;
				this.result.umbrellaClassname_ = value;
				return this;
			}

			// Token: 0x060003A5 RID: 933 RVA: 0x00009F03 File Offset: 0x00008103
			public CSharpFileOptions.Builder ClearUmbrellaClassname()
			{
				this.PrepareBuilder();
				this.result.hasUmbrellaClassname = false;
				this.result.umbrellaClassname_ = "";
				return this;
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x060003A6 RID: 934 RVA: 0x00009F29 File Offset: 0x00008129
			public bool HasPublicClasses
			{
				get
				{
					return this.result.hasPublicClasses;
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x060003A7 RID: 935 RVA: 0x00009F36 File Offset: 0x00008136
			// (set) Token: 0x060003A8 RID: 936 RVA: 0x00009F43 File Offset: 0x00008143
			public bool PublicClasses
			{
				get
				{
					return this.result.PublicClasses;
				}
				set
				{
					this.SetPublicClasses(value);
				}
			}

			// Token: 0x060003A9 RID: 937 RVA: 0x00009F4D File Offset: 0x0000814D
			public CSharpFileOptions.Builder SetPublicClasses(bool value)
			{
				this.PrepareBuilder();
				this.result.hasPublicClasses = true;
				this.result.publicClasses_ = value;
				return this;
			}

			// Token: 0x060003AA RID: 938 RVA: 0x00009F6F File Offset: 0x0000816F
			public CSharpFileOptions.Builder ClearPublicClasses()
			{
				this.PrepareBuilder();
				this.result.hasPublicClasses = false;
				this.result.publicClasses_ = true;
				return this;
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x060003AB RID: 939 RVA: 0x00009F91 File Offset: 0x00008191
			public bool HasMultipleFiles
			{
				get
				{
					return this.result.hasMultipleFiles;
				}
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x060003AC RID: 940 RVA: 0x00009F9E File Offset: 0x0000819E
			// (set) Token: 0x060003AD RID: 941 RVA: 0x00009FAB File Offset: 0x000081AB
			public bool MultipleFiles
			{
				get
				{
					return this.result.MultipleFiles;
				}
				set
				{
					this.SetMultipleFiles(value);
				}
			}

			// Token: 0x060003AE RID: 942 RVA: 0x00009FB5 File Offset: 0x000081B5
			public CSharpFileOptions.Builder SetMultipleFiles(bool value)
			{
				this.PrepareBuilder();
				this.result.hasMultipleFiles = true;
				this.result.multipleFiles_ = value;
				return this;
			}

			// Token: 0x060003AF RID: 943 RVA: 0x00009FD7 File Offset: 0x000081D7
			public CSharpFileOptions.Builder ClearMultipleFiles()
			{
				this.PrepareBuilder();
				this.result.hasMultipleFiles = false;
				this.result.multipleFiles_ = false;
				return this;
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x060003B0 RID: 944 RVA: 0x00009FF9 File Offset: 0x000081F9
			public bool HasNestClasses
			{
				get
				{
					return this.result.hasNestClasses;
				}
			}

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000A006 File Offset: 0x00008206
			// (set) Token: 0x060003B2 RID: 946 RVA: 0x0000A013 File Offset: 0x00008213
			public bool NestClasses
			{
				get
				{
					return this.result.NestClasses;
				}
				set
				{
					this.SetNestClasses(value);
				}
			}

			// Token: 0x060003B3 RID: 947 RVA: 0x0000A01D File Offset: 0x0000821D
			public CSharpFileOptions.Builder SetNestClasses(bool value)
			{
				this.PrepareBuilder();
				this.result.hasNestClasses = true;
				this.result.nestClasses_ = value;
				return this;
			}

			// Token: 0x060003B4 RID: 948 RVA: 0x0000A03F File Offset: 0x0000823F
			public CSharpFileOptions.Builder ClearNestClasses()
			{
				this.PrepareBuilder();
				this.result.hasNestClasses = false;
				this.result.nestClasses_ = false;
				return this;
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000A061 File Offset: 0x00008261
			public bool HasCodeContracts
			{
				get
				{
					return this.result.hasCodeContracts;
				}
			}

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000A06E File Offset: 0x0000826E
			// (set) Token: 0x060003B7 RID: 951 RVA: 0x0000A07B File Offset: 0x0000827B
			public bool CodeContracts
			{
				get
				{
					return this.result.CodeContracts;
				}
				set
				{
					this.SetCodeContracts(value);
				}
			}

			// Token: 0x060003B8 RID: 952 RVA: 0x0000A085 File Offset: 0x00008285
			public CSharpFileOptions.Builder SetCodeContracts(bool value)
			{
				this.PrepareBuilder();
				this.result.hasCodeContracts = true;
				this.result.codeContracts_ = value;
				return this;
			}

			// Token: 0x060003B9 RID: 953 RVA: 0x0000A0A7 File Offset: 0x000082A7
			public CSharpFileOptions.Builder ClearCodeContracts()
			{
				this.PrepareBuilder();
				this.result.hasCodeContracts = false;
				this.result.codeContracts_ = false;
				return this;
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x060003BA RID: 954 RVA: 0x0000A0C9 File Offset: 0x000082C9
			public bool HasExpandNamespaceDirectories
			{
				get
				{
					return this.result.hasExpandNamespaceDirectories;
				}
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060003BB RID: 955 RVA: 0x0000A0D6 File Offset: 0x000082D6
			// (set) Token: 0x060003BC RID: 956 RVA: 0x0000A0E3 File Offset: 0x000082E3
			public bool ExpandNamespaceDirectories
			{
				get
				{
					return this.result.ExpandNamespaceDirectories;
				}
				set
				{
					this.SetExpandNamespaceDirectories(value);
				}
			}

			// Token: 0x060003BD RID: 957 RVA: 0x0000A0ED File Offset: 0x000082ED
			public CSharpFileOptions.Builder SetExpandNamespaceDirectories(bool value)
			{
				this.PrepareBuilder();
				this.result.hasExpandNamespaceDirectories = true;
				this.result.expandNamespaceDirectories_ = value;
				return this;
			}

			// Token: 0x060003BE RID: 958 RVA: 0x0000A10F File Offset: 0x0000830F
			public CSharpFileOptions.Builder ClearExpandNamespaceDirectories()
			{
				this.PrepareBuilder();
				this.result.hasExpandNamespaceDirectories = false;
				this.result.expandNamespaceDirectories_ = false;
				return this;
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x060003BF RID: 959 RVA: 0x0000A131 File Offset: 0x00008331
			public bool HasClsCompliance
			{
				get
				{
					return this.result.hasClsCompliance;
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000A13E File Offset: 0x0000833E
			// (set) Token: 0x060003C1 RID: 961 RVA: 0x0000A14B File Offset: 0x0000834B
			public bool ClsCompliance
			{
				get
				{
					return this.result.ClsCompliance;
				}
				set
				{
					this.SetClsCompliance(value);
				}
			}

			// Token: 0x060003C2 RID: 962 RVA: 0x0000A155 File Offset: 0x00008355
			public CSharpFileOptions.Builder SetClsCompliance(bool value)
			{
				this.PrepareBuilder();
				this.result.hasClsCompliance = true;
				this.result.clsCompliance_ = value;
				return this;
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x0000A177 File Offset: 0x00008377
			public CSharpFileOptions.Builder ClearClsCompliance()
			{
				this.PrepareBuilder();
				this.result.hasClsCompliance = false;
				this.result.clsCompliance_ = true;
				return this;
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000A199 File Offset: 0x00008399
			public bool HasAddSerializable
			{
				get
				{
					return this.result.hasAddSerializable;
				}
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000A1A6 File Offset: 0x000083A6
			// (set) Token: 0x060003C6 RID: 966 RVA: 0x0000A1B3 File Offset: 0x000083B3
			public bool AddSerializable
			{
				get
				{
					return this.result.AddSerializable;
				}
				set
				{
					this.SetAddSerializable(value);
				}
			}

			// Token: 0x060003C7 RID: 967 RVA: 0x0000A1BD File Offset: 0x000083BD
			public CSharpFileOptions.Builder SetAddSerializable(bool value)
			{
				this.PrepareBuilder();
				this.result.hasAddSerializable = true;
				this.result.addSerializable_ = value;
				return this;
			}

			// Token: 0x060003C8 RID: 968 RVA: 0x0000A1DF File Offset: 0x000083DF
			public CSharpFileOptions.Builder ClearAddSerializable()
			{
				this.PrepareBuilder();
				this.result.hasAddSerializable = false;
				this.result.addSerializable_ = false;
				return this;
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000A201 File Offset: 0x00008401
			public bool HasGeneratePrivateCtor
			{
				get
				{
					return this.result.hasGeneratePrivateCtor;
				}
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x060003CA RID: 970 RVA: 0x0000A20E File Offset: 0x0000840E
			// (set) Token: 0x060003CB RID: 971 RVA: 0x0000A21B File Offset: 0x0000841B
			public bool GeneratePrivateCtor
			{
				get
				{
					return this.result.GeneratePrivateCtor;
				}
				set
				{
					this.SetGeneratePrivateCtor(value);
				}
			}

			// Token: 0x060003CC RID: 972 RVA: 0x0000A225 File Offset: 0x00008425
			public CSharpFileOptions.Builder SetGeneratePrivateCtor(bool value)
			{
				this.PrepareBuilder();
				this.result.hasGeneratePrivateCtor = true;
				this.result.generatePrivateCtor_ = value;
				return this;
			}

			// Token: 0x060003CD RID: 973 RVA: 0x0000A247 File Offset: 0x00008447
			public CSharpFileOptions.Builder ClearGeneratePrivateCtor()
			{
				this.PrepareBuilder();
				this.result.hasGeneratePrivateCtor = false;
				this.result.generatePrivateCtor_ = true;
				return this;
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x060003CE RID: 974 RVA: 0x0000A269 File Offset: 0x00008469
			public bool HasFileExtension
			{
				get
				{
					return this.result.hasFileExtension;
				}
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x060003CF RID: 975 RVA: 0x0000A276 File Offset: 0x00008476
			// (set) Token: 0x060003D0 RID: 976 RVA: 0x0000A283 File Offset: 0x00008483
			public string FileExtension
			{
				get
				{
					return this.result.FileExtension;
				}
				set
				{
					this.SetFileExtension(value);
				}
			}

			// Token: 0x060003D1 RID: 977 RVA: 0x0000A28D File Offset: 0x0000848D
			public CSharpFileOptions.Builder SetFileExtension(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasFileExtension = true;
				this.result.fileExtension_ = value;
				return this;
			}

			// Token: 0x060003D2 RID: 978 RVA: 0x0000A2BA File Offset: 0x000084BA
			public CSharpFileOptions.Builder ClearFileExtension()
			{
				this.PrepareBuilder();
				this.result.hasFileExtension = false;
				this.result.fileExtension_ = ".cs";
				return this;
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060003D3 RID: 979 RVA: 0x0000A2E0 File Offset: 0x000084E0
			public bool HasUmbrellaNamespace
			{
				get
				{
					return this.result.hasUmbrellaNamespace;
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000A2ED File Offset: 0x000084ED
			// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000A2FA File Offset: 0x000084FA
			public string UmbrellaNamespace
			{
				get
				{
					return this.result.UmbrellaNamespace;
				}
				set
				{
					this.SetUmbrellaNamespace(value);
				}
			}

			// Token: 0x060003D6 RID: 982 RVA: 0x0000A304 File Offset: 0x00008504
			public CSharpFileOptions.Builder SetUmbrellaNamespace(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasUmbrellaNamespace = true;
				this.result.umbrellaNamespace_ = value;
				return this;
			}

			// Token: 0x060003D7 RID: 983 RVA: 0x0000A331 File Offset: 0x00008531
			public CSharpFileOptions.Builder ClearUmbrellaNamespace()
			{
				this.PrepareBuilder();
				this.result.hasUmbrellaNamespace = false;
				this.result.umbrellaNamespace_ = "";
				return this;
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000A357 File Offset: 0x00008557
			public bool HasOutputDirectory
			{
				get
				{
					return this.result.hasOutputDirectory;
				}
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060003D9 RID: 985 RVA: 0x0000A364 File Offset: 0x00008564
			// (set) Token: 0x060003DA RID: 986 RVA: 0x0000A371 File Offset: 0x00008571
			public string OutputDirectory
			{
				get
				{
					return this.result.OutputDirectory;
				}
				set
				{
					this.SetOutputDirectory(value);
				}
			}

			// Token: 0x060003DB RID: 987 RVA: 0x0000A37B File Offset: 0x0000857B
			public CSharpFileOptions.Builder SetOutputDirectory(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasOutputDirectory = true;
				this.result.outputDirectory_ = value;
				return this;
			}

			// Token: 0x060003DC RID: 988 RVA: 0x0000A3A8 File Offset: 0x000085A8
			public CSharpFileOptions.Builder ClearOutputDirectory()
			{
				this.PrepareBuilder();
				this.result.hasOutputDirectory = false;
				this.result.outputDirectory_ = ".";
				return this;
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060003DD RID: 989 RVA: 0x0000A3CE File Offset: 0x000085CE
			public bool HasIgnoreGoogleProtobuf
			{
				get
				{
					return this.result.hasIgnoreGoogleProtobuf;
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060003DE RID: 990 RVA: 0x0000A3DB File Offset: 0x000085DB
			// (set) Token: 0x060003DF RID: 991 RVA: 0x0000A3E8 File Offset: 0x000085E8
			public bool IgnoreGoogleProtobuf
			{
				get
				{
					return this.result.IgnoreGoogleProtobuf;
				}
				set
				{
					this.SetIgnoreGoogleProtobuf(value);
				}
			}

			// Token: 0x060003E0 RID: 992 RVA: 0x0000A3F2 File Offset: 0x000085F2
			public CSharpFileOptions.Builder SetIgnoreGoogleProtobuf(bool value)
			{
				this.PrepareBuilder();
				this.result.hasIgnoreGoogleProtobuf = true;
				this.result.ignoreGoogleProtobuf_ = value;
				return this;
			}

			// Token: 0x060003E1 RID: 993 RVA: 0x0000A414 File Offset: 0x00008614
			public CSharpFileOptions.Builder ClearIgnoreGoogleProtobuf()
			{
				this.PrepareBuilder();
				this.result.hasIgnoreGoogleProtobuf = false;
				this.result.ignoreGoogleProtobuf_ = false;
				return this;
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000A436 File Offset: 0x00008636
			public bool HasServiceGeneratorType
			{
				get
				{
					return this.result.hasServiceGeneratorType;
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000A443 File Offset: 0x00008643
			// (set) Token: 0x060003E4 RID: 996 RVA: 0x0000A450 File Offset: 0x00008650
			public CSharpServiceType ServiceGeneratorType
			{
				get
				{
					return this.result.ServiceGeneratorType;
				}
				set
				{
					this.SetServiceGeneratorType(value);
				}
			}

			// Token: 0x060003E5 RID: 997 RVA: 0x0000A45A File Offset: 0x0000865A
			public CSharpFileOptions.Builder SetServiceGeneratorType(CSharpServiceType value)
			{
				this.PrepareBuilder();
				this.result.hasServiceGeneratorType = true;
				this.result.serviceGeneratorType_ = value;
				return this;
			}

			// Token: 0x060003E6 RID: 998 RVA: 0x0000A47C File Offset: 0x0000867C
			public CSharpFileOptions.Builder ClearServiceGeneratorType()
			{
				this.PrepareBuilder();
				this.result.hasServiceGeneratorType = false;
				this.result.serviceGeneratorType_ = CSharpServiceType.NONE;
				return this;
			}

			// Token: 0x04000083 RID: 131
			private bool resultIsReadOnly;

			// Token: 0x04000084 RID: 132
			private CSharpFileOptions result;
		}
	}
}
