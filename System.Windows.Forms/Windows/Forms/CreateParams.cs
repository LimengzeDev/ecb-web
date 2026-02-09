using System;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x02000164 RID: 356
	public class CreateParams
	{
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00039471 File Offset: 0x00037671
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x00039479 File Offset: 0x00037679
		public string ClassName
		{
			get
			{
				return this.className;
			}
			set
			{
				this.className = value;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x00039482 File Offset: 0x00037682
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x0003948A File Offset: 0x0003768A
		public string Caption
		{
			get
			{
				return this.caption;
			}
			set
			{
				this.caption = value;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00039493 File Offset: 0x00037693
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x0003949B File Offset: 0x0003769B
		public int Style
		{
			get
			{
				return this.style;
			}
			set
			{
				this.style = value;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x000394A4 File Offset: 0x000376A4
		// (set) Token: 0x06001043 RID: 4163 RVA: 0x000394AC File Offset: 0x000376AC
		public int ExStyle
		{
			get
			{
				return this.exStyle;
			}
			set
			{
				this.exStyle = value;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x000394B5 File Offset: 0x000376B5
		// (set) Token: 0x06001045 RID: 4165 RVA: 0x000394BD File Offset: 0x000376BD
		public int ClassStyle
		{
			get
			{
				return this.classStyle;
			}
			set
			{
				this.classStyle = value;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x000394C6 File Offset: 0x000376C6
		// (set) Token: 0x06001047 RID: 4167 RVA: 0x000394CE File Offset: 0x000376CE
		public int X
		{
			get
			{
				return this.x;
			}
			set
			{
				this.x = value;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x000394D7 File Offset: 0x000376D7
		// (set) Token: 0x06001049 RID: 4169 RVA: 0x000394DF File Offset: 0x000376DF
		public int Y
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x000394E8 File Offset: 0x000376E8
		// (set) Token: 0x0600104B RID: 4171 RVA: 0x000394F0 File Offset: 0x000376F0
		public int Width
		{
			get
			{
				return this.width;
			}
			set
			{
				this.width = value;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x000394F9 File Offset: 0x000376F9
		// (set) Token: 0x0600104D RID: 4173 RVA: 0x00039501 File Offset: 0x00037701
		public int Height
		{
			get
			{
				return this.height;
			}
			set
			{
				this.height = value;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0003950A File Offset: 0x0003770A
		// (set) Token: 0x0600104F RID: 4175 RVA: 0x00039512 File Offset: 0x00037712
		public IntPtr Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0003951B File Offset: 0x0003771B
		// (set) Token: 0x06001051 RID: 4177 RVA: 0x00039523 File Offset: 0x00037723
		public object Param
		{
			get
			{
				return this.param;
			}
			set
			{
				this.param = value;
			}
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0003952C File Offset: 0x0003772C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("CreateParams {'");
			stringBuilder.Append(this.className);
			stringBuilder.Append("', '");
			stringBuilder.Append(this.caption);
			stringBuilder.Append("', 0x");
			stringBuilder.Append(Convert.ToString(this.style, 16));
			stringBuilder.Append(", 0x");
			stringBuilder.Append(Convert.ToString(this.exStyle, 16));
			stringBuilder.Append(", {");
			stringBuilder.Append(this.x);
			stringBuilder.Append(", ");
			stringBuilder.Append(this.y);
			stringBuilder.Append(", ");
			stringBuilder.Append(this.width);
			stringBuilder.Append(", ");
			stringBuilder.Append(this.height);
			stringBuilder.Append("}");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x04000882 RID: 2178
		private string className;

		// Token: 0x04000883 RID: 2179
		private string caption;

		// Token: 0x04000884 RID: 2180
		private int style;

		// Token: 0x04000885 RID: 2181
		private int exStyle;

		// Token: 0x04000886 RID: 2182
		private int classStyle;

		// Token: 0x04000887 RID: 2183
		private int x;

		// Token: 0x04000888 RID: 2184
		private int y;

		// Token: 0x04000889 RID: 2185
		private int width;

		// Token: 0x0400088A RID: 2186
		private int height;

		// Token: 0x0400088B RID: 2187
		private IntPtr parent;

		// Token: 0x0400088C RID: 2188
		private object param;
	}
}
