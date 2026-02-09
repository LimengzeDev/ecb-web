using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x0200034F RID: 847
	public class SearchForVirtualItemEventArgs : EventArgs
	{
		// Token: 0x06003511 RID: 13585 RVA: 0x000F233C File Offset: 0x000F053C
		public SearchForVirtualItemEventArgs(bool isTextSearch, bool isPrefixSearch, bool includeSubItemsInSearch, string text, Point startingPoint, SearchDirectionHint direction, int startIndex)
		{
			this.isTextSearch = isTextSearch;
			this.isPrefixSearch = isPrefixSearch;
			this.includeSubItemsInSearch = includeSubItemsInSearch;
			this.text = text;
			this.startingPoint = startingPoint;
			this.direction = direction;
			this.startIndex = startIndex;
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06003512 RID: 13586 RVA: 0x000F238B File Offset: 0x000F058B
		public bool IsTextSearch
		{
			get
			{
				return this.isTextSearch;
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06003513 RID: 13587 RVA: 0x000F2393 File Offset: 0x000F0593
		public bool IncludeSubItemsInSearch
		{
			get
			{
				return this.includeSubItemsInSearch;
			}
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06003514 RID: 13588 RVA: 0x000F239B File Offset: 0x000F059B
		// (set) Token: 0x06003515 RID: 13589 RVA: 0x000F23A3 File Offset: 0x000F05A3
		public int Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06003516 RID: 13590 RVA: 0x000F23AC File Offset: 0x000F05AC
		public bool IsPrefixSearch
		{
			get
			{
				return this.isPrefixSearch;
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06003517 RID: 13591 RVA: 0x000F23B4 File Offset: 0x000F05B4
		public string Text
		{
			get
			{
				return this.text;
			}
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06003518 RID: 13592 RVA: 0x000F23BC File Offset: 0x000F05BC
		public Point StartingPoint
		{
			get
			{
				return this.startingPoint;
			}
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06003519 RID: 13593 RVA: 0x000F23C4 File Offset: 0x000F05C4
		public SearchDirectionHint Direction
		{
			get
			{
				return this.direction;
			}
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x0600351A RID: 13594 RVA: 0x000F23CC File Offset: 0x000F05CC
		public int StartIndex
		{
			get
			{
				return this.startIndex;
			}
		}

		// Token: 0x0400209C RID: 8348
		private bool isTextSearch;

		// Token: 0x0400209D RID: 8349
		private bool isPrefixSearch;

		// Token: 0x0400209E RID: 8350
		private bool includeSubItemsInSearch;

		// Token: 0x0400209F RID: 8351
		private string text;

		// Token: 0x040020A0 RID: 8352
		private Point startingPoint;

		// Token: 0x040020A1 RID: 8353
		private SearchDirectionHint direction;

		// Token: 0x040020A2 RID: 8354
		private int startIndex;

		// Token: 0x040020A3 RID: 8355
		private int index = -1;
	}
}
