using System;
using NPOI.SS.Formula.PTG;

namespace NPOI.HSSF.Model
{
	// Token: 0x0200018A RID: 394
	internal class ParseNode
	{
		// Token: 0x06000BDD RID: 3037 RVA: 0x0002DD2C File Offset: 0x0002BF2C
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

		// Token: 0x06000BDE RID: 3038 RVA: 0x0002DD89 File Offset: 0x0002BF89
		public ParseNode(Ptg token) : this(token, ParseNode.EMPTY_ARRAY)
		{
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0002DD98 File Offset: 0x0002BF98
		public ParseNode(Ptg token, ParseNode child0) : this(token, new ParseNode[]
		{
			child0
		})
		{
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0002DDB8 File Offset: 0x0002BFB8
		public ParseNode(Ptg token, ParseNode child0, ParseNode child1) : this(token, new ParseNode[]
		{
			child0,
			child1
		})
		{
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0002DDDC File Offset: 0x0002BFDC
		private int GetTokenCount()
		{
			return this._tokenCount;
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0002DDE4 File Offset: 0x0002BFE4
		public static Ptg[] ToTokenArray(ParseNode rootNode)
		{
			ParseNode.TokenCollector tokenCollector = new ParseNode.TokenCollector(rootNode.GetTokenCount());
			rootNode.CollectPtgs(tokenCollector);
			return tokenCollector.Result;
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0002DE0C File Offset: 0x0002C00C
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

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0002DE5C File Offset: 0x0002C05C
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

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0002DF30 File Offset: 0x0002C130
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

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x0002DF61 File Offset: 0x0002C161
		public Ptg Token
		{
			get
			{
				return this._token;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x0002DF69 File Offset: 0x0002C169
		public ParseNode[] Children
		{
			get
			{
				return this._children;
			}
		}

		// Token: 0x040007C8 RID: 1992
		public static ParseNode[] EMPTY_ARRAY = new ParseNode[0];

		// Token: 0x040007C9 RID: 1993
		private Ptg _token;

		// Token: 0x040007CA RID: 1994
		private ParseNode[] _children;

		// Token: 0x040007CB RID: 1995
		private bool _isIf;

		// Token: 0x040007CC RID: 1996
		private int _tokenCount;

		// Token: 0x0200018B RID: 395
		private class TokenCollector
		{
			// Token: 0x06000BE9 RID: 3049 RVA: 0x0002DF7E File Offset: 0x0002C17E
			public TokenCollector(int tokenCount)
			{
				this._ptgs = new Ptg[tokenCount];
				this._offset = 0;
			}

			// Token: 0x06000BEA RID: 3050 RVA: 0x0002DF9C File Offset: 0x0002C19C
			public int SumTokenSizes(int fromIx, int toIx)
			{
				int num = 0;
				for (int i = fromIx; i < toIx; i++)
				{
					num += this._ptgs[i].Size;
				}
				return num;
			}

			// Token: 0x06000BEB RID: 3051 RVA: 0x0002DFC8 File Offset: 0x0002C1C8
			public int CreatePlaceholder()
			{
				return this._offset++;
			}

			// Token: 0x06000BEC RID: 3052 RVA: 0x0002DFE6 File Offset: 0x0002C1E6
			public void Add(Ptg token)
			{
				if (token == null)
				{
					throw new ArgumentException("token must not be null");
				}
				this._ptgs[this._offset] = token;
				this._offset++;
			}

			// Token: 0x06000BED RID: 3053 RVA: 0x0002E012 File Offset: 0x0002C212
			public void SetPlaceholder(int index, Ptg token)
			{
				if (this._ptgs[index] != null)
				{
					throw new InvalidOperationException("Invalid placeholder index (" + index + ")");
				}
				this._ptgs[index] = token;
			}

			// Token: 0x17000341 RID: 833
			// (get) Token: 0x06000BEE RID: 3054 RVA: 0x0002E042 File Offset: 0x0002C242
			public Ptg[] Result
			{
				get
				{
					return this._ptgs;
				}
			}

			// Token: 0x040007CD RID: 1997
			private Ptg[] _ptgs;

			// Token: 0x040007CE RID: 1998
			private int _offset;
		}
	}
}
