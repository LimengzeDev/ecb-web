using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000615 RID: 1557
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeArrayCreateExpression : CodeExpression
	{
		// Token: 0x060038ED RID: 14573 RVA: 0x000F179D File Offset: 0x000EF99D
		public CodeArrayCreateExpression()
		{
		}

		// Token: 0x060038EE RID: 14574 RVA: 0x000F17B0 File Offset: 0x000EF9B0
		public CodeArrayCreateExpression(CodeTypeReference createType, params CodeExpression[] initializers)
		{
			this.createType = createType;
			this.initializers.AddRange(initializers);
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x000F17D6 File Offset: 0x000EF9D6
		public CodeArrayCreateExpression(string createType, params CodeExpression[] initializers)
		{
			this.createType = new CodeTypeReference(createType);
			this.initializers.AddRange(initializers);
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x000F1801 File Offset: 0x000EFA01
		public CodeArrayCreateExpression(Type createType, params CodeExpression[] initializers)
		{
			this.createType = new CodeTypeReference(createType);
			this.initializers.AddRange(initializers);
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x000F182C File Offset: 0x000EFA2C
		public CodeArrayCreateExpression(CodeTypeReference createType, int size)
		{
			this.createType = createType;
			this.size = size;
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x000F184D File Offset: 0x000EFA4D
		public CodeArrayCreateExpression(string createType, int size)
		{
			this.createType = new CodeTypeReference(createType);
			this.size = size;
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x000F1873 File Offset: 0x000EFA73
		public CodeArrayCreateExpression(Type createType, int size)
		{
			this.createType = new CodeTypeReference(createType);
			this.size = size;
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x000F1899 File Offset: 0x000EFA99
		public CodeArrayCreateExpression(CodeTypeReference createType, CodeExpression size)
		{
			this.createType = createType;
			this.sizeExpression = size;
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x000F18BA File Offset: 0x000EFABA
		public CodeArrayCreateExpression(string createType, CodeExpression size)
		{
			this.createType = new CodeTypeReference(createType);
			this.sizeExpression = size;
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x000F18E0 File Offset: 0x000EFAE0
		public CodeArrayCreateExpression(Type createType, CodeExpression size)
		{
			this.createType = new CodeTypeReference(createType);
			this.sizeExpression = size;
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x060038F7 RID: 14583 RVA: 0x000F1906 File Offset: 0x000EFB06
		// (set) Token: 0x060038F8 RID: 14584 RVA: 0x000F1926 File Offset: 0x000EFB26
		public CodeTypeReference CreateType
		{
			get
			{
				if (this.createType == null)
				{
					this.createType = new CodeTypeReference("");
				}
				return this.createType;
			}
			set
			{
				this.createType = value;
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x060038F9 RID: 14585 RVA: 0x000F192F File Offset: 0x000EFB2F
		public CodeExpressionCollection Initializers
		{
			get
			{
				return this.initializers;
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x060038FA RID: 14586 RVA: 0x000F1937 File Offset: 0x000EFB37
		// (set) Token: 0x060038FB RID: 14587 RVA: 0x000F193F File Offset: 0x000EFB3F
		public int Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x060038FC RID: 14588 RVA: 0x000F1948 File Offset: 0x000EFB48
		// (set) Token: 0x060038FD RID: 14589 RVA: 0x000F1950 File Offset: 0x000EFB50
		public CodeExpression SizeExpression
		{
			get
			{
				return this.sizeExpression;
			}
			set
			{
				this.sizeExpression = value;
			}
		}

		// Token: 0x04002B63 RID: 11107
		private CodeTypeReference createType;

		// Token: 0x04002B64 RID: 11108
		private CodeExpressionCollection initializers = new CodeExpressionCollection();

		// Token: 0x04002B65 RID: 11109
		private CodeExpression sizeExpression;

		// Token: 0x04002B66 RID: 11110
		private int size;
	}
}
