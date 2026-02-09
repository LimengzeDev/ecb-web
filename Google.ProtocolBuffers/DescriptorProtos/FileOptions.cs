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
	// Token: 0x02000059 RID: 89
	[DebuggerNonUserCode]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[CompilerGenerated]
	public sealed class FileOptions : ExtendableMessage<FileOptions, FileOptions.Builder>
	{
		// Token: 0x06000749 RID: 1865 RVA: 0x00011AB5 File Offset: 0x0000FCB5
		private FileOptions()
		{
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00011AEC File Offset: 0x0000FCEC
		public static FileOptions DefaultInstance
		{
			get
			{
				return FileOptions.defaultInstance;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00011AF3 File Offset: 0x0000FCF3
		public override FileOptions DefaultInstanceForType
		{
			get
			{
				return FileOptions.DefaultInstance;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x00011AFA File Offset: 0x0000FCFA
		protected override FileOptions ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00011AFD File Offset: 0x0000FCFD
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FileOptions__Descriptor;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x00011B04 File Offset: 0x0000FD04
		protected override FieldAccessorTable<FileOptions, FileOptions.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_FileOptions__FieldAccessorTable;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00011B0B File Offset: 0x0000FD0B
		public bool HasJavaPackage
		{
			get
			{
				return this.hasJavaPackage;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00011B13 File Offset: 0x0000FD13
		public string JavaPackage
		{
			get
			{
				return this.javaPackage_;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00011B1B File Offset: 0x0000FD1B
		public bool HasJavaOuterClassname
		{
			get
			{
				return this.hasJavaOuterClassname;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00011B23 File Offset: 0x0000FD23
		public string JavaOuterClassname
		{
			get
			{
				return this.javaOuterClassname_;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00011B2B File Offset: 0x0000FD2B
		public bool HasJavaMultipleFiles
		{
			get
			{
				return this.hasJavaMultipleFiles;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00011B33 File Offset: 0x0000FD33
		public bool JavaMultipleFiles
		{
			get
			{
				return this.javaMultipleFiles_;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00011B3B File Offset: 0x0000FD3B
		public bool HasJavaGenerateEqualsAndHash
		{
			get
			{
				return this.hasJavaGenerateEqualsAndHash;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x00011B43 File Offset: 0x0000FD43
		public bool JavaGenerateEqualsAndHash
		{
			get
			{
				return this.javaGenerateEqualsAndHash_;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x00011B4B File Offset: 0x0000FD4B
		public bool HasOptimizeFor
		{
			get
			{
				return this.hasOptimizeFor;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x00011B53 File Offset: 0x0000FD53
		public FileOptions.Types.OptimizeMode OptimizeFor
		{
			get
			{
				return this.optimizeFor_;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00011B5B File Offset: 0x0000FD5B
		public bool HasCcGenericServices
		{
			get
			{
				return this.hasCcGenericServices;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00011B63 File Offset: 0x0000FD63
		public bool CcGenericServices
		{
			get
			{
				return this.ccGenericServices_;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00011B6B File Offset: 0x0000FD6B
		public bool HasJavaGenericServices
		{
			get
			{
				return this.hasJavaGenericServices;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00011B73 File Offset: 0x0000FD73
		public bool JavaGenericServices
		{
			get
			{
				return this.javaGenericServices_;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x00011B7B File Offset: 0x0000FD7B
		public bool HasPyGenericServices
		{
			get
			{
				return this.hasPyGenericServices;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00011B83 File Offset: 0x0000FD83
		public bool PyGenericServices
		{
			get
			{
				return this.pyGenericServices_;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x00011B8B File Offset: 0x0000FD8B
		public IList<UninterpretedOption> UninterpretedOptionList
		{
			get
			{
				return this.uninterpretedOption_;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00011B93 File Offset: 0x0000FD93
		public int UninterpretedOptionCount
		{
			get
			{
				return this.uninterpretedOption_.Count;
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00011BA0 File Offset: 0x0000FDA0
		public UninterpretedOption GetUninterpretedOption(int index)
		{
			return this.uninterpretedOption_[index];
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x00011BB0 File Offset: 0x0000FDB0
		public override bool IsInitialized
		{
			get
			{
				foreach (UninterpretedOption uninterpretedOption in this.UninterpretedOptionList)
				{
					if (!uninterpretedOption.IsInitialized)
					{
						return false;
					}
				}
				return base.ExtensionsAreInitialized;
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00011C10 File Offset: 0x0000FE10
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] fileOptionsFieldNames = FileOptions._fileOptionsFieldNames;
			ExtendableMessage<FileOptions, FileOptions.Builder>.ExtensionWriter extensionWriter = base.CreateExtensionWriter(this);
			if (this.hasJavaPackage)
			{
				output.WriteString(1, fileOptionsFieldNames[5], this.JavaPackage);
			}
			if (this.hasJavaOuterClassname)
			{
				output.WriteString(8, fileOptionsFieldNames[4], this.JavaOuterClassname);
			}
			if (this.hasOptimizeFor)
			{
				output.WriteEnum(9, fileOptionsFieldNames[6], (int)this.OptimizeFor, this.OptimizeFor);
			}
			if (this.hasJavaMultipleFiles)
			{
				output.WriteBool(10, fileOptionsFieldNames[3], this.JavaMultipleFiles);
			}
			if (this.hasCcGenericServices)
			{
				output.WriteBool(16, fileOptionsFieldNames[0], this.CcGenericServices);
			}
			if (this.hasJavaGenericServices)
			{
				output.WriteBool(17, fileOptionsFieldNames[2], this.JavaGenericServices);
			}
			if (this.hasPyGenericServices)
			{
				output.WriteBool(18, fileOptionsFieldNames[7], this.PyGenericServices);
			}
			if (this.hasJavaGenerateEqualsAndHash)
			{
				output.WriteBool(20, fileOptionsFieldNames[1], this.JavaGenerateEqualsAndHash);
			}
			if (this.uninterpretedOption_.Count > 0)
			{
				output.WriteMessageArray<UninterpretedOption>(999, fileOptionsFieldNames[8], this.uninterpretedOption_);
			}
			extensionWriter.WriteUntil(536870912, output);
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00011D40 File Offset: 0x0000FF40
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
				if (this.hasJavaPackage)
				{
					num += CodedOutputStream.ComputeStringSize(1, this.JavaPackage);
				}
				if (this.hasJavaOuterClassname)
				{
					num += CodedOutputStream.ComputeStringSize(8, this.JavaOuterClassname);
				}
				if (this.hasJavaMultipleFiles)
				{
					num += CodedOutputStream.ComputeBoolSize(10, this.JavaMultipleFiles);
				}
				if (this.hasJavaGenerateEqualsAndHash)
				{
					num += CodedOutputStream.ComputeBoolSize(20, this.JavaGenerateEqualsAndHash);
				}
				if (this.hasOptimizeFor)
				{
					num += CodedOutputStream.ComputeEnumSize(9, (int)this.OptimizeFor);
				}
				if (this.hasCcGenericServices)
				{
					num += CodedOutputStream.ComputeBoolSize(16, this.CcGenericServices);
				}
				if (this.hasJavaGenericServices)
				{
					num += CodedOutputStream.ComputeBoolSize(17, this.JavaGenericServices);
				}
				if (this.hasPyGenericServices)
				{
					num += CodedOutputStream.ComputeBoolSize(18, this.PyGenericServices);
				}
				foreach (UninterpretedOption value in this.UninterpretedOptionList)
				{
					num += CodedOutputStream.ComputeMessageSize(999, value);
				}
				num += base.ExtensionsSerializedSize;
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00011E80 File Offset: 0x00010080
		public static FileOptions ParseFrom(ByteString data)
		{
			return FileOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00011E92 File Offset: 0x00010092
		public static FileOptions ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return FileOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00011EA5 File Offset: 0x000100A5
		public static FileOptions ParseFrom(byte[] data)
		{
			return FileOptions.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00011EB7 File Offset: 0x000100B7
		public static FileOptions ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return FileOptions.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00011ECA File Offset: 0x000100CA
		public static FileOptions ParseFrom(Stream input)
		{
			return FileOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00011EDC File Offset: 0x000100DC
		public static FileOptions ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FileOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00011EEF File Offset: 0x000100EF
		public static FileOptions ParseDelimitedFrom(Stream input)
		{
			return FileOptions.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00011F01 File Offset: 0x00010101
		public static FileOptions ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return FileOptions.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00011F14 File Offset: 0x00010114
		public static FileOptions ParseFrom(ICodedInputStream input)
		{
			return FileOptions.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00011F26 File Offset: 0x00010126
		public static FileOptions ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return FileOptions.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00011F39 File Offset: 0x00010139
		private FileOptions MakeReadOnly()
		{
			this.uninterpretedOption_.MakeReadOnly();
			return this;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00011F47 File Offset: 0x00010147
		public static FileOptions.Builder CreateBuilder()
		{
			return new FileOptions.Builder();
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00011F4E File Offset: 0x0001014E
		public override FileOptions.Builder ToBuilder()
		{
			return FileOptions.CreateBuilder(this);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00011F56 File Offset: 0x00010156
		public override FileOptions.Builder CreateBuilderForType()
		{
			return new FileOptions.Builder();
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00011F5D File Offset: 0x0001015D
		public static FileOptions.Builder CreateBuilder(FileOptions prototype)
		{
			return new FileOptions.Builder(prototype);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00011F8C File Offset: 0x0001018C
		static FileOptions()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x04000182 RID: 386
		public const int JavaPackageFieldNumber = 1;

		// Token: 0x04000183 RID: 387
		public const int JavaOuterClassnameFieldNumber = 8;

		// Token: 0x04000184 RID: 388
		public const int JavaMultipleFilesFieldNumber = 10;

		// Token: 0x04000185 RID: 389
		public const int JavaGenerateEqualsAndHashFieldNumber = 20;

		// Token: 0x04000186 RID: 390
		public const int OptimizeForFieldNumber = 9;

		// Token: 0x04000187 RID: 391
		public const int CcGenericServicesFieldNumber = 16;

		// Token: 0x04000188 RID: 392
		public const int JavaGenericServicesFieldNumber = 17;

		// Token: 0x04000189 RID: 393
		public const int PyGenericServicesFieldNumber = 18;

		// Token: 0x0400018A RID: 394
		public const int UninterpretedOptionFieldNumber = 999;

		// Token: 0x0400018B RID: 395
		private static readonly FileOptions defaultInstance = new FileOptions().MakeReadOnly();

		// Token: 0x0400018C RID: 396
		private static readonly string[] _fileOptionsFieldNames = new string[]
		{
			"cc_generic_services",
			"java_generate_equals_and_hash",
			"java_generic_services",
			"java_multiple_files",
			"java_outer_classname",
			"java_package",
			"optimize_for",
			"py_generic_services",
			"uninterpreted_option"
		};

		// Token: 0x0400018D RID: 397
		private static readonly uint[] _fileOptionsFieldTags = new uint[]
		{
			128U,
			160U,
			136U,
			80U,
			66U,
			10U,
			72U,
			144U,
			7994U
		};

		// Token: 0x0400018E RID: 398
		private bool hasJavaPackage;

		// Token: 0x0400018F RID: 399
		private string javaPackage_ = "";

		// Token: 0x04000190 RID: 400
		private bool hasJavaOuterClassname;

		// Token: 0x04000191 RID: 401
		private string javaOuterClassname_ = "";

		// Token: 0x04000192 RID: 402
		private bool hasJavaMultipleFiles;

		// Token: 0x04000193 RID: 403
		private bool javaMultipleFiles_;

		// Token: 0x04000194 RID: 404
		private bool hasJavaGenerateEqualsAndHash;

		// Token: 0x04000195 RID: 405
		private bool javaGenerateEqualsAndHash_;

		// Token: 0x04000196 RID: 406
		private bool hasOptimizeFor;

		// Token: 0x04000197 RID: 407
		private FileOptions.Types.OptimizeMode optimizeFor_ = FileOptions.Types.OptimizeMode.SPEED;

		// Token: 0x04000198 RID: 408
		private bool hasCcGenericServices;

		// Token: 0x04000199 RID: 409
		private bool ccGenericServices_;

		// Token: 0x0400019A RID: 410
		private bool hasJavaGenericServices;

		// Token: 0x0400019B RID: 411
		private bool javaGenericServices_;

		// Token: 0x0400019C RID: 412
		private bool hasPyGenericServices;

		// Token: 0x0400019D RID: 413
		private bool pyGenericServices_;

		// Token: 0x0400019E RID: 414
		private PopsicleList<UninterpretedOption> uninterpretedOption_ = new PopsicleList<UninterpretedOption>();

		// Token: 0x0400019F RID: 415
		private int memoizedSerializedSize = -1;

		// Token: 0x0200005A RID: 90
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public static class Types
		{
			// Token: 0x0200005B RID: 91
			[CompilerGenerated]
			[GeneratedCode("ProtoGen", "2.4.1.473")]
			public enum OptimizeMode
			{
				// Token: 0x040001A1 RID: 417
				SPEED = 1,
				// Token: 0x040001A2 RID: 418
				CODE_SIZE,
				// Token: 0x040001A3 RID: 419
				LITE_RUNTIME
			}
		}

		// Token: 0x0200005C RID: 92
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public sealed class Builder : ExtendableBuilder<FileOptions, FileOptions.Builder>
		{
			// Token: 0x17000218 RID: 536
			// (get) Token: 0x06000775 RID: 1909 RVA: 0x00012021 File Offset: 0x00010221
			protected override FileOptions.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000776 RID: 1910 RVA: 0x00012024 File Offset: 0x00010224
			public Builder()
			{
				this.result = FileOptions.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000777 RID: 1911 RVA: 0x0001203E File Offset: 0x0001023E
			internal Builder(FileOptions cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000778 RID: 1912 RVA: 0x00012054 File Offset: 0x00010254
			private FileOptions PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					FileOptions other = this.result;
					this.result = new FileOptions();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x17000219 RID: 537
			// (get) Token: 0x06000779 RID: 1913 RVA: 0x00012090 File Offset: 0x00010290
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x1700021A RID: 538
			// (get) Token: 0x0600077A RID: 1914 RVA: 0x0001209D File Offset: 0x0001029D
			protected override FileOptions MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x0600077B RID: 1915 RVA: 0x000120A5 File Offset: 0x000102A5
			public override FileOptions.Builder Clear()
			{
				this.result = FileOptions.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x0600077C RID: 1916 RVA: 0x000120BA File Offset: 0x000102BA
			public override FileOptions.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new FileOptions.Builder(this.result);
				}
				return new FileOptions.Builder().MergeFrom(this.result);
			}

			// Token: 0x1700021B RID: 539
			// (get) Token: 0x0600077D RID: 1917 RVA: 0x000120E0 File Offset: 0x000102E0
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return FileOptions.Descriptor;
				}
			}

			// Token: 0x1700021C RID: 540
			// (get) Token: 0x0600077E RID: 1918 RVA: 0x000120E7 File Offset: 0x000102E7
			public override FileOptions DefaultInstanceForType
			{
				get
				{
					return FileOptions.DefaultInstance;
				}
			}

			// Token: 0x0600077F RID: 1919 RVA: 0x000120EE File Offset: 0x000102EE
			public override FileOptions BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x06000780 RID: 1920 RVA: 0x00012111 File Offset: 0x00010311
			public override FileOptions.Builder MergeFrom(IMessage other)
			{
				if (other is FileOptions)
				{
					return this.MergeFrom((FileOptions)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x06000781 RID: 1921 RVA: 0x00012134 File Offset: 0x00010334
			public override FileOptions.Builder MergeFrom(FileOptions other)
			{
				if (other == FileOptions.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasJavaPackage)
				{
					this.JavaPackage = other.JavaPackage;
				}
				if (other.HasJavaOuterClassname)
				{
					this.JavaOuterClassname = other.JavaOuterClassname;
				}
				if (other.HasJavaMultipleFiles)
				{
					this.JavaMultipleFiles = other.JavaMultipleFiles;
				}
				if (other.HasJavaGenerateEqualsAndHash)
				{
					this.JavaGenerateEqualsAndHash = other.JavaGenerateEqualsAndHash;
				}
				if (other.HasOptimizeFor)
				{
					this.OptimizeFor = other.OptimizeFor;
				}
				if (other.HasCcGenericServices)
				{
					this.CcGenericServices = other.CcGenericServices;
				}
				if (other.HasJavaGenericServices)
				{
					this.JavaGenericServices = other.JavaGenericServices;
				}
				if (other.HasPyGenericServices)
				{
					this.PyGenericServices = other.PyGenericServices;
				}
				if (other.uninterpretedOption_.Count != 0)
				{
					this.result.uninterpretedOption_.Add(other.uninterpretedOption_);
				}
				base.MergeExtensionFields(other);
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x06000782 RID: 1922 RVA: 0x0001222A File Offset: 0x0001042A
			public override FileOptions.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x06000783 RID: 1923 RVA: 0x00012238 File Offset: 0x00010438
			public override FileOptions.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(FileOptions._fileOptionsFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = FileOptions._fileOptionsFieldTags[num2];
					}
					uint num3 = num;
					if (num3 <= 80U)
					{
						if (num3 <= 10U)
						{
							if (num3 == 0U)
							{
								throw InvalidProtocolBufferException.InvalidTag();
							}
							if (num3 == 10U)
							{
								this.result.hasJavaPackage = input.ReadString(ref this.result.javaPackage_);
								continue;
							}
						}
						else
						{
							if (num3 == 66U)
							{
								this.result.hasJavaOuterClassname = input.ReadString(ref this.result.javaOuterClassname_);
								continue;
							}
							if (num3 != 72U)
							{
								if (num3 == 80U)
								{
									this.result.hasJavaMultipleFiles = input.ReadBool(ref this.result.javaMultipleFiles_);
									continue;
								}
							}
							else
							{
								object obj;
								if (input.ReadEnum<FileOptions.Types.OptimizeMode>(ref this.result.optimizeFor_, out obj))
								{
									this.result.hasOptimizeFor = true;
									continue;
								}
								if (obj is int)
								{
									if (builder == null)
									{
										builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
									}
									builder.MergeVarintField(9, (ulong)((long)((int)obj)));
									continue;
								}
								continue;
							}
						}
					}
					else if (num3 <= 136U)
					{
						if (num3 == 128U)
						{
							this.result.hasCcGenericServices = input.ReadBool(ref this.result.ccGenericServices_);
							continue;
						}
						if (num3 == 136U)
						{
							this.result.hasJavaGenericServices = input.ReadBool(ref this.result.javaGenericServices_);
							continue;
						}
					}
					else
					{
						if (num3 == 144U)
						{
							this.result.hasPyGenericServices = input.ReadBool(ref this.result.pyGenericServices_);
							continue;
						}
						if (num3 == 160U)
						{
							this.result.hasJavaGenerateEqualsAndHash = input.ReadBool(ref this.result.javaGenerateEqualsAndHash_);
							continue;
						}
						if (num3 == 7994U)
						{
							input.ReadMessageArray<UninterpretedOption>(num, text, this.result.uninterpretedOption_, UninterpretedOption.DefaultInstance, extensionRegistry);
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

			// Token: 0x1700021D RID: 541
			// (get) Token: 0x06000784 RID: 1924 RVA: 0x000124C6 File Offset: 0x000106C6
			public bool HasJavaPackage
			{
				get
				{
					return this.result.hasJavaPackage;
				}
			}

			// Token: 0x1700021E RID: 542
			// (get) Token: 0x06000785 RID: 1925 RVA: 0x000124D3 File Offset: 0x000106D3
			// (set) Token: 0x06000786 RID: 1926 RVA: 0x000124E0 File Offset: 0x000106E0
			public string JavaPackage
			{
				get
				{
					return this.result.JavaPackage;
				}
				set
				{
					this.SetJavaPackage(value);
				}
			}

			// Token: 0x06000787 RID: 1927 RVA: 0x000124EA File Offset: 0x000106EA
			public FileOptions.Builder SetJavaPackage(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasJavaPackage = true;
				this.result.javaPackage_ = value;
				return this;
			}

			// Token: 0x06000788 RID: 1928 RVA: 0x00012517 File Offset: 0x00010717
			public FileOptions.Builder ClearJavaPackage()
			{
				this.PrepareBuilder();
				this.result.hasJavaPackage = false;
				this.result.javaPackage_ = "";
				return this;
			}

			// Token: 0x1700021F RID: 543
			// (get) Token: 0x06000789 RID: 1929 RVA: 0x0001253D File Offset: 0x0001073D
			public bool HasJavaOuterClassname
			{
				get
				{
					return this.result.hasJavaOuterClassname;
				}
			}

			// Token: 0x17000220 RID: 544
			// (get) Token: 0x0600078A RID: 1930 RVA: 0x0001254A File Offset: 0x0001074A
			// (set) Token: 0x0600078B RID: 1931 RVA: 0x00012557 File Offset: 0x00010757
			public string JavaOuterClassname
			{
				get
				{
					return this.result.JavaOuterClassname;
				}
				set
				{
					this.SetJavaOuterClassname(value);
				}
			}

			// Token: 0x0600078C RID: 1932 RVA: 0x00012561 File Offset: 0x00010761
			public FileOptions.Builder SetJavaOuterClassname(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasJavaOuterClassname = true;
				this.result.javaOuterClassname_ = value;
				return this;
			}

			// Token: 0x0600078D RID: 1933 RVA: 0x0001258E File Offset: 0x0001078E
			public FileOptions.Builder ClearJavaOuterClassname()
			{
				this.PrepareBuilder();
				this.result.hasJavaOuterClassname = false;
				this.result.javaOuterClassname_ = "";
				return this;
			}

			// Token: 0x17000221 RID: 545
			// (get) Token: 0x0600078E RID: 1934 RVA: 0x000125B4 File Offset: 0x000107B4
			public bool HasJavaMultipleFiles
			{
				get
				{
					return this.result.hasJavaMultipleFiles;
				}
			}

			// Token: 0x17000222 RID: 546
			// (get) Token: 0x0600078F RID: 1935 RVA: 0x000125C1 File Offset: 0x000107C1
			// (set) Token: 0x06000790 RID: 1936 RVA: 0x000125CE File Offset: 0x000107CE
			public bool JavaMultipleFiles
			{
				get
				{
					return this.result.JavaMultipleFiles;
				}
				set
				{
					this.SetJavaMultipleFiles(value);
				}
			}

			// Token: 0x06000791 RID: 1937 RVA: 0x000125D8 File Offset: 0x000107D8
			public FileOptions.Builder SetJavaMultipleFiles(bool value)
			{
				this.PrepareBuilder();
				this.result.hasJavaMultipleFiles = true;
				this.result.javaMultipleFiles_ = value;
				return this;
			}

			// Token: 0x06000792 RID: 1938 RVA: 0x000125FA File Offset: 0x000107FA
			public FileOptions.Builder ClearJavaMultipleFiles()
			{
				this.PrepareBuilder();
				this.result.hasJavaMultipleFiles = false;
				this.result.javaMultipleFiles_ = false;
				return this;
			}

			// Token: 0x17000223 RID: 547
			// (get) Token: 0x06000793 RID: 1939 RVA: 0x0001261C File Offset: 0x0001081C
			public bool HasJavaGenerateEqualsAndHash
			{
				get
				{
					return this.result.hasJavaGenerateEqualsAndHash;
				}
			}

			// Token: 0x17000224 RID: 548
			// (get) Token: 0x06000794 RID: 1940 RVA: 0x00012629 File Offset: 0x00010829
			// (set) Token: 0x06000795 RID: 1941 RVA: 0x00012636 File Offset: 0x00010836
			public bool JavaGenerateEqualsAndHash
			{
				get
				{
					return this.result.JavaGenerateEqualsAndHash;
				}
				set
				{
					this.SetJavaGenerateEqualsAndHash(value);
				}
			}

			// Token: 0x06000796 RID: 1942 RVA: 0x00012640 File Offset: 0x00010840
			public FileOptions.Builder SetJavaGenerateEqualsAndHash(bool value)
			{
				this.PrepareBuilder();
				this.result.hasJavaGenerateEqualsAndHash = true;
				this.result.javaGenerateEqualsAndHash_ = value;
				return this;
			}

			// Token: 0x06000797 RID: 1943 RVA: 0x00012662 File Offset: 0x00010862
			public FileOptions.Builder ClearJavaGenerateEqualsAndHash()
			{
				this.PrepareBuilder();
				this.result.hasJavaGenerateEqualsAndHash = false;
				this.result.javaGenerateEqualsAndHash_ = false;
				return this;
			}

			// Token: 0x17000225 RID: 549
			// (get) Token: 0x06000798 RID: 1944 RVA: 0x00012684 File Offset: 0x00010884
			public bool HasOptimizeFor
			{
				get
				{
					return this.result.hasOptimizeFor;
				}
			}

			// Token: 0x17000226 RID: 550
			// (get) Token: 0x06000799 RID: 1945 RVA: 0x00012691 File Offset: 0x00010891
			// (set) Token: 0x0600079A RID: 1946 RVA: 0x0001269E File Offset: 0x0001089E
			public FileOptions.Types.OptimizeMode OptimizeFor
			{
				get
				{
					return this.result.OptimizeFor;
				}
				set
				{
					this.SetOptimizeFor(value);
				}
			}

			// Token: 0x0600079B RID: 1947 RVA: 0x000126A8 File Offset: 0x000108A8
			public FileOptions.Builder SetOptimizeFor(FileOptions.Types.OptimizeMode value)
			{
				this.PrepareBuilder();
				this.result.hasOptimizeFor = true;
				this.result.optimizeFor_ = value;
				return this;
			}

			// Token: 0x0600079C RID: 1948 RVA: 0x000126CA File Offset: 0x000108CA
			public FileOptions.Builder ClearOptimizeFor()
			{
				this.PrepareBuilder();
				this.result.hasOptimizeFor = false;
				this.result.optimizeFor_ = FileOptions.Types.OptimizeMode.SPEED;
				return this;
			}

			// Token: 0x17000227 RID: 551
			// (get) Token: 0x0600079D RID: 1949 RVA: 0x000126EC File Offset: 0x000108EC
			public bool HasCcGenericServices
			{
				get
				{
					return this.result.hasCcGenericServices;
				}
			}

			// Token: 0x17000228 RID: 552
			// (get) Token: 0x0600079E RID: 1950 RVA: 0x000126F9 File Offset: 0x000108F9
			// (set) Token: 0x0600079F RID: 1951 RVA: 0x00012706 File Offset: 0x00010906
			public bool CcGenericServices
			{
				get
				{
					return this.result.CcGenericServices;
				}
				set
				{
					this.SetCcGenericServices(value);
				}
			}

			// Token: 0x060007A0 RID: 1952 RVA: 0x00012710 File Offset: 0x00010910
			public FileOptions.Builder SetCcGenericServices(bool value)
			{
				this.PrepareBuilder();
				this.result.hasCcGenericServices = true;
				this.result.ccGenericServices_ = value;
				return this;
			}

			// Token: 0x060007A1 RID: 1953 RVA: 0x00012732 File Offset: 0x00010932
			public FileOptions.Builder ClearCcGenericServices()
			{
				this.PrepareBuilder();
				this.result.hasCcGenericServices = false;
				this.result.ccGenericServices_ = false;
				return this;
			}

			// Token: 0x17000229 RID: 553
			// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00012754 File Offset: 0x00010954
			public bool HasJavaGenericServices
			{
				get
				{
					return this.result.hasJavaGenericServices;
				}
			}

			// Token: 0x1700022A RID: 554
			// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00012761 File Offset: 0x00010961
			// (set) Token: 0x060007A4 RID: 1956 RVA: 0x0001276E File Offset: 0x0001096E
			public bool JavaGenericServices
			{
				get
				{
					return this.result.JavaGenericServices;
				}
				set
				{
					this.SetJavaGenericServices(value);
				}
			}

			// Token: 0x060007A5 RID: 1957 RVA: 0x00012778 File Offset: 0x00010978
			public FileOptions.Builder SetJavaGenericServices(bool value)
			{
				this.PrepareBuilder();
				this.result.hasJavaGenericServices = true;
				this.result.javaGenericServices_ = value;
				return this;
			}

			// Token: 0x060007A6 RID: 1958 RVA: 0x0001279A File Offset: 0x0001099A
			public FileOptions.Builder ClearJavaGenericServices()
			{
				this.PrepareBuilder();
				this.result.hasJavaGenericServices = false;
				this.result.javaGenericServices_ = false;
				return this;
			}

			// Token: 0x1700022B RID: 555
			// (get) Token: 0x060007A7 RID: 1959 RVA: 0x000127BC File Offset: 0x000109BC
			public bool HasPyGenericServices
			{
				get
				{
					return this.result.hasPyGenericServices;
				}
			}

			// Token: 0x1700022C RID: 556
			// (get) Token: 0x060007A8 RID: 1960 RVA: 0x000127C9 File Offset: 0x000109C9
			// (set) Token: 0x060007A9 RID: 1961 RVA: 0x000127D6 File Offset: 0x000109D6
			public bool PyGenericServices
			{
				get
				{
					return this.result.PyGenericServices;
				}
				set
				{
					this.SetPyGenericServices(value);
				}
			}

			// Token: 0x060007AA RID: 1962 RVA: 0x000127E0 File Offset: 0x000109E0
			public FileOptions.Builder SetPyGenericServices(bool value)
			{
				this.PrepareBuilder();
				this.result.hasPyGenericServices = true;
				this.result.pyGenericServices_ = value;
				return this;
			}

			// Token: 0x060007AB RID: 1963 RVA: 0x00012802 File Offset: 0x00010A02
			public FileOptions.Builder ClearPyGenericServices()
			{
				this.PrepareBuilder();
				this.result.hasPyGenericServices = false;
				this.result.pyGenericServices_ = false;
				return this;
			}

			// Token: 0x1700022D RID: 557
			// (get) Token: 0x060007AC RID: 1964 RVA: 0x00012824 File Offset: 0x00010A24
			public IPopsicleList<UninterpretedOption> UninterpretedOptionList
			{
				get
				{
					return this.PrepareBuilder().uninterpretedOption_;
				}
			}

			// Token: 0x1700022E RID: 558
			// (get) Token: 0x060007AD RID: 1965 RVA: 0x00012831 File Offset: 0x00010A31
			public int UninterpretedOptionCount
			{
				get
				{
					return this.result.UninterpretedOptionCount;
				}
			}

			// Token: 0x060007AE RID: 1966 RVA: 0x0001283E File Offset: 0x00010A3E
			public UninterpretedOption GetUninterpretedOption(int index)
			{
				return this.result.GetUninterpretedOption(index);
			}

			// Token: 0x060007AF RID: 1967 RVA: 0x0001284C File Offset: 0x00010A4C
			public FileOptions.Builder SetUninterpretedOption(int index, UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = value;
				return this;
			}

			// Token: 0x060007B0 RID: 1968 RVA: 0x00012873 File Offset: 0x00010A73
			public FileOptions.Builder SetUninterpretedOption(int index, UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060007B1 RID: 1969 RVA: 0x0001289F File Offset: 0x00010A9F
			public FileOptions.Builder AddUninterpretedOption(UninterpretedOption value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(value);
				return this;
			}

			// Token: 0x060007B2 RID: 1970 RVA: 0x000128C5 File Offset: 0x00010AC5
			public FileOptions.Builder AddUninterpretedOption(UninterpretedOption.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060007B3 RID: 1971 RVA: 0x000128F0 File Offset: 0x00010AF0
			public FileOptions.Builder AddRangeUninterpretedOption(IEnumerable<UninterpretedOption> values)
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Add(values);
				return this;
			}

			// Token: 0x060007B4 RID: 1972 RVA: 0x0001290B File Offset: 0x00010B0B
			public FileOptions.Builder ClearUninterpretedOption()
			{
				this.PrepareBuilder();
				this.result.uninterpretedOption_.Clear();
				return this;
			}

			// Token: 0x040001A4 RID: 420
			private bool resultIsReadOnly;

			// Token: 0x040001A5 RID: 421
			private FileOptions result;
		}
	}
}
