using System;
using System.Collections.Generic;
using System.Reflection;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.DescriptorProtos;

namespace Google.ProtocolBuffers.Descriptors
{
	// Token: 0x02000084 RID: 132
	public sealed class FieldDescriptor : IndexedDescriptorBase<FieldDescriptorProto, FieldOptions>, IComparable<FieldDescriptor>, IFieldDescriptorLite, IComparable<IFieldDescriptorLite>
	{
		// Token: 0x06000A62 RID: 2658 RVA: 0x00017C0C File Offset: 0x00015E0C
		internal FieldDescriptor(FieldDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, bool isExtension) : base(proto, file, DescriptorBase<FieldDescriptorProto, FieldOptions>.ComputeFullName(file, parent, proto.Name), index)
		{
			if (proto.HasType)
			{
				this.fieldType = FieldDescriptor.GetFieldTypeFromProtoType(proto.Type);
				this.mappedType = FieldDescriptor.FieldTypeToMappedTypeMap[this.fieldType];
			}
			if (this.FieldNumber <= 0)
			{
				throw new DescriptorValidationException(this, "Field numbers must be positive integers.");
			}
			if (isExtension)
			{
				if (!proto.HasExtendee)
				{
					throw new DescriptorValidationException(this, "FieldDescriptorProto.Extendee not set for extension field.");
				}
				this.containingType = null;
				if (parent != null)
				{
					this.extensionScope = parent;
				}
				else
				{
					this.extensionScope = null;
				}
			}
			else
			{
				if (proto.HasExtendee)
				{
					throw new DescriptorValidationException(this, "FieldDescriptorProto.Extendee set for non-extension field.");
				}
				this.containingType = parent;
				this.extensionScope = null;
			}
			file.DescriptorPool.AddSymbol(this);
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00017CE4 File Offset: 0x00015EE4
		private CSharpFieldOptions BuildOrFakeCSharpOptions()
		{
			if (base.File.Proto.Name == "google/protobuf/csharp_options.proto")
			{
				if (base.Name == "csharp_field_options")
				{
					return new CSharpFieldOptions.Builder
					{
						PropertyName = "CSharpFieldOptions"
					}.Build();
				}
				if (base.Name == "csharp_file_options")
				{
					return new CSharpFieldOptions.Builder
					{
						PropertyName = "CSharpFileOptions"
					}.Build();
				}
			}
			CSharpFieldOptions.Builder builder = CSharpFieldOptions.CreateBuilder();
			if (base.Proto.Options.HasExtension<CSharpFieldOptions>(Google.ProtocolBuffers.DescriptorProtos.CSharpOptions.CSharpFieldOptions))
			{
				builder.MergeFrom(base.Proto.Options.GetExtension<CSharpFieldOptions>(Google.ProtocolBuffers.DescriptorProtos.CSharpOptions.CSharpFieldOptions));
			}
			if (!builder.HasPropertyName)
			{
				string input = (this.FieldType == FieldType.Group) ? this.MessageType.Name : base.Name;
				string text = NameHelpers.UnderscoresToPascalCase(input);
				if (text == this.ContainingType.Name)
				{
					text += "_";
				}
				builder.PropertyName = text;
			}
			return builder.Build();
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00017DF8 File Offset: 0x00015FF8
		private static FieldType GetFieldTypeFromProtoType(FieldDescriptorProto.Types.Type type)
		{
			switch (type)
			{
			case FieldDescriptorProto.Types.Type.TYPE_DOUBLE:
				return FieldType.Double;
			case FieldDescriptorProto.Types.Type.TYPE_FLOAT:
				return FieldType.Float;
			case FieldDescriptorProto.Types.Type.TYPE_INT64:
				return FieldType.Int64;
			case FieldDescriptorProto.Types.Type.TYPE_UINT64:
				return FieldType.UInt64;
			case FieldDescriptorProto.Types.Type.TYPE_INT32:
				return FieldType.Int32;
			case FieldDescriptorProto.Types.Type.TYPE_FIXED64:
				return FieldType.Fixed64;
			case FieldDescriptorProto.Types.Type.TYPE_FIXED32:
				return FieldType.Fixed32;
			case FieldDescriptorProto.Types.Type.TYPE_BOOL:
				return FieldType.Bool;
			case FieldDescriptorProto.Types.Type.TYPE_STRING:
				return FieldType.String;
			case FieldDescriptorProto.Types.Type.TYPE_GROUP:
				return FieldType.Group;
			case FieldDescriptorProto.Types.Type.TYPE_MESSAGE:
				return FieldType.Message;
			case FieldDescriptorProto.Types.Type.TYPE_BYTES:
				return FieldType.Bytes;
			case FieldDescriptorProto.Types.Type.TYPE_UINT32:
				return FieldType.UInt32;
			case FieldDescriptorProto.Types.Type.TYPE_ENUM:
				return FieldType.Enum;
			case FieldDescriptorProto.Types.Type.TYPE_SFIXED32:
				return FieldType.SFixed32;
			case FieldDescriptorProto.Types.Type.TYPE_SFIXED64:
				return FieldType.SFixed64;
			case FieldDescriptorProto.Types.Type.TYPE_SINT32:
				return FieldType.SInt32;
			case FieldDescriptorProto.Types.Type.TYPE_SINT64:
				return FieldType.SInt64;
			default:
				throw new ArgumentException("Invalid type specified");
			}
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00017E90 File Offset: 0x00016090
		private static object GetDefaultValueForMappedType(MappedType type)
		{
			switch (type)
			{
			case MappedType.Int32:
				return 0;
			case MappedType.Int64:
				return 0L;
			case MappedType.UInt32:
				return 0U;
			case MappedType.UInt64:
				return 0UL;
			case MappedType.Single:
				return 0f;
			case MappedType.Double:
				return 0.0;
			case MappedType.Boolean:
				return false;
			case MappedType.String:
				return "";
			case MappedType.ByteString:
				return ByteString.Empty;
			case MappedType.Message:
				return null;
			case MappedType.Enum:
				return null;
			default:
				throw new ArgumentException("Invalid type specified");
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00017F2C File Offset: 0x0001612C
		public bool IsRequired
		{
			get
			{
				return base.Proto.Label == FieldDescriptorProto.Types.Label.LABEL_REQUIRED;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x00017F3C File Offset: 0x0001613C
		public bool IsOptional
		{
			get
			{
				return base.Proto.Label == FieldDescriptorProto.Types.Label.LABEL_OPTIONAL;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00017F4C File Offset: 0x0001614C
		public bool IsRepeated
		{
			get
			{
				return base.Proto.Label == FieldDescriptorProto.Types.Label.LABEL_REPEATED;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00017F5C File Offset: 0x0001615C
		public bool IsPacked
		{
			get
			{
				return base.Proto.Options.Packed;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00017F6E File Offset: 0x0001616E
		public bool HasDefaultValue
		{
			get
			{
				return base.Proto.HasDefaultValue;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00017F7B File Offset: 0x0001617B
		public object DefaultValue
		{
			get
			{
				if (this.MappedType == MappedType.Message)
				{
					throw new InvalidOperationException("FieldDescriptor.DefaultValue called on an embedded message field.");
				}
				return this.defaultValue;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00017F98 File Offset: 0x00016198
		public bool IsExtension
		{
			get
			{
				return base.Proto.HasExtendee;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x00017FA5 File Offset: 0x000161A5
		public MessageDescriptor ContainingType
		{
			get
			{
				return this.containingType;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00017FB0 File Offset: 0x000161B0
		public CSharpFieldOptions CSharpOptions
		{
			get
			{
				lock (this.optionsLock)
				{
					if (this.csharpFieldOptions == null)
					{
						this.csharpFieldOptions = this.BuildOrFakeCSharpOptions();
					}
				}
				return this.csharpFieldOptions;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x00018000 File Offset: 0x00016200
		public MessageDescriptor ExtensionScope
		{
			get
			{
				if (!this.IsExtension)
				{
					throw new InvalidOperationException("This field is not an extension.");
				}
				return this.extensionScope;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x0001801B File Offset: 0x0001621B
		public MappedType MappedType
		{
			get
			{
				return this.mappedType;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00018023 File Offset: 0x00016223
		public FieldType FieldType
		{
			get
			{
				return this.fieldType;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0001802B File Offset: 0x0001622B
		public bool IsCLSCompliant
		{
			get
			{
				return this.mappedType != MappedType.UInt32 && this.mappedType != MappedType.UInt64 && !NameHelpers.UnderscoresToPascalCase(base.Name).StartsWith("_");
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00018059 File Offset: 0x00016259
		public int FieldNumber
		{
			get
			{
				return base.Proto.Number;
			}
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00018066 File Offset: 0x00016266
		public int CompareTo(FieldDescriptor other)
		{
			if (other.containingType != this.containingType)
			{
				throw new ArgumentException("FieldDescriptors can only be compared to other FieldDescriptors for fields of the same message type.");
			}
			return this.FieldNumber - other.FieldNumber;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0001808E File Offset: 0x0001628E
		public int CompareTo(IFieldDescriptorLite other)
		{
			return this.FieldNumber - other.FieldNumber;
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0001809D File Offset: 0x0001629D
		IEnumLiteMap IFieldDescriptorLite.EnumType
		{
			get
			{
				return this.EnumType;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x000180A5 File Offset: 0x000162A5
		bool IFieldDescriptorLite.MessageSetWireFormat
		{
			get
			{
				return this.ContainingType.Options.MessageSetWireFormat;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x000180B7 File Offset: 0x000162B7
		public EnumDescriptor EnumType
		{
			get
			{
				if (this.MappedType != MappedType.Enum)
				{
					throw new InvalidOperationException("EnumType is only valid for enum fields.");
				}
				return this.enumType;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x000180D4 File Offset: 0x000162D4
		public MessageDescriptor MessageType
		{
			get
			{
				if (this.MappedType != MappedType.Message)
				{
					throw new InvalidOperationException("MessageType is only valid for enum fields.");
				}
				return this.messageType;
			}
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x000180F4 File Offset: 0x000162F4
		private static IDictionary<FieldType, MappedType> MapFieldTypes()
		{
			Dictionary<FieldType, MappedType> dictionary = new Dictionary<FieldType, MappedType>();
			foreach (FieldInfo fieldInfo in typeof(FieldType).GetFields(BindingFlags.Static | BindingFlags.Public))
			{
				FieldType key = (FieldType)fieldInfo.GetValue(null);
				FieldMappingAttribute fieldMappingAttribute = (FieldMappingAttribute)fieldInfo.GetCustomAttributes(typeof(FieldMappingAttribute), false)[0];
				dictionary[key] = fieldMappingAttribute.MappedType;
			}
			return Dictionaries.AsReadOnly<FieldType, MappedType>(dictionary);
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0001816C File Offset: 0x0001636C
		internal void CrossLink()
		{
			if (base.Proto.HasExtendee)
			{
				IDescriptor descriptor = base.File.DescriptorPool.LookupSymbol(base.Proto.Extendee, this);
				if (!(descriptor is MessageDescriptor))
				{
					throw new DescriptorValidationException(this, "\"" + base.Proto.Extendee + "\" is not a message type.");
				}
				this.containingType = (MessageDescriptor)descriptor;
				if (!this.containingType.IsExtensionNumber(this.FieldNumber))
				{
					throw new DescriptorValidationException(this, string.Concat(new object[]
					{
						"\"",
						this.containingType.FullName,
						"\" does not declare ",
						this.FieldNumber,
						" as an extension number."
					}));
				}
			}
			if (base.Proto.HasTypeName)
			{
				IDescriptor descriptor2 = base.File.DescriptorPool.LookupSymbol(base.Proto.TypeName, this);
				if (!base.Proto.HasType)
				{
					if (descriptor2 is MessageDescriptor)
					{
						this.fieldType = FieldType.Message;
						this.mappedType = MappedType.Message;
					}
					else
					{
						if (!(descriptor2 is EnumDescriptor))
						{
							throw new DescriptorValidationException(this, "\"" + base.Proto.TypeName + "\" is not a type.");
						}
						this.fieldType = FieldType.Enum;
						this.mappedType = MappedType.Enum;
					}
				}
				if (this.MappedType == MappedType.Message)
				{
					if (!(descriptor2 is MessageDescriptor))
					{
						throw new DescriptorValidationException(this, "\"" + base.Proto.TypeName + "\" is not a message type.");
					}
					this.messageType = (MessageDescriptor)descriptor2;
					if (base.Proto.HasDefaultValue)
					{
						throw new DescriptorValidationException(this, "Messages can't have default values.");
					}
				}
				else
				{
					if (this.MappedType != MappedType.Enum)
					{
						throw new DescriptorValidationException(this, "Field with primitive type has type_name.");
					}
					if (!(descriptor2 is EnumDescriptor))
					{
						throw new DescriptorValidationException(this, "\"" + base.Proto.TypeName + "\" is not an enum type.");
					}
					this.enumType = (EnumDescriptor)descriptor2;
				}
			}
			else if (this.MappedType == MappedType.Message || this.MappedType == MappedType.Enum)
			{
				throw new DescriptorValidationException(this, "Field with message or enum type missing type_name.");
			}
			if (base.Proto.HasDefaultValue)
			{
				if (this.IsRepeated)
				{
					throw new DescriptorValidationException(this, "Repeated fields cannot have default values.");
				}
				try
				{
					switch (this.FieldType)
					{
					case FieldType.Double:
						this.defaultValue = TextFormat.ParseDouble(base.Proto.DefaultValue);
						goto IL_44A;
					case FieldType.Float:
						this.defaultValue = TextFormat.ParseFloat(base.Proto.DefaultValue);
						goto IL_44A;
					case FieldType.Int64:
					case FieldType.SFixed64:
					case FieldType.SInt64:
						this.defaultValue = TextFormat.ParseInt64(base.Proto.DefaultValue);
						goto IL_44A;
					case FieldType.UInt64:
					case FieldType.Fixed64:
						this.defaultValue = TextFormat.ParseUInt64(base.Proto.DefaultValue);
						goto IL_44A;
					case FieldType.Int32:
					case FieldType.SFixed32:
					case FieldType.SInt32:
						this.defaultValue = TextFormat.ParseInt32(base.Proto.DefaultValue);
						goto IL_44A;
					case FieldType.Fixed32:
					case FieldType.UInt32:
						this.defaultValue = TextFormat.ParseUInt32(base.Proto.DefaultValue);
						goto IL_44A;
					case FieldType.Bool:
						if (base.Proto.DefaultValue == "true")
						{
							this.defaultValue = true;
							goto IL_44A;
						}
						if (base.Proto.DefaultValue == "false")
						{
							this.defaultValue = false;
							goto IL_44A;
						}
						throw new FormatException("Boolean values must be \"true\" or \"false\"");
					case FieldType.String:
						this.defaultValue = base.Proto.DefaultValue;
						goto IL_44A;
					case FieldType.Group:
					case FieldType.Message:
						throw new DescriptorValidationException(this, "Message type had default value.");
					case FieldType.Bytes:
						try
						{
							this.defaultValue = TextFormat.UnescapeBytes(base.Proto.DefaultValue);
							goto IL_44A;
						}
						catch (FormatException ex)
						{
							throw new DescriptorValidationException(this, "Couldn't parse default value: " + ex.Message);
						}
						break;
					case FieldType.Enum:
						break;
					default:
						goto IL_44A;
					}
					this.defaultValue = this.enumType.FindValueByName(base.Proto.DefaultValue);
					if (this.defaultValue == null)
					{
						throw new DescriptorValidationException(this, "Unknown enum default value: \"" + base.Proto.DefaultValue + "\"");
					}
					IL_44A:
					goto IL_4DA;
				}
				catch (FormatException cause)
				{
					DescriptorValidationException ex2 = new DescriptorValidationException(this, "Could not parse default value: \"" + base.Proto.DefaultValue + "\"", cause);
					throw ex2;
				}
			}
			if (this.IsRepeated)
			{
				this.defaultValue = Lists<object>.Empty;
			}
			else
			{
				switch (this.MappedType)
				{
				case MappedType.Message:
					this.defaultValue = null;
					break;
				case MappedType.Enum:
					this.defaultValue = this.enumType.Values[0];
					break;
				default:
					this.defaultValue = FieldDescriptor.GetDefaultValueForMappedType(this.MappedType);
					break;
				}
			}
			IL_4DA:
			if (!this.IsExtension)
			{
				base.File.DescriptorPool.AddFieldByNumber(this);
			}
			if (this.containingType != null && this.containingType.Options.MessageSetWireFormat)
			{
				if (!this.IsExtension)
				{
					throw new DescriptorValidationException(this, "MessageSets cannot have fields, only extensions.");
				}
				if (!this.IsOptional || this.FieldType != FieldType.Message)
				{
					throw new DescriptorValidationException(this, "Extensions of MessageSets must be optional messages.");
				}
			}
		}

		// Token: 0x04000237 RID: 567
		private readonly MessageDescriptor extensionScope;

		// Token: 0x04000238 RID: 568
		private EnumDescriptor enumType;

		// Token: 0x04000239 RID: 569
		private MessageDescriptor messageType;

		// Token: 0x0400023A RID: 570
		private MessageDescriptor containingType;

		// Token: 0x0400023B RID: 571
		private object defaultValue;

		// Token: 0x0400023C RID: 572
		private FieldType fieldType;

		// Token: 0x0400023D RID: 573
		private MappedType mappedType;

		// Token: 0x0400023E RID: 574
		private CSharpFieldOptions csharpFieldOptions;

		// Token: 0x0400023F RID: 575
		private readonly object optionsLock = new object();

		// Token: 0x04000240 RID: 576
		public static readonly IDictionary<FieldType, MappedType> FieldTypeToMappedTypeMap = FieldDescriptor.MapFieldTypes();
	}
}
