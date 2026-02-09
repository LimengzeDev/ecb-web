using System;

namespace ThoughtWorks.QRCode.Geom
{
	// Token: 0x02000023 RID: 35
	public class SamplingGrid
	{
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000F108 File Offset: 0x0000E108
		public virtual int TotalWidth
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.grid.Length; i++)
				{
					num += this.grid[i][0].Width;
					if (i > 0)
					{
						num--;
					}
				}
				return num;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000F158 File Offset: 0x0000E158
		public virtual int TotalHeight
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.grid[0].Length; i++)
				{
					num += this.grid[0][i].Height;
					if (i > 0)
					{
						num--;
					}
				}
				return num;
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000F1AC File Offset: 0x0000E1AC
		public SamplingGrid(int sqrtNumArea)
		{
			this.grid = new SamplingGrid.AreaGrid[sqrtNumArea][];
			for (int i = 0; i < sqrtNumArea; i++)
			{
				this.grid[i] = new SamplingGrid.AreaGrid[sqrtNumArea];
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000F1EE File Offset: 0x0000E1EE
		public virtual void initGrid(int ax, int ay, int width, int height)
		{
			this.grid[ax][ay] = new SamplingGrid.AreaGrid(this, width, height);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000F204 File Offset: 0x0000E204
		public virtual void setXLine(int ax, int ay, int x, Line line)
		{
			this.grid[ax][ay].setXLine(x, line);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000F21A File Offset: 0x0000E21A
		public virtual void setYLine(int ax, int ay, int y, Line line)
		{
			this.grid[ax][ay].setYLine(y, line);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000F230 File Offset: 0x0000E230
		public virtual Line getXLine(int ax, int ay, int x)
		{
			return this.grid[ax][ay].getXLine(x);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000F254 File Offset: 0x0000E254
		public virtual Line getYLine(int ax, int ay, int y)
		{
			return this.grid[ax][ay].getYLine(y);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000F278 File Offset: 0x0000E278
		public virtual Line[] getXLines(int ax, int ay)
		{
			return this.grid[ax][ay].XLines;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000F29C File Offset: 0x0000E29C
		public virtual Line[] getYLines(int ax, int ay)
		{
			return this.grid[ax][ay].YLines;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000F2C0 File Offset: 0x0000E2C0
		public virtual int getWidth()
		{
			return this.grid[0].Length;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000F2DC File Offset: 0x0000E2DC
		public virtual int getHeight()
		{
			return this.grid.Length;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000F2F8 File Offset: 0x0000E2F8
		public virtual int getWidth(int ax, int ay)
		{
			return this.grid[ax][ay].Width;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000F31C File Offset: 0x0000E31C
		public virtual int getHeight(int ax, int ay)
		{
			return this.grid[ax][ay].Height;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000F340 File Offset: 0x0000E340
		public virtual int getX(int ax, int x)
		{
			int num = x;
			for (int i = 0; i < ax; i++)
			{
				num += this.grid[i][0].Width - 1;
			}
			return num;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000F37C File Offset: 0x0000E37C
		public virtual int getY(int ay, int y)
		{
			int num = y;
			for (int i = 0; i < ay; i++)
			{
				num += this.grid[0][i].Height - 1;
			}
			return num;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000F3B8 File Offset: 0x0000E3B8
		public virtual void adjust(Point adjust)
		{
			int x = adjust.X;
			int y = adjust.Y;
			for (int i = 0; i < this.grid[0].Length; i++)
			{
				for (int j = 0; j < this.grid.Length; j++)
				{
					for (int k = 0; k < this.grid[j][i].XLines.Length; k++)
					{
						this.grid[j][i].XLines[k].translate(x, y);
					}
					for (int l = 0; l < this.grid[j][i].YLines.Length; l++)
					{
						this.grid[j][i].YLines[l].translate(x, y);
					}
				}
			}
		}

		// Token: 0x04000081 RID: 129
		private SamplingGrid.AreaGrid[][] grid;

		// Token: 0x02000024 RID: 36
		private class AreaGrid
		{
			// Token: 0x06000204 RID: 516 RVA: 0x0000F498 File Offset: 0x0000E498
			private void InitBlock(SamplingGrid enclosingInstance)
			{
				this.enclosingInstance = enclosingInstance;
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x06000205 RID: 517 RVA: 0x0000F4A4 File Offset: 0x0000E4A4
			public virtual int Width
			{
				get
				{
					return this.xLine.Length;
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x06000206 RID: 518 RVA: 0x0000F4C0 File Offset: 0x0000E4C0
			public virtual int Height
			{
				get
				{
					return this.yLine.Length;
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x06000207 RID: 519 RVA: 0x0000F4DC File Offset: 0x0000E4DC
			public virtual Line[] XLines
			{
				get
				{
					return this.xLine;
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x06000208 RID: 520 RVA: 0x0000F4F4 File Offset: 0x0000E4F4
			public virtual Line[] YLines
			{
				get
				{
					return this.yLine;
				}
			}

			// Token: 0x17000121 RID: 289
			// (get) Token: 0x06000209 RID: 521 RVA: 0x0000F50C File Offset: 0x0000E50C
			public SamplingGrid Enclosing_Instance
			{
				get
				{
					return this.enclosingInstance;
				}
			}

			// Token: 0x0600020A RID: 522 RVA: 0x0000F524 File Offset: 0x0000E524
			public AreaGrid(SamplingGrid enclosingInstance, int width, int height)
			{
				this.InitBlock(enclosingInstance);
				this.xLine = new Line[width];
				this.yLine = new Line[height];
			}

			// Token: 0x0600020B RID: 523 RVA: 0x0000F550 File Offset: 0x0000E550
			public virtual Line getXLine(int x)
			{
				return this.xLine[x];
			}

			// Token: 0x0600020C RID: 524 RVA: 0x0000F56C File Offset: 0x0000E56C
			public virtual Line getYLine(int y)
			{
				return this.yLine[y];
			}

			// Token: 0x0600020D RID: 525 RVA: 0x0000F586 File Offset: 0x0000E586
			public virtual void setXLine(int x, Line line)
			{
				this.xLine[x] = line;
			}

			// Token: 0x0600020E RID: 526 RVA: 0x0000F592 File Offset: 0x0000E592
			public virtual void setYLine(int y, Line line)
			{
				this.yLine[y] = line;
			}

			// Token: 0x04000082 RID: 130
			private SamplingGrid enclosingInstance;

			// Token: 0x04000083 RID: 131
			private Line[] xLine;

			// Token: 0x04000084 RID: 132
			private Line[] yLine;
		}
	}
}
