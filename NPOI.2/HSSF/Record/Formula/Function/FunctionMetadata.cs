using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula.Function
{
	// Token: 0x0200029D RID: 669
	public class FunctionMetadata
	{
		// Token: 0x06001807 RID: 6151 RVA: 0x000435E5 File Offset: 0x000417E5
		internal FunctionMetadata(int index, string name, int minParams, int maxParams, byte returnClassCode, byte[] parameterClassCodes)
		{
			this._index = index;
			this._name = name;
			this._minParams = minParams;
			this._maxParams = maxParams;
			this._returnClassCode = returnClassCode;
			this._parameterClassCodes = parameterClassCodes;
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0004361A File Offset: 0x0004181A
		public int Index
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001809 RID: 6153 RVA: 0x00043622 File Offset: 0x00041822
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x0004362A File Offset: 0x0004182A
		public int MinParams
		{
			get
			{
				return this._minParams;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x00043632 File Offset: 0x00041832
		public int MaxParams
		{
			get
			{
				return this._maxParams;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x0004363A File Offset: 0x0004183A
		public bool HasFixedArgsLength
		{
			get
			{
				return this._minParams == this._maxParams;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x0600180D RID: 6157 RVA: 0x0004364A File Offset: 0x0004184A
		public byte ReturnClassCode
		{
			get
			{
				return this._returnClassCode;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x00043652 File Offset: 0x00041852
		public byte[] ParameterClassCodes
		{
			get
			{
				return (byte[])this._parameterClassCodes.Clone();
			}
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x00043664 File Offset: 0x00041864
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this._index).Append(" ").Append(this._name);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000B74 RID: 2932
		private int _index;

		// Token: 0x04000B75 RID: 2933
		private string _name;

		// Token: 0x04000B76 RID: 2934
		private int _minParams;

		// Token: 0x04000B77 RID: 2935
		private int _maxParams;

		// Token: 0x04000B78 RID: 2936
		private byte _returnClassCode;

		// Token: 0x04000B79 RID: 2937
		private byte[] _parameterClassCodes;
	}
}
