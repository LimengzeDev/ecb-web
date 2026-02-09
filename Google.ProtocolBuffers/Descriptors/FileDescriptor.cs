using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Google.ProtocolBuffers.DescriptorProtos;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000087 RID: 135
	public sealed class FileDescriptor : IDescriptor<FileDescriptorProto>, IDescriptor
	{
		// Token: 0x06000A86 RID: 2694 RVA: 0x00018804 File Offset: 0x00016A04
		private FileDescriptor(FileDescriptorProto proto, FileDescriptor[] dependencies, DescriptorPool pool)
		{
			this.pool = pool;
			this.proto = proto;
			this.dependencies = new ReadOnlyCollection<FileDescriptor>((FileDescriptor[])dependencies.Clone());
			pool.AddPackage(this.Package, this);
			this.messageTypes = DescriptorUtil.ConvertAndMakeReadOnly<DescriptorProto, MessageDescriptor>(proto.MessageTypeList, (DescriptorProto message, int index) => new MessageDescriptor(message, this, null, index));
			this.enumTypes = DescriptorUtil.ConvertAndMakeReadOnly<EnumDescriptorProto, EnumDescriptor>(proto.EnumTypeList, (EnumDescriptorProto enumType, int index) => new EnumDescriptor(enumType, this, null, index));
			this.services = DescriptorUtil.ConvertAndMakeReadOnly<ServiceDescriptorProto, ServiceDescriptor>(proto.ServiceList, (ServiceDescriptorProto service, int index) => new ServiceDescriptor(service, this, index));
			this.extensions = DescriptorUtil.ConvertAndMakeReadOnly<FieldDescriptorProto, FieldDescriptor>(proto.ExtensionList, (FieldDescriptorProto field, int index) => new FieldDescriptor(field, this, null, index, true));
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x000188E3 File Offset: 0x00016AE3
		public void ConfigureWithDefaultOptions(CSharpFileOptions options)
		{
			this.csharpFileOptions = this.BuildOrFakeWithDefaultOptions(options);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x000188F4 File Offset: 0x00016AF4
		private CSharpFileOptions BuildOrFakeWithDefaultOptions(CSharpFileOptions defaultOptions)
		{
			if (this.proto.Package == "google.protobuf")
			{
				string fileName = Path.GetFileName(this.proto.Name);
				if (fileName == "descriptor.proto")
				{
					return new CSharpFileOptions.Builder
					{
						Namespace = "Google.ProtocolBuffers.DescriptorProtos",
						UmbrellaClassname = "DescriptorProtoFile",
						NestClasses = false,
						MultipleFiles = false,
						PublicClasses = true,
						OutputDirectory = defaultOptions.OutputDirectory,
						IgnoreGoogleProtobuf = defaultOptions.IgnoreGoogleProtobuf
					}.Build();
				}
				if (fileName == "csharp_options.proto")
				{
					return new CSharpFileOptions.Builder
					{
						Namespace = "Google.ProtocolBuffers.DescriptorProtos",
						UmbrellaClassname = "CSharpOptions",
						NestClasses = false,
						MultipleFiles = false,
						PublicClasses = true,
						OutputDirectory = defaultOptions.OutputDirectory,
						IgnoreGoogleProtobuf = defaultOptions.IgnoreGoogleProtobuf
					}.Build();
				}
			}
			CSharpFileOptions.Builder builder = defaultOptions.ToBuilder();
			if (this.proto.Options.HasExtension<CSharpFileOptions>(Google.ProtocolBuffers.DescriptorProtos.CSharpOptions.CSharpFileOptions))
			{
				builder.MergeFrom(this.proto.Options.GetExtension<CSharpFileOptions>(Google.ProtocolBuffers.DescriptorProtos.CSharpOptions.CSharpFileOptions));
			}
			if (!builder.HasNamespace)
			{
				builder.Namespace = this.Package;
			}
			if (!builder.HasUmbrellaClassname)
			{
				int num = this.Name.LastIndexOf('/');
				string text = this.Name.Substring(num + 1);
				builder.UmbrellaClassname = NameHelpers.UnderscoresToPascalCase(NameHelpers.StripProto(text));
			}
			if (!builder.NestClasses && !builder.HasUmbrellaNamespace)
			{
				bool flag = false;
				foreach (IDescriptor descriptor in this.MessageTypes)
				{
					flag |= (descriptor.Name == builder.UmbrellaClassname);
				}
				foreach (IDescriptor descriptor2 in this.Services)
				{
					flag |= (descriptor2.Name == builder.UmbrellaClassname);
				}
				foreach (IDescriptor descriptor3 in this.EnumTypes)
				{
					flag |= (descriptor3.Name == builder.UmbrellaClassname);
				}
				if (flag)
				{
					builder.UmbrellaNamespace = "Proto";
				}
			}
			return builder.Build();
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x00018B98 File Offset: 0x00016D98
		public FileDescriptorProto Proto
		{
			get
			{
				return this.proto;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00018BA0 File Offset: 0x00016DA0
		public Google.ProtocolBuffers.DescriptorProtos.FileOptions Options
		{
			get
			{
				return this.proto.Options;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00018BB0 File Offset: 0x00016DB0
		public CSharpFileOptions CSharpOptions
		{
			get
			{
				lock (this.optionsLock)
				{
					if (this.csharpFileOptions == null)
					{
						this.csharpFileOptions = this.BuildOrFakeWithDefaultOptions(CSharpFileOptions.DefaultInstance);
					}
				}
				return this.csharpFileOptions;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00018C04 File Offset: 0x00016E04
		public string Name
		{
			get
			{
				return this.proto.Name;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x00018C11 File Offset: 0x00016E11
		public string Package
		{
			get
			{
				return this.proto.Package;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00018C1E File Offset: 0x00016E1E
		public IList<MessageDescriptor> MessageTypes
		{
			get
			{
				return this.messageTypes;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00018C26 File Offset: 0x00016E26
		public IList<EnumDescriptor> EnumTypes
		{
			get
			{
				return this.enumTypes;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00018C2E File Offset: 0x00016E2E
		public IList<ServiceDescriptor> Services
		{
			get
			{
				return this.services;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00018C36 File Offset: 0x00016E36
		public IList<FieldDescriptor> Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00018C3E File Offset: 0x00016E3E
		public IList<FileDescriptor> Dependencies
		{
			get
			{
				return this.dependencies;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00018C46 File Offset: 0x00016E46
		string IDescriptor.FullName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00018C4E File Offset: 0x00016E4E
		FileDescriptor IDescriptor.File
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x00018C51 File Offset: 0x00016E51
		IMessage IDescriptor.Proto
		{
			get
			{
				return this.Proto;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x00018C59 File Offset: 0x00016E59
		internal DescriptorPool DescriptorPool
		{
			get
			{
				return this.pool;
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00018C64 File Offset: 0x00016E64
		public T FindTypeByName<T>(string name) where T : class, IDescriptor
		{
			if (name.IndexOf('.') != -1)
			{
				return default(T);
			}
			if (this.Package.Length > 0)
			{
				name = this.Package + "." + name;
			}
			T t = this.pool.FindSymbol<T>(name);
			if (t != null && t.File == this)
			{
				return t;
			}
			return default(T);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00018CD8 File Offset: 0x00016ED8
		public static FileDescriptor BuildFrom(FileDescriptorProto proto, FileDescriptor[] dependencies)
		{
			if (dependencies == null)
			{
				dependencies = new FileDescriptor[0];
			}
			DescriptorPool descriptorPool = new DescriptorPool(dependencies);
			FileDescriptor fileDescriptor = new FileDescriptor(proto, dependencies, descriptorPool);
			if (dependencies.Length != proto.DependencyCount)
			{
				throw new DescriptorValidationException(fileDescriptor, "Dependencies passed to FileDescriptor.BuildFrom() don't match those listed in the FileDescriptorProto.");
			}
			for (int i = 0; i < proto.DependencyCount; i++)
			{
				if (dependencies[i].Name != proto.DependencyList[i])
				{
					throw new DescriptorValidationException(fileDescriptor, "Dependencies passed to FileDescriptor.BuildFrom() don't match those listed in the FileDescriptorProto.");
				}
			}
			fileDescriptor.CrossLink();
			return fileDescriptor;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00018D58 File Offset: 0x00016F58
		private void CrossLink()
		{
			foreach (MessageDescriptor messageDescriptor in this.messageTypes)
			{
				messageDescriptor.CrossLink();
			}
			foreach (ServiceDescriptor serviceDescriptor in this.services)
			{
				serviceDescriptor.CrossLink();
			}
			foreach (FieldDescriptor fieldDescriptor in this.extensions)
			{
				fieldDescriptor.CrossLink();
			}
			foreach (MessageDescriptor messageDescriptor2 in this.messageTypes)
			{
				messageDescriptor2.CheckRequiredFields();
			}
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00018E6F File Offset: 0x0001706F
		public static FileDescriptor InternalBuildGeneratedFileFrom(byte[] descriptorData, FileDescriptor[] dependencies)
		{
			return FileDescriptor.InternalBuildGeneratedFileFrom(descriptorData, dependencies, (FileDescriptor x) => null);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00018E98 File Offset: 0x00017098
		public static FileDescriptor InternalBuildGeneratedFileFrom(byte[] descriptorData, FileDescriptor[] dependencies, FileDescriptor.InternalDescriptorAssigner descriptorAssigner)
		{
			FileDescriptorProto fileDescriptorProto;
			try
			{
				fileDescriptorProto = FileDescriptorProto.ParseFrom(descriptorData);
			}
			catch (InvalidProtocolBufferException innerException)
			{
				throw new ArgumentException("Failed to parse protocol buffer descriptor for generated code.", innerException);
			}
			FileDescriptor fileDescriptor;
			try
			{
				fileDescriptor = FileDescriptor.BuildFrom(fileDescriptorProto, dependencies);
			}
			catch (DescriptorValidationException innerException2)
			{
				throw new ArgumentException("Invalid embedded descriptor for \"" + fileDescriptorProto.Name + "\".", innerException2);
			}
			ExtensionRegistry extensionRegistry = descriptorAssigner(fileDescriptor);
			if (extensionRegistry != null)
			{
				try
				{
					fileDescriptorProto = FileDescriptorProto.ParseFrom(descriptorData, extensionRegistry);
				}
				catch (InvalidProtocolBufferException innerException3)
				{
					throw new ArgumentException("Failed to parse protocol buffer descriptor for generated code.", innerException3);
				}
				fileDescriptor.ReplaceProto(fileDescriptorProto);
			}
			return fileDescriptor;
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00018F3C File Offset: 0x0001713C
		private void ReplaceProto(FileDescriptorProto newProto)
		{
			this.proto = newProto;
			for (int i = 0; i < this.messageTypes.Count; i++)
			{
				this.messageTypes[i].ReplaceProto(this.proto.GetMessageType(i));
			}
			for (int j = 0; j < this.enumTypes.Count; j++)
			{
				this.enumTypes[j].ReplaceProto(this.proto.GetEnumType(j));
			}
			for (int k = 0; k < this.services.Count; k++)
			{
				this.services[k].ReplaceProto(this.proto.GetService(k));
			}
			for (int l = 0; l < this.extensions.Count; l++)
			{
				this.extensions[l].ReplaceProto(this.proto.GetExtension(l));
			}
		}

		// Token: 0x04000257 RID: 599
		private FileDescriptorProto proto;

		// Token: 0x04000258 RID: 600
		private readonly IList<MessageDescriptor> messageTypes;

		// Token: 0x04000259 RID: 601
		private readonly IList<EnumDescriptor> enumTypes;

		// Token: 0x0400025A RID: 602
		private readonly IList<ServiceDescriptor> services;

		// Token: 0x0400025B RID: 603
		private readonly IList<FieldDescriptor> extensions;

		// Token: 0x0400025C RID: 604
		private readonly IList<FileDescriptor> dependencies;

		// Token: 0x0400025D RID: 605
		private readonly DescriptorPool pool;

		// Token: 0x0400025E RID: 606
		private CSharpFileOptions csharpFileOptions;

		// Token: 0x0400025F RID: 607
		private readonly object optionsLock = new object();

		// Token: 0x02000088 RID: 136
		// (Invoke) Token: 0x06000AA3 RID: 2723
		public delegate ExtensionRegistry InternalDescriptorAssigner(FileDescriptor descriptor);
	}
}
