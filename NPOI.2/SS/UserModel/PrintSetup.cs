using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200000E RID: 14
	public interface PrintSetup
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003D RID: 61
		// (set) Token: 0x0600003E RID: 62
		short PaperSize { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003F RID: 63
		// (set) Token: 0x06000040 RID: 64
		short Scale { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000041 RID: 65
		// (set) Token: 0x06000042 RID: 66
		short PageStart { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000043 RID: 67
		// (set) Token: 0x06000044 RID: 68
		short FitWidth { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000045 RID: 69
		// (set) Token: 0x06000046 RID: 70
		short FitHeight { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000047 RID: 71
		// (set) Token: 0x06000048 RID: 72
		bool LeftToRight { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000049 RID: 73
		// (set) Token: 0x0600004A RID: 74
		bool Landscape { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004B RID: 75
		// (set) Token: 0x0600004C RID: 76
		bool ValidSettings { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004D RID: 77
		// (set) Token: 0x0600004E RID: 78
		bool NoColor { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004F RID: 79
		// (set) Token: 0x06000050 RID: 80
		bool Draft { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000051 RID: 81
		// (set) Token: 0x06000052 RID: 82
		bool Notes { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000053 RID: 83
		// (set) Token: 0x06000054 RID: 84
		bool NoOrientation { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000055 RID: 85
		// (set) Token: 0x06000056 RID: 86
		bool UsePage { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000057 RID: 87
		// (set) Token: 0x06000058 RID: 88
		short HResolution { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000059 RID: 89
		// (set) Token: 0x0600005A RID: 90
		short VResolution { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005B RID: 91
		// (set) Token: 0x0600005C RID: 92
		double HeaderMargin { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600005D RID: 93
		// (set) Token: 0x0600005E RID: 94
		double FooterMargin { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600005F RID: 95
		// (set) Token: 0x06000060 RID: 96
		short Copies { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000061 RID: 97
		// (set) Token: 0x06000062 RID: 98
		bool EndNote { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000063 RID: 99
		// (set) Token: 0x06000064 RID: 100
		DisplayCellErrorType CellError { get; set; }
	}
}
