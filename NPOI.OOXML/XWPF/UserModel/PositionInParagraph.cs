using System;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000B1 RID: 177
	public class PositionInParagraph
	{
		// Token: 0x06000942 RID: 2370 RVA: 0x000240BB File Offset: 0x000222BB
		public PositionInParagraph()
		{
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000240C3 File Offset: 0x000222C3
		public PositionInParagraph(int posRun, int posText, int posChar)
		{
			this.posRun = posRun;
			this.posChar = posChar;
			this.posText = posText;
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x000240E0 File Offset: 0x000222E0
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x000240E8 File Offset: 0x000222E8
		public int Run
		{
			get
			{
				return this.posRun;
			}
			set
			{
				this.posRun = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x000240F1 File Offset: 0x000222F1
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x000240F9 File Offset: 0x000222F9
		public int Text
		{
			get
			{
				return this.posText;
			}
			set
			{
				this.posText = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x00024102 File Offset: 0x00022302
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x0002410A File Offset: 0x0002230A
		public int Char
		{
			get
			{
				return this.posChar;
			}
			set
			{
				this.posChar = value;
			}
		}

		// Token: 0x0400030B RID: 779
		private int posRun;

		// Token: 0x0400030C RID: 780
		private int posText;

		// Token: 0x0400030D RID: 781
		private int posChar;
	}
}
