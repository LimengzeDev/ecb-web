using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003B5 RID: 949
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Border
	{
		// Token: 0x040016B2 RID: 5810
		nil,
		// Token: 0x040016B3 RID: 5811
		none,
		// Token: 0x040016B4 RID: 5812
		single,
		// Token: 0x040016B5 RID: 5813
		thick,
		// Token: 0x040016B6 RID: 5814
		@double,
		// Token: 0x040016B7 RID: 5815
		dotted,
		// Token: 0x040016B8 RID: 5816
		dashed,
		// Token: 0x040016B9 RID: 5817
		dotDash,
		// Token: 0x040016BA RID: 5818
		dotDotDash,
		// Token: 0x040016BB RID: 5819
		triple,
		// Token: 0x040016BC RID: 5820
		thinThickSmallGap,
		// Token: 0x040016BD RID: 5821
		thickThinSmallGap,
		// Token: 0x040016BE RID: 5822
		thinThickThinSmallGap,
		// Token: 0x040016BF RID: 5823
		thinThickMediumGap,
		// Token: 0x040016C0 RID: 5824
		thickThinMediumGap,
		// Token: 0x040016C1 RID: 5825
		thinThickThinMediumGap,
		// Token: 0x040016C2 RID: 5826
		thinThickLargeGap,
		// Token: 0x040016C3 RID: 5827
		thickThinLargeGap,
		// Token: 0x040016C4 RID: 5828
		thinThickThinLargeGap,
		// Token: 0x040016C5 RID: 5829
		wave,
		// Token: 0x040016C6 RID: 5830
		doubleWave,
		// Token: 0x040016C7 RID: 5831
		dashSmallGap,
		// Token: 0x040016C8 RID: 5832
		dashDotStroked,
		// Token: 0x040016C9 RID: 5833
		threeDEmboss,
		// Token: 0x040016CA RID: 5834
		threeDEngrave,
		// Token: 0x040016CB RID: 5835
		outset,
		// Token: 0x040016CC RID: 5836
		inset,
		// Token: 0x040016CD RID: 5837
		apples,
		// Token: 0x040016CE RID: 5838
		archedScallops,
		// Token: 0x040016CF RID: 5839
		babyPacifier,
		// Token: 0x040016D0 RID: 5840
		babyRattle,
		// Token: 0x040016D1 RID: 5841
		balloons3Colors,
		// Token: 0x040016D2 RID: 5842
		balloonsHotAir,
		// Token: 0x040016D3 RID: 5843
		basicBlackDashes,
		// Token: 0x040016D4 RID: 5844
		basicBlackDots,
		// Token: 0x040016D5 RID: 5845
		basicBlackSquares,
		// Token: 0x040016D6 RID: 5846
		basicThinLines,
		// Token: 0x040016D7 RID: 5847
		basicWhiteDashes,
		// Token: 0x040016D8 RID: 5848
		basicWhiteDots,
		// Token: 0x040016D9 RID: 5849
		basicWhiteSquares,
		// Token: 0x040016DA RID: 5850
		basicWideInline,
		// Token: 0x040016DB RID: 5851
		basicWideMidline,
		// Token: 0x040016DC RID: 5852
		basicWideOutline,
		// Token: 0x040016DD RID: 5853
		bats,
		// Token: 0x040016DE RID: 5854
		birds,
		// Token: 0x040016DF RID: 5855
		birdsFlight,
		// Token: 0x040016E0 RID: 5856
		cabins,
		// Token: 0x040016E1 RID: 5857
		cakeSlice,
		// Token: 0x040016E2 RID: 5858
		candyCorn,
		// Token: 0x040016E3 RID: 5859
		celticKnotwork,
		// Token: 0x040016E4 RID: 5860
		certificateBanner,
		// Token: 0x040016E5 RID: 5861
		chainLink,
		// Token: 0x040016E6 RID: 5862
		champagneBottle,
		// Token: 0x040016E7 RID: 5863
		checkedBarBlack,
		// Token: 0x040016E8 RID: 5864
		checkedBarColor,
		// Token: 0x040016E9 RID: 5865
		checkered,
		// Token: 0x040016EA RID: 5866
		christmasTree,
		// Token: 0x040016EB RID: 5867
		circlesLines,
		// Token: 0x040016EC RID: 5868
		circlesRectangles,
		// Token: 0x040016ED RID: 5869
		classicalWave,
		// Token: 0x040016EE RID: 5870
		clocks,
		// Token: 0x040016EF RID: 5871
		compass,
		// Token: 0x040016F0 RID: 5872
		confetti,
		// Token: 0x040016F1 RID: 5873
		confettiGrays,
		// Token: 0x040016F2 RID: 5874
		confettiOutline,
		// Token: 0x040016F3 RID: 5875
		confettiStreamers,
		// Token: 0x040016F4 RID: 5876
		confettiWhite,
		// Token: 0x040016F5 RID: 5877
		cornerTriangles,
		// Token: 0x040016F6 RID: 5878
		couponCutoutDashes,
		// Token: 0x040016F7 RID: 5879
		couponCutoutDots,
		// Token: 0x040016F8 RID: 5880
		crazyMaze,
		// Token: 0x040016F9 RID: 5881
		creaturesButterfly,
		// Token: 0x040016FA RID: 5882
		creaturesFish,
		// Token: 0x040016FB RID: 5883
		creaturesInsects,
		// Token: 0x040016FC RID: 5884
		creaturesLadyBug,
		// Token: 0x040016FD RID: 5885
		crossStitch,
		// Token: 0x040016FE RID: 5886
		cup,
		// Token: 0x040016FF RID: 5887
		decoArch,
		// Token: 0x04001700 RID: 5888
		decoArchColor,
		// Token: 0x04001701 RID: 5889
		decoBlocks,
		// Token: 0x04001702 RID: 5890
		diamondsGray,
		// Token: 0x04001703 RID: 5891
		doubleD,
		// Token: 0x04001704 RID: 5892
		doubleDiamonds,
		// Token: 0x04001705 RID: 5893
		earth1,
		// Token: 0x04001706 RID: 5894
		earth2,
		// Token: 0x04001707 RID: 5895
		eclipsingSquares1,
		// Token: 0x04001708 RID: 5896
		eclipsingSquares2,
		// Token: 0x04001709 RID: 5897
		eggsBlack,
		// Token: 0x0400170A RID: 5898
		fans,
		// Token: 0x0400170B RID: 5899
		film,
		// Token: 0x0400170C RID: 5900
		firecrackers,
		// Token: 0x0400170D RID: 5901
		flowersBlockPrint,
		// Token: 0x0400170E RID: 5902
		flowersDaisies,
		// Token: 0x0400170F RID: 5903
		flowersModern1,
		// Token: 0x04001710 RID: 5904
		flowersModern2,
		// Token: 0x04001711 RID: 5905
		flowersPansy,
		// Token: 0x04001712 RID: 5906
		flowersRedRose,
		// Token: 0x04001713 RID: 5907
		flowersRoses,
		// Token: 0x04001714 RID: 5908
		flowersTeacup,
		// Token: 0x04001715 RID: 5909
		flowersTiny,
		// Token: 0x04001716 RID: 5910
		gems,
		// Token: 0x04001717 RID: 5911
		gingerbreadMan,
		// Token: 0x04001718 RID: 5912
		gradient,
		// Token: 0x04001719 RID: 5913
		handmade1,
		// Token: 0x0400171A RID: 5914
		handmade2,
		// Token: 0x0400171B RID: 5915
		heartBalloon,
		// Token: 0x0400171C RID: 5916
		heartGray,
		// Token: 0x0400171D RID: 5917
		hearts,
		// Token: 0x0400171E RID: 5918
		heebieJeebies,
		// Token: 0x0400171F RID: 5919
		holly,
		// Token: 0x04001720 RID: 5920
		houseFunky,
		// Token: 0x04001721 RID: 5921
		hypnotic,
		// Token: 0x04001722 RID: 5922
		iceCreamCones,
		// Token: 0x04001723 RID: 5923
		lightBulb,
		// Token: 0x04001724 RID: 5924
		lightning1,
		// Token: 0x04001725 RID: 5925
		lightning2,
		// Token: 0x04001726 RID: 5926
		mapPins,
		// Token: 0x04001727 RID: 5927
		mapleLeaf,
		// Token: 0x04001728 RID: 5928
		mapleMuffins,
		// Token: 0x04001729 RID: 5929
		marquee,
		// Token: 0x0400172A RID: 5930
		marqueeToothed,
		// Token: 0x0400172B RID: 5931
		moons,
		// Token: 0x0400172C RID: 5932
		mosaic,
		// Token: 0x0400172D RID: 5933
		musicNotes,
		// Token: 0x0400172E RID: 5934
		northwest,
		// Token: 0x0400172F RID: 5935
		ovals,
		// Token: 0x04001730 RID: 5936
		packages,
		// Token: 0x04001731 RID: 5937
		palmsBlack,
		// Token: 0x04001732 RID: 5938
		palmsColor,
		// Token: 0x04001733 RID: 5939
		paperClips,
		// Token: 0x04001734 RID: 5940
		papyrus,
		// Token: 0x04001735 RID: 5941
		partyFavor,
		// Token: 0x04001736 RID: 5942
		partyGlass,
		// Token: 0x04001737 RID: 5943
		pencils,
		// Token: 0x04001738 RID: 5944
		people,
		// Token: 0x04001739 RID: 5945
		peopleWaving,
		// Token: 0x0400173A RID: 5946
		peopleHats,
		// Token: 0x0400173B RID: 5947
		poinsettias,
		// Token: 0x0400173C RID: 5948
		postageStamp,
		// Token: 0x0400173D RID: 5949
		pumpkin1,
		// Token: 0x0400173E RID: 5950
		pushPinNote2,
		// Token: 0x0400173F RID: 5951
		pushPinNote1,
		// Token: 0x04001740 RID: 5952
		pyramids,
		// Token: 0x04001741 RID: 5953
		pyramidsAbove,
		// Token: 0x04001742 RID: 5954
		quadrants,
		// Token: 0x04001743 RID: 5955
		rings,
		// Token: 0x04001744 RID: 5956
		safari,
		// Token: 0x04001745 RID: 5957
		sawtooth,
		// Token: 0x04001746 RID: 5958
		sawtoothGray,
		// Token: 0x04001747 RID: 5959
		scaredCat,
		// Token: 0x04001748 RID: 5960
		seattle,
		// Token: 0x04001749 RID: 5961
		shadowedSquares,
		// Token: 0x0400174A RID: 5962
		sharksTeeth,
		// Token: 0x0400174B RID: 5963
		shorebirdTracks,
		// Token: 0x0400174C RID: 5964
		skyrocket,
		// Token: 0x0400174D RID: 5965
		snowflakeFancy,
		// Token: 0x0400174E RID: 5966
		snowflakes,
		// Token: 0x0400174F RID: 5967
		sombrero,
		// Token: 0x04001750 RID: 5968
		southwest,
		// Token: 0x04001751 RID: 5969
		stars,
		// Token: 0x04001752 RID: 5970
		starsTop,
		// Token: 0x04001753 RID: 5971
		stars3d,
		// Token: 0x04001754 RID: 5972
		starsBlack,
		// Token: 0x04001755 RID: 5973
		starsShadowed,
		// Token: 0x04001756 RID: 5974
		sun,
		// Token: 0x04001757 RID: 5975
		swirligig,
		// Token: 0x04001758 RID: 5976
		tornPaper,
		// Token: 0x04001759 RID: 5977
		tornPaperBlack,
		// Token: 0x0400175A RID: 5978
		trees,
		// Token: 0x0400175B RID: 5979
		triangleParty,
		// Token: 0x0400175C RID: 5980
		triangles,
		// Token: 0x0400175D RID: 5981
		tribal1,
		// Token: 0x0400175E RID: 5982
		tribal2,
		// Token: 0x0400175F RID: 5983
		tribal3,
		// Token: 0x04001760 RID: 5984
		tribal4,
		// Token: 0x04001761 RID: 5985
		tribal5,
		// Token: 0x04001762 RID: 5986
		tribal6,
		// Token: 0x04001763 RID: 5987
		twistedLines1,
		// Token: 0x04001764 RID: 5988
		twistedLines2,
		// Token: 0x04001765 RID: 5989
		vine,
		// Token: 0x04001766 RID: 5990
		waveline,
		// Token: 0x04001767 RID: 5991
		weavingAngles,
		// Token: 0x04001768 RID: 5992
		weavingBraid,
		// Token: 0x04001769 RID: 5993
		weavingRibbon,
		// Token: 0x0400176A RID: 5994
		weavingStrips,
		// Token: 0x0400176B RID: 5995
		whiteFlowers,
		// Token: 0x0400176C RID: 5996
		woodwork,
		// Token: 0x0400176D RID: 5997
		xIllusions,
		// Token: 0x0400176E RID: 5998
		zanyTriangles,
		// Token: 0x0400176F RID: 5999
		zigZag,
		// Token: 0x04001770 RID: 6000
		zigZagStitch
	}
}
