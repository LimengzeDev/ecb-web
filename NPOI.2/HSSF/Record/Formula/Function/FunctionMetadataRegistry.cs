using System;
using System.Collections;

namespace NPOI.HSSF.Record.Formula.Function
{
	// Token: 0x02000105 RID: 261
	public class FunctionMetadataRegistry
	{
		// Token: 0x06000951 RID: 2385 RVA: 0x00016180 File Offset: 0x00014380
		private static FunctionMetadataRegistry GetInstance()
		{
			if (FunctionMetadataRegistry._instance == null)
			{
				FunctionMetadataRegistry._instance = FunctionMetadataReader.CreateRegistry();
			}
			return FunctionMetadataRegistry._instance;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00016198 File Offset: 0x00014398
		public FunctionMetadataRegistry(FunctionMetadata[] functionDataByIndex, Hashtable functionDataByName)
		{
			this._functionDataByIndex = functionDataByIndex;
			this._functionDataByName = functionDataByName;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x000161AE File Offset: 0x000143AE
		public ICollection GetAllFunctionNames()
		{
			return this._functionDataByName.Keys;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x000161BB File Offset: 0x000143BB
		public static FunctionMetadata GetFunctionByIndex(int index)
		{
			return FunctionMetadataRegistry.GetInstance().GetFunctionByIndexInternal(index);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x000161C8 File Offset: 0x000143C8
		private FunctionMetadata GetFunctionByIndexInternal(int index)
		{
			return this._functionDataByIndex[index];
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x000161D4 File Offset: 0x000143D4
		public static short LookupIndexByName(string name)
		{
			FunctionMetadata functionByNameInternal = FunctionMetadataRegistry.GetInstance().GetFunctionByNameInternal(name);
			if (functionByNameInternal == null)
			{
				return -1;
			}
			return (short)functionByNameInternal.Index;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x000161F9 File Offset: 0x000143F9
		private FunctionMetadata GetFunctionByNameInternal(string name)
		{
			return (FunctionMetadata)this._functionDataByName[name];
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0001620C File Offset: 0x0001440C
		public static FunctionMetadata GetFunctionByName(string name)
		{
			return FunctionMetadataRegistry.GetInstance().GetFunctionByNameInternal(name);
		}

		// Token: 0x040003CD RID: 973
		public const string FUNCTION_NAME_IF = "IF";

		// Token: 0x040003CE RID: 974
		public const int FUNCTION_INDEX_IF = 1;

		// Token: 0x040003CF RID: 975
		public const short FUNCTION_INDEX_SUM = 4;

		// Token: 0x040003D0 RID: 976
		public const int FUNCTION_INDEX_CHOOSE = 100;

		// Token: 0x040003D1 RID: 977
		public const short FUNCTION_INDEX_INDIRECT = 148;

		// Token: 0x040003D2 RID: 978
		public const short FUNCTION_INDEX_EXTERNAL = 255;

		// Token: 0x040003D3 RID: 979
		private static FunctionMetadataRegistry _instance;

		// Token: 0x040003D4 RID: 980
		private FunctionMetadata[] _functionDataByIndex;

		// Token: 0x040003D5 RID: 981
		private Hashtable _functionDataByName;
	}
}
