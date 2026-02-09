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
	// Token: 0x02000055 RID: 85
	[DebuggerNonUserCode]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[CompilerGenerated]
	public sealed class ServiceDescriptorProto : GeneratedMessage<ServiceDescriptorProto, ServiceDescriptorProto.Builder>, IDescriptorProto<ServiceOptions>
	{
		// Token: 0x060006BF RID: 1727 RVA: 0x000108ED File Offset: 0x0000EAED
		private ServiceDescriptorProto()
		{
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00010912 File Offset: 0x0000EB12
		public static ServiceDescriptorProto DefaultInstance
		{
			get
			{
				return ServiceDescriptorProto.defaultInstance;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00010919 File Offset: 0x0000EB19
		public override ServiceDescriptorProto DefaultInstanceForType
		{
			get
			{
				return ServiceDescriptorProto.DefaultInstance;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00010920 File Offset: 0x0000EB20
		protected override ServiceDescriptorProto ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00010923 File Offset: 0x0000EB23
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_ServiceDescriptorProto__Descriptor;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0001092A File Offset: 0x0000EB2A
		protected override FieldAccessorTable<ServiceDescriptorProto, ServiceDescriptorProto.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_ServiceDescriptorProto__FieldAccessorTable;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00010931 File Offset: 0x0000EB31
		public bool HasName
		{
			get
			{
				return this.hasName;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00010939 File Offset: 0x0000EB39
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00010941 File Offset: 0x0000EB41
		public IList<MethodDescriptorProto> MethodList
		{
			get
			{
				return this.method_;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00010949 File Offset: 0x0000EB49
		public int MethodCount
		{
			get
			{
				return this.method_.Count;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00010956 File Offset: 0x0000EB56
		public MethodDescriptorProto GetMethod(int index)
		{
			return this.method_[index];
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x00010964 File Offset: 0x0000EB64
		public bool HasOptions
		{
			get
			{
				return this.hasOptions;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0001096C File Offset: 0x0000EB6C
		public ServiceOptions Options
		{
			get
			{
				return this.options_ ?? ServiceOptions.DefaultInstance;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00010980 File Offset: 0x0000EB80
		public override bool IsInitialized
		{
			get
			{
				foreach (MethodDescriptorProto methodDescriptorProto in this.MethodList)
				{
					if (!methodDescriptorProto.IsInitialized)
					{
						return false;
					}
				}
				return !this.HasOptions || this.Options.IsInitialized;
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x000109EC File Offset: 0x0000EBEC
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] serviceDescriptorProtoFieldNames = ServiceDescriptorProto._serviceDescriptorProtoFieldNames;
			if (this.hasName)
			{
				output.WriteString(1, serviceDescriptorProtoFieldNames[1], this.Name);
			}
			if (this.method_.Count > 0)
			{
				output.WriteMessageArray<MethodDescriptorProto>(2, serviceDescriptorProtoFieldNames[0], this.method_);
			}
			if (this.hasOptions)
			{
				output.WriteMessage(3, serviceDescriptorProtoFieldNames[2], this.Options);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00010A60 File Offset: 0x0000EC60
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
				foreach (MethodDescriptorProto value in this.MethodList)
				{
					num += CodedOutputStream.ComputeMessageSize(2, value);
				}
				if (this.hasOptions)
				{
					num += CodedOutputStream.ComputeMessageSize(3, this.Options);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00010B04 File Offset: 0x0000ED04
		public static ServiceDescriptorProto ParseFrom(ByteString data)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00010B16 File Offset: 0x0000ED16
		public static ServiceDescriptorProto ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00010B29 File Offset: 0x0000ED29
		public static ServiceDescriptorProto ParseFrom(byte[] data)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00010B3B File Offset: 0x0000ED3B
		public static ServiceDescriptorProto ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00010B4E File Offset: 0x0000ED4E
		public static ServiceDescriptorProto ParseFrom(Stream input)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00010B60 File Offset: 0x0000ED60
		public static ServiceDescriptorProto ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00010B73 File Offset: 0x0000ED73
		public static ServiceDescriptorProto ParseDelimitedFrom(Stream input)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00010B85 File Offset: 0x0000ED85
		public static ServiceDescriptorProto ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00010B98 File Offset: 0x0000ED98
		public static ServiceDescriptorProto ParseFrom(ICodedInputStream input)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00010BAA File Offset: 0x0000EDAA
		public static ServiceDescriptorProto ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return ServiceDescriptorProto.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00010BBD File Offset: 0x0000EDBD
		private ServiceDescriptorProto MakeReadOnly()
		{
			this.method_.MakeReadOnly();
			return this;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00010BCB File Offset: 0x0000EDCB
		public static ServiceDescriptorProto.Builder CreateBuilder()
		{
			return new ServiceDescriptorProto.Builder();
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00010BD2 File Offset: 0x0000EDD2
		public override ServiceDescriptorProto.Builder ToBuilder()
		{
			return ServiceDescriptorProto.CreateBuilder(this);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00010BDA File Offset: 0x0000EDDA
		public override ServiceDescriptorProto.Builder CreateBuilderForType()
		{
			return new ServiceDescriptorProto.Builder();
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00010BE1 File Offset: 0x0000EDE1
		public static ServiceDescriptorProto.Builder CreateBuilder(ServiceDescriptorProto prototype)
		{
			return new ServiceDescriptorProto.Builder(prototype);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00010BFC File Offset: 0x0000EDFC
		static ServiceDescriptorProto()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x04000162 RID: 354
		public const int NameFieldNumber = 1;

		// Token: 0x04000163 RID: 355
		public const int MethodFieldNumber = 2;

		// Token: 0x04000164 RID: 356
		public const int OptionsFieldNumber = 3;

		// Token: 0x04000165 RID: 357
		private static readonly ServiceDescriptorProto defaultInstance = new ServiceDescriptorProto().MakeReadOnly();

		// Token: 0x04000166 RID: 358
		private static readonly string[] _serviceDescriptorProtoFieldNames = new string[]
		{
			"method",
			"name",
			"options"
		};

		// Token: 0x04000167 RID: 359
		private static readonly uint[] _serviceDescriptorProtoFieldTags = new uint[]
		{
			18U,
			10U,
			26U
		};

		// Token: 0x04000168 RID: 360
		private bool hasName;

		// Token: 0x04000169 RID: 361
		private string name_ = "";

		// Token: 0x0400016A RID: 362
		private PopsicleList<MethodDescriptorProto> method_ = new PopsicleList<MethodDescriptorProto>();

		// Token: 0x0400016B RID: 363
		private bool hasOptions;

		// Token: 0x0400016C RID: 364
		private ServiceOptions options_;

		// Token: 0x0400016D RID: 365
		private int memoizedSerializedSize = -1;

		// Token: 0x02000056 RID: 86
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public sealed class Builder : GeneratedBuilder<ServiceDescriptorProto, ServiceDescriptorProto.Builder>
		{
			// Token: 0x170001D8 RID: 472
			// (get) Token: 0x060006DF RID: 1759 RVA: 0x00010C5F File Offset: 0x0000EE5F
			protected override ServiceDescriptorProto.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x060006E0 RID: 1760 RVA: 0x00010C62 File Offset: 0x0000EE62
			public Builder()
			{
				this.result = ServiceDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060006E1 RID: 1761 RVA: 0x00010C7C File Offset: 0x0000EE7C
			internal Builder(ServiceDescriptorProto cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x060006E2 RID: 1762 RVA: 0x00010C94 File Offset: 0x0000EE94
			private ServiceDescriptorProto PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					ServiceDescriptorProto other = this.result;
					this.result = new ServiceDescriptorProto();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00010CD0 File Offset: 0x0000EED0
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x060006E4 RID: 1764 RVA: 0x00010CDD File Offset: 0x0000EEDD
			protected override ServiceDescriptorProto MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x060006E5 RID: 1765 RVA: 0x00010CE5 File Offset: 0x0000EEE5
			public override ServiceDescriptorProto.Builder Clear()
			{
				this.result = ServiceDescriptorProto.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x060006E6 RID: 1766 RVA: 0x00010CFA File Offset: 0x0000EEFA
			public override ServiceDescriptorProto.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new ServiceDescriptorProto.Builder(this.result);
				}
				return new ServiceDescriptorProto.Builder().MergeFrom(this.result);
			}

			// Token: 0x170001DB RID: 475
			// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00010D20 File Offset: 0x0000EF20
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return ServiceDescriptorProto.Descriptor;
				}
			}

			// Token: 0x170001DC RID: 476
			// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00010D27 File Offset: 0x0000EF27
			public override ServiceDescriptorProto DefaultInstanceForType
			{
				get
				{
					return ServiceDescriptorProto.DefaultInstance;
				}
			}

			// Token: 0x060006E9 RID: 1769 RVA: 0x00010D2E File Offset: 0x0000EF2E
			public override ServiceDescriptorProto BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x060006EA RID: 1770 RVA: 0x00010D51 File Offset: 0x0000EF51
			public override ServiceDescriptorProto.Builder MergeFrom(IMessage other)
			{
				if (other is ServiceDescriptorProto)
				{
					return this.MergeFrom((ServiceDescriptorProto)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x060006EB RID: 1771 RVA: 0x00010D74 File Offset: 0x0000EF74
			public override ServiceDescriptorProto.Builder MergeFrom(ServiceDescriptorProto other)
			{
				if (other == ServiceDescriptorProto.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.HasName)
				{
					this.Name = other.Name;
				}
				if (other.method_.Count != 0)
				{
					this.result.method_.Add(other.method_);
				}
				if (other.HasOptions)
				{
					this.MergeOptions(other.Options);
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x060006EC RID: 1772 RVA: 0x00010DEC File Offset: 0x0000EFEC
			public override ServiceDescriptorProto.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x060006ED RID: 1773 RVA: 0x00010DFC File Offset: 0x0000EFFC
			public override ServiceDescriptorProto.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(ServiceDescriptorProto._serviceDescriptorProtoFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = ServiceDescriptorProto._serviceDescriptorProtoFieldTags[num2];
					}
					uint num3 = num;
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
							input.ReadMessageArray<MethodDescriptorProto>(num, text, this.result.method_, MethodDescriptorProto.DefaultInstance, extensionRegistry);
							continue;
						}
						if (num3 == 26U)
						{
							ServiceOptions.Builder builder2 = ServiceOptions.CreateBuilder();
							if (this.result.hasOptions)
							{
								builder2.MergeFrom(this.Options);
							}
							input.ReadMessage(builder2, extensionRegistry);
							this.Options = builder2.BuildPartial();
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

			// Token: 0x170001DD RID: 477
			// (get) Token: 0x060006EE RID: 1774 RVA: 0x00010F4C File Offset: 0x0000F14C
			public bool HasName
			{
				get
				{
					return this.result.hasName;
				}
			}

			// Token: 0x170001DE RID: 478
			// (get) Token: 0x060006EF RID: 1775 RVA: 0x00010F59 File Offset: 0x0000F159
			// (set) Token: 0x060006F0 RID: 1776 RVA: 0x00010F66 File Offset: 0x0000F166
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

			// Token: 0x060006F1 RID: 1777 RVA: 0x00010F70 File Offset: 0x0000F170
			public ServiceDescriptorProto.Builder SetName(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasName = true;
				this.result.name_ = value;
				return this;
			}

			// Token: 0x060006F2 RID: 1778 RVA: 0x00010F9D File Offset: 0x0000F19D
			public ServiceDescriptorProto.Builder ClearName()
			{
				this.PrepareBuilder();
				this.result.hasName = false;
				this.result.name_ = "";
				return this;
			}

			// Token: 0x170001DF RID: 479
			// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00010FC3 File Offset: 0x0000F1C3
			public IPopsicleList<MethodDescriptorProto> MethodList
			{
				get
				{
					return this.PrepareBuilder().method_;
				}
			}

			// Token: 0x170001E0 RID: 480
			// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00010FD0 File Offset: 0x0000F1D0
			public int MethodCount
			{
				get
				{
					return this.result.MethodCount;
				}
			}

			// Token: 0x060006F5 RID: 1781 RVA: 0x00010FDD File Offset: 0x0000F1DD
			public MethodDescriptorProto GetMethod(int index)
			{
				return this.result.GetMethod(index);
			}

			// Token: 0x060006F6 RID: 1782 RVA: 0x00010FEB File Offset: 0x0000F1EB
			public ServiceDescriptorProto.Builder SetMethod(int index, MethodDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.method_[index] = value;
				return this;
			}

			// Token: 0x060006F7 RID: 1783 RVA: 0x00011012 File Offset: 0x0000F212
			public ServiceDescriptorProto.Builder SetMethod(int index, MethodDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.method_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x060006F8 RID: 1784 RVA: 0x0001103E File Offset: 0x0000F23E
			public ServiceDescriptorProto.Builder AddMethod(MethodDescriptorProto value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.method_.Add(value);
				return this;
			}

			// Token: 0x060006F9 RID: 1785 RVA: 0x00011064 File Offset: 0x0000F264
			public ServiceDescriptorProto.Builder AddMethod(MethodDescriptorProto.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.method_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x060006FA RID: 1786 RVA: 0x0001108F File Offset: 0x0000F28F
			public ServiceDescriptorProto.Builder AddRangeMethod(IEnumerable<MethodDescriptorProto> values)
			{
				this.PrepareBuilder();
				this.result.method_.Add(values);
				return this;
			}

			// Token: 0x060006FB RID: 1787 RVA: 0x000110AA File Offset: 0x0000F2AA
			public ServiceDescriptorProto.Builder ClearMethod()
			{
				this.PrepareBuilder();
				this.result.method_.Clear();
				return this;
			}

			// Token: 0x170001E1 RID: 481
			// (get) Token: 0x060006FC RID: 1788 RVA: 0x000110C4 File Offset: 0x0000F2C4
			public bool HasOptions
			{
				get
				{
					return this.result.hasOptions;
				}
			}

			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x060006FD RID: 1789 RVA: 0x000110D1 File Offset: 0x0000F2D1
			// (set) Token: 0x060006FE RID: 1790 RVA: 0x000110DE File Offset: 0x0000F2DE
			public ServiceOptions Options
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

			// Token: 0x060006FF RID: 1791 RVA: 0x000110E8 File Offset: 0x0000F2E8
			public ServiceDescriptorProto.Builder SetOptions(ServiceOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = value;
				return this;
			}

			// Token: 0x06000700 RID: 1792 RVA: 0x00011115 File Offset: 0x0000F315
			public ServiceDescriptorProto.Builder SetOptions(ServiceOptions.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.hasOptions = true;
				this.result.options_ = builderForValue.Build();
				return this;
			}

			// Token: 0x06000701 RID: 1793 RVA: 0x00011148 File Offset: 0x0000F348
			public ServiceDescriptorProto.Builder MergeOptions(ServiceOptions value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				if (this.result.hasOptions && this.result.options_ != ServiceOptions.DefaultInstance)
				{
					this.result.options_ = ServiceOptions.CreateBuilder(this.result.options_).MergeFrom(value).BuildPartial();
				}
				else
				{
					this.result.options_ = value;
				}
				this.result.hasOptions = true;
				return this;
			}

			// Token: 0x06000702 RID: 1794 RVA: 0x000111C7 File Offset: 0x0000F3C7
			public ServiceDescriptorProto.Builder ClearOptions()
			{
				this.PrepareBuilder();
				this.result.hasOptions = false;
				this.result.options_ = null;
				return this;
			}

			// Token: 0x0400016E RID: 366
			private bool resultIsReadOnly;

			// Token: 0x0400016F RID: 367
			private ServiceDescriptorProto result;
		}
	}
}
