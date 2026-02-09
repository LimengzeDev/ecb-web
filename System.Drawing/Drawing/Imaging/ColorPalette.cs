using System;
using System.Runtime.InteropServices;

namespace System.Drawing.Imaging
{
	// Token: 0x02000094 RID: 148
	public sealed class ColorPalette
	{
		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00022B21 File Offset: 0x00020D21
		public int Flags
		{
			get
			{
				return this.flags;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x00022B29 File Offset: 0x00020D29
		public Color[] Entries
		{
			get
			{
				return this.entries;
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00022B31 File Offset: 0x00020D31
		internal ColorPalette(int count)
		{
			this.entries = new Color[count];
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00022B45 File Offset: 0x00020D45
		internal ColorPalette()
		{
			this.entries = new Color[1];
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00022B5C File Offset: 0x00020D5C
		internal void ConvertFromMemory(IntPtr memory)
		{
			this.flags = Marshal.ReadInt32(memory);
			int num = Marshal.ReadInt32((IntPtr)((long)memory + 4L));
			this.entries = new Color[num];
			for (int i = 0; i < num; i++)
			{
				int argb = Marshal.ReadInt32((IntPtr)((long)memory + 8L + (long)(i * 4)));
				this.entries[i] = Color.FromArgb(argb);
			}
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00022BCC File Offset: 0x00020DCC
		internal IntPtr ConvertToMemory()
		{
			int num = this.entries.Length;
			IntPtr intPtr;
			checked
			{
				intPtr = Marshal.AllocHGlobal(4 * (2 + num));
				Marshal.WriteInt32(intPtr, 0, this.flags);
				Marshal.WriteInt32((IntPtr)((long)intPtr + 4L), 0, num);
			}
			for (int i = 0; i < num; i++)
			{
				Marshal.WriteInt32((IntPtr)((long)intPtr + (long)(4 * (i + 2))), 0, this.entries[i].ToArgb());
			}
			return intPtr;
		}

		// Token: 0x0400076D RID: 1901
		private int flags;

		// Token: 0x0400076E RID: 1902
		private Color[] entries;
	}
}
