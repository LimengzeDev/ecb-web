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
	// Token: 0x0200006B RID: 107
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public sealed class UninterpretedOption : GeneratedMessage<UninterpretedOption, UninterpretedOption.Builder>
	{
		// Token: 0x06000917 RID: 2327 RVA: 0x00015479 File Offset: 0x00013679
		private UninterpretedOption()
		{
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x000154B4 File Offset: 0x000136B4
		public static UninterpretedOption DefaultInstance
		{
			get
			{
				return UninterpretedOption.defaultInstance;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x000154BB File Offset: 0x000136BB
		public override UninterpretedOption DefaultInstanceForType
		{
			get
			{
				return UninterpretedOption.DefaultInstance;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x000154C2 File Offset: 0x000136C2
		protected override UninterpretedOption ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x000154C5 File Offset: 0x000136C5
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption__Descriptor;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x000154CC File Offset: 0x000136CC
		protected override FieldAccessorTable<UninterpretedOption, UninterpretedOption.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption__FieldAccessorTable;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x000154D3 File Offset: 0x000136D3
		public IList<UninterpretedOption.Types.NamePart> NameList
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x000154DB File Offset: 0x000136DB
		public int NameCount
		{
			get
			{
				return this.name_.Count;
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x000154E8 File Offset: 0x000136E8
		public UninterpretedOption.Types.NamePart GetName(int index)
		{
			return this.name_[index];
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x000154F6 File Offset: 0x000136F6
		public bool HasIdentifierValue
		{
			get
			{
				return this.hasIdentifierValue;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x000154FE File Offset: 0x000136FE
		public string IdentifierValue
		{
			get
			{
				return this.identifierValue_;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00015506 File Offset: 0x00013706
		public bool HasPositiveIntValue
		{
			get
			{
				return this.hasPositiveIntValue;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0001550E File Offset: 0x0001370E
		[CLSCompliant(false)]
		public ulong PositiveIntValue
		{
			get
			{
				return this.positiveIntValue_;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x00015516 File Offset: 0x00013716
		public bool HasNegativeIntValue
		{
			get
			{
				return this.hasNegativeIntValue;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0001551E File Offset: 0x0001371E
		public long NegativeIntValue
		{
			get
			{
				return this.negativeIntValue_;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00015526 File Offset: 0x00013726
		public bool HasDoubleValue
		{
			get
			{
				return this.hasDoubleValue;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0001552E File Offset: 0x0001372E
		public double DoubleValue
		{
			get
			{
				return this.doubleValue_;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x00015536 File Offset: 0x00013736
		public bool HasStringValue
		{
			get
			{
				return this.hasStringValue;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0001553E File Offset: 0x0001373E
		public ByteString StringValue
		{
			get
			{
				return this.stringValue_;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00015546 File Offset: 0x00013746
		public bool HasAggregateValue
		{
			get
			{
				return this.hasAggregateValue;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0001554E File Offset: 0x0001374E
		public string AggregateValue
		{
			get
			{
				return this.aggregateValue_;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x00015558 File Offset: 0x00013758
		public override bool IsInitialized
		{
			get
			{
				foreach (UninterpretedOption.Types.NamePart namePart in this.NameList)
				{
					if (!namePart.IsInitialized)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x000155B0 File Offset: 0x000137B0
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] uninterpretedOptionFieldNames = UninterpretedOption._uninterpretedOptionFieldNames;
			if (this.name_.Count > 0)
			{
				output.WriteMessageArray<UninterpretedOption.Types.NamePart>(2, uninterpretedOptionFieldNames[3], this.name_);
			}
			if (this.hasIdentifierValue)
			{
				output.WriteString(3, uninterpretedOptionFieldNames[2], this.IdentifierValue);
			}
			if (this.hasPositiveIntValue)
			{
				output.WriteUInt64(4, uninterpretedOptionFieldNames[5], this.PositiveIntValue);
			}
			if (this.hasNegativeIntValue)
			{
				output.WriteInt64(5, uninterpretedOptionFieldNames[4], this.NegativeIntValue);
			}
			if (this.hasDoubleValue)
			{
				output.WriteDouble(6, uninterpretedOptionFieldNames[1], this.DoubleValue);
			}
			if (this.hasStringValue)
			{
				output.WriteBytes(7, uninterpretedOptionFieldNames[6], this.StringValue);
			}
			if (this.hasAggregateValue)
			{
				output.WriteString(8, uninterpretedOptionFieldNames[0], this.AggregateValue);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x00015684 File Offset: 0x00013884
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
				foreach (UninterpretedOption.Types.NamePart value in this.NameList)
				{
					num += CodedOutputStream.ComputeMessageSize(2, value);
				}
				if (this.hasIdentifierValue)
				{
					num += CodedOutputStream.ComputeStringSize(3, this.IdentifierValue);
				}
				if (this.hasPositiveIntValue)
				{
					num += CodedOutputStream.ComputeUInt64Size(4, this.PositiveIntValue);
				}
				if (this.hasNegativeIntValue)
				{
					num += CodedOutputStream.ComputeInt64Size(5, this.NegativeIntValue);
				}
				if (this.hasDoubleValue)
				{
					num += CodedOutputStream.ComputeDoubleSize(6, this.DoubleValue);
				}
				if (this.hasStringValue)
				{
					num += CodedOutputStream.ComputeBytesSize(7, this.StringValue);
				}
				if (this.hasAggregateValue)
				{
					num += CodedOutputStream.ComputeStringSize(8, this.AggregateValue);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00015784 File Offset: 0x00013984
		public static UninterpretedOption ParseFrom(ByteString data)
		{
			return UninterpretedOption.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x00015796 File Offset: 0x00013996
		public static UninterpretedOption ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return UninterpretedOption.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x000157A9 File Offset: 0x000139A9
		public static UninterpretedOption ParseFrom(byte[] data)
		{
			return UninterpretedOption.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x000157BB File Offset: 0x000139BB
		public static UninterpretedOption ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return UninterpretedOption.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x000157CE File Offset: 0x000139CE
		public static UninterpretedOption ParseFrom(Stream input)
		{
			return UninterpretedOption.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x000157E0 File Offset: 0x000139E0
		public static UninterpretedOption ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return UninterpretedOption.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x000157F3 File Offset: 0x000139F3
		public static UninterpretedOption ParseDelimitedFrom(Stream input)
		{
			return UninterpretedOption.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00015805 File Offset: 0x00013A05
		public static UninterpretedOption ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return UninterpretedOption.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00015818 File Offset: 0x00013A18
		public static UninterpretedOption ParseFrom(ICodedInputStream input)
		{
			return UninterpretedOption.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0001582A File Offset: 0x00013A2A
		public static UninterpretedOption ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return UninterpretedOption.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0001583D File Offset: 0x00013A3D
		private UninterpretedOption MakeReadOnly()
		{
			this.name_.MakeReadOnly();
			return this;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0001584B File Offset: 0x00013A4B
		public static UninterpretedOption.Builder CreateBuilder()
		{
			return new UninterpretedOption.Builder();
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00015852 File Offset: 0x00013A52
		public override UninterpretedOption.Builder ToBuilder()
		{
			return UninterpretedOption.CreateBuilder(this);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0001585A File Offset: 0x00013A5A
		public override UninterpretedOption.Builder CreateBuilderForType()
		{
			return new UninterpretedOption.Builder();
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00015861 File Offset: 0x00013A61
		public static UninterpretedOption.Builder CreateBuilder(UninterpretedOption prototype)
		{
			return new UninterpretedOption.Builder(prototype);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0001588C File Offset: 0x00013A8C
		static UninterpretedOption()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x040001EC RID: 492
		public const int NameFieldNumber = 2;

		// Token: 0x040001ED RID: 493
		public const int IdentifierValueFieldNumber = 3;

		// Token: 0x040001EE RID: 494
		public const int PositiveIntValueFieldNumber = 4;

		// Token: 0x040001EF RID: 495
		public const int NegativeIntValueFieldNumber = 5;

		// Token: 0x040001F0 RID: 496
		public const int DoubleValueFieldNumber = 6;

		// Token: 0x040001F1 RID: 497
		public const int StringValueFieldNumber = 7;

		// Token: 0x040001F2 RID: 498
		public const int AggregateValueFieldNumber = 8;

		// Token: 0x040001F3 RID: 499
		private static readonly UninterpretedOption defaultInstance = new UninterpretedOption().MakeReadOnly();

		// Token: 0x040001F4 RID: 500
		private static readonly string[] _uninterpretedOptionFieldNames = new string[]
		{
			"aggregate_value",
			"double_value",
			"identifier_value",
			"name",
			"negative_int_value",
			"positive_int_value",
			"string_value"
		};

		// Token: 0x040001F5 RID: 501
		private static readonly uint[] _uninterpretedOptionFieldTags = new uint[]
		{
			66U,
			49U,
			26U,
			18U,
			40U,
			32U,
			58U
		};

		// Token: 0x040001F6 RID: 502
		private PopsicleList<UninterpretedOption.Types.NamePart> name_ = new PopsicleList<UninterpretedOption.Types.NamePart>();

		// Token: 0x040001F7 RID: 503
		private bool hasIdentifierValue;

		// Token: 0x040001F8 RID: 504
		private string identifierValue_ = "";

		// Token: 0x040001F9 RID: 505
		private bool hasPositiveIntValue;

		// Token: 0x040001FA RID: 506
		private ulong positiveIntValue_;

		// Token: 0x040001FB RID: 507
		private bool hasNegativeIntValue;

		// Token: 0x040001FC RID: 508
		private long negativeIntValue_;

		// Token: 0x040001FD RID: 509
		private bool hasDoubleValue;

		// Token: 0x040001FE RID: 510
		private double doubleValue_;

		// Token: 0x040001FF RID: 511
		private bool hasStringValue;

		// Token: 0x04000200 RID: 512
		private ByteString stringValue_ = ByteString.Empty;

		// Token: 0x04000201 RID: 513
		private bool hasAggregateValue;

		// Token: 0x04000202 RID: 514
		private string aggregateValue_ = "";

		// Token: 0x04000203 RID: 515
		private int memoizedSerializedSize = -1;

		// Token: 0x0200006C RID: 108
		[DebuggerNonUserCode]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[CompilerGenerated]
		public static class Types
		{
			// Token: 0x0200006D RID: 109
			[GeneratedCode("ProtoGen", "2.4.1.473")]
			[DebuggerNonUserCode]
			[CompilerGenerated]
			public sealed class NamePart : GeneratedMessage<UninterpretedOption.Types.NamePart, UninterpretedOption.Types.NamePart.Builder>
			{
				// Token: 0x0600093F RID: 2367 RVA: 0x0001590F File Offset: 0x00013B0F
				private NamePart()
				{
				}

				// Token: 0x170002BC RID: 700
				// (get) Token: 0x06000940 RID: 2368 RVA: 0x00015929 File Offset: 0x00013B29
				public static UninterpretedOption.Types.NamePart DefaultInstance
				{
					get
					{
						return UninterpretedOption.Types.NamePart.defaultInstance;
					}
				}

				// Token: 0x170002BD RID: 701
				// (get) Token: 0x06000941 RID: 2369 RVA: 0x00015930 File Offset: 0x00013B30
				public override UninterpretedOption.Types.NamePart DefaultInstanceForType
				{
					get
					{
						return UninterpretedOption.Types.NamePart.DefaultInstance;
					}
				}

				// Token: 0x170002BE RID: 702
				// (get) Token: 0x06000942 RID: 2370 RVA: 0x00015937 File Offset: 0x00013B37
				protected override UninterpretedOption.Types.NamePart ThisMessage
				{
					get
					{
						return this;
					}
				}

				// Token: 0x170002BF RID: 703
				// (get) Token: 0x06000943 RID: 2371 RVA: 0x0001593A File Offset: 0x00013B3A
				public static MessageDescriptor Descriptor
				{
					get
					{
						return DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption_NamePart__Descriptor;
					}
				}

				// Token: 0x170002C0 RID: 704
				// (get) Token: 0x06000944 RID: 2372 RVA: 0x00015941 File Offset: 0x00013B41
				protected override FieldAccessorTable<UninterpretedOption.Types.NamePart, UninterpretedOption.Types.NamePart.Builder> InternalFieldAccessors
				{
					get
					{
						return DescriptorProtoFile.internal__static_google_protobuf_UninterpretedOption_NamePart__FieldAccessorTable;
					}
				}

				// Token: 0x170002C1 RID: 705
				// (get) Token: 0x06000945 RID: 2373 RVA: 0x00015948 File Offset: 0x00013B48
				public bool HasNamePart_
				{
					get
					{
						return this.hasNamePart_;
					}
				}

				// Token: 0x170002C2 RID: 706
				// (get) Token: 0x06000946 RID: 2374 RVA: 0x00015950 File Offset: 0x00013B50
				public string NamePart_
				{
					get
					{
						return this.namePart_;
					}
				}

				// Token: 0x170002C3 RID: 707
				// (get) Token: 0x06000947 RID: 2375 RVA: 0x00015958 File Offset: 0x00013B58
				public bool HasIsExtension
				{
					get
					{
						return this.hasIsExtension;
					}
				}

				// Token: 0x170002C4 RID: 708
				// (get) Token: 0x06000948 RID: 2376 RVA: 0x00015960 File Offset: 0x00013B60
				public bool IsExtension
				{
					get
					{
						return this.isExtension_;
					}
				}

				// Token: 0x170002C5 RID: 709
				// (get) Token: 0x06000949 RID: 2377 RVA: 0x00015968 File Offset: 0x00013B68
				public override bool IsInitialized
				{
					get
					{
						return this.hasNamePart_ && this.hasIsExtension;
					}
				}

				// Token: 0x0600094A RID: 2378 RVA: 0x00015980 File Offset: 0x00013B80
				public override void WriteTo(ICodedOutputStream output)
				{
					int serializedSize = this.SerializedSize;
					string[] namePartFieldNames = UninterpretedOption.Types.NamePart._namePartFieldNames;
					if (this.hasNamePart_)
					{
						output.WriteString(1, namePartFieldNames[1], this.NamePart_);
					}
					if (this.hasIsExtension)
					{
						output.WriteBool(2, namePartFieldNames[0], this.IsExtension);
					}
					this.UnknownFields.WriteTo(output);
				}

				// Token: 0x170002C6 RID: 710
				// (get) Token: 0x0600094B RID: 2379 RVA: 0x000159D8 File Offset: 0x00013BD8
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
						if (this.hasNamePart_)
						{
							num += CodedOutputStream.ComputeStringSize(1, this.NamePart_);
						}
						if (this.hasIsExtension)
						{
							num += CodedOutputStream.ComputeBoolSize(2, this.IsExtension);
						}
						num += this.UnknownFields.SerializedSize;
						this.memoizedSerializedSize = num;
						return num;
					}
				}

				// Token: 0x0600094C RID: 2380 RVA: 0x00015A38 File Offset: 0x00013C38
				public static UninterpretedOption.Types.NamePart ParseFrom(ByteString data)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeFrom(data).BuildParsed();
				}

				// Token: 0x0600094D RID: 2381 RVA: 0x00015A4A File Offset: 0x00013C4A
				public static UninterpretedOption.Types.NamePart ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
				}

				// Token: 0x0600094E RID: 2382 RVA: 0x00015A5D File Offset: 0x00013C5D
				public static UninterpretedOption.Types.NamePart ParseFrom(byte[] data)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeFrom(data).BuildParsed();
				}

				// Token: 0x0600094F RID: 2383 RVA: 0x00015A6F File Offset: 0x00013C6F
				public static UninterpretedOption.Types.NamePart ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
				}

				// Token: 0x06000950 RID: 2384 RVA: 0x00015A82 File Offset: 0x00013C82
				public static UninterpretedOption.Types.NamePart ParseFrom(Stream input)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeFrom(input).BuildParsed();
				}

				// Token: 0x06000951 RID: 2385 RVA: 0x00015A94 File Offset: 0x00013C94
				public static UninterpretedOption.Types.NamePart ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
				}

				// Token: 0x06000952 RID: 2386 RVA: 0x00015AA7 File Offset: 0x00013CA7
				public static UninterpretedOption.Types.NamePart ParseDelimitedFrom(Stream input)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
				}

				// Token: 0x06000953 RID: 2387 RVA: 0x00015AB9 File Offset: 0x00013CB9
				public static UninterpretedOption.Types.NamePart ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
				}

				// Token: 0x06000954 RID: 2388 RVA: 0x00015ACC File Offset: 0x00013CCC
				public static UninterpretedOption.Types.NamePart ParseFrom(ICodedInputStream input)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeFrom(input).BuildParsed();
				}

				// Token: 0x06000955 RID: 2389 RVA: 0x00015ADE File Offset: 0x00013CDE
				public static UninterpretedOption.Types.NamePart ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
				}

				// Token: 0x06000956 RID: 2390 RVA: 0x00015AF1 File Offset: 0x00013CF1
				private UninterpretedOption.Types.NamePart MakeReadOnly()
				{
					return this;
				}

				// Token: 0x06000957 RID: 2391 RVA: 0x00015AF4 File Offset: 0x00013CF4
				public static UninterpretedOption.Types.NamePart.Builder CreateBuilder()
				{
					return new UninterpretedOption.Types.NamePart.Builder();
				}

				// Token: 0x06000958 RID: 2392 RVA: 0x00015AFB File Offset: 0x00013CFB
				public override UninterpretedOption.Types.NamePart.Builder ToBuilder()
				{
					return UninterpretedOption.Types.NamePart.CreateBuilder(this);
				}

				// Token: 0x06000959 RID: 2393 RVA: 0x00015B03 File Offset: 0x00013D03
				public override UninterpretedOption.Types.NamePart.Builder CreateBuilderForType()
				{
					return new UninterpretedOption.Types.NamePart.Builder();
				}

				// Token: 0x0600095A RID: 2394 RVA: 0x00015B0A File Offset: 0x00013D0A
				public static UninterpretedOption.Types.NamePart.Builder CreateBuilder(UninterpretedOption.Types.NamePart prototype)
				{
					return new UninterpretedOption.Types.NamePart.Builder(prototype);
				}

				// Token: 0x0600095B RID: 2395 RVA: 0x00015B14 File Offset: 0x00013D14
				static NamePart()
				{
					object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
				}

				// Token: 0x04000204 RID: 516
				public const int NamePart_FieldNumber = 1;

				// Token: 0x04000205 RID: 517
				public const int IsExtensionFieldNumber = 2;

				// Token: 0x04000206 RID: 518
				private static readonly UninterpretedOption.Types.NamePart defaultInstance = new UninterpretedOption.Types.NamePart().MakeReadOnly();

				// Token: 0x04000207 RID: 519
				private static readonly string[] _namePartFieldNames = new string[]
				{
					"is_extension",
					"name_part"
				};

				// Token: 0x04000208 RID: 520
				private static readonly uint[] _namePartFieldTags = new uint[]
				{
					16U,
					10U
				};

				// Token: 0x04000209 RID: 521
				private bool hasNamePart_;

				// Token: 0x0400020A RID: 522
				private string namePart_ = "";

				// Token: 0x0400020B RID: 523
				private bool hasIsExtension;

				// Token: 0x0400020C RID: 524
				private bool isExtension_;

				// Token: 0x0400020D RID: 525
				private int memoizedSerializedSize = -1;

				// Token: 0x0200006E RID: 110
				[DebuggerNonUserCode]
				[GeneratedCode("ProtoGen", "2.4.1.473")]
				[CompilerGenerated]
				public sealed class Builder : GeneratedBuilder<UninterpretedOption.Types.NamePart, UninterpretedOption.Types.NamePart.Builder>
				{
					// Token: 0x170002C7 RID: 711
					// (get) Token: 0x0600095C RID: 2396 RVA: 0x00015B70 File Offset: 0x00013D70
					protected override UninterpretedOption.Types.NamePart.Builder ThisBuilder
					{
						get
						{
							return this;
						}
					}

					// Token: 0x0600095D RID: 2397 RVA: 0x00015B73 File Offset: 0x00013D73
					public Builder()
					{
						this.result = UninterpretedOption.Types.NamePart.DefaultInstance;
						this.resultIsReadOnly = true;
					}

					// Token: 0x0600095E RID: 2398 RVA: 0x00015B8D File Offset: 0x00013D8D
					internal Builder(UninterpretedOption.Types.NamePart cloneFrom)
					{
						this.result = cloneFrom;
						this.resultIsReadOnly = true;
					}

					// Token: 0x0600095F RID: 2399 RVA: 0x00015BA4 File Offset: 0x00013DA4
					private UninterpretedOption.Types.NamePart PrepareBuilder()
					{
						if (this.resultIsReadOnly)
						{
							UninterpretedOption.Types.NamePart other = this.result;
							this.result = new UninterpretedOption.Types.NamePart();
							this.resultIsReadOnly = false;
							this.MergeFrom(other);
						}
						return this.result;
					}

					// Token: 0x170002C8 RID: 712
					// (get) Token: 0x06000960 RID: 2400 RVA: 0x00015BE0 File Offset: 0x00013DE0
					public override bool IsInitialized
					{
						get
						{
							return this.result.IsInitialized;
						}
					}

					// Token: 0x170002C9 RID: 713
					// (get) Token: 0x06000961 RID: 2401 RVA: 0x00015BED File Offset: 0x00013DED
					protected override UninterpretedOption.Types.NamePart MessageBeingBuilt
					{
						get
						{
							return this.PrepareBuilder();
						}
					}

					// Token: 0x06000962 RID: 2402 RVA: 0x00015BF5 File Offset: 0x00013DF5
					public override UninterpretedOption.Types.NamePart.Builder Clear()
					{
						this.result = UninterpretedOption.Types.NamePart.DefaultInstance;
						this.resultIsReadOnly = true;
						return this;
					}

					// Token: 0x06000963 RID: 2403 RVA: 0x00015C0A File Offset: 0x00013E0A
					public override UninterpretedOption.Types.NamePart.Builder Clone()
					{
						if (this.resultIsReadOnly)
						{
							return new UninterpretedOption.Types.NamePart.Builder(this.result);
						}
						return new UninterpretedOption.Types.NamePart.Builder().MergeFrom(this.result);
					}

					// Token: 0x170002CA RID: 714
					// (get) Token: 0x06000964 RID: 2404 RVA: 0x00015C30 File Offset: 0x00013E30
					public override MessageDescriptor DescriptorForType
					{
						get
						{
							return UninterpretedOption.Types.NamePart.Descriptor;
						}
					}

					// Token: 0x170002CB RID: 715
					// (get) Token: 0x06000965 RID: 2405 RVA: 0x00015C37 File Offset: 0x00013E37
					public override UninterpretedOption.Types.NamePart DefaultInstanceForType
					{
						get
						{
							return UninterpretedOption.Types.NamePart.DefaultInstance;
						}
					}

					// Token: 0x06000966 RID: 2406 RVA: 0x00015C3E File Offset: 0x00013E3E
					public override UninterpretedOption.Types.NamePart BuildPartial()
					{
						if (this.resultIsReadOnly)
						{
							return this.result;
						}
						this.resultIsReadOnly = true;
						return this.result.MakeReadOnly();
					}

					// Token: 0x06000967 RID: 2407 RVA: 0x00015C61 File Offset: 0x00013E61
					public override UninterpretedOption.Types.NamePart.Builder MergeFrom(IMessage other)
					{
						if (other is UninterpretedOption.Types.NamePart)
						{
							return this.MergeFrom((UninterpretedOption.Types.NamePart)other);
						}
						base.MergeFrom(other);
						return this;
					}

					// Token: 0x06000968 RID: 2408 RVA: 0x00015C84 File Offset: 0x00013E84
					public override UninterpretedOption.Types.NamePart.Builder MergeFrom(UninterpretedOption.Types.NamePart other)
					{
						if (other == UninterpretedOption.Types.NamePart.DefaultInstance)
						{
							return this;
						}
						this.PrepareBuilder();
						if (other.HasNamePart_)
						{
							this.NamePart_ = other.NamePart_;
						}
						if (other.HasIsExtension)
						{
							this.IsExtension = other.IsExtension;
						}
						this.MergeUnknownFields(other.UnknownFields);
						return this;
					}

					// Token: 0x06000969 RID: 2409 RVA: 0x00015CD8 File Offset: 0x00013ED8
					public override UninterpretedOption.Types.NamePart.Builder MergeFrom(ICodedInputStream input)
					{
						return this.MergeFrom(input, ExtensionRegistry.Empty);
					}

					// Token: 0x0600096A RID: 2410 RVA: 0x00015CE8 File Offset: 0x00013EE8
					public override UninterpretedOption.Types.NamePart.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
					{
						this.PrepareBuilder();
						UnknownFieldSet.Builder builder = null;
						uint num;
						string text;
						while (input.ReadTag(out num, out text))
						{
							if (num == 0U && text != null)
							{
								int num2 = Array.BinarySearch<string>(UninterpretedOption.Types.NamePart._namePartFieldNames, text, StringComparer.Ordinal);
								if (num2 < 0)
								{
									if (builder == null)
									{
										builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
									}
									this.ParseUnknownField(input, builder, extensionRegistry, num, text);
									continue;
								}
								num = UninterpretedOption.Types.NamePart._namePartFieldTags[num2];
							}
							uint num3 = num;
							if (num3 == 0U)
							{
								throw InvalidProtocolBufferException.InvalidTag();
							}
							if (num3 != 10U)
							{
								if (num3 != 16U)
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
									this.result.hasIsExtension = input.ReadBool(ref this.result.isExtension_);
								}
							}
							else
							{
								this.result.hasNamePart_ = input.ReadString(ref this.result.namePart_);
							}
						}
						if (builder != null)
						{
							this.UnknownFields = builder.Build();
						}
						return this;
					}

					// Token: 0x170002CC RID: 716
					// (get) Token: 0x0600096B RID: 2411 RVA: 0x00015DF3 File Offset: 0x00013FF3
					public bool HasNamePart_
					{
						get
						{
							return this.result.hasNamePart_;
						}
					}

					// Token: 0x170002CD RID: 717
					// (get) Token: 0x0600096C RID: 2412 RVA: 0x00015E00 File Offset: 0x00014000
					// (set) Token: 0x0600096D RID: 2413 RVA: 0x00015E0D File Offset: 0x0001400D
					public string NamePart_
					{
						get
						{
							return this.result.NamePart_;
						}
						set
						{
							this.SetNamePart_(value);
						}
					}

					// Token: 0x0600096E RID: 2414 RVA: 0x00015E17 File Offset: 0x00014017
					public UninterpretedOption.Types.NamePart.Builder SetNamePart_(string value)
					{
						ThrowHelper.ThrowIfNull(value, "value");
						this.PrepareBuilder();
						this.result.hasNamePart_ = true;
						this.result.namePart_ = value;
						return this;
					}

					// Token: 0x0600096F RID: 2415 RVA: 0x00015E44 File Offset: 0x00014044
					public UninterpretedOption.Types.NamePart.Builder ClearNamePart_()
					{
						this.PrepareBuilder();
						this.result.hasNamePart_ = false;
						this.result.namePart_ = "";
						return this;
					}

					// Token: 0x170002CE RID: 718
					// (get) Token: 0x06000970 RID: 2416 RVA: 0x00015E6A File Offset: 0x0001406A
					public bool HasIsExtension
					{
						get
						{
							return this.result.hasIsExtension;
						}
					}

					// Token: 0x170002CF RID: 719
					// (get) Token: 0x06000971 RID: 2417 RVA: 0x00015E77 File Offset: 0x00014077
					// (set) Token: 0x06000972 RID: 2418 RVA: 0x00015E84 File Offset: 0x00014084
					public bool IsExtension
					{
						get
						{
							return this.result.IsExtension;
						}
						set
						{
							this.SetIsExtension(value);
						}
					}

					// Token: 0x06000973 RID: 2419 RVA: 0x00015E8E File Offset: 0x0001408E
					public UninterpretedOption.Types.NamePart.Builder SetIsExtension(bool value)
					{
						this.PrepareBuilder();
						this.result.hasIsExtension = true;
						this.result.isExtension_ = value;
						return this;
					}

					// Token: 0x06000974 RID: 2420 RVA: 0x00015EB0 File Offset: 0x000140B0
					public UninterpretedOption.Types.NamePart.Builder ClearIsExtension()
					{
						this.PrepareBuilder();
						this.result.hasIsExtension = false;
						this.result.isExtension_ = false;
						return this;
					}

					// Token: 0x0400020E RID: 526
					private bool resultIsReadOnly;

					// Token: 0x0400020F RID: 527
					private UninterpretedOption.Types.NamePart result;
				}
			}
		}

		// Token: 0x0200006F RID: 111
		[DebuggerNonUserCode]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[CompilerGenerated]
		public sealed class Builder : GeneratedBuilder<UninterpretedOption, UninterpretedOption.Builder>
		{
			// Token: 0x170002D0 RID: 720
			// (get) Token: 0x06000975 RID: 2421 RVA: 0x00015ED2 File Offset: 0x000140D2
			protected override UninterpretedOption.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000976 RID: 2422 RVA: 0x00015ED5 File Offset: 0x000140D5
			public Builder()
			{
				this.result = UninterpretedOption.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000977 RID: 2423 RVA: 0x00015EEF File Offset: 0x000140EF
			internal Builder(UninterpretedOption cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000978 RID: 2424 RVA: 0x00015F08 File Offset: 0x00014108
			private UninterpretedOption PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					UninterpretedOption other = this.result;
					this.result = new UninterpretedOption();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x170002D1 RID: 721
			// (get) Token: 0x06000979 RID: 2425 RVA: 0x00015F44 File Offset: 0x00014144
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x170002D2 RID: 722
			// (get) Token: 0x0600097A RID: 2426 RVA: 0x00015F51 File Offset: 0x00014151
			protected override UninterpretedOption MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x0600097B RID: 2427 RVA: 0x00015F59 File Offset: 0x00014159
			public override UninterpretedOption.Builder Clear()
			{
				this.result = UninterpretedOption.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x0600097C RID: 2428 RVA: 0x00015F6E File Offset: 0x0001416E
			public override UninterpretedOption.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new UninterpretedOption.Builder(this.result);
				}
				return new UninterpretedOption.Builder().MergeFrom(this.result);
			}

			// Token: 0x170002D3 RID: 723
			// (get) Token: 0x0600097D RID: 2429 RVA: 0x00015F94 File Offset: 0x00014194
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return UninterpretedOption.Descriptor;
				}
			}

			// Token: 0x170002D4 RID: 724
			// (get) Token: 0x0600097E RID: 2430 RVA: 0x00015F9B File Offset: 0x0001419B
			public override UninterpretedOption DefaultInstanceForType
			{
				get
				{
					return UninterpretedOption.DefaultInstance;
				}
			}

			// Token: 0x0600097F RID: 2431 RVA: 0x00015FA2 File Offset: 0x000141A2
			public override UninterpretedOption BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x06000980 RID: 2432 RVA: 0x00015FC5 File Offset: 0x000141C5
			public override UninterpretedOption.Builder MergeFrom(IMessage other)
			{
				if (other is UninterpretedOption)
				{
					return this.MergeFrom((UninterpretedOption)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x06000981 RID: 2433 RVA: 0x00015FE8 File Offset: 0x000141E8
			public override UninterpretedOption.Builder MergeFrom(UninterpretedOption other)
			{
				if (other == UninterpretedOption.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.name_.Count != 0)
				{
					this.result.name_.Add(other.name_);
				}
				if (other.HasIdentifierValue)
				{
					this.IdentifierValue = other.IdentifierValue;
				}
				if (other.HasPositiveIntValue)
				{
					this.PositiveIntValue = other.PositiveIntValue;
				}
				if (other.HasNegativeIntValue)
				{
					this.NegativeIntValue = other.NegativeIntValue;
				}
				if (other.HasDoubleValue)
				{
					this.DoubleValue = other.DoubleValue;
				}
				if (other.HasStringValue)
				{
					this.StringValue = other.StringValue;
				}
				if (other.HasAggregateValue)
				{
					this.AggregateValue = other.AggregateValue;
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x06000982 RID: 2434 RVA: 0x000160AF File Offset: 0x000142AF
			public override UninterpretedOption.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x06000983 RID: 2435 RVA: 0x000160C0 File Offset: 0x000142C0
			public override UninterpretedOption.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(UninterpretedOption._uninterpretedOptionFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = UninterpretedOption._uninterpretedOptionFieldTags[num2];
					}
					uint num3 = num;
					if (num3 <= 32U)
					{
						if (num3 <= 18U)
						{
							if (num3 == 0U)
							{
								throw InvalidProtocolBufferException.InvalidTag();
							}
							if (num3 == 18U)
							{
								input.ReadMessageArray<UninterpretedOption.Types.NamePart>(num, text, this.result.name_, UninterpretedOption.Types.NamePart.DefaultInstance, extensionRegistry);
								continue;
							}
						}
						else
						{
							if (num3 == 26U)
							{
								this.result.hasIdentifierValue = input.ReadString(ref this.result.identifierValue_);
								continue;
							}
							if (num3 == 32U)
							{
								this.result.hasPositiveIntValue = input.ReadUInt64(ref this.result.positiveIntValue_);
								continue;
							}
						}
					}
					else if (num3 <= 49U)
					{
						if (num3 == 40U)
						{
							this.result.hasNegativeIntValue = input.ReadInt64(ref this.result.negativeIntValue_);
							continue;
						}
						if (num3 == 49U)
						{
							this.result.hasDoubleValue = input.ReadDouble(ref this.result.doubleValue_);
							continue;
						}
					}
					else
					{
						if (num3 == 58U)
						{
							this.result.hasStringValue = input.ReadBytes(ref this.result.stringValue_);
							continue;
						}
						if (num3 == 66U)
						{
							this.result.hasAggregateValue = input.ReadString(ref this.result.aggregateValue_);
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

			// Token: 0x170002D5 RID: 725
			// (get) Token: 0x06000984 RID: 2436 RVA: 0x000162B2 File Offset: 0x000144B2
			public IPopsicleList<UninterpretedOption.Types.NamePart> NameList
			{
				get
				{
					return this.PrepareBuilder().name_;
				}
			}

			// Token: 0x170002D6 RID: 726
			// (get) Token: 0x06000985 RID: 2437 RVA: 0x000162BF File Offset: 0x000144BF
			public int NameCount
			{
				get
				{
					return this.result.NameCount;
				}
			}

			// Token: 0x06000986 RID: 2438 RVA: 0x000162CC File Offset: 0x000144CC
			public UninterpretedOption.Types.NamePart GetName(int index)
			{
				return this.result.GetName(index);
			}

			// Token: 0x06000987 RID: 2439 RVA: 0x000162DA File Offset: 0x000144DA
			public UninterpretedOption.Builder SetName(int index, UninterpretedOption.Types.NamePart value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.name_[index] = value;
				return this;
			}

			// Token: 0x06000988 RID: 2440 RVA: 0x00016301 File Offset: 0x00014501
			public UninterpretedOption.Builder SetName(int index, UninterpretedOption.Types.NamePart.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.name_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x06000989 RID: 2441 RVA: 0x0001632D File Offset: 0x0001452D
			public UninterpretedOption.Builder AddName(UninterpretedOption.Types.NamePart value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.name_.Add(value);
				return this;
			}

			// Token: 0x0600098A RID: 2442 RVA: 0x00016353 File Offset: 0x00014553
			public UninterpretedOption.Builder AddName(UninterpretedOption.Types.NamePart.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.name_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x0600098B RID: 2443 RVA: 0x0001637E File Offset: 0x0001457E
			public UninterpretedOption.Builder AddRangeName(IEnumerable<UninterpretedOption.Types.NamePart> values)
			{
				this.PrepareBuilder();
				this.result.name_.Add(values);
				return this;
			}

			// Token: 0x0600098C RID: 2444 RVA: 0x00016399 File Offset: 0x00014599
			public UninterpretedOption.Builder ClearName()
			{
				this.PrepareBuilder();
				this.result.name_.Clear();
				return this;
			}

			// Token: 0x170002D7 RID: 727
			// (get) Token: 0x0600098D RID: 2445 RVA: 0x000163B3 File Offset: 0x000145B3
			public bool HasIdentifierValue
			{
				get
				{
					return this.result.hasIdentifierValue;
				}
			}

			// Token: 0x170002D8 RID: 728
			// (get) Token: 0x0600098E RID: 2446 RVA: 0x000163C0 File Offset: 0x000145C0
			// (set) Token: 0x0600098F RID: 2447 RVA: 0x000163CD File Offset: 0x000145CD
			public string IdentifierValue
			{
				get
				{
					return this.result.IdentifierValue;
				}
				set
				{
					this.SetIdentifierValue(value);
				}
			}

			// Token: 0x06000990 RID: 2448 RVA: 0x000163D7 File Offset: 0x000145D7
			public UninterpretedOption.Builder SetIdentifierValue(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasIdentifierValue = true;
				this.result.identifierValue_ = value;
				return this;
			}

			// Token: 0x06000991 RID: 2449 RVA: 0x00016404 File Offset: 0x00014604
			public UninterpretedOption.Builder ClearIdentifierValue()
			{
				this.PrepareBuilder();
				this.result.hasIdentifierValue = false;
				this.result.identifierValue_ = "";
				return this;
			}

			// Token: 0x170002D9 RID: 729
			// (get) Token: 0x06000992 RID: 2450 RVA: 0x0001642A File Offset: 0x0001462A
			public bool HasPositiveIntValue
			{
				get
				{
					return this.result.hasPositiveIntValue;
				}
			}

			// Token: 0x170002DA RID: 730
			// (get) Token: 0x06000993 RID: 2451 RVA: 0x00016437 File Offset: 0x00014637
			// (set) Token: 0x06000994 RID: 2452 RVA: 0x00016444 File Offset: 0x00014644
			[CLSCompliant(false)]
			public ulong PositiveIntValue
			{
				get
				{
					return this.result.PositiveIntValue;
				}
				set
				{
					this.SetPositiveIntValue(value);
				}
			}

			// Token: 0x06000995 RID: 2453 RVA: 0x0001644E File Offset: 0x0001464E
			[CLSCompliant(false)]
			public UninterpretedOption.Builder SetPositiveIntValue(ulong value)
			{
				this.PrepareBuilder();
				this.result.hasPositiveIntValue = true;
				this.result.positiveIntValue_ = value;
				return this;
			}

			// Token: 0x06000996 RID: 2454 RVA: 0x00016470 File Offset: 0x00014670
			public UninterpretedOption.Builder ClearPositiveIntValue()
			{
				this.PrepareBuilder();
				this.result.hasPositiveIntValue = false;
				this.result.positiveIntValue_ = 0UL;
				return this;
			}

			// Token: 0x170002DB RID: 731
			// (get) Token: 0x06000997 RID: 2455 RVA: 0x00016493 File Offset: 0x00014693
			public bool HasNegativeIntValue
			{
				get
				{
					return this.result.hasNegativeIntValue;
				}
			}

			// Token: 0x170002DC RID: 732
			// (get) Token: 0x06000998 RID: 2456 RVA: 0x000164A0 File Offset: 0x000146A0
			// (set) Token: 0x06000999 RID: 2457 RVA: 0x000164AD File Offset: 0x000146AD
			public long NegativeIntValue
			{
				get
				{
					return this.result.NegativeIntValue;
				}
				set
				{
					this.SetNegativeIntValue(value);
				}
			}

			// Token: 0x0600099A RID: 2458 RVA: 0x000164B7 File Offset: 0x000146B7
			public UninterpretedOption.Builder SetNegativeIntValue(long value)
			{
				this.PrepareBuilder();
				this.result.hasNegativeIntValue = true;
				this.result.negativeIntValue_ = value;
				return this;
			}

			// Token: 0x0600099B RID: 2459 RVA: 0x000164D9 File Offset: 0x000146D9
			public UninterpretedOption.Builder ClearNegativeIntValue()
			{
				this.PrepareBuilder();
				this.result.hasNegativeIntValue = false;
				this.result.negativeIntValue_ = 0L;
				return this;
			}

			// Token: 0x170002DD RID: 733
			// (get) Token: 0x0600099C RID: 2460 RVA: 0x000164FC File Offset: 0x000146FC
			public bool HasDoubleValue
			{
				get
				{
					return this.result.hasDoubleValue;
				}
			}

			// Token: 0x170002DE RID: 734
			// (get) Token: 0x0600099D RID: 2461 RVA: 0x00016509 File Offset: 0x00014709
			// (set) Token: 0x0600099E RID: 2462 RVA: 0x00016516 File Offset: 0x00014716
			public double DoubleValue
			{
				get
				{
					return this.result.DoubleValue;
				}
				set
				{
					this.SetDoubleValue(value);
				}
			}

			// Token: 0x0600099F RID: 2463 RVA: 0x00016520 File Offset: 0x00014720
			public UninterpretedOption.Builder SetDoubleValue(double value)
			{
				this.PrepareBuilder();
				this.result.hasDoubleValue = true;
				this.result.doubleValue_ = value;
				return this;
			}

			// Token: 0x060009A0 RID: 2464 RVA: 0x00016542 File Offset: 0x00014742
			public UninterpretedOption.Builder ClearDoubleValue()
			{
				this.PrepareBuilder();
				this.result.hasDoubleValue = false;
				this.result.doubleValue_ = 0.0;
				return this;
			}

			// Token: 0x170002DF RID: 735
			// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0001656C File Offset: 0x0001476C
			public bool HasStringValue
			{
				get
				{
					return this.result.hasStringValue;
				}
			}

			// Token: 0x170002E0 RID: 736
			// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00016579 File Offset: 0x00014779
			// (set) Token: 0x060009A3 RID: 2467 RVA: 0x00016586 File Offset: 0x00014786
			public ByteString StringValue
			{
				get
				{
					return this.result.StringValue;
				}
				set
				{
					this.SetStringValue(value);
				}
			}

			// Token: 0x060009A4 RID: 2468 RVA: 0x00016590 File Offset: 0x00014790
			public UninterpretedOption.Builder SetStringValue(ByteString value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasStringValue = true;
				this.result.stringValue_ = value;
				return this;
			}

			// Token: 0x060009A5 RID: 2469 RVA: 0x000165BD File Offset: 0x000147BD
			public UninterpretedOption.Builder ClearStringValue()
			{
				this.PrepareBuilder();
				this.result.hasStringValue = false;
				this.result.stringValue_ = ByteString.Empty;
				return this;
			}

			// Token: 0x170002E1 RID: 737
			// (get) Token: 0x060009A6 RID: 2470 RVA: 0x000165E3 File Offset: 0x000147E3
			public bool HasAggregateValue
			{
				get
				{
					return this.result.hasAggregateValue;
				}
			}

			// Token: 0x170002E2 RID: 738
			// (get) Token: 0x060009A7 RID: 2471 RVA: 0x000165F0 File Offset: 0x000147F0
			// (set) Token: 0x060009A8 RID: 2472 RVA: 0x000165FD File Offset: 0x000147FD
			public string AggregateValue
			{
				get
				{
					return this.result.AggregateValue;
				}
				set
				{
					this.SetAggregateValue(value);
				}
			}

			// Token: 0x060009A9 RID: 2473 RVA: 0x00016607 File Offset: 0x00014807
			public UninterpretedOption.Builder SetAggregateValue(string value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.hasAggregateValue = true;
				this.result.aggregateValue_ = value;
				return this;
			}

			// Token: 0x060009AA RID: 2474 RVA: 0x00016634 File Offset: 0x00014834
			public UninterpretedOption.Builder ClearAggregateValue()
			{
				this.PrepareBuilder();
				this.result.hasAggregateValue = false;
				this.result.aggregateValue_ = "";
				return this;
			}

			// Token: 0x04000210 RID: 528
			private bool resultIsReadOnly;

			// Token: 0x04000211 RID: 529
			private UninterpretedOption result;
		}
	}
}
