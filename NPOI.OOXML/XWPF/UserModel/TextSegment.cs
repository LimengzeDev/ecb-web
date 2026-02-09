using System;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000B3 RID: 179
	public class TextSegment
	{
		// Token: 0x0600094A RID: 2378 RVA: 0x00024113 File Offset: 0x00022313
		public TextSegment()
		{
			this.beginPos = new PositionInParagraph();
			this.endPos = new PositionInParagraph();
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00024134 File Offset: 0x00022334
		public TextSegment(int beginRun, int endRun, int beginText, int endText, int beginChar, int endChar)
		{
			PositionInParagraph positionInParagraph = new PositionInParagraph(beginRun, beginText, beginChar);
			PositionInParagraph positionInParagraph2 = new PositionInParagraph(endRun, endText, endChar);
			this.beginPos = positionInParagraph;
			this.endPos = positionInParagraph2;
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002416A File Offset: 0x0002236A
		public TextSegment(PositionInParagraph beginPos, PositionInParagraph endPos)
		{
			this.beginPos = beginPos;
			this.endPos = endPos;
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x00024180 File Offset: 0x00022380
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x00024188 File Offset: 0x00022388
		public PositionInParagraph BeginPos
		{
			get
			{
				return this.beginPos;
			}
			set
			{
				this.beginPos = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00024191 File Offset: 0x00022391
		public PositionInParagraph EndPos
		{
			get
			{
				return this.endPos;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00024199 File Offset: 0x00022399
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x000241A6 File Offset: 0x000223A6
		public int BeginRun
		{
			get
			{
				return this.beginPos.Run;
			}
			set
			{
				this.beginPos.Run = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x000241B4 File Offset: 0x000223B4
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x000241C1 File Offset: 0x000223C1
		public int BeginText
		{
			get
			{
				return this.beginPos.Text;
			}
			set
			{
				this.beginPos.Text = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x000241CF File Offset: 0x000223CF
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x000241DC File Offset: 0x000223DC
		public int BeginChar
		{
			get
			{
				return this.beginPos.Char;
			}
			set
			{
				this.beginPos.Char = value;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x000241EA File Offset: 0x000223EA
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x000241F7 File Offset: 0x000223F7
		public int EndRun
		{
			get
			{
				return this.endPos.Run;
			}
			set
			{
				this.endPos.Run = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x00024205 File Offset: 0x00022405
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x00024212 File Offset: 0x00022412
		public int EndText
		{
			get
			{
				return this.endPos.Text;
			}
			set
			{
				this.endPos.Text = value;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x00024220 File Offset: 0x00022420
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x0002422D File Offset: 0x0002242D
		public int EndChar
		{
			get
			{
				return this.endPos.Char;
			}
			set
			{
				this.endPos.Char = value;
			}
		}

		// Token: 0x04000314 RID: 788
		private PositionInParagraph beginPos;

		// Token: 0x04000315 RID: 789
		private PositionInParagraph endPos;
	}
}
