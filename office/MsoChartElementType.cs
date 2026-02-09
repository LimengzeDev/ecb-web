using System;

namespace Microsoft.Office.Core
{
	// Token: 0x02000198 RID: 408
	public enum MsoChartElementType
	{
		// Token: 0x04000A03 RID: 2563
		msoElementChartTitleNone,
		// Token: 0x04000A04 RID: 2564
		msoElementChartTitleCenteredOverlay,
		// Token: 0x04000A05 RID: 2565
		msoElementChartTitleAboveChart,
		// Token: 0x04000A06 RID: 2566
		msoElementLegendNone = 100,
		// Token: 0x04000A07 RID: 2567
		msoElementLegendRight,
		// Token: 0x04000A08 RID: 2568
		msoElementLegendTop,
		// Token: 0x04000A09 RID: 2569
		msoElementLegendLeft,
		// Token: 0x04000A0A RID: 2570
		msoElementLegendBottom,
		// Token: 0x04000A0B RID: 2571
		msoElementLegendRightOverlay,
		// Token: 0x04000A0C RID: 2572
		msoElementLegendLeftOverlay,
		// Token: 0x04000A0D RID: 2573
		msoElementDataLabelNone = 200,
		// Token: 0x04000A0E RID: 2574
		msoElementDataLabelShow,
		// Token: 0x04000A0F RID: 2575
		msoElementDataLabelCenter,
		// Token: 0x04000A10 RID: 2576
		msoElementDataLabelInsideEnd,
		// Token: 0x04000A11 RID: 2577
		msoElementDataLabelInsideBase,
		// Token: 0x04000A12 RID: 2578
		msoElementDataLabelOutSideEnd,
		// Token: 0x04000A13 RID: 2579
		msoElementDataLabelLeft,
		// Token: 0x04000A14 RID: 2580
		msoElementDataLabelRight,
		// Token: 0x04000A15 RID: 2581
		msoElementDataLabelTop,
		// Token: 0x04000A16 RID: 2582
		msoElementDataLabelBottom,
		// Token: 0x04000A17 RID: 2583
		msoElementDataLabelBestFit,
		// Token: 0x04000A18 RID: 2584
		msoElementDataLabelCallout,
		// Token: 0x04000A19 RID: 2585
		msoElementPrimaryCategoryAxisTitleNone = 300,
		// Token: 0x04000A1A RID: 2586
		msoElementPrimaryCategoryAxisTitleAdjacentToAxis,
		// Token: 0x04000A1B RID: 2587
		msoElementPrimaryCategoryAxisTitleBelowAxis,
		// Token: 0x04000A1C RID: 2588
		msoElementPrimaryCategoryAxisTitleRotated,
		// Token: 0x04000A1D RID: 2589
		msoElementPrimaryCategoryAxisTitleVertical,
		// Token: 0x04000A1E RID: 2590
		msoElementPrimaryCategoryAxisTitleHorizontal,
		// Token: 0x04000A1F RID: 2591
		msoElementPrimaryValueAxisTitleNone,
		// Token: 0x04000A20 RID: 2592
		msoElementPrimaryValueAxisTitleAdjacentToAxis = 306,
		// Token: 0x04000A21 RID: 2593
		msoElementPrimaryValueAxisTitleBelowAxis = 308,
		// Token: 0x04000A22 RID: 2594
		msoElementPrimaryValueAxisTitleRotated,
		// Token: 0x04000A23 RID: 2595
		msoElementPrimaryValueAxisTitleVertical,
		// Token: 0x04000A24 RID: 2596
		msoElementPrimaryValueAxisTitleHorizontal,
		// Token: 0x04000A25 RID: 2597
		msoElementSecondaryCategoryAxisTitleNone,
		// Token: 0x04000A26 RID: 2598
		msoElementSecondaryCategoryAxisTitleAdjacentToAxis,
		// Token: 0x04000A27 RID: 2599
		msoElementSecondaryCategoryAxisTitleBelowAxis,
		// Token: 0x04000A28 RID: 2600
		msoElementSecondaryCategoryAxisTitleRotated,
		// Token: 0x04000A29 RID: 2601
		msoElementSecondaryCategoryAxisTitleVertical,
		// Token: 0x04000A2A RID: 2602
		msoElementSecondaryCategoryAxisTitleHorizontal,
		// Token: 0x04000A2B RID: 2603
		msoElementSecondaryValueAxisTitleNone,
		// Token: 0x04000A2C RID: 2604
		msoElementSecondaryValueAxisTitleAdjacentToAxis,
		// Token: 0x04000A2D RID: 2605
		msoElementSecondaryValueAxisTitleBelowAxis,
		// Token: 0x04000A2E RID: 2606
		msoElementSecondaryValueAxisTitleRotated,
		// Token: 0x04000A2F RID: 2607
		msoElementSecondaryValueAxisTitleVertical,
		// Token: 0x04000A30 RID: 2608
		msoElementSecondaryValueAxisTitleHorizontal,
		// Token: 0x04000A31 RID: 2609
		msoElementSeriesAxisTitleNone,
		// Token: 0x04000A32 RID: 2610
		msoElementSeriesAxisTitleRotated,
		// Token: 0x04000A33 RID: 2611
		msoElementSeriesAxisTitleVertical,
		// Token: 0x04000A34 RID: 2612
		msoElementSeriesAxisTitleHorizontal,
		// Token: 0x04000A35 RID: 2613
		msoElementPrimaryValueGridLinesNone,
		// Token: 0x04000A36 RID: 2614
		msoElementPrimaryValueGridLinesMinor,
		// Token: 0x04000A37 RID: 2615
		msoElementPrimaryValueGridLinesMajor,
		// Token: 0x04000A38 RID: 2616
		msoElementPrimaryValueGridLinesMinorMajor,
		// Token: 0x04000A39 RID: 2617
		msoElementPrimaryCategoryGridLinesNone,
		// Token: 0x04000A3A RID: 2618
		msoElementPrimaryCategoryGridLinesMinor,
		// Token: 0x04000A3B RID: 2619
		msoElementPrimaryCategoryGridLinesMajor,
		// Token: 0x04000A3C RID: 2620
		msoElementPrimaryCategoryGridLinesMinorMajor,
		// Token: 0x04000A3D RID: 2621
		msoElementSecondaryValueGridLinesNone,
		// Token: 0x04000A3E RID: 2622
		msoElementSecondaryValueGridLinesMinor,
		// Token: 0x04000A3F RID: 2623
		msoElementSecondaryValueGridLinesMajor,
		// Token: 0x04000A40 RID: 2624
		msoElementSecondaryValueGridLinesMinorMajor,
		// Token: 0x04000A41 RID: 2625
		msoElementSecondaryCategoryGridLinesNone,
		// Token: 0x04000A42 RID: 2626
		msoElementSecondaryCategoryGridLinesMinor,
		// Token: 0x04000A43 RID: 2627
		msoElementSecondaryCategoryGridLinesMajor,
		// Token: 0x04000A44 RID: 2628
		msoElementSecondaryCategoryGridLinesMinorMajor,
		// Token: 0x04000A45 RID: 2629
		msoElementSeriesAxisGridLinesNone,
		// Token: 0x04000A46 RID: 2630
		msoElementSeriesAxisGridLinesMinor,
		// Token: 0x04000A47 RID: 2631
		msoElementSeriesAxisGridLinesMajor,
		// Token: 0x04000A48 RID: 2632
		msoElementSeriesAxisGridLinesMinorMajor,
		// Token: 0x04000A49 RID: 2633
		msoElementPrimaryCategoryAxisNone,
		// Token: 0x04000A4A RID: 2634
		msoElementPrimaryCategoryAxisShow,
		// Token: 0x04000A4B RID: 2635
		msoElementPrimaryCategoryAxisWithoutLabels,
		// Token: 0x04000A4C RID: 2636
		msoElementPrimaryCategoryAxisReverse,
		// Token: 0x04000A4D RID: 2637
		msoElementPrimaryValueAxisNone,
		// Token: 0x04000A4E RID: 2638
		msoElementPrimaryValueAxisShow,
		// Token: 0x04000A4F RID: 2639
		msoElementPrimaryValueAxisThousands,
		// Token: 0x04000A50 RID: 2640
		msoElementPrimaryValueAxisMillions,
		// Token: 0x04000A51 RID: 2641
		msoElementPrimaryValueAxisBillions,
		// Token: 0x04000A52 RID: 2642
		msoElementPrimaryValueAxisLogScale,
		// Token: 0x04000A53 RID: 2643
		msoElementSecondaryCategoryAxisNone,
		// Token: 0x04000A54 RID: 2644
		msoElementSecondaryCategoryAxisShow,
		// Token: 0x04000A55 RID: 2645
		msoElementSecondaryCategoryAxisWithoutLabels,
		// Token: 0x04000A56 RID: 2646
		msoElementSecondaryCategoryAxisReverse,
		// Token: 0x04000A57 RID: 2647
		msoElementSecondaryValueAxisNone,
		// Token: 0x04000A58 RID: 2648
		msoElementSecondaryValueAxisShow,
		// Token: 0x04000A59 RID: 2649
		msoElementSecondaryValueAxisThousands,
		// Token: 0x04000A5A RID: 2650
		msoElementSecondaryValueAxisMillions,
		// Token: 0x04000A5B RID: 2651
		msoElementSecondaryValueAxisBillions,
		// Token: 0x04000A5C RID: 2652
		msoElementSecondaryValueAxisLogScale,
		// Token: 0x04000A5D RID: 2653
		msoElementSeriesAxisNone,
		// Token: 0x04000A5E RID: 2654
		msoElementSeriesAxisShow,
		// Token: 0x04000A5F RID: 2655
		msoElementSeriesAxisWithoutLabeling,
		// Token: 0x04000A60 RID: 2656
		msoElementSeriesAxisReverse,
		// Token: 0x04000A61 RID: 2657
		msoElementPrimaryCategoryAxisThousands,
		// Token: 0x04000A62 RID: 2658
		msoElementPrimaryCategoryAxisMillions,
		// Token: 0x04000A63 RID: 2659
		msoElementPrimaryCategoryAxisBillions,
		// Token: 0x04000A64 RID: 2660
		msoElementPrimaryCategoryAxisLogScale,
		// Token: 0x04000A65 RID: 2661
		msoElementSecondaryCategoryAxisThousands,
		// Token: 0x04000A66 RID: 2662
		msoElementSecondaryCategoryAxisMillions,
		// Token: 0x04000A67 RID: 2663
		msoElementSecondaryCategoryAxisBillions,
		// Token: 0x04000A68 RID: 2664
		msoElementSecondaryCategoryAxisLogScale,
		// Token: 0x04000A69 RID: 2665
		msoElementDataTableNone = 500,
		// Token: 0x04000A6A RID: 2666
		msoElementDataTableShow,
		// Token: 0x04000A6B RID: 2667
		msoElementDataTableWithLegendKeys,
		// Token: 0x04000A6C RID: 2668
		msoElementTrendlineNone = 600,
		// Token: 0x04000A6D RID: 2669
		msoElementTrendlineAddLinear,
		// Token: 0x04000A6E RID: 2670
		msoElementTrendlineAddExponential,
		// Token: 0x04000A6F RID: 2671
		msoElementTrendlineAddLinearForecast,
		// Token: 0x04000A70 RID: 2672
		msoElementTrendlineAddTwoPeriodMovingAverage,
		// Token: 0x04000A71 RID: 2673
		msoElementErrorBarNone = 700,
		// Token: 0x04000A72 RID: 2674
		msoElementErrorBarStandardError,
		// Token: 0x04000A73 RID: 2675
		msoElementErrorBarPercentage,
		// Token: 0x04000A74 RID: 2676
		msoElementErrorBarStandardDeviation,
		// Token: 0x04000A75 RID: 2677
		msoElementLineNone = 800,
		// Token: 0x04000A76 RID: 2678
		msoElementLineDropLine,
		// Token: 0x04000A77 RID: 2679
		msoElementLineHiLoLine,
		// Token: 0x04000A78 RID: 2680
		msoElementLineSeriesLine,
		// Token: 0x04000A79 RID: 2681
		msoElementLineDropHiLoLine,
		// Token: 0x04000A7A RID: 2682
		msoElementUpDownBarsNone = 900,
		// Token: 0x04000A7B RID: 2683
		msoElementUpDownBarsShow,
		// Token: 0x04000A7C RID: 2684
		msoElementPlotAreaNone = 1000,
		// Token: 0x04000A7D RID: 2685
		msoElementPlotAreaShow,
		// Token: 0x04000A7E RID: 2686
		msoElementChartWallNone = 1100,
		// Token: 0x04000A7F RID: 2687
		msoElementChartWallShow,
		// Token: 0x04000A80 RID: 2688
		msoElementChartFloorNone = 1200,
		// Token: 0x04000A81 RID: 2689
		msoElementChartFloorShow
	}
}
