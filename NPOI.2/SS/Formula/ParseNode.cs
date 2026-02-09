using System;
using NPOI.HSSF.Record.Formula;

namespace NPOI.SS.Formula
{
	// Token: 0x02000287 RID: 647
	internal class ParseNode
	{
		// Token: 0x06001777 RID: 6007 RVA: 0x00041B20 File Offset: 0x0003FD20
		public ParseNode(Ptg token, ParseNode[] children)
		{
			this._token = token;
			this._children = children;
			this._isIf = ParseNode.IsIf(token);
			int num = 1;
			for (int i = 0; i < children.Length; i++)
			{
				num += children[i].TokenCount;
			}
			if (this._isIf)
			{
				num += children.Length;
			}
			this._tokenCount = num;
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x00041B7D File Offset: 0x0003FD7D
		public ParseNode(Ptg token) : this(token, ParseNode.EMPTY_ARRAY)
		{
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00041B8C File Offset: 0x0003FD8C
		public ParseNode(Ptg token, ParseNode child0) : this(token, new ParseNode[]
		{
			child0
		})
		{
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x00041BAC File Offset: 0x0003FDAC
		public ParseNode(Ptg token, ParseNode child0, ParseNode child1) : this(token, new ParseNode[]
		{
			child0,
			child1
		})
		{
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x0600177B RID: 6011 RVA: 0x00041BD0 File Offset: 0x0003FDD0
		private int TokenCount
		{
			get
			{
				return this._tokenCount;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x0600177C RID: 6012 RVA: 0x00041BD8 File Offset: 0x0003FDD8
		public int EncodedSize
		{
			get
			{
				int num = (this._token is ArrayPtg) ? 8 : this._token.Size;
				for (int i = 0; i < this._children.Length; i++)
				{
					num += this._children[i].EncodedSize;
				}
				return num;
			}
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x00041C28 File Offset: 0x0003FE28
		public static Ptg[] ToTokenArray(ParseNode rootNode)
		{
			ParseNode.TokenCollector tokenCollector = new ParseNode.TokenCollector(rootNode.TokenCount);
			rootNode.CollectPtgs(tokenCollector);
			return tokenCollector.GetResult();
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x00041C50 File Offset: 0x0003FE50
		private void CollectPtgs(ParseNode.TokenCollector temp)
		{
			if (ParseNode.IsIf(this.GetToken()))
			{
				this.CollectIfPtgs(temp);
				return;
			}
			for (int i = 0; i < this.GetChildren().Length; i++)
			{
				this.GetChildren()[i].CollectPtgs(temp);
			}
			temp.Add(this.GetToken());
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x00041CA0 File Offset: 0x0003FEA0
		private void CollectIfPtgs(ParseNode.TokenCollector temp)
		{
			this.GetChildren()[0].CollectPtgs(temp);
			int num = temp.CreatePlaceholder();
			this.GetChildren()[1].CollectPtgs(temp);
			int num2 = temp.CreatePlaceholder();
			int num3 = temp.sumTokenSizes(num + 1, num2);
			AttrPtg token = AttrPtg.CreateIf(num3 + 4);
			if (this.GetChildren().Length > 2)
			{
				this.GetChildren()[2].CollectPtgs(temp);
				int num4 = temp.CreatePlaceholder();
				int num5 = temp.sumTokenSizes(num2 + 1, num4);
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
			temp.Add(this.GetToken());
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x00041D74 File Offset: 0x0003FF74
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

		// Token: 0x06001781 RID: 6017 RVA: 0x00041DA5 File Offset: 0x0003FFA5
		public Ptg GetToken()
		{
			return this._token;
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x00041DAD File Offset: 0x0003FFAD
		public ParseNode[] GetChildren()
		{
			return this._children;
		}

		// Token: 0x04000B42 RID: 2882
		public static ParseNode[] EMPTY_ARRAY = new ParseNode[0];

		// Token: 0x04000B43 RID: 2883
		private Ptg _token;

		// Token: 0x04000B44 RID: 2884
		private ParseNode[] _children;

		// Token: 0x04000B45 RID: 2885
		private bool _isIf;

		// Token: 0x04000B46 RID: 2886
		private int _tokenCount;

		// Token: 0x02000288 RID: 648
		private class TokenCollector
		{
			// Token: 0x06001784 RID: 6020 RVA: 0x00041DC2 File Offset: 0x0003FFC2
			public TokenCollector(int tokenCount)
			{
				this._ptgs = new Ptg[tokenCount];
				this._offset = 0;
			}

			// Token: 0x06001785 RID: 6021 RVA: 0x00041DE0 File Offset: 0x0003FFE0
			public int sumTokenSizes(int fromIx, int ToIx)
			{
				int num = 0;
				for (int i = fromIx; i < ToIx; i++)
				{
					num += this._ptgs[i].Size;
				}
				return num;
			}

			// Token: 0x06001786 RID: 6022 RVA: 0x00041E0C File Offset: 0x0004000C
			public int CreatePlaceholder()
			{
				return this._offset++;
			}

			// Token: 0x06001787 RID: 6023 RVA: 0x00041E2A File Offset: 0x0004002A
			public void Add(Ptg token)
			{
				if (token == null)
				{
					throw new ArgumentException("token must not be null");
				}
				this._ptgs[this._offset] = token;
				this._offset++;
			}

			// Token: 0x06001788 RID: 6024 RVA: 0x00041E56 File Offset: 0x00040056
			public void SetPlaceholder(int index, Ptg token)
			{
				if (this._ptgs[index] != null)
				{
					throw new InvalidOperationException("Invalid placeholder index (" + index + ")");
				}
				this._ptgs[index] = token;
			}

			// Token: 0x06001789 RID: 6025 RVA: 0x00041E86 File Offset: 0x00040086
			public Ptg[] GetResult()
			{
				return this._ptgs;
			}

			// Token: 0x04000B47 RID: 2887
			private Ptg[] _ptgs;

			// Token: 0x04000B48 RID: 2888
			private int _offset;
		}
	}
}
