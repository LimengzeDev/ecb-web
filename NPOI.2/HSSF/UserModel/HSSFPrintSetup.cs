using System;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200000F RID: 15
	public class HSSFPrintSetup : PrintSetup
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00002C91 File Offset: 0x00000E91
		public HSSFPrintSetup(PrintSetupRecord printSetupRecord)
		{
			this.printSetupRecord = printSetupRecord;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002CA0 File Offset: 0x00000EA0
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00002CAD File Offset: 0x00000EAD
		public short PaperSize
		{
			get
			{
				return this.printSetupRecord.PaperSize;
			}
			set
			{
				this.printSetupRecord.PaperSize = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002CBB File Offset: 0x00000EBB
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002CC8 File Offset: 0x00000EC8
		public short Scale
		{
			get
			{
				return this.printSetupRecord.Scale;
			}
			set
			{
				this.printSetupRecord.Scale = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002CD6 File Offset: 0x00000ED6
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00002CE3 File Offset: 0x00000EE3
		public short PageStart
		{
			get
			{
				return this.printSetupRecord.PageStart;
			}
			set
			{
				this.printSetupRecord.PageStart = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002CF1 File Offset: 0x00000EF1
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00002CFE File Offset: 0x00000EFE
		public short FitWidth
		{
			get
			{
				return this.printSetupRecord.FitWidth;
			}
			set
			{
				this.printSetupRecord.FitWidth = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002D0C File Offset: 0x00000F0C
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00002D19 File Offset: 0x00000F19
		public short FitHeight
		{
			get
			{
				return this.printSetupRecord.FitHeight;
			}
			set
			{
				this.printSetupRecord.FitHeight = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002D27 File Offset: 0x00000F27
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002D34 File Offset: 0x00000F34
		public short Options
		{
			get
			{
				return this.printSetupRecord.Options;
			}
			set
			{
				this.printSetupRecord.Options = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002D42 File Offset: 0x00000F42
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002D4F File Offset: 0x00000F4F
		public bool LeftToRight
		{
			get
			{
				return this.printSetupRecord.LeftToRight;
			}
			set
			{
				this.printSetupRecord.LeftToRight = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002D5D File Offset: 0x00000F5D
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002D6D File Offset: 0x00000F6D
		public bool Landscape
		{
			get
			{
				return !this.printSetupRecord.Landscape;
			}
			set
			{
				this.printSetupRecord.Landscape = !value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002D7E File Offset: 0x00000F7E
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002D8B File Offset: 0x00000F8B
		public bool ValidSettings
		{
			get
			{
				return this.printSetupRecord.ValidSettings;
			}
			set
			{
				this.printSetupRecord.ValidSettings = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002D99 File Offset: 0x00000F99
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002DA6 File Offset: 0x00000FA6
		public bool NoColor
		{
			get
			{
				return this.printSetupRecord.NoColor;
			}
			set
			{
				this.printSetupRecord.NoColor = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002DB4 File Offset: 0x00000FB4
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00002DC1 File Offset: 0x00000FC1
		public bool EndNote
		{
			get
			{
				return this.printSetupRecord.EndNote;
			}
			set
			{
				this.printSetupRecord.EndNote = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002DCF File Offset: 0x00000FCF
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00002DDC File Offset: 0x00000FDC
		public DisplayCellErrorType CellError
		{
			get
			{
				return (DisplayCellErrorType)this.printSetupRecord.CellError;
			}
			set
			{
				this.printSetupRecord.CellError = (short)value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002DEA File Offset: 0x00000FEA
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002DF7 File Offset: 0x00000FF7
		public bool Draft
		{
			get
			{
				return this.printSetupRecord.Draft;
			}
			set
			{
				this.printSetupRecord.Draft = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002E05 File Offset: 0x00001005
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002E12 File Offset: 0x00001012
		public bool Notes
		{
			get
			{
				return this.printSetupRecord.Notes;
			}
			set
			{
				this.printSetupRecord.Notes = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002E20 File Offset: 0x00001020
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002E2D File Offset: 0x0000102D
		public bool NoOrientation
		{
			get
			{
				return this.printSetupRecord.NoOrientation;
			}
			set
			{
				this.printSetupRecord.NoOrientation = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00002E3B File Offset: 0x0000103B
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002E48 File Offset: 0x00001048
		public bool UsePage
		{
			get
			{
				return this.printSetupRecord.UsePage;
			}
			set
			{
				this.printSetupRecord.UsePage = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002E56 File Offset: 0x00001056
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002E63 File Offset: 0x00001063
		public short HResolution
		{
			get
			{
				return this.printSetupRecord.HResolution;
			}
			set
			{
				this.printSetupRecord.HResolution = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00002E71 File Offset: 0x00001071
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00002E7E File Offset: 0x0000107E
		public short VResolution
		{
			get
			{
				return this.printSetupRecord.VResolution;
			}
			set
			{
				this.printSetupRecord.VResolution = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002E8C File Offset: 0x0000108C
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00002E99 File Offset: 0x00001099
		public double HeaderMargin
		{
			get
			{
				return this.printSetupRecord.HeaderMargin;
			}
			set
			{
				this.printSetupRecord.HeaderMargin = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002EA7 File Offset: 0x000010A7
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00002EB4 File Offset: 0x000010B4
		public double FooterMargin
		{
			get
			{
				return this.printSetupRecord.FooterMargin;
			}
			set
			{
				this.printSetupRecord.FooterMargin = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002EC2 File Offset: 0x000010C2
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002ECF File Offset: 0x000010CF
		public short Copies
		{
			get
			{
				return this.printSetupRecord.Copies;
			}
			set
			{
				this.printSetupRecord.Copies = value;
			}
		}

		// Token: 0x04000080 RID: 128
		private PrintSetupRecord printSetupRecord;
	}
}
