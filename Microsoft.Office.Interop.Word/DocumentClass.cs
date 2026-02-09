using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C7 RID: 455
	[ComSourceInterfaces("Microsoft.Office.Interop.Word.DocumentEvents2\0Microsoft.Office.Interop.Word.DocumentEvents\0\0")]
	[Guid("00020906-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[DefaultMember("Name")]
	[ComImport]
	public class DocumentClass : _Document, Document, DocumentEvents2_Event, DocumentEvents_Event
	{
		// Token: 0x0600160F RID: 5647
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DocumentClass();

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06001610 RID: 5648
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06001611 RID: 5649
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06001612 RID: 5650
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06001613 RID: 5651
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06001614 RID: 5652
		[DispId(1000)]
		public virtual extern object BuiltInDocumentProperties { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06001615 RID: 5653
		[DispId(2)]
		public virtual extern object CustomDocumentProperties { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06001616 RID: 5654
		[DispId(3)]
		public virtual extern string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06001617 RID: 5655
		[DispId(4)]
		public virtual extern Bookmarks Bookmarks { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06001618 RID: 5656
		[DispId(6)]
		public virtual extern Tables Tables { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06001619 RID: 5657
		[DispId(7)]
		public virtual extern Footnotes Footnotes { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x0600161A RID: 5658
		[DispId(8)]
		public virtual extern Endnotes Endnotes { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x0600161B RID: 5659
		[DispId(9)]
		public virtual extern Comments Comments { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x0600161C RID: 5660
		[DispId(10)]
		public virtual extern WdDocumentType Type { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x0600161D RID: 5661
		// (set) Token: 0x0600161E RID: 5662
		[DispId(11)]
		public virtual extern bool AutoHyphenation { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x0600161F RID: 5663
		// (set) Token: 0x06001620 RID: 5664
		[DispId(12)]
		public virtual extern bool HyphenateCaps { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06001621 RID: 5665
		// (set) Token: 0x06001622 RID: 5666
		[DispId(13)]
		public virtual extern int HyphenationZone { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06001623 RID: 5667
		// (set) Token: 0x06001624 RID: 5668
		[DispId(14)]
		public virtual extern int ConsecutiveHyphensLimit { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06001625 RID: 5669
		[DispId(15)]
		public virtual extern Sections Sections { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06001626 RID: 5670
		[DispId(16)]
		public virtual extern Paragraphs Paragraphs { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06001627 RID: 5671
		[DispId(17)]
		public virtual extern Words Words { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06001628 RID: 5672
		[DispId(18)]
		public virtual extern Sentences Sentences { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06001629 RID: 5673
		[DispId(19)]
		public virtual extern Characters Characters { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x0600162A RID: 5674
		[DispId(20)]
		public virtual extern Fields Fields { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x0600162B RID: 5675
		[DispId(21)]
		public virtual extern FormFields FormFields { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x0600162C RID: 5676
		[DispId(22)]
		public virtual extern Styles Styles { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x0600162D RID: 5677
		[DispId(23)]
		public virtual extern Frames Frames { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x0600162E RID: 5678
		[DispId(25)]
		public virtual extern TablesOfFigures TablesOfFigures { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x0600162F RID: 5679
		[DispId(26)]
		public virtual extern Variables Variables { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06001630 RID: 5680
		[DispId(27)]
		public virtual extern MailMerge MailMerge { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06001631 RID: 5681
		[DispId(28)]
		public virtual extern Envelope Envelope { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06001632 RID: 5682
		[DispId(29)]
		public virtual extern string FullName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06001633 RID: 5683
		[DispId(30)]
		public virtual extern Revisions Revisions { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06001634 RID: 5684
		[DispId(31)]
		public virtual extern TablesOfContents TablesOfContents { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06001635 RID: 5685
		[DispId(32)]
		public virtual extern TablesOfAuthorities TablesOfAuthorities { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06001636 RID: 5686
		// (set) Token: 0x06001637 RID: 5687
		[DispId(1101)]
		public virtual extern PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06001638 RID: 5688
		[DispId(34)]
		public virtual extern Windows Windows { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06001639 RID: 5689
		// (set) Token: 0x0600163A RID: 5690
		[DispId(35)]
		public virtual extern bool HasRoutingSlip { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x0600163B RID: 5691
		[DispId(36)]
		public virtual extern RoutingSlip RoutingSlip { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x0600163C RID: 5692
		[DispId(37)]
		public virtual extern bool Routed { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x0600163D RID: 5693
		[DispId(38)]
		public virtual extern TablesOfAuthoritiesCategories TablesOfAuthoritiesCategories { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x0600163E RID: 5694
		[DispId(39)]
		public virtual extern Indexes Indexes { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x0600163F RID: 5695
		// (set) Token: 0x06001640 RID: 5696
		[DispId(40)]
		public virtual extern bool Saved { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06001641 RID: 5697
		[DispId(41)]
		public virtual extern Range Content { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06001642 RID: 5698
		[DispId(42)]
		public virtual extern Window ActiveWindow { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06001643 RID: 5699
		// (set) Token: 0x06001644 RID: 5700
		[DispId(43)]
		public virtual extern WdDocumentKind Kind { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06001645 RID: 5701
		[DispId(44)]
		public virtual extern bool ReadOnly { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06001646 RID: 5702
		[DispId(45)]
		public virtual extern Subdocuments Subdocuments { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06001647 RID: 5703
		[DispId(46)]
		public virtual extern bool IsMasterDocument { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06001648 RID: 5704
		// (set) Token: 0x06001649 RID: 5705
		[DispId(48)]
		public virtual extern float DefaultTabStop { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x0600164A RID: 5706
		// (set) Token: 0x0600164B RID: 5707
		[DispId(50)]
		public virtual extern bool EmbedTrueTypeFonts { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x0600164C RID: 5708
		// (set) Token: 0x0600164D RID: 5709
		[DispId(51)]
		public virtual extern bool SaveFormsData { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x0600164E RID: 5710
		// (set) Token: 0x0600164F RID: 5711
		[DispId(52)]
		public virtual extern bool ReadOnlyRecommended { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06001650 RID: 5712
		// (set) Token: 0x06001651 RID: 5713
		[DispId(53)]
		public virtual extern bool SaveSubsetFonts { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06001652 RID: 5714
		// (set) Token: 0x06001653 RID: 5715
		[DispId(55)]
		public virtual extern bool Compatibility { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06001654 RID: 5716
		[DispId(56)]
		public virtual extern StoryRanges StoryRanges { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06001655 RID: 5717
		[DispId(57)]
		public virtual extern CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06001656 RID: 5718
		[DispId(58)]
		public virtual extern bool IsSubdocument { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06001657 RID: 5719
		[DispId(59)]
		public virtual extern int SaveFormat { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06001658 RID: 5720
		[DispId(60)]
		public virtual extern WdProtectionType ProtectionType { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06001659 RID: 5721
		[DispId(61)]
		public virtual extern Hyperlinks Hyperlinks { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x0600165A RID: 5722
		[DispId(62)]
		public virtual extern Shapes Shapes { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x0600165B RID: 5723
		[DispId(63)]
		public virtual extern ListTemplates ListTemplates { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x0600165C RID: 5724
		[DispId(64)]
		public virtual extern Lists Lists { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x0600165D RID: 5725
		// (set) Token: 0x0600165E RID: 5726
		[DispId(66)]
		public virtual extern bool UpdateStylesOnOpen { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x0600165F RID: 5727
		// (set) Token: 0x06001660 RID: 5728
		[DispId(67)]
		public virtual extern object AttachedTemplate { [DispId(67)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(1024)] [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06001661 RID: 5729
		[DispId(68)]
		public virtual extern InlineShapes InlineShapes { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06001662 RID: 5730
		// (set) Token: 0x06001663 RID: 5731
		[DispId(69)]
		public virtual extern Shape Background { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06001664 RID: 5732
		// (set) Token: 0x06001665 RID: 5733
		[DispId(70)]
		public virtual extern bool GrammarChecked { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06001666 RID: 5734
		// (set) Token: 0x06001667 RID: 5735
		[DispId(71)]
		public virtual extern bool SpellingChecked { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06001668 RID: 5736
		// (set) Token: 0x06001669 RID: 5737
		[DispId(72)]
		public virtual extern bool ShowGrammaticalErrors { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x0600166A RID: 5738
		// (set) Token: 0x0600166B RID: 5739
		[DispId(73)]
		public virtual extern bool ShowSpellingErrors { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x0600166C RID: 5740
		[DispId(75)]
		public virtual extern Versions Versions { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x0600166D RID: 5741
		// (set) Token: 0x0600166E RID: 5742
		[DispId(76)]
		public virtual extern bool ShowSummary { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x0600166F RID: 5743
		// (set) Token: 0x06001670 RID: 5744
		[DispId(77)]
		public virtual extern WdSummaryMode SummaryViewMode { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06001671 RID: 5745
		// (set) Token: 0x06001672 RID: 5746
		[DispId(78)]
		public virtual extern int SummaryLength { [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06001673 RID: 5747
		// (set) Token: 0x06001674 RID: 5748
		[DispId(79)]
		public virtual extern bool PrintFractionalWidths { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06001675 RID: 5749
		// (set) Token: 0x06001676 RID: 5750
		[DispId(80)]
		public virtual extern bool PrintPostScriptOverText { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06001677 RID: 5751
		[DispId(82)]
		public virtual extern object Container { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06001678 RID: 5752
		// (set) Token: 0x06001679 RID: 5753
		[DispId(83)]
		public virtual extern bool PrintFormsData { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x0600167A RID: 5754
		[DispId(84)]
		public virtual extern ListParagraphs ListParagraphs { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B8C RID: 2956
		// (set) Token: 0x0600167B RID: 5755
		[DispId(85)]
		public virtual extern string Password { [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B8D RID: 2957
		// (set) Token: 0x0600167C RID: 5756
		[DispId(86)]
		public virtual extern string WritePassword { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600167D RID: 5757
		[DispId(87)]
		public virtual extern bool HasPassword { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x0600167E RID: 5758
		[DispId(88)]
		public virtual extern bool WriteReserved { [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x0600167F RID: 5759
		// (set) Token: 0x06001680 RID: 5760
		[DispId(90)]
		public virtual extern string ActiveWritingStyle { [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06001681 RID: 5761
		// (set) Token: 0x06001682 RID: 5762
		[DispId(92)]
		public virtual extern bool UserControl { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06001683 RID: 5763
		// (set) Token: 0x06001684 RID: 5764
		[DispId(93)]
		public virtual extern bool HasMailer { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06001685 RID: 5765
		[DispId(94)]
		public virtual extern Mailer Mailer { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06001686 RID: 5766
		[DispId(96)]
		public virtual extern ReadabilityStatistics ReadabilityStatistics { [DispId(96)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06001687 RID: 5767
		[DispId(97)]
		public virtual extern ProofreadingErrors GrammaticalErrors { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06001688 RID: 5768
		[DispId(98)]
		public virtual extern ProofreadingErrors SpellingErrors { [DispId(98)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06001689 RID: 5769
		[DispId(99)]
		public virtual extern VBProject VBProject { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x0600168A RID: 5770
		[DispId(100)]
		public virtual extern bool FormsDesign { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x0600168B RID: 5771
		// (set) Token: 0x0600168C RID: 5772
		[DispId(-2147418112)]
		public virtual extern string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x0600168D RID: 5773
		[DispId(262)]
		public virtual extern string CodeName { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x0600168E RID: 5774
		// (set) Token: 0x0600168F RID: 5775
		[DispId(300)]
		public virtual extern bool SnapToGrid { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06001690 RID: 5776
		// (set) Token: 0x06001691 RID: 5777
		[DispId(301)]
		public virtual extern bool SnapToShapes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06001692 RID: 5778
		// (set) Token: 0x06001693 RID: 5779
		[DispId(302)]
		public virtual extern float GridDistanceHorizontal { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06001694 RID: 5780
		// (set) Token: 0x06001695 RID: 5781
		[DispId(303)]
		public virtual extern float GridDistanceVertical { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06001696 RID: 5782
		// (set) Token: 0x06001697 RID: 5783
		[DispId(304)]
		public virtual extern float GridOriginHorizontal { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06001698 RID: 5784
		// (set) Token: 0x06001699 RID: 5785
		[DispId(305)]
		public virtual extern float GridOriginVertical { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x0600169A RID: 5786
		// (set) Token: 0x0600169B RID: 5787
		[DispId(306)]
		public virtual extern int GridSpaceBetweenHorizontalLines { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x0600169C RID: 5788
		// (set) Token: 0x0600169D RID: 5789
		[DispId(307)]
		public virtual extern int GridSpaceBetweenVerticalLines { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x0600169E RID: 5790
		// (set) Token: 0x0600169F RID: 5791
		[DispId(308)]
		public virtual extern bool GridOriginFromMargin { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x060016A0 RID: 5792
		// (set) Token: 0x060016A1 RID: 5793
		[DispId(309)]
		public virtual extern bool KerningByAlgorithm { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x060016A2 RID: 5794
		// (set) Token: 0x060016A3 RID: 5795
		[DispId(310)]
		public virtual extern WdJustificationMode JustificationMode { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x060016A4 RID: 5796
		// (set) Token: 0x060016A5 RID: 5797
		[DispId(311)]
		public virtual extern WdFarEastLineBreakLevel FarEastLineBreakLevel { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x060016A6 RID: 5798
		// (set) Token: 0x060016A7 RID: 5799
		[DispId(312)]
		public virtual extern string NoLineBreakBefore { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x060016A8 RID: 5800
		// (set) Token: 0x060016A9 RID: 5801
		[DispId(313)]
		public virtual extern string NoLineBreakAfter { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x060016AA RID: 5802
		// (set) Token: 0x060016AB RID: 5803
		[DispId(314)]
		public virtual extern bool TrackRevisions { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x060016AC RID: 5804
		// (set) Token: 0x060016AD RID: 5805
		[DispId(315)]
		public virtual extern bool PrintRevisions { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x060016AE RID: 5806
		// (set) Token: 0x060016AF RID: 5807
		[DispId(316)]
		public virtual extern bool ShowRevisions { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060016B0 RID: 5808
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x060016B1 RID: 5809
		[TypeLibFunc(64)]
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LockComments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EmbedTrueTypeFonts, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveNativePictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveFormsData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveAsAOCELetter);

		// Token: 0x060016B2 RID: 5810
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Repaginate();

		// Token: 0x060016B3 RID: 5811
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FitToPages();

		// Token: 0x060016B4 RID: 5812
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ManualHyphenation();

		// Token: 0x060016B5 RID: 5813
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select();

		// Token: 0x060016B6 RID: 5814
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DataForm();

		// Token: 0x060016B7 RID: 5815
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Route();

		// Token: 0x060016B8 RID: 5816
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Save();

		// Token: 0x060016B9 RID: 5817
		[TypeLibFunc(64)]
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x060016BA RID: 5818
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMail();

		// Token: 0x060016BB RID: 5819
		[DispId(2000)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Range([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object End);

		// Token: 0x060016BC RID: 5820
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunAutoMacro([In] WdAutoMacros Which);

		// Token: 0x060016BD RID: 5821
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x060016BE RID: 5822
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintPreview();

		// Token: 0x060016BF RID: 5823
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x060016C0 RID: 5824
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Undo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060016C1 RID: 5825
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Redo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060016C2 RID: 5826
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int ComputeStatistics([In] WdStatistic Statistic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeFootnotesAndEndnotes);

		// Token: 0x060016C3 RID: 5827
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MakeCompatibilityDefault();

		// Token: 0x060016C4 RID: 5828
		[TypeLibFunc(64)]
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect2002([In] WdProtectionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoReset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x060016C5 RID: 5829
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x060016C6 RID: 5830
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EditionOptions([In] WdEditionType Type, [In] WdEditionOption Option, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x060016C7 RID: 5831
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunLetterWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LetterContent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WizardMode);

		// Token: 0x060016C8 RID: 5832
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern LetterContent GetLetterContent();

		// Token: 0x060016C9 RID: 5833
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetLetterContent([MarshalAs(UnmanagedType.Struct)] [In] ref object LetterContent);

		// Token: 0x060016CA RID: 5834
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyStylesFromTemplate([MarshalAs(UnmanagedType.BStr)] [In] string Template);

		// Token: 0x060016CB RID: 5835
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStyles();

		// Token: 0x060016CC RID: 5836
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckGrammar();

		// Token: 0x060016CD RID: 5837
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060016CE RID: 5838
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FollowHyperlink([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderInfo);

		// Token: 0x060016CF RID: 5839
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddToFavorites();

		// Token: 0x060016D0 RID: 5840
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reload();

		// Token: 0x060016D1 RID: 5841
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range AutoSummarize([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Length, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Mode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpdateProperties);

		// Token: 0x060016D2 RID: 5842
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060016D3 RID: 5843
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060016D4 RID: 5844
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x060016D5 RID: 5845
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Post();

		// Token: 0x060016D6 RID: 5846
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ToggleFormsDesign();

		// Token: 0x060016D7 RID: 5847
		[TypeLibFunc(64)]
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Compare2000([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060016D8 RID: 5848
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateSummaryProperties();

		// Token: 0x060016D9 RID: 5849
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetCrossReferenceItems([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType);

		// Token: 0x060016DA RID: 5850
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AutoFormat();

		// Token: 0x060016DB RID: 5851
		[DispId(149)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ViewCode();

		// Token: 0x060016DC RID: 5852
		[DispId(150)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ViewPropertyBrowser();

		// Token: 0x060016DD RID: 5853
		[DispId(250)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ForwardMailer();

		// Token: 0x060016DE RID: 5854
		[DispId(251)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reply();

		// Token: 0x060016DF RID: 5855
		[DispId(252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplyAll();

		// Token: 0x060016E0 RID: 5856
		[DispId(253)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMailer([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Priority);

		// Token: 0x060016E1 RID: 5857
		[DispId(254)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UndoClear();

		// Token: 0x060016E2 RID: 5858
		[DispId(255)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PresentIt();

		// Token: 0x060016E3 RID: 5859
		[DispId(256)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFax([MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject);

		// Token: 0x060016E4 RID: 5860
		[DispId(257)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Merge2000([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060016E5 RID: 5861
		[DispId(258)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ClosePrintPreview();

		// Token: 0x060016E6 RID: 5862
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckConsistency();

		// Token: 0x060016E7 RID: 5863
		[DispId(260)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern LetterContent CreateLetterContent([MarshalAs(UnmanagedType.BStr)] [In] string DateFormat, [In] bool IncludeHeaderFooter, [MarshalAs(UnmanagedType.BStr)] [In] string PageDesign, [In] WdLetterStyle LetterStyle, [In] bool Letterhead, [In] WdLetterheadLocation LetterheadLocation, [In] float LetterheadSize, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientName, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientAddress, [MarshalAs(UnmanagedType.BStr)] [In] string Salutation, [In] WdSalutationType SalutationType, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientReference, [MarshalAs(UnmanagedType.BStr)] [In] string MailingInstructions, [MarshalAs(UnmanagedType.BStr)] [In] string AttentionLine, [MarshalAs(UnmanagedType.BStr)] [In] string Subject, [MarshalAs(UnmanagedType.BStr)] [In] string CCList, [MarshalAs(UnmanagedType.BStr)] [In] string ReturnAddress, [MarshalAs(UnmanagedType.BStr)] [In] string SenderName, [MarshalAs(UnmanagedType.BStr)] [In] string Closing, [MarshalAs(UnmanagedType.BStr)] [In] string SenderCompany, [MarshalAs(UnmanagedType.BStr)] [In] string SenderJobTitle, [MarshalAs(UnmanagedType.BStr)] [In] string SenderInitials, [In] int EnclosureNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InfoBlock, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressShortForm, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCity, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderReference);

		// Token: 0x060016E8 RID: 5864
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AcceptAllRevisions();

		// Token: 0x060016E9 RID: 5865
		[DispId(318)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RejectAllRevisions();

		// Token: 0x060016EA RID: 5866
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DetectLanguage();

		// Token: 0x060016EB RID: 5867
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyTheme([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060016EC RID: 5868
		[DispId(323)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveTheme();

		// Token: 0x060016ED RID: 5869
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void WebPagePreview();

		// Token: 0x060016EE RID: 5870
		[DispId(331)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReloadAs([In] MsoEncoding Encoding);

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x060016EF RID: 5871
		[DispId(540)]
		public virtual extern string ActiveTheme { [DispId(540)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x060016F0 RID: 5872
		[DispId(541)]
		public virtual extern string ActiveThemeDisplayName { [DispId(541)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x060016F1 RID: 5873
		[DispId(319)]
		public virtual extern Email Email { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x060016F2 RID: 5874
		[DispId(320)]
		public virtual extern Scripts Scripts { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x060016F3 RID: 5875
		// (set) Token: 0x060016F4 RID: 5876
		[DispId(321)]
		public virtual extern bool LanguageDetected { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x060016F5 RID: 5877
		// (set) Token: 0x060016F6 RID: 5878
		[DispId(326)]
		public virtual extern WdFarEastLineBreakLanguageID FarEastLineBreakLanguage { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x060016F7 RID: 5879
		[DispId(327)]
		public virtual extern Frameset Frameset { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x060016F8 RID: 5880
		// (set) Token: 0x060016F9 RID: 5881
		[DispId(328)]
		public virtual extern object ClickAndTypeParagraphStyle { [TypeLibFunc(1024)] [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(328)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x060016FA RID: 5882
		[DispId(329)]
		public virtual extern HTMLProject HTMLProject { [DispId(329)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x060016FB RID: 5883
		[DispId(330)]
		public virtual extern WebOptions WebOptions { [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x060016FC RID: 5884
		[DispId(332)]
		public virtual extern MsoEncoding OpenEncoding { [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x060016FD RID: 5885
		// (set) Token: 0x060016FE RID: 5886
		[DispId(333)]
		public virtual extern MsoEncoding SaveEncoding { [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x060016FF RID: 5887
		// (set) Token: 0x06001700 RID: 5888
		[DispId(334)]
		public virtual extern bool OptimizeForWord97 { [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06001701 RID: 5889
		[DispId(335)]
		public virtual extern bool VBASigned { [DispId(335)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001702 RID: 5890
		[DispId(444)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x06001703 RID: 5891
		[TypeLibFunc(64)]
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void sblt([MarshalAs(UnmanagedType.BStr)] [In] string s);

		// Token: 0x06001704 RID: 5892
		[DispId(447)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ConvertVietDoc([In] int CodePageOrigin);

		// Token: 0x06001705 RID: 5893
		[DispId(446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06001706 RID: 5894
		[DispId(336)]
		public virtual extern MsoEnvelope MailEnvelope { [DispId(336)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06001707 RID: 5895
		// (set) Token: 0x06001708 RID: 5896
		[DispId(337)]
		public virtual extern bool DisableFeatures { [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06001709 RID: 5897
		// (set) Token: 0x0600170A RID: 5898
		[DispId(338)]
		public virtual extern bool DoNotEmbedSystemFonts { [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600170B RID: 5899
		[DispId(339)]
		public virtual extern SignatureSet Signatures { [DispId(339)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600170C RID: 5900
		// (set) Token: 0x0600170D RID: 5901
		[DispId(340)]
		public virtual extern string DefaultTargetFrame { [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600170E RID: 5902
		[DispId(342)]
		public virtual extern HTMLDivisions HTMLDivisions { [DispId(342)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x0600170F RID: 5903
		// (set) Token: 0x06001710 RID: 5904
		[DispId(343)]
		public virtual extern WdDisableFeaturesIntroducedAfter DisableFeaturesIntroducedAfter { [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06001711 RID: 5905
		// (set) Token: 0x06001712 RID: 5906
		[DispId(344)]
		public virtual extern bool RemovePersonalInformation { [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06001713 RID: 5907
		[DispId(346)]
		public virtual extern SmartTags SmartTags { [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001714 RID: 5908
		[TypeLibFunc(64)]
		[DispId(345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Compare2002([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AuthorName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTarget, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DetectFormatChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreAllComparisonWarnings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles);

		// Token: 0x06001715 RID: 5909
		[DispId(349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckIn([In] bool SaveChanges = true, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Comments, [In] bool MakePublic = false);

		// Token: 0x06001716 RID: 5910
		[DispId(351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CanCheckin();

		// Token: 0x06001717 RID: 5911
		[DispId(362)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Merge([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MergeTarget, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DetectFormatChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFormattingFrom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles);

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06001718 RID: 5912
		// (set) Token: 0x06001719 RID: 5913
		[DispId(347)]
		public virtual extern bool EmbedSmartTags { [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x0600171A RID: 5914
		// (set) Token: 0x0600171B RID: 5915
		[DispId(348)]
		public virtual extern bool SmartTagsAsXMLProps { [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x0600171C RID: 5916
		// (set) Token: 0x0600171D RID: 5917
		[DispId(357)]
		public virtual extern MsoEncoding TextEncoding { [DispId(357)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(357)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x0600171E RID: 5918
		// (set) Token: 0x0600171F RID: 5919
		[DispId(358)]
		public virtual extern WdLineEndingType TextLineEnding { [DispId(358)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(358)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001720 RID: 5920
		[DispId(353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendForReview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMessage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeAttachment);

		// Token: 0x06001721 RID: 5921
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplyWithChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMessage);

		// Token: 0x06001722 RID: 5922
		[DispId(356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EndReview();

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06001723 RID: 5923
		[DispId(360)]
		public virtual extern StyleSheets StyleSheets { [DispId(360)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06001724 RID: 5924
		[DispId(365)]
		public virtual extern object DefaultTableStyle { [DispId(365)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06001725 RID: 5925
		[DispId(367)]
		public virtual extern string PasswordEncryptionProvider { [DispId(367)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06001726 RID: 5926
		[DispId(368)]
		public virtual extern string PasswordEncryptionAlgorithm { [DispId(368)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06001727 RID: 5927
		[DispId(369)]
		public virtual extern int PasswordEncryptionKeyLength { [DispId(369)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06001728 RID: 5928
		[DispId(370)]
		public virtual extern bool PasswordEncryptionFileProperties { [DispId(370)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001729 RID: 5929
		[DispId(361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetPasswordEncryptionOptions([MarshalAs(UnmanagedType.BStr)] [In] string PasswordEncryptionProvider, [MarshalAs(UnmanagedType.BStr)] [In] string PasswordEncryptionAlgorithm, [In] int PasswordEncryptionKeyLength, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordEncryptionFileProperties);

		// Token: 0x0600172A RID: 5930
		[DispId(363)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecheckSmartTags();

		// Token: 0x0600172B RID: 5931
		[DispId(364)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveSmartTags();

		// Token: 0x0600172C RID: 5932
		[DispId(366)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetDefaultTableStyle([MarshalAs(UnmanagedType.Struct)] [In] ref object Style, [In] bool SetInTemplate);

		// Token: 0x0600172D RID: 5933
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteAllComments();

		// Token: 0x0600172E RID: 5934
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AcceptAllRevisionsShown();

		// Token: 0x0600172F RID: 5935
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RejectAllRevisionsShown();

		// Token: 0x06001730 RID: 5936
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteAllCommentsShown();

		// Token: 0x06001731 RID: 5937
		[DispId(375)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetFormFields();

		// Token: 0x06001732 RID: 5938
		[DispId(376)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LockComments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EmbedTrueTypeFonts, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveNativePictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveFormsData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveAsAOCELetter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertLineBreaks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AllowSubstitutions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LineEnding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddBiDiMarks);

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06001733 RID: 5939
		// (set) Token: 0x06001734 RID: 5940
		[DispId(377)]
		public virtual extern bool EmbedLinguisticData { [DispId(377)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(377)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06001735 RID: 5941
		// (set) Token: 0x06001736 RID: 5942
		[DispId(448)]
		public virtual extern bool FormattingShowFont { [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06001737 RID: 5943
		// (set) Token: 0x06001738 RID: 5944
		[DispId(449)]
		public virtual extern bool FormattingShowClear { [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06001739 RID: 5945
		// (set) Token: 0x0600173A RID: 5946
		[DispId(450)]
		public virtual extern bool FormattingShowParagraph { [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x0600173B RID: 5947
		// (set) Token: 0x0600173C RID: 5948
		[DispId(451)]
		public virtual extern bool FormattingShowNumbering { [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x0600173D RID: 5949
		// (set) Token: 0x0600173E RID: 5950
		[DispId(452)]
		public virtual extern WdShowFilter FormattingShowFilter { [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600173F RID: 5951
		[DispId(378)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckNewSmartTags();

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06001740 RID: 5952
		[DispId(453)]
		public virtual extern Permission Permission { [DispId(453)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06001741 RID: 5953
		[DispId(460)]
		public virtual extern XMLNodes XMLNodes { [DispId(460)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06001742 RID: 5954
		[DispId(461)]
		public virtual extern XMLSchemaReferences XMLSchemaReferences { [DispId(461)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06001743 RID: 5955
		[DispId(462)]
		public virtual extern SmartDocument SmartDocument { [DispId(462)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06001744 RID: 5956
		[DispId(463)]
		public virtual extern SharedWorkspace SharedWorkspace { [DispId(463)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06001745 RID: 5957
		[DispId(466)]
		public virtual extern Sync Sync { [DispId(466)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06001746 RID: 5958
		// (set) Token: 0x06001747 RID: 5959
		[DispId(471)]
		public virtual extern bool EnforceStyle { [DispId(471)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(471)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06001748 RID: 5960
		// (set) Token: 0x06001749 RID: 5961
		[DispId(472)]
		public virtual extern bool AutoFormatOverride { [DispId(472)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(472)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x0600174A RID: 5962
		// (set) Token: 0x0600174B RID: 5963
		[DispId(473)]
		public virtual extern bool XMLSaveDataOnly { [DispId(473)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(473)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x0600174C RID: 5964
		// (set) Token: 0x0600174D RID: 5965
		[DispId(477)]
		public virtual extern bool XMLHideNamespaces { [DispId(477)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(477)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x0600174E RID: 5966
		// (set) Token: 0x0600174F RID: 5967
		[DispId(478)]
		public virtual extern bool XMLShowAdvancedErrors { [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06001750 RID: 5968
		// (set) Token: 0x06001751 RID: 5969
		[DispId(474)]
		public virtual extern bool XMLUseXSLTWhenSaving { [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06001752 RID: 5970
		// (set) Token: 0x06001753 RID: 5971
		[DispId(475)]
		public virtual extern string XMLSaveThroughXSLT { [DispId(475)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(475)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06001754 RID: 5972
		[DispId(476)]
		public virtual extern DocumentLibraryVersions DocumentLibraryVersions { [DispId(476)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06001755 RID: 5973
		// (set) Token: 0x06001756 RID: 5974
		[DispId(481)]
		public virtual extern bool ReadingModeLayoutFrozen { [DispId(481)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(481)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06001757 RID: 5975
		// (set) Token: 0x06001758 RID: 5976
		[DispId(484)]
		public virtual extern bool RemoveDateAndTime { [DispId(484)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(484)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001759 RID: 5977
		[DispId(464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFaxOverInternet([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMessage);

		// Token: 0x0600175A RID: 5978
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TransformDocument([MarshalAs(UnmanagedType.BStr)] [In] string Path, [In] bool DataOnly = true);

		// Token: 0x0600175B RID: 5979
		[DispId(467)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect([In] WdProtectionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoReset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseIRM, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EnforceStyleLock);

		// Token: 0x0600175C RID: 5980
		[DispId(468)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SelectAllEditableRanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x0600175D RID: 5981
		[DispId(469)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteAllEditableRanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x0600175E RID: 5982
		[DispId(479)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteAllInkAnnotations();

		// Token: 0x0600175F RID: 5983
		[TypeLibFunc(64)]
		[DispId(482)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddDocumentWorkspaceHeader([In] bool RichFormat, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string ID);

		// Token: 0x06001760 RID: 5984
		[TypeLibFunc(64)]
		[DispId(483)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveDocumentWorkspaceHeader([MarshalAs(UnmanagedType.BStr)] [In] string ID);

		// Token: 0x06001761 RID: 5985
		[DispId(485)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Compare([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AuthorName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTarget, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DetectFormatChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreAllComparisonWarnings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RemovePersonalInformation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RemoveDateAndTime);

		// Token: 0x06001762 RID: 5986
		[DispId(487)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveLockedStyles();

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06001763 RID: 5987
		[DispId(486)]
		public virtual extern XMLChildNodeSuggestions ChildNodeSuggestions { [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001764 RID: 5988
		[DispId(488)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern XMLNode SelectSingleNode([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x06001765 RID: 5989
		[DispId(489)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern XMLNodes SelectNodes([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06001766 RID: 5990
		[DispId(490)]
		public virtual extern XMLNodes XMLSchemaViolations { [DispId(490)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06001767 RID: 5991
		// (set) Token: 0x06001768 RID: 5992
		[DispId(491)]
		public virtual extern int ReadingLayoutSizeX { [DispId(491)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(491)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06001769 RID: 5993
		// (set) Token: 0x0600176A RID: 5994
		[DispId(492)]
		public virtual extern int ReadingLayoutSizeY { [DispId(492)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(492)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x0600176B RID: 5995
		// (remove) Token: 0x0600176C RID: 5996
		public virtual extern event DocumentEvents2_NewEventHandler New;

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x0600176D RID: 5997
		// (remove) Token: 0x0600176E RID: 5998
		public virtual extern event DocumentEvents2_OpenEventHandler Open;

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x0600176F RID: 5999
		// (remove) Token: 0x06001770 RID: 6000
		public virtual extern event DocumentEvents2_CloseEventHandler DocumentEvents2_Event_Close;

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x06001771 RID: 6001
		// (remove) Token: 0x06001772 RID: 6002
		public virtual extern event DocumentEvents2_SyncEventHandler DocumentEvents2_Event_Sync;

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x06001773 RID: 6003
		// (remove) Token: 0x06001774 RID: 6004
		public virtual extern event DocumentEvents2_XMLAfterInsertEventHandler XMLAfterInsert;

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x06001775 RID: 6005
		// (remove) Token: 0x06001776 RID: 6006
		public virtual extern event DocumentEvents2_XMLBeforeDeleteEventHandler XMLBeforeDelete;

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x06001777 RID: 6007
		// (remove) Token: 0x06001778 RID: 6008
		public virtual extern event DocumentEvents_NewEventHandler DocumentEvents_Event_New;

		// Token: 0x1400008A RID: 138
		// (add) Token: 0x06001779 RID: 6009
		// (remove) Token: 0x0600177A RID: 6010
		public virtual extern event DocumentEvents_OpenEventHandler DocumentEvents_Event_Open;

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x0600177B RID: 6011
		// (remove) Token: 0x0600177C RID: 6012
		public virtual extern event DocumentEvents_CloseEventHandler DocumentEvents_Event_Close;
	}
}
