using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003CC RID: 972
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_SystemColorVal
	{
		// Token: 0x040017B3 RID: 6067
		scrollBar,
		// Token: 0x040017B4 RID: 6068
		background,
		// Token: 0x040017B5 RID: 6069
		activeCaption,
		// Token: 0x040017B6 RID: 6070
		inactiveCaption,
		// Token: 0x040017B7 RID: 6071
		menu,
		// Token: 0x040017B8 RID: 6072
		window,
		// Token: 0x040017B9 RID: 6073
		windowFrame,
		// Token: 0x040017BA RID: 6074
		menuText,
		// Token: 0x040017BB RID: 6075
		windowText,
		// Token: 0x040017BC RID: 6076
		captionText,
		// Token: 0x040017BD RID: 6077
		activeBorder,
		// Token: 0x040017BE RID: 6078
		inactiveBorder,
		// Token: 0x040017BF RID: 6079
		appWorkspace,
		// Token: 0x040017C0 RID: 6080
		highlight,
		// Token: 0x040017C1 RID: 6081
		highlightText,
		// Token: 0x040017C2 RID: 6082
		btnFace,
		// Token: 0x040017C3 RID: 6083
		btnShadow,
		// Token: 0x040017C4 RID: 6084
		grayText,
		// Token: 0x040017C5 RID: 6085
		btnText,
		// Token: 0x040017C6 RID: 6086
		inactiveCaptionText,
		// Token: 0x040017C7 RID: 6087
		btnHighlight,
		// Token: 0x040017C8 RID: 6088
		[XmlEnum("3dDkShadow")]
		Item3dDkShadow,
		// Token: 0x040017C9 RID: 6089
		[XmlEnum("3dLight")]
		Item3dLight,
		// Token: 0x040017CA RID: 6090
		infoText,
		// Token: 0x040017CB RID: 6091
		infoBk,
		// Token: 0x040017CC RID: 6092
		hotLight,
		// Token: 0x040017CD RID: 6093
		gradientActiveCaption,
		// Token: 0x040017CE RID: 6094
		gradientInactiveCaption,
		// Token: 0x040017CF RID: 6095
		menuHighlight,
		// Token: 0x040017D0 RID: 6096
		menuBar
	}
}
