using System;
using System.Collections;

namespace NPOI.SS.Formula.Function
{
	// Token: 0x020004C5 RID: 1221
	public class FunctionMetadataRegistry
	{
		// Token: 0x06002A86 RID: 10886 RVA: 0x00089BF0 File Offset: 0x00087DF0
		private static FunctionMetadataRegistry GetInstance()
		{
			if (FunctionMetadataRegistry._instance == null)
			{
				FunctionMetadataRegistry._instance = FunctionMetadataReader.CreateRegistry();
			}
			return FunctionMetadataRegistry._instance;
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x00089C08 File Offset: 0x00087E08
		public FunctionMetadataRegistry(FunctionMetadata[] functionDataByIndex, Hashtable functionDataByName)
		{
			this._functionDataByIndex = functionDataByIndex;
			this._functionDataByName = functionDataByName;
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x00089C1E File Offset: 0x00087E1E
		public ICollection GetAllFunctionNames()
		{
			return this._functionDataByName.Keys;
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x00089C2B File Offset: 0x00087E2B
		public static FunctionMetadata GetFunctionByIndex(int index)
		{
			return FunctionMetadataRegistry.GetInstance().GetFunctionByIndexInternal(index);
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x00089C38 File Offset: 0x00087E38
		private FunctionMetadata GetFunctionByIndexInternal(int index)
		{
			return this._functionDataByIndex[index];
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x00089C44 File Offset: 0x00087E44
		public static short LookupIndexByName(string name)
		{
			FunctionMetadata functionByNameInternal = FunctionMetadataRegistry.GetInstance().GetFunctionByNameInternal(name);
			if (functionByNameInternal == null)
			{
				return -1;
			}
			return (short)functionByNameInternal.Index;
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x00089C69 File Offset: 0x00087E69
		private FunctionMetadata GetFunctionByNameInternal(string name)
		{
			return (FunctionMetadata)this._functionDataByName[name];
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x00089C7C File Offset: 0x00087E7C
		public static FunctionMetadata GetFunctionByName(string name)
		{
			return FunctionMetadataRegistry.GetInstance().GetFunctionByNameInternal(name);
		}

		// Token: 0x040013E5 RID: 5093
		public const string FUNCTION_NAME_IF = "IF";

		// Token: 0x040013E6 RID: 5094
		public const int FUNCTION_INDEX_IF = 1;

		// Token: 0x040013E7 RID: 5095
		public const short FUNCTION_INDEX_SUM = 4;

		// Token: 0x040013E8 RID: 5096
		public const int FUNCTION_INDEX_CHOOSE = 100;

		// Token: 0x040013E9 RID: 5097
		public const short FUNCTION_INDEX_INDIRECT = 148;

		// Token: 0x040013EA RID: 5098
		public const short FUNCTION_INDEX_EXTERNAL = 255;

		// Token: 0x040013EB RID: 5099
		private static FunctionMetadataRegistry _instance;

		// Token: 0x040013EC RID: 5100
		private FunctionMetadata[] _functionDataByIndex;

		// Token: 0x040013ED RID: 5101
		private Hashtable _functionDataByName;
	}
}
