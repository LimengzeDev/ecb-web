using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x02000037 RID: 55
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	public static class CSharpOptions
	{
		// Token: 0x06000352 RID: 850 RVA: 0x00008EFC File Offset: 0x000070FC
		public static void RegisterAllExtensions(ExtensionRegistry registry)
		{
			registry.Add<CSharpFileOptions>(CSharpOptions.CSharpFileOptions);
			registry.Add<CSharpFieldOptions>(CSharpOptions.CSharpFieldOptions);
			registry.Add<CSharpServiceOptions>(CSharpOptions.CsharpServiceOptions);
			registry.Add<CSharpMethodOptions>(CSharpOptions.CsharpMethodOptions);
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00008F2A File Offset: 0x0000712A
		public static FileDescriptor Descriptor
		{
			get
			{
				return CSharpOptions.descriptor;
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x000090F8 File Offset: 0x000072F8
		static CSharpOptions()
		{
			byte[] descriptorData = Convert.FromBase64String("CiRnb29nbGUvcHJvdG9idWYvY3NoYXJwX29wdGlvbnMucHJvdG8SD2dvb2dsZS5wcm90b2J1ZhogZ29vZ2xlL3Byb3RvYnVmL2Rlc2NyaXB0b3IucHJvdG8i/AMKEUNTaGFycEZpbGVPcHRpb25zEhEKCW5hbWVzcGFjZRgBIAEoCRIaChJ1bWJyZWxsYV9jbGFzc25hbWUYAiABKAkSHAoOcHVibGljX2NsYXNzZXMYAyABKAg6BHRydWUSFgoObXVsdGlwbGVfZmlsZXMYBCABKAgSFAoMbmVzdF9jbGFzc2VzGAUgASgIEhYKDmNvZGVfY29udHJhY3RzGAYgASgIEiQKHGV4cGFuZF9uYW1lc3BhY2VfZGlyZWN0b3JpZXMYByABKAgSHAoOY2xzX2NvbXBsaWFuY2UYCCABKAg6BHRydWUSHwoQYWRkX3NlcmlhbGl6YWJsZRgJIAEoCDoFZmFsc2USIwoVZ2VuZXJhdGVfcHJpdmF0ZV9jdG9yGAogASgIOgR0cnVlEhwKDmZpbGVfZXh0ZW5zaW9uGN0BIAEoCToDLmNzEhsKEnVtYnJlbGxhX25hbWVzcGFjZRjeASABKAkSHAoQb3V0cHV0X2RpcmVjdG9yeRjfASABKAk6AS4SJgoWaWdub3JlX2dvb2dsZV9wcm90b2J1ZhjgASABKAg6BWZhbHNlEkkKFnNlcnZpY2VfZ2VuZXJhdG9yX3R5cGUY4QEgASgOMiIuZ29vZ2xlLnByb3RvYnVmLkNTaGFycFNlcnZpY2VUeXBlOgROT05FIisKEkNTaGFycEZpZWxkT3B0aW9ucxIVCg1wcm9wZXJ0eV9uYW1lGAEgASgJIiwKFENTaGFycFNlcnZpY2VPcHRpb25zEhQKDGludGVyZmFjZV9pZBgBIAEoCSIqChNDU2hhcnBNZXRob2RPcHRpb25zEhMKC2Rpc3BhdGNoX2lkGAEgASgFKksKEUNTaGFycFNlcnZpY2VUeXBlEggKBE5PTkUQABILCgdHRU5FUklDEAESDQoJSU5URVJGQUNFEAISEAoMSVJQQ0RJU1BBVENIEAM6XgoTY3NoYXJwX2ZpbGVfb3B0aW9ucxIcLmdvb2dsZS5wcm90b2J1Zi5GaWxlT3B0aW9ucxjoByABKAsyIi5nb29nbGUucHJvdG9idWYuQ1NoYXJwRmlsZU9wdGlvbnM6YQoUY3NoYXJwX2ZpZWxkX29wdGlvbnMSHS5nb29nbGUucHJvdG9idWYuRmllbGRPcHRpb25zGOgHIAEoCzIjLmdvb2dsZS5wcm90b2J1Zi5DU2hhcnBGaWVsZE9wdGlvbnM6ZwoWY3NoYXJwX3NlcnZpY2Vfb3B0aW9ucxIfLmdvb2dsZS5wcm90b2J1Zi5TZXJ2aWNlT3B0aW9ucxjoByABKAsyJS5nb29nbGUucHJvdG9idWYuQ1NoYXJwU2VydmljZU9wdGlvbnM6ZAoVY3NoYXJwX21ldGhvZF9vcHRpb25zEh4uZ29vZ2xlLnByb3RvYnVmLk1ldGhvZE9wdGlvbnMY6AcgASgLMiQuZ29vZ2xlLnByb3RvYnVmLkNTaGFycE1ldGhvZE9wdGlvbnM=");
			FileDescriptor.InternalDescriptorAssigner descriptorAssigner = delegate(FileDescriptor root)
			{
				CSharpOptions.descriptor = root;
				CSharpOptions.internal__static_google_protobuf_CSharpFileOptions__Descriptor = CSharpOptions.Descriptor.MessageTypes[0];
				CSharpOptions.internal__static_google_protobuf_CSharpFileOptions__FieldAccessorTable = new FieldAccessorTable<CSharpFileOptions, CSharpFileOptions.Builder>(CSharpOptions.internal__static_google_protobuf_CSharpFileOptions__Descriptor, new string[]
				{
					"Namespace",
					"UmbrellaClassname",
					"PublicClasses",
					"MultipleFiles",
					"NestClasses",
					"CodeContracts",
					"ExpandNamespaceDirectories",
					"ClsCompliance",
					"AddSerializable",
					"GeneratePrivateCtor",
					"FileExtension",
					"UmbrellaNamespace",
					"OutputDirectory",
					"IgnoreGoogleProtobuf",
					"ServiceGeneratorType"
				});
				CSharpOptions.internal__static_google_protobuf_CSharpFieldOptions__Descriptor = CSharpOptions.Descriptor.MessageTypes[1];
				CSharpOptions.internal__static_google_protobuf_CSharpFieldOptions__FieldAccessorTable = new FieldAccessorTable<CSharpFieldOptions, CSharpFieldOptions.Builder>(CSharpOptions.internal__static_google_protobuf_CSharpFieldOptions__Descriptor, new string[]
				{
					"PropertyName"
				});
				CSharpOptions.internal__static_google_protobuf_CSharpServiceOptions__Descriptor = CSharpOptions.Descriptor.MessageTypes[2];
				CSharpOptions.internal__static_google_protobuf_CSharpServiceOptions__FieldAccessorTable = new FieldAccessorTable<CSharpServiceOptions, CSharpServiceOptions.Builder>(CSharpOptions.internal__static_google_protobuf_CSharpServiceOptions__Descriptor, new string[]
				{
					"InterfaceId"
				});
				CSharpOptions.internal__static_google_protobuf_CSharpMethodOptions__Descriptor = CSharpOptions.Descriptor.MessageTypes[3];
				CSharpOptions.internal__static_google_protobuf_CSharpMethodOptions__FieldAccessorTable = new FieldAccessorTable<CSharpMethodOptions, CSharpMethodOptions.Builder>(CSharpOptions.internal__static_google_protobuf_CSharpMethodOptions__Descriptor, new string[]
				{
					"DispatchId"
				});
				CSharpOptions.CSharpFileOptions = GeneratedSingleExtension<Google.ProtocolBuffers.DescriptorProtos.CSharpFileOptions>.CreateInstance(CSharpOptions.Descriptor.Extensions[0]);
				CSharpOptions.CSharpFieldOptions = GeneratedSingleExtension<Google.ProtocolBuffers.DescriptorProtos.CSharpFieldOptions>.CreateInstance(CSharpOptions.Descriptor.Extensions[1]);
				CSharpOptions.CsharpServiceOptions = GeneratedSingleExtension<CSharpServiceOptions>.CreateInstance(CSharpOptions.Descriptor.Extensions[2]);
				CSharpOptions.CsharpMethodOptions = GeneratedSingleExtension<CSharpMethodOptions>.CreateInstance(CSharpOptions.Descriptor.Extensions[3]);
				return null;
			};
			FileDescriptor.InternalBuildGeneratedFileFrom(descriptorData, new FileDescriptor[]
			{
				DescriptorProtoFile.Descriptor
			}, descriptorAssigner);
		}

		// Token: 0x0400003B RID: 59
		public const int CSharpFileOptionsFieldNumber = 1000;

		// Token: 0x0400003C RID: 60
		public const int CSharpFieldOptionsFieldNumber = 1000;

		// Token: 0x0400003D RID: 61
		public const int CsharpServiceOptionsFieldNumber = 1000;

		// Token: 0x0400003E RID: 62
		public const int CsharpMethodOptionsFieldNumber = 1000;

		// Token: 0x0400003F RID: 63
		public static GeneratedExtensionBase<CSharpFileOptions> CSharpFileOptions;

		// Token: 0x04000040 RID: 64
		public static GeneratedExtensionBase<CSharpFieldOptions> CSharpFieldOptions;

		// Token: 0x04000041 RID: 65
		public static GeneratedExtensionBase<CSharpServiceOptions> CsharpServiceOptions;

		// Token: 0x04000042 RID: 66
		public static GeneratedExtensionBase<CSharpMethodOptions> CsharpMethodOptions;

		// Token: 0x04000043 RID: 67
		internal static MessageDescriptor internal__static_google_protobuf_CSharpFileOptions__Descriptor;

		// Token: 0x04000044 RID: 68
		internal static FieldAccessorTable<CSharpFileOptions, CSharpFileOptions.Builder> internal__static_google_protobuf_CSharpFileOptions__FieldAccessorTable;

		// Token: 0x04000045 RID: 69
		internal static MessageDescriptor internal__static_google_protobuf_CSharpFieldOptions__Descriptor;

		// Token: 0x04000046 RID: 70
		internal static FieldAccessorTable<CSharpFieldOptions, CSharpFieldOptions.Builder> internal__static_google_protobuf_CSharpFieldOptions__FieldAccessorTable;

		// Token: 0x04000047 RID: 71
		internal static MessageDescriptor internal__static_google_protobuf_CSharpServiceOptions__Descriptor;

		// Token: 0x04000048 RID: 72
		internal static FieldAccessorTable<CSharpServiceOptions, CSharpServiceOptions.Builder> internal__static_google_protobuf_CSharpServiceOptions__FieldAccessorTable;

		// Token: 0x04000049 RID: 73
		internal static MessageDescriptor internal__static_google_protobuf_CSharpMethodOptions__Descriptor;

		// Token: 0x0400004A RID: 74
		internal static FieldAccessorTable<CSharpMethodOptions, CSharpMethodOptions.Builder> internal__static_google_protobuf_CSharpMethodOptions__FieldAccessorTable;

		// Token: 0x0400004B RID: 75
		private static FileDescriptor descriptor;
	}
}
