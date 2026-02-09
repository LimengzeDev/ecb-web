using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace Google.ProtocolBuffers.DescriptorProtos
{
	// Token: 0x02000041 RID: 65
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	public static class DescriptorProtoFile
	{
		// Token: 0x06000474 RID: 1140 RVA: 0x0000B293 File Offset: 0x00009493
		public static void RegisterAllExtensions(ExtensionRegistry registry)
		{
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000B295 File Offset: 0x00009495
		public static FileDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.descriptor;
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0000B8C8 File Offset: 0x00009AC8
		static DescriptorProtoFile()
		{
			byte[] descriptorData = Convert.FromBase64String("CiBnb29nbGUvcHJvdG9idWYvZGVzY3JpcHRvci5wcm90bxIPZ29vZ2xlLnByb3RvYnVmIkcKEUZpbGVEZXNjcmlwdG9yU2V0EjIKBGZpbGUYASADKAsyJC5nb29nbGUucHJvdG9idWYuRmlsZURlc2NyaXB0b3JQcm90byKXAwoTRmlsZURlc2NyaXB0b3JQcm90bxIMCgRuYW1lGAEgASgJEg8KB3BhY2thZ2UYAiABKAkSEgoKZGVwZW5kZW5jeRgDIAMoCRI2CgxtZXNzYWdlX3R5cGUYBCADKAsyIC5nb29nbGUucHJvdG9idWYuRGVzY3JpcHRvclByb3RvEjcKCWVudW1fdHlwZRgFIAMoCzIkLmdvb2dsZS5wcm90b2J1Zi5FbnVtRGVzY3JpcHRvclByb3RvEjgKB3NlcnZpY2UYBiADKAsyJy5nb29nbGUucHJvdG9idWYuU2VydmljZURlc2NyaXB0b3JQcm90bxI4CglleHRlbnNpb24YByADKAsyJS5nb29nbGUucHJvdG9idWYuRmllbGREZXNjcmlwdG9yUHJvdG8SLQoHb3B0aW9ucxgIIAEoCzIcLmdvb2dsZS5wcm90b2J1Zi5GaWxlT3B0aW9ucxI5ChBzb3VyY2VfY29kZV9pbmZvGAkgASgLMh8uZ29vZ2xlLnByb3RvYnVmLlNvdXJjZUNvZGVJbmZvIqkDCg9EZXNjcmlwdG9yUHJvdG8SDAoEbmFtZRgBIAEoCRI0CgVmaWVsZBgCIAMoCzIlLmdvb2dsZS5wcm90b2J1Zi5GaWVsZERlc2NyaXB0b3JQcm90bxI4CglleHRlbnNpb24YBiADKAsyJS5nb29nbGUucHJvdG9idWYuRmllbGREZXNjcmlwdG9yUHJvdG8SNQoLbmVzdGVkX3R5cGUYAyADKAsyIC5nb29nbGUucHJvdG9idWYuRGVzY3JpcHRvclByb3RvEjcKCWVudW1fdHlwZRgEIAMoCzIkLmdvb2dsZS5wcm90b2J1Zi5FbnVtRGVzY3JpcHRvclByb3RvEkgKD2V4dGVuc2lvbl9yYW5nZRgFIAMoCzIvLmdvb2dsZS5wcm90b2J1Zi5EZXNjcmlwdG9yUHJvdG8uRXh0ZW5zaW9uUmFuZ2USMAoHb3B0aW9ucxgHIAEoCzIfLmdvb2dsZS5wcm90b2J1Zi5NZXNzYWdlT3B0aW9ucxosCg5FeHRlbnNpb25SYW5nZRINCgVzdGFydBgBIAEoBRILCgNlbmQYAiABKAUilAUKFEZpZWxkRGVzY3JpcHRvclByb3RvEgwKBG5hbWUYASABKAkSDgoGbnVtYmVyGAMgASgFEjoKBWxhYmVsGAQgASgOMisuZ29vZ2xlLnByb3RvYnVmLkZpZWxkRGVzY3JpcHRvclByb3RvLkxhYmVsEjgKBHR5cGUYBSABKA4yKi5nb29nbGUucHJvdG9idWYuRmllbGREZXNjcmlwdG9yUHJvdG8uVHlwZRIRCgl0eXBlX25hbWUYBiABKAkSEAoIZXh0ZW5kZWUYAiABKAkSFQoNZGVmYXVsdF92YWx1ZRgHIAEoCRIuCgdvcHRpb25zGAggASgLMh0uZ29vZ2xlLnByb3RvYnVmLkZpZWxkT3B0aW9ucyK2AgoEVHlwZRIPCgtUWVBFX0RPVUJMRRABEg4KClRZUEVfRkxPQVQQAhIOCgpUWVBFX0lOVDY0EAMSDwoLVFlQRV9VSU5UNjQQBBIOCgpUWVBFX0lOVDMyEAUSEAoMVFlQRV9GSVhFRDY0EAYSEAoMVFlQRV9GSVhFRDMyEAcSDQoJVFlQRV9CT09MEAgSDwoLVFlQRV9TVFJJTkcQCRIOCgpUWVBFX0dST1VQEAoSEAoMVFlQRV9NRVNTQUdFEAsSDgoKVFlQRV9CWVRFUxAMEg8KC1RZUEVfVUlOVDMyEA0SDQoJVFlQRV9FTlVNEA4SEQoNVFlQRV9TRklYRUQzMhAPEhEKDVRZUEVfU0ZJWEVENjQQEBIPCgtUWVBFX1NJTlQzMhAREg8KC1RZUEVfU0lOVDY0EBIiQwoFTGFiZWwSEgoOTEFCRUxfT1BUSU9OQUwQARISCg5MQUJFTF9SRVFVSVJFRBACEhIKDkxBQkVMX1JFUEVBVEVEEAMijAEKE0VudW1EZXNjcmlwdG9yUHJvdG8SDAoEbmFtZRgBIAEoCRI4CgV2YWx1ZRgCIAMoCzIpLmdvb2dsZS5wcm90b2J1Zi5FbnVtVmFsdWVEZXNjcmlwdG9yUHJvdG8SLQoHb3B0aW9ucxgDIAEoCzIcLmdvb2dsZS5wcm90b2J1Zi5FbnVtT3B0aW9ucyJsChhFbnVtVmFsdWVEZXNjcmlwdG9yUHJvdG8SDAoEbmFtZRgBIAEoCRIOCgZudW1iZXIYAiABKAUSMgoHb3B0aW9ucxgDIAEoCzIhLmdvb2dsZS5wcm90b2J1Zi5FbnVtVmFsdWVPcHRpb25zIpABChZTZXJ2aWNlRGVzY3JpcHRvclByb3RvEgwKBG5hbWUYASABKAkSNgoGbWV0aG9kGAIgAygLMiYuZ29vZ2xlLnByb3RvYnVmLk1ldGhvZERlc2NyaXB0b3JQcm90bxIwCgdvcHRpb25zGAMgASgLMh8uZ29vZ2xlLnByb3RvYnVmLlNlcnZpY2VPcHRpb25zIn8KFU1ldGhvZERlc2NyaXB0b3JQcm90bxIMCgRuYW1lGAEgASgJEhIKCmlucHV0X3R5cGUYAiABKAkSEwoLb3V0cHV0X3R5cGUYAyABKAkSLwoHb3B0aW9ucxgEIAEoCzIeLmdvb2dsZS5wcm90b2J1Zi5NZXRob2RPcHRpb25zItUDCgtGaWxlT3B0aW9ucxIUCgxqYXZhX3BhY2thZ2UYASABKAkSHAoUamF2YV9vdXRlcl9jbGFzc25hbWUYCCABKAkSIgoTamF2YV9tdWx0aXBsZV9maWxlcxgKIAEoCDoFZmFsc2USLAodamF2YV9nZW5lcmF0ZV9lcXVhbHNfYW5kX2hhc2gYFCABKAg6BWZhbHNlEkYKDG9wdGltaXplX2ZvchgJIAEoDjIpLmdvb2dsZS5wcm90b2J1Zi5GaWxlT3B0aW9ucy5PcHRpbWl6ZU1vZGU6BVNQRUVEEiIKE2NjX2dlbmVyaWNfc2VydmljZXMYECABKAg6BWZhbHNlEiQKFWphdmFfZ2VuZXJpY19zZXJ2aWNlcxgRIAEoCDoFZmFsc2USIgoTcHlfZ2VuZXJpY19zZXJ2aWNlcxgSIAEoCDoFZmFsc2USQwoUdW5pbnRlcnByZXRlZF9vcHRpb24Y5wcgAygLMiQuZ29vZ2xlLnByb3RvYnVmLlVuaW50ZXJwcmV0ZWRPcHRpb24iOgoMT3B0aW1pemVNb2RlEgkKBVNQRUVEEAESDQoJQ09ERV9TSVpFEAISEAoMTElURV9SVU5USU1FEAMqCQjoBxCAgICAAiK4AQoOTWVzc2FnZU9wdGlvbnMSJgoXbWVzc2FnZV9zZXRfd2lyZV9mb3JtYXQYASABKAg6BWZhbHNlEi4KH25vX3N0YW5kYXJkX2Rlc2NyaXB0b3JfYWNjZXNzb3IYAiABKAg6BWZhbHNlEkMKFHVuaW50ZXJwcmV0ZWRfb3B0aW9uGOcHIAMoCzIkLmdvb2dsZS5wcm90b2J1Zi5VbmludGVycHJldGVkT3B0aW9uKgkI6AcQgICAgAIilAIKDEZpZWxkT3B0aW9ucxI6CgVjdHlwZRgBIAEoDjIjLmdvb2dsZS5wcm90b2J1Zi5GaWVsZE9wdGlvbnMuQ1R5cGU6BlNUUklORxIOCgZwYWNrZWQYAiABKAgSGQoKZGVwcmVjYXRlZBgDIAEoCDoFZmFsc2USHAoUZXhwZXJpbWVudGFsX21hcF9rZXkYCSABKAkSQwoUdW5pbnRlcnByZXRlZF9vcHRpb24Y5wcgAygLMiQuZ29vZ2xlLnByb3RvYnVmLlVuaW50ZXJwcmV0ZWRPcHRpb24iLwoFQ1R5cGUSCgoGU1RSSU5HEAASCAoEQ09SRBABEhAKDFNUUklOR19QSUVDRRACKgkI6AcQgICAgAIiXQoLRW51bU9wdGlvbnMSQwoUdW5pbnRlcnByZXRlZF9vcHRpb24Y5wcgAygLMiQuZ29vZ2xlLnByb3RvYnVmLlVuaW50ZXJwcmV0ZWRPcHRpb24qCQjoBxCAgICAAiJiChBFbnVtVmFsdWVPcHRpb25zEkMKFHVuaW50ZXJwcmV0ZWRfb3B0aW9uGOcHIAMoCzIkLmdvb2dsZS5wcm90b2J1Zi5VbmludGVycHJldGVkT3B0aW9uKgkI6AcQgICAgAIiYAoOU2VydmljZU9wdGlvbnMSQwoUdW5pbnRlcnByZXRlZF9vcHRpb24Y5wcgAygLMiQuZ29vZ2xlLnByb3RvYnVmLlVuaW50ZXJwcmV0ZWRPcHRpb24qCQjoBxCAgICAAiJfCg1NZXRob2RPcHRpb25zEkMKFHVuaW50ZXJwcmV0ZWRfb3B0aW9uGOcHIAMoCzIkLmdvb2dsZS5wcm90b2J1Zi5VbmludGVycHJldGVkT3B0aW9uKgkI6AcQgICAgAIingIKE1VuaW50ZXJwcmV0ZWRPcHRpb24SOwoEbmFtZRgCIAMoCzItLmdvb2dsZS5wcm90b2J1Zi5VbmludGVycHJldGVkT3B0aW9uLk5hbWVQYXJ0EhgKEGlkZW50aWZpZXJfdmFsdWUYAyABKAkSGgoScG9zaXRpdmVfaW50X3ZhbHVlGAQgASgEEhoKEm5lZ2F0aXZlX2ludF92YWx1ZRgFIAEoAxIUCgxkb3VibGVfdmFsdWUYBiABKAESFAoMc3RyaW5nX3ZhbHVlGAcgASgMEhcKD2FnZ3JlZ2F0ZV92YWx1ZRgIIAEoCRozCghOYW1lUGFydBIRCgluYW1lX3BhcnQYASACKAkSFAoMaXNfZXh0ZW5zaW9uGAIgAigIInwKDlNvdXJjZUNvZGVJbmZvEjoKCGxvY2F0aW9uGAEgAygLMiguZ29vZ2xlLnByb3RvYnVmLlNvdXJjZUNvZGVJbmZvLkxvY2F0aW9uGi4KCExvY2F0aW9uEhAKBHBhdGgYASADKAVCAhABEhAKBHNwYW4YAiADKAVCAhABQikKE2NvbS5nb29nbGUucHJvdG9idWZCEERlc2NyaXB0b3JQcm90b3NIAQ==");
			FileDescriptor.InternalDescriptorAssigner descriptorAssigner = delegate(FileDescriptor root)
			{
				DescriptorProtoFile.descriptor = root;
				DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorSet__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[0];
				DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorSet__FieldAccessorTable = new FieldAccessorTable<FileDescriptorSet, FileDescriptorSet.Builder>(DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorSet__Descriptor, new string[]
				{
					"File"
				});
				DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorProto__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[1];
				DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorProto__FieldAccessorTable = new FieldAccessorTable<FileDescriptorProto, FileDescriptorProto.Builder>(DescriptorProtoFile.internal__static_google_protobuf_FileDescriptorProto__Descriptor, new string[]
				{
					"Name",
					"Package",
					"Dependency",
					"MessageType",
					"EnumType",
					"Service",
					"Extension",
					"Options",
					"SourceCodeInfo"
				});
				DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[2];
				DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto__FieldAccessorTable = new FieldAccessorTable<DescriptorProto, DescriptorProto.Builder>(DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto__Descriptor, new string[]
				{
					"Name",
					"Field",
					"Extension",
					"NestedType",
					"EnumType",
					"ExtensionRange",
					"Options"
				});
				DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto_ExtensionRange__Descriptor = DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto__Descriptor.NestedTypes[0];
				DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto_ExtensionRange__FieldAccessorTable = new FieldAccessorTable<DescriptorProto.Types.ExtensionRange, DescriptorProto.Types.ExtensionRange.Builder>(DescriptorProtoFile.internal__static_google_protobuf_DescriptorProto_ExtensionRange__Descriptor, new string[]
				{
					"Start",
					"End"
				});
				DescriptorProtoFile.internal__static_google_protobuf_FieldDescriptorProto__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[3];
				DescriptorProtoFile.internal__static_google_protobuf_FieldDescriptorProto__FieldAccessorTable = new FieldAccessorTable<FieldDescriptorProto, FieldDescriptorProto.Builder>(DescriptorProtoFile.internal__static_google_protobuf_FieldDescriptorProto__Descriptor, new string[]
				{
					"Name",
					"Number",
					"Label",
					"Type",
					"TypeName",
					"Extendee",
					"DefaultValue",
					"Options"
				});
				DescriptorProtoFile.internal__static_google_protobuf_EnumDescriptorProto__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[4];
				DescriptorProtoFile.internal__static_google_protobuf_EnumDescriptorProto__FieldAccessorTable = new FieldAccessorTable<EnumDescriptorProto, EnumDescriptorProto.Builder>(DescriptorProtoFile.internal__static_google_protobuf_EnumDescriptorProto__Descriptor, new string[]
				{
					"Name",
					"Value",
					"Options"
				});
				DescriptorProtoFile.internal__static_google_protobuf_EnumValueDescriptorProto__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[5];
				DescriptorProtoFile.internal__static_google_protobuf_EnumValueDescriptorProto__FieldAccessorTable = new FieldAccessorTable<EnumValueDescriptorProto, EnumValueDescriptorProto.Builder>(DescriptorProtoFile.internal__static_google_protobuf_EnumValueDescriptorProto__Descriptor, new string[]
				{
					"Name",
					"Number",
					"Options"
				});
				DescriptorProtoFile.internal__static_google_protobuf_ServiceDescriptorProto__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[6];
				DescriptorProtoFile.internal__static_google_protobuf_ServiceDescriptorProto__FieldAccessorTable = new FieldAccessorTable<ServiceDescriptorProto, ServiceDescriptorProto.Builder>(DescriptorProtoFile.internal__static_google_protobuf_ServiceDescriptorProto__Descriptor, new string[]
				{
					"Name",
					"Method",
					"Options"
				});
				DescriptorProtoFile.internal__static_google_protobuf_MethodDescriptorProto__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[7];
				DescriptorProtoFile.internal__static_google_protobuf_MethodDescriptorProto__FieldAccessorTable = new FieldAccessorTable<MethodDescriptorProto, MethodDescriptorProto.Builder>(DescriptorProtoFile.internal__static_google_protobuf_MethodDescriptorProto__Descriptor, new string[]
				{
					"Name",
					"InputType",
					"OutputType",
					"Options"
				});
				DescriptorProtoFile.internal__static_google_protobuf_FileOptions__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[8];
				DescriptorProtoFile.internal__static_google_protobuf_FileOptions__FieldAccessorTable = new FieldAccessorTable<FileOptions, FileOptions.Builder>(DescriptorProtoFile.internal__static_google_protobuf_FileOptions__Descriptor, new string[]
				{
					"JavaPackage",
					"JavaOuterClassname",
					"JavaMultipleFiles",
					"JavaGenerateEqualsAndHash",
					"OptimizeFor",
					"CcGenericServices",
					"JavaGenericServices",
					"PyGenericServices",
					"UninterpretedOption"
				});
				DescriptorProtoFile.internal__static_google_protobuf_MessageOptions__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[9];
				DescriptorProtoFile.internal__static_google_protobuf_MessageOptions__FieldAccessorTable = new FieldAccessorTable<MessageOptions, MessageOptions.Builder>(DescriptorProtoFile.internal__static_google_protobuf_MessageOptions__Descriptor, new string[]
				{
					"MessageSetWireFormat",
					"NoStandardDescriptorAccessor",
					"UninterpretedOption"
				});
				DescriptorProtoFile.internal__static_google_protobuf_FieldOptions__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[10];
				DescriptorProtoFile.internal__static_google_protobuf_FieldOptions__FieldAccessorTable = new FieldAccessorTable<FieldOptions, FieldOptions.Builder>(DescriptorProtoFile.internal__static_google_protobuf_FieldOptions__Descriptor, new string[]
				{
					"Ctype",
					"Packed",
					"Deprecated",
					"ExperimentalMapKey",
					"UninterpretedOption"
				});
				DescriptorProtoFile.internal__static_google_protobuf_EnumOptions__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[11];
				DescriptorProtoFile.internal__static_google_protobuf_EnumOptions__FieldAccessorTable = new FieldAccessorTable<EnumOptions, EnumOptions.Builder>(DescriptorProtoFile.internal__static_google_protobuf_EnumOptions__Descriptor, new string[]
				{
					"UninterpretedOption"
				});
				DescriptorProtoFile.internal__static_google_protobuf_EnumValueOptions__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[12];
				DescriptorProtoFile.internal__static_google_protobuf_EnumValueOptions__FieldAccessorTable = new FieldAccessorTable<EnumValueOptions, EnumValueOptions.Builder>(DescriptorProtoFile.internal__static_google_protobuf_EnumValueOptions__Descriptor, new string[]
				{
					"UninterpretedOption"
				});
				DescriptorProtoFile.internal__static_google_protobuf_ServiceOptions__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[13];
				DescriptorProtoFile.internal__static_google_protobuf_ServiceOptions__FieldAccessorTable = new FieldAccessorTable<ServiceOptions, ServiceOptions.Builder>(DescriptorProtoFile.internal__static_google_protobuf_ServiceOptions__Descriptor, new string[]
				{
					"UninterpretedOption"
				});
				DescriptorProtoFile.internal__static_google_protobuf_MethodOptions__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[14];
				DescriptorProtoFile.internal__static_google_protobuf_MethodOptions__FieldAccessorTable = new FieldAccessorTable<MethodOptions, MethodOptions.Builder>(DescriptorProtoFile.internal__static_google_protobuf_MethodOptions__Descriptor, new string[]
				{
					"UninterpretedOption"
				});
				DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[15];
				DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption__FieldAccessorTable = new FieldAccessorTable<UninterpretedOption, UninterpretedOption.Builder>(DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption__Descriptor, new string[]
				{
					"Name",
					"IdentifierValue",
					"PositiveIntValue",
					"NegativeIntValue",
					"DoubleValue",
					"StringValue",
					"AggregateValue"
				});
				DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption_NamePart__Descriptor = DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption__Descriptor.NestedTypes[0];
				DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption_NamePart__FieldAccessorTable = new FieldAccessorTable<UninterpretedOption.Types.NamePart, UninterpretedOption.Types.NamePart.Builder>(DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption_NamePart__Descriptor, new string[]
				{
					"NamePart_",
					"IsExtension"
				});
				DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo__Descriptor = DescriptorProtoFile.Descriptor.MessageTypes[16];
				DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo__FieldAccessorTable = new FieldAccessorTable<SourceCodeInfo, SourceCodeInfo.Builder>(DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo__Descriptor, new string[]
				{
					"Location"
				});
				DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo_Location__Descriptor = DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo__Descriptor.NestedTypes[0];
				DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo_Location__FieldAccessorTable = new FieldAccessorTable<SourceCodeInfo.Types.Location, SourceCodeInfo.Types.Location.Builder>(DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo_Location__Descriptor, new string[]
				{
					"Path",
					"Span"
				});
				return null;
			};
			FileDescriptor.InternalBuildGeneratedFileFrom(descriptorData, new FileDescriptor[0], descriptorAssigner);
		}

		// Token: 0x040000A0 RID: 160
		internal static MessageDescriptor internal__static_google_protobuf_FileDescriptorSet__Descriptor;

		// Token: 0x040000A1 RID: 161
		internal static FieldAccessorTable<FileDescriptorSet, FileDescriptorSet.Builder> internal__static_google_protobuf_FileDescriptorSet__FieldAccessorTable;

		// Token: 0x040000A2 RID: 162
		internal static MessageDescriptor internal__static_google_protobuf_FileDescriptorProto__Descriptor;

		// Token: 0x040000A3 RID: 163
		internal static FieldAccessorTable<FileDescriptorProto, FileDescriptorProto.Builder> internal__static_google_protobuf_FileDescriptorProto__FieldAccessorTable;

		// Token: 0x040000A4 RID: 164
		internal static MessageDescriptor internal__static_google_protobuf_DescriptorProto__Descriptor;

		// Token: 0x040000A5 RID: 165
		internal static FieldAccessorTable<DescriptorProto, DescriptorProto.Builder> internal__static_google_protobuf_DescriptorProto__FieldAccessorTable;

		// Token: 0x040000A6 RID: 166
		internal static MessageDescriptor internal__static_google_protobuf_DescriptorProto_ExtensionRange__Descriptor;

		// Token: 0x040000A7 RID: 167
		internal static FieldAccessorTable<DescriptorProto.Types.ExtensionRange, DescriptorProto.Types.ExtensionRange.Builder> internal__static_google_protobuf_DescriptorProto_ExtensionRange__FieldAccessorTable;

		// Token: 0x040000A8 RID: 168
		internal static MessageDescriptor internal__static_google_protobuf_FieldDescriptorProto__Descriptor;

		// Token: 0x040000A9 RID: 169
		internal static FieldAccessorTable<FieldDescriptorProto, FieldDescriptorProto.Builder> internal__static_google_protobuf_FieldDescriptorProto__FieldAccessorTable;

		// Token: 0x040000AA RID: 170
		internal static MessageDescriptor internal__static_google_protobuf_EnumDescriptorProto__Descriptor;

		// Token: 0x040000AB RID: 171
		internal static FieldAccessorTable<EnumDescriptorProto, EnumDescriptorProto.Builder> internal__static_google_protobuf_EnumDescriptorProto__FieldAccessorTable;

		// Token: 0x040000AC RID: 172
		internal static MessageDescriptor internal__static_google_protobuf_EnumValueDescriptorProto__Descriptor;

		// Token: 0x040000AD RID: 173
		internal static FieldAccessorTable<EnumValueDescriptorProto, EnumValueDescriptorProto.Builder> internal__static_google_protobuf_EnumValueDescriptorProto__FieldAccessorTable;

		// Token: 0x040000AE RID: 174
		internal static MessageDescriptor internal__static_google_protobuf_ServiceDescriptorProto__Descriptor;

		// Token: 0x040000AF RID: 175
		internal static FieldAccessorTable<ServiceDescriptorProto, ServiceDescriptorProto.Builder> internal__static_google_protobuf_ServiceDescriptorProto__FieldAccessorTable;

		// Token: 0x040000B0 RID: 176
		internal static MessageDescriptor internal__static_google_protobuf_MethodDescriptorProto__Descriptor;

		// Token: 0x040000B1 RID: 177
		internal static FieldAccessorTable<MethodDescriptorProto, MethodDescriptorProto.Builder> internal__static_google_protobuf_MethodDescriptorProto__FieldAccessorTable;

		// Token: 0x040000B2 RID: 178
		internal static MessageDescriptor internal__static_google_protobuf_FileOptions__Descriptor;

		// Token: 0x040000B3 RID: 179
		internal static FieldAccessorTable<FileOptions, FileOptions.Builder> internal__static_google_protobuf_FileOptions__FieldAccessorTable;

		// Token: 0x040000B4 RID: 180
		internal static MessageDescriptor internal__static_google_protobuf_MessageOptions__Descriptor;

		// Token: 0x040000B5 RID: 181
		internal static FieldAccessorTable<MessageOptions, MessageOptions.Builder> internal__static_google_protobuf_MessageOptions__FieldAccessorTable;

		// Token: 0x040000B6 RID: 182
		internal static MessageDescriptor internal__static_google_protobuf_FieldOptions__Descriptor;

		// Token: 0x040000B7 RID: 183
		internal static FieldAccessorTable<FieldOptions, FieldOptions.Builder> internal__static_google_protobuf_FieldOptions__FieldAccessorTable;

		// Token: 0x040000B8 RID: 184
		internal static MessageDescriptor internal__static_google_protobuf_EnumOptions__Descriptor;

		// Token: 0x040000B9 RID: 185
		internal static FieldAccessorTable<EnumOptions, EnumOptions.Builder> internal__static_google_protobuf_EnumOptions__FieldAccessorTable;

		// Token: 0x040000BA RID: 186
		internal static MessageDescriptor internal__static_google_protobuf_EnumValueOptions__Descriptor;

		// Token: 0x040000BB RID: 187
		internal static FieldAccessorTable<EnumValueOptions, EnumValueOptions.Builder> internal__static_google_protobuf_EnumValueOptions__FieldAccessorTable;

		// Token: 0x040000BC RID: 188
		internal static MessageDescriptor internal__static_google_protobuf_ServiceOptions__Descriptor;

		// Token: 0x040000BD RID: 189
		internal static FieldAccessorTable<ServiceOptions, ServiceOptions.Builder> internal__static_google_protobuf_ServiceOptions__FieldAccessorTable;

		// Token: 0x040000BE RID: 190
		internal static MessageDescriptor internal__static_google_protobuf_MethodOptions__Descriptor;

		// Token: 0x040000BF RID: 191
		internal static FieldAccessorTable<MethodOptions, MethodOptions.Builder> internal__static_google_protobuf_MethodOptions__FieldAccessorTable;

		// Token: 0x040000C0 RID: 192
		internal static MessageDescriptor internal__static_google_protobuf_UninterpretedOption__Descriptor;

		// Token: 0x040000C1 RID: 193
		internal static FieldAccessorTable<UninterpretedOption, UninterpretedOption.Builder> internal__static_google_protobuf_UninterpretedOption__FieldAccessorTable;

		// Token: 0x040000C2 RID: 194
		internal static MessageDescriptor internal__static_google_protobuf_UninterpretedOption_NamePart__Descriptor;

		// Token: 0x040000C3 RID: 195
		internal static FieldAccessorTable<UninterpretedOption.Types.NamePart, UninterpretedOption.Types.NamePart.Builder> internal__static_google_protobuf_UninterpretedOption_NamePart__FieldAccessorTable;

		// Token: 0x040000C4 RID: 196
		internal static MessageDescriptor internal__static_google_protobuf_SourceCodeInfo__Descriptor;

		// Token: 0x040000C5 RID: 197
		internal static FieldAccessorTable<SourceCodeInfo, SourceCodeInfo.Builder> internal__static_google_protobuf_SourceCodeInfo__FieldAccessorTable;

		// Token: 0x040000C6 RID: 198
		internal static MessageDescriptor internal__static_google_protobuf_SourceCodeInfo_Location__Descriptor;

		// Token: 0x040000C7 RID: 199
		internal static FieldAccessorTable<SourceCodeInfo.Types.Location, SourceCodeInfo.Types.Location.Builder> internal__static_google_protobuf_SourceCodeInfo_Location__FieldAccessorTable;

		// Token: 0x040000C8 RID: 200
		private static FileDescriptor descriptor;
	}
}
