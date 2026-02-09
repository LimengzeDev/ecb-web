using System;
using System.ComponentModel;

namespace System.Text.RegularExpressions
{
	// Token: 0x020006A3 RID: 1699
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class RegexRunner
	{
		// Token: 0x06003F8E RID: 16270 RVA: 0x0010AB20 File Offset: 0x00108D20
		protected internal RegexRunner()
		{
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x0010AB28 File Offset: 0x00108D28
		protected internal Match Scan(Regex regex, string text, int textbeg, int textend, int textstart, int prevlen, bool quick)
		{
			return this.Scan(regex, text, textbeg, textend, textstart, prevlen, quick, regex.MatchTimeout);
		}

		// Token: 0x06003F90 RID: 16272 RVA: 0x0010AB4C File Offset: 0x00108D4C
		protected internal Match Scan(Regex regex, string text, int textbeg, int textend, int textstart, int prevlen, bool quick, TimeSpan timeout)
		{
			bool flag = false;
			Regex.ValidateMatchTimeout(timeout);
			this.ignoreTimeout = (Regex.InfiniteMatchTimeout == timeout);
			this.timeout = (this.ignoreTimeout ? ((int)Regex.InfiniteMatchTimeout.TotalMilliseconds) : ((int)(timeout.TotalMilliseconds + 0.5)));
			this.runregex = regex;
			this.runtext = text;
			this.runtextbeg = textbeg;
			this.runtextend = textend;
			this.runtextstart = textstart;
			int num = this.runregex.RightToLeft ? -1 : 1;
			int num2 = this.runregex.RightToLeft ? this.runtextbeg : this.runtextend;
			this.runtextpos = textstart;
			if (prevlen == 0)
			{
				if (this.runtextpos == num2)
				{
					return Match.Empty;
				}
				this.runtextpos += num;
			}
			this.StartTimeoutWatch();
			for (;;)
			{
				if (this.FindFirstChar())
				{
					this.CheckTimeout();
					if (!flag)
					{
						this.InitMatch();
						flag = true;
					}
					this.Go();
					if (this.runmatch._matchcount[0] > 0)
					{
						break;
					}
					this.runtrackpos = this.runtrack.Length;
					this.runstackpos = this.runstack.Length;
					this.runcrawlpos = this.runcrawl.Length;
				}
				if (this.runtextpos == num2)
				{
					goto Block_9;
				}
				this.runtextpos += num;
			}
			return this.TidyMatch(quick);
			Block_9:
			this.TidyMatch(true);
			return Match.Empty;
		}

		// Token: 0x06003F91 RID: 16273 RVA: 0x0010ACB1 File Offset: 0x00108EB1
		private void StartTimeoutWatch()
		{
			if (this.ignoreTimeout)
			{
				return;
			}
			this.timeoutChecksToSkip = 1000;
			this.timeoutOccursAt = Environment.TickCount + this.timeout;
		}

		// Token: 0x06003F92 RID: 16274 RVA: 0x0010ACDC File Offset: 0x00108EDC
		protected void CheckTimeout()
		{
			if (this.ignoreTimeout)
			{
				return;
			}
			int num = this.timeoutChecksToSkip - 1;
			this.timeoutChecksToSkip = num;
			if (num != 0)
			{
				return;
			}
			this.timeoutChecksToSkip = 1000;
			this.DoCheckTimeout();
		}

		// Token: 0x06003F93 RID: 16275 RVA: 0x0010AD18 File Offset: 0x00108F18
		private void DoCheckTimeout()
		{
			int tickCount = Environment.TickCount;
			if (tickCount < this.timeoutOccursAt)
			{
				return;
			}
			if (0 > this.timeoutOccursAt && 0 < tickCount)
			{
				return;
			}
			throw new RegexMatchTimeoutException(this.runtext, this.runregex.pattern, TimeSpan.FromMilliseconds((double)this.timeout));
		}

		// Token: 0x06003F94 RID: 16276
		protected abstract void Go();

		// Token: 0x06003F95 RID: 16277
		protected abstract bool FindFirstChar();

		// Token: 0x06003F96 RID: 16278
		protected abstract void InitTrackCount();

		// Token: 0x06003F97 RID: 16279 RVA: 0x0010AD68 File Offset: 0x00108F68
		private void InitMatch()
		{
			if (this.runmatch == null)
			{
				if (this.runregex.caps != null)
				{
					this.runmatch = new MatchSparse(this.runregex, this.runregex.caps, this.runregex.capsize, this.runtext, this.runtextbeg, this.runtextend - this.runtextbeg, this.runtextstart);
				}
				else
				{
					this.runmatch = new Match(this.runregex, this.runregex.capsize, this.runtext, this.runtextbeg, this.runtextend - this.runtextbeg, this.runtextstart);
				}
			}
			else
			{
				this.runmatch.Reset(this.runregex, this.runtext, this.runtextbeg, this.runtextend, this.runtextstart);
			}
			if (this.runcrawl != null)
			{
				this.runtrackpos = this.runtrack.Length;
				this.runstackpos = this.runstack.Length;
				this.runcrawlpos = this.runcrawl.Length;
				return;
			}
			this.InitTrackCount();
			int num = this.runtrackcount * 8;
			int num2 = this.runtrackcount * 8;
			if (num < 32)
			{
				num = 32;
			}
			if (num2 < 16)
			{
				num2 = 16;
			}
			this.runtrack = new int[num];
			this.runtrackpos = num;
			this.runstack = new int[num2];
			this.runstackpos = num2;
			this.runcrawl = new int[32];
			this.runcrawlpos = 32;
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x0010AED4 File Offset: 0x001090D4
		private Match TidyMatch(bool quick)
		{
			if (!quick)
			{
				Match match = this.runmatch;
				this.runmatch = null;
				match.Tidy(this.runtextpos);
				return match;
			}
			return null;
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x0010AF01 File Offset: 0x00109101
		protected void EnsureStorage()
		{
			if (this.runstackpos < this.runtrackcount * 4)
			{
				this.DoubleStack();
			}
			if (this.runtrackpos < this.runtrackcount * 4)
			{
				this.DoubleTrack();
			}
		}

		// Token: 0x06003F9A RID: 16282 RVA: 0x0010AF2F File Offset: 0x0010912F
		protected bool IsBoundary(int index, int startpos, int endpos)
		{
			return (index > startpos && RegexCharClass.IsWordChar(this.runtext[index - 1])) != (index < endpos && RegexCharClass.IsWordChar(this.runtext[index]));
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x0010AF68 File Offset: 0x00109168
		protected bool IsECMABoundary(int index, int startpos, int endpos)
		{
			return (index > startpos && RegexCharClass.IsECMAWordChar(this.runtext[index - 1])) != (index < endpos && RegexCharClass.IsECMAWordChar(this.runtext[index]));
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x0010AFA4 File Offset: 0x001091A4
		protected static bool CharInSet(char ch, string set, string category)
		{
			string set2 = RegexCharClass.ConvertOldStringsToClass(set, category);
			return RegexCharClass.CharInClass(ch, set2);
		}

		// Token: 0x06003F9D RID: 16285 RVA: 0x0010AFC0 File Offset: 0x001091C0
		protected static bool CharInClass(char ch, string charClass)
		{
			return RegexCharClass.CharInClass(ch, charClass);
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x0010AFCC File Offset: 0x001091CC
		protected void DoubleTrack()
		{
			int[] destinationArray = new int[this.runtrack.Length * 2];
			Array.Copy(this.runtrack, 0, destinationArray, this.runtrack.Length, this.runtrack.Length);
			this.runtrackpos += this.runtrack.Length;
			this.runtrack = destinationArray;
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x0010B024 File Offset: 0x00109224
		protected void DoubleStack()
		{
			int[] destinationArray = new int[this.runstack.Length * 2];
			Array.Copy(this.runstack, 0, destinationArray, this.runstack.Length, this.runstack.Length);
			this.runstackpos += this.runstack.Length;
			this.runstack = destinationArray;
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x0010B07C File Offset: 0x0010927C
		protected void DoubleCrawl()
		{
			int[] destinationArray = new int[this.runcrawl.Length * 2];
			Array.Copy(this.runcrawl, 0, destinationArray, this.runcrawl.Length, this.runcrawl.Length);
			this.runcrawlpos += this.runcrawl.Length;
			this.runcrawl = destinationArray;
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x0010B0D4 File Offset: 0x001092D4
		protected void Crawl(int i)
		{
			if (this.runcrawlpos == 0)
			{
				this.DoubleCrawl();
			}
			int[] array = this.runcrawl;
			int num = this.runcrawlpos - 1;
			this.runcrawlpos = num;
			array[num] = i;
		}

		// Token: 0x06003FA2 RID: 16290 RVA: 0x0010B108 File Offset: 0x00109308
		protected int Popcrawl()
		{
			int[] array = this.runcrawl;
			int num = this.runcrawlpos;
			this.runcrawlpos = num + 1;
			return array[num];
		}

		// Token: 0x06003FA3 RID: 16291 RVA: 0x0010B12D File Offset: 0x0010932D
		protected int Crawlpos()
		{
			return this.runcrawl.Length - this.runcrawlpos;
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x0010B140 File Offset: 0x00109340
		protected void Capture(int capnum, int start, int end)
		{
			if (end < start)
			{
				int num = end;
				end = start;
				start = num;
			}
			this.Crawl(capnum);
			this.runmatch.AddMatch(capnum, start, end - start);
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x0010B170 File Offset: 0x00109370
		protected void TransferCapture(int capnum, int uncapnum, int start, int end)
		{
			if (end < start)
			{
				int num = end;
				end = start;
				start = num;
			}
			int num2 = this.MatchIndex(uncapnum);
			int num3 = num2 + this.MatchLength(uncapnum);
			if (start >= num3)
			{
				end = start;
				start = num3;
			}
			else if (end <= num2)
			{
				start = num2;
			}
			else
			{
				if (end > num3)
				{
					end = num3;
				}
				if (num2 > start)
				{
					start = num2;
				}
			}
			this.Crawl(uncapnum);
			this.runmatch.BalanceMatch(uncapnum);
			if (capnum != -1)
			{
				this.Crawl(capnum);
				this.runmatch.AddMatch(capnum, start, end - start);
			}
		}

		// Token: 0x06003FA6 RID: 16294 RVA: 0x0010B1F4 File Offset: 0x001093F4
		protected void Uncapture()
		{
			int cap = this.Popcrawl();
			this.runmatch.RemoveMatch(cap);
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x0010B214 File Offset: 0x00109414
		protected bool IsMatched(int cap)
		{
			return this.runmatch.IsMatched(cap);
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x0010B222 File Offset: 0x00109422
		protected int MatchIndex(int cap)
		{
			return this.runmatch.MatchIndex(cap);
		}

		// Token: 0x06003FA9 RID: 16297 RVA: 0x0010B230 File Offset: 0x00109430
		protected int MatchLength(int cap)
		{
			return this.runmatch.MatchLength(cap);
		}

		// Token: 0x04002E41 RID: 11841
		protected internal int runtextbeg;

		// Token: 0x04002E42 RID: 11842
		protected internal int runtextend;

		// Token: 0x04002E43 RID: 11843
		protected internal int runtextstart;

		// Token: 0x04002E44 RID: 11844
		protected internal string runtext;

		// Token: 0x04002E45 RID: 11845
		protected internal int runtextpos;

		// Token: 0x04002E46 RID: 11846
		protected internal int[] runtrack;

		// Token: 0x04002E47 RID: 11847
		protected internal int runtrackpos;

		// Token: 0x04002E48 RID: 11848
		protected internal int[] runstack;

		// Token: 0x04002E49 RID: 11849
		protected internal int runstackpos;

		// Token: 0x04002E4A RID: 11850
		protected internal int[] runcrawl;

		// Token: 0x04002E4B RID: 11851
		protected internal int runcrawlpos;

		// Token: 0x04002E4C RID: 11852
		protected internal int runtrackcount;

		// Token: 0x04002E4D RID: 11853
		protected internal Match runmatch;

		// Token: 0x04002E4E RID: 11854
		protected internal Regex runregex;

		// Token: 0x04002E4F RID: 11855
		private int timeout;

		// Token: 0x04002E50 RID: 11856
		private bool ignoreTimeout;

		// Token: 0x04002E51 RID: 11857
		private int timeoutOccursAt;

		// Token: 0x04002E52 RID: 11858
		private const int TimeoutCheckFrequency = 1000;

		// Token: 0x04002E53 RID: 11859
		private int timeoutChecksToSkip;
	}
}
