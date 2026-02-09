using System;

namespace Excel
{
	// Token: 0x02000012 RID: 18
	public enum Constants
	{
		// Token: 0x04000002 RID: 2
		xlAll = -4104,
		// Token: 0x04000003 RID: 3
		xlAutomatic = -4105,
		// Token: 0x04000004 RID: 4
		xlBoth = 1,
		// Token: 0x04000005 RID: 5
		xlCenter = -4108,
		// Token: 0x04000006 RID: 6
		xlChecker = 9,
		// Token: 0x04000007 RID: 7
		xlCircle = 8,
		// Token: 0x04000008 RID: 8
		xlCorner = 2,
		// Token: 0x04000009 RID: 9
		xlCrissCross = 16,
		// Token: 0x0400000A RID: 10
		xlCross = 4,
		// Token: 0x0400000B RID: 11
		xlDiamond = 2,
		// Token: 0x0400000C RID: 12
		xlDistributed = -4117,
		// Token: 0x0400000D RID: 13
		xlDoubleAccounting = 5,
		// Token: 0x0400000E RID: 14
		xlFixedValue = 1,
		// Token: 0x0400000F RID: 15
		xlFormats = -4122,
		// Token: 0x04000010 RID: 16
		xlGray16 = 17,
		// Token: 0x04000011 RID: 17
		xlGray8,
		// Token: 0x04000012 RID: 18
		xlGrid = 15,
		// Token: 0x04000013 RID: 19
		xlHigh = -4127,
		// Token: 0x04000014 RID: 20
		xlInside = 2,
		// Token: 0x04000015 RID: 21
		xlJustify = -4130,
		// Token: 0x04000016 RID: 22
		xlLightDown = 13,
		// Token: 0x04000017 RID: 23
		xlLightHorizontal = 11,
		// Token: 0x04000018 RID: 24
		xlLightUp = 14,
		// Token: 0x04000019 RID: 25
		xlLightVertical = 12,
		// Token: 0x0400001A RID: 26
		xlLow = -4134,
		// Token: 0x0400001B RID: 27
		xlManual = -4135,
		// Token: 0x0400001C RID: 28
		xlMinusValues = 3,
		// Token: 0x0400001D RID: 29
		xlModule = -4141,
		// Token: 0x0400001E RID: 30
		xlNextToAxis = 4,
		// Token: 0x0400001F RID: 31
		xlNone = -4142,
		// Token: 0x04000020 RID: 32
		xlNotes = -4144,
		// Token: 0x04000021 RID: 33
		xlOff = -4146,
		// Token: 0x04000022 RID: 34
		xlOn = 1,
		// Token: 0x04000023 RID: 35
		xlPercent,
		// Token: 0x04000024 RID: 36
		xlPlus = 9,
		// Token: 0x04000025 RID: 37
		xlPlusValues = 2,
		// Token: 0x04000026 RID: 38
		xlSemiGray75 = 10,
		// Token: 0x04000027 RID: 39
		xlShowLabel = 4,
		// Token: 0x04000028 RID: 40
		xlShowLabelAndPercent,
		// Token: 0x04000029 RID: 41
		xlShowPercent = 3,
		// Token: 0x0400002A RID: 42
		xlShowValue = 2,
		// Token: 0x0400002B RID: 43
		xlSimple = -4154,
		// Token: 0x0400002C RID: 44
		xlSingle = 2,
		// Token: 0x0400002D RID: 45
		xlSingleAccounting = 4,
		// Token: 0x0400002E RID: 46
		xlSolid = 1,
		// Token: 0x0400002F RID: 47
		xlSquare = 1,
		// Token: 0x04000030 RID: 48
		xlStar = 5,
		// Token: 0x04000031 RID: 49
		xlStError = 4,
		// Token: 0x04000032 RID: 50
		xlToolbarButton = 2,
		// Token: 0x04000033 RID: 51
		xlTriangle,
		// Token: 0x04000034 RID: 52
		xlGray25 = -4124,
		// Token: 0x04000035 RID: 53
		xlGray50 = -4125,
		// Token: 0x04000036 RID: 54
		xlGray75 = -4126,
		// Token: 0x04000037 RID: 55
		xlBottom = -4107,
		// Token: 0x04000038 RID: 56
		xlLeft = -4131,
		// Token: 0x04000039 RID: 57
		xlRight = -4152,
		// Token: 0x0400003A RID: 58
		xlTop = -4160,
		// Token: 0x0400003B RID: 59
		xl3DBar = -4099,
		// Token: 0x0400003C RID: 60
		xl3DSurface = -4103,
		// Token: 0x0400003D RID: 61
		xlBar = 2,
		// Token: 0x0400003E RID: 62
		xlColumn,
		// Token: 0x0400003F RID: 63
		xlCombination = -4111,
		// Token: 0x04000040 RID: 64
		xlCustom = -4114,
		// Token: 0x04000041 RID: 65
		xlDefaultAutoFormat = -1,
		// Token: 0x04000042 RID: 66
		xlMaximum = 2,
		// Token: 0x04000043 RID: 67
		xlMinimum = 4,
		// Token: 0x04000044 RID: 68
		xlOpaque = 3,
		// Token: 0x04000045 RID: 69
		xlTransparent = 2,
		// Token: 0x04000046 RID: 70
		xlBidi = -5000,
		// Token: 0x04000047 RID: 71
		xlLatin = -5001,
		// Token: 0x04000048 RID: 72
		xlContext = -5002,
		// Token: 0x04000049 RID: 73
		xlLTR = -5003,
		// Token: 0x0400004A RID: 74
		xlRTL = -5004,
		// Token: 0x0400004B RID: 75
		xlFullScript = 1,
		// Token: 0x0400004C RID: 76
		xlPartialScript,
		// Token: 0x0400004D RID: 77
		xlMixedScript,
		// Token: 0x0400004E RID: 78
		xlMixedAuthorizedScript,
		// Token: 0x0400004F RID: 79
		xlVisualCursor = 2,
		// Token: 0x04000050 RID: 80
		xlLogicalCursor = 1,
		// Token: 0x04000051 RID: 81
		xlSystem = 1,
		// Token: 0x04000052 RID: 82
		xlPartial = 3,
		// Token: 0x04000053 RID: 83
		xlHindiNumerals = 3,
		// Token: 0x04000054 RID: 84
		xlBidiCalendar = 3,
		// Token: 0x04000055 RID: 85
		xlGregorian = 2,
		// Token: 0x04000056 RID: 86
		xlComplete = 4,
		// Token: 0x04000057 RID: 87
		xlScale = 3,
		// Token: 0x04000058 RID: 88
		xlClosed = 3,
		// Token: 0x04000059 RID: 89
		xlColor1 = 7,
		// Token: 0x0400005A RID: 90
		xlColor2,
		// Token: 0x0400005B RID: 91
		xlColor3,
		// Token: 0x0400005C RID: 92
		xlConstants = 2,
		// Token: 0x0400005D RID: 93
		xlContents = 2,
		// Token: 0x0400005E RID: 94
		xlBelow = 1,
		// Token: 0x0400005F RID: 95
		xlCascade = 7,
		// Token: 0x04000060 RID: 96
		xlCenterAcrossSelection = 7,
		// Token: 0x04000061 RID: 97
		xlChart4 = 2,
		// Token: 0x04000062 RID: 98
		xlChartSeries = 17,
		// Token: 0x04000063 RID: 99
		xlChartShort = 6,
		// Token: 0x04000064 RID: 100
		xlChartTitles = 18,
		// Token: 0x04000065 RID: 101
		xlClassic1 = 1,
		// Token: 0x04000066 RID: 102
		xlClassic2,
		// Token: 0x04000067 RID: 103
		xlClassic3,
		// Token: 0x04000068 RID: 104
		xl3DEffects1 = 13,
		// Token: 0x04000069 RID: 105
		xl3DEffects2,
		// Token: 0x0400006A RID: 106
		xlAbove = 0,
		// Token: 0x0400006B RID: 107
		xlAccounting1 = 4,
		// Token: 0x0400006C RID: 108
		xlAccounting2,
		// Token: 0x0400006D RID: 109
		xlAccounting3,
		// Token: 0x0400006E RID: 110
		xlAccounting4 = 17,
		// Token: 0x0400006F RID: 111
		xlAdd = 2,
		// Token: 0x04000070 RID: 112
		xlDebugCodePane = 13,
		// Token: 0x04000071 RID: 113
		xlDesktop = 9,
		// Token: 0x04000072 RID: 114
		xlDirect = 1,
		// Token: 0x04000073 RID: 115
		xlDivide = 5,
		// Token: 0x04000074 RID: 116
		xlDoubleClosed = 5,
		// Token: 0x04000075 RID: 117
		xlDoubleOpen = 4,
		// Token: 0x04000076 RID: 118
		xlDoubleQuote = 1,
		// Token: 0x04000077 RID: 119
		xlEntireChart = 20,
		// Token: 0x04000078 RID: 120
		xlExcelMenus = 1,
		// Token: 0x04000079 RID: 121
		xlExtended = 3,
		// Token: 0x0400007A RID: 122
		xlFill = 5,
		// Token: 0x0400007B RID: 123
		xlFirst = 0,
		// Token: 0x0400007C RID: 124
		xlFloating = 5,
		// Token: 0x0400007D RID: 125
		xlFormula = 5,
		// Token: 0x0400007E RID: 126
		xlGeneral = 1,
		// Token: 0x0400007F RID: 127
		xlGridline = 22,
		// Token: 0x04000080 RID: 128
		xlIcons = 1,
		// Token: 0x04000081 RID: 129
		xlImmediatePane = 12,
		// Token: 0x04000082 RID: 130
		xlInteger = 2,
		// Token: 0x04000083 RID: 131
		xlLast = 1,
		// Token: 0x04000084 RID: 132
		xlLastCell = 11,
		// Token: 0x04000085 RID: 133
		xlList1 = 10,
		// Token: 0x04000086 RID: 134
		xlList2,
		// Token: 0x04000087 RID: 135
		xlList3,
		// Token: 0x04000088 RID: 136
		xlLocalFormat1 = 15,
		// Token: 0x04000089 RID: 137
		xlLocalFormat2,
		// Token: 0x0400008A RID: 138
		xlLong = 3,
		// Token: 0x0400008B RID: 139
		xlLotusHelp = 2,
		// Token: 0x0400008C RID: 140
		xlMacrosheetCell = 7,
		// Token: 0x0400008D RID: 141
		xlMixed = 2,
		// Token: 0x0400008E RID: 142
		xlMultiply = 4,
		// Token: 0x0400008F RID: 143
		xlNarrow = 1,
		// Token: 0x04000090 RID: 144
		xlNoDocuments = 3,
		// Token: 0x04000091 RID: 145
		xlOpen = 2,
		// Token: 0x04000092 RID: 146
		xlOutside,
		// Token: 0x04000093 RID: 147
		xlReference,
		// Token: 0x04000094 RID: 148
		xlSemiautomatic = 2,
		// Token: 0x04000095 RID: 149
		xlShort = 1,
		// Token: 0x04000096 RID: 150
		xlSingleQuote,
		// Token: 0x04000097 RID: 151
		xlStrict = 2,
		// Token: 0x04000098 RID: 152
		xlSubtract,
		// Token: 0x04000099 RID: 153
		xlTextBox = 16,
		// Token: 0x0400009A RID: 154
		xlTiled = 1,
		// Token: 0x0400009B RID: 155
		xlTitleBar = 8,
		// Token: 0x0400009C RID: 156
		xlToolbar = 1,
		// Token: 0x0400009D RID: 157
		xlVisible = 12,
		// Token: 0x0400009E RID: 158
		xlWatchPane = 11,
		// Token: 0x0400009F RID: 159
		xlWide = 3,
		// Token: 0x040000A0 RID: 160
		xlWorkbookTab = 6,
		// Token: 0x040000A1 RID: 161
		xlWorksheet4 = 1,
		// Token: 0x040000A2 RID: 162
		xlWorksheetCell = 3,
		// Token: 0x040000A3 RID: 163
		xlWorksheetShort = 5,
		// Token: 0x040000A4 RID: 164
		xlAllExceptBorders = 7,
		// Token: 0x040000A5 RID: 165
		xlLeftToRight = 2,
		// Token: 0x040000A6 RID: 166
		xlTopToBottom = 1,
		// Token: 0x040000A7 RID: 167
		xlVeryHidden,
		// Token: 0x040000A8 RID: 168
		xlDrawingObject = 14
	}
}
