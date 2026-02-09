using System;

namespace System.Drawing.Imaging
{
	// Token: 0x02000096 RID: 150
	public enum EmfPlusRecordType
	{
		// Token: 0x04000773 RID: 1907
		WmfRecordBase = 65536,
		// Token: 0x04000774 RID: 1908
		WmfSetBkColor = 66049,
		// Token: 0x04000775 RID: 1909
		WmfSetBkMode = 65794,
		// Token: 0x04000776 RID: 1910
		WmfSetMapMode,
		// Token: 0x04000777 RID: 1911
		WmfSetROP2,
		// Token: 0x04000778 RID: 1912
		WmfSetRelAbs,
		// Token: 0x04000779 RID: 1913
		WmfSetPolyFillMode,
		// Token: 0x0400077A RID: 1914
		WmfSetStretchBltMode,
		// Token: 0x0400077B RID: 1915
		WmfSetTextCharExtra,
		// Token: 0x0400077C RID: 1916
		WmfSetTextColor = 66057,
		// Token: 0x0400077D RID: 1917
		WmfSetTextJustification,
		// Token: 0x0400077E RID: 1918
		WmfSetWindowOrg,
		// Token: 0x0400077F RID: 1919
		WmfSetWindowExt,
		// Token: 0x04000780 RID: 1920
		WmfSetViewportOrg,
		// Token: 0x04000781 RID: 1921
		WmfSetViewportExt,
		// Token: 0x04000782 RID: 1922
		WmfOffsetWindowOrg,
		// Token: 0x04000783 RID: 1923
		WmfScaleWindowExt = 66576,
		// Token: 0x04000784 RID: 1924
		WmfOffsetViewportOrg = 66065,
		// Token: 0x04000785 RID: 1925
		WmfScaleViewportExt = 66578,
		// Token: 0x04000786 RID: 1926
		WmfLineTo = 66067,
		// Token: 0x04000787 RID: 1927
		WmfMoveTo,
		// Token: 0x04000788 RID: 1928
		WmfExcludeClipRect = 66581,
		// Token: 0x04000789 RID: 1929
		WmfIntersectClipRect,
		// Token: 0x0400078A RID: 1930
		WmfArc = 67607,
		// Token: 0x0400078B RID: 1931
		WmfEllipse = 66584,
		// Token: 0x0400078C RID: 1932
		WmfFloodFill,
		// Token: 0x0400078D RID: 1933
		WmfPie = 67610,
		// Token: 0x0400078E RID: 1934
		WmfRectangle = 66587,
		// Token: 0x0400078F RID: 1935
		WmfRoundRect = 67100,
		// Token: 0x04000790 RID: 1936
		WmfPatBlt,
		// Token: 0x04000791 RID: 1937
		WmfSaveDC = 65566,
		// Token: 0x04000792 RID: 1938
		WmfSetPixel = 66591,
		// Token: 0x04000793 RID: 1939
		WmfOffsetCilpRgn = 66080,
		// Token: 0x04000794 RID: 1940
		WmfTextOut = 66849,
		// Token: 0x04000795 RID: 1941
		WmfBitBlt = 67874,
		// Token: 0x04000796 RID: 1942
		WmfStretchBlt = 68387,
		// Token: 0x04000797 RID: 1943
		WmfPolygon = 66340,
		// Token: 0x04000798 RID: 1944
		WmfPolyline,
		// Token: 0x04000799 RID: 1945
		WmfEscape = 67110,
		// Token: 0x0400079A RID: 1946
		WmfRestoreDC = 65831,
		// Token: 0x0400079B RID: 1947
		WmfFillRegion = 66088,
		// Token: 0x0400079C RID: 1948
		WmfFrameRegion = 66601,
		// Token: 0x0400079D RID: 1949
		WmfInvertRegion = 65834,
		// Token: 0x0400079E RID: 1950
		WmfPaintRegion,
		// Token: 0x0400079F RID: 1951
		WmfSelectClipRegion,
		// Token: 0x040007A0 RID: 1952
		WmfSelectObject,
		// Token: 0x040007A1 RID: 1953
		WmfSetTextAlign,
		// Token: 0x040007A2 RID: 1954
		WmfChord = 67632,
		// Token: 0x040007A3 RID: 1955
		WmfSetMapperFlags = 66097,
		// Token: 0x040007A4 RID: 1956
		WmfExtTextOut = 68146,
		// Token: 0x040007A5 RID: 1957
		WmfSetDibToDev = 68915,
		// Token: 0x040007A6 RID: 1958
		WmfSelectPalette = 66100,
		// Token: 0x040007A7 RID: 1959
		WmfRealizePalette = 65589,
		// Token: 0x040007A8 RID: 1960
		WmfAnimatePalette = 66614,
		// Token: 0x040007A9 RID: 1961
		WmfSetPalEntries = 65591,
		// Token: 0x040007AA RID: 1962
		WmfPolyPolygon = 66872,
		// Token: 0x040007AB RID: 1963
		WmfResizePalette = 65849,
		// Token: 0x040007AC RID: 1964
		WmfDibBitBlt = 67904,
		// Token: 0x040007AD RID: 1965
		WmfDibStretchBlt = 68417,
		// Token: 0x040007AE RID: 1966
		WmfDibCreatePatternBrush = 65858,
		// Token: 0x040007AF RID: 1967
		WmfStretchDib = 69443,
		// Token: 0x040007B0 RID: 1968
		WmfExtFloodFill = 66888,
		// Token: 0x040007B1 RID: 1969
		WmfSetLayout = 65865,
		// Token: 0x040007B2 RID: 1970
		WmfDeleteObject = 66032,
		// Token: 0x040007B3 RID: 1971
		WmfCreatePalette = 65783,
		// Token: 0x040007B4 RID: 1972
		WmfCreatePatternBrush = 66041,
		// Token: 0x040007B5 RID: 1973
		WmfCreatePenIndirect = 66298,
		// Token: 0x040007B6 RID: 1974
		WmfCreateFontIndirect,
		// Token: 0x040007B7 RID: 1975
		WmfCreateBrushIndirect,
		// Token: 0x040007B8 RID: 1976
		WmfCreateRegion = 67327,
		// Token: 0x040007B9 RID: 1977
		EmfHeader = 1,
		// Token: 0x040007BA RID: 1978
		EmfPolyBezier,
		// Token: 0x040007BB RID: 1979
		EmfPolygon,
		// Token: 0x040007BC RID: 1980
		EmfPolyline,
		// Token: 0x040007BD RID: 1981
		EmfPolyBezierTo,
		// Token: 0x040007BE RID: 1982
		EmfPolyLineTo,
		// Token: 0x040007BF RID: 1983
		EmfPolyPolyline,
		// Token: 0x040007C0 RID: 1984
		EmfPolyPolygon,
		// Token: 0x040007C1 RID: 1985
		EmfSetWindowExtEx,
		// Token: 0x040007C2 RID: 1986
		EmfSetWindowOrgEx,
		// Token: 0x040007C3 RID: 1987
		EmfSetViewportExtEx,
		// Token: 0x040007C4 RID: 1988
		EmfSetViewportOrgEx,
		// Token: 0x040007C5 RID: 1989
		EmfSetBrushOrgEx,
		// Token: 0x040007C6 RID: 1990
		EmfEof,
		// Token: 0x040007C7 RID: 1991
		EmfSetPixelV,
		// Token: 0x040007C8 RID: 1992
		EmfSetMapperFlags,
		// Token: 0x040007C9 RID: 1993
		EmfSetMapMode,
		// Token: 0x040007CA RID: 1994
		EmfSetBkMode,
		// Token: 0x040007CB RID: 1995
		EmfSetPolyFillMode,
		// Token: 0x040007CC RID: 1996
		EmfSetROP2,
		// Token: 0x040007CD RID: 1997
		EmfSetStretchBltMode,
		// Token: 0x040007CE RID: 1998
		EmfSetTextAlign,
		// Token: 0x040007CF RID: 1999
		EmfSetColorAdjustment,
		// Token: 0x040007D0 RID: 2000
		EmfSetTextColor,
		// Token: 0x040007D1 RID: 2001
		EmfSetBkColor,
		// Token: 0x040007D2 RID: 2002
		EmfOffsetClipRgn,
		// Token: 0x040007D3 RID: 2003
		EmfMoveToEx,
		// Token: 0x040007D4 RID: 2004
		EmfSetMetaRgn,
		// Token: 0x040007D5 RID: 2005
		EmfExcludeClipRect,
		// Token: 0x040007D6 RID: 2006
		EmfIntersectClipRect,
		// Token: 0x040007D7 RID: 2007
		EmfScaleViewportExtEx,
		// Token: 0x040007D8 RID: 2008
		EmfScaleWindowExtEx,
		// Token: 0x040007D9 RID: 2009
		EmfSaveDC,
		// Token: 0x040007DA RID: 2010
		EmfRestoreDC,
		// Token: 0x040007DB RID: 2011
		EmfSetWorldTransform,
		// Token: 0x040007DC RID: 2012
		EmfModifyWorldTransform,
		// Token: 0x040007DD RID: 2013
		EmfSelectObject,
		// Token: 0x040007DE RID: 2014
		EmfCreatePen,
		// Token: 0x040007DF RID: 2015
		EmfCreateBrushIndirect,
		// Token: 0x040007E0 RID: 2016
		EmfDeleteObject,
		// Token: 0x040007E1 RID: 2017
		EmfAngleArc,
		// Token: 0x040007E2 RID: 2018
		EmfEllipse,
		// Token: 0x040007E3 RID: 2019
		EmfRectangle,
		// Token: 0x040007E4 RID: 2020
		EmfRoundRect,
		// Token: 0x040007E5 RID: 2021
		EmfRoundArc,
		// Token: 0x040007E6 RID: 2022
		EmfChord,
		// Token: 0x040007E7 RID: 2023
		EmfPie,
		// Token: 0x040007E8 RID: 2024
		EmfSelectPalette,
		// Token: 0x040007E9 RID: 2025
		EmfCreatePalette,
		// Token: 0x040007EA RID: 2026
		EmfSetPaletteEntries,
		// Token: 0x040007EB RID: 2027
		EmfResizePalette,
		// Token: 0x040007EC RID: 2028
		EmfRealizePalette,
		// Token: 0x040007ED RID: 2029
		EmfExtFloodFill,
		// Token: 0x040007EE RID: 2030
		EmfLineTo,
		// Token: 0x040007EF RID: 2031
		EmfArcTo,
		// Token: 0x040007F0 RID: 2032
		EmfPolyDraw,
		// Token: 0x040007F1 RID: 2033
		EmfSetArcDirection,
		// Token: 0x040007F2 RID: 2034
		EmfSetMiterLimit,
		// Token: 0x040007F3 RID: 2035
		EmfBeginPath,
		// Token: 0x040007F4 RID: 2036
		EmfEndPath,
		// Token: 0x040007F5 RID: 2037
		EmfCloseFigure,
		// Token: 0x040007F6 RID: 2038
		EmfFillPath,
		// Token: 0x040007F7 RID: 2039
		EmfStrokeAndFillPath,
		// Token: 0x040007F8 RID: 2040
		EmfStrokePath,
		// Token: 0x040007F9 RID: 2041
		EmfFlattenPath,
		// Token: 0x040007FA RID: 2042
		EmfWidenPath,
		// Token: 0x040007FB RID: 2043
		EmfSelectClipPath,
		// Token: 0x040007FC RID: 2044
		EmfAbortPath,
		// Token: 0x040007FD RID: 2045
		EmfReserved069,
		// Token: 0x040007FE RID: 2046
		EmfGdiComment,
		// Token: 0x040007FF RID: 2047
		EmfFillRgn,
		// Token: 0x04000800 RID: 2048
		EmfFrameRgn,
		// Token: 0x04000801 RID: 2049
		EmfInvertRgn,
		// Token: 0x04000802 RID: 2050
		EmfPaintRgn,
		// Token: 0x04000803 RID: 2051
		EmfExtSelectClipRgn,
		// Token: 0x04000804 RID: 2052
		EmfBitBlt,
		// Token: 0x04000805 RID: 2053
		EmfStretchBlt,
		// Token: 0x04000806 RID: 2054
		EmfMaskBlt,
		// Token: 0x04000807 RID: 2055
		EmfPlgBlt,
		// Token: 0x04000808 RID: 2056
		EmfSetDIBitsToDevice,
		// Token: 0x04000809 RID: 2057
		EmfStretchDIBits,
		// Token: 0x0400080A RID: 2058
		EmfExtCreateFontIndirect,
		// Token: 0x0400080B RID: 2059
		EmfExtTextOutA,
		// Token: 0x0400080C RID: 2060
		EmfExtTextOutW,
		// Token: 0x0400080D RID: 2061
		EmfPolyBezier16,
		// Token: 0x0400080E RID: 2062
		EmfPolygon16,
		// Token: 0x0400080F RID: 2063
		EmfPolyline16,
		// Token: 0x04000810 RID: 2064
		EmfPolyBezierTo16,
		// Token: 0x04000811 RID: 2065
		EmfPolylineTo16,
		// Token: 0x04000812 RID: 2066
		EmfPolyPolyline16,
		// Token: 0x04000813 RID: 2067
		EmfPolyPolygon16,
		// Token: 0x04000814 RID: 2068
		EmfPolyDraw16,
		// Token: 0x04000815 RID: 2069
		EmfCreateMonoBrush,
		// Token: 0x04000816 RID: 2070
		EmfCreateDibPatternBrushPt,
		// Token: 0x04000817 RID: 2071
		EmfExtCreatePen,
		// Token: 0x04000818 RID: 2072
		EmfPolyTextOutA,
		// Token: 0x04000819 RID: 2073
		EmfPolyTextOutW,
		// Token: 0x0400081A RID: 2074
		EmfSetIcmMode,
		// Token: 0x0400081B RID: 2075
		EmfCreateColorSpace,
		// Token: 0x0400081C RID: 2076
		EmfSetColorSpace,
		// Token: 0x0400081D RID: 2077
		EmfDeleteColorSpace,
		// Token: 0x0400081E RID: 2078
		EmfGlsRecord,
		// Token: 0x0400081F RID: 2079
		EmfGlsBoundedRecord,
		// Token: 0x04000820 RID: 2080
		EmfPixelFormat,
		// Token: 0x04000821 RID: 2081
		EmfDrawEscape,
		// Token: 0x04000822 RID: 2082
		EmfExtEscape,
		// Token: 0x04000823 RID: 2083
		EmfStartDoc,
		// Token: 0x04000824 RID: 2084
		EmfSmallTextOut,
		// Token: 0x04000825 RID: 2085
		EmfForceUfiMapping,
		// Token: 0x04000826 RID: 2086
		EmfNamedEscpae,
		// Token: 0x04000827 RID: 2087
		EmfColorCorrectPalette,
		// Token: 0x04000828 RID: 2088
		EmfSetIcmProfileA,
		// Token: 0x04000829 RID: 2089
		EmfSetIcmProfileW,
		// Token: 0x0400082A RID: 2090
		EmfAlphaBlend,
		// Token: 0x0400082B RID: 2091
		EmfSetLayout,
		// Token: 0x0400082C RID: 2092
		EmfTransparentBlt,
		// Token: 0x0400082D RID: 2093
		EmfReserved117,
		// Token: 0x0400082E RID: 2094
		EmfGradientFill,
		// Token: 0x0400082F RID: 2095
		EmfSetLinkedUfis,
		// Token: 0x04000830 RID: 2096
		EmfSetTextJustification,
		// Token: 0x04000831 RID: 2097
		EmfColorMatchToTargetW,
		// Token: 0x04000832 RID: 2098
		EmfCreateColorSpaceW,
		// Token: 0x04000833 RID: 2099
		EmfMax = 122,
		// Token: 0x04000834 RID: 2100
		EmfMin = 1,
		// Token: 0x04000835 RID: 2101
		EmfPlusRecordBase = 16384,
		// Token: 0x04000836 RID: 2102
		Invalid = 16384,
		// Token: 0x04000837 RID: 2103
		Header,
		// Token: 0x04000838 RID: 2104
		EndOfFile,
		// Token: 0x04000839 RID: 2105
		Comment,
		// Token: 0x0400083A RID: 2106
		GetDC,
		// Token: 0x0400083B RID: 2107
		MultiFormatStart,
		// Token: 0x0400083C RID: 2108
		MultiFormatSection,
		// Token: 0x0400083D RID: 2109
		MultiFormatEnd,
		// Token: 0x0400083E RID: 2110
		Object,
		// Token: 0x0400083F RID: 2111
		Clear,
		// Token: 0x04000840 RID: 2112
		FillRects,
		// Token: 0x04000841 RID: 2113
		DrawRects,
		// Token: 0x04000842 RID: 2114
		FillPolygon,
		// Token: 0x04000843 RID: 2115
		DrawLines,
		// Token: 0x04000844 RID: 2116
		FillEllipse,
		// Token: 0x04000845 RID: 2117
		DrawEllipse,
		// Token: 0x04000846 RID: 2118
		FillPie,
		// Token: 0x04000847 RID: 2119
		DrawPie,
		// Token: 0x04000848 RID: 2120
		DrawArc,
		// Token: 0x04000849 RID: 2121
		FillRegion,
		// Token: 0x0400084A RID: 2122
		FillPath,
		// Token: 0x0400084B RID: 2123
		DrawPath,
		// Token: 0x0400084C RID: 2124
		FillClosedCurve,
		// Token: 0x0400084D RID: 2125
		DrawClosedCurve,
		// Token: 0x0400084E RID: 2126
		DrawCurve,
		// Token: 0x0400084F RID: 2127
		DrawBeziers,
		// Token: 0x04000850 RID: 2128
		DrawImage,
		// Token: 0x04000851 RID: 2129
		DrawImagePoints,
		// Token: 0x04000852 RID: 2130
		DrawString,
		// Token: 0x04000853 RID: 2131
		SetRenderingOrigin,
		// Token: 0x04000854 RID: 2132
		SetAntiAliasMode,
		// Token: 0x04000855 RID: 2133
		SetTextRenderingHint,
		// Token: 0x04000856 RID: 2134
		SetTextContrast,
		// Token: 0x04000857 RID: 2135
		SetInterpolationMode,
		// Token: 0x04000858 RID: 2136
		SetPixelOffsetMode,
		// Token: 0x04000859 RID: 2137
		SetCompositingMode,
		// Token: 0x0400085A RID: 2138
		SetCompositingQuality,
		// Token: 0x0400085B RID: 2139
		Save,
		// Token: 0x0400085C RID: 2140
		Restore,
		// Token: 0x0400085D RID: 2141
		BeginContainer,
		// Token: 0x0400085E RID: 2142
		BeginContainerNoParams,
		// Token: 0x0400085F RID: 2143
		EndContainer,
		// Token: 0x04000860 RID: 2144
		SetWorldTransform,
		// Token: 0x04000861 RID: 2145
		ResetWorldTransform,
		// Token: 0x04000862 RID: 2146
		MultiplyWorldTransform,
		// Token: 0x04000863 RID: 2147
		TranslateWorldTransform,
		// Token: 0x04000864 RID: 2148
		ScaleWorldTransform,
		// Token: 0x04000865 RID: 2149
		RotateWorldTransform,
		// Token: 0x04000866 RID: 2150
		SetPageTransform,
		// Token: 0x04000867 RID: 2151
		ResetClip,
		// Token: 0x04000868 RID: 2152
		SetClipRect,
		// Token: 0x04000869 RID: 2153
		SetClipPath,
		// Token: 0x0400086A RID: 2154
		SetClipRegion,
		// Token: 0x0400086B RID: 2155
		OffsetClip,
		// Token: 0x0400086C RID: 2156
		DrawDriverString,
		// Token: 0x0400086D RID: 2157
		Total,
		// Token: 0x0400086E RID: 2158
		Max = 16438,
		// Token: 0x0400086F RID: 2159
		Min = 16385
	}
}
