using System;
using System.Text;

namespace NPOI.SS.Formula.Function
{
	// Token: 0x020004C3 RID: 1219
	public class FunctionMetadata
	{
		// Token: 0x06002A72 RID: 10866 RVA: 0x000897A3 File Offset: 0x000879A3
		internal FunctionMetadata(int index, string name, int minParams, int maxParams, byte returnClassCode, byte[] parameterClassCodes)
		{
			this._index = index;
			this._name = name;
			this._minParams = minParams;
			this._maxParams = maxParams;
			this._returnClassCode = returnClassCode;
			this._parameterClassCodes = parameterClassCodes;
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06002A73 RID: 10867 RVA: 0x000897D8 File Offset: 0x000879D8
		public int Index
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06002A74 RID: 10868 RVA: 0x000897E0 File Offset: 0x000879E0
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06002A75 RID: 10869 RVA: 0x000897E8 File Offset: 0x000879E8
		public int MinParams
		{
			get
			{
				return this._minParams;
			}
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06002A76 RID: 10870 RVA: 0x000897F0 File Offset: 0x000879F0
		public int MaxParams
		{
			get
			{
				return this._maxParams;
			}
		}

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06002A77 RID: 10871 RVA: 0x000897F8 File Offset: 0x000879F8
		public bool HasFixedArgsLength
		{
			get
			{
				return this._minParams == this._maxParams;
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06002A78 RID: 10872 RVA: 0x00089808 File Offset: 0x00087A08
		public byte ReturnClassCode
		{
			get
			{
				return this._returnClassCode;
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06002A79 RID: 10873 RVA: 0x00089810 File Offset: 0x00087A10
		public byte[] ParameterClassCodes
		{
			get
			{
				return (byte[])this._parameterClassCodes.Clone();
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06002A7A RID: 10874 RVA: 0x00089822 File Offset: 0x00087A22
		public bool HasUnlimitedVarags
		{
			get
			{
				return 30 == this._maxParams;
			}
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x00089830 File Offset: 0x00087A30
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this._index).Append(" ").Append(this._name);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040013D7 RID: 5079
		private const short FUNCTION_MAX_PARAMS = 30;

		// Token: 0x040013D8 RID: 5080
		private int _index;

		// Token: 0x040013D9 RID: 5081
		private string _name;

		// Token: 0x040013DA RID: 5082
		private int _minParams;

		// Token: 0x040013DB RID: 5083
		private int _maxParams;

		// Token: 0x040013DC RID: 5084
		private byte _returnClassCode;

		// Token: 0x040013DD RID: 5085
		private byte[] _parameterClassCodes;
	}
}
