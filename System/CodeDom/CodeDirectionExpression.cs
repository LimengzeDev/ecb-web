using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200062D RID: 1581
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeDirectionExpression : CodeExpression
	{
		// Token: 0x060039A5 RID: 14757 RVA: 0x000F251B File Offset: 0x000F071B
		public CodeDirectionExpression()
		{
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x000F2523 File Offset: 0x000F0723
		public CodeDirectionExpression(FieldDirection direction, CodeExpression expression)
		{
			this.expression = expression;
			this.direction = direction;
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x060039A7 RID: 14759 RVA: 0x000F2539 File Offset: 0x000F0739
		// (set) Token: 0x060039A8 RID: 14760 RVA: 0x000F2541 File Offset: 0x000F0741
		public CodeExpression Expression
		{
			get
			{
				return this.expression;
			}
			set
			{
				this.expression = value;
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x060039A9 RID: 14761 RVA: 0x000F254A File Offset: 0x000F074A
		// (set) Token: 0x060039AA RID: 14762 RVA: 0x000F2552 File Offset: 0x000F0752
		public FieldDirection Direction
		{
			get
			{
				return this.direction;
			}
			set
			{
				this.direction = value;
			}
		}

		// Token: 0x04002BA2 RID: 11170
		private CodeExpression expression;

		// Token: 0x04002BA3 RID: 11171
		private FieldDirection direction;
	}
}
