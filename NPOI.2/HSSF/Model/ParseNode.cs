using System;
using NPOI.HSSF.Record.Formula;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200033F RID: 831
	internal class ParseNode
	{
		// Token: 0x06001F64 RID: 8036 RVA: 0x0005B108 File Offset: 0x00059308
		public ParseNode(Ptg token, ParseNode[] children)
		{
			this._token = token;
			this._children = children;
			this._isIf = ParseNode.IsIf(token);
			int num = 1;
			for (int i = 0; i < children.Length; i++)
			{
				num += children[i].GetTokenCount();
			}
			if (this._isIf)
			{
				num += children.Length;
			}
			this._tokenCount = num;
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x0005B165 File Offset: 0x00059365
		public ParseNode(Ptg token) : this(token, ParseNode.EMPTY_ARRAY)
		{
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x0005B174 File Offset: 0x00059374
		public ParseNode(Ptg token, ParseNode child0) : this(token, new ParseNode[]
		{
			child0
		})
		{
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x0005B194 File Offset: 0x00059394
		public ParseNode(Ptg token, ParseNode child0, ParseNode child1) : this(token, new ParseNode[]
		{
			child0,
			child1
		})
		{
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x0005B1B8 File Offset: 0x000593B8
		private int GetTokenCount()
		{
			return this._tokenCount;
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x0005B1C0 File Offset: 0x000593C0
		public static Ptg[] ToTokenArray(ParseNode rootNode)
		{
			ParseNode.TokenCollector tokenCollector = new ParseNode.TokenCollector(rootNode.GetTokenCount());
			rootNode.CollectPtgs(tokenCollector);
			return tokenCollector.Result;
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x0005B1E8 File Offset: 0x000593E8
		private void CollectPtgs(ParseNode.TokenCollector temp)
		{
			if (ParseNode.IsIf(this.Token))
			{
				this.CollectIfPtgs(temp);
				return;
			}
			for (int i = 0; i < this.Children.Length; i++)
			{
				this.Children[i].CollectPtgs(temp);
			}
			temp.Add(this.Token);
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x0005B238 File Offset: 0x00059438
		private void CollectIfPtgs(ParseNode.TokenCollector temp)
		{
			this.Children[0].CollectPtgs(temp);
			int num = temp.CreatePlaceholder();
			this.Children[1].CollectPtgs(temp);
			int num2 = temp.CreatePlaceholder();
			int num3 = temp.SumTokenSizes(num + 1, num2);
			AttrPtg token = AttrPtg.CreateIf(num3 + 4);
			if (this.Children.Length > 2)
			{
				this.Children[2].CollectPtgs(temp);
				int num4 = temp.CreatePlaceholder();
				int num5 = temp.SumTokenSizes(num2 + 1, num4);
				AttrPtg token2 = AttrPtg.CreateSkip(num5 + 4 + 4 - 1);
				AttrPtg token3 = AttrPtg.CreateSkip(3);
				temp.SetPlaceholder(num, token);
				temp.SetPlaceholder(num2, token2);
				temp.SetPlaceholder(num4, token3);
			}
			else
			{
				AttrPtg token4 = AttrPtg.CreateSkip(3);
				temp.SetPlaceholder(num, token);
				temp.SetPlaceholder(num2, token4);
			}
			temp.Add(this._token);
		}

		// Token: 0x06001F6C RID: 8044 RVA: 0x0005B30C File Offset: 0x0005950C
		private static bool IsIf(Ptg token)
		{
			if (token is FuncVarPtg)
			{
				FuncVarPtg funcVarPtg = (FuncVarPtg)token;
				if ("IF".Equals(funcVarPtg.Name))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06001F6D RID: 8045 RVA: 0x0005B33D File Offset: 0x0005953D
		public Ptg Token
		{
			get
			{
				return this._token;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x0005B345 File Offset: 0x00059545
		public ParseNode[] Children
		{
			get
			{
				return this._children;
			}
		}

		// Token: 0x04000F1B RID: 3867
		public static ParseNode[] EMPTY_ARRAY = new ParseNode[0];

		// Token: 0x04000F1C RID: 3868
		private Ptg _token;

		// Token: 0x04000F1D RID: 3869
		private ParseNode[] _children;

		// Token: 0x04000F1E RID: 3870
		private bool _isIf;

		// Token: 0x04000F1F RID: 3871
		private int _tokenCount;

		// Token: 0x02000340 RID: 832
		private class TokenCollector
		{
			// Token: 0x06001F70 RID: 8048 RVA: 0x0005B35A File Offset: 0x0005955A
			public TokenCollector(int tokenCount)
			{
				this._ptgs = new Ptg[tokenCount];
				this._offset = 0;
			}

			// Token: 0x06001F71 RID: 8049 RVA: 0x0005B378 File Offset: 0x00059578
			public int SumTokenSizes(int fromIx, int toIx)
			{
				int num = 0;
				for (int i = fromIx; i < toIx; i++)
				{
					num += this._ptgs[i].Size;
				}
				return num;
			}

			// Token: 0x06001F72 RID: 8050 RVA: 0x0005B3A4 File Offset: 0x000595A4
			public int CreatePlaceholder()
			{
				return this._offset++;
			}

			// Token: 0x06001F73 RID: 8051 RVA: 0x0005B3C2 File Offset: 0x000595C2
			public void Add(Ptg token)
			{
				if (token == null)
				{
					throw new ArgumentException("token must not be null");
				}
				this._ptgs[this._offset] = token;
				this._offset++;
			}

			// Token: 0x06001F74 RID: 8052 RVA: 0x0005B3EE File Offset: 0x000595EE
			public void SetPlaceholder(int index, Ptg token)
			{
				if (this._ptgs[index] != null)
				{
					throw new InvalidOperationException("Invalid placeholder index (" + index + ")");
				}
				this._ptgs[index] = token;
			}

			// Token: 0x1700090A RID: 2314
			// (get) Token: 0x06001F75 RID: 8053 RVA: 0x0005B41E File Offset: 0x0005961E
			public Ptg[] Result
			{
				get
				{
					return this._ptgs;
				}
			}

			// Token: 0x04000F20 RID: 3872
			private Ptg[] _ptgs;

			// Token: 0x04000F21 RID: 3873
			private int _offset;
		}
	}
}
