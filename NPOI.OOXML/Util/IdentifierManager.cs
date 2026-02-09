using System;
using System.Collections.Generic;

namespace NPOI.Util
{
	// Token: 0x02000012 RID: 18
	public class IdentifierManager
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00006054 File Offset: 0x00004254
		public IdentifierManager(long lowerbound, long upperbound)
		{
			if (lowerbound > upperbound)
			{
				string message = "lowerbound must not be greater than upperbound";
				throw new ArgumentException(message);
			}
			if (lowerbound < IdentifierManager.MIN_ID)
			{
				string message2 = "lowerbound must be greater than or equal to " + IdentifierManager.MIN_ID;
				throw new ArgumentException(message2);
			}
			if (upperbound > IdentifierManager.MAX_ID)
			{
				string message3 = "upperbound must be less thean or equal " + IdentifierManager.MAX_ID;
				throw new ArgumentException(message3);
			}
			this.lowerbound = lowerbound;
			this.upperbound = upperbound;
			this.segments = new List<IdentifierManager.Segment>();
			this.segments.Add(new IdentifierManager.Segment(lowerbound, upperbound));
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000060EC File Offset: 0x000042EC
		public long Reserve(long id)
		{
			if (id < this.lowerbound || id > this.upperbound)
			{
				throw new ArgumentException("Value for parameter 'id' was out of bounds");
			}
			this.VerifyIdentifiersLeft();
			if (id == this.upperbound)
			{
				int index = this.segments.Count - 1;
				IdentifierManager.Segment segment = this.segments[index];
				if (segment.end == this.upperbound)
				{
					segment.end = this.upperbound - 1L;
					if (segment.start > segment.end)
					{
						this.segments.RemoveAt(index);
					}
					return id;
				}
				return this.ReserveNew();
			}
			else
			{
				if (id != this.lowerbound)
				{
					int i = 0;
					while (i < this.segments.Count)
					{
						IdentifierManager.Segment segment2 = this.segments[i];
						if (segment2.end >= id)
						{
							if (segment2.start > id)
							{
								break;
							}
							if (segment2.start == id)
							{
								segment2.start = id + 1L;
								if (segment2.end < segment2.start)
								{
									this.segments.Remove(segment2);
								}
								return id;
							}
							if (segment2.end == id)
							{
								segment2.end = id - 1L;
								if (segment2.start > segment2.end)
								{
									this.segments.Remove(segment2);
								}
								return id;
							}
							this.segments.Add(new IdentifierManager.Segment(id + 1L, segment2.end));
							segment2.end = id - 1L;
							return id;
						}
						else
						{
							i++;
						}
					}
					return this.ReserveNew();
				}
				IdentifierManager.Segment segment3 = this.segments[0];
				if (segment3.start == this.lowerbound)
				{
					segment3.start = this.lowerbound + 1L;
					if (segment3.end < segment3.start)
					{
						this.segments.RemoveAt(0);
					}
					return id;
				}
				return this.ReserveNew();
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000062B4 File Offset: 0x000044B4
		public long ReserveNew()
		{
			this.VerifyIdentifiersLeft();
			IdentifierManager.Segment segment = this.segments[0];
			long start = segment.start;
			segment.start += 1L;
			if (segment.start > segment.end)
			{
				this.segments.RemoveAt(0);
			}
			return start;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006308 File Offset: 0x00004508
		public bool Release(long id)
		{
			if (id < this.lowerbound || id > this.upperbound)
			{
				throw new ArgumentException("Value for parameter 'id' was out of bounds");
			}
			if (id == this.upperbound)
			{
				int index = this.segments.Count - 1;
				IdentifierManager.Segment segment = this.segments[index];
				if (segment.end == this.upperbound - 1L)
				{
					segment.end = this.upperbound;
					return true;
				}
				if (segment.end == this.upperbound)
				{
					return false;
				}
				this.segments.Add(new IdentifierManager.Segment(this.upperbound, this.upperbound));
				return true;
			}
			else
			{
				if (id != this.lowerbound)
				{
					long num = id + 1L;
					long num2 = id - 1L;
					int i = 0;
					while (i < this.segments.Count)
					{
						IdentifierManager.Segment segment2 = this.segments[0];
						if (segment2.end >= num2)
						{
							if (segment2.start > num)
							{
								this.segments.Insert(i, new IdentifierManager.Segment(id, id));
								return true;
							}
							if (segment2.start == num)
							{
								segment2.start = id;
								return true;
							}
							if (segment2.end == num2)
							{
								segment2.end = id;
								if (i + 1 < this.segments.Count)
								{
									IdentifierManager.Segment segment3 = this.segments[i + 1];
									if (segment3.start == segment2.end + 1L)
									{
										segment2.end = segment3.end;
										this.segments.Remove(segment3);
									}
								}
								return true;
							}
							break;
						}
						else
						{
							i++;
						}
					}
					return false;
				}
				IdentifierManager.Segment segment4 = this.segments[0];
				if (segment4.start == this.lowerbound + 1L)
				{
					segment4.start = this.lowerbound;
					return true;
				}
				if (segment4.start == this.lowerbound)
				{
					return false;
				}
				this.segments.Insert(0, new IdentifierManager.Segment(this.lowerbound, this.lowerbound));
				return true;
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000064EC File Offset: 0x000046EC
		public long GetRemainingIdentifiers()
		{
			long num = 0L;
			foreach (IdentifierManager.Segment segment in this.segments)
			{
				num -= segment.start;
				num = num + segment.end + 1L;
			}
			return num;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006554 File Offset: 0x00004754
		private void VerifyIdentifiersLeft()
		{
			if (this.segments.Count == 0)
			{
				throw new InvalidOperationException("No identifiers left");
			}
		}

		// Token: 0x04000066 RID: 102
		public static long MAX_ID = 9223372036854775806L;

		// Token: 0x04000067 RID: 103
		public static long MIN_ID = 0L;

		// Token: 0x04000068 RID: 104
		private long upperbound;

		// Token: 0x04000069 RID: 105
		private long lowerbound;

		// Token: 0x0400006A RID: 106
		private List<IdentifierManager.Segment> segments;

		// Token: 0x02000013 RID: 19
		internal class Segment
		{
			// Token: 0x060000D4 RID: 212 RVA: 0x00006585 File Offset: 0x00004785
			public Segment(long start, long end)
			{
				this.start = start;
				this.end = end;
			}

			// Token: 0x060000D5 RID: 213 RVA: 0x0000659C File Offset: 0x0000479C
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					"[",
					this.start,
					"; ",
					this.end,
					"]"
				});
			}

			// Token: 0x0400006B RID: 107
			public long start;

			// Token: 0x0400006C RID: 108
			public long end;
		}
	}
}
