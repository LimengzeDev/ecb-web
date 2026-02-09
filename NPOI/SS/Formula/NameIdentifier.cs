using System;
using System.Text;

namespace NPOI.SS.Formula
{
	// Token: 0x020000C9 RID: 201
	public class NameIdentifier
	{
		// Token: 0x06000456 RID: 1110 RVA: 0x000112D4 File Offset: 0x0000F4D4
		public NameIdentifier(string name, bool isQuoted)
		{
			this._name = name;
			this._isQuoted = isQuoted;
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x000112EA File Offset: 0x0000F4EA
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x000112F2 File Offset: 0x0000F4F2
		public bool IsQuoted
		{
			get
			{
				return this._isQuoted;
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x000112FC File Offset: 0x0000F4FC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			if (this._isQuoted)
			{
				stringBuilder.Append("'").Append(this._name).Append("'");
			}
			else
			{
				stringBuilder.Append(this._name);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x0400037E RID: 894
		private string _name;

		// Token: 0x0400037F RID: 895
		private bool _isQuoted;
	}
}
