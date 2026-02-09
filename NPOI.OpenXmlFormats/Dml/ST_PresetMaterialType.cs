using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000175 RID: 373
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_PresetMaterialType
	{
		// Token: 0x040007A1 RID: 1953
		legacyMatte,
		// Token: 0x040007A2 RID: 1954
		legacyPlastic,
		// Token: 0x040007A3 RID: 1955
		legacyMetal,
		// Token: 0x040007A4 RID: 1956
		legacyWireframe,
		// Token: 0x040007A5 RID: 1957
		matte,
		// Token: 0x040007A6 RID: 1958
		plastic,
		// Token: 0x040007A7 RID: 1959
		metal,
		// Token: 0x040007A8 RID: 1960
		warmMatte,
		// Token: 0x040007A9 RID: 1961
		translucentPowder,
		// Token: 0x040007AA RID: 1962
		powder,
		// Token: 0x040007AB RID: 1963
		dkEdge,
		// Token: 0x040007AC RID: 1964
		softEdge,
		// Token: 0x040007AD RID: 1965
		clear,
		// Token: 0x040007AE RID: 1966
		flat,
		// Token: 0x040007AF RID: 1967
		softmetal
	}
}
