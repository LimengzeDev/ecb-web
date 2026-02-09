using System;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200007D RID: 125
	public enum HSSFShapeTypes
	{
		// Token: 0x0400021D RID: 541
		NotPrimitive,
		// Token: 0x0400021E RID: 542
		Rectangle,
		// Token: 0x0400021F RID: 543
		RoundRectangle,
		// Token: 0x04000220 RID: 544
		Ellipse,
		// Token: 0x04000221 RID: 545
		Diamond,
		// Token: 0x04000222 RID: 546
		IsocelesTriangle,
		// Token: 0x04000223 RID: 547
		RightTriangle,
		// Token: 0x04000224 RID: 548
		Parallelogram,
		// Token: 0x04000225 RID: 549
		Trapezoid,
		// Token: 0x04000226 RID: 550
		Hexagon,
		// Token: 0x04000227 RID: 551
		Octagon,
		// Token: 0x04000228 RID: 552
		Plus,
		// Token: 0x04000229 RID: 553
		Star,
		// Token: 0x0400022A RID: 554
		Arrow,
		// Token: 0x0400022B RID: 555
		ThickArrow,
		// Token: 0x0400022C RID: 556
		HomePlate,
		// Token: 0x0400022D RID: 557
		Cube,
		// Token: 0x0400022E RID: 558
		Balloon,
		// Token: 0x0400022F RID: 559
		Seal,
		// Token: 0x04000230 RID: 560
		Arc,
		// Token: 0x04000231 RID: 561
		Line,
		// Token: 0x04000232 RID: 562
		Plaque,
		// Token: 0x04000233 RID: 563
		Can,
		// Token: 0x04000234 RID: 564
		Donut,
		// Token: 0x04000235 RID: 565
		TextSimple,
		// Token: 0x04000236 RID: 566
		TextOctagon,
		// Token: 0x04000237 RID: 567
		TextHexagon,
		// Token: 0x04000238 RID: 568
		TextCurve,
		// Token: 0x04000239 RID: 569
		TextWave,
		// Token: 0x0400023A RID: 570
		TextRing,
		// Token: 0x0400023B RID: 571
		TextOnCurve,
		// Token: 0x0400023C RID: 572
		TextOnRing,
		// Token: 0x0400023D RID: 573
		StraightConnector1,
		// Token: 0x0400023E RID: 574
		BentConnector2,
		// Token: 0x0400023F RID: 575
		BentConnector3,
		// Token: 0x04000240 RID: 576
		BentConnector4,
		// Token: 0x04000241 RID: 577
		BentConnector5,
		// Token: 0x04000242 RID: 578
		CurvedConnector2,
		// Token: 0x04000243 RID: 579
		CurvedConnector3,
		// Token: 0x04000244 RID: 580
		CurvedConnector4,
		// Token: 0x04000245 RID: 581
		CurvedConnector5,
		// Token: 0x04000246 RID: 582
		Callout1,
		// Token: 0x04000247 RID: 583
		Callout2,
		// Token: 0x04000248 RID: 584
		Callout3,
		// Token: 0x04000249 RID: 585
		AccentCallout1,
		// Token: 0x0400024A RID: 586
		AccentCallout2,
		// Token: 0x0400024B RID: 587
		AccentCallout3,
		// Token: 0x0400024C RID: 588
		BorderCallout1,
		// Token: 0x0400024D RID: 589
		BorderCallout2,
		// Token: 0x0400024E RID: 590
		BorderCallout3,
		// Token: 0x0400024F RID: 591
		AccentBorderCallout1,
		// Token: 0x04000250 RID: 592
		AccentBorderCallout2,
		// Token: 0x04000251 RID: 593
		AccentBorderCallout3,
		// Token: 0x04000252 RID: 594
		Ribbon,
		// Token: 0x04000253 RID: 595
		Ribbon2,
		// Token: 0x04000254 RID: 596
		Chevron,
		// Token: 0x04000255 RID: 597
		Pentagon,
		// Token: 0x04000256 RID: 598
		NoSmoking,
		// Token: 0x04000257 RID: 599
		Star8,
		// Token: 0x04000258 RID: 600
		Star16,
		// Token: 0x04000259 RID: 601
		Star32,
		// Token: 0x0400025A RID: 602
		WedgeRectCallout,
		// Token: 0x0400025B RID: 603
		WedgeRRectCallout,
		// Token: 0x0400025C RID: 604
		WedgeEllipseCallout,
		// Token: 0x0400025D RID: 605
		Wave,
		// Token: 0x0400025E RID: 606
		FoldedCorner,
		// Token: 0x0400025F RID: 607
		LeftArrow,
		// Token: 0x04000260 RID: 608
		DownArrow,
		// Token: 0x04000261 RID: 609
		UpArrow,
		// Token: 0x04000262 RID: 610
		LeftRightArrow,
		// Token: 0x04000263 RID: 611
		UpDownArrow,
		// Token: 0x04000264 RID: 612
		IrregularSeal1,
		// Token: 0x04000265 RID: 613
		IrregularSeal2,
		// Token: 0x04000266 RID: 614
		LightningBolt,
		// Token: 0x04000267 RID: 615
		Heart,
		// Token: 0x04000268 RID: 616
		PictureFrame,
		// Token: 0x04000269 RID: 617
		QuadArrow,
		// Token: 0x0400026A RID: 618
		LeftArrowCallout,
		// Token: 0x0400026B RID: 619
		RightArrowCallout,
		// Token: 0x0400026C RID: 620
		UpArrowCallout,
		// Token: 0x0400026D RID: 621
		DownArrowCallout,
		// Token: 0x0400026E RID: 622
		LeftRightArrowCallout,
		// Token: 0x0400026F RID: 623
		UpDownArrowCallout,
		// Token: 0x04000270 RID: 624
		QuadArrowCallout,
		// Token: 0x04000271 RID: 625
		Bevel,
		// Token: 0x04000272 RID: 626
		LeftBracket,
		// Token: 0x04000273 RID: 627
		RightBracket,
		// Token: 0x04000274 RID: 628
		LeftBrace,
		// Token: 0x04000275 RID: 629
		RightBrace,
		// Token: 0x04000276 RID: 630
		LeftUpArrow,
		// Token: 0x04000277 RID: 631
		BentUpArrow,
		// Token: 0x04000278 RID: 632
		BentArrow,
		// Token: 0x04000279 RID: 633
		Star24,
		// Token: 0x0400027A RID: 634
		StripedRightArrow,
		// Token: 0x0400027B RID: 635
		NotchedRightArrow,
		// Token: 0x0400027C RID: 636
		BlockArc,
		// Token: 0x0400027D RID: 637
		SmileyFace,
		// Token: 0x0400027E RID: 638
		VerticalScroll,
		// Token: 0x0400027F RID: 639
		HorizontalScroll,
		// Token: 0x04000280 RID: 640
		CircularArrow,
		// Token: 0x04000281 RID: 641
		NotchedCircularArrow,
		// Token: 0x04000282 RID: 642
		UturnArrow,
		// Token: 0x04000283 RID: 643
		CurvedRightArrow,
		// Token: 0x04000284 RID: 644
		CurvedLeftArrow,
		// Token: 0x04000285 RID: 645
		CurvedUpArrow,
		// Token: 0x04000286 RID: 646
		CurvedDownArrow,
		// Token: 0x04000287 RID: 647
		CloudCallout,
		// Token: 0x04000288 RID: 648
		EllipseRibbon,
		// Token: 0x04000289 RID: 649
		EllipseRibbon2,
		// Token: 0x0400028A RID: 650
		FlowChartProcess,
		// Token: 0x0400028B RID: 651
		FlowChartDecision,
		// Token: 0x0400028C RID: 652
		FlowChartInputOutput,
		// Token: 0x0400028D RID: 653
		FlowChartPredefinedProcess,
		// Token: 0x0400028E RID: 654
		FlowChartInternalStorage,
		// Token: 0x0400028F RID: 655
		FlowChartDocument,
		// Token: 0x04000290 RID: 656
		FlowChartMultidocument,
		// Token: 0x04000291 RID: 657
		FlowChartTerminator,
		// Token: 0x04000292 RID: 658
		FlowChartPreparation,
		// Token: 0x04000293 RID: 659
		FlowChartManualInput,
		// Token: 0x04000294 RID: 660
		FlowChartManualOperation,
		// Token: 0x04000295 RID: 661
		FlowChartConnector,
		// Token: 0x04000296 RID: 662
		FlowChartPunchedCard,
		// Token: 0x04000297 RID: 663
		FlowChartPunchedTape,
		// Token: 0x04000298 RID: 664
		FlowChartSummingJunction,
		// Token: 0x04000299 RID: 665
		FlowChartOr,
		// Token: 0x0400029A RID: 666
		FlowChartCollate,
		// Token: 0x0400029B RID: 667
		FlowChartSort,
		// Token: 0x0400029C RID: 668
		FlowChartExtract,
		// Token: 0x0400029D RID: 669
		FlowChartMerge,
		// Token: 0x0400029E RID: 670
		FlowChartOfflineStorage,
		// Token: 0x0400029F RID: 671
		FlowChartOnlineStorage,
		// Token: 0x040002A0 RID: 672
		FlowChartMagneticTape,
		// Token: 0x040002A1 RID: 673
		FlowChartMagneticDisk,
		// Token: 0x040002A2 RID: 674
		FlowChartMagneticDrum,
		// Token: 0x040002A3 RID: 675
		FlowChartDisplay,
		// Token: 0x040002A4 RID: 676
		FlowChartDelay,
		// Token: 0x040002A5 RID: 677
		TextPlainText,
		// Token: 0x040002A6 RID: 678
		TextStop,
		// Token: 0x040002A7 RID: 679
		TextTriangle,
		// Token: 0x040002A8 RID: 680
		TextTriangleInverted,
		// Token: 0x040002A9 RID: 681
		TextChevron,
		// Token: 0x040002AA RID: 682
		TextChevronInverted,
		// Token: 0x040002AB RID: 683
		TextRingInside,
		// Token: 0x040002AC RID: 684
		TextRingOutside,
		// Token: 0x040002AD RID: 685
		TextArchUpCurve,
		// Token: 0x040002AE RID: 686
		TextArchDownCurve,
		// Token: 0x040002AF RID: 687
		TextCircleCurve,
		// Token: 0x040002B0 RID: 688
		TextButtonCurve,
		// Token: 0x040002B1 RID: 689
		TextArchUpPour,
		// Token: 0x040002B2 RID: 690
		TextArchDownPour,
		// Token: 0x040002B3 RID: 691
		TextCirclePour,
		// Token: 0x040002B4 RID: 692
		TextButtonPour,
		// Token: 0x040002B5 RID: 693
		TextCurveUp,
		// Token: 0x040002B6 RID: 694
		TextCurveDown,
		// Token: 0x040002B7 RID: 695
		TextCascadeUp,
		// Token: 0x040002B8 RID: 696
		TextCascadeDown,
		// Token: 0x040002B9 RID: 697
		TextWave1,
		// Token: 0x040002BA RID: 698
		TextWave2,
		// Token: 0x040002BB RID: 699
		TextWave3,
		// Token: 0x040002BC RID: 700
		TextWave4,
		// Token: 0x040002BD RID: 701
		TextInflate,
		// Token: 0x040002BE RID: 702
		TextDeflate,
		// Token: 0x040002BF RID: 703
		TextInflateBottom,
		// Token: 0x040002C0 RID: 704
		TextDeflateBottom,
		// Token: 0x040002C1 RID: 705
		TextInflateTop,
		// Token: 0x040002C2 RID: 706
		TextDeflateTop,
		// Token: 0x040002C3 RID: 707
		TextDeflateInflate,
		// Token: 0x040002C4 RID: 708
		TextDeflateInflateDeflate,
		// Token: 0x040002C5 RID: 709
		TextFadeRight,
		// Token: 0x040002C6 RID: 710
		TextFadeLeft,
		// Token: 0x040002C7 RID: 711
		TextFadeUp,
		// Token: 0x040002C8 RID: 712
		TextFadeDown,
		// Token: 0x040002C9 RID: 713
		TextSlantUp,
		// Token: 0x040002CA RID: 714
		TextSlantDown,
		// Token: 0x040002CB RID: 715
		TextCanUp,
		// Token: 0x040002CC RID: 716
		TextCanDown,
		// Token: 0x040002CD RID: 717
		FlowChartAlternateProcess,
		// Token: 0x040002CE RID: 718
		FlowChartOffpageConnector,
		// Token: 0x040002CF RID: 719
		Callout90,
		// Token: 0x040002D0 RID: 720
		AccentCallout90,
		// Token: 0x040002D1 RID: 721
		BorderCallout90,
		// Token: 0x040002D2 RID: 722
		AccentBorderCallout90,
		// Token: 0x040002D3 RID: 723
		LeftRightUpArrow,
		// Token: 0x040002D4 RID: 724
		Sun,
		// Token: 0x040002D5 RID: 725
		Moon,
		// Token: 0x040002D6 RID: 726
		BracketPair,
		// Token: 0x040002D7 RID: 727
		BracePair,
		// Token: 0x040002D8 RID: 728
		Star4,
		// Token: 0x040002D9 RID: 729
		DoubleWave,
		// Token: 0x040002DA RID: 730
		ActionButtonBlank,
		// Token: 0x040002DB RID: 731
		ActionButtonHome,
		// Token: 0x040002DC RID: 732
		ActionButtonHelp,
		// Token: 0x040002DD RID: 733
		ActionButtonInformation,
		// Token: 0x040002DE RID: 734
		ActionButtonForwardNext,
		// Token: 0x040002DF RID: 735
		ActionButtonBackPrevious,
		// Token: 0x040002E0 RID: 736
		ActionButtonEnd,
		// Token: 0x040002E1 RID: 737
		ActionButtonBeginning,
		// Token: 0x040002E2 RID: 738
		ActionButtonReturn,
		// Token: 0x040002E3 RID: 739
		ActionButtonDocument,
		// Token: 0x040002E4 RID: 740
		ActionButtonSound,
		// Token: 0x040002E5 RID: 741
		ActionButtonMovie,
		// Token: 0x040002E6 RID: 742
		HostControl,
		// Token: 0x040002E7 RID: 743
		TextBox
	}
}
