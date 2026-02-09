using System;
using System.Collections;

namespace NPOI.HSSF.Record.Formula.Function
{
	// Token: 0x020002FA RID: 762
	internal class FunctionDataBuilder
	{
		// Token: 0x06001C3F RID: 7231 RVA: 0x000505DD File Offset: 0x0004E7DD
		public FunctionDataBuilder(int sizeEstimate)
		{
			this._maxFunctionIndex = -1;
			this._functionDataByName = new Hashtable(sizeEstimate * 3 / 2);
			this._functionDataByIndex = new Hashtable(sizeEstimate * 3 / 2);
			this._mutatingFunctionIndexes = new ArrayList();
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x00050618 File Offset: 0x0004E818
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

		// Token: 0x06001C41 RID: 7233 RVA: 0x00050730 File Offset: 0x0004E930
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

		// Token: 0x04000D64 RID: 3428
		private int _maxFunctionIndex;

		// Token: 0x04000D65 RID: 3429
		private Hashtable _functionDataByName;

		// Token: 0x04000D66 RID: 3430
		private Hashtable _functionDataByIndex;

		// Token: 0x04000D67 RID: 3431
		private ArrayList _mutatingFunctionIndexes;
	}
}
