using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000173 RID: 371
	[TypeLibType(16)]
	public enum XlChartType
	{
		// Token: 0x04000897 RID: 2199
		xlColumnClustered = 51,
		// Token: 0x04000898 RID: 2200
		xlColumnStacked,
		// Token: 0x04000899 RID: 2201
		xlColumnStacked100,
		// Token: 0x0400089A RID: 2202
		xl3DColumnClustered,
		// Token: 0x0400089B RID: 2203
		xl3DColumnStacked,
		// Token: 0x0400089C RID: 2204
		xl3DColumnStacked100,
		// Token: 0x0400089D RID: 2205
		xlBarClustered,
		// Token: 0x0400089E RID: 2206
		xlBarStacked,
		// Token: 0x0400089F RID: 2207
		xlBarStacked100,
		// Token: 0x040008A0 RID: 2208
		xl3DBarClustered,
		// Token: 0x040008A1 RID: 2209
		xl3DBarStacked,
		// Token: 0x040008A2 RID: 2210
		xl3DBarStacked100,
		// Token: 0x040008A3 RID: 2211
		xlLineStacked,
		// Token: 0x040008A4 RID: 2212
		xlLineStacked100,
		// Token: 0x040008A5 RID: 2213
		xlLineMarkers,
		// Token: 0x040008A6 RID: 2214
		xlLineMarkersStacked,
		// Token: 0x040008A7 RID: 2215
		xlLineMarkersStacked100,
		// Token: 0x040008A8 RID: 2216
		xlPieOfPie,
		// Token: 0x040008A9 RID: 2217
		xlPieExploded,
		// Token: 0x040008AA RID: 2218
		xl3DPieExploded,
		// Token: 0x040008AB RID: 2219
		xlBarOfPie,
		// Token: 0x040008AC RID: 2220
		xlXYScatterSmooth,
		// Token: 0x040008AD RID: 2221
		xlXYScatterSmoothNoMarkers,
		// Token: 0x040008AE RID: 2222
		xlXYScatterLines,
		// Token: 0x040008AF RID: 2223
		xlXYScatterLinesNoMarkers,
		// Token: 0x040008B0 RID: 2224
		xlAreaStacked,
		// Token: 0x040008B1 RID: 2225
		xlAreaStacked100,
		// Token: 0x040008B2 RID: 2226
		xl3DAreaStacked,
		// Token: 0x040008B3 RID: 2227
		xl3DAreaStacked100,
		// Token: 0x040008B4 RID: 2228
		xlDoughnutExploded,
		// Token: 0x040008B5 RID: 2229
		xlRadarMarkers,
		// Token: 0x040008B6 RID: 2230
		xlRadarFilled,
		// Token: 0x040008B7 RID: 2231
		xlSurface,
		// Token: 0x040008B8 RID: 2232
		xlSurfaceWireframe,
		// Token: 0x040008B9 RID: 2233
		xlSurfaceTopView,
		// Token: 0x040008BA RID: 2234
		xlSurfaceTopViewWireframe,
		// Token: 0x040008BB RID: 2235
		xlBubble = 15,
		// Token: 0x040008BC RID: 2236
		xlBubble3DEffect = 87,
		// Token: 0x040008BD RID: 2237
		xlStockHLC,
		// Token: 0x040008BE RID: 2238
		xlStockOHLC,
		// Token: 0x040008BF RID: 2239
		xlStockVHLC,
		// Token: 0x040008C0 RID: 2240
		xlStockVOHLC,
		// Token: 0x040008C1 RID: 2241
		xlCylinderColClustered,
		// Token: 0x040008C2 RID: 2242
		xlCylinderColStacked,
		// Token: 0x040008C3 RID: 2243
		xlCylinderColStacked100,
		// Token: 0x040008C4 RID: 2244
		xlCylinderBarClustered,
		// Token: 0x040008C5 RID: 2245
		xlCylinderBarStacked,
		// Token: 0x040008C6 RID: 2246
		xlCylinderBarStacked100,
		// Token: 0x040008C7 RID: 2247
		xlCylinderCol,
		// Token: 0x040008C8 RID: 2248
		xlConeColClustered,
		// Token: 0x040008C9 RID: 2249
		xlConeColStacked,
		// Token: 0x040008CA RID: 2250
		xlConeColStacked100,
		// Token: 0x040008CB RID: 2251
		xlConeBarClustered,
		// Token: 0x040008CC RID: 2252
		xlConeBarStacked,
		// Token: 0x040008CD RID: 2253
		xlConeBarStacked100,
		// Token: 0x040008CE RID: 2254
		xlConeCol,
		// Token: 0x040008CF RID: 2255
		xlPyramidColClustered,
		// Token: 0x040008D0 RID: 2256
		xlPyramidColStacked,
		// Token: 0x040008D1 RID: 2257
		xlPyramidColStacked100,
		// Token: 0x040008D2 RID: 2258
		xlPyramidBarClustered,
		// Token: 0x040008D3 RID: 2259
		xlPyramidBarStacked,
		// Token: 0x040008D4 RID: 2260
		xlPyramidBarStacked100,
		// Token: 0x040008D5 RID: 2261
		xlPyramidCol,
		// Token: 0x040008D6 RID: 2262
		xl3DColumn = -4100,
		// Token: 0x040008D7 RID: 2263
		xlLine = 4,
		// Token: 0x040008D8 RID: 2264
		xl3DLine = -4101,
		// Token: 0x040008D9 RID: 2265
		xl3DPie = -4102,
		// Token: 0x040008DA RID: 2266
		xlPie = 5,
		// Token: 0x040008DB RID: 2267
		xlXYScatter = -4169,
		// Token: 0x040008DC RID: 2268
		xl3DArea = -4098,
		// Token: 0x040008DD RID: 2269
		xlArea = 1,
		// Token: 0x040008DE RID: 2270
		xlDoughnut = -4120,
		// Token: 0x040008DF RID: 2271
		xlRadar = -4151,
		// Token: 0x040008E0 RID: 2272
		xlCombo = -4152,
		// Token: 0x040008E1 RID: 2273
		xlComboColumnClusteredLine = 113,
		// Token: 0x040008E2 RID: 2274
		xlComboColumnClusteredLineSecondaryAxis,
		// Token: 0x040008E3 RID: 2275
		xlComboAreaStackedColumnClustered,
		// Token: 0x040008E4 RID: 2276
		xlOtherCombinations,
		// Token: 0x040008E5 RID: 2277
		xlSuggestedChart = -2
	}
}
