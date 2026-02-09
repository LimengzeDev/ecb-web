using System;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula
{
	// Token: 0x020004CE RID: 1230
	internal class ParseNode
	{
		// Token: 0x06002AD1 RID: 10961 RVA: 0x0008AF68 File Offset: 0x00089168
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

		// Token: 0x06002AD2 RID: 10962 RVA: 0x0008AFC5 File Offset: 0x000891C5
		public ParseNode(Ptg token) : this(token, ParseNode.EMPTY_ARRAY)
		{
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x0008AFD4 File Offset: 0x000891D4
		public ParseNode(Ptg token, ParseNode child0) : this(token, new ParseNode[]
		{
			child0
		})
		{
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x0008AFF4 File Offset: 0x000891F4
		public ParseNode(Ptg token, ParseNode child0, ParseNode child1) : this(token, new ParseNode[]
		{
			child0,
			child1
		})
		{
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06002AD5 RID: 10965 RVA: 0x0008B018 File Offset: 0x00089218
		private int TokenCount
		{
			get
			{
				return this._tokenCount;
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x0008B020 File Offset: 0x00089220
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

		// Token: 0x06002AD7 RID: 10967 RVA: 0x0008B070 File Offset: 0x00089270
		public static Ptg[] ToTokenArray(ParseNode rootNode)
		{
			ParseNode.TokenCollector tokenCollector = new ParseNode.TokenCollector(rootNode.TokenCount);
			rootNode.CollectPtgs(tokenCollector);
			return tokenCollector.GetResult();
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x0008B098 File Offset: 0x00089298
		private void CollectPtgs(ParseNode.TokenCollector temp)
		{
			if (ParseNode.IsIf(this._token))
			{
				this.CollectIfPtgs(temp);
				return;
			}
			bool flag = this._token is MemFuncPtg || this._token is MemAreaPtg;
			if (flag)
			{
				temp.Add(this._token);
			}
			for (int i = 0; i < this.GetChildren().Length; i++)
			{
				this.GetChildren()[i].CollectPtgs(temp);
			}
			if (!flag)
			{
				temp.Add(this._token);
			}
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x0008B118 File Offset: 0x00089318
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

		// Token: 0x06002ADA RID: 10970 RVA: 0x0008B1EC File Offset: 0x000893EC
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

		// Token: 0x06002ADB RID: 10971 RVA: 0x0008B21D File Offset: 0x0008941D
		public Ptg GetToken()
		{
			return this._token;
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x0008B225 File Offset: 0x00089425
		public ParseNode[] GetChildren()
		{
			return this._children;
		}

		// Token: 0x040013FB RID: 5115
		public static ParseNode[] EMPTY_ARRAY = new ParseNode[0];

		// Token: 0x040013FC RID: 5116
		private Ptg _token;

		// Token: 0x040013FD RID: 5117
		private ParseNode[] _children;

		// Token: 0x040013FE RID: 5118
		private bool _isIf;

		// Token: 0x040013FF RID: 5119
		private int _tokenCount;

		// Token: 0x020004CF RID: 1231
		private class TokenCollector
		{
			// Token: 0x06002ADE RID: 10974 RVA: 0x0008B23A File Offset: 0x0008943A
			public TokenCollector(int tokenCount)
			{
				this._ptgs = new Ptg[tokenCount];
				this._offset = 0;
			}

			// Token: 0x06002ADF RID: 10975 RVA: 0x0008B258 File Offset: 0x00089458
			public int sumTokenSizes(int fromIx, int ToIx)
			{
				int num = 0;
				for (int i = fromIx; i < ToIx; i++)
				{
					num += this._ptgs[i].Size;
				}
				return num;
			}

			// Token: 0x06002AE0 RID: 10976 RVA: 0x0008B284 File Offset: 0x00089484
			public int CreatePlaceholder()
			{
				return this._offset++;
			}

			// Token: 0x06002AE1 RID: 10977 RVA: 0x0008B2A2 File Offset: 0x000894A2
			public void Add(Ptg token)
			{
				if (token == null)
				{
					throw new ArgumentException("token must not be null");
				}
				this._ptgs[this._offset] = token;
				this._offset++;
			}

			// Token: 0x06002AE2 RID: 10978 RVA: 0x0008B2CE File Offset: 0x000894CE
			public void SetPlaceholder(int index, Ptg token)
			{
				if (this._ptgs[index] != null)
				{
					throw new InvalidOperationException("Invalid placeholder index (" + index + ")");
				}
				this._ptgs[index] = token;
			}

			// Token: 0x06002AE3 RID: 10979 RVA: 0x0008B2FE File Offset: 0x000894FE
			public Ptg[] GetResult()
			{
				return this._ptgs;
			}

			// Token: 0x04001400 RID: 5120
			private Ptg[] _ptgs;

			// Token: 0x04001401 RID: 5121
			private int _offset;
		}
	}
}
