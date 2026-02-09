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
	// Token: 0x02000070 RID: 112
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("ProtoGen", "2.4.1.473")]
	public sealed class SourceCodeInfo : GeneratedMessage<SourceCodeInfo, SourceCodeInfo.Builder>
	{
		// Token: 0x060009AB RID: 2475 RVA: 0x0001665A File Offset: 0x0001485A
		private SourceCodeInfo()
		{
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00016674 File Offset: 0x00014874
		public static SourceCodeInfo DefaultInstance
		{
			get
			{
				return SourceCodeInfo.defaultInstance;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0001667B File Offset: 0x0001487B
		public override SourceCodeInfo DefaultInstanceForType
		{
			get
			{
				return SourceCodeInfo.DefaultInstance;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x00016682 File Offset: 0x00014882
		protected override SourceCodeInfo ThisMessage
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x00016685 File Offset: 0x00014885
		public static MessageDescriptor Descriptor
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo__Descriptor;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0001668C File Offset: 0x0001488C
		protected override FieldAccessorTable<SourceCodeInfo, SourceCodeInfo.Builder> InternalFieldAccessors
		{
			get
			{
				return DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo__FieldAccessorTable;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00016693 File Offset: 0x00014893
		public IList<SourceCodeInfo.Types.Location> LocationList
		{
			get
			{
				return this.location_;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x0001669B File Offset: 0x0001489B
		public int LocationCount
		{
			get
			{
				return this.location_.Count;
			}
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x000166A8 File Offset: 0x000148A8
		public SourceCodeInfo.Types.Location GetLocation(int index)
		{
			return this.location_[index];
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x000166B6 File Offset: 0x000148B6
		public override bool IsInitialized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x000166BC File Offset: 0x000148BC
		public override void WriteTo(ICodedOutputStream output)
		{
			int serializedSize = this.SerializedSize;
			string[] sourceCodeInfoFieldNames = SourceCodeInfo._sourceCodeInfoFieldNames;
			if (this.location_.Count > 0)
			{
				output.WriteMessageArray<SourceCodeInfo.Types.Location>(1, sourceCodeInfoFieldNames[0], this.location_);
			}
			this.UnknownFields.WriteTo(output);
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x00016700 File Offset: 0x00014900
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
				foreach (SourceCodeInfo.Types.Location value in this.LocationList)
				{
					num += CodedOutputStream.ComputeMessageSize(1, value);
				}
				num += this.UnknownFields.SerializedSize;
				this.memoizedSerializedSize = num;
				return num;
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00016778 File Offset: 0x00014978
		public static SourceCodeInfo ParseFrom(ByteString data)
		{
			return SourceCodeInfo.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0001678A File Offset: 0x0001498A
		public static SourceCodeInfo ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
		{
			return SourceCodeInfo.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0001679D File Offset: 0x0001499D
		public static SourceCodeInfo ParseFrom(byte[] data)
		{
			return SourceCodeInfo.CreateBuilder().MergeFrom(data).BuildParsed();
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x000167AF File Offset: 0x000149AF
		public static SourceCodeInfo ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
		{
			return SourceCodeInfo.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x000167C2 File Offset: 0x000149C2
		public static SourceCodeInfo ParseFrom(Stream input)
		{
			return SourceCodeInfo.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x000167D4 File Offset: 0x000149D4
		public static SourceCodeInfo ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return SourceCodeInfo.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x000167E7 File Offset: 0x000149E7
		public static SourceCodeInfo ParseDelimitedFrom(Stream input)
		{
			return SourceCodeInfo.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x000167F9 File Offset: 0x000149F9
		public static SourceCodeInfo ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
		{
			return SourceCodeInfo.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0001680C File Offset: 0x00014A0C
		public static SourceCodeInfo ParseFrom(ICodedInputStream input)
		{
			return SourceCodeInfo.CreateBuilder().MergeFrom(input).BuildParsed();
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0001681E File Offset: 0x00014A1E
		public static SourceCodeInfo ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
		{
			return SourceCodeInfo.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00016831 File Offset: 0x00014A31
		private SourceCodeInfo MakeReadOnly()
		{
			this.location_.MakeReadOnly();
			return this;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0001683F File Offset: 0x00014A3F
		public static SourceCodeInfo.Builder CreateBuilder()
		{
			return new SourceCodeInfo.Builder();
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00016846 File Offset: 0x00014A46
		public override SourceCodeInfo.Builder ToBuilder()
		{
			return SourceCodeInfo.CreateBuilder(this);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0001684E File Offset: 0x00014A4E
		public override SourceCodeInfo.Builder CreateBuilderForType()
		{
			return new SourceCodeInfo.Builder();
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00016855 File Offset: 0x00014A55
		public static SourceCodeInfo.Builder CreateBuilder(SourceCodeInfo prototype)
		{
			return new SourceCodeInfo.Builder(prototype);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00016860 File Offset: 0x00014A60
		static SourceCodeInfo()
		{
			object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
		}

		// Token: 0x04000212 RID: 530
		public const int LocationFieldNumber = 1;

		// Token: 0x04000213 RID: 531
		private static readonly SourceCodeInfo defaultInstance = new SourceCodeInfo().MakeReadOnly();

		// Token: 0x04000214 RID: 532
		private static readonly string[] _sourceCodeInfoFieldNames = new string[]
		{
			"location"
		};

		// Token: 0x04000215 RID: 533
		private static readonly uint[] _sourceCodeInfoFieldTags = new uint[]
		{
			10U
		};

		// Token: 0x04000216 RID: 534
		private PopsicleList<SourceCodeInfo.Types.Location> location_ = new PopsicleList<SourceCodeInfo.Types.Location>();

		// Token: 0x04000217 RID: 535
		private int memoizedSerializedSize = -1;

		// Token: 0x02000071 RID: 113
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		[CompilerGenerated]
		public static class Types
		{
			// Token: 0x02000072 RID: 114
			[CompilerGenerated]
			[GeneratedCode("ProtoGen", "2.4.1.473")]
			[DebuggerNonUserCode]
			public sealed class Location : GeneratedMessage<SourceCodeInfo.Types.Location, SourceCodeInfo.Types.Location.Builder>
			{
				// Token: 0x060009C7 RID: 2503 RVA: 0x000168AF File Offset: 0x00014AAF
				private Location()
				{
				}

				// Token: 0x170002EC RID: 748
				// (get) Token: 0x060009C8 RID: 2504 RVA: 0x000168D4 File Offset: 0x00014AD4
				public static SourceCodeInfo.Types.Location DefaultInstance
				{
					get
					{
						return SourceCodeInfo.Types.Location.defaultInstance;
					}
				}

				// Token: 0x170002ED RID: 749
				// (get) Token: 0x060009C9 RID: 2505 RVA: 0x000168DB File Offset: 0x00014ADB
				public override SourceCodeInfo.Types.Location DefaultInstanceForType
				{
					get
					{
						return SourceCodeInfo.Types.Location.DefaultInstance;
					}
				}

				// Token: 0x170002EE RID: 750
				// (get) Token: 0x060009CA RID: 2506 RVA: 0x000168E2 File Offset: 0x00014AE2
				protected override SourceCodeInfo.Types.Location ThisMessage
				{
					get
					{
						return this;
					}
				}

				// Token: 0x170002EF RID: 751
				// (get) Token: 0x060009CB RID: 2507 RVA: 0x000168E5 File Offset: 0x00014AE5
				public static MessageDescriptor Descriptor
				{
					get
					{
						return DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo_Location__Descriptor;
					}
				}

				// Token: 0x170002F0 RID: 752
				// (get) Token: 0x060009CC RID: 2508 RVA: 0x000168EC File Offset: 0x00014AEC
				protected override FieldAccessorTable<SourceCodeInfo.Types.Location, SourceCodeInfo.Types.Location.Builder> InternalFieldAccessors
				{
					get
					{
						return DescriptorProtoFile.internal__static_google_protobuf_SourceCodeInfo_Location__FieldAccessorTable;
					}
				}

				// Token: 0x170002F1 RID: 753
				// (get) Token: 0x060009CD RID: 2509 RVA: 0x000168F3 File Offset: 0x00014AF3
				public IList<int> PathList
				{
					get
					{
						return Lists.AsReadOnly<int>(this.path_);
					}
				}

				// Token: 0x170002F2 RID: 754
				// (get) Token: 0x060009CE RID: 2510 RVA: 0x00016900 File Offset: 0x00014B00
				public int PathCount
				{
					get
					{
						return this.path_.Count;
					}
				}

				// Token: 0x060009CF RID: 2511 RVA: 0x0001690D File Offset: 0x00014B0D
				public int GetPath(int index)
				{
					return this.path_[index];
				}

				// Token: 0x170002F3 RID: 755
				// (get) Token: 0x060009D0 RID: 2512 RVA: 0x0001691B File Offset: 0x00014B1B
				public IList<int> SpanList
				{
					get
					{
						return Lists.AsReadOnly<int>(this.span_);
					}
				}

				// Token: 0x170002F4 RID: 756
				// (get) Token: 0x060009D1 RID: 2513 RVA: 0x00016928 File Offset: 0x00014B28
				public int SpanCount
				{
					get
					{
						return this.span_.Count;
					}
				}

				// Token: 0x060009D2 RID: 2514 RVA: 0x00016935 File Offset: 0x00014B35
				public int GetSpan(int index)
				{
					return this.span_[index];
				}

				// Token: 0x170002F5 RID: 757
				// (get) Token: 0x060009D3 RID: 2515 RVA: 0x00016943 File Offset: 0x00014B43
				public override bool IsInitialized
				{
					get
					{
						return true;
					}
				}

				// Token: 0x060009D4 RID: 2516 RVA: 0x00016948 File Offset: 0x00014B48
				public override void WriteTo(ICodedOutputStream output)
				{
					int serializedSize = this.SerializedSize;
					string[] locationFieldNames = SourceCodeInfo.Types.Location._locationFieldNames;
					if (this.path_.Count > 0)
					{
						output.WritePackedInt32Array(1, locationFieldNames[0], this.pathMemoizedSerializedSize, this.path_);
					}
					if (this.span_.Count > 0)
					{
						output.WritePackedInt32Array(2, locationFieldNames[1], this.spanMemoizedSerializedSize, this.span_);
					}
					this.UnknownFields.WriteTo(output);
				}

				// Token: 0x170002F6 RID: 758
				// (get) Token: 0x060009D5 RID: 2517 RVA: 0x000169B8 File Offset: 0x00014BB8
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
						int num2 = 0;
						foreach (int value in this.PathList)
						{
							num2 += CodedOutputStream.ComputeInt32SizeNoTag(value);
						}
						num += num2;
						if (this.path_.Count != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32SizeNoTag(num2);
						}
						this.pathMemoizedSerializedSize = num2;
						int num3 = 0;
						foreach (int value2 in this.SpanList)
						{
							num3 += CodedOutputStream.ComputeInt32SizeNoTag(value2);
						}
						num += num3;
						if (this.span_.Count != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32SizeNoTag(num3);
						}
						this.spanMemoizedSerializedSize = num3;
						num += this.UnknownFields.SerializedSize;
						this.memoizedSerializedSize = num;
						return num;
					}
				}

				// Token: 0x060009D6 RID: 2518 RVA: 0x00016AC0 File Offset: 0x00014CC0
				public static SourceCodeInfo.Types.Location ParseFrom(ByteString data)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeFrom(data).BuildParsed();
				}

				// Token: 0x060009D7 RID: 2519 RVA: 0x00016AD2 File Offset: 0x00014CD2
				public static SourceCodeInfo.Types.Location ParseFrom(ByteString data, ExtensionRegistry extensionRegistry)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
				}

				// Token: 0x060009D8 RID: 2520 RVA: 0x00016AE5 File Offset: 0x00014CE5
				public static SourceCodeInfo.Types.Location ParseFrom(byte[] data)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeFrom(data).BuildParsed();
				}

				// Token: 0x060009D9 RID: 2521 RVA: 0x00016AF7 File Offset: 0x00014CF7
				public static SourceCodeInfo.Types.Location ParseFrom(byte[] data, ExtensionRegistry extensionRegistry)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeFrom(data, extensionRegistry).BuildParsed();
				}

				// Token: 0x060009DA RID: 2522 RVA: 0x00016B0A File Offset: 0x00014D0A
				public static SourceCodeInfo.Types.Location ParseFrom(Stream input)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeFrom(input).BuildParsed();
				}

				// Token: 0x060009DB RID: 2523 RVA: 0x00016B1C File Offset: 0x00014D1C
				public static SourceCodeInfo.Types.Location ParseFrom(Stream input, ExtensionRegistry extensionRegistry)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
				}

				// Token: 0x060009DC RID: 2524 RVA: 0x00016B2F File Offset: 0x00014D2F
				public static SourceCodeInfo.Types.Location ParseDelimitedFrom(Stream input)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeDelimitedFrom(input).BuildParsed();
				}

				// Token: 0x060009DD RID: 2525 RVA: 0x00016B41 File Offset: 0x00014D41
				public static SourceCodeInfo.Types.Location ParseDelimitedFrom(Stream input, ExtensionRegistry extensionRegistry)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeDelimitedFrom(input, extensionRegistry).BuildParsed();
				}

				// Token: 0x060009DE RID: 2526 RVA: 0x00016B54 File Offset: 0x00014D54
				public static SourceCodeInfo.Types.Location ParseFrom(ICodedInputStream input)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeFrom(input).BuildParsed();
				}

				// Token: 0x060009DF RID: 2527 RVA: 0x00016B66 File Offset: 0x00014D66
				public static SourceCodeInfo.Types.Location ParseFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
				{
					return SourceCodeInfo.Types.Location.CreateBuilder().MergeFrom(input, extensionRegistry).BuildParsed();
				}

				// Token: 0x060009E0 RID: 2528 RVA: 0x00016B79 File Offset: 0x00014D79
				private SourceCodeInfo.Types.Location MakeReadOnly()
				{
					this.path_.MakeReadOnly();
					this.span_.MakeReadOnly();
					return this;
				}

				// Token: 0x060009E1 RID: 2529 RVA: 0x00016B92 File Offset: 0x00014D92
				public static SourceCodeInfo.Types.Location.Builder CreateBuilder()
				{
					return new SourceCodeInfo.Types.Location.Builder();
				}

				// Token: 0x060009E2 RID: 2530 RVA: 0x00016B99 File Offset: 0x00014D99
				public override SourceCodeInfo.Types.Location.Builder ToBuilder()
				{
					return SourceCodeInfo.Types.Location.CreateBuilder(this);
				}

				// Token: 0x060009E3 RID: 2531 RVA: 0x00016BA1 File Offset: 0x00014DA1
				public override SourceCodeInfo.Types.Location.Builder CreateBuilderForType()
				{
					return new SourceCodeInfo.Types.Location.Builder();
				}

				// Token: 0x060009E4 RID: 2532 RVA: 0x00016BA8 File Offset: 0x00014DA8
				public static SourceCodeInfo.Types.Location.Builder CreateBuilder(SourceCodeInfo.Types.Location prototype)
				{
					return new SourceCodeInfo.Types.Location.Builder(prototype);
				}

				// Token: 0x060009E5 RID: 2533 RVA: 0x00016BB0 File Offset: 0x00014DB0
				static Location()
				{
					object.ReferenceEquals(DescriptorProtoFile.Descriptor, null);
				}

				// Token: 0x04000218 RID: 536
				public const int PathFieldNumber = 1;

				// Token: 0x04000219 RID: 537
				public const int SpanFieldNumber = 2;

				// Token: 0x0400021A RID: 538
				private static readonly SourceCodeInfo.Types.Location defaultInstance = new SourceCodeInfo.Types.Location().MakeReadOnly();

				// Token: 0x0400021B RID: 539
				private static readonly string[] _locationFieldNames = new string[]
				{
					"path",
					"span"
				};

				// Token: 0x0400021C RID: 540
				private static readonly uint[] _locationFieldTags = new uint[]
				{
					10U,
					18U
				};

				// Token: 0x0400021D RID: 541
				private int pathMemoizedSerializedSize;

				// Token: 0x0400021E RID: 542
				private PopsicleList<int> path_ = new PopsicleList<int>();

				// Token: 0x0400021F RID: 543
				private int spanMemoizedSerializedSize;

				// Token: 0x04000220 RID: 544
				private PopsicleList<int> span_ = new PopsicleList<int>();

				// Token: 0x04000221 RID: 545
				private int memoizedSerializedSize = -1;

				// Token: 0x02000073 RID: 115
				[GeneratedCode("ProtoGen", "2.4.1.473")]
				[CompilerGenerated]
				[DebuggerNonUserCode]
				public sealed class Builder : GeneratedBuilder<SourceCodeInfo.Types.Location, SourceCodeInfo.Types.Location.Builder>
				{
					// Token: 0x170002F7 RID: 759
					// (get) Token: 0x060009E6 RID: 2534 RVA: 0x00016C0C File Offset: 0x00014E0C
					protected override SourceCodeInfo.Types.Location.Builder ThisBuilder
					{
						get
						{
							return this;
						}
					}

					// Token: 0x060009E7 RID: 2535 RVA: 0x00016C0F File Offset: 0x00014E0F
					public Builder()
					{
						this.result = SourceCodeInfo.Types.Location.DefaultInstance;
						this.resultIsReadOnly = true;
					}

					// Token: 0x060009E8 RID: 2536 RVA: 0x00016C29 File Offset: 0x00014E29
					internal Builder(SourceCodeInfo.Types.Location cloneFrom)
					{
						this.result = cloneFrom;
						this.resultIsReadOnly = true;
					}

					// Token: 0x060009E9 RID: 2537 RVA: 0x00016C40 File Offset: 0x00014E40
					private SourceCodeInfo.Types.Location PrepareBuilder()
					{
						if (this.resultIsReadOnly)
						{
							SourceCodeInfo.Types.Location other = this.result;
							this.result = new SourceCodeInfo.Types.Location();
							this.resultIsReadOnly = false;
							this.MergeFrom(other);
						}
						return this.result;
					}

					// Token: 0x170002F8 RID: 760
					// (get) Token: 0x060009EA RID: 2538 RVA: 0x00016C7C File Offset: 0x00014E7C
					public override bool IsInitialized
					{
						get
						{
							return this.result.IsInitialized;
						}
					}

					// Token: 0x170002F9 RID: 761
					// (get) Token: 0x060009EB RID: 2539 RVA: 0x00016C89 File Offset: 0x00014E89
					protected override SourceCodeInfo.Types.Location MessageBeingBuilt
					{
						get
						{
							return this.PrepareBuilder();
						}
					}

					// Token: 0x060009EC RID: 2540 RVA: 0x00016C91 File Offset: 0x00014E91
					public override SourceCodeInfo.Types.Location.Builder Clear()
					{
						this.result = SourceCodeInfo.Types.Location.DefaultInstance;
						this.resultIsReadOnly = true;
						return this;
					}

					// Token: 0x060009ED RID: 2541 RVA: 0x00016CA6 File Offset: 0x00014EA6
					public override SourceCodeInfo.Types.Location.Builder Clone()
					{
						if (this.resultIsReadOnly)
						{
							return new SourceCodeInfo.Types.Location.Builder(this.result);
						}
						return new SourceCodeInfo.Types.Location.Builder().MergeFrom(this.result);
					}

					// Token: 0x170002FA RID: 762
					// (get) Token: 0x060009EE RID: 2542 RVA: 0x00016CCC File Offset: 0x00014ECC
					public override MessageDescriptor DescriptorForType
					{
						get
						{
							return SourceCodeInfo.Types.Location.Descriptor;
						}
					}

					// Token: 0x170002FB RID: 763
					// (get) Token: 0x060009EF RID: 2543 RVA: 0x00016CD3 File Offset: 0x00014ED3
					public override SourceCodeInfo.Types.Location DefaultInstanceForType
					{
						get
						{
							return SourceCodeInfo.Types.Location.DefaultInstance;
						}
					}

					// Token: 0x060009F0 RID: 2544 RVA: 0x00016CDA File Offset: 0x00014EDA
					public override SourceCodeInfo.Types.Location BuildPartial()
					{
						if (this.resultIsReadOnly)
						{
							return this.result;
						}
						this.resultIsReadOnly = true;
						return this.result.MakeReadOnly();
					}

					// Token: 0x060009F1 RID: 2545 RVA: 0x00016CFD File Offset: 0x00014EFD
					public override SourceCodeInfo.Types.Location.Builder MergeFrom(IMessage other)
					{
						if (other is SourceCodeInfo.Types.Location)
						{
							return this.MergeFrom((SourceCodeInfo.Types.Location)other);
						}
						base.MergeFrom(other);
						return this;
					}

					// Token: 0x060009F2 RID: 2546 RVA: 0x00016D20 File Offset: 0x00014F20
					public override SourceCodeInfo.Types.Location.Builder MergeFrom(SourceCodeInfo.Types.Location other)
					{
						if (other == SourceCodeInfo.Types.Location.DefaultInstance)
						{
							return this;
						}
						this.PrepareBuilder();
						if (other.path_.Count != 0)
						{
							this.result.path_.Add(other.path_);
						}
						if (other.span_.Count != 0)
						{
							this.result.span_.Add(other.span_);
						}
						this.MergeUnknownFields(other.UnknownFields);
						return this;
					}

					// Token: 0x060009F3 RID: 2547 RVA: 0x00016D92 File Offset: 0x00014F92
					public override SourceCodeInfo.Types.Location.Builder MergeFrom(ICodedInputStream input)
					{
						return this.MergeFrom(input, ExtensionRegistry.Empty);
					}

					// Token: 0x060009F4 RID: 2548 RVA: 0x00016DA0 File Offset: 0x00014FA0
					public override SourceCodeInfo.Types.Location.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
					{
						this.PrepareBuilder();
						UnknownFieldSet.Builder builder = null;
						uint num;
						string text;
						while (input.ReadTag(out num, out text))
						{
							if (num == 0U && text != null)
							{
								int num2 = Array.BinarySearch<string>(SourceCodeInfo.Types.Location._locationFieldNames, text, StringComparer.Ordinal);
								if (num2 < 0)
								{
									if (builder == null)
									{
										builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
									}
									this.ParseUnknownField(input, builder, extensionRegistry, num, text);
									continue;
								}
								num = SourceCodeInfo.Types.Location._locationFieldTags[num2];
							}
							uint num3 = num;
							if (num3 == 0U)
							{
								throw InvalidProtocolBufferException.InvalidTag();
							}
							switch (num3)
							{
							case 8U:
							case 10U:
								input.ReadInt32Array(num, text, this.result.path_);
								continue;
							case 9U:
								break;
							default:
								switch (num3)
								{
								case 16U:
								case 18U:
									input.ReadInt32Array(num, text, this.result.span_);
									continue;
								}
								break;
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

					// Token: 0x170002FC RID: 764
					// (get) Token: 0x060009F5 RID: 2549 RVA: 0x00016EB8 File Offset: 0x000150B8
					public IPopsicleList<int> PathList
					{
						get
						{
							return this.PrepareBuilder().path_;
						}
					}

					// Token: 0x170002FD RID: 765
					// (get) Token: 0x060009F6 RID: 2550 RVA: 0x00016EC5 File Offset: 0x000150C5
					public int PathCount
					{
						get
						{
							return this.result.PathCount;
						}
					}

					// Token: 0x060009F7 RID: 2551 RVA: 0x00016ED2 File Offset: 0x000150D2
					public int GetPath(int index)
					{
						return this.result.GetPath(index);
					}

					// Token: 0x060009F8 RID: 2552 RVA: 0x00016EE0 File Offset: 0x000150E0
					public SourceCodeInfo.Types.Location.Builder SetPath(int index, int value)
					{
						this.PrepareBuilder();
						this.result.path_[index] = value;
						return this;
					}

					// Token: 0x060009F9 RID: 2553 RVA: 0x00016EFC File Offset: 0x000150FC
					public SourceCodeInfo.Types.Location.Builder AddPath(int value)
					{
						this.PrepareBuilder();
						this.result.path_.Add(value);
						return this;
					}

					// Token: 0x060009FA RID: 2554 RVA: 0x00016F17 File Offset: 0x00015117
					public SourceCodeInfo.Types.Location.Builder AddRangePath(IEnumerable<int> values)
					{
						this.PrepareBuilder();
						this.result.path_.Add(values);
						return this;
					}

					// Token: 0x060009FB RID: 2555 RVA: 0x00016F32 File Offset: 0x00015132
					public SourceCodeInfo.Types.Location.Builder ClearPath()
					{
						this.PrepareBuilder();
						this.result.path_.Clear();
						return this;
					}

					// Token: 0x170002FE RID: 766
					// (get) Token: 0x060009FC RID: 2556 RVA: 0x00016F4C File Offset: 0x0001514C
					public IPopsicleList<int> SpanList
					{
						get
						{
							return this.PrepareBuilder().span_;
						}
					}

					// Token: 0x170002FF RID: 767
					// (get) Token: 0x060009FD RID: 2557 RVA: 0x00016F59 File Offset: 0x00015159
					public int SpanCount
					{
						get
						{
							return this.result.SpanCount;
						}
					}

					// Token: 0x060009FE RID: 2558 RVA: 0x00016F66 File Offset: 0x00015166
					public int GetSpan(int index)
					{
						return this.result.GetSpan(index);
					}

					// Token: 0x060009FF RID: 2559 RVA: 0x00016F74 File Offset: 0x00015174
					public SourceCodeInfo.Types.Location.Builder SetSpan(int index, int value)
					{
						this.PrepareBuilder();
						this.result.span_[index] = value;
						return this;
					}

					// Token: 0x06000A00 RID: 2560 RVA: 0x00016F90 File Offset: 0x00015190
					public SourceCodeInfo.Types.Location.Builder AddSpan(int value)
					{
						this.PrepareBuilder();
						this.result.span_.Add(value);
						return this;
					}

					// Token: 0x06000A01 RID: 2561 RVA: 0x00016FAB File Offset: 0x000151AB
					public SourceCodeInfo.Types.Location.Builder AddRangeSpan(IEnumerable<int> values)
					{
						this.PrepareBuilder();
						this.result.span_.Add(values);
						return this;
					}

					// Token: 0x06000A02 RID: 2562 RVA: 0x00016FC6 File Offset: 0x000151C6
					public SourceCodeInfo.Types.Location.Builder ClearSpan()
					{
						this.PrepareBuilder();
						this.result.span_.Clear();
						return this;
					}

					// Token: 0x04000222 RID: 546
					private bool resultIsReadOnly;

					// Token: 0x04000223 RID: 547
					private SourceCodeInfo.Types.Location result;
				}
			}
		}

		// Token: 0x02000074 RID: 116
		[CompilerGenerated]
		[GeneratedCode("ProtoGen", "2.4.1.473")]
		[DebuggerNonUserCode]
		public sealed class Builder : GeneratedBuilder<SourceCodeInfo, SourceCodeInfo.Builder>
		{
			// Token: 0x17000300 RID: 768
			// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00016FE0 File Offset: 0x000151E0
			protected override SourceCodeInfo.Builder ThisBuilder
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06000A04 RID: 2564 RVA: 0x00016FE3 File Offset: 0x000151E3
			public Builder()
			{
				this.result = SourceCodeInfo.DefaultInstance;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000A05 RID: 2565 RVA: 0x00016FFD File Offset: 0x000151FD
			internal Builder(SourceCodeInfo cloneFrom)
			{
				this.result = cloneFrom;
				this.resultIsReadOnly = true;
			}

			// Token: 0x06000A06 RID: 2566 RVA: 0x00017014 File Offset: 0x00015214
			private SourceCodeInfo PrepareBuilder()
			{
				if (this.resultIsReadOnly)
				{
					SourceCodeInfo other = this.result;
					this.result = new SourceCodeInfo();
					this.resultIsReadOnly = false;
					this.MergeFrom(other);
				}
				return this.result;
			}

			// Token: 0x17000301 RID: 769
			// (get) Token: 0x06000A07 RID: 2567 RVA: 0x00017050 File Offset: 0x00015250
			public override bool IsInitialized
			{
				get
				{
					return this.result.IsInitialized;
				}
			}

			// Token: 0x17000302 RID: 770
			// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0001705D File Offset: 0x0001525D
			protected override SourceCodeInfo MessageBeingBuilt
			{
				get
				{
					return this.PrepareBuilder();
				}
			}

			// Token: 0x06000A09 RID: 2569 RVA: 0x00017065 File Offset: 0x00015265
			public override SourceCodeInfo.Builder Clear()
			{
				this.result = SourceCodeInfo.DefaultInstance;
				this.resultIsReadOnly = true;
				return this;
			}

			// Token: 0x06000A0A RID: 2570 RVA: 0x0001707A File Offset: 0x0001527A
			public override SourceCodeInfo.Builder Clone()
			{
				if (this.resultIsReadOnly)
				{
					return new SourceCodeInfo.Builder(this.result);
				}
				return new SourceCodeInfo.Builder().MergeFrom(this.result);
			}

			// Token: 0x17000303 RID: 771
			// (get) Token: 0x06000A0B RID: 2571 RVA: 0x000170A0 File Offset: 0x000152A0
			public override MessageDescriptor DescriptorForType
			{
				get
				{
					return SourceCodeInfo.Descriptor;
				}
			}

			// Token: 0x17000304 RID: 772
			// (get) Token: 0x06000A0C RID: 2572 RVA: 0x000170A7 File Offset: 0x000152A7
			public override SourceCodeInfo DefaultInstanceForType
			{
				get
				{
					return SourceCodeInfo.DefaultInstance;
				}
			}

			// Token: 0x06000A0D RID: 2573 RVA: 0x000170AE File Offset: 0x000152AE
			public override SourceCodeInfo BuildPartial()
			{
				if (this.resultIsReadOnly)
				{
					return this.result;
				}
				this.resultIsReadOnly = true;
				return this.result.MakeReadOnly();
			}

			// Token: 0x06000A0E RID: 2574 RVA: 0x000170D1 File Offset: 0x000152D1
			public override SourceCodeInfo.Builder MergeFrom(IMessage other)
			{
				if (other is SourceCodeInfo)
				{
					return this.MergeFrom((SourceCodeInfo)other);
				}
				base.MergeFrom(other);
				return this;
			}

			// Token: 0x06000A0F RID: 2575 RVA: 0x000170F4 File Offset: 0x000152F4
			public override SourceCodeInfo.Builder MergeFrom(SourceCodeInfo other)
			{
				if (other == SourceCodeInfo.DefaultInstance)
				{
					return this;
				}
				this.PrepareBuilder();
				if (other.location_.Count != 0)
				{
					this.result.location_.Add(other.location_);
				}
				this.MergeUnknownFields(other.UnknownFields);
				return this;
			}

			// Token: 0x06000A10 RID: 2576 RVA: 0x00017143 File Offset: 0x00015343
			public override SourceCodeInfo.Builder MergeFrom(ICodedInputStream input)
			{
				return this.MergeFrom(input, ExtensionRegistry.Empty);
			}

			// Token: 0x06000A11 RID: 2577 RVA: 0x00017154 File Offset: 0x00015354
			public override SourceCodeInfo.Builder MergeFrom(ICodedInputStream input, ExtensionRegistry extensionRegistry)
			{
				this.PrepareBuilder();
				UnknownFieldSet.Builder builder = null;
				uint num;
				string text;
				while (input.ReadTag(out num, out text))
				{
					if (num == 0U && text != null)
					{
						int num2 = Array.BinarySearch<string>(SourceCodeInfo._sourceCodeInfoFieldNames, text, StringComparer.Ordinal);
						if (num2 < 0)
						{
							if (builder == null)
							{
								builder = UnknownFieldSet.CreateBuilder(this.UnknownFields);
							}
							this.ParseUnknownField(input, builder, extensionRegistry, num, text);
							continue;
						}
						num = SourceCodeInfo._sourceCodeInfoFieldTags[num2];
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
						input.ReadMessageArray<SourceCodeInfo.Types.Location>(num, text, this.result.location_, SourceCodeInfo.Types.Location.DefaultInstance, extensionRegistry);
					}
				}
				if (builder != null)
				{
					this.UnknownFields = builder.Build();
				}
				return this;
			}

			// Token: 0x17000305 RID: 773
			// (get) Token: 0x06000A12 RID: 2578 RVA: 0x00017235 File Offset: 0x00015435
			public IPopsicleList<SourceCodeInfo.Types.Location> LocationList
			{
				get
				{
					return this.PrepareBuilder().location_;
				}
			}

			// Token: 0x17000306 RID: 774
			// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00017242 File Offset: 0x00015442
			public int LocationCount
			{
				get
				{
					return this.result.LocationCount;
				}
			}

			// Token: 0x06000A14 RID: 2580 RVA: 0x0001724F File Offset: 0x0001544F
			public SourceCodeInfo.Types.Location GetLocation(int index)
			{
				return this.result.GetLocation(index);
			}

			// Token: 0x06000A15 RID: 2581 RVA: 0x0001725D File Offset: 0x0001545D
			public SourceCodeInfo.Builder SetLocation(int index, SourceCodeInfo.Types.Location value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.location_[index] = value;
				return this;
			}

			// Token: 0x06000A16 RID: 2582 RVA: 0x00017284 File Offset: 0x00015484
			public SourceCodeInfo.Builder SetLocation(int index, SourceCodeInfo.Types.Location.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.location_[index] = builderForValue.Build();
				return this;
			}

			// Token: 0x06000A17 RID: 2583 RVA: 0x000172B0 File Offset: 0x000154B0
			public SourceCodeInfo.Builder AddLocation(SourceCodeInfo.Types.Location value)
			{
				ThrowHelper.ThrowIfNull(value, "value");
				this.PrepareBuilder();
				this.result.location_.Add(value);
				return this;
			}

			// Token: 0x06000A18 RID: 2584 RVA: 0x000172D6 File Offset: 0x000154D6
			public SourceCodeInfo.Builder AddLocation(SourceCodeInfo.Types.Location.Builder builderForValue)
			{
				ThrowHelper.ThrowIfNull(builderForValue, "builderForValue");
				this.PrepareBuilder();
				this.result.location_.Add(builderForValue.Build());
				return this;
			}

			// Token: 0x06000A19 RID: 2585 RVA: 0x00017301 File Offset: 0x00015501
			public SourceCodeInfo.Builder AddRangeLocation(IEnumerable<SourceCodeInfo.Types.Location> values)
			{
				this.PrepareBuilder();
				this.result.location_.Add(values);
				return this;
			}

			// Token: 0x06000A1A RID: 2586 RVA: 0x0001731C File Offset: 0x0001551C
			public SourceCodeInfo.Builder ClearLocation()
			{
				this.PrepareBuilder();
				this.result.location_.Clear();
				return this;
			}

			// Token: 0x04000224 RID: 548
			private bool resultIsReadOnly;

			// Token: 0x04000225 RID: 549
			private SourceCodeInfo result;
		}
	}
}
