using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000548 RID: 1352
	public enum ShapeTypes
	{
		// Token: 0x04001612 RID: 5650
		None,
		// Token: 0x04001613 RID: 5651
		Line,
		// Token: 0x04001614 RID: 5652
		LineInv,
		// Token: 0x04001615 RID: 5653
		Triangle,
		// Token: 0x04001616 RID: 5654
		RightTriangle,
		// Token: 0x04001617 RID: 5655
		Rectangle,
		// Token: 0x04001618 RID: 5656
		Diamond,
		// Token: 0x04001619 RID: 5657
		Parallelogram,
		// Token: 0x0400161A RID: 5658
		Trapezoid,
		// Token: 0x0400161B RID: 5659
		NonIsoscelesTrapezoid,
		// Token: 0x0400161C RID: 5660
		Pentagon,
		// Token: 0x0400161D RID: 5661
		Hexagon,
		// Token: 0x0400161E RID: 5662
		Heptagon,
		// Token: 0x0400161F RID: 5663
		Octagon,
		// Token: 0x04001620 RID: 5664
		Decagon,
		// Token: 0x04001621 RID: 5665
		Dodecagon,
		// Token: 0x04001622 RID: 5666
		Star4,
		// Token: 0x04001623 RID: 5667
		Star5,
		// Token: 0x04001624 RID: 5668
		Star6,
		// Token: 0x04001625 RID: 5669
		Star7,
		// Token: 0x04001626 RID: 5670
		Star8,
		// Token: 0x04001627 RID: 5671
		Star10,
		// Token: 0x04001628 RID: 5672
		Star12,
		// Token: 0x04001629 RID: 5673
		Star16,
		// Token: 0x0400162A RID: 5674
		Star24,
		// Token: 0x0400162B RID: 5675
		Star32,
		// Token: 0x0400162C RID: 5676
		RoundedRectangle,
		// Token: 0x0400162D RID: 5677
		Rounded1Rectangle,
		// Token: 0x0400162E RID: 5678
		Rounded2SameRectangle,
		// Token: 0x0400162F RID: 5679
		Rounded2DiagonalRectangle,
		// Token: 0x04001630 RID: 5680
		SnipRoundedRectangle,
		// Token: 0x04001631 RID: 5681
		Snip1Rectangle,
		// Token: 0x04001632 RID: 5682
		Snip2SameRectangle,
		// Token: 0x04001633 RID: 5683
		Snip2DiagonalRectangle,
		// Token: 0x04001634 RID: 5684
		Plaque,
		// Token: 0x04001635 RID: 5685
		Ellipse,
		// Token: 0x04001636 RID: 5686
		Teardrop,
		// Token: 0x04001637 RID: 5687
		HomePlate,
		// Token: 0x04001638 RID: 5688
		Chevron,
		// Token: 0x04001639 RID: 5689
		PieWedge,
		// Token: 0x0400163A RID: 5690
		Pie,
		// Token: 0x0400163B RID: 5691
		BlockArc,
		// Token: 0x0400163C RID: 5692
		Donut,
		// Token: 0x0400163D RID: 5693
		NoSmoking,
		// Token: 0x0400163E RID: 5694
		RightArrow,
		// Token: 0x0400163F RID: 5695
		LeftArrow,
		// Token: 0x04001640 RID: 5696
		UpArrow,
		// Token: 0x04001641 RID: 5697
		DownArrow,
		// Token: 0x04001642 RID: 5698
		StripedRightArrow,
		// Token: 0x04001643 RID: 5699
		NotchedRightArrow,
		// Token: 0x04001644 RID: 5700
		BentUpArrow,
		// Token: 0x04001645 RID: 5701
		LeftRightArrow,
		// Token: 0x04001646 RID: 5702
		UpDownArrow,
		// Token: 0x04001647 RID: 5703
		LeftUpArrow,
		// Token: 0x04001648 RID: 5704
		LeftRightUpArrow,
		// Token: 0x04001649 RID: 5705
		QuadArrow,
		// Token: 0x0400164A RID: 5706
		LeftArrowCallout,
		// Token: 0x0400164B RID: 5707
		RightArrowCallout,
		// Token: 0x0400164C RID: 5708
		UpArrowCallout,
		// Token: 0x0400164D RID: 5709
		DownArrowCallout,
		// Token: 0x0400164E RID: 5710
		LeftRightArrowCallout,
		// Token: 0x0400164F RID: 5711
		UpDownArrowCallout,
		// Token: 0x04001650 RID: 5712
		QuadArrowCallout,
		// Token: 0x04001651 RID: 5713
		BentArrow,
		// Token: 0x04001652 RID: 5714
		UTurnArrow,
		// Token: 0x04001653 RID: 5715
		CircularArrow,
		// Token: 0x04001654 RID: 5716
		LeftCircularArrow,
		// Token: 0x04001655 RID: 5717
		LeftRightCircularArrow,
		// Token: 0x04001656 RID: 5718
		CurvedRightArrow,
		// Token: 0x04001657 RID: 5719
		CurvedLeftArrow,
		// Token: 0x04001658 RID: 5720
		CurvedUpArrow,
		// Token: 0x04001659 RID: 5721
		CurvedDownArrow,
		// Token: 0x0400165A RID: 5722
		SwooshArrow,
		// Token: 0x0400165B RID: 5723
		Cube,
		// Token: 0x0400165C RID: 5724
		Can,
		// Token: 0x0400165D RID: 5725
		LightningBolt,
		// Token: 0x0400165E RID: 5726
		Heart,
		// Token: 0x0400165F RID: 5727
		Sun,
		// Token: 0x04001660 RID: 5728
		Moon,
		// Token: 0x04001661 RID: 5729
		SmileyFace,
		// Token: 0x04001662 RID: 5730
		IrregularSeal1,
		// Token: 0x04001663 RID: 5731
		IrregularSeal2,
		// Token: 0x04001664 RID: 5732
		FoldedCorner,
		// Token: 0x04001665 RID: 5733
		Bevel,
		// Token: 0x04001666 RID: 5734
		Frame,
		// Token: 0x04001667 RID: 5735
		HalfFrame,
		// Token: 0x04001668 RID: 5736
		Corner,
		// Token: 0x04001669 RID: 5737
		DiagonalStripe,
		// Token: 0x0400166A RID: 5738
		Chord,
		// Token: 0x0400166B RID: 5739
		Arc,
		// Token: 0x0400166C RID: 5740
		LeftBracket,
		// Token: 0x0400166D RID: 5741
		RightBracket,
		// Token: 0x0400166E RID: 5742
		LeftBrace,
		// Token: 0x0400166F RID: 5743
		RightBrace,
		// Token: 0x04001670 RID: 5744
		BracketPair,
		// Token: 0x04001671 RID: 5745
		BracePair,
		// Token: 0x04001672 RID: 5746
		StraightConnector1,
		// Token: 0x04001673 RID: 5747
		BentConnector2,
		// Token: 0x04001674 RID: 5748
		BentConnector3,
		// Token: 0x04001675 RID: 5749
		BentConnector4,
		// Token: 0x04001676 RID: 5750
		BentConnector5,
		// Token: 0x04001677 RID: 5751
		CurvedConnector2,
		// Token: 0x04001678 RID: 5752
		CurvedConnector3,
		// Token: 0x04001679 RID: 5753
		CurvedConnector4,
		// Token: 0x0400167A RID: 5754
		CurvedConnector5,
		// Token: 0x0400167B RID: 5755
		Callout1,
		// Token: 0x0400167C RID: 5756
		Callout2,
		// Token: 0x0400167D RID: 5757
		Callout3,
		// Token: 0x0400167E RID: 5758
		AccentCallout1,
		// Token: 0x0400167F RID: 5759
		AccentCallout2,
		// Token: 0x04001680 RID: 5760
		AccentCallout3,
		// Token: 0x04001681 RID: 5761
		BorderCallout1,
		// Token: 0x04001682 RID: 5762
		BorderCallout2,
		// Token: 0x04001683 RID: 5763
		BorderCallout3,
		// Token: 0x04001684 RID: 5764
		AccentBorderCallout1,
		// Token: 0x04001685 RID: 5765
		AccentBorderCallout2,
		// Token: 0x04001686 RID: 5766
		AccentBorderCallout3,
		// Token: 0x04001687 RID: 5767
		WedgeRectangleCallout,
		// Token: 0x04001688 RID: 5768
		WedgeRoundRectangleCallout,
		// Token: 0x04001689 RID: 5769
		WedgeEllipseCallout,
		// Token: 0x0400168A RID: 5770
		CloudCallout,
		// Token: 0x0400168B RID: 5771
		Cloud,
		// Token: 0x0400168C RID: 5772
		Ribbon,
		// Token: 0x0400168D RID: 5773
		Ribbon2,
		// Token: 0x0400168E RID: 5774
		EllipseRibbon,
		// Token: 0x0400168F RID: 5775
		EllipseRibbon2,
		// Token: 0x04001690 RID: 5776
		LeftRightRibbon,
		// Token: 0x04001691 RID: 5777
		VerticalScroll,
		// Token: 0x04001692 RID: 5778
		HorizontalScroll,
		// Token: 0x04001693 RID: 5779
		Wave,
		// Token: 0x04001694 RID: 5780
		DoubleWave,
		// Token: 0x04001695 RID: 5781
		Plus,
		// Token: 0x04001696 RID: 5782
		FlowChartProcess,
		// Token: 0x04001697 RID: 5783
		FlowChartDecision,
		// Token: 0x04001698 RID: 5784
		FlowChartInputOutput,
		// Token: 0x04001699 RID: 5785
		FlowChartPredefinedProcess,
		// Token: 0x0400169A RID: 5786
		FlowChartInternalStorage,
		// Token: 0x0400169B RID: 5787
		FlowChartDocument,
		// Token: 0x0400169C RID: 5788
		FlowChartMultiDocument,
		// Token: 0x0400169D RID: 5789
		FlowChartTerminator,
		// Token: 0x0400169E RID: 5790
		FlowChartPreparation,
		// Token: 0x0400169F RID: 5791
		FlowChartManualInput,
		// Token: 0x040016A0 RID: 5792
		FlowChartManualOperation,
		// Token: 0x040016A1 RID: 5793
		FlowChartConnector,
		// Token: 0x040016A2 RID: 5794
		FlowChartPunchedCard,
		// Token: 0x040016A3 RID: 5795
		FlowChartPunchedTape,
		// Token: 0x040016A4 RID: 5796
		FlowChartSummingJunction,
		// Token: 0x040016A5 RID: 5797
		FlowChartOr,
		// Token: 0x040016A6 RID: 5798
		FlowChartCollate,
		// Token: 0x040016A7 RID: 5799
		FlowChartSort,
		// Token: 0x040016A8 RID: 5800
		FlowChartExtract,
		// Token: 0x040016A9 RID: 5801
		FlowChartMerge,
		// Token: 0x040016AA RID: 5802
		FlowChartOfflineStorage,
		// Token: 0x040016AB RID: 5803
		FlowChartOnlineStorage,
		// Token: 0x040016AC RID: 5804
		FlowChartMagneticTape,
		// Token: 0x040016AD RID: 5805
		FlowChartMagneticDisk,
		// Token: 0x040016AE RID: 5806
		FlowChartMagneticDrum,
		// Token: 0x040016AF RID: 5807
		FlowChartDisplay,
		// Token: 0x040016B0 RID: 5808
		FlowChartDelay,
		// Token: 0x040016B1 RID: 5809
		FlowChartAlternateProcess,
		// Token: 0x040016B2 RID: 5810
		FlowChartOffpageConnector,
		// Token: 0x040016B3 RID: 5811
		ActionButtonBlank,
		// Token: 0x040016B4 RID: 5812
		ActionButtonHome,
		// Token: 0x040016B5 RID: 5813
		ActionButtonHelp,
		// Token: 0x040016B6 RID: 5814
		ActionButtonInformation,
		// Token: 0x040016B7 RID: 5815
		ActionButtonForwardNext,
		// Token: 0x040016B8 RID: 5816
		ActionButtonBackPrevious,
		// Token: 0x040016B9 RID: 5817
		ActionButtonEnd,
		// Token: 0x040016BA RID: 5818
		ActionButtonBeginning,
		// Token: 0x040016BB RID: 5819
		ActionButtonReturn,
		// Token: 0x040016BC RID: 5820
		ActionButtonDocument,
		// Token: 0x040016BD RID: 5821
		ActionButtonSound,
		// Token: 0x040016BE RID: 5822
		ActionButtonMovie,
		// Token: 0x040016BF RID: 5823
		Gear6,
		// Token: 0x040016C0 RID: 5824
		Gear9,
		// Token: 0x040016C1 RID: 5825
		Funnel,
		// Token: 0x040016C2 RID: 5826
		MathPlus,
		// Token: 0x040016C3 RID: 5827
		MathMinus,
		// Token: 0x040016C4 RID: 5828
		MathMultiply,
		// Token: 0x040016C5 RID: 5829
		MathDivide,
		// Token: 0x040016C6 RID: 5830
		MathEqual,
		// Token: 0x040016C7 RID: 5831
		MathNotEqual,
		// Token: 0x040016C8 RID: 5832
		CornerTabs,
		// Token: 0x040016C9 RID: 5833
		SquareTabs,
		// Token: 0x040016CA RID: 5834
		PlaqueTabs,
		// Token: 0x040016CB RID: 5835
		ChartX,
		// Token: 0x040016CC RID: 5836
		ChartStar,
		// Token: 0x040016CD RID: 5837
		ChartPlus
	}
}
