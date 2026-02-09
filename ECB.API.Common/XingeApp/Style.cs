using System;

namespace XingeApp
{
	// Token: 0x02000005 RID: 5
	public class Style
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00002DFC File Offset: 0x00000FFC
		public Style(int builderId)
		{
			this.m_builderId = builderId;
			this.m_ring = 1;
			this.m_vibrate = 1;
			this.m_clearable = 1;
			this.m_nId = 0;
			this.m_lights = 1;
			this.m_iconType = 0;
			this.m_styleId = 1;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002E4C File Offset: 0x0000104C
		public Style(int builderId, int ring, int vibrate, int clearable, int nId, int lights, int iconType, int styleId)
		{
			this.m_builderId = builderId;
			this.m_ring = ring;
			this.m_vibrate = vibrate;
			this.m_clearable = clearable;
			this.m_nId = nId;
			this.m_lights = lights;
			this.m_iconType = iconType;
			this.m_styleId = styleId;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002E9E File Offset: 0x0000109E
		public Style(int builderId, int ring, int vibrate, int clearable, int nId)
		{
			this.m_builderId = builderId;
			this.m_ring = ring;
			this.m_vibrate = vibrate;
			this.m_clearable = clearable;
			this.m_nId = nId;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002ED0 File Offset: 0x000010D0
		public int getBuilderId()
		{
			return this.m_builderId;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002EE8 File Offset: 0x000010E8
		public int getRing()
		{
			return this.m_ring;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002F00 File Offset: 0x00001100
		public void setRing(int ring)
		{
			this.m_ring = ring;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002F0C File Offset: 0x0000110C
		public int getVibrate()
		{
			return this.m_vibrate;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002F24 File Offset: 0x00001124
		public int getClearable()
		{
			return this.m_clearable;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002F3C File Offset: 0x0000113C
		public int getNId()
		{
			return this.m_nId;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002F54 File Offset: 0x00001154
		public int getLights()
		{
			return this.m_lights;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002F6C File Offset: 0x0000116C
		public int getIconType()
		{
			return this.m_iconType;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002F84 File Offset: 0x00001184
		public int getStyleId()
		{
			return this.m_styleId;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002F9C File Offset: 0x0000119C
		public string getRingRaw()
		{
			return this.m_ringRaw;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002FB4 File Offset: 0x000011B4
		public void setRingRaw(string ringRaw)
		{
			this.m_ringRaw = ringRaw;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002FC0 File Offset: 0x000011C0
		public string getIconRes()
		{
			return this.m_iconRes;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002FD8 File Offset: 0x000011D8
		public string getSmallIcon()
		{
			return this.m_smallIcon;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002FF0 File Offset: 0x000011F0
		public bool isValid()
		{
			bool flag = this.m_ring < 0 || this.m_ring > 1;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = this.m_vibrate < 0 || this.m_vibrate > 1;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = this.m_clearable < 0 || this.m_clearable > 1;
					if (flag3)
					{
						result = false;
					}
					else
					{
						bool flag4 = this.m_lights < 0 || this.m_lights > 1;
						if (flag4)
						{
							result = false;
						}
						else
						{
							bool flag5 = this.m_iconType < 0 || this.m_iconType > 1;
							if (flag5)
							{
								result = false;
							}
							else
							{
								bool flag6 = this.m_styleId < 0 || this.m_styleId > 1;
								result = !flag6;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x04000028 RID: 40
		private int m_builderId;

		// Token: 0x04000029 RID: 41
		private int m_ring;

		// Token: 0x0400002A RID: 42
		private int m_vibrate;

		// Token: 0x0400002B RID: 43
		private int m_clearable;

		// Token: 0x0400002C RID: 44
		private int m_nId;

		// Token: 0x0400002D RID: 45
		private int m_lights;

		// Token: 0x0400002E RID: 46
		private int m_iconType;

		// Token: 0x0400002F RID: 47
		private int m_styleId;

		// Token: 0x04000030 RID: 48
		private string m_ringRaw;

		// Token: 0x04000031 RID: 49
		private string m_iconRes;

		// Token: 0x04000032 RID: 50
		private string m_smallIcon;
	}
}
