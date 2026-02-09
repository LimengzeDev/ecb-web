using System;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000008 RID: 8
	public class EscherColorRef
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002C5F File Offset: 0x00000E5F
		public EscherColorRef(int colorRef)
		{
			this.colorRef = colorRef;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002C78 File Offset: 0x00000E78
		public EscherColorRef(byte[] source, int start, int len)
		{
			int num = start;
			if (len == 6)
			{
				this.opid = LittleEndian.GetUShort(source, num);
				num += 2;
			}
			this.colorRef = LittleEndian.GetInt(source, num);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002CB6 File Offset: 0x00000EB6
		public bool HasSysIndexFlag()
		{
			return EscherColorRef.FLAG_SYS_INDEX.IsSet(this.colorRef);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002CC8 File Offset: 0x00000EC8
		public void SetSysIndexFlag(bool flag)
		{
			EscherColorRef.FLAG_SYS_INDEX.SetBoolean(this.colorRef, flag);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002CDC File Offset: 0x00000EDC
		public bool HasSchemeIndexFlag()
		{
			return EscherColorRef.FLAG_SCHEME_INDEX.IsSet(this.colorRef);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002CEE File Offset: 0x00000EEE
		public void SetSchemeIndexFlag(bool flag)
		{
			EscherColorRef.FLAG_SCHEME_INDEX.SetBoolean(this.colorRef, flag);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002D02 File Offset: 0x00000F02
		public bool HasSystemRGBFlag()
		{
			return EscherColorRef.FLAG_SYSTEM_RGB.IsSet(this.colorRef);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002D14 File Offset: 0x00000F14
		public void SetSystemRGBFlag(bool flag)
		{
			EscherColorRef.FLAG_SYSTEM_RGB.SetBoolean(this.colorRef, flag);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002D28 File Offset: 0x00000F28
		public bool HasPaletteRGBFlag()
		{
			return EscherColorRef.FLAG_PALETTE_RGB.IsSet(this.colorRef);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002D3A File Offset: 0x00000F3A
		public void SetPaletteRGBFlag(bool flag)
		{
			EscherColorRef.FLAG_PALETTE_RGB.SetBoolean(this.colorRef, flag);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002D4E File Offset: 0x00000F4E
		public bool HasPaletteIndexFlag()
		{
			return EscherColorRef.FLAG_PALETTE_INDEX.IsSet(this.colorRef);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002D60 File Offset: 0x00000F60
		public void SetPaletteIndexFlag(bool flag)
		{
			EscherColorRef.FLAG_PALETTE_INDEX.SetBoolean(this.colorRef, flag);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002D74 File Offset: 0x00000F74
		public int[] GetRGB()
		{
			return new int[]
			{
				EscherColorRef.FLAG_RED.GetValue(this.colorRef),
				EscherColorRef.FLAG_GREEN.GetValue(this.colorRef),
				EscherColorRef.FLAG_BLUE.GetValue(this.colorRef)
			};
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002DC4 File Offset: 0x00000FC4
		public SysIndexSource GetSysIndexSource()
		{
			if (!this.HasSysIndexFlag())
			{
				return null;
			}
			int value = EscherColorRef.FLAG_RED.GetValue(this.colorRef);
			foreach (SysIndexSource sysIndexSource in SysIndexSource.Values())
			{
				if (sysIndexSource.value == value)
				{
					return sysIndexSource;
				}
			}
			return null;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002E1C File Offset: 0x0000101C
		public SysIndexProcedure GetSysIndexProcedure()
		{
			if (!this.HasSysIndexFlag())
			{
				return null;
			}
			int value = EscherColorRef.FLAG_RED.GetValue(this.colorRef);
			foreach (SysIndexProcedure sysIndexProcedure in SysIndexProcedure.Values())
			{
				if (sysIndexProcedure != SysIndexProcedure.INVERT_AFTER && sysIndexProcedure != SysIndexProcedure.INVERT_HIGHBIT_AFTER && sysIndexProcedure.mask.IsSet(value))
				{
					return sysIndexProcedure;
				}
			}
			return null;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002E88 File Offset: 0x00001088
		public int GetSysIndexInvert()
		{
			if (!this.HasSysIndexFlag())
			{
				return 0;
			}
			int value = EscherColorRef.FLAG_GREEN.GetValue(this.colorRef);
			if (SysIndexProcedure.INVERT_AFTER.mask.IsSet(value))
			{
				return 1;
			}
			if (SysIndexProcedure.INVERT_HIGHBIT_AFTER.mask.IsSet(value))
			{
				return 2;
			}
			return 0;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002ED9 File Offset: 0x000010D9
		public int GetSchemeIndex()
		{
			if (!this.HasSchemeIndexFlag())
			{
				return -1;
			}
			return EscherColorRef.FLAG_RED.GetValue(this.colorRef);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002EF5 File Offset: 0x000010F5
		public int GetPaletteIndex()
		{
			if (!this.HasPaletteIndexFlag())
			{
				return -1;
			}
			return EscherColorRef.FLAG_GREEN.GetValue(this.colorRef) << 8 & EscherColorRef.FLAG_RED.GetValue(this.colorRef);
		}

		// Token: 0x0400001B RID: 27
		private int opid = -1;

		// Token: 0x0400001C RID: 28
		private int colorRef;

		// Token: 0x0400001D RID: 29
		private static BitField FLAG_SYS_INDEX = new BitField(268435456);

		// Token: 0x0400001E RID: 30
		private static BitField FLAG_SCHEME_INDEX = new BitField(134217728);

		// Token: 0x0400001F RID: 31
		private static BitField FLAG_SYSTEM_RGB = new BitField(67108864);

		// Token: 0x04000020 RID: 32
		private static BitField FLAG_PALETTE_RGB = new BitField(33554432);

		// Token: 0x04000021 RID: 33
		private static BitField FLAG_PALETTE_INDEX = new BitField(16777216);

		// Token: 0x04000022 RID: 34
		private static BitField FLAG_BLUE = new BitField(16711680);

		// Token: 0x04000023 RID: 35
		private static BitField FLAG_GREEN = new BitField(65280);

		// Token: 0x04000024 RID: 36
		private static BitField FLAG_RED = new BitField(255);
	}
}
