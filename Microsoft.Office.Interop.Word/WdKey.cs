using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200009D RID: 157
	public enum WdKey
	{
		// Token: 0x04000810 RID: 2064
		wdNoKey = 255,
		// Token: 0x04000811 RID: 2065
		wdKeyShift,
		// Token: 0x04000812 RID: 2066
		wdKeyControl = 512,
		// Token: 0x04000813 RID: 2067
		wdKeyCommand = 512,
		// Token: 0x04000814 RID: 2068
		wdKeyAlt = 1024,
		// Token: 0x04000815 RID: 2069
		wdKeyOption = 1024,
		// Token: 0x04000816 RID: 2070
		wdKeyA = 65,
		// Token: 0x04000817 RID: 2071
		wdKeyB,
		// Token: 0x04000818 RID: 2072
		wdKeyC,
		// Token: 0x04000819 RID: 2073
		wdKeyD,
		// Token: 0x0400081A RID: 2074
		wdKeyE,
		// Token: 0x0400081B RID: 2075
		wdKeyF,
		// Token: 0x0400081C RID: 2076
		wdKeyG,
		// Token: 0x0400081D RID: 2077
		wdKeyH,
		// Token: 0x0400081E RID: 2078
		wdKeyI,
		// Token: 0x0400081F RID: 2079
		wdKeyJ,
		// Token: 0x04000820 RID: 2080
		wdKeyK,
		// Token: 0x04000821 RID: 2081
		wdKeyL,
		// Token: 0x04000822 RID: 2082
		wdKeyM,
		// Token: 0x04000823 RID: 2083
		wdKeyN,
		// Token: 0x04000824 RID: 2084
		wdKeyO,
		// Token: 0x04000825 RID: 2085
		wdKeyP,
		// Token: 0x04000826 RID: 2086
		wdKeyQ,
		// Token: 0x04000827 RID: 2087
		wdKeyR,
		// Token: 0x04000828 RID: 2088
		wdKeyS,
		// Token: 0x04000829 RID: 2089
		wdKeyT,
		// Token: 0x0400082A RID: 2090
		wdKeyU,
		// Token: 0x0400082B RID: 2091
		wdKeyV,
		// Token: 0x0400082C RID: 2092
		wdKeyW,
		// Token: 0x0400082D RID: 2093
		wdKeyX,
		// Token: 0x0400082E RID: 2094
		wdKeyY,
		// Token: 0x0400082F RID: 2095
		wdKeyZ,
		// Token: 0x04000830 RID: 2096
		wdKey0 = 48,
		// Token: 0x04000831 RID: 2097
		wdKey1,
		// Token: 0x04000832 RID: 2098
		wdKey2,
		// Token: 0x04000833 RID: 2099
		wdKey3,
		// Token: 0x04000834 RID: 2100
		wdKey4,
		// Token: 0x04000835 RID: 2101
		wdKey5,
		// Token: 0x04000836 RID: 2102
		wdKey6,
		// Token: 0x04000837 RID: 2103
		wdKey7,
		// Token: 0x04000838 RID: 2104
		wdKey8,
		// Token: 0x04000839 RID: 2105
		wdKey9,
		// Token: 0x0400083A RID: 2106
		wdKeyBackspace = 8,
		// Token: 0x0400083B RID: 2107
		wdKeyTab,
		// Token: 0x0400083C RID: 2108
		wdKeyNumeric5Special = 12,
		// Token: 0x0400083D RID: 2109
		wdKeyReturn,
		// Token: 0x0400083E RID: 2110
		wdKeyPause = 19,
		// Token: 0x0400083F RID: 2111
		wdKeyEsc = 27,
		// Token: 0x04000840 RID: 2112
		wdKeySpacebar = 32,
		// Token: 0x04000841 RID: 2113
		wdKeyPageUp,
		// Token: 0x04000842 RID: 2114
		wdKeyPageDown,
		// Token: 0x04000843 RID: 2115
		wdKeyEnd,
		// Token: 0x04000844 RID: 2116
		wdKeyHome,
		// Token: 0x04000845 RID: 2117
		wdKeyInsert = 45,
		// Token: 0x04000846 RID: 2118
		wdKeyDelete,
		// Token: 0x04000847 RID: 2119
		wdKeyNumeric0 = 96,
		// Token: 0x04000848 RID: 2120
		wdKeyNumeric1,
		// Token: 0x04000849 RID: 2121
		wdKeyNumeric2,
		// Token: 0x0400084A RID: 2122
		wdKeyNumeric3,
		// Token: 0x0400084B RID: 2123
		wdKeyNumeric4,
		// Token: 0x0400084C RID: 2124
		wdKeyNumeric5,
		// Token: 0x0400084D RID: 2125
		wdKeyNumeric6,
		// Token: 0x0400084E RID: 2126
		wdKeyNumeric7,
		// Token: 0x0400084F RID: 2127
		wdKeyNumeric8,
		// Token: 0x04000850 RID: 2128
		wdKeyNumeric9,
		// Token: 0x04000851 RID: 2129
		wdKeyNumericMultiply,
		// Token: 0x04000852 RID: 2130
		wdKeyNumericAdd,
		// Token: 0x04000853 RID: 2131
		wdKeyNumericSubtract = 109,
		// Token: 0x04000854 RID: 2132
		wdKeyNumericDecimal,
		// Token: 0x04000855 RID: 2133
		wdKeyNumericDivide,
		// Token: 0x04000856 RID: 2134
		wdKeyF1,
		// Token: 0x04000857 RID: 2135
		wdKeyF2,
		// Token: 0x04000858 RID: 2136
		wdKeyF3,
		// Token: 0x04000859 RID: 2137
		wdKeyF4,
		// Token: 0x0400085A RID: 2138
		wdKeyF5,
		// Token: 0x0400085B RID: 2139
		wdKeyF6,
		// Token: 0x0400085C RID: 2140
		wdKeyF7,
		// Token: 0x0400085D RID: 2141
		wdKeyF8,
		// Token: 0x0400085E RID: 2142
		wdKeyF9,
		// Token: 0x0400085F RID: 2143
		wdKeyF10,
		// Token: 0x04000860 RID: 2144
		wdKeyF11,
		// Token: 0x04000861 RID: 2145
		wdKeyF12,
		// Token: 0x04000862 RID: 2146
		wdKeyF13,
		// Token: 0x04000863 RID: 2147
		wdKeyF14,
		// Token: 0x04000864 RID: 2148
		wdKeyF15,
		// Token: 0x04000865 RID: 2149
		wdKeyF16,
		// Token: 0x04000866 RID: 2150
		wdKeyScrollLock = 145,
		// Token: 0x04000867 RID: 2151
		wdKeySemiColon = 186,
		// Token: 0x04000868 RID: 2152
		wdKeyEquals,
		// Token: 0x04000869 RID: 2153
		wdKeyComma,
		// Token: 0x0400086A RID: 2154
		wdKeyHyphen,
		// Token: 0x0400086B RID: 2155
		wdKeyPeriod,
		// Token: 0x0400086C RID: 2156
		wdKeySlash,
		// Token: 0x0400086D RID: 2157
		wdKeyBackSingleQuote,
		// Token: 0x0400086E RID: 2158
		wdKeyOpenSquareBrace = 219,
		// Token: 0x0400086F RID: 2159
		wdKeyBackSlash,
		// Token: 0x04000870 RID: 2160
		wdKeyCloseSquareBrace,
		// Token: 0x04000871 RID: 2161
		wdKeySingleQuote
	}
}
