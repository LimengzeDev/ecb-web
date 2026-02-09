using System;
using System.Collections;

namespace NPOI.SS.Formula.Function
{
	// Token: 0x020004C2 RID: 1218
	internal class FunctionDataBuilder
	{
		// Token: 0x06002A6F RID: 10863 RVA: 0x000895EC File Offset: 0x000877EC
		public FunctionDataBuilder(int sizeEstimate)
		{
			this._maxFunctionIndex = -1;
			this._functionDataByName = new Hashtable(sizeEstimate * 3 / 2);
			this._functionDataByIndex = new Hashtable(sizeEstimate * 3 / 2);
			this._mutatingFunctionIndexes = new ArrayList();
		}

		// Token: 0x06002A70 RID: 10864 RVA: 0x00089628 File Offset: 0x00087828
		public void Add(int functionIndex, string functionName, int minParams, int maxParams, byte returnClassCode, byte[] parameterClassCodes, bool hasFootnote)
		{
			FunctionMetadata value = new FunctionMetadata(functionIndex, functionName, minParams, maxParams, returnClassCode, parameterClassCodes);
			if (functionIndex > this._maxFunctionIndex)
			{
				this._maxFunctionIndex = functionIndex;
			}
			FunctionMetadata functionMetadata = (FunctionMetadata)this._functionDataByName[functionName];
			if (functionMetadata != null)
			{
				if (!hasFootnote || !this._mutatingFunctionIndexes.Contains(functionIndex))
				{
					throw new Exception("Multiple entries for function name '" + functionName + "'");
				}
				this._functionDataByIndex.Remove(functionMetadata.Index);
			}
			functionMetadata = (FunctionMetadata)this._functionDataByIndex[functionIndex];
			if (functionMetadata != null)
			{
				if (!hasFootnote || !this._mutatingFunctionIndexes.Contains(functionIndex))
				{
					throw new Exception("Multiple entries for function index (" + functionIndex + ")");
				}
				this._functionDataByName.Remove(functionMetadata.Name);
			}
			if (hasFootnote)
			{
				this._mutatingFunctionIndexes.Add(functionIndex);
			}
			this._functionDataByIndex[functionIndex] = value;
			this._functionDataByName[functionName] = value;
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x00089740 File Offset: 0x00087940
		public FunctionMetadataRegistry Build()
		{
			int count = this._functionDataByName.Count;
			IEnumerator enumerator = this._functionDataByName.Values.GetEnumerator();
			FunctionMetadata[] array = new FunctionMetadata[this._maxFunctionIndex + 1];
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				FunctionMetadata functionMetadata = (FunctionMetadata)obj;
				array[functionMetadata.Index] = functionMetadata;
			}
			return new FunctionMetadataRegistry(array, this._functionDataByName);
		}

		// Token: 0x040013D3 RID: 5075
		private int _maxFunctionIndex;

		// Token: 0x040013D4 RID: 5076
		private Hashtable _functionDataByName;

		// Token: 0x040013D5 RID: 5077
		private Hashtable _functionDataByIndex;

		// Token: 0x040013D6 RID: 5078
		private ArrayList _mutatingFunctionIndexes;
	}
}
