using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003F3 RID: 1011
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_ShapeType
	{
		// Token: 0x0400192A RID: 6442
		none,
		// Token: 0x0400192B RID: 6443
		line,
		// Token: 0x0400192C RID: 6444
		lineInv,
		// Token: 0x0400192D RID: 6445
		triangle,
		// Token: 0x0400192E RID: 6446
		rtTriangle,
		// Token: 0x0400192F RID: 6447
		rect,
		// Token: 0x04001930 RID: 6448
		diamond,
		// Token: 0x04001931 RID: 6449
		parallelogram,
		// Token: 0x04001932 RID: 6450
		trapezoid,
		// Token: 0x04001933 RID: 6451
		nonIsoscelesTrapezoid,
		// Token: 0x04001934 RID: 6452
		pentagon,
		// Token: 0x04001935 RID: 6453
		hexagon,
		// Token: 0x04001936 RID: 6454
		heptagon,
		// Token: 0x04001937 RID: 6455
		octagon,
		// Token: 0x04001938 RID: 6456
		decagon,
		// Token: 0x04001939 RID: 6457
		dodecagon,
		// Token: 0x0400193A RID: 6458
		star4,
		// Token: 0x0400193B RID: 6459
		star5,
		// Token: 0x0400193C RID: 6460
		star6,
		// Token: 0x0400193D RID: 6461
		star7,
		// Token: 0x0400193E RID: 6462
		star8,
		// Token: 0x0400193F RID: 6463
		star10,
		// Token: 0x04001940 RID: 6464
		star12,
		// Token: 0x04001941 RID: 6465
		star16,
		// Token: 0x04001942 RID: 6466
		star24,
		// Token: 0x04001943 RID: 6467
		star32,
		// Token: 0x04001944 RID: 6468
		roundRect,
		// Token: 0x04001945 RID: 6469
		round1Rect,
		// Token: 0x04001946 RID: 6470
		round2SameRect,
		// Token: 0x04001947 RID: 6471
		round2DiagRect,
		// Token: 0x04001948 RID: 6472
		snipRoundRect,
		// Token: 0x04001949 RID: 6473
		snip1Rect,
		// Token: 0x0400194A RID: 6474
		snip2SameRect,
		// Token: 0x0400194B RID: 6475
		snip2DiagRect,
		// Token: 0x0400194C RID: 6476
		plaque,
		// Token: 0x0400194D RID: 6477
		ellipse,
		// Token: 0x0400194E RID: 6478
		teardrop,
		// Token: 0x0400194F RID: 6479
		homePlate,
		// Token: 0x04001950 RID: 6480
		chevron,
		// Token: 0x04001951 RID: 6481
		pieWedge,
		// Token: 0x04001952 RID: 6482
		pie,
		// Token: 0x04001953 RID: 6483
		blockArc,
		// Token: 0x04001954 RID: 6484
		donut,
		// Token: 0x04001955 RID: 6485
		noSmoking,
		// Token: 0x04001956 RID: 6486
		rightArrow,
		// Token: 0x04001957 RID: 6487
		leftArrow,
		// Token: 0x04001958 RID: 6488
		upArrow,
		// Token: 0x04001959 RID: 6489
		downArrow,
		// Token: 0x0400195A RID: 6490
		stripedRightArrow,
		// Token: 0x0400195B RID: 6491
		notchedRightArrow,
		// Token: 0x0400195C RID: 6492
		bentUpArrow,
		// Token: 0x0400195D RID: 6493
		leftRightArrow,
		// Token: 0x0400195E RID: 6494
		upDownArrow,
		// Token: 0x0400195F RID: 6495
		leftUpArrow,
		// Token: 0x04001960 RID: 6496
		leftRightUpArrow,
		// Token: 0x04001961 RID: 6497
		quadArrow,
		// Token: 0x04001962 RID: 6498
		leftArrowCallout,
		// Token: 0x04001963 RID: 6499
		rightArrowCallout,
		// Token: 0x04001964 RID: 6500
		upArrowCallout,
		// Token: 0x04001965 RID: 6501
		downArrowCallout,
		// Token: 0x04001966 RID: 6502
		leftRightArrowCallout,
		// Token: 0x04001967 RID: 6503
		upDownArrowCallout,
		// Token: 0x04001968 RID: 6504
		quadArrowCallout,
		// Token: 0x04001969 RID: 6505
		bentArrow,
		// Token: 0x0400196A RID: 6506
		uturnArrow,
		// Token: 0x0400196B RID: 6507
		circularArrow,
		// Token: 0x0400196C RID: 6508
		leftCircularArrow,
		// Token: 0x0400196D RID: 6509
		leftRightCircularArrow,
		// Token: 0x0400196E RID: 6510
		curvedRightArrow,
		// Token: 0x0400196F RID: 6511
		curvedLeftArrow,
		// Token: 0x04001970 RID: 6512
		curvedUpArrow,
		// Token: 0x04001971 RID: 6513
		curvedDownArrow,
		// Token: 0x04001972 RID: 6514
		swooshArrow,
		// Token: 0x04001973 RID: 6515
		cube,
		// Token: 0x04001974 RID: 6516
		can,
		// Token: 0x04001975 RID: 6517
		lightningBolt,
		// Token: 0x04001976 RID: 6518
		heart,
		// Token: 0x04001977 RID: 6519
		sun,
		// Token: 0x04001978 RID: 6520
		moon,
		// Token: 0x04001979 RID: 6521
		smileyFace,
		// Token: 0x0400197A RID: 6522
		irregularSeal1,
		// Token: 0x0400197B RID: 6523
		irregularSeal2,
		// Token: 0x0400197C RID: 6524
		foldedCorner,
		// Token: 0x0400197D RID: 6525
		bevel,
		// Token: 0x0400197E RID: 6526
		frame,
		// Token: 0x0400197F RID: 6527
		halfFrame,
		// Token: 0x04001980 RID: 6528
		corner,
		// Token: 0x04001981 RID: 6529
		diagStripe,
		// Token: 0x04001982 RID: 6530
		chord,
		// Token: 0x04001983 RID: 6531
		arc,
		// Token: 0x04001984 RID: 6532
		leftBracket,
		// Token: 0x04001985 RID: 6533
		rightBracket,
		// Token: 0x04001986 RID: 6534
		leftBrace,
		// Token: 0x04001987 RID: 6535
		rightBrace,
		// Token: 0x04001988 RID: 6536
		bracketPair,
		// Token: 0x04001989 RID: 6537
		bracePair,
		// Token: 0x0400198A RID: 6538
		straightConnector1,
		// Token: 0x0400198B RID: 6539
		bentConnector2,
		// Token: 0x0400198C RID: 6540
		bentConnector3,
		// Token: 0x0400198D RID: 6541
		bentConnector4,
		// Token: 0x0400198E RID: 6542
		bentConnector5,
		// Token: 0x0400198F RID: 6543
		curvedConnector2,
		// Token: 0x04001990 RID: 6544
		curvedConnector3,
		// Token: 0x04001991 RID: 6545
		curvedConnector4,
		// Token: 0x04001992 RID: 6546
		curvedConnector5,
		// Token: 0x04001993 RID: 6547
		callout1,
		// Token: 0x04001994 RID: 6548
		callout2,
		// Token: 0x04001995 RID: 6549
		callout3,
		// Token: 0x04001996 RID: 6550
		accentCallout1,
		// Token: 0x04001997 RID: 6551
		accentCallout2,
		// Token: 0x04001998 RID: 6552
		accentCallout3,
		// Token: 0x04001999 RID: 6553
		borderCallout1,
		// Token: 0x0400199A RID: 6554
		borderCallout2,
		// Token: 0x0400199B RID: 6555
		borderCallout3,
		// Token: 0x0400199C RID: 6556
		accentBorderCallout1,
		// Token: 0x0400199D RID: 6557
		accentBorderCallout2,
		// Token: 0x0400199E RID: 6558
		accentBorderCallout3,
		// Token: 0x0400199F RID: 6559
		wedgeRectCallout,
		// Token: 0x040019A0 RID: 6560
		wedgeRoundRectCallout,
		// Token: 0x040019A1 RID: 6561
		wedgeEllipseCallout,
		// Token: 0x040019A2 RID: 6562
		cloudCallout,
		// Token: 0x040019A3 RID: 6563
		cloud,
		// Token: 0x040019A4 RID: 6564
		ribbon,
		// Token: 0x040019A5 RID: 6565
		ribbon2,
		// Token: 0x040019A6 RID: 6566
		ellipseRibbon,
		// Token: 0x040019A7 RID: 6567
		ellipseRibbon2,
		// Token: 0x040019A8 RID: 6568
		leftRightRibbon,
		// Token: 0x040019A9 RID: 6569
		verticalScroll,
		// Token: 0x040019AA RID: 6570
		horizontalScroll,
		// Token: 0x040019AB RID: 6571
		wave,
		// Token: 0x040019AC RID: 6572
		doubleWave,
		// Token: 0x040019AD RID: 6573
		plus,
		// Token: 0x040019AE RID: 6574
		flowChartProcess,
		// Token: 0x040019AF RID: 6575
		flowChartDecision,
		// Token: 0x040019B0 RID: 6576
		flowChartInputOutput,
		// Token: 0x040019B1 RID: 6577
		flowChartPredefinedProcess,
		// Token: 0x040019B2 RID: 6578
		flowChartInternalStorage,
		// Token: 0x040019B3 RID: 6579
		flowChartDocument,
		// Token: 0x040019B4 RID: 6580
		flowChartMultidocument,
		// Token: 0x040019B5 RID: 6581
		flowChartTerminator,
		// Token: 0x040019B6 RID: 6582
		flowChartPreparation,
		// Token: 0x040019B7 RID: 6583
		flowChartManualInput,
		// Token: 0x040019B8 RID: 6584
		flowChartManualOperation,
		// Token: 0x040019B9 RID: 6585
		flowChartConnector,
		// Token: 0x040019BA RID: 6586
		flowChartPunchedCard,
		// Token: 0x040019BB RID: 6587
		flowChartPunchedTape,
		// Token: 0x040019BC RID: 6588
		flowChartSummingJunction,
		// Token: 0x040019BD RID: 6589
		flowChartOr,
		// Token: 0x040019BE RID: 6590
		flowChartCollate,
		// Token: 0x040019BF RID: 6591
		flowChartSort,
		// Token: 0x040019C0 RID: 6592
		flowChartExtract,
		// Token: 0x040019C1 RID: 6593
		flowChartMerge,
		// Token: 0x040019C2 RID: 6594
		flowChartOfflineStorage,
		// Token: 0x040019C3 RID: 6595
		flowChartOnlineStorage,
		// Token: 0x040019C4 RID: 6596
		flowChartMagneticTape,
		// Token: 0x040019C5 RID: 6597
		flowChartMagneticDisk,
		// Token: 0x040019C6 RID: 6598
		flowChartMagneticDrum,
		// Token: 0x040019C7 RID: 6599
		flowChartDisplay,
		// Token: 0x040019C8 RID: 6600
		flowChartDelay,
		// Token: 0x040019C9 RID: 6601
		flowChartAlternateProcess,
		// Token: 0x040019CA RID: 6602
		flowChartOffpageConnector,
		// Token: 0x040019CB RID: 6603
		actionButtonBlank,
		// Token: 0x040019CC RID: 6604
		actionButtonHome,
		// Token: 0x040019CD RID: 6605
		actionButtonHelp,
		// Token: 0x040019CE RID: 6606
		actionButtonInformation,
		// Token: 0x040019CF RID: 6607
		actionButtonForwardNext,
		// Token: 0x040019D0 RID: 6608
		actionButtonBackPrevious,
		// Token: 0x040019D1 RID: 6609
		actionButtonEnd,
		// Token: 0x040019D2 RID: 6610
		actionButtonBeginning,
		// Token: 0x040019D3 RID: 6611
		actionButtonReturn,
		// Token: 0x040019D4 RID: 6612
		actionButtonDocument,
		// Token: 0x040019D5 RID: 6613
		actionButtonSound,
		// Token: 0x040019D6 RID: 6614
		actionButtonMovie,
		// Token: 0x040019D7 RID: 6615
		gear6,
		// Token: 0x040019D8 RID: 6616
		gear9,
		// Token: 0x040019D9 RID: 6617
		funnel,
		// Token: 0x040019DA RID: 6618
		mathPlus,
		// Token: 0x040019DB RID: 6619
		mathMinus,
		// Token: 0x040019DC RID: 6620
		mathMultiply,
		// Token: 0x040019DD RID: 6621
		mathDivide,
		// Token: 0x040019DE RID: 6622
		mathEqual,
		// Token: 0x040019DF RID: 6623
		mathNotEqual,
		// Token: 0x040019E0 RID: 6624
		cornerTabs,
		// Token: 0x040019E1 RID: 6625
		squareTabs,
		// Token: 0x040019E2 RID: 6626
		plaqueTabs,
		// Token: 0x040019E3 RID: 6627
		chartX,
		// Token: 0x040019E4 RID: 6628
		chartStar,
		// Token: 0x040019E5 RID: 6629
		chartPlus
	}
}
