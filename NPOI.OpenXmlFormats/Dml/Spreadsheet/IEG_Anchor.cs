using System;
using System.IO;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000429 RID: 1065
	public interface IEG_Anchor
	{
		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060029C9 RID: 10697
		// (set) Token: 0x060029CA RID: 10698
		CT_Shape sp { get; set; }

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x060029CB RID: 10699
		// (set) Token: 0x060029CC RID: 10700
		CT_Connector connector { get; set; }

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x060029CD RID: 10701
		// (set) Token: 0x060029CE RID: 10702
		CT_GraphicalObjectFrame graphicFrame { get; set; }

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x060029CF RID: 10703
		// (set) Token: 0x060029D0 RID: 10704
		CT_Picture picture { get; set; }

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x060029D1 RID: 10705
		// (set) Token: 0x060029D2 RID: 10706
		CT_GroupShape groupShape { get; set; }

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x060029D3 RID: 10707
		// (set) Token: 0x060029D4 RID: 10708
		CT_AnchorClientData clientData { get; set; }

		// Token: 0x060029D5 RID: 10709
		void Write(StreamWriter sw);
	}
}
