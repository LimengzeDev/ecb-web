using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200061E RID: 1566
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeBinaryOperatorExpression : CodeExpression
	{
		// Token: 0x0600393B RID: 14651 RVA: 0x000F1DB4 File Offset: 0x000EFFB4
		public CodeBinaryOperatorExpression()
		{
		}

		// Token: 0x0600393C RID: 14652 RVA: 0x000F1DBC File Offset: 0x000EFFBC
		public CodeBinaryOperatorExpression(CodeExpression left, CodeBinaryOperatorType op, CodeExpression right)
		{
			this.Right = right;
			this.Operator = op;
			this.Left = left;
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x0600393D RID: 14653 RVA: 0x000F1DD9 File Offset: 0x000EFFD9
		// (set) Token: 0x0600393E RID: 14654 RVA: 0x000F1DE1 File Offset: 0x000EFFE1
		public CodeExpression Right
		{
			get
			{
				return this.right;
			}
			set
			{
				this.right = value;
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x0600393F RID: 14655 RVA: 0x000F1DEA File Offset: 0x000EFFEA
		// (set) Token: 0x06003940 RID: 14656 RVA: 0x000F1DF2 File Offset: 0x000EFFF2
		public CodeExpression Left
		{
			get
			{
				return this.left;
			}
			set
			{
				this.left = value;
			}
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06003941 RID: 14657 RVA: 0x000F1DFB File Offset: 0x000EFFFB
		// (set) Token: 0x06003942 RID: 14658 RVA: 0x000F1E03 File Offset: 0x000F0003
		public CodeBinaryOperatorType Operator
		{
			get
			{
				return this.op;
			}
			set
			{
				this.op = value;
			}
		}

		// Token: 0x04002B72 RID: 11122
		private CodeBinaryOperatorType op;

		// Token: 0x04002B73 RID: 11123
		private CodeExpression left;

		// Token: 0x04002B74 RID: 11124
		private CodeExpression right;
	}
}
