using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000614 RID: 1556
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeArgumentReferenceExpression : CodeExpression
	{
		// Token: 0x060038E9 RID: 14569 RVA: 0x000F1767 File Offset: 0x000EF967
		public CodeArgumentReferenceExpression()
		{
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x000F176F File Offset: 0x000EF96F
		public CodeArgumentReferenceExpression(string parameterName)
		{
			this.parameterName = parameterName;
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x060038EB RID: 14571 RVA: 0x000F177E File Offset: 0x000EF97E
		// (set) Token: 0x060038EC RID: 14572 RVA: 0x000F1794 File Offset: 0x000EF994
		public string ParameterName
		{
			get
			{
				if (this.parameterName != null)
				{
					return this.parameterName;
				}
				return string.Empty;
			}
			set
			{
				this.parameterName = value;
			}
		}

		// Token: 0x04002B62 RID: 11106
		private string parameterName;
	}
}
